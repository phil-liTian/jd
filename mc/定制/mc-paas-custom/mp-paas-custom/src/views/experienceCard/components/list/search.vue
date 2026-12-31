<template>
	<div style="border-bottom: 1px solid #e4e7ed">
		<el-form :inline="true" :model="form" label-width="100px">
			<el-row>
				<el-col :span="8">
					<el-form-item label="可兑项目">
						<el-select v-model="form.redeemableItem" placeholder="请选择" style="width: 200px;">
							<el-option v-for="i in options" :key="i.value" :label="i.label" :value="i.value"></el-option>
						</el-select>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="活动ID">
						<el-input v-model="form.activityId" placeholder="请输入活动ID"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="活动名称">
						<el-input v-model="form.activityName" placeholder="请输入活动名称"></el-input>
					</el-form-item>
				</el-col>
				<el-col :span="8">
					<el-form-item label="活动状态">
						<el-select v-model="form.activityStatus" placeholder="请选择" style="width: 200px;">
							<el-option label="全部" value=""></el-option>
							<el-option label="待发布" :value="0"></el-option>
							<el-option label="启用" :value="1"></el-option>
							<el-option label="停用" :value="2"></el-option>
						</el-select>
					</el-form-item>
				</el-col>
				<el-col :span="12">
					<el-form-item label="发布时间">
						<el-date-picker v-model="times" type="daterange" range-separator="至" start-placeholder="开始日期"
							end-placeholder="结束日期" value-format="YYYY-MM-DD HH:mm:ss" format="YYYY-MM-DD HH:mm:ss"
							:default-time="[new Date().setHours(0, 0, 0, 0), new Date().setHours(23, 59, 59, 0)]" @change="timeChange">
						</el-date-picker>
					</el-form-item>
				</el-col>
			</el-row>
			<el-form-item>
				<el-button style="margin-left: 30px;" type="primary" round @click="onSearch">搜索</el-button>
				<el-button style="margin-left: 10px;"  round @click="onClear">重置</el-button>
			</el-form-item>
		</el-form>
	</div>
</template>
<script setup lang="ts">
const rawForm= {
	publishStartTime: '',
	publishEndTime: '',
	activityStatus:'',
	activityName:'',
	activityId:'',
	redeemableItem:''
}

const {options} = defineProps<{
	options: Array<{label:string,value:string|number}>
}>()
const form = ref({ ...rawForm })
const times = ref([])
const emit = defineEmits(['search'])
const onSearch = () => {
	emit('search',form.value)
}
const onClear = () => {
	form.value = { ...rawForm }
	times.value = []
	emit('search',form.value)
}
const timeChange = (val:any) => {
	if (val && val.length === 2) {
		form.value.publishStartTime = val[0]
		form.value.publishEndTime = val[1]
	} else {
		form.value.publishStartTime = ''
		form.value.publishEndTime = ''
	}
}

onSearch()
</script>