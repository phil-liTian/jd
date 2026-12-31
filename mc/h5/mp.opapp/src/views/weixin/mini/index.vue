<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar"><h1>微信小程序授权</h1></div>
      <div class="mg-con-box">
        <div class="tool">
          <el-button type="primary" plain :icon="Plus" @click="showAuthDialog()">绑定授权</el-button>
          <el-button type="primary" plain :icon="Refresh" @click="onSearch()">刷新</el-button>
        </div>
        <el-table :data="list" stripe style="width: 100%">
          <el-table-column prop="authorizer_Appid" label="AppID" />
          <el-table-column label="操作">
            <template #default="scope">
              <el-button size="small" :icon="Edit" @click="showDialog_AddServerDomain(scope.$index, scope.row)">绑定服务器域名</el-button>
              <el-button size="small" :icon="Edit" @click="showDialog_AddWebViewDomain(scope.$index, scope.row)">绑定业务域名</el-button>
            </template>
          </el-table-column>
        </el-table>
      </div>
    </div>
  </div>

  <el-dialog v-model="context.addServerDomain_DialogVisible" title="绑定服务器域名" width="50%">
    <el-form :model="formAddServerDomain" label-width="200px">
      <el-form-item label="request域名:" class="auto-break">
        {{ context.curRow.requestdomain.join().replaceAll('"', '').replaceAll('[', '').replaceAll(']', '') }}
      </el-form-item>
      <el-form-item label="socket域名:" class="auto-break">
        {{ context.curRow.wsrequestDomain.join() }}
      </el-form-item>
      <el-form-item label="upload域名:" class="auto-break">
        {{ context.curRow.uploadDomain.join() }}
      </el-form-item>
      <el-form-item label="download域名:" class="auto-break">
        {{ context.curRow.downloadDomain.join() }}
      </el-form-item>
      <el-divider />
      <el-form-item label="添加request域名:">
        <el-input v-model="formAddServerDomain.requestDomain" />
      </el-form-item>
      <el-form-item label="添加socket域名:">
        <el-input v-model="formAddServerDomain.wsrequestDomain" />
      </el-form-item>
      <el-form-item label="添加upload域名:">
        <el-input v-model="formAddServerDomain.uploadDomain" />
      </el-form-item>
      <el-form-item label="添加download域名:">
        <el-input v-model="formAddServerDomain.downloadDomain" />
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="context.addServerDomain_DialogVisible = false">取消</el-button>
        <el-button type="primary" @click="onAddServerDomain()">确认</el-button>
      </span>
    </template>
  </el-dialog>

  <el-dialog v-model="context.addWebViewDomain_DialogVisible" title="绑定业务域名" width="50%">
    <el-form :model="formAddWebViewDomain" label-width="200px">
      <el-form-item label="当前业务域名:" class="auto-break">
        {{ context.curRow.webviewDomain.join() }}
      </el-form-item>
      <el-divider />
      <el-form-item label="添加业务域名:">
        <el-input v-model="formAddWebViewDomain.domain" />
      </el-form-item>
    </el-form>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="context.addWebViewDomain_DialogVisible = false">取消</el-button>
        <el-button type="primary" @click="onAddWebViewDomain()">确认</el-button>
      </span>
    </template>
  </el-dialog>

  <el-dialog v-model="context.authDialogVisible" title="提示" width="30%">
    <p style="text-align: center">你即将前往微信的页面进行小程序授权登录，请确认页面域名为 mp.weixin.qq.com</p>
    <template #footer>
      <span class="dialog-footer">
        <el-button type="info" @click="context.authDialogVisible = false">取消</el-button>
        <el-button type="primary" @click="jumpToAuthUrl()">确认</el-button>
      </span>
    </template>
  </el-dialog>
</template>

<script lang="ts" setup>
import { ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage, ElMessageBox, ElLoading } from 'element-plus'
import { Plus, Refresh, Edit } from '@element-plus/icons-vue'
import { getList, doAddServerDomain, doAddWebViewDomain } from '@/api/weixin/miniApp'
import { authUrl } from '@/api/weixin/mpApp'

const route = useRoute()
const router = useRouter()
const mallId = route.query.mallID
const list: any = ref([])
const formAddServerDomain: any = ref({ mallId: mallId })
const formAddWebViewDomain: any = ref({ mallId: mallId })
const context: any = ref({})

const onSearch = async () => {
  const loading = ElLoading.service({ fullscreen: true, background: 'rgba(0, 0, 0, 0.8)' })
  let result: any = await getList(mallId)
  list.value = result.data || []
  list.value.forEach((t: any) => {
    t.requestdomain = t.requestdomain || []
    t.wsrequestDomain = t.wsrequestDomain || []
    t.uploadDomain = t.uploadDomain || []
    t.downloadDomain = t.downloadDomain || []
    t.webviewDomain = t.webviewDomain || []
  })
  loading.close()
}

const showDialog_AddServerDomain = async (index: number, row: any) => {
  formAddServerDomain.value.requestDomain = ''
  formAddServerDomain.value.wsrequestDomain = ''
  formAddServerDomain.value.uploadDomain = ''
  formAddServerDomain.value.downloadDomain = ''
  context.value.curRow = row
  context.value.addServerDomain_DialogVisible = true
}

const showDialog_AddWebViewDomain = async (index: number, row: any) => {
  formAddWebViewDomain.value.domain = ''
  context.value.curRow = row
  context.value.addWebViewDomain_DialogVisible = true
}

async function onAddServerDomain() {
  formAddServerDomain.value.appId = context.value.curRow.authorizer_Appid
  doAddServerDomain(formAddServerDomain.value)
    .then((res: any) => {
      if (res.bizCode == 1) {
        ElMessage.success('提交成功')
        onSearch()
      } else {
        ElMessage.error('提交失败，详情：' + res.msg)
      }
    })
    .catch((err) => {
      ElMessage.error('提交失败，详情：' + err)
    })
}

async function onAddWebViewDomain() {
  formAddWebViewDomain.value.appId = context.value.curRow.authorizer_Appid
  doAddWebViewDomain(formAddWebViewDomain.value)
    .then((res: any) => {
      if (res.bizCode == 1) {
        ElMessage.success('提交成功')
        onSearch()
      } else {
        ElMessage.error('提交失败，详情：' + res.msg)
      }
    })
    .catch((err) => {
      ElMessage.error('提交失败，详情：' + err)
    })
}

async function showAuthDialog() {
  context.value.authDialogVisible = true
  const redirectUrl = encodeURIComponent(`${location.origin}${location.pathname}/authMiddle?mallID=${mallId}`)
  const result: any = await authUrl(mallId, 2, redirectUrl)
  if (result.bizCode == 1) {
    context.value.authUrl = result.data
  } else {
    ElMessageBox.alert(result.msg)
  }
}

function jumpToAuthUrl() {
  window.open(context.value.authUrl, '_blank')
}

onSearch()
</script>

<style scoped>
.title {
  text-align: left;
  margin-bottom: 10px;
  font-size: larger;
  font-weight: bold;
}

.tool {
  text-align: left;
  margin-bottom: 10px;
}

.auto-break {
  white-space: normal;
  word-break: break-all;
}
</style>
