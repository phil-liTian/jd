<template>
	<div class="charge-box">
		<title-sm title="充电" :id="ServiceFacilities.CHARGE" />
		<div class="btn" v-if="chargeData.length > 0">
			<jt-btn type="bordered" color="#1C58A2" isround style="width: 100%; font-weight: 600" @click="handleCharge">
				<jt-icon name="icon-chongdian" style="margin-right: 12px" color="#1C58A2" size="large"></jt-icon>
				<div>前往充电</div>
			</jt-btn>
		</div>
		<!-- 有充电站信息 -->
		<template v-if="chargeData.length > 0">
			<div class="content" v-for="parent in chargeData" :key="parent.id">
				<title-sm :title="parent.stationName" :sub-title="parent.address" border />
				<div class="item" v-for="i in parent.equipmentInfos" :key="i.equipmentID">
					<div class="item-title">
						<div>{{ i.equipmentName }}</div>
						<div>{{ equipmentTypeMap[i.equipmentType] }}</div>
					</div>
					<div class="item-child" v-for="(child, idx) in i.connectorInfos" :key="idx" :style="{
						'background-image': dataMap[child.connectorType].background
					}">
						<span class="one" :style="{
							background: dataMap[child.connectorType].btnBackground
						}">{{ dataMap[child.connectorType].name }}</span>
						<!-- {{ statusMap[child.status] }} -->
						<span>空闲</span>
						<span>{{ child.useCount }}&nbsp;</span>
						<span>/ {{ child.totalCount }}</span>
					</div>
				</div>

				<!-- 底部 -->
				<div class="food">
					<div class="one-item">
						<span>充电费</span>
						<span @click="showPopup(parent.calculateFees)">计费说明 ></span>
					</div>
					<div class="two-item">
						<span>{{ currentData(parent.calculateFees).timeRange }}</span>
						<span>￥{{ currentData(parent.calculateFees).serviceRate }}/度</span>
					</div>
					<div class="three-item">
						<span>当前计费时段</span>
						<span>电费:￥{{ currentData(parent.calculateFees).electricity }}/度 |
							服务费:￥{{ currentData(parent.calculateFees).service }}/度</span>
					</div>
				</div>
			</div>
		</template>

		<!-- 无充电站信息 -->
		<div class="no-info" v-else-if="info.fastChargeQuantity > 0 || info.slowChargeQuantity > 0">
			<title-sm title="充电站" border />
			<div class="item-child"
				style="background-image: linear-gradient(270deg, rgba(226,250,246,0.00) 0%, #E2FAF6 100%);">
				<span class="one" style="background-image: linear-gradient(90deg, #2DC8AD 0%, #0CA88D 100%)">快充</span>
				<span>{{ info.fastChargeQuantity || 0 }}个</span>
			</div>
			<div class="item-child"
				style="background-image: linear-gradient(270deg, rgba(233,241,252,0.00) 0%, #E9F1FC 100%)">
				<span class="one" style="background-image: linear-gradient(90deg, #5B8ED5 0%, #1160CE 100%)">慢充</span>
				<span>{{ info.slowChargeQuantity || 0 }}个</span>
			</div>
		</div>
		<div v-else class="no-data">
			有充电服务
		</div>

	</div>

	<jt-popup v-model:show="show" position="bottom" backgroundColor="#FFFFFF" title="计费说明">
		<div class="tables">
			<div class="table-th">
				<div class="left">充电时段</div>
				<div class="right">
					<div class="right-item">
						价格<br />
						(元/度)
						<div class="right-symbol">=</div>
					</div>
					<div class="right-item">
						电费<br />(元/度)
						<div class="right-symbol">+</div>
					</div>
					<div class="right-item">服务费<br />(元/度)</div>
				</div>
			</div>
			<div class="table-list">
				<template v-for="(item, idx) in currentArr" :key="idx">
					<div class="table-item">
						<div class="left">{{ item.timeRange }}</div>
						<div class="right">
							<div class="right-item">{{ item.serviceRate }}</div>
							<div class="right-item">{{ item.electricity }}</div>
							<div class="right-item">{{ item.service }}</div>
						</div>
						<div class="tag" v-if="item.isNow">当前时段</div>
					</div>
				</template>
			</div>
		</div>
	</jt-popup>
