<!-- 营销结果 -->
<template>
	<div v-if="isUpdate">
		<base-head title="营销结果返回"></base-head>
		<div class="step">
			<div class="content">
				<div class="market_result">
					<div class="item">
						<div>营销ID：</div>
						<div>{{ tableResData?.enterId }}</div>
					</div>
					<div class="item">
						<div>营销时间：</div>
						<div>{{ tableResData?.createTime }}</div>
					</div>
					<div class="item">
						<div>小票张数：</div>
						<div>{{ tableResData?.receiptNumber }}</div>
					</div>
					<div class="item">
						<div>消费总额：</div>
						<div>{{ tableResData?.consumptionAmount | countFormat }}</div>
					</div>
					<div class="item">
						<div>营销总额：</div>
						<div>{{ tableResData?.marketingAmount | countFormat }}</div>
					</div>
					<div class="item">
						<div>营销结果：</div>
						<div :style="{ color: statusFormat(tableResData?.status).color }" @click="refresh">
							{{ statusFormat(tableResData?.status).text }}</div>
					</div>
					<div class="item" v-if="tableResData?.status !== 0">
						<div>营销日志：</div>
						<el-button type="text" style="padding: 0;" @click="showMarket('')">查看</el-button>
					</div>
					<div class="item" v-if="tableResData?.status === 1">
						<div>营销统计：</div>
						<el-button type="text" style="padding: 0;" @click="showMarket('1')">查看</el-button>
					</div>
				</div>
				<div class="bottom-btns">
					<el-button type="primary" style="margin-right: 10px;width: 80px;" round
						@click="$emit('toList')">返回列表</el-button>
					<el-button type="primary" style="width: 80px;" plain round :disabled="resetIfs"
						@click="$emit('reEnter')">重新录入</el-button>
				</div>
			</div>
		</div>
	</div>
</template>
<script>
import baseHead from '../baseHead'
export default {
	components: { baseHead },
	data() {
		return {
			isDisabled: true
		}
	},
	props: {
		tableResData: {
			type: Object,
			default: () => { }
		},
		isUpdate: {
			type: Boolean,
			default: false
		}
	},
	filters: {
		countFormat(v) {
			if (!v) return v
			return Number(v).toFixed(2)
		}
	},
	computed: {
		resetIfs() {
			if(!this.tableResData || this.tableResData?.status === 1){
				return true
			}
			return false
		}
	},
	methods: {
		refresh() {
			if (!this.tableResData || this.tableResData?.status === 4) {
				$emit('refresh')
			}
		},
		statusFormat(status) {
			if (!status) return {
				text: '刷新',
				color: '#e3f1ff'
			}
			const map = {
				1: {
					text: '营销成功',
					color: 'green'
				},
				// 2: {
				// 	text: '营销失败',
				// 	color: 'red'
				// },
				// 3: {
				// 	text: '累计中',
				// 	color: ''
				// },
				// 4: {
				// 	text: '',
				// 	color: ''
				// },
				0: {
					text: '保存失败',
					color: 'red'
				}
			}
			const defineStatus = {
					text: '营销失败',
					color: 'red'
			}
			return map[status] || defineStatus
		},
		showMarket(type) {
			this.$emit('showMarket', type)
		}
	}
}
</script>
<style lang="scss" scoped>
@import '../../addReceipt/index.scss';

.market_result {
	width: 100%;

	.item {
		width: 100%;
		display: flex;
		margin-bottom: 15px;

		div:first-child {
			width: 120px;
			text-align: right;
		}
	}
}
</style>
