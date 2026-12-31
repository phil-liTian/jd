<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form :disabled="fixType === 'readonly'" ref="formDataRef" :model="formData" :rules="formDataRules" label-width="160px" size="large">
          <h4>基础配置：</h4>
          <el-form-item label="任务名称：" prop="jobName">
            <el-input class="wd-515" maxlength="15" show-word-limit v-model.trim="formData.jobName" clearable placeholder="不对外展示，仅用于活动类型" />
          </el-form-item>
          <el-form-item label="任务周期：" prop="jobCycle">
            <el-radio-group v-model="formData.jobCycle">
              <el-radio :disabled="isDisabled" :label="1">永久有效</el-radio>
              <el-radio :disabled="isDisabled" :label="2">自定义时间有效</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="任务有效时间：" required v-if="formData.jobCycle == 2">
            <el-col :span="12">
              <div class="wd-515">
                <el-date-picker
                  style="width: 100%"
                  :disabled="isDisabled"
                  v-model="createTimeValue"
                  format="YYYY-MM-DD HH:mm:ss"
                  value-format="YYYY-MM-DD HH:mm:ss"
                  type="datetimerange"
                  range-separator="-"
                  start-placeholder="开始时间"
                  end-placeholder="结束时间"
                />
              </div>
            </el-col>
          </el-form-item>
          <el-form-item label="任务参与对象：" prop="userIds" required>
            <el-select
              class="wd-515"
              v-model="formData.userIds"
              clearable
              filterable
              multiple
              default-first-option
              :reserve-keyword="false"
              placeholder="请选择"
            >
              <el-option v-for="(item, index) in optionsUser" :key="index" :label="item.name" :value="item.id" />
            </el-select>
          </el-form-item>
          <h4>详情配置：</h4>
          <el-form-item label="任务类型：" prop="jobType">
            <el-radio-group v-model="formData.jobType">
              <el-radio :disabled="isDisabled" :label="1">回访任务</el-radio>
              <el-radio :disabled="isDisabled" :label="2">拉新任务</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="任务方式：" prop="jobWay">
            <el-radio-group v-model="formData.jobWay">
              <el-radio :disabled="isDisabled" :label="1">入群回访</el-radio>
              <el-radio :disabled="isDisabled" :label="2">客户添加回访</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="任务通知时间：" prop="notifyDate">
            {{ formData.jobWay === 1 ? '入群后' : '客户添加后' }} &ensp;<el-input
              v-model="formData.notifyDay"
              max="365"
              min="0"
              type="number"
              style="width: 110px"
              placeholder="请输入"
            />
            &ensp;天&ensp;<el-time-picker format="HH:mm" value-format="HH:mm" v-model="formData.notifyTime" placeholder="请选择" />&ensp;进行通知
          </el-form-item>
          <el-form-item label="通知类型：" prop="notifyType">
            <el-radio-group v-model="formData.notifyType">
              <el-radio :label="1">通知联系人</el-radio>
              <el-radio :label="2">通知客户</el-radio>
            </el-radio-group>
          </el-form-item>
          <el-form-item label="" prop="" required>
            <span style="color: #666" v-if="formData.notifyType === 1">到达推送时间，将推送企微应用消息提醒发送客户联系人</span>
            <span style="color: #666" v-else
              >触发通知后，客户联系人接收群发提醒，在企微内容进行消息通知确认。
              注意同客户一天只能接收一条企微消息，客户已接收过其他私聊群发消息，该消息将推送失败。</span
            >
          </el-form-item>
          <el-form-item v-if="formData.notifyType === 1" label="通知内容：" prop="notifyContent" required>
            <el-col :span="12">
              <el-input rows="10" v-model="formData.notifyContent" maxlength="2000" show-word-limit type="textarea" placeholder="最多录入2000汉字" />
            </el-col>
          </el-form-item>
          <el-form-item v-if="formData.notifyType === 2" label="通知内容：" prop="route" required>
            <QwcustomTpl :mallId="mallID" :route="formData.route" ref="qwcustomTpl" v-if="showMsgTpl" />
          </el-form-item>
          <el-form-item>
            <el-button size="default" type="primary" @click="submitForm(formDataRef)">提交</el-button>
            <el-button size="default" type="default" @click="goBack">取消</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, watch, computed } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, dayjs } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { addTaskApi, getTaskConfitByIDApi } from '@/api/wecom/operationsManagement'
