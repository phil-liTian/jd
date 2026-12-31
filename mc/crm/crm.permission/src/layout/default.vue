<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import NavigationMenu from './NavigationMenu/index.vue'
import FirstLevelMenu from './FirstLevelMenu/index.vue'
import { User, ArrowDown, Expand, Fold } from '@element-plus/icons-vue'

defineOptions({
  name: 'DefaultLayout'
})

const router = useRouter()

// 菜单状态
const collapsed = ref(false)
const firstLevelCollapsed = ref(false)
const selectedFirstLevelMenu = ref('config')

// 切换侧边栏
const toggleSidebar = () => {
  collapsed.value = !collapsed.value
}

// 切换一级菜单
const toggleFirstLevelMenu = () => {
  firstLevelCollapsed.value = !firstLevelCollapsed.value
}

// 一级菜单选择处理
const handleFirstLevelSelect = (category: string) => {
  selectedFirstLevelMenu.value = category
  // 可以在这里触发二级菜单的更新
}

// 菜单选择处理
const handleMenuSelect = (index: string) => {
  // 菜单组件内部已处理路由跳转，这里可以添加额外逻辑
  console.log('Selected menu:', index)
}

// 用户操作
const handleUserAction = (action: string) => {
  switch (action) {
    case 'profile':
      // 跳转到个人设置
      router.push('/profile')
      break
    case 'logout':
      // 退出登录
      // router.push('/login')
      const callbackUrl = encodeURIComponent(location.href)
      location.href = `/a/passport/logout?callbackUrl=${callbackUrl}`
      break
  }
}
</script>

<template>
  <div class="app-layout">
    <!-- 左侧一级菜单 -->
    <div class="first-level-sidebar" :class="{ collapsed: firstLevelCollapsed }">
      <FirstLevelMenu :collapsed="firstLevelCollapsed" @toggle="toggleFirstLevelMenu" @select="handleFirstLevelSelect" />
    </div>

    <!-- 左侧二级菜单 -->
    <div class="sidebar" :class="{ collapsed: collapsed }">
      <NavigationMenu :collapsed="collapsed" :selected-category="selectedFirstLevelMenu" @toggle-sidebar="toggleSidebar" @menu-select="handleMenuSelect" />
    </div>

    <!-- 右侧内容区域 -->
    <div
      class="main-content"
      :class="{
        'sidebar-collapsed': collapsed,
        'first-menu-collapsed': firstLevelCollapsed,
        'both-collapsed': collapsed && firstLevelCollapsed
      }"
    >
      <!-- 顶部工具栏 -->
      <div class="content-header">
        <div class="header-left">
          <el-button @click="toggleSidebar" :icon="collapsed ? Expand : Fold" text>
            {{ collapsed ? '展开' : '收起' }}
          </el-button>
        </div>

        <div class="header-right">
          <el-dropdown @command="handleUserAction">
            <span class="user-info">
              <el-icon><User /></el-icon>
              用户
              <el-icon class="el-icon--right"><ArrowDown /></el-icon>
            </span>
            <template #dropdown>
              <el-dropdown-menu>
                <!-- <el-dropdown-item command="profile">个人设置</el-dropdown-item> -->
                <el-dropdown-item command="logout">退出登录</el-dropdown-item>
              </el-dropdown-menu>
            </template>
          </el-dropdown>
        </div>
      </div>

      <!-- 页面内容 -->
      <div class="page-body">
        <router-view />
      </div>
    </div>
  </div>
</template>

<style scoped lang="less">
.app-layout {
  display: flex;
  height: 100vh;
  background: #f5f5f5;
  overflow: hidden;
}

.first-level-sidebar {
  width: 80px;
  background: #f5f7fa;
  transition: width 0.3s ease;
  display: flex;
  flex-direction: column;
  position: fixed;
  left: 0;
  top: 0;
  height: 100vh;
  z-index: 1001;
  border-right: 1px solid #e8e8e8;

  &.collapsed {
    width: 60px;
  }
}

.sidebar {
  width: 250px;
  background: #fff;
  transition: width 0.3s ease;
  display: flex;
  flex-direction: column;
  position: fixed;
  left: 80px;
  top: 0;
  height: 100vh;
  z-index: 1000;
  border-right: 1px solid #e8e8e8;

  &.collapsed {
    width: 64px;
  }
}

.sidebar-header {
  height: 64px;
  display: flex;
  align-items: center;
  justify-content: center;
  border-bottom: 1px solid #e8e8e8;
}

