<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="160px" size="large">
          <h4>基础配置：</h4>
          <el-form-item label="活动名称：" prop="activityName">
            <el-input class="wd-515" maxlength="15" show-word-limit v-model.trim="formData.activityName" clearable placeholder="不对外展示，仅用于活动类型" />
          </el-form-item>
          <el-form-item label="活动周期：" prop="activityCycle" required>
            <el-radio-group v-model="formData.activityCycle">
              <el-radio :label="1">单次活动</el-radio>
              <el-radio :label="2">循环活动</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="活动时间：" required>
            <el-col :span="12">
              <el-date-picker
                class="wd-515"
                v-if="formData.activityCycle === 1"
                v-model="timeS.createTimeValue"
                format="YYYY-MM-DD HH:mm:ss"
                value-format="YYYY-MM-DD HH:mm:ss"
                type="datetimerange"
                range-separator="To"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                @change="handleDateTimeChange"
              />

              <el-radio-group v-else v-model="formData.activityFrequency">
                <el-radio :label="0">每日</el-radio>
                <el-radio :label="1">每周</el-radio>
                <el-radio :label="2">每月</el-radio>
              </el-radio-group>
            </el-col>
          </el-form-item>

          <el-form-item v-if="formData.activityFrequency === 1 && formData.activityCycle === 2" prop="weekList"
            >星期：
            <el-checkbox-group v-model="formData.weekList">
              <el-checkbox v-for="item in weekDates" :key="item.id" :label="item.id">{{ item.name }}</el-checkbox>
            </el-checkbox-group>
          </el-form-item>
          <el-form-item v-if="formData.activityFrequency === 2 && formData.activityCycle === 2"
            >每月：
            <el-select
              style="width: 47%"
              v-model="formData.dayOfMonth"
              clearable
              filterable
              multiple
              default-first-option
              :reserve-keyword="false"
              placeholder="请选择"
            >
              <el-option v-for="(item, index) in daysData" :key="index" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item v-if="formData.activityCycle === 2"
            >时段：<el-col :span="12">
              <el-time-picker
                class="wd-120"
                format="HH:mm:ss"
                value-format="HH:mm:ss"
                v-model="timeS.time"
                is-range
                range-separator="-"
                start-placeholder="开始时间"
                end-placeholder="结束时间"
                @change="handleTimeChange"
            /></el-col>
          </el-form-item>
          <el-form-item label="活动展示内容：" prop="activityContent">
            <el-col :span="12">
              <el-input rows="10" v-model="formData.activityContent" maxlength="1200" show-word-limit type="textarea" placeholder="请输入活动内容" />
            </el-col>
          </el-form-item>
          <el-form-item
            v-if="pageType === 2"
            label="活动参与群："
            prop="groupModelConfigId"
            :rules="[
              {
                required: pageType === 2,
                message: '请选择活动参与群',
                trigger: 'change',
              },
            ]"
          >
            <el-button size="default" plain type="primary" @click="showWecomIframe(2)">请选择</el-button>
          </el-form-item>
          <el-form-item v-if="pageType === 2">
            <el-col :span="16">
              <el-table :data="tableData2.data" ref="multipleTable" stripe style="width: 100%; margin-bottom: 20px">
                <el-table-column label="企微群ID" width="300" prop="chatId"></el-table-column>
                <el-table-column label="企微群名称" width="200" prop="name"></el-table-column>
                <el-table-column label="群主" width="100" prop="ownerName"></el-table-column>
                <el-table-column label="群人数" min-width="180">
                  <template v-slot="scope">
                    <span>{{ scope.row.currCustomerNum }}</span>
                  </template>
                </el-table-column>
                <!-- <el-table-column label="客户备注" width="180" prop="remark"></el-table-column> -->
                <!-- <el-table-column fixed="right" label="操作" width="80">
              <template v-slot="scope">
                <el-button link type="primary" size="small" @click="deleteRow(scope.row.chatId, 2)">移除</el-button>
              </template>
            </el-table-column> -->
              </el-table>
              <div class="mg-pagination-box">
                <pagination
                  v-model:page="tableData2.pageIndex"
                  v-model:limit="tableData2.pageSize"
                  :total="tableData2.totalCount"
                  @pagination="doPagination2"
                />
              </div>
            </el-col>
          </el-form-item>
          <h4>通知配置：</h4>
          <el-form-item :label="pageType === 2 ? '是否通知群主：' : '是否通知客户联系人：'" prop="isEnableNotify">
            <el-switch v-model="formData.isEnableNotify" />
          </el-form-item>
          <el-form-item v-if="pageType === 2"> 注：开启后将通过应用消息通知群主</el-form-item>
          <el-form-item
            v-if="pageType === 1"
            label="通知客户联系人："
            prop="corpUserIds"
            :rules="[
              {
                type: 'array',
                required: pageType === 1 && formData.isEnableNotify,
                message: '请选择客户联系人',
                trigger: 'change',
              },
            ]"
          >
            <el-select
              v-model="formData.corpUserIds"
              class="wd-320"
              clearable
              filterable
              multiple
              default-first-option
              :reserve-keyword="false"
              placeholder="请选择"
            >
              <el-option v-for="item in optionsUser" :key="item.id" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <el-form-item
            label="通知内容："
            prop="notifyContent"
            :rules="[
              {
                type: 'string',
                required: formData.isEnableNotify,
                message: '请输入通知内容',
                trigger: 'blur',
              },
            ]"
          >
            <el-col :span="12">
              <el-input
                rows="10"
                v-model="formData.notifyContent"
                maxlength="2000"
                show-word-limit
                type="textarea"
                placeholder="消息将通过应用消息提醒群主，最多录入2000汉字"
              />
            </el-col>
          </el-form-item>
          <el-form-item
            label="提醒时间："
            prop="notitimes"
            :rules="[
              {
                type: 'string',
                required: formData.isEnableNotify,
                trigger: 'change',
                validator: validatorNotiTimes,
              },
            ]"
            >活动开始前 &ensp;<el-input class="wd-100" v-model="formData.notifyDay" width="30%" max="365" min="0" type="number" placeholder="请输入" />&ensp;天
            &ensp;<el-input v-model="formData.notifyHour" class="wd-100" type="number" max="24" min="0" placeholder="请输入" />&ensp;小时 &ensp;<el-input
              v-model="formData.notifyMinute"
              class="wd-100"
              max="59"
              min="0"
              type="number"
              placeholder="请输入"
            />&ensp;分钟,前进行提醒
          </el-form-item>
          <el-form-item>
            <el-button size="default" type="primary" @click="submitForm(formDataRef)">提交</el-button>
            <el-button size="default" type="default" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
  <welcome-iframe :config-data="welcomeIframeData" @confirm="handleWelcomeIframeConfirm" @cancel="handleWelcomeIframeCancel"></welcome-iframe>
