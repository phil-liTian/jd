<script setup lang="ts">
import { computed, ref, watchEffect } from 'vue'
import { useWsLoginStore, LoginStatus } from '@/stores/ws'
import { useUserStore } from '@/stores/user'
import { ElMessage } from 'element-plus'
import QrCode from 'qrcode.vue'
import apis from '@/services/apis'

const loginStore = useWsLoginStore()
const userStore = useUserStore()
const visible = computed({
  get() {
    return loginStore.showLogin
  },
  set(value) {
    loginStore.showLogin = value
  },
})

const loginQrCode = computed(() => loginStore.loginQrCode)
const loginStatus = computed(() => loginStore.loginStatus)

// 本地开发模式:展示 mock 用户列表,点击直接换 token 登录
const isDev = import.meta.env.DEV
const mockUsers = isDev
  ? [
      { uid: 10001, name: '10001' },
      { uid: 10002, name: '10002' },
      { uid: 10003, name: '10003' },
      { uid: 10004, name: '10004' },
      { uid: 10005, name: '10005' },
      { uid: 10006, name: '10006' },
      { uid: 10007, name: '10007' },
      { uid: 10008, name: '10008' },
    ]
  : []
const mockLoadingUid = ref<number | null>(null)

async function mockLogin(uid: number) {
  if (mockLoadingUid.value !== null) return
  mockLoadingUid.value = uid
  try {
    const data = await apis.mockLogin(uid).send()
    if (data?.token) {
      localStorage.setItem('TOKEN', data.token)
      localStorage.setItem(
        'USER_INFO',
        JSON.stringify({ uid: data.uid, name: data.name, avatar: data.avatar }),
      )
      userStore.setIsSign(true)
      userStore.userInfo = { uid: data.uid, name: data.name, avatar: data.avatar } as any
      loginStore.showLogin = false
      // 刷新页面以触发 WS 重新连接和拉取用户详情
      window.location.reload()
    } else {
      ElMessage.error('登录失败,请检查后端 /capi/mock/public/login')
    }
  } catch (err) {
    console.warn('[mock-login] 失败', err)
    ElMessage.error('登录失败,请确认后端已启动 mock 接口')
  } finally {
    mockLoadingUid.value = null
  }
}

watchEffect(() => {
  // 打开窗口了 而且 二维码没获取,而且非登录就去获取二维码
  if (visible.value && !loginQrCode.value && !isDev) {
    loginStore.getLoginQrCode()
  }
})
</script>

<template>
  <ElDialog class="login-box-modal" :width="376" v-model="visible" center>
    <div class="login-box">
      <img class="login-logo" src="@/assets/logo.jpeg" alt="MallChat" />
      <p class="login-slogan">边聊边买,岂不快哉~</p>

      <!-- 开发模式:测试用户列表 -->
      <div v-if="isDev" class="mock-login-panel">
        <p class="mock-title">开发模式 · 选择测试用户登录</p>
        <div class="mock-user-grid">
          <div
            v-for="u in mockUsers"
            :key="u.uid"
            class="mock-user-item"
            :class="{ 'mock-user-loading': mockLoadingUid === u.uid }"
            v-loading="mockLoadingUid === u.uid"
            @click="mockLogin(u.uid)"
          >
            <div class="mock-user-avatar">
              {{ u.name.slice(0, 1) }}
            </div>
            <span class="mock-user-name">{{ u.name }}</span>
            <span class="mock-user-uid">uid: {{ u.uid }}</span>
          </div>
        </div>
        <p class="mock-tip">点击头像即可登录,无需扫码</p>
      </div>

      <!-- 生产模式:微信扫码 -->
      <template v-else>
        <div class="login-qrcode-wrapper" v-loading="!loginQrCode">
          <QrCode
            class="login-qrcode"
            v-if="loginQrCode"
            :value="loginQrCode"
            :size="328"
            :margin="5"
          />
        </div>

        <p class="login-desc" v-if="loginStatus === LoginStatus.Waiting">
          <ElIcon :size="32" class="login-desc-icon" color="var(--color-wechat)">
            <IEpSuccessFilled />
          </ElIcon>
          扫码成功~,点击"登录"继续登录
        </p>
        <p class="login-desc" v-if="loginStatus === LoginStatus.Init">
          使用「<strong class="login-desc-bold">微信</strong>」扫描二维码登录~~
        </p>
      </template>
    </div>
  </ElDialog>
</template>

<style lang="scss" src="./styles.scss" scoped />
