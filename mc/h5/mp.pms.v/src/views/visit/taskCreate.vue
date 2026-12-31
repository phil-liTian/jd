<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ $route.meta.title }}</h1>
      </div>
      <div class="mg-con-box">
        <div class="title-line">新建拜访任务</div>
        <el-form :model="formData" ref="ruleFormRef" :rules="rules" label-width="156px" :inline="false" size="large" class="order-form">
          <el-form-item label="任务名称" prop="jobName">
            <el-input
              v-model="formData.jobName"
              placeholder="请输入任务名称"
              style="width: 60%"
              clearable
              maxlength="15"
              :disabled="isDisable"
              show-word-limit
            ></el-input>
          </el-form-item>
          <el-form-item label="任务执行周期" prop="time">
            <el-date-picker
              v-model="formData.time"
              type="datetimerange"
              range-separator="-"
              start-placeholder="开始时间"
              end-placeholder="结束时间"
              value-format="YYYY-MM-DD HH:mm:ss"
              :disabled="isDisable"
              :default-time="defaultTime"
              style="width: 60%"
            />
          </el-form-item>
          <el-form-item label="填写拜访要求" prop="jobContent">
            <el-input
              v-model="formData.jobContent"
              :rows="10"
              type="textarea"
              style="width: 60%"
              show-word-limit
              maxlength="1000"
              placeholder="请填写拜访要求"
              :disabled="isDisable"
            />
          </el-form-item>
          <el-form-item label="选择拜访类型" prop="visitType">
            <el-select v-model="formData.visitType" placeholder="请选择拜访类型" style="width: 60%" :disabled="isDisable">
              <el-option :value="1" label="任务拜访"></el-option>
              <el-option :value="2" label="自主拜访"></el-option>
            </el-select>
          </el-form-item>
          <el-form-item label="选择项目" prop="mallIdList" v-if="formData.visitType != 2">
            <el-cascader-v2
              :options="mallListOptions"
              v-model="formData.mallIdList"
              clearable
              filterable
              isArea
              :props="elcProps"
              width="60"
              placeholder="选择项目"
              :disabled="isDisable"
            >
            </el-cascader-v2>
          </el-form-item>
          <el-form-item label="选择集团拜访范围" prop="contractList" v-if="formData.visitType != 2">
            <el-button type="primary" plain @click="addGroupItem" :disabled="isDisable">添加</el-button>
          </el-form-item>
          <el-form-item label="" prop="groupList" v-for="(item, index) in formData.groupList" :key="item.groupId">
            <el-select-v2
              v-model="item.groupData"
              :options="groupList"
              clearable
              filterable
              placeholder="集团ID/集团名称"
              :disabled="isDisable"
              @change="groupChange($event, index)"
              style="width: 25%; margin-right: 20px"
            />
            <el-select-v2
              v-model="item.cmsUserData"
              :options="cmsUserList"
              clearable
              filterable
              placeholder="账号名称"
              @change="userChange($event, index)"
              :disabled="isDisable"
              style="width: 25%; margin-right: 20px"
            />
            <el-button type="danger" :disabled="isDisable" text @click="deleteGroupItem(index)">删除</el-button>
          </el-form-item>
          <el-form-item label="">
            <el-button
              type="primary"
              @click="submitForm(ruleFormRef)"
              v-if="checkPermission('CheckSaveVisitJob')"
              :disabled="isDisable"
              :loading="loadingSubmit"
              >提交</el-button
            >
            <el-button @click="router.go(-1)">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>
<script lang="ts" setup>
import { jobSave, jobGet } from '@/api/visit'
import elCascaderV2 from '@/components/cascaderV2/index.vue'
import { getGroupList, getCmsUserList, getMallSimListV3 } from '@/api/service/index'
import { onMounted, ref, reactive, onActivated } from 'vue'
import type { ElForm } from 'element-plus'
import { ElMessage } from 'element-plus'
import { useRoute, useRouter } from 'vue-router'
import checkPermission from '@/utils/permission'
type FormInstance = InstanceType<typeof ElForm>
type FormRules = InstanceType<typeof ElForm>
const ruleFormRef = ref<FormInstance>()
const router = useRouter()
const route = useRoute()
let mallListOptions: any = ref([])
let mallIdsAll: any = []
let groupList = reactive([])
let cmsUserList = reactive([])
let loadingSubmit = ref(false)
const defaultTime: [Date, Date] = [new Date(2000, 1, 1, 0, 0, 0), new Date(2000, 2, 1, 23, 59, 59)]
const rules = reactive({
  jobName: [{ required: true, trigger: 'blur', message: '请输入任务名称' }],
  time: [{ required: true, trigger: 'blur', message: '请选择执行周期' }],
  jobContent: [{ required: true, trigger: 'blur', message: '请填写拜访要求' }],
  visitType: [{ required: true, trigger: 'blur', message: '请选择拜访类型' }],
})
const mallTypeOptions = {
  1: '正式',
  2: '测试',
}
const elcProps = {
  multiple: true,
}
const isDisable = route.query.isDisable === 'true' // 是否不可编辑
const formData: any = reactive({
  id: route.query.id ? route.query.id : '',
  jobName: '',
  visitType: '',
  mallIdList: [],
  startTime: '',
  endTime: '',
  groupList: [],
  jobContent: '',
  time: [],
})

let choosedMallids: any = []