</template>
<script lang="ts" setup>
import { onMounted, ref, reactive, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, dayjs } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import Pagination from '@/components/Pagination/index.vue'
import { addActiveApi, getActiveConfitByIDApi } from '@/api/wecom/operationsManagement'
import { getConcatDownListApi, getCustomerFilterGroupApi } from '@/api/wecom/community'
import welcomeIframe from '@/components/WelcomeIframe/index.vue'
import { useDebounce } from '@/utils/common'
const route = useRoute()
const use_Router = useRouter()
const formDataRef = ref<FormInstance>()
const pageType = ref(Number(route.query.type) || 2) //2 群活动 1商家活动
const activeID = ref(route.query.id || '') //编辑 复制时候有id，新增无
const mallID = ref(route.query.mallID || 0)
const fixType = ref(route.query.fixtype || '')

// 设置默认日期
const d1 = dayjs(new Date()).format('YYYY-MM-DD HH:mm:ss')
const d2 = dayjs(dayjs().add(1, 'hour')).format('YYYY-MM-DD HH:mm:ss')
const t1 = dayjs(new Date()).format('HH:mm:ss')
const t2 = dayjs(dayjs().add(1, 'hour')).format('HH:mm:ss')

//开始结束日期时间
let timeS = ref({
  createTimeValue: [d1, d2],
  time: [t1, t2],
})

const formData = ref({
  activityName: '',
  activityCycle: 1,
  activityFrequency: 0,
  dayOfMonth: [],
  time: '',
  startDateTime: d1,
  endDateTime: d2,
  activityContent: '',
  weekList: [],
  corpUserIds: [], //客户集合
  groupModelConfigId: '', //群集合
  isEnableNotify: 0,
  notifyDay: '0',
  notifyHour: '0',
  notifyMinute: '0',
  notifyContent: '',
  startTime: t1,
  endTime: t2,
  notitimes: '',
  nextNotifyTime: '',
})
const validatorNotiTimes = (rule: any, value: any, callback: any) => {
  value = formData.value.notifyDay || formData.value.notifyHour || formData.value.notifyMinute
  if (value === '' && formData.value.isEnableNotify) {
    callback(new Error('请输入提醒时间'))
  } else {
    callback()
  }
}
const formDataRules = reactive<FormRules>({
  activityName: [{ required: true, message: '请输入活动名称', trigger: 'blur' }],
  activityContent: [{ required: true, message: '请输入活动展示内容', trigger: 'blur' }],
})

