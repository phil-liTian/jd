<template>
  <el-container>
    <el-main>
      <el-form ref="formRef" :rules="formRules" label-width="170px" :model="formData" @submit.prevent>
        <el-form-item label="预警对象：">
          <el-radio-group v-model="type" @change="handleChangeType">
            <el-radio :value="1">手机号</el-radio>
            <el-radio :value="2">电子邮箱</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="type === 1" prop="phone" label=" " class="is-no-asterisk">
          <ul class="tag-ul">
            <li class="tag-li" v-for="(item, index) in formData.phone" :key="index">
              {{ item }}
              <span @click="handleDelete(index, 1)">删除</span>
            </li>
          </ul>
          <el-input
            v-model.trim="inputValue"
            placeholder="请输入手机号"
            clearable
            @change="handleInputChange"
            style="width: 220px; margin-bottom: 10px; margin-right: 10px"
          />
          <el-popover
            placement="bottom-start"
            width="200"
            content="若通过短信通知，必须填写运营人员手机号，若通过微信模板消息通知，首先必须关注项目微信公众号，同时填写对应的手机号。"
          >
            <template #reference>
              <Icon id="icon-info" :size="16" style="margin-bottom: 10px" />
            </template>
          </el-popover>
        </el-form-item>
        <el-form-item v-if="type === 2" label=" " prop="mail" class="is-no-asterisk">
          <ul class="tag-ul">
            <li class="tag-li" v-for="(item, index) in formData.mail" :key="index">
              {{ item }}
              <span @click="handleDelete(index, 2)">删除</span>
            </li>
          </ul>
          <el-input
            v-model.trim="inputValue"
            placeholder="请输入电子邮箱地址"
            clearable
            @change="handleInputChange"
            style="width: 220px; margin-bottom: 10px; margin-right: 10px"
          />
          <el-popover placement="bottom-start" width="200" content="若通过邮件通知，则必须填写用户电子邮箱地址。">
            <template #reference>
              <Icon id="icon-info" :size="16" style="margin-bottom: 10px" />
            </template>
          </el-popover>
        </el-form-item>
        <el-form-item label="预警渠道：" prop="msg2ResourceList">
          <el-row>
            <template v-if="formData.msg2ResourceList?.length">
              {{ msg2ResourceListStr }}
            </template>
            <el-button type="primary" link @click="showWarnMsgHandler">配置消息</el-button>
          </el-row>
        </el-form-item>
        <el-form-item label="状态：" prop="earyStatus">
          <el-radio-group v-model="formData.earyStatus">
            <el-radio :value="1">启用</el-radio>
            <el-radio :value="2">禁用</el-radio>
          </el-radio-group>
        </el-form-item>
        <el-form-item v-if="checkPermission(18)" label=" ">
          <el-button type="primary" round @click="saveSetting">保存</el-button>
        </el-form-item>
      </el-form>
    </el-main>
  </el-container>
  <Msg ref="msgRef" @confirm="warnMsgConfirm" :readonly="!checkPermission(18)"></Msg>
</template>
<script lang="ts" setup>
import { storeToRefs } from 'pinia'
import Msg from '@/components/Msg/index.vue'
import Icon from '@/components/Icon.vue'
import { type FormInstance, type FormRules } from 'element-plus'

import useGlobalStore from '@/stores/global'
const globalStore = useGlobalStore()
const { mallID } = storeToRefs(globalStore)

const route = useRoute()
const projectID = ref(route.query.projectID)
const formRef = ref<FormInstance>(null)
const msgRef = ref<InstanceType<typeof Msg> | null>(null)

const type = ref(1)
const inputValue = ref('')
provide('hideMsgTplField1', 1)

const formData = ref<any>({
  couponWarningID: 0,
  earyStatus: 2,
  mail: [],
  phone: [],
  msg2ResourceList: [],
  projectID: projectID.value,
  selectedChannel: ['msg2'],
})

const formRules = reactive<FormRules<RuleForm>>({
  phone: [
    {
      type: 'array',
      required: true,
      message: '请添加手机号',
      trigger: 'blur',
      validator: (rule, value, callback) => {
        if (type.value === 1 && !value?.length) {
          callback(new Error(rule.message))
        } else {
          callback()
        }
      },
    },
  ],
  mail: [
    {
      type: 'array',
      required: true,
      message: '请添加电子邮箱地址',
      trigger: 'blur',
      validator: (rule, value, callback) => {
        if (type.value === 2 && !value?.length) {
          callback(new Error(rule.message))
        } else {
          callback()
        }
      },
    },
  ],
  msg2ResourceList: [{ type: 'array', required: true, message: '请配置预警渠道', trigger: ['blur', 'change'] }],
})

