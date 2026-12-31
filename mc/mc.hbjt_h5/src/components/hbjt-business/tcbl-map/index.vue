<template>
	<div class="tcbl-map-container" id="container"></div>
	<!-- 途经点 -->
	<tcbl-way-point v-if="isRouter" v-model:value="keyword" />
	<!-- 侧边栏 -->
	<tcbl-sider-bar
		v-if="isRouter"
		v-model:value="activeSideCode"
		@back="findBorder"
	/>

	<template v-if="isRouter">
		<tcbl-pannel
			:sideCode="activeSideCode"
			:planList="planList"
			:dataList="drivingPlanPool.get(`${activeSideCode}-${curPlan}`)"
			v-model:value="curPlan"
			@reset="handleResetMap"
			@update="updateDrivingPlan"
		/>
		<del-route-point @delPoint="updateDrivingPlan" />
		<!-- 自定义覆盖物 -->
		<Weather />
		<Service />
		<Scenicpots />
		<TollBooth />
	</template>

	<template v-else>
		<!-- 天气查询 -->
		<weather-pannel :dataList="weatherList" :ad-code="adCode" />
		<WeatherIcon />
		<WeatherSelect :dataList="districtData" v-model:value="adCode" />
	</template>

	<WeatherModal
		v-model:visible="showWeatherModal"
		:item="showWeatherInfo"
		:ad-code="adCode"
	/>
</template>

<script setup>
import { onMounted, ref, watch, computed } from 'vue';
import { HB_ADCODE } from '@u/const';
import showToast from '@/hooks/components/JtToast/showToast';
import { useAppStoreWithOut } from '@s/modules/app';
import TcblSiderBar from './components/tcbl-sider-bar.vue';
import TcblWayPoint from './components/tcbl-way-point.vue';
import TcblPannel from './components/tcbl-pannel.vue';
import WeatherPannel from './components/weather-pannel.vue';
import WeatherSelect from './components/weather-select.vue';
import {
	Weather,
	Service,
	Scenicpots,
	TollBooth,
	WeatherIcon
} from './templates/index';
import {
	useMultiMarker,
	useDrivingPlan,
	usePannel,
	useWeatherMarker
} from './hooks/index';
import { SiderBarList } from './data.config';
import delRoutePoint from './components/del-route-point.vue';
import loading from '@h/loading/index';
import eventBus from '@u/eventBus';
import { useRoute } from '@h/web/usePage';
import { WeatherModal } from './hooks/WeatherModal';
const keyword = ref(HB_ADCODE); // 默认湖北省的行政区划代码
const { planList, drivingPlanPool } = usePannel();
const { getRouteQuery } = useRoute();

// const { go } = useGo();
const props = defineProps({
	fromType: {
		type: String,
		default: 'router'
	}
});

let polygons = null; // 多边形对象
let district = null; // 行政区划对象
let map = null; // 地图对象
const activeSideCode = ref();
const curPlan = ref(1); // 当前规划方案
const showWeatherModal = ref(false);
const districtData = ref([]);
const adCode = ref('420100');
const weatherList = ref([]);
const showWeatherInfo = ref({});

defineOptions({
	name: 'TcblMap'
});

const TMap = window.TMap;
const { getValidWayPoint } = useAppStoreWithOut();

function findBorder(adCode = HB_ADCODE) {
	polygons.remove(polygons.getGeometries().map((item) => item.id));
	district
		.search({ keyword: adCode })
		.then((result) => {
			// 搜索行政区划信息
			result.result.forEach((level) => {
				level.forEach((place) => {
					let bounds = [];
					const newGeometries = place.polygon.map((polygon, index) => {
						bounds.push(fitBounds(polygon)); // 计算能完整呈现行政区边界的最小矩形范围
						return {
							id: `${place.id}_${index}`,
							paths: polygon // 将得到的行政区划边界用多边形标注在地图上
						};
					});
					bounds = bounds.reduce((a, b) => {
						return fitBounds([
							a.getNorthEast(),
							a.getSouthWest(),
							b.getNorthEast(),
							b.getSouthWest()
						]);
					}); // 若一行政区有多个多边形边界，应计算能包含所有多边形边界的范围。
					polygons.updateGeometries(newGeometries);
					map.fitBounds(bounds);
				});
			});
		})
		.catch((error) => {
			console.log('error---->', error);
		});
}

function fitBounds(latLngList) {
	// 由多边形顶点坐标数组计算能完整呈现该多边形的最小矩形范围
	if (latLngList.length === 0) {
		return null;
	}
	let boundsN = latLngList[0].getLat();
	let boundsS = boundsN;
	let boundsW = latLngList[0].getLng();
	let boundsE = boundsW;
	latLngList.forEach((point) => {
		point.getLat() > boundsN && (boundsN = point.getLat());
		point.getLat() < boundsS && (boundsS = point.getLat());
		point.getLng() > boundsE && (boundsE = point.getLng());
		point.getLng() < boundsW && (boundsW = point.getLng());
	});
	return new TMap.LatLngBounds(
		new TMap.LatLng(boundsS, boundsW),
		new TMap.LatLng(boundsN, boundsE)
	);
}

