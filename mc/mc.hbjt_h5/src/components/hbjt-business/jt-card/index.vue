<!--
 * @Author: phil
 * @Date: 2025-05-15 10:34:02
-->
<template>
	<div :class="['jt-card', `jt-card-${props.type}`]" @click="toDetailPage">
		<component :is="components[type]" :item="item" :source="source" />

		<div
			class="jt-card-footer"
			v-if="IInfoWindowType.WEATHER !== type && source === 'pannel'"
		>
			<span>
				{{
					item.distance !== null ? `距起点${item.distance.toFixed(2)}km` : ''
				}}</span
			>
			<jt-btn
				v-if="showAddBtn"
				size="small"
				isround
				type="bordered"
				color="#1C58A2"
				@click="handleAddWayPoint"
			>
				<jt-icon name="icon-huaban" /> 添加途经点</jt-btn
			>
		</div>

		<div v-if="source === 'list'" class="jt-card-footer">
			<template v-if="type === 'scenicpots'">
				<div class="scenicpots">
					<template v-if="weatherMap[item.weather]?.isBad === 1">
						<div class="e-lie">
							<img :src="weatherMap[item.weather].url" />
							<span>恶劣天气・{{ item.temperature }}℃</span>
						</div>
					</template>
					<comm-weather v-else :item="item" />
					<span class="scenicpots-span">{{
						item.distance && `距您 ${item.distance} km`
					}}</span>
				</div>
			</template>
			<comm-weather v-else :item="item" />
			<jt-btn
				@click="toNavPage"
				size="small"
				isround
				type="bordered"
				color="#1C58A2"
			>
				<jt-icon name="icon-daohangbeifen" /> 导航</jt-btn
			>
		</div>
	</div>
</template>

<script setup>
import { computed } from 'vue';
import { weatherMap } from '@u/weatherMap';
import showToast from '@h/components/JtToast/showToast';
import { useAppStoreWithOut } from '@s/modules/app';
import { IInfoWindowType } from '../tcbl-map/utils/infowindow';
import ServiceCard from './Service-card.vue';
import TollBoothCard from './Tollbooth-card.vue';
import ScenicspotsCard from './Scenicspots-card.vue';
import WeatherCard from './Weather-card.vue';
import CommWeather from './Comm-weather.vue';
import { useGo } from '@h/web/usePage';
import { useToNavigation } from '@h/web/useToNavigation';
const { toNav } = useToNavigation();
const { getWayPoint, setWayPoint, getLocation, getMallId } =
	useAppStoreWithOut();
const { go } = useGo();
defineOptions({
	name: 'JTCard'
});

// @ts-ignore
const wx = window.wx;

const components = {
	service: ServiceCard,
	tollbooth: TollBoothCard,
	scenicpots: ScenicspotsCard,
	weather: WeatherCard
};

const props = defineProps({
	item: {
		type: Object,
		default: () => ({})
	},
	type: {
		type: String,
		default: IInfoWindowType.SERVICE
	},
	source: {
		type: String,
		default: 'pannel'
	}
});
const emits = defineEmits(['close']);
const showAddBtn = computed(() => {
	return [IInfoWindowType.SCENICSPOTS].includes(props.type);
});

const toDetailPage = () => {
	// 跳转详情页
	const { areaNo } = props.item;
	const { lat, lng } = getLocation;

	if (props.type === IInfoWindowType.SCENICSPOTS) {
		wx.miniProgram?.navigateTo({
			url: `/newPackage/routerPlan/scenicspots-detail/index?areaNo=${areaNo}&mallId=${getMallId}`
		});
		return;
	}

	if (props.type === IInfoWindowType.SERVICE) {
		wx.miniProgram?.navigateTo({
			url: `/newPackage/routerPlan/service-detail/index?areaNo=${areaNo}&mallId=${getMallId}`
		});
		return;
	}

	if (
		[IInfoWindowType.SERVICE, IInfoWindowType.SCENICSPOTS].includes(props.type)
	) {
		let query = { areaNo };
		if (lat && lng) {
			Object.assign(query, { lat, lng });
		}

		go({
			name: `${props.type}Detail`,
			query
		});
	}
};

const handleAddWayPoint = (e) => {
	e.stopPropagation();
	const { latitude, longitude, id, serviceAreaName: text } = props.item;
	if (!latitude || !longitude) {
		// 缺少经纬度
		showToast('缺少经纬度信息，无法添加途径点');
		return;
	}

	if (getWayPoint.length >= 15) {
		showToast('最多添加15个途经点');
		return;
	}
	const wayPoints = JSON.parse(JSON.stringify(getWayPoint));

	const point = {
		lat: Number(latitude),
		lng: Number(longitude),
		id,
		text
	};
	for (let i = 0; i < wayPoints.length; i++) {
		const waypoint = wayPoints[i];

		if (waypoint.lat === point.lat && waypoint.lng === point.lng) {
			showToast('当前途经点已存在, 请勿重复添加');
			return;
		}
	}

	wayPoints.splice(wayPoints.length - 1, 0, point);
	showToast('途经点添加成功');
	setWayPoint(wayPoints);
	emits('close');
};

const toNavPage = (e) => {
	e.stopPropagation();
	const { latitude, longitude, serviceAreaName, address, highWaySimpleName } =
		props.item;
	if (!latitude || !longitude) {
		// 缺少经纬度
		showToast('缺少经纬度信息，无法导航');
		return;
	}

	toNav({
		lat: latitude,
		lng: longitude,
		title: serviceAreaName,
		addr: address || highWaySimpleName || serviceAreaName || ''
	});
};
</script>

<style scoped lang="less">
.jt-card {
	padding: 24px 24px 0;
	border-radius: 16px;
	background-color: #fff;
	&-scenicpots {
		padding: 24px 24px 0;
	}

	&-footer {
		display: flex;
		align-items: center;
		justify-content: space-between;
		border-top: 1px solid #e4e4e6;
		height: 104px;
		font-size: 24px;
		color: #6b6b6b;

		.jt-btn {
			.jt-icon {
				margin-right: 8px;
			}
		}
		.scenicpots {
			display: flex;
			justify-content: space-between;
			width: 100%;
			.scenicpots-span {
				margin-right: 16px;
			}
			.e-lie {
				background: #fff3f0;
				border: 1px solid rgba(255, 59, 48, 0.24);
				border-radius: 6px;
				padding: 5px;
				display: flex;
				align-items: center;
				img {
					width: 30px;
					height: 30px;
				}
				span {
					margin-left: 7px;
					font-size: 26px;
					color: #ff3b30;
					line-height: 38px;
					font-weight: 500;
				}
			}
		}
	}
}
</style>
