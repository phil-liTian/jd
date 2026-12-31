<template>
  <div ref="searchCardRef" class="search-card">
    <el-form
      :model="model"
      :label-width="labelWidth"
      class="filter-bar-form"
      :class="{ 'is-collapsed': isCollapsed }"
      :style="{ '--filter-cols': columnCount }"
    >
      <!-- 常驻项：前 collapseLimit 个 -->
      <component :is="item" v-for="(item, i) in alwaysItems" :key="itemKey(item, i)" />

      <!-- 展开态：折叠项 + 最后一行第4列按钮区 -->
      <template v-if="!isCollapsed">
        <component :is="item" v-for="(item, i) in collapsibleItems" :key="itemKey(item, i)" />
        <div class="filter-bar-actions filter-bar-actions-bottom">
          <transition name="count-fade">
            <el-tooltip v-if="activeFilterCount > 0" :content="`${activeFilterCount} 项已筛选`" placement="top">
              <span class="active-filter-badge">
                {{ activeFilterCount }}
              </span>
            </el-tooltip>
          </transition>
          <el-button v-if="showQuery" type="primary" :loading="queryLoading" @click="$emit('query')">查询</el-button>
          <span v-if="showExport" class="filter-bar-actions__divider" />
          <el-button v-if="showExport" :loading="exportLoading" @click="$emit('export')">导出</el-button>
          <el-button v-if="showReset" @click="handleReset">重置</el-button>
          <el-button v-if="needsCollapse" class="filter-bar-expand-btn" aria-label="收起筛选条件" :aria-expanded="!isCollapsed" @click="collapsed = !collapsed">
            收起
            <Icon icon="ri:arrow-up-s-line" :width="20" :height="20" />
          </el-button>
        </div>
      </template>

      <!-- 折叠态按钮区：第1行第4列 -->
      <div v-if="isCollapsed" class="filter-bar-actions filter-bar-actions-top">
        <transition name="count-fade">
          <el-tooltip v-if="activeFilterCount > 0" :content="`${activeFilterCount} 项已筛选`" placement="top">
            <span class="active-filter-badge">
              {{ activeFilterCount }}
            </span>
          </el-tooltip>
        </transition>
        <el-button v-if="showQuery" type="primary" :loading="queryLoading" @click="$emit('query')">查询</el-button>
        <span v-if="showExport" class="filter-bar-actions__divider" />
        <el-button v-if="showExport" :loading="exportLoading" @click="$emit('export')">导出</el-button>
        <el-button v-if="showReset" @click="handleReset">重置</el-button>
        <el-button
          v-if="needsCollapse"
          class="filter-bar-expand-btn"
          aria-label="展开更多筛选条件"
          :aria-expanded="!isCollapsed"
          @click="collapsed = !collapsed"
        >
          展开
          <Icon icon="ri:arrow-down-s-line" :width="20" :height="20" />
        </el-button>
      </div>
    </el-form>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, useSlots, cloneVNode, type VNode, onMounted, onUnmounted } from 'vue'
import { Icon } from '@iconify/vue'

const props = withDefaults(
  defineProps<{
    model: object
    labelWidth?: string
    showExport?: boolean
    exportLoading?: boolean
    // 初始化第一行显示几列（包括操作区）
    collapseLimit?: number
    // 初始化显示多少行
    collapseRows?: number
    activeFilterCount?: number
    showReset?: boolean
    showQuery?: boolean
    queryLoading?: boolean
  }>(),
  {
    labelWidth: '100px',
    showExport: false,
    exportLoading: false,
    collapseRows: 1,
    activeFilterCount: 0,
    showReset: true,
    showQuery: true,
    queryLoading: false,
  }
)
const emit = defineEmits<{ query: []; reset: []; export: [] }>()

const slots = useSlots()

const flattenVnodes = (vnodes: VNode[] | undefined): VNode[] => {
  const result: VNode[] = []
  if (!vnodes) return result
  for (const v of vnodes) {
    if (!v) continue
    if (v.type === Comment || typeof v.type === 'symbol') {
      if (typeof v.type === 'symbol' && Array.isArray(v.children)) {
        result.push(...flattenVnodes(v.children as VNode[]))
      }
      continue
    }
    if (Array.isArray(v.children) && v.children.length && typeof v.type !== 'string') {
      const inner = flattenVnodes(v.children as VNode[])
      if (inner.length) {
        result.push(...inner)
        continue
      }
    }
    result.push(v)
  }
  return result
}

