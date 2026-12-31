<route lang="json">
{
  "name": "transferPage",
  "meta": {
    "auth": true,
    "title": "跳转中…"
  }
}
</route>

<template>
  <div class="transfer-page">
    <div class="transfer-page__inner">
      <el-icon class="transfer-page__icon"><Loading /></el-icon>
      <p class="transfer-page__text">{{ tip }}</p>
      <p v-if="showRetry" class="transfer-page__retry">
        <el-button type="primary" size="small" @click="reload">刷新重试</el-button>
      </p>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onBeforeUnmount, onMounted, ref } from 'vue'
import { Loading } from '@element-plus/icons-vue'
import { GetMenu } from '@/api/auth'

// 与 App.vue 中 <BaseLayout menu-identify="/a/clyconfig"> 保持一致
const MENU_IDENTIFY = '/a/clyconfig'

const tip = ref('正在加载菜单…')
const showRetry = ref(false)

// 菜单项结构（与基座 /api/pmsn/frame/get/menu2 对齐，最多三层嵌套）
interface MenuItem {
  name: string
  url: string
  childMenuList?: MenuItem[]
}

let done = false
let timer: ReturnType<typeof setTimeout> | null = null

// 菜单 url 可能是带域名的绝对地址（如 https://mp-base.mallcoo.net/a/clyconfig/...），
// 中转页需在当前站点内跳转，剥掉域名只保留 path + search + hash；
// 若当前页 URL 带 groupId 且目标地址未自带，则一并补上（集团上下文需随跳转透传）
function toRelativeUrl(url: string): string {
  try {
    const u = new URL(url, window.location.origin)
    const currentGroupId = new URLSearchParams(window.location.search).get('groupId')
    if (currentGroupId && !u.searchParams.has('groupId')) {
      u.searchParams.set('groupId', currentGroupId)
    }
    return u.pathname + u.search + u.hash
  } catch {
    return url
  }
}

// 深度优先找到第一个 url 属于本子应用的叶子菜单（url 含 menu-identify 前缀）
function findFirstLeaf(items: MenuItem[], identify: string): MenuItem | null {
  for (const item of items) {
    if (item.url && item.url.includes(identify)) return item
    const sub = item.childMenuList?.length
      ? findFirstLeaf(item.childMenuList, identify)
      : null
    if (sub) return sub
  }
  return null
}

async function gotoFirstMenu(menuList: MenuItem[]) {
  if (done) return
  done = true
  cleanup()

  const leaf = findFirstLeaf(menuList, MENU_IDENTIFY)
  if (!leaf) {
    // 未匹配到属于本子应用的菜单：通常是无权限或未登录
    tip.value = '暂无可用菜单，请检查账号权限或登录状态'
    showRetry.value = true
    return
  }

  // 整页跳转到首个叶子菜单地址（剥掉域名在当前站点内跳转，
  // 带集团/语言等参数由目标页路由守卫补齐）
  window.location.href = toRelativeUrl(leaf.url)
}

async function loadAndGoto() {
  try {
    // 参数与基座 <mp-layout> 默认值对齐（appId=2000, siteId=57）
    const res: any = await GetMenu({
      appId: 2000,
      siteId: 57,
      shopId: 0,
      mallId: 0,
      subGroupId: 0,
    })
    const menuList: MenuItem[] = res?.d?.menuList ?? []
    if (!menuList.length) {
      done = true
      cleanup()
      tip.value = '暂无可用菜单，请检查账号权限或登录状态'
      showRetry.value = true
      return
    }
    await gotoFirstMenu(menuList)
  } catch (err) {
    console.error('[transferpage] 菜单接口请求失败:', err)
    tip.value = '菜单加载失败，请刷新重试或检查登录状态'
    showRetry.value = true
  }
}

function reload() {
  window.location.reload()
}

function cleanup() {
  if (timer) {
    clearTimeout(timer)
    timer = null
  }
}

onMounted(() => {
  // 兜底：菜单接口长时间不返回时提示
  timer = setTimeout(() => {
    if (!done) {
      tip.value = '菜单加载超时，请刷新重试或检查登录状态'
      showRetry.value = true
    }
  }, 15000)

  loadAndGoto()
})

onBeforeUnmount(cleanup)
</script>

<style scoped lang="scss">
.transfer-page {
  display: flex;
  align-items: center;
  justify-content: center;
  min-height: 60vh;

  &__inner {
    text-align: center;
    color: #909399;
  }

  &__icon {
    font-size: 32px;
    color: #409eff;
    animation: transfer-page-rotate 1.2s linear infinite;
  }

  &__text {
    margin: 12px 0 0;
    font-size: 14px;
  }

  &__retry {
    margin-top: 16px;
  }
}

@keyframes transfer-page-rotate {
  from {
    transform: rotate(0deg);
  }
  to {
    transform: rotate(360deg);
  }
}
</style>
