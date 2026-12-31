<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>授权管理</h1></div>
      <!-- weixin -->
      <div class="mg-con-box">
        <el-form :model="form" label-width="300px">
          <el-form-item label="微信服务号授权：">
            <el-button type="primary" plain round :icon="Search" v-show="form.isAuthorized == 1 && !form.appMallString" @click="showMpApp()">
              已绑定授权
            </el-button>
            <el-button type="primary" plain round :icon="Edit" v-show="!form.appMallString" @click="showAuthDialog_MpApp()"
              >{{ weixinContext.bindButtonName }}
            </el-button>
            <el-text v-show="form.appMallString">公众号已设置成和{{ form.appMallString }}相同。</el-text>
          </el-form-item>
        </el-form>
      </div>
      <!-- meituan -->
      <div class="mg-con-box">
        <el-form :model="formMeituan" label-width="300px" v-if="onMeituan">
          <el-form-item label="点评授权：">
            <el-button type="primary" plain round :icon="Search" v-show="formMeituan.isAuthorized == 1" @click="showMeituanApp()"> 已绑定授权 </el-button>
            <el-button type="primary" plain round :icon="Edit" @click="showAuthDialog_MeituanApp()">{{ meituanContext.bindButtonName }} </el-button>
          </el-form-item>
        </el-form>
      </div>
      <!-- taobao -->
      <div class="mg-con-box">
        <el-form :model="formTaobao" label-width="300px" v-if="onTaobao">
          <el-form-item label="淘宝开放平台授权：">
            <el-button type="primary" plain round :icon="Search" v-show="formTaobao.isAuthorized == 1" @click="showTaobaoApp()"> 已绑定授权 </el-button>
            <el-button type="primary" plain round :icon="Edit" @click="showAuthDialog_TaobaoApp()">{{ taobaoContext.bindButtonName }} </el-button>
            <el-button type="primary" plain round :icon="Delete" v-show="formTaobao.id" @click="onCancelAuthTaobaoApp()">取消授权</el-button>
          </el-form-item>
        </el-form>
      </div>
      <!-- cmbchina -->
      <div class="mg-con-box">
        <el-form :model="formCmbchina" label-width="300px" v-if="onCmbchina">
          <el-form-item label="招商开放平台商户账号：">
            <el-button type="primary" plain round :icon="Search" :disabled="!formCmbchina.appId" @click="showAuthDialog_CmbchinaApp(true)">
              {{ cmbchinaContext.infoButtonName }}
            </el-button>
            <el-button type="primary" plain round :icon="Edit" @click="showAuthDialog_CmbchinaApp(false)">编辑</el-button>
            <el-button type="primary" plain round :icon="Delete" v-show="formCmbchina.id" @click="onDelCmbchinaApp()">清除信息</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>
  </div>

  <el-dialog v-model="weixinContext.dialogVisible" title="提示" width="30%">
    <p style="text-align: center">你即将前往微信的页面进行公众号授权登录，请确认页面域名为 mp.weixin.qq.com</p>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="weixinContext.dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="jumpToAuthUrl_MpApp()">确认</el-button>
      </span>
    </template>
  </el-dialog>

  <el-dialog v-model="meituanContext.dialogVisible" title="提示" width="30%">
    <p style="text-align: center">你即将前往点评的页面进行授权登录，请确认页面域名为 dianping.com</p>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="meituanContext.dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="jumpToAuthUrl_MeituanApp()">确认</el-button>
      </span>
    </template>
  </el-dialog>

  <el-dialog v-model="taobaoContext.dialogVisible" title="提示" width="30%">
    <p style="text-align: center">你即将前往淘宝的页面进行授权登录，请确认页面域名为 taobao.com</p>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="taobaoContext.dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="jumpToAuthUrl_TaobaoApp()">确认</el-button>
      </span>
    </template>
  </el-dialog>

  <el-dialog v-model="cmbchinaContext.dialogVisible" title="招商开放平台商户账号信息" width="30%">
    <el-form :model="formCmbchina" label-width="120px">
      <el-form-item label="商户号：">
        <el-input v-model="formCmbchina.appId" required :disabled="cmbchinaContext.disabled" />
      </el-form-item>
      <el-form-item label="秘钥：">
        <el-input v-model="formCmbchina.appSecrect" required :disabled="cmbchinaContext.disabled" />
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="cmbchinaContext.dialogVisible = false">取消</el-button>
        <el-button type="primary" @click="doSaveCmbchinaApp()">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Search, Edit, Delete } from '@element-plus/icons-vue'