const formItems = computed(() => {
  const raw = slots.default?.() ?? []
  return flattenVnodes(raw as VNode[])
})

// cloneVNode 必须保留：risk-analysis 等 v-if 动态切换筛选项顺序时，
// 常驻区/折叠区会引用同一 VNode，导致 DOM 复用错乱（select 串台、disabled）。
// 折叠态常驻项数：按实际列数 × 行数计算。collapseLimit 可手动覆盖。
// collapseRows 控制折叠态行数，默认 1 行。
const autoCollapseLimit = computed(() => columnCount.value)
const collapsedItemCount = computed(() => {
  const perRow = props.collapseLimit ?? autoCollapseLimit.value
  const rows = props.collapseRows ?? 1
  // 操作区占最后一行最后一列，筛选项可用格数 = perRow × rows - 1
  return Math.min(perRow * rows - 1, formItems.value.length)
})
const alwaysItems = computed(() => formItems.value.slice(0, collapsedItemCount.value).map((v) => cloneVNode(v)))
const collapsibleItems = computed(() => formItems.value.slice(collapsedItemCount.value).map((v) => cloneVNode(v)))
// 稳定 key：v-if 动态切换筛选项时，纯位置索引会让不同内容的 form-item
// 共享同一 key（如商户 select 与风险等级都落在位置 2），Vue 复用 el-select
// 实例导致 disabled/placeholder 串台。优先用 VNode 自带 key，回退位置索引。
const itemKey = (v: VNode, i: number) => (v.key != null ? String(v.key) : 'p' + i)
const needsCollapse = computed(() => formItems.value.length > collapsedItemCount.value)
const collapsed = ref(true)
const isCollapsed = computed(() => collapsed.value && needsCollapse.value)

// grid 列数：按实测容器宽度自适应，上限 5 列（用固定列 grid 保证多行列宽一致、上下对齐）。
// 每列基准宽 ITEM_BASIS + 列间距；宽屏封顶 MAX_COLS 避免列过窄，窄屏最少 1 列（纵向堆叠）。
const ITEM_BASIS = 280
const COL_GAP = 16
const MAX_COLS = 5
const containerWidth = ref(0)
const columnCount = computed(() => {
  if (!containerWidth.value) return MAX_COLS
  const raw = Math.floor((containerWidth.value + COL_GAP) / (ITEM_BASIS + COL_GAP))
  return Math.max(1, Math.min(MAX_COLS, raw))
})

const handleReset = () => {
  emit('reset')
}

// sticky 时通过 CSS 变量传递高度，供下方 TableCard 计算 sticky top
const searchCardRef = ref<HTMLElement>()
let heightRo: ResizeObserver | null = null
onMounted(() => {
  if (!searchCardRef.value) return
  heightRo = new ResizeObserver(() => {
    const rect = searchCardRef.value!.getBoundingClientRect()
    searchCardRef.value!.parentElement?.style.setProperty('--filter-bar-height', `${rect.height}px`)
    // 内容宽度（去掉左右 padding）用于计算列数
    const styles = getComputedStyle(searchCardRef.value!)
    const padX = parseFloat(styles.paddingLeft) + parseFloat(styles.paddingRight)
    containerWidth.value = rect.width - padX
  })
  heightRo.observe(searchCardRef.value)
})
onUnmounted(() => {
  heightRo?.disconnect()
})
</script>

<style lang="scss" scoped>
.search-card {
  position: sticky;
  top: 0;
  z-index: 100;
  background: var(--el-bg-color);
  border: 1px solid var(--el-border-color-light);
  border-radius: 8px;
  padding: 16px 20px;
  margin-bottom: 10px;
  box-shadow: none;
}

