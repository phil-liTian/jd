<template>
  <div class="app-container">
    <div class="mg-box">
      <div class="mg-tit-bar">{{ $route.meta.title }}</div>
      <div class="mg-operation-box">
        <el-form label-width="170px" size="large">
          <h4>授权管理</h4>
          <el-form-item label="企业管家授权：" v-if="checkPermission(qyPermisstion.CancelAuth)">
            <div>
              <el-button
                v-if="!authorizeGetAuthInfo.authCorpId || !authorizeGetAuthInfo.authAgentId"
                size="default"
                type="primary"
                @click="authCorpbind"
                :disabled="isDisabled"
                >添加授权</el-button
              >
              <el-button
                v-if="authorizeGetAuthInfo.authCorpId && authorizeGetAuthInfo.authAgentId"
                size="default"
                type="primary"
                @click="authCorpUnbind"
                :disabled="isDisabled"
                >解绑授权</el-button
              >
              <div>
                <el-tag
                  v-if="authorizeGetAuthInfo.authCorpId && authorizeGetAuthInfo.authAgentId"
                  type="primary"
                  plain
                  disabled
                  style="padding: 25px 10px; line-height: 20px"
                  >企业ID：{{ authorizeGetAuthInfo.authCorpId }}<br />应用ID：{{ authorizeGetAuthInfo.authAgentId }}
                </el-tag>
              </div>
            </div>
          </el-form-item>
          <el-form-item label="会话存档配置：" v-if="checkPermission(qyPermisstion.MsgAuditEditConfig)">
            <el-button type="primary" size="default" @click="gotoConfig" :disabled="isDisabled">去配置</el-button>
          </el-form-item>
        </el-form>
      </div>
    </div>

    <el-dialog title="企业微信绑定" v-model="showBindModel" width="500px">
      <div>使用企微管理员账号，扫码授权企业微信服务商待开发</div>
      <div style="margin-top: 20px; text-align: center">
        <img :src="codeUrl" width="255" height="255" alt="" />
      </div>
    </el-dialog>

    <el-dialog title="企业管家解绑授权" v-model="unBindModel" width="500px">
      <div>确认是否解绑授权</div>
      <template #footer>
        <span class="dialog-footer">
          <el-button @click="unBindModel = false">取消</el-button>
          <el-button type="primary" @click="unBind">解绑</el-button>
        </span>
      </template>
    </el-dialog>
  </div>
</template>

<script lang="ts" setup>
import { onMounted, ref, reactive, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { ElMessage } from 'element-plus'
import { AuthorizeCancelAuth, AuthorizeGetAuthInfo } from '@/api/wecom/authorize'
import config from '@/utils/config'

const route = useRoute()
const use_Router = useRouter()
const cbId = ref(route.query.cbId || 0) // 品牌Id
const mallID = ref(route.query.mallID || route.query.cbId || 0)
const showBindModel = ref(false)
const unBindModel = ref(false)
const isDisabled = ref(false) // 是否禁用
const codeUrl = computed(() => {
  if (config.mpHost.indexOf('-t') > 0) {
    return '/@pic/sp_mall/73e4ob39-793d-4e21-8586-2f5c8e111d41.png' // 测试应用企微码
  } else {
    return '/@pic/sp_mall/78c57581-e2a3-4c13-9a10-0be768eefce0.png' // 正式应用企微码
  }
})
let authorizeGetAuthInfo: any = reactive({})

const getAuthorizeGetAuthInfo = async () => {
  let res: any = await AuthorizeGetAuthInfo({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    if (res.data) {
      isDisabled.value = res.data.type == 1 // 如果是集团层配置，禁用配置按钮
      Object.assign(authorizeGetAuthInfo, res.data)
    }
  }
}

const authCorpUnbind = () => {
  if (isDisabled.value) return
  unBindModel.value = true
}

const authCorpbind = () => {
  if (isDisabled.value) return
  showBindModel.value = true
}

const unBind = async () => {
  const res: any = await AuthorizeCancelAuth({
    mallId: mallID.value,
  })
  if (res.bizCode === 1) {
    ElMessage.success('解绑成功')
    unBindModel.value = false
    getAuthorizeGetAuthInfo()
  }
}

const gotoConfig = () => {
  use_Router.push({
    path: '/a/wecom/msgAudit/config',
    query: cbId.value
      ? {
          cbId: mallID.value,
        }
      : {
          mallID: mallID.value,
        },
  })
}

onMounted(() => {
  getAuthorizeGetAuthInfo()
})
</script>

<style lang="scss" scoped></style>
