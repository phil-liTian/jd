<template>
  <el-dialog
    :title="'修改手机号'"
    v-model="dialogVisible"
    width="500px"
  >
    <div class="phone-change-dialog">
      <el-form ref="formRef" :model="form" :rules="rules" label-width="100px">
        <el-form-item label="原手机号">
          <span>{{ userInfoData?.User?.Mobile || '-' }}</span>
        </el-form-item>
        
        <el-form-item label="新手机号" prop="mobile">
          <div class="phone-input">
            <el-select v-model="form.areaCode" class="area-code" v-if="form.IsInternationalMobileNumber">
              <el-option
                v-for="item in areaCodeList"
                :key="item.value"
                :label="item.label"
                :value="item.value"
              />
            </el-select>
            <el-input 
              v-model="form.mobile" 
              placeholder="请输入新手机号"
              class="mobile-input"
            />
          </div>
        </el-form-item>

        <el-form-item label="验证码" prop="code">
          <div class="code-input">
            <el-input 
              v-model="form.code" 
              placeholder="请输入验证码"
              class="verify-input"
            />
            <el-button 
              type="primary" 
              :disabled="!!countdown"
              @click="handleSendCode"
            >
              {{ countdown ? `${countdown}s后重新获取` : '获取验证码' }}
            </el-button>
          </div>
        </el-form-item>
      </el-form>
    </div>
    <template #footer>
      <span class="dialog-footer">
        <el-button @click="handleClose">取消</el-button>
        <el-button type="primary" @click="handleConfirm" :loading="loading">
          确定
        </el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import { ref, computed, onBeforeUnmount, watch } from 'vue'
import { ElMessage } from 'element-plus'
import { PostSendCodeApi, PostChangeMobileApi, MallConfigGetApi } from '@/api/assist'

interface MallConfigResponse {
  IsInternationalMobileNumber: boolean;
  InternationalMobileCodeList?: Array<{
    Code: string;
    Name: string;
  }>;
}

interface ApiResponse {
  success: boolean;
  message?: string;
}

interface FormState {
  areaCode: string;
  mobile: string;
  code: string;
  IsInternationalMobileNumber: boolean;
}

defineOptions({
  name: 'PhoneChangeDialog'
})

const props = defineProps<{
  visible: boolean
  userInfoData: any
  mallID: string | number
}>()

const emit = defineEmits(['update:visible', 'success'])

const dialogVisible = computed({
  get: () => props.visible,
  set: (val) => emit('update:visible', val)
})

const formRef = ref()
const loading = ref(false)
const countdown = ref(0)
const areaCodeList = ref<{ label: string; value: string }[]>([])

interface FormState {
  areaCode: string;
  mobile: string;
  code: string;
  IsInternationalMobileNumber?: boolean;
}

const form = ref<FormState>({
  areaCode: '86',
  mobile: '',
  code: '',
  IsInternationalMobileNumber: false
})

// 手机号验证规则
const getMobileRules = (areaCode: string) => {
  // 中国大陆手机号验证规则
  if (areaCode === '86') {
    return [
      { required: true, message: '请输入新手机号', trigger: 'blur' },
      { pattern: /^1[3-9]\d{9}$/, message: '请输入正确的手机号', trigger: 'blur' }
    ]
  }
  // 其他国家/地区手机号验证规则
  return [
    { required: true, message: '请输入新手机号', trigger: 'blur' },
    { pattern: /^\d{5,15}$/, message: '请输入5-15位数字的手机号', trigger: 'blur' }
  ]
}

// 动态验证规则
const rules = computed(() => ({
  mobile: getMobileRules(form.value.areaCode),
  code: [
    { required: true, message: '请输入验证码', trigger: 'blur' },
    { pattern: /^\d{4}$/, message: '请输入4位数字验证码', trigger: 'blur' }
  ]
}))