.filter-bar-form {
  display: grid;
  grid-template-columns: repeat(var(--filter-cols, 5), minmax(0, 1fr));
  column-gap: 16px;
  row-gap: 12px;
  align-items: center;

  :deep(.el-form-item) {
    margin-right: 0;
    margin-bottom: 0;
    --el-form-label-font-size: 13px;
  }

  // 时间/日期区间项需要更宽，展开态占两列
  :deep(.el-form-item.is-date-span2) {
    grid-column: span 2;
  }

  &.is-collapsed :deep(.el-form-item.is-date-span2) {
    grid-column: auto;
  }

  :deep(.el-form-item__content) {
    width: 100%;

    .el-select,
    .el-input,
    .el-date-editor {
      width: 100%;

      :deep(.el-input__wrapper) {
        border-radius: 16px;
        padding: 4px 14px;
      }
    }
  }
}

.filter-bar-actions {
  display: flex;
  align-items: center;
  gap: 4px;
  justify-content: flex-end;
  flex-wrap: nowrap;
  white-space: nowrap;

  :deep(.el-button) {
    padding: 6px 18px;
    font-size: 13px;
  }
}

// 折叠态：操作区紧跟常驻筛选项自然流动（列数变化时自动换行：
// 宽屏 4 列 → 4筛选+操作 一行；窄屏/抽屉 3 列 → 3筛选+操作 一行）
.filter-bar-actions-top {
  grid-column: auto;
}

// 展开态：按钮区始终落在最后一列，独占行尾
.filter-bar-actions-bottom {
  grid-column: -2 / -1;
}

.filter-bar-actions__divider {
  width: 1px;
  height: 14px;
  background: #dcdfe6;
  flex-shrink: 0;
}

.filter-bar-expand-btn {
  color: #409eff;
  font-size: 13px;
  padding: 4px 8px;
  border: none;
  border-radius: 4px;
  background: transparent;
  transition: color 0.2s, background-color 0.2s;

  &:hover {
    color: #409eff;
    background-color: #ecf5ff;
  }

  &:focus-visible {
    outline: 2px solid #409eff;
    outline-offset: 1px;
  }
}

.active-filter-badge {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  font-size: 12px;
  font-weight: 600;
  color: #409eff;
  background: #ecf5ff;
  border-radius: 50%;
  width: 22px;
  height: 22px;
  padding: 0;
  cursor: default;
}

:deep(.is-filter-active) {
  // 统一在控件左侧绘制蓝色竖线（不依赖内部控件结构，文本框/下拉/日期区间等均一致生效）
  .el-form-item__content {
    position: relative;

    &::before {
      content: '';
      position: absolute;
      left: 0;
      top: 50%;
      transform: translateY(-50%);
      width: 3px;
      height: 31px;
      background: #409eff;
      border-radius: 2px;
      z-index: 1;
    }
  }

  // 控件本身补充淡蓝底 + 整框蓝色描边，保持与竖线一致的激活态观感
  // 覆盖 Element Plus 各版本 select 结构（.el-input__wrapper / .el-select__wrapper）
  // 并对 default / hover / focus / active 全状态强制生效，避免鼠标移出后描边消失
  .el-input__wrapper,
  .el-input__wrapper:hover,
  .el-input__wrapper.is-focus,
  .el-select__wrapper,
  .el-select__wrapper:hover,
  .el-select__wrapper.is-focused,
  .el-select .el-input__wrapper,
  .el-select .el-input__wrapper:hover,
  .el-select .el-input__wrapper.is-focus,
  .el-date-editor.el-input__wrapper,
  .el-date-editor.el-input__wrapper:hover,
  .el-date-editor.el-input__wrapper.is-active,
  .el-range-editor.el-input__wrapper,
  .el-range-editor.el-input__wrapper:hover,
  .el-range-editor.el-input__wrapper.is-active {
    background-color: #eff6ff !important;
    box-shadow: 0 0 0 1px #409eff inset !important;
  }
}

.count-fade-enter-active,
.count-fade-leave-active {
  transition: opacity 0.2s;
}
.count-fade-enter-from,
.count-fade-leave-to {
  opacity: 0;
}

:deep(.el-button:focus-visible) {
  outline: 2px solid #409eff;
  outline-offset: 1px;
}

:deep(.el-button) {
  border-radius: 10px;
}
</style>
