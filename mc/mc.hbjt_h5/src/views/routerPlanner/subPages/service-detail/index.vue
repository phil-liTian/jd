<!--
 * @Author: phil
 * @Date: 2025-05-16 10:37:22
-->
<template>
	<div :class="['service-detail']" ref="serviceDetailRef">
		<!-- 头部-->
		<div class="head">
			<div class="head-img">
				<img :src="info.publicizePicture || DEF_EMPTY_IMG" />
			</div>
			<div class="info">
				<div class="title">
					<div class="title-big">
						<div>{{ info.serviceAreaName }}</div>
						<div @click="switchArea">
							<jt-icon
								name="icon-qiehuan1"
								color="#191919"
								size="large"
							></jt-icon>
						</div>
					</div>

					<div class="title-sm">
						<span>{{ info.highWaySimpleName }}</span>
						<span v-if="info.distance">距您 {{ info.distance }} km</span>
					</div>
				</div>
				<div class="weather" v-if="info.weather">
					<comm-weather :item="info"></comm-weather>
				</div>
				<div class="introduce">
					<div class="characters" v-if="info.serviceAreaBrief">
						<div v-html="info.serviceAreaBrief"></div>
					</div>

					<div class="btns">
						<jt-btn
							type="primary"
							backgroundColor="#F2F2F2"
							isround
							color="#191919"
							class="btn-class"
							@click="callPhone"
							v-if="info.officePhone || info.contactNumber"
						>
							<div class="texts">
								<jt-icon name="icon-daodianhuabeifen" size="large"></jt-icon>
								<span class="text">电话</span>
							</div>
						</jt-btn>
						<jt-btn
							type="primary"
							backgroundColor="#F2F2F2"
							isround
							color="#191919"
							class="btn-class"
							@click="onHandlerBar"
						>
							<div class="texts">
								<jt-icon name="icon-daohangbeifen" size="large"></jt-icon>
								<span class="text">导航</span>
							</div>
						</jt-btn>
					</div>
				</div>
			</div>
		</div>
		<!-- 中间 -->
		<jt-more
			v-model:show="show"
			:dataList="newServiceTypes"
			:code="serviceActive"
			@change="selectServiceBtn"
		>
			<jt-tabs
				v-model:active="active"
				newTabs
				@change="tabChange"
				:dataList="dataList"
			/>

			<div class="btn-list" v-if="active === '1'">
				<div class="btns">
					<template
						v-for="(item, idx) in newServiceTypes.slice(0, 5)"
						:key="idx"
					>
						<div
							:class="[
								'item',
								serviceActive === item.code ? 'item-active' : ''
							]"
							@click="selectServiceBtn(item)"
						>
							{{ item.name }}
						</div>
					</template>
					<div class="cover"></div>
				</div>
				<jt-icon class="right-icon" name="icon-xiajiantou" @click="selectBtns" size="large" />
			</div>
		</jt-more>

		<!-- 分类 -->
		<div class="fenlei" v-if="active === '1'">
			<!-- 加油 -->
			<refuelDetail
				v-if="info.hasOilStation > 0"
				:oilInfo="oilInfo"
				:info="info"
			></refuelDetail>
			<!-- 充电 -->
			<charge-module
				v-if="info.hasChargePile > 0"
				:info="info"
				:chargeData="chargeData"
			></charge-module>
			<!-- 停车 -->
			<stopCar v-if="info.hasPark > 0" :info="info"></stopCar>
			<!-- 厕所 -->
			<toileT v-if="info.hasWc > 0" :info="info"></toileT>
			<!-- 餐饮 -->
			<Catering
				v-if="info.hasCatering > 0"
				:info="cateringData"
				@goMerchant="goMerchant"
			></Catering>
			<!-- 便利店 -->
			<Catering
				v-if="info.hasConvenienceStore > 0"
				:info="supermarketData"
				:idKey="ServiceFacilities.CONVENIENCESTORE"
				title="便利店"
				@goMerchant="goMerchant"
			></Catering>
			<!-- 司机之家 -->
			<base-com
				v-if="info.hasChauffeurHome > 0"
				title="司机之家"
				icon="sijizhijia"
				:texts="[info.chauffeurHomeServiceItem || '有司乘服务']"
				:idKey="ServiceFacilities.CARHOME"
			></base-com>
			<!-- 客房 -->
			<base-com
				v-if="info.hasGuestRoom > 0"
				title="客房"
				icon="zhusu"
				:idKey="ServiceFacilities.STAY"
				:texts="[
					info.guestRoomType || '有客房服务',
					info.guestRoomPrice ? info.guestRoomPrice + '起' : ''
				]"
			>
				<template #tag>
					<jt-tag
						v-if="info.guestRoomTotal"
						color="white"
						border
						borderColor="#D8D8D8"
						style="margin-left: 12px"
						>共{{ info.guestRoomTotal }}间</jt-tag
					>
				</template>
			</base-com>
			<!-- 汽修 -->
			<base-com
				title="汽修"
				v-if="info.hasCarRepair > 0"
				icon="qixiu"
				:idKey="ServiceFacilities.AUTOREPAIR"
				:texts="[info.carRepairServiceItem || '有汽修服务']"
			>
				<template #header>
					<jt-tag
						class="custom-style"
						color="darkgreen"
						v-if="info.carRepairQuantity"
						>排位数量 {{ info.carRepairQuantity }}个</jt-tag
					>
				</template>
			</base-com>
			<!-- 淋浴间 -->
			<showerRoom v-if="info.hasBathroom > 0" :info="info"></showerRoom>
			<!-- 自助项目 -->
			<base-com
				title="自助项目"
				:idKey="ServiceFacilities.SELFSERVICE"
				v-if="info.hasSelfHelpProject > 0"
				icon="sijizhijia"
				:texts="[info.selfHelpProjectName]"
			></base-com>
			<!-- 其他 -->
			<otherMod ref="orderRef" :info="info"></otherMod>
		</div>

		<div class="merchant-wrapper" v-else-if="active === '2'">
			<jt-virtual-scroll class="content" :listData="shopList" :itemHeight="130">
				<template v-slot="{ visibleData }">
					<merchant-item
						v-for="(item, idx) in visibleData"
						:key="idx"
						:item="item"
					/>
				</template>
			</jt-virtual-scroll>
		</div>
	</div>
