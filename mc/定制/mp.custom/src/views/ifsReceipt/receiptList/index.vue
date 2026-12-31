<template>
	<div class="app-container" v-loading="loading">
		<div class="mg-box" v-if="!loading">
			<base-head>
				<head-search @search="search" ref="searchRef"></head-search>
			</base-head>
			<div style="padding: 20px;">
				<div style="margin-bottom: 20px;display: flex;align-items: center;">
					<div>
						<el-button type="primary" plain style="margin-right: 10px;width: 80px;"
							@click="toAdd">录入小票</el-button>
						<el-button type="primary" style="width: 80px;" plain @click="exportFile">导出</el-button>
					</div>
					<span style="margin-left: 20px;" v-show="total < 1000 && isRunTotalAmount">累计消费金额总计：<strong>{{
						totalAmount | countFormat
					}}</strong></span>
				</div>
				<el-table :data="tableData" style="width: 100%">
					<el-table-column prop="cardNo" label="会员卡号" width="160">
					</el-table-column>
					<el-table-column prop="mobile" label="手机号" width="120">
					</el-table-column>
					<el-table-column prop="conciergeName" label="礼宾台" width="120">
					</el-table-column>
					<el-table-column prop="classifyName" label="活动分类" width="120"/>
					<el-table-column prop="receiptActivityName" label="参与活动" width="160">
					</el-table-column>
					<el-table-column prop="consumptionTime" label="消费时间" width="160">
					</el-table-column>
					<el-table-column prop="consumptionAmount" label="消费金额" width="100">
						<template slot-scope="scope">
							{{ scope.row.consumptionAmount | countFormat }}
						</template>
					</el-table-column>
					<el-table-column prop="marketingAmount" label="营销金额" width="100">
						<template #header>
							营销金额
							<el-tooltip content="举例：单张小票营销金额设置为不超过10000元，用户实际小票金额如果是12500元，则系统按10000元计算营销奖励。"
								placement="top-start">
								<i class="el-icon-question" style="color: #AAAAAA"></i>
							</el-tooltip>
						</template>
						<template slot-scope="scope">
							{{ scope.row.marketingAmount | countFormat }}
						</template>
					</el-table-column>
					<el-table-column prop="consumptionStoreName" label="商户" width="120">
					</el-table-column>
					<el-table-column prop="transactionSerialNumber" label="交易流水号" width="140">
					</el-table-column>
					<el-table-column prop="pos" label="POS机号" width="80">
					</el-table-column>
					<el-table-column prop="isBonus" label="是否积分" width="80">
						<template slot-scope="scope">
							{{ scope.row.isBonus === false ? '否' : '是' }}
						</template>
					</el-table-column>
					<el-table-column prop="isDepositForm" label="是否定金单" width="90">
						<template slot-scope="scope">
							{{ scope.row.isDepositForm === false ? '否' : '是' }}
						</template>
					</el-table-column>
					<el-table-column prop="receiptUrl" label="小票" width="80">
						<template slot-scope="scope">
							<el-image v-if="scope.row.receiptUrl" style="width: 50px; height: 30px"
								:src="scope.row.receiptUrl" :preview-src-list="[scope.row.receiptUrl]"></el-image>
						</template>
					</el-table-column>
					<el-table-column prop="receiveType" label="自领/代领" width="100">
						<template slot-scope="scope">
							{{ scope.row.receiveType === 1 ? '自领' : '代领' }}
						</template>
					</el-table-column>
					<el-table-column prop="desc" label="备注" width="200">
					</el-table-column>
					<el-table-column prop="enterId" label="提交批次ID" width="200">
					</el-table-column>
					<el-table-column prop="creator" label="录入人" width="120">
					</el-table-column>
					<el-table-column prop="createTime" label="录入时间" width="160">
					</el-table-column>
					<el-table-column prop="status" label="状态" width="80" fixed="right">
						<template slot-scope="scope">
							<span :style="{ color: statusFormat(scope.row.status).color }">{{
								statusFormat(scope.row.status).text }}</span>
						</template>
					</el-table-column>
					<el-table-column label="操作" width="150" fixed="right">
						<template slot-scope="scope">
							<el-button type="text" v-if="scope.row.status === 1"
								@click="showMarket('1', scope.row)">营销统计</el-button>
							<el-button type="text" v-if="scope.row.status !== 0"
								@click="showMarket('', scope.row)">营销日志</el-button>
							<el-button type="text" @click="getList"
								v-if="!scope.row.status && scope.row.status !== 0">刷新</el-button>
							<el-button type="text" v-if="scope.row.status === 0"
								@click="delData(scope.row.id)">删除</el-button>
						</template>
					</el-table-column>
				</el-table>
				<el-pagination @current-change="handleCurrentChange" :current-page.sync="pages.pageIndex"
					:page-size="pages.pageSize" layout="total, prev, pager, next, jumper" :total="total">
				</el-pagination>
			</div>
		</div>

		<!-- 营销弹窗 -->
		<marketing :isShow.sync="marketingShow" :title="title" :url="iframeHref"></marketing>
	</div>