const msg2ResourceListStr = computed(() => {
  return formData.value.msg2ResourceList
    .filter((item) => item.name !== '')
    .map((item) => item.name)
    .join('、')
})

onMounted(() => {
  getSetting()
})

const saveSetting = () => {
  submitForm(formRef.value, async () => {
    const res: any = await saveCouponStoreInventoryAlertAPI(formData.value)
    if (res.bizCode === 1) {
      ElMessage.success('保存成功')
    }
  })
}

const getSetting = async () => {
  const res: any = await getCouponStoreInventoryAlertAPI({
    projectID: projectID.value,
  })
  if (res.bizCode === 1 && res?.data) {
    const { couponWarningID, earyStatus, mail, phone, msg2ResourceList, projectID, selectedChannel } = res.data
    formData.value = {
      couponWarningID,
      earyStatus,
      mail,
      phone,
      msg2ResourceList,
      projectID,
      selectedChannel,
    }
    if (phone?.length) {
      type.value = 1
    }
    if (mail?.length) {
      type.value = 2
    }
  }
}

const showWarnMsgHandler = async () => {
  // 如果是新增的营销计划，新获取营销数据ID
  if (!formData.value.couponWarningID) {
    const res: any = await getNextCouponWarningID()
    if (res.bizCode === 1 && res.data) {
      formData.value.couponWarningID = res.data.routeID
    }
  }
  msgRef.value?.getData({
    mallID: mallID.value,
    eventLabel: 'Coupon_Warning_ims',
    route: `ims3_warning_${formData.value.couponWarningID}`,
  })
}

const warnMsgConfirm = (e: any) => {
  formData.value.msg2ResourceList = e.msg2ResourceList || []
  if (e.msg2ResourceList?.length) {
    formRef.value?.clearValidate('msg2ResourceList')
  }
}

const handleChangeType = (e: any) => {
  if (e === 1 && formData.value.mail.length) {
    formData.value.mail = []
  }
  if (e === 2 && formData.value.phone.length) {
    formData.value.phone = []
  }
  formRef.value?.clearValidate()
}

const handleDelete = (index, type) => {
  if (type === 1) {
    formData.value.phone.splice(index, 1)
  } else if (type === 2) {
    formData.value.mail.splice(index, 1)
  }
}

function isValidPhoneNumber(phoneNumber) {
  const regex = /^1[3-9]\d{9}$/
  return regex.test(phoneNumber)
}

function isValidEmail(email) {
  const regex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/
  return regex.test(email)
}

const handleInputChange = (value: any) => {
  if (type.value === 1) {
    if (isValidPhoneNumber(value)) {
      if (formData.value.phone.includes(value)) {
        ElMessage.error('手机号不能重复添加')
        return
      }
      formData.value.phone.push(value)
      inputValue.value = ''
      formRef.value?.clearValidate('phone')
    } else {
      ElMessage.error('手机号格式有误')
    }
  } else if (type.value === 2) {
    if (isValidEmail(value)) {
      if (formData.value.mail.includes(value)) {
        ElMessage.error('电子邮箱地址不能重复添加')
        return
      }
      formData.value.mail.push(value)
      inputValue.value = ''
      formRef.value?.clearValidate('mail')
    } else {
      ElMessage.error('电子邮箱地址格式有误')
    }
  }
}

const submitForm = async (formEl: FormInstance | undefined, callback) => {
  if (!formEl) return
  await formEl.validate((valid, fields) => {
    if (valid) {
      console.log('submit!')
      callback && callback()
    } else {
      console.log('error submit!', fields)
    }
  })
}
</script>
<style lang="scss" scoped>
.tag-ul {
  display: inline-flex;
  flex-wrap: wrap;
  .tag-li {
    min-width: 90px;
    max-width: 100%;
    line-height: 28px;
    border-radius: 20px;
    background: #e9f3ff;
    border: 1px solid #cdd6e1;
    font-size: 14px;
    color: #666;
    position: relative;
    margin-bottom: 10px;
    margin-right: 10px;
    padding: 0 8px;
    overflow: hidden;
    text-overflow: ellipsis;
    white-space: nowrap;
    cursor: pointer;
    text-align: center;
    &:hover {
      > span {
        visibility: visible;
      }
    }
    > span {
      display: flex;
      align-items: center;
      justify-content: center;
      visibility: hidden;
      position: absolute;
      top: 0;
      left: 0;
      width: 100%;
      height: 100%;
      line-height: 32px;
      -moz-border-radius: 30px;
      border-radius: 30px;
      background: #929daa;
      border: 1px solid #929daa;
      color: #fff;
      i {
        margin: 0 5px;
      }
    }
  }
}
</style>