</template>

<script setup>
import { ServiceFacilities } from './data.config';
import commWeather from '@c/hbjt-business/jt-card/Comm-weather.vue';
import { onMounted, ref, computed } from 'vue';
import { serviceTypes } from './data.config';
import jtMore from '@c/hbjt-business/jt-more/index.vue';
import refuelDetail from './components/refuel.vue';
import chargeModule from './components/charge.vue';
import stopCar from './components/stopCar.vue';
import toileT from './components/toilet.vue';
import Catering from './components/catering.vue';
import baseCom from './components/baseCom.vue';
import showerRoom from './components/shower.vue';
import otherMod from './components/otherMod.vue';
import MerchantItem from './components/MerchantItem.vue';
import { useRoute } from '@h/web/usePage';
import http from '@a/routePlan';
import { useToNavigation } from '@h/web/useToNavigation';
import { DEF_EMPTY_IMG } from '@/utils/const';
import { useAppStoreWithOut } from '@s/modules/app';
import showToast from '@h/components/JtToast/showToast';
defineOptions({
	name: 'ServiceDetail'
});
const { toNav } = useToNavigation();
const { getLocation } = useAppStoreWithOut();
const routerParams = ref({});
const active = ref('1');
const show = ref(false);
const info = ref({});
const shopList = ref([]);
const cateringData = ref([]); //餐饮数据
const serviceActive = ref('');
const orderRef = ref(null);
const chargeData = ref([]);
const supermarketData = ref([]); //便利店数据
const dataList = ref([]);
const RawDataList = ref([
	{ code: '1', name: '服务设施' },
	{ code: '2', name: '商户列表' }
]);
const serviceDetailRef = ref(null);
let timerId = null;
let movingFlag = false;
const oilInfo = ref({});
//移动 锚点
const moveToAnchor = (target) => {
	if (timerId) {
		clearTimeout(timerId);
		timerId = null;
	}
	if (!target) return;
	const el = document.querySelector(`#${target}`);
	if (el) {
		el.scrollIntoView({
			behavior: 'smooth'
		});
	} else {
		timerId = setTimeout(() => {
			moveToAnchor(target);
		}, 20);
	}
};
//处理 btn-list  按钮显示不全
const selectBtns = () => {
	const el = document.querySelector('.service-detail');
	const btns = document.querySelector('.btn-list');
	const { bottom } = btns.getBoundingClientRect();
	const innerHeight = window.innerHeight;
	const maxheight = el.scrollHeight - innerHeight; //最大滚动距离
	const currentHeight = el.scrollTop; //当前距离
	const isBottom = Math.abs(bottom - innerHeight) <= 150;

	if (isBottom) {
		movingFlag = true;
		const scrollheight = Math.min(currentHeight + 200, maxheight);
		el.scrollTo({
			top: scrollheight,
			behavior: 'smooth'
		});
		setTimeout(() => {
			movingFlag = false;
		}, 1000);
	}
	show.value = !show.value;
};
const newServiceTypes = computed(() => {
	return serviceTypes.filter((i) => {
		if (i.key) {
			return info.value[i.key] > 0;
		} else {
			if (orderRef.value) {
				return orderRef.value.orderData.length > 0;
			}
		}
	});
});
const getShopList = async ({ params = {}, type }) => {
	let res = await http.requestPostShopList({
		pageSize: 999,
		pageIndex: 1,
		orderFiel: 1,
		serviceId: info.value.id,
		...params
	});
	if (type === 'supermarket') {
		//便利店
		supermarketData.value = res?.data || [];
	} else if (type === 'catering') {
		cateringData.value = res?.data || [];
	} else {
		//全部列表
		shopList.value = res?.data || [];
	}
};
//切换tab 2633
const tabChange = async () => {
	active.value === '2' && getShopList({});
	show.value = false;
};
const selectServiceBtn = (item) => {
	serviceActive.value = item.code;
	moveToAnchor(item.type);
};
const initInfo = async () => {
	const { getRouteQuery } = useRoute();
	routerParams.value = getRouteQuery();
	const params = {
		areaNo: routerParams.value.areaNo,
		...getLocation,
		...routerParams.value
	};
	info.value = await http.requestGetDetail(params);
	if (info.value) {
		document.title = info.value.serviceAreaName;
	}
};

