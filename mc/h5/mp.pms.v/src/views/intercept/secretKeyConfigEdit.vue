<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">
        <h1>{{ isReadonly ? '密钥配置查看' : $route.meta.title }}</h1>
      </div>
      <div class="mg-search-box">
        <el-form ref="settingFormRef" :model="settingForm" :rules="settingFormRules" label-width="220px" size="large">
          <el-form-item label="ID：" prop="id" style="width: 40%">
            <el-input v-model="settingForm.id" size="default" :disabled="true" v-show="settingForm.id > 0" />
          </el-form-item>
          <el-form-item label="客户端类型：" prop="clientType" style="width: 40%">
            <el-select v-model="settingForm.clientType" size="default" :disabled="isReadonly" style="width: 100%">
              <el-option label="微信小程序" :value="1" />
              <el-option label="支付宝小程序" :value="2" />
              <el-option label="抖音小程序" :value="3" />
              <el-option label="H5" :value="4" />
              <el-option label="其他" :value="99" />
            </el-select>
          </el-form-item>
          <el-form-item label="应用ID：" prop="appId" style="width: 40%">
            <el-input v-model="settingForm.appId" size="default" :disabled="isReadonly" />
          </el-form-item>
          <el-form-item label="客户端版本号：" prop="clientVer" style="width: 40%">
            <el-input v-model="settingForm.clientVer" size="default" :disabled="isReadonly" />
          </el-form-item>
          <el-form-item label="公钥：" prop="secretKeyPub" style="width: 60%">
            <el-input v-model="settingForm.secretKeyPub" size="default" style="width: 70%" :disabled="isReadonly">
              <template #append>
                <el-button @click="generateKey('pub')" :disabled="isReadonly">自动生成</el-button>
              </template>
            </el-input>
          </el-form-item>
          <el-form-item label="私钥：" prop="secretKeyPri" style="width: 60%">
            <el-input v-model="settingForm.secretKeyPri" size="default" style="width: 70%" :disabled="isReadonly">
              <template #append>
                <el-button @click="generateKey('pri')" :disabled="isReadonly">自动生成</el-button>
              </template>
            </el-input>
          </el-form-item>
         
          <el-form-item v-if="!isReadonly">
            <el-button type="primary" @click="submit(settingFormRef)" v-if="checkPermission('businessConfigEdit')">提交</el-button>
            <el-button @click="goBack">返回</el-button>
          </el-form-item>
          <el-form-item v-else>
            <el-button @click="goBack">返回</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive } from 'vue'
import checkPermission from '@/utils/permission'
import { ElMessage, ElLoading } from 'element-plus'
import type { ElForm } from 'element-plus'
import { getSecretKeyDetailById, addOrUpdateSecretKey } from '@/api/intercept/secretKeyConfig'
import { useRoute, useRouter } from 'vue-router'

const router = useRoute()
const use_Router = useRouter()
type FormInstance = InstanceType<typeof ElForm>
const settingFormRef = ref<FormInstance>()

// 是否只读模式（查看模式）
const isReadonly = ref(false)

const settingForm = reactive({
  id:  0 as number,
  clientType: 0 as number,
  appId: '',
  clientVer: '',
  secretKeyPub: '',
  secretKeyPri: '',
  status: '正常',
  desc: '',
})

const settingFormRules = reactive({
  clientType: [{ required: true, message: '请选择客户端类型', trigger: 'change' }],
  appId: [{ required: true, message: '请输入应用ID', trigger: 'blur' }],
  clientVer: [{ required: true, message: '请输入客户端版本号', trigger: 'blur' }],
  secretKeyPub: [{ required: true, message: '请输入公钥', trigger: 'blur' }],
  secretKeyPri: [{ required: true, message: '请输入私钥', trigger: 'blur' }],
  status: [{ required: true, message: '请选择状态', trigger: 'change' }],
})

// 生成32位GUID（使用crypto.randomUUID并移除连字符）
const generateUUID = () => {
  // 检查是否支持crypto.randomUUID
  if (typeof crypto !== 'undefined' && crypto.randomUUID) {
    return crypto.randomUUID().replace(/-/g, '')
  } else {
    // 降级方案：使用Math.random()
    return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function(c) {
      const r = Math.random() * 16 | 0
      const v = c === 'x' ? r : (r & 0x3 | 0x8)
      return v.toString(16)
    }).replace(/-/g, '')
  }
}

// 生成密钥
const generateKey = (type: 'pub' | 'pri') => {
  const uuid = generateUUID()
  if (type === 'pub') {
    settingForm.secretKeyPub = uuid
  } else {
    settingForm.secretKeyPri = uuid
  }
  ElMessage.success(`已生成${type === 'pub' ? '公钥' : '私钥'}`)
}

// 返回列表页
const goBack = () => {
  use_Router.push('/a/pms2/intercept/secretKeyConfigList')
}

const submit = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      const loading = ElLoading.service({ fullscreen: true })
      try {
        // 直接提交数字类型的clientType，id转换为数字类型
        const submitData = {
          ...settingForm,
          id: settingForm.id
        }
        
        const res: any = await addOrUpdateSecretKey(submitData)
        loading.close()
        if (res.d.bizCode === 1) {
          ElMessage.success('保存成功')
          // 返回列表页
          setTimeout(() => {
            goBack()
          }, 1000)
        } else {
          ElMessage.error(res.d.msg)
        }
      } catch (error) {
        loading.close()
        ElMessage.error('保存失败')
      }
    } else {
      console.log('error submit!', fields)
    }
  })
}

const getDetailByIdClick = async () => {
  const res: any = await getSecretKeyDetailById({ id: settingForm.id })
  if (res.d.bizCode === 1) {
    const data = res.d.data
    // 后端返回的是数字类型，直接赋值
    settingForm.clientType = Number(data.clientType)
    settingForm.appId = data.appId
    settingForm.clientVer = data.clientVer
    settingForm.secretKeyPub = data.secretKeyPub
    settingForm.secretKeyPri = data.secretKeyPri
    settingForm.status = data.status || '正常'
    settingForm.desc = data.desc || ''
  } else {
    ElMessage.error(res.d.msg)
  }
}

onMounted(() => {
  // 初始进入后加载数据
  settingForm.id = Number(router.query.id) || 0 as number
  // 判断是否只读模式
  isReadonly.value = router.query.readonly === '1'

  if (settingForm.id > 0) {
    getDetailByIdClick()
  }
})
</script>