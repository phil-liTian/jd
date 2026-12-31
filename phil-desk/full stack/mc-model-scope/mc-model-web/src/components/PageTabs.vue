<template>
  <div class="page-tabs" ref="tabsRef">
    <div class="page-tabs-indicator" :style="indicatorStyle" />
    <div
      v-for="tab in tabs"
      :key="tab.value"
      class="page-tabs-item"
      :class="{ active: modelValue === tab.value }"
      @click="handleClick(tab.value)"
    >
      <Icon v-if="tab.icon" :icon="tab.icon" class="page-tabs-icon" />
      {{ tab.label }}
    </div>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, onMounted, onUnmounted, nextTick } from 'vue'
import { Icon } from '@iconify/vue'

export interface PageTab {
  value: string | number
  label: string
  icon?: string
}

interface Props {
  modelValue: string | number
  tabs: PageTab[]
  beforeLeave?: (to: string | number, from: string | number) => boolean | Promise<boolean>
}

const props = defineProps<Props>()

const emit = defineEmits<{
  (e: 'update:modelValue', v: string | number): void
  (e: 'change', v: string | number): void
}>()

const tabsRef = ref<HTMLElement | null>(null)
const indicatorStyle = reactive({
  width: '0px',
  transform: 'translateX(0px)',
  opacity: '0',
})

const updateIndicator = () => {
  nextTick(() => {
    const container = tabsRef.value
    if (!container) return
    const activeEl = container.querySelector('.page-tabs-item.active') as HTMLElement | null
    if (!activeEl) {
      indicatorStyle.opacity = '0'
      return
    }
    const containerRect = container.getBoundingClientRect()
    const activeRect = activeEl.getBoundingClientRect()
    indicatorStyle.width = `${activeRect.width}px`
    indicatorStyle.transform = `translateX(${activeRect.left - containerRect.left}px)`
    indicatorStyle.opacity = '1'
  })
}

let resizeObserver: ResizeObserver | null = null

watch(() => props.modelValue, updateIndicator)
watch(() => props.tabs.length, updateIndicator)

onMounted(() => {
  updateIndicator()
  resizeObserver = new ResizeObserver(updateIndicator)
  if (tabsRef.value) resizeObserver.observe(tabsRef.value)
})
onUnmounted(() => {
  resizeObserver?.disconnect()
})

const handleClick = async (value: string | number) => {
  if (value === props.modelValue) return
  if (props.beforeLeave) {
    const allow = await props.beforeLeave(value, props.modelValue)
    if (!allow) return
  }
  emit('update:modelValue', value)
  emit('change', value)
}
</script>

<style lang="scss" scoped>
.page-tabs {
  position: relative;
  display: inline-flex;
  align-self: flex-start;
  flex-shrink: 0;
  gap: 2px;
  padding: 3px;
  margin-bottom: 10px;
  background: var(--el-fill-color-light);
  border-radius: 8px;
}
.page-tabs-indicator {
  position: absolute;
  top: 3px;
  left: 0;
  height: 30px;
  border-radius: 6px;
  background: var(--el-bg-color);
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.08);
  transition: transform 0.25s cubic-bezier(0.4, 0, 0.2, 1), width 0.25s cubic-bezier(0.4, 0, 0.2, 1);
  will-change: transform, width;
  pointer-events: none;
  z-index: 0;
}
.page-tabs-item {
  position: relative;
  z-index: 1;
  display: inline-flex;
  align-items: center;
  gap: 5px;
  height: 30px;
  padding: 0 16px;
  font-size: 13px;
  color: var(--el-text-color-secondary);
  border-radius: 6px;
  cursor: pointer;
  user-select: none;
  transition: color 0.2s;
  &:hover:not(.active) {
    color: var(--el-color-primary);
  }
  &.active {
    color: var(--el-color-primary);
  }
}
.page-tabs-icon {
  font-size: 15px;
  vertical-align: middle;
}
@media (prefers-reduced-motion: reduce) {
  .page-tabs-indicator {
    transition: none;
  }
}
</style>