const weekDates = [
  { name: '星期一', id: 1 },
  { name: '星期二', id: 2 },
  { name: '星期三', id: 3 },
  { name: '星期四', id: 4 },
  { name: '星期五', id: 5 },
  { name: '星期六', id: 6 },
  { name: '星期日', id: 7 },
]
let daysData = ref([{ name: '', id: '' }])
function getdatearr() {
  let darr = []
  let i = 1
  for (let i = 1; i < 32; i++) {
    darr.push({ name: `${i}号`, id: `${i}` })
  }
  daysData.value = darr
}
const submitForm = useDebounce(async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
})
let tableData2 = reactive({
  data: [],
  pageIndex: 1,
  pageSize: 10,
  totalCount: 0,
  // listLoading: true,
})
let welcomeIframeData = reactive({})
const showWecomIframe = (type: number) => {
  let id = formData.value.groupModelConfigId
  Object.assign(welcomeIframeData, {
    id,
    businessCode: 'enterprisewx',
    businessName: '企业微信',
    iframeType: type,
  })
}
const handleWelcomeIframeConfirm = (id: any) => {
  formData.value.groupModelConfigId = id
  getData2()
}
const doPagination2 = (e: any) => {
  tableData2.pageIndex = e.page
  tableData2.pageSize = e.limit
  getData2()
}

const handleWelcomeIframeCancel = () => {
  for (let i in welcomeIframeData) {
    delete welcomeIframeData[i]
  }
  welcomeIframe.value = 0
}
// 查询群
const getData2 = async () => {
  const res: any = await getCustomerFilterGroupApi({
    customerFilterConfigId: formData.value.groupModelConfigId,
    pageIndex: tableData2.pageIndex,
    pageSize: tableData2.pageSize,
  })

  if (res.bizCode === 1) {
    const result = res.data?.data ? res.data.data : []
    const totalCount = res.data?.totalCount ? res.data.totalCount : 0
    result.forEach((item: any) => {
      if (item.followUsers) {
        item.followUsersText = item.followUsers.map((item: any) => item.corpUserName).join('；')
      } else {
        item.followUsersText = ''
      }
      if (!item.currCustomerNum) {
        item.currCustomerNum = 0
      }
      if (!item.maxCustomerNum) {
        item.maxCustomerNum = 500
      }
    })
    tableData2.data = result
    tableData2.totalCount = totalCount
  } else {
    tableData2.data = []
    tableData2.totalCount = 0
  }
}
async function submitFormData() {
  formData.value.isEnableNotify = formData.value.isEnableNotify ? 1 : 0
  const res: any = await addActiveApi({
    id: fixType.value == 'copy' ? 0 : activeID.value,
    ...formData.value,
    activityType: pageType.value,
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    ElMessage({
      message: '操作成功',
      type: 'success',
    })
    // 返回列表
    goBack()
  } else {
    ElMessage({
      message: '操作成功，请重试！',
      type: 'error',
    })
  }
}
const goBack = () => {
  use_Router.push({
    path: `activityManage`,
    query: {
      mallID: mallID.value,
      type: pageType.value,
    },
  })
}
onMounted(() => {
  //获取月号
  getdatearr()
  if (activeID.value !== '') {
    getData()
  }
  if (pageType.value === 1) {
    getConcatDownListData()
  }
})

//根据ID 获取活动
async function getData() {
  const res: any = await getActiveConfitByIDApi({
    id: activeID.value,
  })
  if (res.bizCode === 1) {
    let result = res.data
    result.weekList = result.weekList ? result.weekList : []
    result.notitimes = result.notifyDay || result.notifyHour || result.notifyMinute
    result.isEnableNotify = result.isEnableNotify === 1
    formData.value = result
    if (result.startDateTime) {
      timeS.value.createTimeValue = [result.startDateTime, result.endDateTime]
    } else {
      timeS.value.createTimeValue = []
    }
    if (result.startTime) {
      timeS.value.time = [result.startTime, result.endTime]
    } else {
      timeS.value.time = []
    }
    if (result?.groupModelConfigId > 0) {
      getData2()
    }
  }
}

const handleDateTimeChange = (value: any) => {
  if (value.length) {
    formData.value.startDateTime = value[0]
    formData.value.endDateTime = value[1]
  } else {
    formData.value.startDateTime = ''
    formData.value.endDateTime = ''
  }
}

const handleTimeChange = (value: any) => {
  if (value.length) {
    formData.value.startTime = value[0]
    formData.value.endTime = value[1]
  } else {
    formData.value.startTime = ''
    formData.value.endTime = ''
  }
}

let optionsUser: any = reactive([])
// 获取客户联系人下拉列表
const getConcatDownListData = async () => {
  const res: any = await getConcatDownListApi({
    mallId: mallID.value,
  })
  if (res.bizCode === 1 && res.data) {
    const result = res.data.map((item: any) => {
      return {
        id: item.qywxUserId,
        name: item.name,
      }
    })
    Object.assign(optionsUser, result)
  }
}
</script>
<style lang="scss"></style>