const handleResetMap = () => {
	const { getLocation } = useAppStoreWithOut();
	const { lat, lng } = getLocation;

	if (!lat || !lng) {
		showToast('尚未获取地理授权');
	} else {
		map.setCenter(new TMap.LatLng(lat, lng));
	}
}; // 重置地图
const isRouter = computed(() => props.fromType === 'router');

// 监听activeSideCode的变化，当变化时，重新渲染marker

watch(
	() => activeSideCode.value,
	() => {
		if (!isRouter.value) return;
		useMultiMarker(TMap, map, activeSideCode.value);
	}
	// { immediate: true }
);

watch(
	() => adCode.value,
	(value) => {
		findBorder(value);
	}
);

const updateDrivingPlan = () => {
	loading.show('重新规划中...');
	curPlan.value = 1;
	useDrivingPlan({
		TMap,
		map,
		planList,
		drivingPlanPool,
		curPlan,
		activeSideCode
	});
};
//信息窗口事件处理函数
const handlerInfoWindow = (tujingdianDom) => {
	const num = tujingdianDom.getAttribute('data-sign'); //途径点的click\
	let obj = tujingdianDom.parentNode.getAttribute('data-info');
	obj && (obj = JSON.parse(obj));
	if (!num) return;
	eventBus.emit('infoWindow', { index: num, ...obj });
};
onMounted(async () => {
	activeSideCode.value = SiderBarList[0].code;
	map = new TMap.Map('container', {
		zoom: 8,
		center: new TMap.LatLng(40, 116)
	});
	map.on('click', (e) => {
		const targetDom = e.originalEvent?.changedTouches[0]?.target;
		const type = targetDom.getAttribute('data-type');
		const { getMallId } = useAppStoreWithOut();

		if (!type) return;

		switch (type) {
			case 'infoWindow':
				handlerInfoWindow(targetDom);
				break;
			case 'service': // 服务
				const anchorType =
					{ gasstation: 'refuel', chargingstation: 'charge' }[
						activeSideCode.value
					] || '';
				let dataInfo = targetDom.getAttribute('data-info');
				dataInfo && (dataInfo = JSON.parse(dataInfo));
				// console.log('dataInfo', dataInfo);
				// go({
				// 	name: 'serviceDetail',
				// 	query: { areaNo: dataInfo.areaNo, type: anchorType }
				// });

				wx.miniProgram?.navigateTo({
					url: `/newPackage/routerPlan/service-detail/index?areaNo=${dataInfo.areaNo}&mallId=${getMallId}&type${anchorType}`
				});
				break;
			case 'scenicpot':
				//景区
				const params = targetDom.getAttribute('data-info');
				const query = params && JSON.parse(params);
				wx.miniProgram?.navigateTo({
					url: `/newPackage/routerPlan/scenicspots-detail/index?areaNo=${query.areaNo}&mallId=${getMallId}`
				});

				// go({
				// 	name: 'scenicpotsDetail',
				// 	query: params && JSON.parse(params)
				// });
				break;
			case 'weather-icon':
				let _weatherInfo = targetDom.getAttribute('data-info');
				_weatherInfo && (_weatherInfo = JSON.parse(_weatherInfo));
				showWeatherInfo.value = weatherList.value.find(
					(item) => item.adcode === _weatherInfo.adcode
				);

				showWeatherModal.value = true;

				break;
			default:
				break;
		}
	});
	// 移除缩放按钮
	map.removeControl(TMap.constants.DEFAULT_CONTROL_ID.ZOOM);
	// 移除旋转按钮
	map.removeControl(TMap.constants.DEFAULT_CONTROL_ID.ROTATION);
	let firstMarkerActive = true;
	let firstStartMarker = true;
	let zoomEndTimer = null;

	map.on('zoomend', () => {
		if (getValidWayPoint?.length) return;
		if (firstMarkerActive) {
			firstMarkerActive = false;
		} else {
			zoomEndTimer && clearTimeout(zoomEndTimer);
			zoomEndTimer = setTimeout(function () {
				// 这里放置实际的zoomend处理逻辑
				useMultiMarker(TMap, map, activeSideCode.value, true, 'zoomend');
			}, 200);
		}
	});

	map.on('zoomstart', () => {
		if (getValidWayPoint?.length) return;
		if (firstStartMarker) {
			firstStartMarker = false;
		} else {
			useMultiMarker(TMap, map, activeSideCode.value, true, 'zoomstart');
		}
	});

	district = new TMap.service.District({
		// 新建一个行政区划类
		polygon: 1 // 返回行政区划边界的类型
	});

	polygons = new TMap.MultiPolygon({
		map: map,
		geometries: []
	});
	const routeQuery = getRouteQuery();
	if (routeQuery?._adCode) {
		adCode.value = routeQuery._adCode;
	}

	findBorder(isRouter.value ? HB_ADCODE : adCode.value);
	if (!isRouter.value) {
		const { districtList } = await useWeatherMarker(TMap, map, {
			adCode,
			weatherList
		});
		districtData.value = districtList;

		return;
	}
	useDrivingPlan({
		TMap,
		map,
		planList,
		drivingPlanPool,
		curPlan,
		activeSideCode
	});
});
</script>

<style lang="less">
@import './style/infowindow.less';

.tcbl-map-container {
	width: 100%;
	height: 100%;
	overflow-y: auto;
}

.tcbl-pannel {
	height: 100%;
}

#container {
	position: relative;
}
</style>
