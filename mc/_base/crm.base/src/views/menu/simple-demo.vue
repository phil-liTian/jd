<!--
 * @Author: lm
 * @Date: 2025-12-01
 * @Description: NavigationMenu 简单演示页面 - 只显示左侧菜单
-->
<template>
  <div class="menu-demo">
    <!-- 左侧菜单栏 开始 -->
    <div class="sidebar" :class="{ 'sidebar--collapsed': isCollapsed }">
      <NavigationMenu
        :menu-config="menuConfig"
        :auth-adapter="authAdapter"
        :router-adapter="routerAdapter"
        :collapsed="isCollapsed"
        :enable-permission-filter="true"
        :enable-route-watch="false"
        @menu-select="handleMenuSelect"
        @toggle="handleToggle"
      />
    </div>
    <!-- 左侧菜单栏 结束 -->

    <!-- 菜单控制按钮 开始 -->
    <!-- <div class="menu-controls">
      <button 
        class="toggle-btn" 
        @click="toggleSidebar"
        :title="isCollapsed ? '展开菜单' : '收起菜单'"
      >
        <svg 
          :class="{ 'rotate': isCollapsed }" 
          width="20" 
          height="20" 
          viewBox="0 0 24 24" 
          fill="none"
        >
          <path 
            d="M3 12H21M3 6H21M3 18H21" 
            stroke="currentColor" 
            stroke-width="2" 
            stroke-linecap="round" 
            stroke-linejoin="round"
          />
        </svg>
      </button>
    </div> -->
    <!-- 菜单控制按钮 结束 -->
  </div>
</template>

<script setup>
import { ref, computed, onMounted } from 'vue'
import NavigationMenu from '@/components/jd-menu/NavigationMenu.vue'
import { menuConfig as importedMenuConfig, authAdapter as importedAuthAdapter, routerAdapter as importedRouterAdapter } from './data.config'

// 响应式数据
const isCollapsed = ref(false)
const lastSelectedMenu = ref('')

// 使用完整的菜单配置 - 从 data.config.ts 导入
const menuConfig = ref(importedMenuConfig)
const authAdapter = importedAuthAdapter
const routerAdapter = importedRouterAdapter

// 计算属性
const menuItemCount = computed(() => {
  const countItems = (items) => {
    if (!Array.isArray(items)) return 0
    return items.reduce((count, item) => {
      return count + 1 + (item.children ? countItems(item.children) : 0)
    }, 0)
  }
  
  // 计算菜单项总数
  return countItems(menuConfig.value?.menuItems)
})

// 事件处理
const handleMenuSelect = (menuItem) => {
  lastSelectedMenu.value = menuItem.title || menuItem.index
}

const handleToggle = () => {
  toggleSidebar()
}

const toggleSidebar = () => {
  isCollapsed.value = !isCollapsed.value
}

// 生命周期
onMounted(() => {
})
</script>

<style scoped>
.menu-demo {
  display: flex;
  height: 100vh;
  background-color: #f5f5f5;
  position: relative;
}

/* 侧边栏样式 */
.sidebar {
  width: 260px;
  background: #fff;
  box-shadow: 2px 0 8px rgba(0, 0, 0, 0.1);
  transition: width 0.3s ease;
  z-index: 1000;
}

.sidebar--collapsed {
  width: 80px;
}

/* 菜单控制按钮 */
.menu-controls {
  position: fixed;
  top: 20px;
  right: 20px;
  display: flex;
  gap: 10px;
  z-index: 1001;
}

.toggle-btn,
.theme-btn,
.reset-btn {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 40px;
  height: 40px;
  background: #fff;
  border: 1px solid #d9d9d9;
  border-radius: 6px;
  cursor: pointer;
  transition: all 0.3s ease;
  box-shadow: 0 2px 4px rgba(0, 0, 0, 0.1);
}

.toggle-btn:hover,
.theme-btn:hover,
.reset-btn:hover {
  background: #f0f0f0;
  border-color: #40a9ff;
  box-shadow: 0 4px 8px rgba(0, 0, 0, 0.15);
}

.toggle-btn svg {
  transition: transform 0.3s ease;
}

.toggle-btn svg.rotate {
  transform: rotate(90deg);
}

.theme-btn,
.reset-btn {
  font-size: 16px;
}

/* 菜单状态信息 */
.menu-info {
  position: fixed;
  bottom: 20px;
  right: 20px;
  z-index: 1001;
}

.info-card {
  background: #fff;
  border-radius: 8px;
  padding: 16px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.15);
  border: 1px solid #e8e8e8;
  min-width: 200px;
}

.info-card h3 {
  margin: 0 0 12px 0;
  font-size: 14px;
  font-weight: 600;
  color: #333;
}

.info-card p {
  margin: 6px 0;
  font-size: 12px;
  color: #666;
}

.info-card strong {
  color: #333;
}

/* 响应式设计 */
@media (max-width: 768px) {
  .sidebar {
    width: 100%;
    max-width: 260px;
  }
  
  .sidebar--collapsed {
    width: 80px;
  }
  
  .menu-controls {
    top: 10px;
    right: 10px;
  }
  
  .menu-info {
    bottom: 10px;
    right: 10px;
    left: 10px;
  }
  
  .info-card {
    min-width: auto;
  }
}
</style>