</template>
<script>
import baseHead from '../components/baseHead'
import headSearch from './search'
import { receiptList, exportReceiptList, deleteFailedReceipt, receiptAmount } from '@/api/ifsReceipt-api'
import { mapGetters } from 'vuex'
import marketing from '../components/marketing'
export default {
	components: { baseHead, headSearch, marketing },
	data() {
		return {
			title: '',
			iframeHref: '',
			marketingShow: false,
			loading: false,
			tableData: [],
			pages: {
				pageSize: 10,
				pageIndex: 1,
			},
			total: 0,
			totalAmount: 0,
			isRunTotalAmount: false
		}
	},
	computed: {
		...mapGetters(["mallId"]),
	},
	filters: {
		countFormat(v) {
			return Number(v).toFixed(2)
		}
	},
	methods: {
		//删除
		async delData(id) {
			await deleteFailedReceipt({ id })
			this.getList()
		},
		statusFormat(status) {
			if (!status && status != 0) return {
				text: '',
				color: ''
			}
			const map = {
				1: {
					text: '营销成功',
					color: 'green'
				},
				0: {
					text: '保存失败',
					color: 'red'
				},
				2: {
					text: '营销失败',
					color: 'red'
				},
				// 3: {
				// 	text: '累计中',
				// 	color: 'red'
				// },
				4: {
					text: '未返回',
					color: 'red'
				}
			}
			const defineStatus = {
				text: '营销失败',
				color: 'red'
			}
			return map[status] || defineStatus
		},
		//导出
		async exportFile() {
			const form = this.$refs.searchRef.form || {}
			const { d: { bizCode } } = await exportReceiptList({ pageIndex: 1, pageSize: 9999, ...form })
			if (bizCode !== 1) return
			this.$message({
				message: '导出成功',
				type: 'success'
			});
			setTimeout(() => {
				window.open(`${process.env.VUE_APP_MPHost}/Export/ExportExcelList?mallID=${this.mallId}&groupID=6`)
			}, 500)

		},
		showMarket(type, item) {
			const { planId, projectID, userId } = item
			let baseurl = `${process.env.VUE_APP_MPHost}a/ims/v2/marketingPlan`
			if (type === '1') {
				//营销统计
				this.title = '营销统计'
				const day = item.createTime ? item.createTime?.split(' ')[0] : ''
				this.iframeHref = `${baseurl}/statisticsDetailIframe?projectID=${projectID}&planID=${planId}&mallID=${this.mallId}&startDate=${day}&endDate=${day}&type=2&uid=${userId}`
			} else {
				this.title = '营销日志'
				this.iframeHref = `${baseurl}/planLogsIframe?projectID=${projectID}&planID=${planId}&type=2&uid=${userId}`
			}
			this.marketingShow = true
		},
		search() {
			this.pages.pageIndex = 1
			this.getList()
		},
		async getList() {
			const form = this.$refs.searchRef.form || {}
			const { d: { bizCode, data } } = await receiptList({ ...this.pages, ...form, effectiveNow: false })
			if (bizCode === 1) {
				this.tableData = data.data
				this.total = data.totalCount
				this.RunTotalAmount()
				this.getReceiptAmount()
			}
		},
		RunTotalAmount() {
			const form = this.$refs.searchRef?.form || {}
			const { start, end } = this.$refs.searchRef?.getLastThreeMonth() || {}
			const { createStartTime, createEndTime } = form
			let r = false
			if (start !== createStartTime || end !== createEndTime) {
				r = true
				this.isRunTotalAmount = r
				return
			}
			for (const k in form) {
				if (k === 'createStartTime' || k === 'createEndTime') continue
				if (form[k]) {
					r = true
					this.isRunTotalAmount = r
					return
				}
			}
			this.isRunTotalAmount = r
		},
		async getReceiptAmount() {
			const form = this.$refs.searchRef.form || {}
			if (this.total < 1000 && this.isRunTotalAmount) {
				const { d: { bizCode, data } } = await receiptAmount({ ...this.pages, ...form, effectiveNow: false })
				if (bizCode === 1) {
					this.totalAmount = data
				}
			}
		},
		//翻页
		handleCurrentChange(v) {
			this.pages.pageIndex = v
			this.getList()
		},
		toAdd() {
			this.$router.push({
				name: 'ifsaddReceipt',
				query: { mallid: this.mallId }
			})
		}
	}
}
</script>