import { get as getMpApp, authUrl as authUrlMpApp } from '@/api/weixin/mpApp'
import { get as getMeituanApp, authUrl as authUrlMeituanApp } from '@/api/meituan/app'
import { get as getTaobaoApp, authUrl as authUrlTaobaoApp, cancelAuth as cancelAuthTaobaoApp } from '@/api/taobao/app'
import { get as getCmbchinaApp, save as saveCmbchinaApp, del as delCmbchinaApp } from '@/api/cmbchina/app'

const route = useRoute()
const router = useRouter()
const mallId = route.query.mallID
// weixin
const form: any = ref({})
const weixinContext = ref({
  dialogVisible: false,
  authUrl: '',
  bindButtonName: '',
})
// meituan
const formMeituan: any = ref({})
const meituanContext = ref({
  dialogVisible: false,
  authUrl: '',
  bindButtonName: '',
})
// taobao
const formTaobao: any = ref({})
const taobaoContext = ref({
  dialogVisible: false,
  authUrl: '',
  bindButtonName: '',
})
// cmbchina
const formCmbchina: any = ref({})
const cmbchinaContext = ref({
  dialogVisible: false,
  infoButtonName: '',
  bindButtonName: '',
  disabled: false,
})
// switch
// const onMeituan = process.env.VUE_APP_ON_MEITUAN == 'true'
// 旧美团功能不再展示
const onMeituan = false
const onTaobao = process.env.VUE_APP_ON_TAOBAO == 'true'
const onCmbchina = process.env.VUE_APP_ON_CMBCHINA == 'true'

const init = async () => {
  await initMpApp()
  if (onMeituan) {
    await initMeituanApp()
  }
  if (onTaobao) {
    await initTaobaoApp()
  }
  if (onCmbchina) {
    await initCmbchinaApp()
  }
}
init()

// --- weixin ---
async function initMpApp() {
  const res: any = await getMpApp(mallId)
  form.value = res.data || { mallId: mallId, appId: '', appMallString: '' }
  weixinContext.value.bindButtonName = form.value.isAuthorized == 1 ? '重新绑定' : '绑定授权'
}

function showMpApp() {
  const appMessage = 'AppID: ' + form.value.appId
  ElMessageBox.alert(appMessage, '绑定账号信息', {
    confirmButtonText: '确定',
  })
}

async function showAuthDialog_MpApp() {
  weixinContext.value.dialogVisible = true
  let redirectUrl = encodeURIComponent(`${location.origin}${location.pathname}/authMiddle?mallID=${mallId}`)
  const result: any = await authUrlMpApp(mallId, 1, redirectUrl)
  if (result.bizCode == 1) {
    weixinContext.value.authUrl = result.data
  } else {
    ElMessageBox.alert(result.msg)
  }
}

function jumpToAuthUrl_MpApp() {
  window.open(weixinContext.value.authUrl, '_blank')
}

// --- meituan ---
async function initMeituanApp() {
  const appResult: any = await getMeituanApp(mallId)
  formMeituan.value = appResult.data || { mallId: mallId, appId: '' }
  meituanContext.value.bindButtonName = formMeituan.value.isAuthorized == 1 ? '重新绑定' : '绑定授权'
}

function showMeituanApp() {
  const appMessage = 'BID: ' + formMeituan.value.bid
  ElMessageBox.alert(appMessage, '绑定账号信息', {
    confirmButtonText: '确定',
  })
}

