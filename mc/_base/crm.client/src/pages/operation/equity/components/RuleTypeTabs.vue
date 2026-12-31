vue
<template>
  <div class="rule-type-tabs">
    <div class="tabs-header">
      <h3 class="main-title">规则类型</h3>
    </div>
    <el-menu :default-active="activeTab" class="rule-menu" mode="vertical" @select="handleSelect">
      <el-menu-item 
        v-for="item in menuItems" 
        :key="item.index" 
        :index="item.index" 
        class="menu-item-flex"
      >
        <el-icon class="menu-icon">
          <component :is="item.icon" />
        </el-icon>
        <div class="menu-text">
          <div class="menu-title">{{ item.title }}</div>
          <div class="menu-subtitle">{{ item.subtitle }}</div>
        </div>
      </el-menu-item>
    </el-menu>
  </div>
</template>

<script setup lang="ts">
import { defineProps, defineEmits } from 'vue'
import { Wallet, Present, CircleCheck, Coin, Discount } from '@element-plus/icons-vue'

interface MenuItem {
  index: string;
  title: string;
  subtitle: string;
  icon: any;
}

const menuItems: MenuItem[] = [
  {
    index: 'equity-quota',
    title: '权益额度规则',
    subtitle: '配置主体的额度及授权给其他关系的额度规则',
    icon: Wallet
  },
  {
    index: 'equity-distribution',
    title: '权益发放规则',
    subtitle: '配置用户获取权益的触发条件和发放逻辑',
    icon: Present
  },
  {
    index: 'equity-usage',
    title: '权益使用规则',
    subtitle: '配置使用权益时的资格检查和权益计算逻辑',
    icon: CircleCheck
  }
]

interface Props {
  activeTab: string
}

interface Emits {
  (e: 'update:activeTab', value: string): void
  (e: 'tabChange', value: string): void
}

const props = withDefaults(defineProps<Props>(), {
  activeTab: 'equity-quota'
})

const emit = defineEmits<Emits>()

const handleSelect = (index: string) => {
  emit('update:activeTab', index)
  emit('tabChange', index)
}
</script>

<style scoped>
.rule-type-tabs {
  width: 280px;
  background: #fff;
  border-radius: 4px;
  padding: 16px;
  display: flex;
  flex-direction: column;
  flex-shrink: 0;
}

.tabs-header {
  margin-bottom: 16px;
  padding-bottom: 12px;
  border-bottom: 1px solid #eee;
}

.main-title {
  margin: 0;
  font-size: 16px;
  font-weight: 600;
  color: #303133;
}

.rule-menu {
  border-right: none;
  background: transparent;
  flex: 1;
}

.menu-item-flex {
  height: auto;
  min-height: 80px;
  padding: 12px 16px !important;
  border-radius: 6px;
  display: flex;
  align-items: flex-start;
  transition: all 0.3s;
  box-sizing: border-box;
  margin-bottom: 10px;
  color: #303133;
}

.menu-item-flex.is-active {
  background-color: #eaf3ff !important;
  color: #409eff;
}

.menu-item-flex.is-active .menu-title {
  color: #1a6dc4;
  font-weight: bold;
}

.menu-item-flex.is-active .menu-subtitle, .menu-item-flex.is-active .menu-icon {
  color: #409eff;
}

.menu-icon {
  width: 24px;
  height: 24px;
  min-width: 24px;
  margin-right: 12px;
  color: #606266;
  display: flex;
  align-items: center;
  justify-content: center;
}

.menu-text {
  display: flex;
  flex-direction: column;
  justify-content: center;
  flex: 1;
  overflow: hidden;
}

.menu-title {
  font-size: 14px;
  color: #303133;
  margin-bottom: 5px;
  word-wrap: break-word;
  white-space: normal;
  line-height: 1.4;
}

.menu-subtitle {
  font-size: 12px;
  color: #909399;
  line-height: 1.4;
  word-wrap: break-word;
  white-space: normal;
}
</style>