<!--
 * @Author: phil
 * @Date: 2025-06-06 17:37:46
-->
<template>
	<title-sm title="加油" :id="ServiceFacilities.REFUEL" />
	<div class="refuel">
		<template v-if="show">
			<div class="title">{{ oilInfo.stationName }}</div>
			<div class="oils">
				<template v-for="(v, k) in oilInfo.processedOilInfo" :key="k">
					<div class="item" :style="{ 'background-image': oilMap[k]?.background }">
						<div class="left" :style="{ 'background-image': oilMap[k]?.btnGround }">{{ oilMap[k]?.name }}
						</div>
						<div class="oil-type">
							<template v-for="(child, idx) in v" :key="idx">
								<div class="oil-type-item">
									<div class="head">
										<span>{{ child.oilName }}</span>
										<span>￥{{ child.oilPrice / 100 }}/L</span>
									</div>
									<div class="tag">
										<jt-icon name="icon-youqiangbeifen" color="#6B6B6B" size="def"></jt-icon>
										<span>{{ formatGunNos(child.gunNos) }}</span>
									</div>
								</div>
							</template>
						</div>
					</div>
				</template>
			</div>
		</template>
		<template v-else-if="twoShow">
			<div class=" image">
				<div class="item" v-for="(i, idx) in oilType" :key="idx" :style="{
					'background-image': `linear-gradient(90deg, ${oilColor(i)[0]} 0%, ${oilColor(i)[1]
						} 100%)`
				}">
					{{ i }}
				</div>
			</div>
			<div class="last">
				<jt-icon name="icon-jiayou" style="color: #0ca88d" />
				{{ info.oilStationProvideOilNum }}
			</div>
		</template>
		<template v-else>
			<span class="no-data">有加油服务</span>
		</template>
	</div>
</template>
<script setup>
import titleSm from './title-sm.vue';
import { ServiceFacilities } from '../data.config';
defineOptions({
	name: 'refuel-detail'
});

const { info, oilInfo } = defineProps({
	info: {
		type: Object,
		default: () => { }
	},
	oilInfo: {
		type: Object,
		default: () => { }
	}
});
const show = computed(() => Object.keys(oilInfo).length > 0)
const twoShow = computed(() => info.oilStationProvideOilNum && info.oilType)
const oilType = computed(() => {
	return info.oilType?.split(',') || [];
});
const oilColor = (str) => {
	if (str === '汽油') {
		return ['#2DC8AD', '#049C82'];
	}
	return ['#5B8ED5', '#1160CE'];
};

const formatGunNos = (arr) => {
	const str = arr.join('、')
	return str ? str + '号油枪' : ''
}
const oilMap = {
	GASOLINE: {
		background: 'linear-gradient(270deg, rgba(226,250,246,0.00) 0%, #E2FAF6 100%)',
		btnGround: 'linear-gradient(90deg, #2DC8AD 0%, #049C82 100%)',
		name: '汽油'
	},
	DIESEL: {
		background: 'linear-gradient(270deg, rgba(233,241,252,0.00) 0%, #E9F1FC 100%)',
		btnGround: 'linear-gradient(90deg, #5B8ED5 0%, #1160CE 100%)',
		name: '柴油'
	},
	OTHER: {
		background: 'linear-gradient(270deg, rgba(235,235,235,0.00) 0%, #F5F5F5 100%)',
		btnGround: 'linear-gradient(90deg, #A1B0C4 0%, #53657C 100%)',
		name: '其他'
	}
}
</script>
<style lang="less" scoped>
.refuel {
	width: 100%;
	height: 100%;
	background-color: #fff;
	padding: 32px;
	border-radius: 16px;
}

.no-data {
	font-size: 26px;
	color: #191919;
	font-weight: 400;
}

.title {
	font-size: 32px;
	color: #191919;
	text-align: left;
	line-height: 46px;
	font-weight: 500;
}

.oils {
	margin-top: 24px;
	display: flex;
	flex-direction: column;
	row-gap: 16px;

	.item {
		border-radius: 10px;
		padding: 14px 32px 14px 18px;
		display: flex;
		align-items: center;

		.left {
			flex-shrink: 0;
			padding: 8px;
			font-size: 24px;
			color: #FFFFFF;
			font-weight: 500;
		}

		.oil-type {
			flex: 1;
			margin-left: 18px;

			&-item {
				padding: 14px 0 24px 0;
				border-bottom: 1px solid #E4E4E6;

				.head {
					span:first-child {
						font-size: 30px;
						color: #191919;
						font-weight: 500;
					}

					span:last-child {
						font-size: 32px;
						color: #FF8101;
						font-weight: 500;
						margin-left: 16px;
					}
				}

				.tag {
					border: 1px solid #D8D8D8;
					border-radius: 8px;
					padding: 5px 12px;
					font-size: 22px;
					color: #6B6B6B;
					font-weight: 500;
					margin-top: 6px;
					display: inline-block;

					span {
						margin-left: 5px;
					}
				}
			}

			&-item:first-child {
				padding-top: 0;
			}

			&-item:last-child {
				border-bottom: 0px
			}
		}
	}
}

.image {
	margin-top: 13px;
	display: flex;

	.item {
		background-image: linear-gradient(90deg, #2dc8ad 0%, #049c82 100%);
		border-radius: 8px;
		padding: 8px;
		color: #ffffff;
		margin-right: 6px;
		font-size: 24px;
	}

}

.last {
	background-image: linear-gradient(270deg,
			rgba(226, 250, 246, 0) 0%,
			#e2faf6 100%);
	border-radius: 10px;
	padding: 16px 18px;
	margin-top: 24px;
	font-size: 34px;
}
</style>
