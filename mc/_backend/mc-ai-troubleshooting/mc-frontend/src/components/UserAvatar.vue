<script setup lang="ts">
import { inject } from 'vue'
import { useAuthStore } from '../stores/auth'
import { ElMessageBox } from 'element-plus'

const auth = useAuthStore()
// App.vue provide('openSettings', (tab?)=>void)；两处头像（顶部 header / 排障页侧边栏 footer）共用
const openSettings = inject<(tab?: string) => void>('openSettings', () => {})

async function handleLogout() {
  await ElMessageBox.confirm('确认退出登录？', '提示', { type: 'warning' })
  auth.logout()
}
const onCmd = (cmd: string) => {
  if (cmd === 'settings') openSettings('general')
  else if (cmd === 'logout') handleLogout()
}
</script>

<template>
  <el-dropdown trigger="click" @command="onCmd" placement="bottom-end">
    <div class="avatar-wrap">
      <el-avatar :size="32" :src="auth.currentUser?.avatar || undefined" />
      <span class="avatar-name">{{ auth.displayName() }}</span>
    </div>
    <template #dropdown>
      <el-dropdown-menu>
        <el-dropdown-item command="settings">设置</el-dropdown-item>
        <el-dropdown-item command="logout" divided>退出登录</el-dropdown-item>
      </el-dropdown-menu>
    </template>
  </el-dropdown>
</template>

<style scoped>
.avatar-wrap {
  display: flex; align-items: center; gap: 8px;
  cursor: pointer; padding: 6px 8px; border-radius: 8px;
}
.avatar-wrap:hover { background: var(--el-fill-color-light); }
.avatar-name {
  color: var(--el-text-color-primary); font-size: 14px;
  overflow: hidden; text-overflow: ellipsis; white-space: nowrap; max-width: 120px;
}
</style>