import { getConcatDownListApi } from '@/api/wecom/community'
import { useDebounce } from '@/utils/common'
import QwcustomTpl from './qwcustomTpl.vue'
const route = useRoute()
const use_Router = useRouter()
const formDataRef = ref<FormInstance>()
const taskID = ref(route.query.id || '') //编辑 复制时候有id，新增无
const mallID = ref(route.query.mallID || 0)
const fixType = ref(route.query.fixtype || '')
const qwcustomTpl = ref<any>(null)
const optionsUser: any = reactive([])
const showMsgTpl = ref(false)

// 编辑且不是复制或只读状态时禁用
const isDisabled = computed(() => {
  return taskID.value !== '' && fixType.value !== 'copy' && fixType.value !== 'readonly'
})

// 设置默认日期
const d1 = dayjs(new Date()).format('YYYY-MM-DD HH:mm:ss')
const d2 = dayjs(dayjs().add(1, 'hour')).format('YYYY-MM-DD HH:mm:ss')

const formData = reactive({
  jobName: '',
  jobCycle: 1,
  jobType: 1,
  jobStartTime: d1,
  jobEndTime: d2,
  notifyType: 1,
  jobWay: 1,
  userIds: [], //客户集合
  notifyDay: '',
  notifyTime: '',
  notifyContent: '',
  notifyDate: '',
  route: '',
})

const createTimeValue = computed({
  get() {
    if (formData.jobStartTime && formData.jobEndTime) {
      return [formData.jobStartTime, formData.jobEndTime]
    } else {
      return []
    }
  },
  set(value: any) {
    if (value?.length) {
      formData.jobStartTime = value[0]
      formData.jobEndTime = value[1]
    } else {
      formData.jobStartTime = ''
      formData.jobEndTime = ''
    }
  },
})

const validatorNotiTimes = (rule: any, value: any, callback: any) => {
  const isNull = formData.notifyDay === '' || formData.notifyTime === ''
  if (isNull) {
    callback(new Error(rule.message))
  } else {
    callback()
  }
}

const formDataRules = reactive<FormRules>({
  jobName: [{ required: true, message: '请输入任务名称', trigger: 'blur' }],
  jobCycle: [{ required: true, message: '请选择任务周期', trigger: 'change' }],
  userIds: [{ required: true, message: '请选择任务参与对象', trigger: 'change' }],
  jobType: [{ required: true, message: '请选择任务类型', trigger: 'change' }],
  jobWay: [{ required: true, message: '请选择任务方式', trigger: 'change' }],
  notifyDate: [{ required: true, message: '任务通知时间必填', trigger: 'change', validator: validatorNotiTimes }],
  notifyType: [{ required: true, message: '请选择通知类型', trigger: 'change' }],
  notifyContent: [{ required: true, message: '请输入通知内容', trigger: 'blur' }],
  route: [
    {
      validator: (rule, value, callback) => {
        if (formData.notifyType === 2 && !formData.route) {
          callback('请选择消息模板')
        }
        callback()
      },
    },
  ],
})

const submitForm = useDebounce(async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  if (formData.notifyType === 2) {
    const res = await qwcustomTpl.value.getTemplatesInfo()
    formData.route = res.m === 1 ? res.d.route : null
  }
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      submitFormData()
    } else {
      console.log('error submit!', fields)
    }
  })
})

async function submitFormData() {
  // 复制状态，保存时新增一条数据
  if (fixType.value === 'copy') {
    formData.id = 0
  }
  const res: any = await addTaskApi({
    ...formData,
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
  use_Router.go(-1)
}

//根据ID 获取活动
async function getData() {
  const res: any = await getTaskConfitByIDApi({
    id: taskID.value,
  })
  if (res.bizCode === 1) {
    let result = res.data || {}
    Object.assign(formData, result)
    showMsgTpl.value = true
  }
}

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

onMounted(() => {
  if (taskID.value) {
    getData()
  } else {
    showMsgTpl.value = true
  }
  getConcatDownListData()
})
</script>
<style lang="scss"></style>
