<template>
	<div style="border-bottom: 1px solid #e4e7ed">
		<el-form :inline="true" :model="form" label-width="100px">
			<el-row>
				<el-col :span="6">
					<el-form-item label="兑换项目" >
						<el-select v-model="form.exchangeProjectId" placeholder="请选择" style="width: 200px;">
							<el-option v-for="i in options1" :key="i.value" :label="i.label" :value="i.value"></el-option>
						</el-select>
					</el-form-item>
				</el-col>
				<el-col :span="6">
					<el-form-item label="活动">
						<el-input v-model="form.activityQuery" placeholder="请输入活动ID或活动名称" style="width: 200px;"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="6">
					<el-form-item label="用户ID">
						<el-input v-model="form.userId" placeholder="请输入用户ID" style="width: 200px;"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="6">
					<el-form-item label="用户名称">
						<el-input v-model="form.userName" placeholder="请输入用户名称" style="width: 200px;"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="6">
					<el-form-item label="用户手机号">
						<el-input v-model="form.userPhone" placeholder="请输入用户手机号" style="width: 200px;"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="6">
					<el-form-item label="参与口令">
						<el-input v-model="form.usedPassword" placeholder="请输入参与口令" style="width: 200px;"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="6">
					<el-form-item label="项目所属区域">
						<el-select v-model="form.projectRegionCode" placeholder="请选择" style="width: 200px;">
							<el-option v-for="item in options" :key="item.value" :label="item.label" :value="item.value"></el-option>
						</el-select>
					</el-form-item>
				</el-col>
				<el-col :span="6">
					<el-form-item label="兑换码">
						<el-input v-model="form.usedRedemption" placeholder="请输入用户手机号" style="width: 200px;"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="12">
					<el-form-item label="兑换时间">
						<el-date-picker v-model="times" type="daterange" range-separator="至" start-placeholder="开始日期" 
							end-placeholder="结束日期" value-format="YYYY-MM-DD HH:mm:ss" format="YYYY-MM-DD HH:mm:ss"
							:default-time="[new Date().setHours(0, 0, 0, 0), new Date().setHours(23, 59, 59, 0)]"
							@change="timeChange">
						</el-date-picker>
					</el-form-item>
				</el-col>
			</el-row>
			<el-form-item>
				<el-button style="margin-left: 30px;" type="primary" round @click="onSearch">搜索</el-button>
				<el-button style="margin-left: 10px;" round @click="onClear">重置</el-button>
			</el-form-item>
		</el-form>
	</div>
</template>
<script lang="ts" setup>
defineOptions({name: 'onSearch'})
import { innerList } from '@/api/experienceCard-api'
const rawForm = {
	userName: '',
	userPhone: '',
	activityQuery: '',
	exchangeStartTime: '',
	exchangeEndTime: '',
	exchangeProjectId:'',
	userId:'',
	usedPassword:'',
	projectRegionCode:'',
	usedRedemption:''
}
const emit = defineEmits(['search'])
const form = ref({ ...rawForm })
const queryData = ref({
    mgroupID: '',
    mallid: '',
    id: ''
})
const times = ref([])
let options:Record<string,any>[] = []
let options1:Record<string,any>[] = []
const $route = useRoute()
const timeChange = (val: any) => {
	if (val && val.length === 2) {
		form.value.exchangeStartTime = val[0]
		form.value.exchangeEndTime = val[1]
	} else {
		form.value.exchangeStartTime = ''
		form.value.exchangeEndTime = ''
	}
}
const getSelectData = async () => {
	queryData.value = $route.query as typeof queryData.value
	const { d, m } = await innerList({}, queryData.value.mgroupID)
	if (m === 1) {
		options = d.filter(i => i.orgType === 2 && i.id > 0).map(i=>({label:i.name,value:i.code}))
		options.unshift({label:'全部',value:''})
		options1 = d.filter(i => i.orgType === 3 && i.parentId > 0).map(i=>({label:i.name,value:i.code}))
		options1.unshift({label:'全部',value:''})
	}
}
const onSearch = () => {
	emit('search', form.value)
}

const onClear = () => {
	form.value = { ...rawForm }
	onSearch()
}
getSelectData()

defineExpose({
	onSearch
})
</script>