// 获取国际区号列表
const getAreaCodes = async () => {
  try {
    const res = await MallConfigGetApi({
      mallID: props.mallID
    })
    if (res) {
      if(res?.IsInternationalMobileNumber){
        areaCodeList.value = (res as any).InternationalMobileCodeList?.map((item: any) => ({
          label: `+(${item.Code})(${item.Name})`,
          value: item.Code
        })) || []
      }
      form.value.IsInternationalMobileNumber = res?.IsInternationalMobileNumber
    }
  } catch (error) {
    console.error('获取国际区号失败:', error)
  }
}

// 发送验证码
const handleSendCode = async () => {
  if (!form.value.mobile) {
    ElMessage.warning('请输入新手机号')
    return
  }

  // 使用相同的验证规则
  const mobileRules = getMobileRules(form.value.areaCode)
  const isValid = mobileRules.every(rule => {
    if (rule.pattern) {
      return rule.pattern.test(form.value.mobile)
    }
    return true
  })

  if (!isValid) {
    ElMessage.warning('请输入正确的手机号')
    return
  }

  // 检查必要参数
  if (!props.mallID || !props.userInfoData?.User?.ID) {
    ElMessage.error('缺少必要参数，请刷新页面重试')
    return
  }

  try {
    const res = await PostSendCodeApi({
      mallID: props.mallID,
      userId: props.userInfoData?.User?.ID,
      mobile: form.value.mobile,
      areaCode: form.value.areaCode
    })

    // 根据返回结果处理
    if (res?.m==1) {
      ElMessage.success('验证码发送成功')
      // 开始倒计时前先清除可能存在的倒计时
      clearCountdown()
      // 开始新的倒计时
      countdown.value = 60
      countdownTimer = window.setInterval(() => {
        if (countdown.value > 0) {
          countdown.value--
        } else {
          clearCountdown()
        }
      }, 1000)
    }
  } catch (error: any) {
    console.error('发送验证码失败:', error)
  }
}

// 确认修改
const handleConfirm = async () => {
  if (!formRef.value) return
  
  try {
    // 表单验证
    await formRef.value.validate()
    loading.value = true

    // 检查必要参数
    if (!props.mallID || !props.userInfoData?.User?.ID) {
      ElMessage.error('缺少必要参数，请刷新页面重试')
      return
    }
    
    // 调用修改手机号接口
    const res = await PostChangeMobileApi({
      mallID: props.mallID,
      userID: props.userInfoData?.User?.ID,
      mobile: form.value.mobile,
      vCode: form.value.code
    })

    // 根据返回结果处理
    if (res) {
      ElMessage.success('手机号修改成功')
      // 将新手机号赋值到父组件的搜索框并触发查询
      emit('success', {
        searchType: 1, // 1 表示手机号搜索
        searchKey: form.value.mobile
      })
      handleClose()
    }
  } catch (error: any) {
    console.error('修改手机号失败:', error)
  } finally {
    loading.value = false
  }
}

// 关闭弹框
const handleClose = () => {
  // 清除倒计时
  clearCountdown()
  
  // 重置表单数据
  form.value = {
    areaCode: '86',
    mobile: '',
    code: ''
  }
  
  // 重置表单验证状态
  if (formRef.value) {
    formRef.value.resetFields()
  }
  
  // 关闭弹窗
  dialogVisible.value = false
  
  // 重置加载状态
  loading.value = false
}

// 组件挂载时获取国际区号
getAreaCodes()

// 倒计时定时器引用
let countdownTimer: number | null = null

// 清除倒计时
const clearCountdown = () => {
  if (countdownTimer) {
    window.clearInterval(countdownTimer)
    countdownTimer = null
  }
  countdown.value = 0
}

// 组件卸载前清除倒计时
onBeforeUnmount(() => {
  clearCountdown()
})

// 关闭弹窗时清除倒计时
watch(() => dialogVisible.value, (newVal) => {
  if (!newVal) {
    clearCountdown()
  }
})
</script>

<style scoped>
.phone-change-dialog {
  padding: 20px 0;
}

.phone-input {
  display: flex;
  gap: 10px;
}

.area-code {
  width: 120px;
}

.mobile-input {
  flex: 1;
}

.code-input {
  display: flex;
  gap: 10px;
}

.verify-input {
  flex: 1;
}
</style>