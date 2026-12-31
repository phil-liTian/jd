<template>
	<div>
		<el-form ref="form" :inline="true" :model="form" label-width="100px">
			<el-row>
				<el-col :span="8">
					<el-form-item label="手机号">
						<el-input v-model="form.mobile" placeholder="请输入手机号" style="width: 200px;"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="会员卡号">
						<el-input v-model="form.cardNo" style="width: 200px;" placeholder="请输入会员卡号"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="礼宾台">
						<el-select v-model="form.conciergeId" placeholder="请选择" style="width: 200px;">
							<el-option label="全部" value=""></el-option>
							<el-option v-for="item in conciergeIdsOptions" :label="item.label" :value="item.value"
								:key="item.value"></el-option>
						</el-select>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="活动分类">
						<el-select v-model="form.classifyId" style="width: 200px;">
							<el-option label="全部" value=""></el-option>
							<el-option
								v-for="(item, index) in activityClassOptions"
								:key="index"
								:label="item.label"
								:value="item.value"
							>
							</el-option>
						</el-select>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="参与活动">
						<el-input v-model="form.receiptActivityName" placeholder="请输入活动名称关键字" style="width: 200px;"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="消费金额">
						<el-input v-model.number="form.consumptionAmountMin" style="width: 88px;"></el-input>
						至
						<el-input v-model.number="form.consumptionAmountMax" style="width: 88px;"></el-input>

					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="是否积分">
						<el-select v-model="form.isBonus" placeholder="请选择" style="width: 200px;">
							<el-option label="全部" value=""></el-option>
							<el-option label="是" :value="true"></el-option>
							<el-option label="否" :value="false"></el-option>
						</el-select>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="店铺名称">
						<el-input v-model="form.consumptionStoreName" placeholder="请输入消费店铺" style="width: 200px;"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="是否定金单">
						<el-select v-model="form.isDepositForm" placeholder="请选择" style="width: 200px;">
							<el-option label="全部" value=""></el-option>
							<el-option label="是" :value="true"></el-option>
							<el-option label="否" :value="false"></el-option>
						</el-select>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="自领/代领">
						<el-select v-model="form.receiveType" placeholder="请选择" style="width: 200px;">
							<el-option label="全部" value=""></el-option>
							<el-option label="自领" :value="1"></el-option>
							<el-option label="代领" :value="2"></el-option>
						</el-select>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="营销状态">
						<el-select v-model="form.status" placeholder="请选择" style="width: 200px;">
							<el-option label="全部" value=""></el-option>
							<el-option label="营销成功" :value="1"></el-option>
							<el-option label="营销失败" :value="2"></el-option>
							<el-option label="未返回" :value="4"></el-option>
							<el-option label="保存失败" :value="0"></el-option>
						</el-select>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="消费时间">
						<el-date-picker v-model="times" type="datetimerange" :default-time="['00:00:00', '23:59:59']"
							range-separator="至" start-placeholder="开始日期" end-placeholder="结束日期"
							value-format="yyyy-MM-dd HH:mm:ss" format="yyyy-MM-dd HH:mm:ss" style="width: 320px;"
							@change="(v) => timeChange(v, ['consumptionStartTime', 'consumptionEndTime'])">
						</el-date-picker>
					</el-form-item>
				</el-col>
				</el-row>
				<el-row>
				<el-col :span="8">
					<el-form-item label="录入时间">
						<el-date-picker v-model="createTimes" type="datetimerange"
							:default-time="['00:00:00', '23:59:59']" range-separator="至" start-placeholder="开始日期"
							end-placeholder="结束日期" value-format="yyyy-MM-dd HH:mm:ss" format="yyyy-MM-dd HH:mm:ss"
							@change="(v) => timeChange(v, ['createStartTime', 'createEndTime'])" style="width: 320px;">
						</el-date-picker>
					</el-form-item>
				</el-col>
			</el-row>
			<el-form-item>
				<el-button style="margin-left: 100px;" type="primary" round @click="onSearch">搜索</el-button>
			</el-form-item>
		</el-form>
	</div>
</template>
<script>
import { conciergeList,classifyList } from "@/api/ifsReceipt-api";
import { mapGetters } from "vuex";
export default {
	data() {
		return {
			conciergeIdsOptions: [],
			form: {
				cardNo: '',
				mobile: '',
				receiptActivityName: '',
				// consumptionAmount: '',
				consumptionAmountMin: '',
				consumptionAmountMax: '',
				isBonus: '',
				consumptionStoreName: '',
				consumptionStartTime: '',
				consumptionEndTime: '',
				createStartTime: '',
				createEndTime: '',
				receiveType: '',
				isDepositForm: '',
				status: '',
				conciergeId: '',
				classifyId:''
			},
			times: [],
			createTimes: [],
			activityClassOptions:[]
		}
	},
	computed: {
		...mapGetters(["mallId"])
	},
	methods: {
		onSearch() {
			this.$emit('search')
		},
		timeChange(val, keys) {
			const [k1, k2] = keys
			if (!val || val.length < 2) {
				this.form[k1] = ''
				this.form[k2] = ''
				return
			}
			const [v1, v2] = val
			this.form[k1] = v1
			this.form[k2] = v2
		},
		async getConciergeList() {
			const res = await conciergeList({
				MallID: this.mallId,
				status: 1
			});
			if (res.m === 1 && res.d) {
				const { bizCode, data } = res.d;
				if (bizCode === 1) {
					this.conciergeIdsOptions = data
						? data.map(item => ({ label: item.conciergeName, value: item.id }))
						: [];
				} else {
					this.conciergeIdsOptions = [];
				}
			}
		},
		getLastThreeMonth() {
			const endDate = new Date();
			const startDate = new Date(endDate);
			startDate.setMonth(endDate.getMonth() - 3);
			startDate.setDate(endDate.getDate() + 1);
			const formatDate = (date) => {
				const year = date.getFullYear()
				const month = String(date.getMonth() + 1).padStart(2, '0')
				const day = String(date.getDate()).padStart(2, '0')
				return `${year}-${month}-${day}`
			}
			return {
				start: formatDate(startDate) + ' 00:00:00',
				end: formatDate(endDate) + ' 23:59:59'
			};
		},
		    //获取活动分类
		async getActivityClassList() {
		const {
			d: { bizCode, data }
		} = await classifyList({ status: 1 });
		if (bizCode === 1) {
			this.activityClassOptions = data.map(item => ({
			label: item.classifyName,
			value: item.id
			}));
		}
		},
	},
	mounted() {
		this.createTimes = [this.getLastThreeMonth().start, this.getLastThreeMonth().end]
		this.timeChange(this.createTimes, ['createStartTime', 'createEndTime'])
		this.onSearch()
		this.getConciergeList()
		this.getActivityClassList()
	}
}
</script>