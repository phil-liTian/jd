<!--
 * @Author: phil
 * @Date: 2025-05-13 13:42:00
-->
<template>
	<div :class="getClass" @click="showComm = !showComm">
		<div class="dot" @click.stop="$emit('reset')">
			<jt-icon name="icon-weizhi" size="xl" />
		</div>
		<div class="tcbl-plan-view" v-if="showPlan">
			<div
				class="block"
				:style="{
					left: `${((curPlan - 1) / planList.length) * 100}%`,
					width: `${(1 / planList.length) * 100}%`
				}"
			></div>
			<div
				:class="['tcbl-plan-item', index + 1 === curPlan ? 'active' : '']"
				v-for="(item, index) in planList"
				:style="{ maxWidth: `${(1 / planList.length) * 100}%` }"
				:key="item"
				@click.stop="hangeChangePlan(index + 1)"
			>
				<div class="title">
					<div class="plan-title text-ellipsis">
						方案{{ index + 1 }}
						<template v-if="item.tagStr">({{ item.tagStr }})</template>
					</div>

					<div
						v-if="index + 1 === curPlan"
						class="nav flexCenter"
						@click.stop="handleToNav"
					>
						<jt-icon size="middle" name="icon-daohangbeifen" color="#1C58A2" />
					</div>
				</div>
				<span class="time">{{ item.duration }}</span>
				<span class="distance"
					>{{ item.distance }}
					<span class="toll" v-if="item.toll">¥{{ item.toll }}</span></span
				>
			</div>
		</div>
		<div class="tcbl-pannel-inner">
			<span class="center-line"></span>
			<div class="def-title">{{ showTitle }}</div>
			<!-- 常用功能 -->
			<div class="comm-views" v-if="showComm && !hasWayPoint">
				<div
					class="comm-item"
					v-for="commItem in CommList"
					:key="commItem.code"
					@click.stop="handleCommClick(commItem)"
				>
					<jt-icon
						size="xxl"
						:name="`${commItem.icon}`"
						:color="commItem.color || '#4ca58e'"
					/>
					{{ commItem.name }}
				</div>
			</div>
			<div class="tcbl-pannel-card-wrapper" @click.stop v-else>
				<jt-tabs
					:newTabs="true"
					v-model:active="active"
					v-if="hasTabList"
					:dataList="tabList"
				/>
				<div :class="['card-wrapper', showPlan ? 'hs400' : '']">
					<template v-if="showDataList.length">
						<jT-card
							:type="showCardCode"
							v-for="item in showDataList"
							:item="item"
							:key="item"
							@close="onUpdateDriving"
						/>
					</template>
					<jt-empty v-else />
				</div>
			</div>
		</div>
	</div>
</template>

<script setup>
import { computed, ref, watch } from 'vue';
import { HB_ADCODE_STR } from '@u/const';
import { propTypes } from '@/utils/propTypes';
import { useGo } from '@h/web/usePage';
import { useAppStoreWithOut } from '@s/modules/app';
import { CommList, IFuncType } from '../data.config';
import { SiderBarList, initTabList } from '../data.config';
import JTCard from '../../jt-card/index.vue';
import { IInfoWindowType } from '../utils/infowindow';
import { weatherMap } from '@/utils/weatherMap';
import showToast from '@h/components/JtToast/showToast';
import { useToNavigation } from '@h/web/useToNavigation';
const route = useRoute();
defineOptions({
	name: 'TcblPannel'
});
const emits = defineEmits(['update']);
const { getWayPoint, getMallId } = useAppStoreWithOut();
const { toNav } = useToNavigation();
const { go } = useGo();

// @ts-ignore
const wx = window.wx;
const props = defineProps({
	sideCode: propTypes.string,
	planList: {
		type: Array,
		default: () => []
	},
	value: propTypes.number.def(0),
	dataList: propTypes.array.def([])
});

const hasWayPoint = computed(() => {
	return getWayPoint.length > 0;
});

const showComm = ref(false);
const showPlan = computed(() => {
	return props.planList.length > 1;
});
const curPlan = defineModel('value');
const active = ref('all');

const tabList = computed(() => {
	return initTabList(showCardCode.value, props.dataList);
});

// 侧边栏 充电站和加油站没有列表展示
// const sideHasList = computed(() => {
// 	return (
// 		props.sideCode &&
// 		![IInfoWindowType.GASSTATION, IInfoWindowType.CHARGINGSTATION].includes(
// 			props.sideCode
// 		)
// 	);
// });