const orderModule = computed(() => {
	return orderRef.value?.orderData;
});
// 获取加油站信息
const getOilInfo = async () => {
	try {
		const res = await http.requestPostPartnerInfo({
			areaNo: info.value.areaNo
		});
		oilInfo.value = res || {};
	} catch (e) {
		console.log(e);
		oilInfo.value = {};
	}
};
//是否显示分类
const isShowTab1 = async () => {
	let tab1 = true;
	const {
		hasCatering,
		hasOilStation,
		hasChargePile,
		hasPark,
		hasWc,
		hasConvenienceStore,
		hasChauffeurHome,
		hasGuestRoom,
		guestRoomTotal,
		hasCarRepair,
		hasBathroom
	} = info.value;
	if (
		!hasCatering &&
		!hasOilStation &&
		!hasChargePile &&
		!hasPark &&
		!hasWc &&
		!hasConvenienceStore &&
		!hasChauffeurHome &&
		!hasGuestRoom &&
		!guestRoomTotal &&
		!hasCarRepair &&
		!hasBathroom &&
		orderModule.value.length == 0
	) {
		//没有服务 不显示分类服务
		dataList.value = RawDataList.value.filter((i) => i.code !== '1');
		tab1 = false;
	} else {
		//显示
		dataList.value = RawDataList.value;
		if (info.value.hasChargePile > 0) {
			getChargeInfo(); // 充电信息
		}
		if (info.value.hasConvenienceStore > 0) {
			// 便利店信息
			getShopList({
				params: { subCommercialTypeId: 668 },
				type: 'supermarket'
			});
		}
		if (info.value.hasCatering > 0) {
			// 餐饮信息
			setTimeout(() => {
				getShopList({ params: { subCommercialTypeId: 101 }, type: 'catering' });
			}, 100);
		}
		if (info.value.hasOilStation > 0) {
			// 加油站信息
			getOilInfo();
		}
	}
	//店铺列表是否显示
	if (shopList.value.length === 0) {
		dataList.value = dataList.value.filter((i) => i.code !== '2');
	}
	if (dataList.value.length === 0) {
		active.value = '3'; //隐藏tab
	} else if (!tab1) {
		active.value = '2';
	} else {
		active.value = '1';
	}
};
//点击 查看全部 跳转商户列表
const goMerchant = async (type) => {
	let params = {};
	if (type === 'catering') {
		params = { subCommercialTypeId: 122 };
	} else if (type === 'supermarket') {
		params = { subCommercialTypeId: 144 };
	}
	active.value = '2';
	let res = await http.requestPostShopList({
		pageSize: 999,
		pageIndex: 1,
		serviceId: info.value.id,
		orderFiel: 1,
		...params
	});
	shopList.value = res?.data || [];
};

const closeMoreModal = () => {
	if (!show.value || movingFlag) return;
	show.value = false;
};

onMounted(async () => {
	serviceDetailRef.value?.addEventListener('scroll', closeMoreModal);
	await initInfo();
	await getShopList({});
	isShowTab1();
	moveToAnchor(routerParams.value.type);
});

onUnmounted(() => {
	serviceDetailRef.value?.removeEventListener('scroll', closeMoreModal);
});

//获取充电站信息
const getChargeInfo = async () => {
	const { data } = await http.requestPostStationsInfo({
		usePage: false,
		pageIndex: 1,
		pageSize: 999,
		serviceAreaCode: info.value.serviceAreaCode
	});
	chargeData.value = data || [];
};
//切换 反方向服务区
const switchArea = async () => {
	const params = {
		serviceAreaSimpleCode: info.value.serviceAreaSimpleCode,
		id: info.value.id,
		...getLocation,
		...routerParams.value
	};
	const res = await http.requestPostSwitchArea(params);
	if (!res) {
		showToast('没有反向服务区');
		return;
	}
	info.value = res;
	isShowTab1();
};
// 拨号
const callPhone = () => {
	window.location.href = `tel:${
		info.value.officePhone || info.value.contactNumber
	}`;
};
//导航
const onHandlerBar = () => {
	const { longitude, latitude, serviceAreaAddress, serviceAreaName } =
		info.value;
	if (!longitude || !latitude || !serviceAreaName) return;
	toNav({
		lat: latitude,
		lng: longitude,
		title: serviceAreaName,
		addr: serviceAreaAddress
	});
};
</script>

<style scoped lang="less">
@import './index.less';
</style>
