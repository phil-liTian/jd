<script setup lang="ts">
import { ref, onMounted } from 'vue'
import apis from '@/services/apis'

interface TestUser {
  uid: number
  name: string
}

const TEST_USERS: TestUser[] = [
  { uid: 10001, name: '10001' },
  { uid: 10002, name: '10002' },
  { uid: 10003, name: '10003' },
  { uid: 10004, name: '10004' },
  { uid: 10005, name: '10005' },
  { uid: 10006, name: '10006' },
  { uid: 10007, name: '10007' },
  { uid: 10008, name: '10008' },
]

const expanded = ref(false)
const loading = ref(false)
const currentUid = ref<number | null>(null)

onMounted(() => {
  try {
    const info = JSON.parse(localStorage.getItem('USER_INFO') || '{}')
    if (info.uid) currentUid.value = info.uid
  } catch {
    // ignore
  }
})

async function switchTo(uid: number) {
  if (loading.value) return
  loading.value = true
  try {
    const data = await apis.mockLogin(uid).send()
    if (data?.token) {
      localStorage.setItem('TOKEN', data.token)
      localStorage.setItem(
        'USER_INFO',
        JSON.stringify({ uid: data.uid, name: data.name, avatar: data.avatar }),
      )
      window.location.reload()
    }
  } catch (err) {
    console.error('[switch-account] 切换失败', err)
    alert('切换账号失败,请检查后端 /capi/mock/public/login')
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <div class="dev-account-switcher">
    <transition name="expand">
      <div v-if="expanded" class="panel">
        <div class="panel-header">切换测试账号 (dev)</div>
        <ul class="user-list">
          <li
            v-for="u in TEST_USERS"
            :key="u.uid"
            :class="{ active: u.uid === currentUid }"
            @click="switchTo(u.uid)"
          >
            <span class="uid">{{ u.uid }}</span>
            <span class="name">{{ u.name }}</span>
            <span v-if="u.uid === currentUid" class="badge">当前</span>
          </li>
        </ul>
      </div>
    </transition>
    <button class="trigger" :disabled="loading" @click="expanded = !expanded">
      {{ loading ? '...' : expanded ? '×' : '切换' }}
    </button>
  </div>
</template>

<style scoped>
.dev-account-switcher {
  position: fixed;
  right: 16px;
  bottom: 16px;
  z-index: 9999;
  font-family: -apple-system, BlinkMacSystemFont, 'PingFang SC', sans-serif;
}

.trigger {
  width: 44px;
  height: 44px;
  border-radius: 50%;
  background: #07c160;
  color: #fff;
  border: none;
  font-size: 14px;
  font-weight: 600;
  cursor: pointer;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.2);
  transition: transform 0.2s;
}
.trigger:hover:not(:disabled) {
  transform: scale(1.08);
}
.trigger:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.panel {
  position: absolute;
  right: 0;
  bottom: 54px;
  width: 180px;
  background: #fff;
  border-radius: 8px;
  box-shadow: 0 8px 24px rgba(0, 0, 0, 0.15);
  overflow: hidden;
}

.panel-header {
  padding: 8px 12px;
  font-size: 12px;
  color: #888;
  background: #f5f5f5;
  border-bottom: 1px solid #eee;
}

.user-list {
  list-style: none;
  margin: 0;
  padding: 0;
  max-height: 320px;
  overflow-y: auto;
}

.user-list li {
  display: flex;
  align-items: center;
  padding: 8px 12px;
  cursor: pointer;
  font-size: 13px;
  gap: 8px;
  transition: background 0.15s;
}
.user-list li:hover {
  background: #f0f9eb;
}
.user-list li.active {
  background: #e1f3d8;
  color: #07c160;
  font-weight: 600;
}

.uid {
  color: #999;
  font-size: 12px;
  width: 36px;
  flex-shrink: 0;
}
.name {
  flex: 1;
}
.badge {
  font-size: 10px;
  background: #07c160;
  color: #fff;
  padding: 1px 6px;
  border-radius: 8px;
}

.expand-enter-active,
.expand-leave-active {
  transition: opacity 0.18s, transform 0.18s;
}
.expand-enter-from,
.expand-leave-to {
  opacity: 0;
  transform: translateY(8px);
}
</style>