async function showAuthDialog_MeituanApp() {
  meituanContext.value.dialogVisible = true
  const path = location.pathname.toLowerCase().replace('/weixin/mpapp', '/meituan/authMiddle')
  const redirectUrl = `${location.origin}${path}?mallID=${mallId}&meituan_callback=`
  const result: any = await authUrlMeituanApp(mallId, redirectUrl)
  if (result.bizCode == 1) {
    meituanContext.value.authUrl = result.data
  } else {
    ElMessageBox.alert(result.msg)
  }
}

function jumpToAuthUrl_MeituanApp() {
  window.open(meituanContext.value.authUrl, '_blank')
}

// --- taobao ---
async function initTaobaoApp() {
  const appResult: any = await getTaobaoApp(mallId)
  formTaobao.value = appResult.data || { mallId: mallId, appId: '' }
  taobaoContext.value.bindButtonName = formTaobao.value.isAuthorized == 1 ? '重新绑定' : '绑定授权'
}

function showTaobaoApp() {
  const appMessage = 'AppID: ' + formTaobao.value.taobaoUserNick
  ElMessageBox.alert(appMessage, '绑定账号信息', {
    confirmButtonText: '确定',
  })
}

async function showAuthDialog_TaobaoApp() {
  taobaoContext.value.dialogVisible = true
  const path = location.pathname.toLowerCase().replace('/weixin/mpapp', '/taobao/authMiddle')
  const redirectUrl = `${location.origin}${path}?mallID=${mallId}`
  const result: any = await authUrlTaobaoApp(mallId, redirectUrl)
  if (result.bizCode == 1) {
    taobaoContext.value.authUrl = result.data
  } else {
    ElMessageBox.alert(result.msg)
  }
}

function jumpToAuthUrl_TaobaoApp() {
  window.open(taobaoContext.value.authUrl, '_blank')
}

function onCancelAuthTaobaoApp() {
  ElMessageBox.confirm('确定取消授权吗？', '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  })
    .then(doCancelAuthTaobaoApp)
    .catch(() => {})
}

async function doCancelAuthTaobaoApp() {
  const loading = ElLoading.service({ fullscreen: true })
  try {
    const res: any = await cancelAuthTaobaoApp(mallId, formTaobao.value.id)
    if (res.bizCode != 1) {
      ElMessage.error('取消授权失败，详情：' + res.msg)
      return
    }

    ElMessage.success('取消授权成功')
    router.go(0)
  } catch (err) {
    ElMessage.error('取消授权失败，详情：' + err)
  } finally {
    loading.close()
  }
}

// --- cmbchina ---
async function initCmbchinaApp() {
  const appResult: any = await getCmbchinaApp(mallId)
  formCmbchina.value = appResult.data || { mallId: mallId, appId: '' }
  cmbchinaContext.value.infoButtonName = formCmbchina.value.appId ? '已填写' : '未填写'
}

async function showAuthDialog_CmbchinaApp(disabled: boolean) {
  cmbchinaContext.value.disabled = disabled
  cmbchinaContext.value.dialogVisible = true
}

async function doSaveCmbchinaApp() {
  const loading = ElLoading.service({ fullscreen: true })
  try {
    const res: any = await saveCmbchinaApp(formCmbchina.value)
    if (res.bizCode != 1) {
      ElMessage.error('保存失败，详情：' + res.msg)
      return
    }

    ElMessage.success('保存成功')
    router.go(0)
  } catch (err) {
    ElMessage.error('保存失败，详情：' + err)
  } finally {
    loading.close()
  }
}

function onDelCmbchinaApp() {
  ElMessageBox.confirm('确定清除信息吗？', '提示', {
    confirmButtonText: '确定',
    showCancelButton: false,
    type: 'warning',
  })
    .then(doDelCmbchinaApp)
    .catch(() => {})
}

async function doDelCmbchinaApp() {
  const loading = ElLoading.service({ fullscreen: true })
  try {
    const res: any = await delCmbchinaApp(mallId, formCmbchina.value.id)
    if (res.bizCode != 1) {
      ElMessage.error('清除失败，详情：' + res.msg)
      return
    }

    ElMessage.success('清除成功')
    router.go(0)
  } catch (err) {
    ElMessage.error('清除失败，详情：' + err)
  } finally {
    loading.close()
  }
}
</script>