.logo {
  font-size: 20px;
  font-weight: bold;
  color: #409eff;
}

.el-menu {
  flex: 1;
  border-right: none;
  overflow-y: auto;
}

.main-content {
  flex: 1;
  display: flex;
  flex-direction: column;
  overflow: hidden;
  margin-left: 330px; /* 80px (一级菜单) + 250px (二级菜单) */
  transition: margin-left 0.3s ease;

  &.sidebar-collapsed {
    margin-left: 144px; /* 80px (一级菜单) + 64px (二级菜单收起) */
  }

  // 当一级菜单也收起时
  &.first-menu-collapsed {
    margin-left: 310px; /* 60px (一级菜单收起) + 250px (二级菜单) */
  }

  &.both-collapsed {
    margin-left: 124px; /* 60px (一级菜单收起) + 64px (二级菜单收起) */
  }
}

.content-header {
  height: 64px;
  background: #fff;
  border-bottom: 1px solid #e8e8e8;
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 0 24px;
  flex-shrink: 0;
}

.header-left {
  display: flex;
  align-items: center;
  gap: 16px;
}

.header-right {
  display: flex;
  align-items: center;
}

.dev-controls {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 0 16px;

  .dev-label {
    font-size: 12px;
    color: #666;
  }
}

.user-info {
  display: flex;
  align-items: center;
  gap: 8px;
  cursor: pointer;
  padding: 8px 12px;
  border-radius: 4px;
  transition: background-color 0.3s;

  &:hover {
    background-color: #f5f5f5;
  }
}

.page-body {
  flex: 1;
  overflow: auto;
  background: #f5f5f5;
  padding: 10px;
  min-height: 0;
}

@media (max-width: 768px) {
  .first-level-sidebar {
    width: 60px;

    &.collapsed {
      width: 0;
      overflow: hidden;
    }
  }

  .sidebar {
    width: 200px;
    left: 60px;

    &.collapsed {
      width: 0;
      overflow: hidden;
    }
  }

  .main-content {
    margin-left: 260px; /* 60px + 200px */

    &.sidebar-collapsed {
      margin-left: 60px;
    }

    &.first-menu-collapsed {
      margin-left: 200px;
    }

    &.both-collapsed {
      margin-left: 0;
    }
  }

  .content-header {
    padding: 0 16px;
  }
}
</style>

<!-- 全局表格样式 -->
<style lang="less">
/* 全局表格容器样式，适用于所有页面 */
.page-main {
  .table-section {
    padding: 16px;
  }

  /* 为搜索区域添加样式 */
  .search-section {
    padding: 16px;
  }

  /* 为操作区域添加样式 */
  .action-section {
    padding: 0 16px;
  }

  /* 为分页区域添加样式 */
  .pagination-section {
    padding: 0 16px;
  }
}

.page-container {
  display: flex;
  height: calc(100vh - 120px);
}

.left-panel {
  width: 250px;
  background: #fff;
  border-radius: 8px;
  display: flex;
  flex-direction: column;
  overflow: hidden;
}

.tree-header {
  padding: 16px;
  border-bottom: 1px solid #f0f0f0;
  background: #fafafa;
  h3 {
    margin: 0;
    font-size: 16px;
    font-weight: 600;
    color: #333;
  }
}

.tree-container {
  flex: 1;
  padding: 16px;
  overflow-y: auto;
  .tree-node {
    display: flex;
    align-items: center;
    gap: 8px;
  }
  .node-icon {
    font-size: 16px;
    color: #666;
  }
  .node-label {
    font-size: 14px;
  }

  /* 自定义树形组件样式 */
  .el-tree-node__content {
    height: 36px;
    padding: 0 8px;
    &:hover {
      background-color: #f5f7fa;
    }
  }

  .el-tree-node.is-current > .el-tree-node__content {
    color: #1890ff;
  }
}

.right-panel {
  flex: 1;
  min-width: 0;
}

.right-panel-empty {
  flex: 1;
  background: #fff;
  border-radius: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
  .empty-content {
    text-align: center;
    color: #999;
  }
  .empty-icon {
    font-size: 64px;
    color: #ddd;
    margin-bottom: 16px;
  }
  .empty-text {
    font-size: 16px;
    margin: 0 0 8px 0;
    color: #666;
  }
  .empty-desc {
    font-size: 14px;
    margin: 0;
    color: #999;
  }
}
</style>