</template>
<script setup>
import titleSm from './title-sm.vue';
import { ServiceFacilities } from '../data.config';
import { ref, computed } from 'vue';
import showToast from '@h/components/JtToast/showToast';
defineOptions({
	name: 'charge-module'
});

const { chargeData } = defineProps({
	info: {
		type: Object,
		default: () => { }
	},
	chargeData: {
		type: Array,
		default: () => []
	}
});
const show = ref(false);
const currentArr = ref([]);
const currentData = computed(() => {
	return (data) => {
		if (data && data.length > 0) {
			return data.find((i) => i.isNow) || {};
		}
		return {};
	};
})
const equipmentTypeMap = {
	1: '直流设备',
	2: '交流设备',
	3: '交直流一体设备',
	4: '无线设备',
	5: '其他'
};
const dataMap = {
	1: {
		name: '家用插座', //connectorType 对应的类型
		background:
			'inear-gradient(270deg, rgba(255,255,255,0.00) 0%, #F8EFFF 100%)',
		btnBackground: 'linear-gradient(90deg, #9F69CC 0%, #8149C1 100%)'
	},
	2: {
		name: '交流接口插座',
		background:
			'linear-gradient(270deg, rgba(226,250,246,0.00) 0%, #E2FAF6 100%)',
		btnBackground: 'linear-gradient(90deg, #2DC8AD 0%, #0CA88D 100%)'
	},
	3: {
		name: '交流接口插头',
		background:
			'linear-gradient(270deg, rgba(226,250,246,0.00) 0%, #E2FAF6 100%)',
		btnBackground: 'linear-gradient(90deg, #2DC8AD 0%, #0CA88D 100%)'
	},
	4: {
		name: '直流接口枪头',
		background:
			'linear-gradient(270deg, rgba(233,241,252,0.00) 0%, #E9F1FC 100%)',
		btnBackground: 'linear-gradient(90deg, #5B8ED5 0%, #1160CE 100%)'
	},
	5: {
		name: '无线充电座',
		background:
			'linear-gradient(270deg, rgba(241,239,238,0.00) 0%, #F1EFEE 100%)',
		btnBackground: 'linear-gradient(101deg, #C4BAB4 0%, #87847B 100%)'
	},
	6: {
		name: '其他',
		background:
			'linear-gradient(270deg, rgba(235,235,235,0.00) 0%, #F5F5F5 100%)',
		btnBackground: 'linear-gradient(90deg, #A1B0C4 0%, #53657C 100%)'
	}
};

const showPopup = (data) => {
	show.value = true;
	currentArr.value = data;
};

