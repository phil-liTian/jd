<script setup lang="ts">
import { ref, onMounted ,computed} from 'vue'
import { useRoute } from 'vue-router'
import { Histogram, Setting, Cloudy, Tickets } from '@element-plus/icons-vue'
import checkPermission from '@u/checkPermission'

defineOptions({
  name: 'FirstLevelMenu'
})

const route = useRoute()

// Props
interface Props {
  collapsed?: boolean
}

withDefaults(defineProps<Props>(), {
  collapsed: false
})

// Emits
const emit = defineEmits<{
  select: [category: string]
  toggle: []
}>()

// 一级菜单项类型
interface FirstLevelMenuItem {
  id: string
  title: string
  icon: any
  permission?: string
}

// 一级菜单配置
const firstLevelMenus: FirstLevelMenuItem[] = [
  {
    id: 'customs',
    title: '客户',
    icon: Histogram,
    permission: 'system:operation'
  }
]

// 根据权限过滤可见的一级菜单
const visibleMenus = computed(() =>
  firstLevelMenus.filter(menu => !menu.permission || checkPermission(menu.permission))
)

// 当前选中的一级菜单
const activeMenu = ref<string>('')

// 选择一级菜单
const handleMenuSelect = (menu: FirstLevelMenuItem) => {
  activeMenu.value = menu.id
  emit('select', menu.id)
}

// 切换系统菜单展开状态
const handleSystemMenuClick = (menuId: string) => {
  handleMenuSelect({ id: menuId, title: '', icon: null, permission: '' })
}

// 组件挂载时初始化
onMounted(() => {
  if (route.path.startsWith('/operation')) {
    handleMenuSelect({ id: 'customs', title: '', icon: null, permission: '' })
  } else if (location.pathname.startsWith('/a/permission')) {
    handleMenuSelect({ id: 'permission', title: '', icon: null, permission: '' })
  } else {
    handleMenuSelect({ id: 'config', title: '', icon: null, permission: '' })
  }
})
</script>

<template>
  <div class="first-level-menu" :class="{ collapsed: collapsed }">
    <!-- 菜单头部 -->
    <div class="menu-header">
      <div class="logo-icon">
        <el-icon><Cloudy /></el-icon>
      </div>
    </div>

    <!-- 菜单列表 -->
    <div class="menu-list">
      <div v-for="menu in visibleMenus" :key="menu.id" class="menu-item" :class="{ active: activeMenu === menu.id }" @click="handleMenuSelect(menu)">
        <div class="menu-icon">
          <el-icon><component :is="menu.icon" /></el-icon>
        </div>
        <span class="menu-title">{{ menu.title }}</span>
      </div>
    </div>

    <!-- 底部系统菜单 -->
    <div class="menu-footer">
      <div v-if="checkPermission('system:app:config')" class="menu-item system-item" :class="{ active: activeMenu === 'config' }" @click="handleSystemMenuClick('config')">
        <div class="menu-icon">
          <el-icon><Setting /></el-icon>
        </div>
        <span class="menu-title">配置</span>
      </div>
      <div v-if="checkPermission('system:base:config')" class="menu-item system-item" :class="{ active: activeMenu === 'permission' }" @click="handleSystemMenuClick('permission')">
        <div class="menu-icon">
          <el-icon><Tickets /></el-icon>
        </div>
        <span class="menu-title">基础信息</span>
      </div>
    </div>
  </div>
</template>

<style scoped lang="less">
.first-level-menu {
  display: flex;
  flex-direction: column;
  height: 100%;
  background: #3b66f5;
  transition: width 0.3s ease;
  width: 80px;
  position: relative;

  &.collapsed {
    width: 60px;
  }
}

.menu-header {
  height: 64px;
  display: flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;

  .logo-icon {
    font-size: 32px;
    color: #fff;
    display: flex;
    align-items: center;
    justify-content: center;
  }
}

.menu-list {
  flex: 1;
  overflow-y: auto;
  padding: 8px 0;

  &::-webkit-scrollbar {
    display: none;
  }
}

.menu-footer {
  flex-shrink: 0;
  padding-bottom: 16px;
}

.menu-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  height: 80px;
  cursor: pointer;
  transition: all 0.3s;
  color: rgba(255, 255, 255, 0.7);
  margin-bottom: 0;

  &:hover {
    color: #fff;
    background-color: rgba(255, 255, 255, 0.1);
  }

  &.active {
    background-color: #264cc5;
    color: #fff;
  }
}

.menu-icon {
  font-size: 24px;
  margin-bottom: 8px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.menu-title {
  font-size: 12px;
  text-align: center;
  line-height: 1.2;
}

.second-level-menu {
  position: absolute;
  left: 80px;
  bottom: 16px;
  background: #fff;
  border-radius: 8px;
  box-shadow: 0 2px 12px rgba(0, 0, 0, 0.15);
  padding: 8px 0;
  min-width: 160px;
  z-index: 100;

  .collapsed & {
    left: 60px;
  }
}

.second-menu-item {
  display: flex;
  align-items: center;
  padding: 12px 16px;
  cursor: pointer;
  transition: all 0.3s;
  color: #333;

  &:hover {
    background-color: #f5f5f5;
    color: #3b66f5;
  }
}

.second-menu-icon {
  font-size: 18px;
  margin-right: 12px;
  display: flex;
  align-items: center;
  justify-content: center;
  color: #666;
}

.second-menu-title {
  font-size: 14px;
  flex: 1;
}
</style>
