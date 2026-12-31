<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-search-box">
        <div class="session-config">
          <h3>1.开通会话存档</h3>
          <p>
            登录企业微信后台 - 管理工具 - 会话存档内容 购买和上传确认函，并提交审核；<el-link
              style="vertical-align: text-bottom"
              type="primary"
              @click="showModel = true"
              >查看详情</el-link
            >
          </p>
          <p>
            开通成功后，配置需要开启会话存档的客户账号；<el-link style="vertical-align: text-bottom" type="primary" @click="showModel1 = true"
              >查看详情</el-link
            >
          </p>

          <h3 style="margin-top: 40px">2.配置可信ip</h3>
          <p>复制 114.67.106.20;114.67.108.13;114.67.107.16 以上IP地址，并添加到企微后台「可信IP地址」中</p>

          <h3 style="margin-top: 40px">3.设置会话存档版本号和加密公钥</h3>
          <el-form ref="formDataRef" :model="formData" :rules="formDataRules" label-width="100px" size="large">
            <el-form-item label="版本号：" prop="version">
              <div>
                <el-input class="wd-320" v-model="formData.version" clearable placeholder="" />
                <p class="el-form-item--help">版本号需与企微后台配置的版本号保持一致，格式：1、2、3...</p>
              </div>
            </el-form-item>
            <el-form-item label="加密公钥：" prop="publicKey">
              <div>
                <el-button size="default" type="primary" class="" @click="handleCreate" :loading="loading">{{
                  loading ? '生成中' : formData.publicKey ? '重新生成' : '点击生成'
                }}</el-button>
                <div class="secret-box" v-if="formData.publicKey">
                  {{ formData.publicKey }}
                </div>
              </div>
            </el-form-item>
            <el-form-item>
              <el-button size="default" plain type="primary" @click="submitForm(formDataRef)">提交</el-button>
              <el-button size="default" plain type="default" @click="resetForm">取消</el-button>
            </el-form-item>
          </el-form>
        </div>
      </div>

      <el-dialog title="账号购买" v-model="showModel" width="800px">
        <div style="max-height: 60vh; overflow-y: auto">
          <div>
            <p>1.登录企业微信后台 - 管理工具 - 会话存档内容</p>
            <img src="/@pic/sp_mall/78k73720-b22d-4fbd-bd2b-13291d927874.png" alt="" style="max-width: 100%; margin-top: 10px" />
          </div>
          <div style="margin-top: 30px">
            <p>2.购买会话存档账号，版本类型-服务版</p>
            <img src="/@pic/sp_mall/76k1318f-4006-474c-a268-36a33f1c21af.png" alt="" style="max-width: 100%; margin-top: 10px" />
          </div>
        </div>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="default" @click="showModel = false">关闭</el-button>
          </span>
        </template>
      </el-dialog>

      <el-dialog title="会话存档账号配置" v-model="showModel1" width="800px">
        <div style="max-height: 60vh; overflow-y: auto">
          <div>
            <p>1.配置获取会话存档的账号</p>
            <img src="/@pic/sp_mall/72ka30a1-7635-4262-accd-e640d63a98b1.png" alt="" style="max-width: 100%; margin-top: 10px" />
          </div>
          <div style="margin-top: 30px">
            <p>注意：开启会话存档的账号需同步配置客户联系权限</p>
            <img src="/@pic/sp_mall/77k73ce6-0af0-42cb-a090-04c3ef7e3319.png" alt="" style="max-width: 100%; margin-top: 10px" />
          </div>
        </div>
        <template #footer>
          <span class="dialog-footer">
            <el-button type="default" @click="showModel1 = false">关闭</el-button>
          </span>
        </template>
      </el-dialog>
    </div>
  </div>
</template>

<script lang="ts" setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage } from 'element-plus'
import type { FormInstance, FormRules } from 'element-plus'
import { getRSASecretApi } from '@/api/wecom/service'
import { getMsgAuditConfigApi, saveUserCardTypeConfigApi } from '@/api/wecom/msgAudit'

const route = useRoute()
const use_Router = useRouter()

const mallID = ref(route.query.mallID || route.query.cbId || 0)
const showModel = ref(false)
const showModel1 = ref(false)
const loading = ref(false)

const formDataRef = ref<FormInstance>()
const formData = reactive({
  configId: 0,
  privateKey: '',
  publicKey: '',
  version: '',
})

const formDataRules = reactive<FormRules>({
  publicKey: [{ required: true, message: '请先生成加密公钥', trigger: 'change' }],
  version: [{ required: true, message: '请输入版本号', trigger: 'blur' }],
})

const submitForm = async (formEl: FormInstance | undefined) => {
  if (!formEl) return
  await formEl.validate(async (valid, fields) => {
    if (valid) {
      saveMsgAudit()
    } else {
      console.log('error submit!', fields)
    }
  })
}

const getMsgAudit = async () => {
  const res: any = await getMsgAuditConfigApi({
    mallId: mallID.value,
  })
  if (res?.bizCode === 1 && res.data) {
    Object.assign(formData, res.data)
  }
}

const saveMsgAudit = async () => {
  const res: any = await saveUserCardTypeConfigApi({
    mallId: mallID.value,
    ...formData,
  })
  if (res?.bizCode === 1) {
    ElMessage.success('提交成功')
    use_Router.go(-1)
  }
}

const handleCreate = async () => {
  loading.value = true
  const res: any = await getRSASecretApi({})
  if (res?.bizCode === 1 && res.data) {
    formData.privateKey = res.data.privateKey
    formData.publicKey = res.data.publicKey
    formDataRef.value?.clearValidate(['publicKey'])
  }
  loading.value = false
}

const resetForm = () => {
  use_Router.go(-1)
}

onMounted(() => {
  getMsgAudit()
})
</script>

<style lang="scss" scoped>
.session-config {
  padding: 0 20px;
}

.secret-box {
  background: #f4f4f4;
  padding: 15px 20px;
  border-radius: 8px;
  max-width: 100%;
  width: 650px;
  word-break: break-all;
  margin-top: 10px;
  line-height: 1.4;
  color: #666;
  white-space: pre-line;
}
</style>