const hasTabList = computed(() => {
	return [IInfoWindowType.SERVICE, IInfoWindowType.WEATHER].includes(
		showCardCode.value
	);
});

const showCardCode = computed(() => {
	return [IInfoWindowType.CHARGINGSTATION, IInfoWindowType.GASSTATION].includes(
		props.sideCode
	)
		? IInfoWindowType.SERVICE
		: props.sideCode;
});

const handleToNav = () => {
	const { lat, lng, text } = getWayPoint[getWayPoint.length - 1];

	toNav({
		lat,
		lng,
		title: text,
		addr: text
	});
};

const onUpdateDriving = () => {
	showComm.value = false;
	emits('update');
};

const showTitle = computed(() => {
	const _name = SiderBarList.find(
		(item) => item.code === showCardCode.value
	)?.name;

	// && sideHasList.value
	return _name && hasWayPoint.value
		? `沿途${HB_ADCODE_STR}${_name}(${props.dataList.length})`
		: '常用功能';
});

const getClass = computed(() => {
	let defHeight = 124;
	if (showPlan.value) {
		defHeight += 180;
	}

	if (showComm.value) {
		defHeight += 324;
	}

	return [
		'tcbl-pannel',
		`h${defHeight}`,
		hasWayPoint.value ? 'gray' : '',
		hasWayPoint.value && showComm.value ? 'hfull' : ''
		// sideHasList.value && showComm.value && hasWayPoint.value ? 'hfull' : ''
	];
});

const showDataList = computed(() => {
	const { dataList, sideCode } = props;
	if (!dataList.length) return [];
	if (sideCode === IInfoWindowType.WEATHER) {
		if (active.value === 'all') {
			return dataList;
		}
		if (active.value === 'bad') {
			return dataList.filter((item) => weatherMap[item.weather].isBad);
		}

		return dataList.filter(
			(item) => weatherMap[item.weather].type == active.value
		);
	}

	if (
		[
			IInfoWindowType.SERVICE,
			IInfoWindowType.GASSTATION,
			IInfoWindowType.CHARGINGSTATION
		].includes(sideCode)
	) {
		if (active.value === 'all') {
			return dataList;
		}

		return dataList.filter((item) => item[active.value]);
	}

	return props.dataList;
});

const hangeChangePlan = (item) => {
	curPlan.value = item;
};

