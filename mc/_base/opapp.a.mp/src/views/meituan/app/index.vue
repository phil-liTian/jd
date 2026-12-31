<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>授权管理</h1></div>
      <div class="mg-con-box">
        <el-form :model="formMeituan" label-width="300px">
          <el-form-item label="美团授权：">
            <el-button type="primary" plain round :icon="Search" v-show="formMeituan.isAuthorized == 1" @click="showMeituanApp()"> 已绑定授权 </el-button>
            <el-button type="primary" plain round :icon="Edit" @click="showAuthDialog_MeituanApp()">{{ meituanContext.bindButtonName }} </el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>

  <el-dialog v-model="meituanContext.dialogVisible" title="提示" width="30%">
    <p style="text-align: center">您即将前往美团的页面进行授权登录，请确认页面域名为 meituan.com</p>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="meituanContext.dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="jumpToAuthUrl_MeituanApp()">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Edit } from '@element-plus/icons-vue'
import { get, authUrl } from '@/api/meituan/appv2'

const route = useRoute()
const router = useRouter()
const mallId = route.query.mallID
// meituan
const formMeituan: any = ref({})
const meituanContext = ref({
  dialogVisible: false,
  authUrl: '',
  bindButtonName: '',
})

const init = async () => {
  await initMeituanApp()
}
init()

async function initMeituanApp() {
  const appResult: any = await get(mallId)
  formMeituan.value = appResult.data || { mallId: mallId, appId: '' }
  meituanContext.value.bindButtonName = formMeituan.value.isAuthorized == 1 ? '重新绑定' : '绑定授权'
}

function showMeituanApp() {
  const appMessage = '授权信息: ' + formMeituan.value.bid
  ElMessageBox.alert(appMessage, '绑定账号信息', {
    confirmButtonText: '确定',
  })
}

async function showAuthDialog_MeituanApp() {
  meituanContext.value.dialogVisible = true
  const result: any = await authUrl(mallId)
  if (result.bizCode == 1) {
    meituanContext.value.authUrl = result.data
  } else {
    ElMessageBox.alert(result.msg)
  }
}

function jumpToAuthUrl_MeituanApp() {
  window.open(meituanContext.value.authUrl, '_blank')
}
</script>
