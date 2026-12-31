<template>
  <el-drawer
    v-model="localVisible"
    :size="drawerSize"
    direction="rtl"
    destroy-on-close
    class="app-drawer"
    :aria-label="title || undefined"
    @open="onOpen"
    @close="onClose"
    @closed="emit('closed')"
  >
    <template #header>
      <slot name="header">
        <div class="app-drawer-header-inner">
          <div class="app-drawer-title-wrap">
            <div class="app-drawer-title">{{ title }}</div>
            <div v-if="subtitle" class="app-drawer-subtitle">{{ subtitle }}</div>
          </div>
          <slot name="extra" />
        </div>
      </slot>
    </template>

    <div class="app-drawer-body swing-in">
      <el-skeleton v-if="loading" :rows="skeletonRows" animated />
      <slot v-else />
    </div>

    <template v-if="footer" #footer>
      <div class="app-drawer-footer">
        <slot name="footer">
          <template v-if="mode === 'edit'">
            <el-button plain :disabled="submitLoading" @click="localVisible = false">取消</el-button>
            <el-button type="primary" :loading="submitLoading" @click="emit('confirm')">
              {{ confirmText }}
            </el-button>
          </template>
          <el-button v-else plain @click="localVisible = false">关闭</el-button>
        </slot>
      </div>
    </template>
  </el-drawer>
</template>

<script setup lang="ts">
import { computed, nextTick } from 'vue'

export type DrawerSize = 'small' | 'default' | 'large' | string

interface Props {
  visible: boolean
  mode?: 'detail' | 'edit'
  title?: string
  subtitle?: string
  size?: DrawerSize
  submitLoading?: boolean
  confirmText?: string
  footer?: boolean
  loading?: boolean
  skeletonRows?: number
}

const SIZE_MAP: Record<'small' | 'default' | 'large', string> = {
  small: '480px',
  default: '800px',
  large: '1200px',
}

const props = withDefaults(defineProps<Props>(), {
  mode: 'detail',
  title: '',
  subtitle: '',
  size: 'default',
  submitLoading: false,
  confirmText: '确定',
  footer: true,
  loading: false,
  skeletonRows: 5,
})

const emit = defineEmits<{
  (e: 'update:visible', val: boolean): void
  (e: 'confirm'): void
  (e: 'open'): void
  (e: 'closed'): void
}>()

const localVisible = computed({
  get: () => props.visible,
  set: (v) => emit('update:visible', v),
})

const drawerSize = computed(() => {
  if (props.size in SIZE_MAP) return SIZE_MAP[props.size as 'small' | 'default' | 'large']
  return props.size
})

let scrollEl: HTMLElement | null = null
let drawerEl: HTMLElement | null = null

const updateScrollState = () => {
  if (!scrollEl || !drawerEl) return
  const scrolled = scrollEl.scrollTop > 0
  drawerEl.classList.toggle('is-scrolled', scrolled)
}

const onOpen = () => {
  nextTick(() => {
    const drawer = document.querySelector('.app-drawer') as HTMLElement | null
    const body = drawer?.querySelector('.el-drawer__body') as HTMLElement | null
    if (!drawer || !body) return

    drawerEl = drawer
    scrollEl = body

    body.addEventListener('scroll', updateScrollState, { passive: true })
    // 初始状态 + 延迟一次(内容可能异步渲染导致高度变化)
    updateScrollState()
    requestAnimationFrame(updateScrollState)
  })
  emit('open')
}

const onClose = () => {
  if (scrollEl) {
    scrollEl.removeEventListener('scroll', updateScrollState)
    scrollEl = null
  }
  drawerEl = null
}
</script>

<style lang="scss" scoped>
.app-drawer-header-inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  width: 100%;
}

.app-drawer-title-wrap {
  display: flex;
  flex-direction: column;
  justify-content: center;
  gap: 4px;
  min-width: 0;
}

.app-drawer-title {
  padding-left: 10px;
  border-left: 3px solid var(--el-color-primary);
  font-size: 16px;
  font-weight: 600;
  line-height: 1.4;
  color: #303133;
}

.app-drawer-subtitle {
  padding-left: 13px;
  font-size: 13px;
  line-height: 1.4;
  color: #909399;
}

.app-drawer-body {
  height: 100%;
  // 甩尾入场：抽屉本身从右滑入，内容改纯垂直上浮避免横向冲突
  --swing-distance-x: 0px;
  --swing-distance-y: 14px;
}

.app-drawer-footer {
  display: flex;
  justify-content: flex-end;
  gap: 12px;
}
</style>

<style lang="scss">
.app-drawer {
  display: flex;
  flex-direction: column;

  // 头部
  .el-drawer__header {
    position: relative;
    z-index: 1;
    margin-bottom: 0;
    padding: 16px 20px;
    border-bottom: 1px solid var(--el-border-color-light);
    transition: box-shadow 0.2s ease;
  }

  &.is-scrolled .el-drawer__header {
    box-shadow: 0 2px 12px rgba(0, 0, 0, 0.1);
  }

  // 内容区
  .el-drawer__body {
    flex: 1;
    min-height: 0;
    padding: 20px;
    overflow-y: auto;
  }

  // 尾部
  .el-drawer__footer {
    position: relative;
    z-index: 1;
    flex-shrink: 0;
    padding: 12px 20px;
    border-top: 1px solid var(--el-border-color-light);
    background: var(--el-bg-color);
    box-shadow: 0 -2px 8px rgba(0, 0, 0, 0.08);
  }
}
</style>