// 点击常用功能
const handleCommClick = (item) => {
	try {
		switch (item.code) {
			case IFuncType.SERVICE:
				try {
					wx.miniProgram.navigateTo({
						url: `/views/web/index?path=${encodeURIComponent(
							`https://${location.hostname}/a/hbci/routerPlanner/serviceList?code=service`
						)}`
					});
				} catch (error) {
					console.log('error', error);

					go({ name: 'ServiceList', query: { code: props.sideCode } });
				}

				break;
			case IFuncType.TRAFFIC_INFO:
				wx.miniProgram.navigateTo({
					url: '/newPackage/roadInfo/index'
				});
				break;
			case IFuncType.ETC_SERVICE:
				// wx.miniProgram.navigateTo({
				// 	url: `/views/web/index?appId=wx1a337c9f84dea38b&path=pages/alipayHome/tabbar&NT=true`
				// });
				wx.miniProgram?.navigateTo({
					url: `/pages/index/index?url=${encodeURIComponent(
						`https://${location.hostname}/a/view/${
							route.query.mallId || 13022
						}/page/index?id=${
							location.hostname.includes('-t') ? 15041 : 32207
							// location.hostname.includes('-t') ? 15041 : 32160
						}&_needlogin=1`
					)}`
				});
				break;
			case IFuncType.CHARGINGSTATION:
				wx.miniProgram?.navigateTo({
					url: `/views/web/index?appId=wx215704b67d86b274&path=pages/index/index&NT=true`
				});
				break;
			case IFuncType.EMERGENCY_RESCUE: {
				// window.open('https://open.hbkjfz.com/highwayrescue/index.html');
				window.location.href =
					'https://open.hbkjfz.com/highwayrescue/index.html';
				break;
			}

			case IFuncType.WEATHER_QUERY:
				go({ name: 'weatherQuery' });
				break;

			case IFuncType.CUSTOMER_SERVICE: {
				wx.miniProgram.navigateTo({
					url: `/pages/index/index?url=${encodeURIComponent(
						`https://${location.hostname}/a/hbci/aichat/index?mallId=${getMallId}`
					)}`
				});
				// go({ name: 'aichat', query: { mallId: getMallId } });

				break;
			}
			default:
				showToast('功能开发中');
				break;
		}
	} catch (error) {
		console.log(error);
		showToast('当前环境不支持该功能');
	}

	// if (item.code === IFuncType.SERVICE) {
	// 	go({ name: 'ServiceList', query: { code: props.sideCode } });
	// } else {
	// 	showToast('功能开发中');
	// }
};

watch(
	() => props.sideCode,
	(val) => {
		active.value =
			{
				[IInfoWindowType.CHARGINGSTATION]: 'hasChargePile',
				[IInfoWindowType.GASSTATION]: 'hasOilStation'
			}[val] || 'all';
	}
);
</script>

<style scoped lang="less">
.tcbl-pannel {
	position: absolute;
	z-index: 1002;
	bottom: 0;
	width: 100vw;
	transition: height 0.2s;
	border-radius: 16px 16px 0 0;
	&.h448 {
		height: 448px;
	}

	&.h124 {
		height: 124px;
	}

	&.h304 {
		height: 304px;
	}

	&.h628 {
		height: 628px;
	}

	&.hfull {
		height: calc(100% - 32px);
	}

	&.gray {
		.tcbl-pannel-inner {
			background-color: #f2f2f2;
		}
	}

	.dot {
		position: absolute;
		top: -100px;
		right: 20px;
		display: flex;
		align-items: center;
		justify-content: center;
		width: 78px;
		height: 78px;
		background: #ffffff;
		box-shadow: 0 4px 16px 0 rgba(0, 0, 0, 0.06);
		border-radius: 16px;

		.jt-icon {
			font-size: 48px;
		}
	}

	.tcbl-plan-view {
		position: relative;
		display: flex;
		margin: 0 20px 20px;
		background: linear-gradient(180deg, #d7e2ef 0%, #ffffff 100%);
		border-radius: 16px;

		.block {
			position: absolute;
			display: inline-block;
			height: 160px;
			background-color: #fff;
			border-radius: 16px;
			left: 0;
			transition: left 0.2s;
		}

		.tcbl-plan-item {
			display: flex;
			flex-direction: column;
			z-index: 999;
			flex: 1;
			height: 160px;
			border-radius: 16px;
			padding: 18px 24px;
			font-size: 32px;
			color: #444444;
			white-space: nowrap;

			.distance {
				font-size: 22px;
				.toll {
					margin-left: 8px;
				}
			}

			.title {
				position: relative;
				display: flex;
				align-items: center;
				justify-content: space-between;
				margin-bottom: 8px;
				font-size: 20px;
				color: #6b6b6b;

				.plan-title {
					width: calc(100% - 56px);
				}

				.nav {
					position: absolute;
					top: -6px;
					right: -18px;
					width: 56px;
					height: 40px;
					background-color: rgba(28, 88, 162, 0.16);
					border-radius: 20px;
				}
			}

			.time {
				font-weight: 500;
			}

			&.active {
				color: #1c58a2;
				.title {
					color: #1c58a2;
				}
			}
		}
	}

	&-inner {
		position: relative;
		background-color: #fff;
		height: 100%;
		border-radius: 16px 16px 0 0;

		.center-line {
			position: absolute;
			top: 16px;
			left: 50%;
			display: inline-block;
			width: 96px;
			height: 10px;
			background-color: #d8d8d8;
			border-radius: 10px;
			transform: translateX(-50%);
		}

		.def-title {
			padding: 50px 32px;
			color: #191919;
			font-size: 30px;
			font-weight: 500;
		}

		.comm-views {
			display: flex;
			flex-wrap: wrap;
			padding: 0 60px;
			.comm-item {
				display: flex;
				flex-direction: column;
				align-items: center;
				height: 106px;
				width: 25%;
				margin-bottom: 24px;
				text-align: center;
				color: #191919;
				font-size: 24px;

				.jt-icon {
					margin-bottom: 8px;
				}
			}
		}

		.tcbl-pannel-card-wrapper {
			height: 100%;
			padding: 0 16px 16px;
			.jt-tabs {
				margin-bottom: 16px;
			}

			.card-wrapper {
				height: calc(100% - 200px);
				overflow-y: auto;

				&.hs400 {
					height: calc(100% - 400px);
				}

				.jt-card {
					margin-bottom: 16px;
				}
			}
		}
	}
}
</style>