const getMallBriList = async () => {
  let groupIdList: any = []
  const res: any = await getMallSimListV3({ groupIdList })
  if (res.m === 1 && res.d) {
    const list = res.d?.data.filter((i) => i.mallType === 1) || []
    mallIdsAll = list
    const optAreaIds = [...new Set(list.map((m) => m.optAreaId))]
    mallListOptions.value = optAreaIds.map((f: any) => {
      let obj: any = {}
      obj.value = f
      obj.optAreaId = f
      obj.children = list
        .filter((l) => l.optAreaId === f)
        .map((m) => {
          obj.optAreaName = m.optAreaName
          obj.label = `[${m.optAreaId}]${m.optAreaName}`
          m.value = `${m.id}_${m.name}`
          m.label = `[${m.id}]${m.name}-${mallTypeOptions[m.mallType]}`
          return m
        })
      return obj
    })
    if (route.query.id) {
      jobInfoGet()
    }
  }
}
const findMallList = () => {
  formData.mallIdList = choosedMallids?.map((m) => {
    const obj = mallIdsAll.find((f) => f.id === m)
    return obj ? { optAreaId: obj.optAreaId, mallId: obj.id, value: obj.value } : {}
  })
}

// 获取拜访任务信息
const jobInfoGet = async () => {
  const res: any = await jobGet({ id: route.query.id })
  if (res.d.bizCode === 1) {
    formData.jobName = res.d.data.jobName
    formData.visitType = res.d.data.visitType
    formData.startTime = res.d.data.startTime
    formData.endTime = res.d.data.endTime
    formData.jobContent = res.d.data.jobContent
    formData.time.push(res.d.data.startTime)
    formData.time.push(res.d.data.endTime)
    choosedMallids = res.d.data.mallIdList
    formData.groupList = res.d.data.groupList ? res.d.data.groupList : []
    if (formData.groupList && formData.groupList.length > 0) {
      formData.groupList.forEach((ele) => {
        ele.cmsUserData = `${ele.cmsUserId}|${ele.cmsUserName}`
        ele.groupData = `${ele.groupId}|${ele.groupName}`
      })
    }

    console.log(formData)
    findMallList()
  }
}

// 获取经理下拉列表
const getCmsList = async () => {
  const res: any = await getCmsUserList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      cmsUserList.push({
        value: `${item.id}|${item.nickName || item.realName}`,
        label: `[${item.name}]${item.realName?.length <= 0 ? (item.nickName?.length <= 0 ? '' : item.nickName) : item.realName}`,
      })
    })
  }
}
// 获取商场数据
const getGroupData = async () => {
  const res: any = await getGroupList({})
  if (res.d.bizCode === 1) {
    const result = res.d.data || []
    result.forEach((item) => {
      groupList.push({
        value: `${item.id}|${item.name}`,
        label: `[${item.id}]${item.name}`,
      })
    })
  }
}
const groupChange = (val, index) => {
  formData.groupList[index].groupId = val.split('|')[0]
  formData.groupList[index].groupName = val.split('|')[1]
}
const userChange = (val, index) => {
  formData.groupList[index].cmsUserId = val.split('|')[0]
  formData.groupList[index].cmsUserName = val.split('|')[1]
}
const addGroupItem = () => {
  formData.groupList.push({})
}
const deleteGroupItem = (index) => {
  formData.groupList.splice(index, 1)
}
const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('success!')
      submit()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const submit = async () => {
  loadingSubmit.value = true
  let list = []
  if (formData.visitType != 2) {
    var groupIdArr = formData.groupList.map((item) => item.groupId)
    var setGroupIdArr = new Set(groupIdArr) //去重复
    var cmsUserIdArr = formData.groupList.map((item) => item.cmsUserId)
    var setCmsUserIdArr = new Set(cmsUserIdArr) //去重复
    if (setGroupIdArr.size < groupIdArr.length && setCmsUserIdArr.size < cmsUserIdArr.length) {
      ElMessage.error('拜访范围数据不可重复')
      loadingSubmit.value = false
      return
    }
    formData.mallIdList.forEach((ele) => {
      list.push(ele.mallId)
    })
  }

  var req = {
    id: formData.id,
    endTime: formData.time[1],
    groupList: formData.visitType != 2 ? JSON.parse(JSON.stringify(formData.groupList)) : [],
    jobContent: formData.jobContent,
    jobName: formData.jobName,
    mallIdList: formData.visitType != 2 ? list : [],
    startTime: formData.time[0],
    visitType: formData.visitType,
  }
  req.groupList.forEach((ele) => {
    delete ele.groupData
    delete ele.cmsUserData
  })
  console.log(req)
  const res: any = await jobSave(req)
  if (res.d.bizCode === 1) {
    ElMessage({
      message: '保存成功',
      type: 'success',
    })
    router.go(-1)
  } else {
    ElMessage.error(res.d.msg)
  }
  loadingSubmit.value = false
}

onMounted(() => {
  // 初始进入后加载数据
  getGroupData()
  getMallBriList()
  getCmsList()
})
onActivated(() => {})
</script>
<style lang="scss" scoped>
.title-line {
  font-size: 16px;
  color: #303133;
  line-height: 50px;
  border-bottom: 1px solid #e4e7ed;
  font-weight: 600;
  margin: 0 0 20px 10px;
}

.order-form {
  .el-form-item {
    width: 1000px;
    .el-select,
    .el-cascader,
    .el-select-v2,
    .el-input-number,
    .el-date-editor,
    .el-input {
      width: 100%;
    }

    .el-input-number .el-input__inner {
      text-align: left;
    }
  }
}
</style>
