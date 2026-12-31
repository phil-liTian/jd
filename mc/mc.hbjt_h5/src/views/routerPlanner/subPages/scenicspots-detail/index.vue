<!--
 * @Author: phil
 * @Date: 2025-05-21 20:59:50
-->
<template>
	<div class="scenicspots-detail">
		<div class="header-img">
			<img :src="info.publicizePicture || DEF_EMPTY_IMG" />
		</div>
		<div class="scenicspot-wrapper">
			<div class="scenicspot-card">
				<jt-title size="large"> {{ info.serviceAreaName }} </jt-title>
				<span class="distance" v-if="info.distance"
					>距您 {{ info.distance }} km</span
				>

				<div class="detail">
					<div>
						<jt-icon size="large" color="#D8D8D8" name="icon-weizhi" />
						营业时间：每天 {{ info.businessHours }}
					</div>
					<div>
						<!-- <jt-icon size="large" color="#ffcb35" name="icon-a-1qingtian1" /> -->
						<comm-weather :item="info"></comm-weather>
					</div>
				</div>

				<div class="f-btns">
					<jt-btn
						isround
						backgroundColor="#F2F2F2"
						color="#191919"
						@click="callPhone"
						v-if="info.officePhone || info.contactNumber"
					>
						<jt-icon name="icon-daodianhuabeifen" />
						电话</jt-btn
					>
					<jt-btn
						isround
						backgroundColor="#F2F2F2"
						color="#191919"
						@click="onHandlerBar"
					>
						<jt-icon name="icon-daohangbeifen" />
						导航</jt-btn
					>
				</div>
			</div>

			<link-card
				@click="handleToBuy"
				v-if="info.scenicTicketAppletPath && info.scenicTicketAppletAppid"
			/>

			<div class="scenicspot-desc">
				<jt-title> 景区简介 </jt-title>
				<div class="content">
					<div v-html="info.serviceAreaBrief"></div>
				</div>
			</div>
		</div>
	</div>
</template>

<script setup>
import linkCard from '../../component/linkCard.vue';
import commWeather from '@c/hbjt-business/jt-card/Comm-weather.vue';
import http from '@a/routePlan';
import { useAppStoreWithOut } from '@s/modules/app';
import { useRoute } from '@h/web/usePage';
import { ref } from 'vue';
import { useToNavigation } from '@h/web/useToNavigation';
import { DEF_EMPTY_IMG } from '@/utils/const';

const routerParams = ref({});
const info = ref({});
// @ts-ignore
const wx = window.wx;
defineOptions({ name: 'ScenicspotsDetail' });

const callPhone = () => {
	window.location.href = `tel:${
		info.value.officePhone || info.value.contactNumber
	}`;
};
const { toNav } = useToNavigation();
const { getLocation } = useAppStoreWithOut();
const initInfo = async () => {
	const { getRouteQuery } = useRoute();
	const data = getRouteQuery();
	routerParams.value = data || {};
	const params = {
		areaNo: routerParams.value.areaNo,
		...getLocation,
		...routerParams.value
	};
	info.value = await http.requestGetDetail(params);
};
const onHandlerBar = () => {
	const { longitude, latitude, serviceAreaAddress, serviceAreaName } =
		info.value;
	toNav({
		lat: latitude,
		lng: longitude,
		title: serviceAreaName,
		addr: serviceAreaAddress
	});
};
const handleToBuy = () => {
	const { scenicTicketAppletPath, scenicTicketAppletAppid } = info.value;

	wx.miniProgram.navigateTo({
		url: `/views/web/index?appId=${scenicTicketAppletAppid}&path=${scenicTicketAppletPath}&NT=true`
	});
};
initInfo();
</script>

<style scoped lang="less">
.scenicspots-detail {
	position: relative;
	height: 100vh;
	overflow-y: auto;

	.header-img {
		width: 100%;
		aspect-ratio: 125 / 94;
		overflow: hidden;
		position: relative;
		img {
			width: 100%;
			height: 100%;
			object-fit: cover;
			display: block;
		}
	}

	.scenicspot-wrapper {
		position: absolute;
		top: 460px;
		margin: 0 30px;

		.scenicspot-card {
			display: flex;
			flex-direction: column;
			width: calc(100vw - 64px);
			// height: 452px;
			background-color: #fff;
			border-radius: 16px;
			padding: 32px;
			box-shadow: 0 8px 24px 0 rgba(0, 0, 0, 0.05);

			.distance {
				color: #6b6b6b;
				font-size: 24px;
				margin-top: 10px;
			}

			.detail {
				padding: 28px 0;
				border-top: 1px solid #e4e4e6;
				border-bottom: 1px solid #e4e4e6;
				margin-top: 24px;
				font-size: 28px;
				color: #191919;
				font-weight: 500;
				> div {
					&:first-child {
						margin-bottom: 24px;
					}
				}
			}

			.f-btns {
				display: flex;
				justify-content: space-between;
				margin-top: 32px;
				> .jt-btn {
					flex: 1;
					.jt-icon {
						margin-right: 16px;
					}
					&:not(:last-child) {
						height: 80px;
						margin-right: 24px;
					}
				}
			}
		}

		.link-card {
			margin: 32px 0;
		}

		.scenicspot-desc {
			margin-top: 64px;
			color: #6b6b6b;
			font-size: 28px;
			.content {
				margin-top: 16px;
				word-break: break-all;
				word-wrap: break-word;
				white-space: pre-line;
			}
			:deep(.content img) {
				width: 100% !important;
			}
		}
	}
	.img-style {
		width: 100%;
		height: 100%;
		margin-top: 16px;
	}
}
</style>