const handleCharge = () => {
	try {
		wx.miniProgram.navigateTo({
			url: `/views/web/index?appId=wx215704b67d86b274&path=pages/index/index&NT=true`
		});
	} catch (error) {
		console.log(error);
		showToast('当前环境不支持该功能');
	}
};
</script>
<style lang="less" scoped>
.charge-box {
	width: 100%;
	margin-top: 64px;

	.btn {
		margin-top: 16px;
		margin-bottom: 24px;
	}

	.content {
		margin-top: 16px;
		padding: 32px;
		background-color: #fff;

		.item {
			margin-top: 32px;

			.item-title {
				display: flex;
				align-items: center;

				div:nth-child(1) {
					font-size: 28px;
					color: #191919;
					font-weight: 500;
				}

				div:nth-child(2) {
					background: #ffffff;
					border: 1px solid #d8d8d8;
					border-radius: 8px;
					font-size: 22px;
					color: #6b6b6b;
					text-align: center;
					font-weight: 500;
					padding: 5px 10px;
					margin-left: 12px;
				}
			}

			.item-child {
				border-radius: 10px;
				padding: 18px;
				margin-top: 21px;
				display: flex;
				align-items: center;

				.one {
					border-radius: 8px;
					font-size: 24px;
					color: #ffffff;
					text-align: left;
					line-height: 34px;
					font-weight: 500;
					padding: 5px 32px;
				}

				span:nth-child(2) {
					font-size: 22px;
					color: #191919;
					font-weight: 500;
					margin-left: 18px;
					margin-right: 8px;
				}

				span:nth-child(3) {
					font-size: 34px;
					color: #191919;
					font-weight: 500;
				}

				span:nth-child(4) {
					font-size: 34px;
					color: #b2b2b2;
					font-weight: 400;
				}
			}
		}

		.food {
			background: #f7f7f7;
			border-radius: 10px;
			width: 100%;
			padding: 24px 18px;
			gap: 8px;
			display: flex;
			flex-direction: column;
			margin-top: 16px;

			.food-item-base {
				display: flex;
				justify-content: space-between;
				align-items: center;
			}

			.one-item {
				.food-item-base;

				span:first-child {
					font-size: 26px;
					color: #191919;
					font-weight: 500;
				}

				span:last-child {
					font-size: 24px;
					color: #6b6b6b;
					font-weight: 400;
				}
			}

			.two-item {
				.food-item-base;

				span:first-child {
					color: #191919;
					font-weight: 500;
					font-size: 30px;
				}

				span:last-child {
					font-size: 24px;
					color: #191919;
					font-weight: 400;
				}
			}

			.three-item {
				.food-item-base;

				span:first-child {
					color: #1c58a2;
					font-weight: 500;
					font-size: 22px;
				}

				span:last-child {
					font-size: 22px;
					color: #6b6b6b;
					font-weight: 400;
				}
			}
		}
	}

	.no-info {
		margin-top: 16px;
		padding: 32px;
		background-color: #fff;

		.item-child {
			border-radius: 10px;
			padding: 18px;
			margin-top: 21px;
			display: flex;
			align-items: center;

			.one {
				border-radius: 8px;
				font-size: 24px;
				color: #ffffff;
				text-align: left;
				line-height: 34px;
				font-weight: 500;
				padding: 5px 32px;
			}

			span:nth-child(2) {
				font-size: 34px;
				color: #191919;
				font-weight: 500;
				margin-left: 30px;
			}
		}
	}

	.no-data {
		font-size: 26px;
		color: #191919;
		font-weight: 400;
		margin-right: 6px;
		background-color: #fff;
		padding: 32px;
		border-radius: 16px;
	}
}

.tables {
	margin-top: 51px;

	.table-list {
		display: flex;
		flex-direction: column;
		row-gap: 16px;
	}

	.table-th {
		display: flex;
		align-items: center;
		border-radius: 10px;
		padding: 32px 22px;
		position: relative;

		.left {
			width: 30%;
			flex-shrink: 0;
			font-size: 30px;
			color: #191919;
			text-align: center;
			font-weight: 500;
		}

		.right {
			flex: 1;
			display: flex;
			align-items: center;

			&-item {
				flex: 1;
				text-align: center;
				font-size: 24px;
				color: #191919;
				font-weight: 500;
				position: relative;
			}

			&-symbol {
				position: absolute;
				right: -5%;
				top: 25%;
				font-size: 24px;
				color: #191919;
			}
		}
	}

	.table-item {
		display: flex;
		background: #f7f7f7;
		border-radius: 10px;
		padding: 32px 22px;
		position: relative;

		.left {
			width: 30%;
			flex-shrink: 0;
			font-size: 30px;
			color: #191919;
			text-align: center;
			font-weight: 500;
		}

		.left::after {
			content: '';
			width: 2px;
			height: 20px;
			display: inline-block;
			background: #e4e4e6;
			margin-left: 22px;
			position: absolute;
			top: 50%;
			transform: translateY(-50%);
		}

		.right {
			flex: 1;
			display: flex;
			align-items: center;

			&-item {
				flex: 1;
				text-align: center;
				font-size: 26px;
				color: #191919;
				font-weight: 400;
			}

			&-item:first-child {
				font-size: 30px;
				font-weight: 500;
			}
		}

		.tag {
			background: #1c58a2;
			border-radius: 8px;
			position: absolute;
			top: -25%;
			left: 0;
			transform: translateY(25%);
			padding: 3px 10px;
			font-size: 22px;
			color: #ffffff;
			font-weight: 500;
		}
	}

	.active-item {
		background: #f0f6fd;
	}
}
</style>
