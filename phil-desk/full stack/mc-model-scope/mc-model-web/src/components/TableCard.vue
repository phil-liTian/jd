<template>
  <el-card class="table-card" :class="{ 'is-fill-height': fillHeight, 'is-fullscreen': fullscreen }" shadow="never">
    <template v-if="showHeader" #header>
      <div class="table-card-header">
        <div class="table-card-header__left">
          <span v-if="title" class="table-card-title">{{ title }}</span>
          <slot name="toolbar" />
        </div>
        <div class="table-card-header__right">
          <slot name="actions" />
          <!-- 全屏按钮 -->
          <el-button class="tc-icon-btn" :title="fullscreen ? '退出全屏' : '全屏'" @click="toggleFullscreen">
            <Icon :icon="fullscreen ? 'ep:close' : 'ep:full-screen'" :width="16" :height="16" />
          </el-button>
          <!-- 列显示 popover -->
          <span ref="colSettingsWrapRef" class="settings-wrap">
            <el-popover
              v-if="columns.length"
              v-model:visible="colSettingsVisible"
              :trigger="MANUAL_TRIGGER"
              :width="240"
              placement="bottom-end"
              popper-class="tc-col-settings-popper"
            >
              <template #reference>
                <el-button class="tc-icon-btn" :class="{ 'is-active': colSettingsVisible }" title="列显示" @click.stop="colSettingsVisible = !colSettingsVisible">
                  <Icon icon="ri:list-check-2" :width="16" :height="16" />
                </el-button>
              </template>
              <div class="table-settings">
                <div class="settings-section">
                  <div class="settings-section__header">
                    <span>拖拽排序 · 列显示</span>
                    <el-button type="primary" link size="small" @click="resetColumns"> 重置 </el-button>
                  </div>
                  <VueDraggable v-model="draggableColumns" :animation="150" item-key="key" @update:model-value="onDragUpdate">
                    <div v-for="col in draggableColumns" :key="col.key" class="column-item is-draggable">
                      <Icon icon="ep:rank" class="drag-handle" :width="14" :height="14" />
                      <el-checkbox :model-value="col.visible" :label="col.label" @change="(val) => toggleCol(col.key, !!val)" />
                    </div>
                  </VueDraggable>
                  <div v-for="col in lockedColumns" :key="col.key" class="column-item is-locked">
                    <Icon icon="ep:close-bold" class="drag-handle is-disabled" :width="14" :height="14" />
                    <el-checkbox :model-value="true" :label="col.label" disabled />
                  </div>
                </div>
              </div>
            </el-popover>
          </span>
          <!-- 显示设置 popover -->
          <span class="settings-wrap">
            <el-popover
              v-model:visible="displaySettingsVisible"
              trigger="click"
              :width="140"
              placement="bottom-end"
            >
              <template #reference>
                <el-button class="tc-icon-btn" :class="{ 'is-active': displaySettingsVisible }" title="显示设置">
                  <Icon icon="ep:setting" :width="16" :height="16" />
                </el-button>
              </template>
              <div class="display-settings">
                <label class="display-setting-item" @click="internalStripe = !internalStripe">
                  <span class="display-setting-checkbox" :class="{ 'is-checked': internalStripe }">
                    <Icon v-if="internalStripe" icon="ep:check" :width="10" :height="10" />
                  </span>
                  <span class="display-setting-label">斑马纹</span>
                </label>
                <label class="display-setting-item" @click="internalBorder = !internalBorder">
                  <span class="display-setting-checkbox" :class="{ 'is-checked': internalBorder }">
                    <Icon v-if="internalBorder" icon="ep:check" :width="10" :height="10" />
                  </span>
                  <span class="display-setting-label">边框</span>
                </label>
                <label class="display-setting-item" @click="internalHeaderBg = !internalHeaderBg">
                  <span class="display-setting-checkbox" :class="{ 'is-checked': internalHeaderBg }">
                    <Icon v-if="internalHeaderBg" icon="ep:check" :width="10" :height="10" />
                  </span>
                  <span class="display-setting-label">表头背景</span>
                </label>
              </div>
            </el-popover>
          </span>
          <!-- 自动刷新 popover -->
          <span class="settings-wrap">
            <el-popover
              v-model:visible="refreshPopVisible"
              trigger="click"
              :width="150"
              placement="bottom-end"
            >
              <template #reference>
                <el-button
                  class="tc-icon-btn"
                  :class="{ 'is-active': internalAutoRefresh }"
                  title="自动刷新"
                >
                  <Icon icon="ep:timer" :width="16" :height="16" :class="{ 'tc-timer-spin': internalAutoRefresh }" />
                </el-button>
              </template>
              <div class="auto-refresh-panel">
                <div class="arp-header">
                  <span class="arp-title">
                    <Icon icon="ep:timer" :width="15" :height="15" />
                    自动刷新
                  </span>
                </div>
                <div class="arp-body">
                  <div class="arp-intervals">
                    <button
                      v-for="opt in refreshOptions"
                      :key="opt.value"
                      type="button"
                      class="arp-interval"
                      :class="{ 'is-active': activeInterval === opt.value }"
                      @click="selectInterval(opt.value)"
                    >
                      {{ opt.label }}
                    </button>
                  </div>
                  <div v-if="internalAutoRefresh" class="arp-next">
                    <span class="arp-next-dot" />
                    <span>下次刷新 <b>{{ countdown }}</b> 秒后</span>
                  </div>
                </div>
              </div>
            </el-popover>
          </span>
          <!-- 自动刷新指示：倒计时进度环 + 剩余秒数 -->
          <span
            v-if="internalAutoRefresh"
            class="auto-refresh-indicator"
            :title="`每 ${internalAutoRefreshInterval / 1000} 秒刷新 · 点击关闭`"
            @click="toggleAutoRefresh"
          >
            <span class="arc-ring" :style="{ '--arc-progress': `${countdownProgress}%` }">
              <span class="arc-ring__value">{{ countdown }}</span>
            </span>
          </span>
          <el-button v-if="showRefresh" class="tc-icon-btn" title="刷新" @click="emit('refresh')">
            <Icon icon="ep:refresh" :width="16" :height="16" />
          </el-button>
        </div>
      </div>
    </template>

    <div ref="bodyRef" class="table-card__body">
      <!-- 首屏骨架：仅在加载且暂无数据时展示，翻页/刷新走 v-loading 遮罩 -->
      <div
        v-if="showSkeleton"
        class="table-card__skeleton"
        :style="fillHeight && bodyHeight > 0 ? { height: bodyHeight + 'px' } : undefined"
      >
        <el-skeleton animated>
          <template #template>
            <div class="tcs-row tcs-row--header">
              <el-skeleton-item v-for="n in SKELETON_COLS" :key="n" variant="text" class="tcs-cell" />
            </div>
            <div v-for="r in skeletonRows" :key="r" class="tcs-row">
              <el-skeleton-item v-for="n in SKELETON_COLS" :key="n" variant="text" class="tcs-cell" />
            </div>
          </template>
        </el-skeleton>
      </div>
      <el-table
        v-else
        :key="orderedCols.join(',')"
        :data="data"
        v-loading="loading"
        style="width: 100%"
        :stripe="internalStripe"
        :border="internalBorder"
        :size="tableSize"
        :class="{ 'no-header-bg': !internalHeaderBg }"
        v-bind="$attrs"
        :max-height="tableMaxHeight"
      >
        <slot :is-col-visible="isColVisible" :ordered-cols="orderedCols" />

        <template v-if="$slots.empty" #empty>
          <slot name="empty" />
        </template>
        <template v-else #empty>
          <el-empty description="暂无数据" :image-size="80" />
        </template>
      </el-table>
    </div>

    <div v-if="!props.hidePagination && total > 0" class="table-card__pagination" :class="{ 'has-scroll-shadow': showScrollShadow }">
      <el-pagination
        v-model:current-page="currentPage"
        v-model:page-size="currentSize"
        :page-sizes="pageSizes"
        :total="total"
        :small="tableSize === 'small'"
        layout="total, prev, pager, next, sizes, jumper"
        @size-change="onSizeChange"
        @current-change="onPageChange"
      />
    </div>
  </el-card>
</template>

<script setup lang="ts">
import { ref, reactive, computed, watch, onMounted, onUnmounted, onActivated, nextTick, getCurrentInstance } from 'vue'
import { useRoute } from 'vue-router'
import { Icon } from '@iconify/vue'
import { VueDraggable } from 'vue-draggable-plus'

// EP popover trigger 类型未声明 'manual'（运行时支持），断言为兼容字面量绕过类型检查
const MANUAL_TRIGGER = 'manual' as unknown as 'click'

interface ColumnOption {
  key: string
  label: string
  // 锁定列：不可拖拽排序、不可隐藏（如操作列），固定在末尾
  locked?: boolean
}

interface ColumnState {
  key: string
  label: string
  visible: boolean
  order: number
  locked: boolean
}

interface ColumnSettings {
  hiddenKeys: string[]
  columnOrder: string[]
}

const props = withDefaults(
  defineProps<{
    title?: string
    showHeader?: boolean
    showRefresh?: boolean
    fillHeight?: boolean
    // fillHeight 时表格区底部预留（分页高度 + 间距)，可按需覆盖
    bottomGap?: number
    // 列显隐配置：传入后自动渲染「列设置」按钮，默认插槽通过作用域 isColVisible(key) 控制每列 v-if
    columns?: ColumnOption[]
    // 传入后列显隐偏好按此 key 持久化到 localStorage；不传则不持久化（会话内有效）
    storageKey?: string
    data?: any[]
    loading?: boolean
    page?: number
    size?: number
    total?: number
    pageSizes?: number[]
    // 是否隐藏分页器（如关联单等小表）
    hidePagination?: boolean
    // 显示设置
    stripe?: boolean
    border?: boolean
    headerBg?: boolean
    // 全屏
    fullscreen?: boolean
    // 自动刷新
    autoRefresh?: boolean
    autoRefreshInterval?: number
    tableSize?: 'default' | 'small' | 'large'
  }>(),
  {
    showHeader: true,
    showRefresh: false,
    fillHeight: false,
    bottomGap: 56,
    columns: () => [],
    data: () => [],
    loading: false,
    page: 1,
    size: 20,
    total: 0,
    pageSizes: () => [10, 20, 50, 100],
    hidePagination: false,
    stripe: false,
    border: true,
    headerBg: true,
    autoRefresh: false,
    autoRefreshInterval: 30000,
    tableSize: 'small',
  },
)
const emit = defineEmits<{
  refresh: []
  'update:page': [page: number]
  'update:size': [size: number]
  change: [page: number, size: number]
  'update:fullscreen': [val: boolean]
  'update:stripe': [val: boolean]
  'update:border': [val: boolean]
  'update:headerBg': [val: boolean]
}>()

const route = useRoute()

// 列显隐 + 排序持久化
const resolvedStorageKey = computed(() => props.storageKey || `table-card:${route.path}`)

const STORAGE_PREFIX = 'table-card:hidden-cols:'

const readColumnSettings = (): ColumnSettings => {
  if (!resolvedStorageKey.value) return { hiddenKeys: [], columnOrder: [] }
  try {
    const raw = localStorage.getItem(STORAGE_PREFIX + resolvedStorageKey.value)
    if (!raw) return { hiddenKeys: [], columnOrder: [] }
    const parsed = JSON.parse(raw)
    // 兼容旧格式：数组 → { hiddenKeys, columnOrder: [] }
    if (Array.isArray(parsed)) {
      return {
        hiddenKeys: parsed.filter((k: any) => typeof k === 'string'),
        columnOrder: [],
      }
    }
    return {
      hiddenKeys: Array.isArray(parsed.hiddenKeys)
        ? parsed.hiddenKeys.filter((k: any) => typeof k === 'string')
        : [],
      columnOrder: Array.isArray(parsed.columnOrder)
        ? parsed.columnOrder.filter((k: any) => typeof k === 'string')
        : [],
    }
  } catch (e) {
    console.error('读取列设置失败:', e)
    return { hiddenKeys: [], columnOrder: [] }
  }
}

const saved = readColumnSettings()
const hiddenKeys = reactive(new Set<string>(saved.hiddenKeys))
const columnOrder = ref<string[]>(saved.columnOrder)

const persistColumnSettings = () => {
  if (!resolvedStorageKey.value) return
  try {
    const data: ColumnSettings = {
      hiddenKeys: [...hiddenKeys],
      columnOrder: columnOrder.value,
    }
    localStorage.setItem(STORAGE_PREFIX + resolvedStorageKey.value, JSON.stringify(data))
  } catch (e) {
    console.error('保存列设置失败:', e)
  }
}

const isColVisible = (key: string) => !hiddenKeys.has(key)

const toggleCol = (key: string, visible: boolean) => {
  if (props.columns.find((c) => c.key === key)?.locked) return
  if (visible) hiddenKeys.delete(key)
  else hiddenKeys.add(key)
  persistColumnSettings()
}

const resetColumns = () => {
  hiddenKeys.clear()
  columnOrder.value = []
  persistColumnSettings()
}

// 列状态：合并 columns prop + 持久化数据。锁定列强制可见、排在末尾
const columnStates = computed<ColumnState[]>(() => {
  return props.columns.map((col, index) => {
    const locked = !!col.locked
    const persistedOrder = columnOrder.value.indexOf(col.key)
    return {
      key: col.key,
      label: col.label,
      visible: locked || !hiddenKeys.has(col.key),
      order: locked ? Number.MAX_SAFE_INTEGER : persistedOrder >= 0 ? persistedOrder : index,
      locked,
    }
  })
})

// 按 order 排序后暴露给 slot
const orderedCols = computed<string[]>(() => {
  return [...columnStates.value].sort((a, b) => a.order - b.order).map((c) => c.key)
})

// 列显示面板（手动控制，需点击外部关闭）
const colSettingsVisible = ref(false)
const colSettingsWrapRef = ref<HTMLElement>()
const displaySettingsVisible = ref(false)

const refreshPopVisible = ref(false)

const onDocumentClick = (e: MouseEvent) => {
  if (!colSettingsVisible.value) return
  const target = e.target as HTMLElement
  // teleport 后弹层挂到 body，不在 wrap 内，需额外排除点击落在弹层内的情况
  if (colSettingsWrapRef.value?.contains(target)) return
  if (target.closest?.('.tc-col-settings-popper')) return
  colSettingsVisible.value = false
}

const draggableColumns = ref<ColumnState[]>([])

// 锁定列（操作列等）：不进拖拽区，静态渲染在末尾
const lockedColumns = computed(() => columnStates.value.filter((c) => c.locked))

watch(
  columnStates,
  (cols) => {
    draggableColumns.value = cols.filter((c) => !c.locked).sort((a, b) => a.order - b.order)
  },
  { immediate: true, deep: true },
)
const onDragUpdate = () => {
  columnOrder.value = draggableColumns.value.map((c) => c.key)
  persistColumnSettings()
}

// 分页 v-model 桥接（props 不可直接 v-model）
const currentPage = computed({
  get: () => props.page ?? 1,
  set: (val) => emit('update:page', val),
})
const currentSize = computed({
  get: () => props.size ?? 10,
  set: (val) => emit('update:size', val),
})

const onPageChange = (val: number) => {
  emit('update:page', val)
  emit('change', val, currentSize.value)
}
const onSizeChange = (val: number) => {
  emit('update:size', val)
  emit('change', currentPage.value, val)
}

// 显示设置（内部 ref 自管理，切换立即生效，同时 emit 通知父组件可选 v-model）
const internalStripe = ref(props.stripe ?? true)
const internalBorder = ref(props.border ?? true)
const internalHeaderBg = ref(props.headerBg ?? true)

watch(internalStripe, (v) => emit('update:stripe', v))
watch(internalBorder, (v) => emit('update:border', v))
watch(internalHeaderBg, (v) => emit('update:headerBg', v))

// 全屏 v-model 桥接（不传 prop 时内部自管理）
// 不能用 props.fullscreen !== undefined 判断是否显式传入：
// withDefaults 给 fullscreen 设了默认值，运行时 props 永远是 false 而非 undefined，
// 导致「未传 prop」也被当成「受控」，setter 走 emit 分支，computed 永远读 props 的 false → 点不动。
// 改用 vnode.props 是否包含 fullscreen 来判断调用方是否显式传入。
const instance = getCurrentInstance()!
const isFullscreenProvided = computed(
  () => !!(instance.vnode.props && 'fullscreen' in instance.vnode.props),
)
const _fullscreen = ref(false)
const fullscreen = computed({
  get: () => (isFullscreenProvided.value ? props.fullscreen : _fullscreen.value),
  set: (val) => {
    if (isFullscreenProvided.value) {
      emit('update:fullscreen', val!)
    } else {
      _fullscreen.value = val!
    }
  },
})

const toggleFullscreen = () => {
  fullscreen.value = !fullscreen.value
}

// 全屏时禁止 body 滚动
watch(fullscreen, (val) => {
  if (val) {
    document.body.style.overflow = 'hidden'
  } else {
    document.body.style.overflow = ''
    nextTick(calcHeight)
  }
})

// Esc 退出全屏
const onKeydown = (e: KeyboardEvent) => {
  if (e.key === 'Escape' && fullscreen.value) {
    fullscreen.value = false
  }
}

// 自动刷新
// 不传 prop 时内部自管理
const internalAutoRefresh = ref(props.autoRefresh ?? false)
const internalAutoRefreshInterval = ref(props.autoRefreshInterval ?? 30000)
let refreshTimer: ReturnType<typeof setInterval> | null = null

const refreshOptions = [
  { label: '关闭', value: 0 },
  { label: '10 秒', value: 10000 },
  { label: '30 秒', value: 30000 },
  { label: '60 秒', value: 60000 },
]

// 当前选中间隔：关闭时为 0，否则为实际间隔
const activeInterval = computed(() => (internalAutoRefresh.value ? internalAutoRefreshInterval.value : 0))

const selectInterval = (value: number) => {
  if (value === 0) {
    internalAutoRefresh.value = false
    return
  }
  internalAutoRefreshInterval.value = value
  internalAutoRefresh.value = true
}

// 倒计时（秒）：驱动指示器进度环与面板文案
const countdown = ref(internalAutoRefreshInterval.value / 1000)
let countdownTimer: ReturnType<typeof setInterval> | null = null

// 剩余时间占比（0~100），用于进度环收缩
const countdownProgress = computed(() => {
  const total = internalAutoRefreshInterval.value / 1000
  if (!total) return 0
  return Math.round((countdown.value / total) * 100)
})

const stopCountdown = () => {
  if (countdownTimer) {
    clearInterval(countdownTimer)
    countdownTimer = null
  }
}

const startCountdown = () => {
  stopCountdown()
  countdown.value = internalAutoRefreshInterval.value / 1000
  countdownTimer = setInterval(() => {
    countdown.value = countdown.value <= 1 ? internalAutoRefreshInterval.value / 1000 : countdown.value - 1
  }, 1000)
}

const startAutoRefresh = () => {
  stopAutoRefresh()
  if (!internalAutoRefresh.value || !internalAutoRefreshInterval.value) return
  startCountdown()
  refreshTimer = setInterval(() => {
    if (!props.loading) {
      emit('refresh')
      countdown.value = internalAutoRefreshInterval.value / 1000
    }
  }, internalAutoRefreshInterval.value)
}

const stopAutoRefresh = () => {
  if (refreshTimer) {
    clearInterval(refreshTimer)
    refreshTimer = null
  }
  stopCountdown()
}

const toggleAutoRefresh = () => {
  internalAutoRefresh.value = !internalAutoRefresh.value
}

watch([internalAutoRefresh, internalAutoRefreshInterval], () => {
  startAutoRefresh()
})

// 首屏骨架：加载中且尚无数据时展示脉冲骨架，翻页/刷新（已有数据）仍走 v-loading 遮罩
const SKELETON_COLS = 5
const showSkeleton = computed(() => props.loading && !props.data.length)
const skeletonRows = computed(() => {
  const n = props.size ?? 10
  return Math.min(Math.max(n, 5), 10)
})

// fillHeight：用 JS 计算像素高度，不依赖全局百分比高度链（#app 无 height，链会断裂）
const bodyRef = ref<HTMLElement>()
const bodyHeight = ref(0)

// 用 max-height 而非固定 height：数据不足时表格按内容收缩、分页栏紧跟数据，避免下方留白把分页推到最底部
const tableMaxHeight = computed(() => (props.fillHeight && bodyHeight.value > 0 ? bodyHeight.value : undefined))

// 分页栏滚动阴影：表格内容可滚动且未滚到底时，分页栏上方显示阴影，提示下方还有内容
const showScrollShadow = ref(false)
let tableScrollEl: HTMLElement | null = null

const updateScrollShadow = () => {
  if (!tableScrollEl) {
    showScrollShadow.value = false
    return
  }
  const { scrollTop, scrollHeight, clientHeight } = tableScrollEl
  const max = scrollHeight - clientHeight
  showScrollShadow.value = max > 1 && scrollTop < max - 1
}

const bindTableScroll = () => {
  if (!bodyRef.value) return
  const el = bodyRef.value.querySelector('.el-scrollbar__wrap') as HTMLElement | null
  if (el === tableScrollEl) {
    updateScrollShadow()
    return
  }
  if (tableScrollEl) tableScrollEl.removeEventListener('scroll', updateScrollShadow)
  tableScrollEl = el
  if (tableScrollEl) tableScrollEl.addEventListener('scroll', updateScrollShadow, { passive: true })
  updateScrollShadow()
}

const calcHeight = () => {
  if (!props.fillHeight || !bodyRef.value) return

  const top = bodyRef.value.getBoundingClientRect().top
  // 基准取最近的可滚动祖先（如 .pageManage）底部，受限于视口底部。
  // 微前端下基座外壳占位使滚动容器底部高于窗口底，用 innerHeight 会算超、导致分页被 overflow 裁掉。
  const base = getScrollContainerBottom(bodyRef.value)
  const h = base - top - props.bottomGap

  // 记录计算时间，用于防抖
  lastCalcTime = Date.now()

  bodyHeight.value = h > 0 ? h : 0
  nextTick(bindTableScroll)
}

// ResizeObserver 触发时延后到下一帧再测量：FilterBar 展开/收起会同时改变
// --filter-bar-height（影响本卡片 sticky top）与本组件顶部位置，两个 ResizeObserver
// 回调顺序不定。若本回调先于 CSS 变量更新执行，读到的 bodyRef.top 仍是旧位置 →
// bodyHeight 偏小 → 收起后表格没撑满、下方留白。rAF 保证在布局与变量都稳定后再测。
let rafId = 0
let lastCalcTime = 0 // 上次计算时间，用于 ResizeObserver 防抖

const scheduleCalcHeight = () => {
  if (rafId) cancelAnimationFrame(rafId)
  rafId = requestAnimationFrame(() => {
    rafId = 0
    calcHeight()
  })
}

const getScrollContainerBottom = (el: HTMLElement): number => {
  let node = el.parentElement
  while (node && node !== document.body) {
    const oy = getComputedStyle(node).overflowY
    if (oy === 'auto' || oy === 'scroll') {
      // 关键修复：滚动容器的可见底部 = min(容器底部, 视口底部)
      // 当 keep-alive 切换回来时，滚动容器可能因为内容未完全布局而高度异常，
      // getBoundingClientRect().bottom 会超出视口，导致分页组件被推导出视口外。
      const containerBottom = node.getBoundingClientRect().bottom
      return Math.min(containerBottom, window.innerHeight)
    }
    node = node.parentElement
  }
  return window.innerHeight
}

// 行进入动画：逐行递增延迟由 JS 设置，不依赖 SCSS 固定数量上限
const applyRowAnimation = () => {
  const rows = bodyRef.value?.querySelectorAll('.el-table__body tbody tr')
  if (!rows) return
  rows.forEach((row, i) => {
    row.style.animationDelay = `${Math.min(i * 0.02, 0.6)}s`
  })
}

watch(
  () => props.data,
  () => {
    if (props.fillHeight) {
      nextTick(bindTableScroll)
      // 数据加载后重新计算高度：empty→data 时父容器尺寸不变，ResizeObserver 不会触发
      // 数据→empty 时也需要重算，否则翻页后高度不对
      scheduleCalcHeight()
    }
    nextTick(applyRowAnimation)
  },
)

let ro: ResizeObserver | null = null

onMounted(() => {
  if (props.fillHeight) {
    nextTick(calcHeight)
    window.addEventListener('resize', calcHeight)

    // ResizeObserver 回调：增加时间防抖（100ms），避免频繁计算导致循环触发
    ro = new ResizeObserver(() => {
      const now = Date.now()
      if (now - lastCalcTime < 100) return
      lastCalcTime = now
      scheduleCalcHeight()
    })

    if (bodyRef.value?.parentElement) ro.observe(bodyRef.value.parentElement)
    // FilterBar 展开/收起会改变本组件顶部位置，但不改变自身尺寸，
    // ResizeObserver 不会触发。观察前置兄弟（通常是 FilterBar）以在其高度变化时重算表格高度，
    // 否则展开筛选后表格区过高，底部分页被挤出滚动容器视口。
    const prevSibling = bodyRef.value?.closest('.table-card')?.previousElementSibling
    if (prevSibling) ro.observe(prevSibling)
  }
  document.addEventListener('keydown', onKeydown)
  document.addEventListener('click', onDocumentClick, true)
})
onUnmounted(() => {
  window.removeEventListener('resize', calcHeight)
  ro?.disconnect()
  if (rafId) cancelAnimationFrame(rafId)
  tableScrollEl?.removeEventListener('scroll', updateScrollShadow)
  document.removeEventListener('keydown', onKeydown)
  document.removeEventListener('click', onDocumentClick, true)
  document.body.style.overflow = ''
  stopAutoRefresh()
})

// keep-alive 激活时重新计算高度：从其他标签页切换回来时，
// 父容器尺寸可能已变化（或 bodyHeight 为旧值），需要立即重新计算。
// 多次延迟确保布局稳定：DOM 显示、FilterBar sticky 稳定、容器高度正确。
onActivated(() => {
  if (props.fillHeight) {
    // 重置 lastCalcTime 避免防抖阻止本次计算
    lastCalcTime = 0
    // 多次 requestAnimationFrame 确保布局完全稳定
    requestAnimationFrame(() => {
      requestAnimationFrame(() => {
        calcHeight()
      })
    })
  }
})

defineExpose({ recalcHeight: calcHeight })
</script>

<style lang="scss" scoped>
.table-card {
  margin-top: 0;
  border-radius: 8px;
  position: sticky;
  top: var(--filter-bar-height, 0px);
  z-index: 99;
  box-shadow: 0 1px 3px rgba(0, 0, 0, 0.06);
  transition: box-shadow 0.2s ease;
  background: var(--el-bg-color);

  &:hover {
    box-shadow: 0 2px 8px rgba(0, 0, 0, 0.08);
  }

  // 4. header 底部分割线
  :deep(.el-card__header) {
    padding: 8px 16px;
    border-bottom: 1px solid var(--el-border-color-lighter);
  }

  :deep(.el-card__body) {
    padding: 10px;
    overflow: visible;
  }
}

// 全屏
.table-card.is-fullscreen {
  position: fixed !important;
  inset: 0 !important;
  z-index: 2000 !important;
  border-radius: 0 !important;
  margin: 0 !important;
  display: flex !important;
  flex-direction: column !important;

  .table-card__body {
    flex: 1;
    overflow: hidden;
  }
}

.table-card-header {
  display: flex;
  align-items: center;
  justify-content: space-between;
}
.table-card-header__left,
.table-card-header__right {
  display: flex;
  align-items: center;
  gap: 8px;
}

// 工具栏图标按钮：圆角方形、浅灰底、无边框
.table-card-header__right :deep(.tc-icon-btn.el-button) {
  width: 30px;
  height: 30px;
  padding: 0;
  margin: 0;
  border: none;
  border-radius: 7px;
  background: var(--el-fill-color-light);
  color: var(--el-text-color-regular);
  transition: background-color 0.15s ease, color 0.15s ease;

  &:hover {
    background: var(--el-fill-color-darker);
    color: var(--el-text-color-primary);
  }
  &:active {
    background: var(--el-fill-color-dark);
  }
  &.is-active {
    background: var(--el-color-primary-light-9);
    color: var(--el-color-primary);
  }
}
.table-card-title {
  font-size: 13px;
  font-weight: 600;
  color: var(--el-text-color-primary);
}
.table-card__skeleton {
  padding: 4px 0;
  overflow: hidden;
  .tcs-row {
    display: flex;
    gap: 16px;
    padding: 0 12px;
    align-items: center;
    height: 44px;
    border-bottom: 1px solid var(--el-border-color-lighter);
    &--header {
      height: 40px;
      .tcs-cell {
        height: 14px;
      }
    }
  }
  .tcs-cell {
    flex: 1;
    height: 16px;
    &:first-child {
      max-width: 60px;
    }
    &:last-child {
      max-width: 120px;
    }
  }
}
.table-card__pagination {
  display: flex;
  justify-content: center;
  padding: 4px 16px 0 16px;
  position: sticky;
  bottom: 0;
  background: var(--el-bg-color);
  z-index: 10;
  border-top: 1px solid var(--el-border-color-lighter);
  transition: box-shadow 0.2s ease;

  // 表格内容可滚动且未到底时，分页栏上方投影，提示下方还有内容
  &.has-scroll-shadow {
    box-shadow: 0 -4px 12px rgba(0, 0, 0, 0.08);
  }

  // 分页器胶囊按钮风格：白底 + 浅灰边框，选中页蓝底白字
  :deep(.el-pagination) {
    // 整个分页器内容居中，不占满宽度
    width: auto;
    justify-content: center;

    // 「共 X 条」与后面页码拉开间距
    .el-pagination__total {
      margin-right: 15px;
    }

    // 页码 / 上一页 / 下一页：统一带边框的白色胶囊
    .el-pager li,
    .btn-prev,
    .btn-next {
      border: 1px solid var(--el-border-color);
      border-radius: 6px;
      background: var(--el-bg-color);
      margin: 0 3px;
      transition: color 0.15s ease, border-color 0.15s ease, background-color 0.15s ease;

      &:hover:not(.is-active):not(:disabled) {
        color: var(--el-color-primary);
        border-color: var(--el-color-primary);
      }
    }

    // 选中页：蓝底白字
    .el-pager li.is-active {
      background: var(--el-color-primary);
      border-color: var(--el-color-primary);
      color: #fff;
    }

    // 省略号按钮去边框（保持纯图标）
    .el-pager li.more {
      border: none;
      background: transparent;
    }

    // 每页条数下拉：带边框 + 收窄宽度
    .el-pagination__sizes {
      .el-select {
        width: 100px;
      }
      .el-select__wrapper {
        border-radius: 6px;
      }
    }

    // 前往跳转输入框：带边框圆角
    .el-pagination__jump .el-input__wrapper {
      border-radius: 6px;
    }
  }
}

// fillHeight
.table-card.is-fill-height {
  .table-card__body {
    overflow: hidden;
  }
}

// 表格本体
.table-card :deep(.el-table) {
  border-radius: 8px;
  overflow: hidden;

  // 1. 表头渐变
  th.el-table__cell {
    background: linear-gradient(180deg, #fafbfc 0%, #f0f2f5 100%) !important;
  }
  th.el-table-fixed-column--right {
    background: linear-gradient(180deg, #fafbfc 0%, #f0f2f5 100%) !important;
  }
  thead {
    color: var(--el-text-color-regular);
    font-size: 13px;
  }

  // 1. 排序箭头动效
  .caret-wrapper {
    transition: transform 0.2s ease;
  }
  .ascending .sort-caret.ascending {
    color: var(--el-color-primary);
  }
  .descending .sort-caret.descending {
    color: var(--el-color-primary);
  }

  // 行 hover
  .el-table__body tr {
    transition: background-color 0.15s ease;
  }
  .el-table__body tr:hover > td {
    background-color: var(--el-fill-color-light) !important;
  }

  // 3. 选中行左侧强调条
  .el-table__body tr.current-row > td:first-child {
    box-shadow: inset 3px 0 0 0 var(--el-color-primary);
  }

  // 2. 操作列按钮 hover 微缩放
  .el-button.is-link {
    transition: transform 0.15s ease;
    &:hover {
      transform: scale(1.08);
    }
  }

  // 5. 行进入动画：逐行递增延迟由 JS 设置（见 applyRowAnimation），不依赖固定数量
  .el-table__body tr {
    animation: table-row-enter 0.3s ease both;
  }
}

// 关闭表头背景
.table-card :deep(.el-table.no-header-bg) {
  th.el-table__cell,
  th.el-table-fixed-column--right {
    background: var(--el-table-header-bg-color) !important;
  }
}

@keyframes table-row-enter {
  from {
    opacity: 0;
  }
  to {
    opacity: 1;
  }
}

.table-card :deep(.el-table--striped .el-table__body tr.el-table__row--striped td) {
  background-color: var(--el-fill-color-lighter);
}

// 5. 加载骨架屏 shimmer
.table-card :deep(.el-loading-mask) {
  background-color: rgba(255, 255, 255, 0.6);
  &::after {
    content: '';
    position: absolute;
    inset: 0;
    background: linear-gradient(90deg, transparent 0%, rgba(0, 0, 0, 0.03) 50%, transparent 100%);
    animation: shimmer 1.5s ease-in-out infinite;
  }
}
@keyframes shimmer {
  0% {
    transform: translateX(-100%);
  }
  100% {
    transform: translateX(100%);
  }
}

// 深色模式
html.dark .table-card :deep(.el-table) {
  th.el-table__cell,
  th.el-table-fixed-column--right {
    background: linear-gradient(180deg, var(--el-table-header-bg-color) 0%, var(--el-fill-color) 100%) !important;
  }
}
html.dark .table-card :deep(.el-table.no-header-bg) {
  th.el-table__cell,
  th.el-table-fixed-column--right {
    background: var(--el-table-header-bg-color) !important;
  }
}
html.dark .table-card :deep(.el-loading-mask) {
  background-color: rgba(0, 0, 0, 0.4);
  &::after {
    background: linear-gradient(90deg, transparent 0%, rgba(255, 255, 255, 0.03) 50%, transparent 100%);
  }
}
.table-card :deep(.el-table--default) {
  border-color: var(--el-table-border-color);
}

// 表格内边框更细更淡
.table-card :deep(.el-table--border td),
.table-card :deep(.el-table--border th) {
  border-right-color: var(--el-border-color-lighter);
  border-bottom-color: var(--el-border-color-lighter);
}
.table-card :deep(.el-table--border) {
  border-color: var(--el-border-color-lighter);
}

// 6. 空状态增强
.table-card :deep(.el-empty) {
  padding: 48px 0;
  .el-empty__image {
    opacity: 0.6;
  }
}

// 表格设置面板
.table-settings {
  .settings-section {
    padding: 4px 0;
  }
  .settings-section__header {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 8px;
    font-size: 12px;
    color: #909399;
  }
  .column-item {
    display: flex;
    align-items: center;
    gap: 8px;
    padding: 6px 8px;
    border-radius: 4px;
    background: var(--el-fill-color-lighter);
    margin-bottom: 4px;
    cursor: default;
    transition: background 0.15s;

    &:hover {
      background: var(--el-fill-color-light);
    }
  }
  .column-item.is-draggable {
    cursor: grab;
    &:active {
      cursor: grabbing;
    }
  }
  .drag-handle {
    cursor: grab;
    color: #909399;
    flex-shrink: 0;
    &:active {
      cursor: grabbing;
    }
    &.is-disabled {
      cursor: not-allowed;
      color: var(--el-text-color-disabled);
    }
  }
  .column-item.is-locked {
    cursor: not-allowed;
    &:hover {
      background: var(--el-fill-color-lighter);
    }
  }
  .setting-row {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 10px 0;
    border-bottom: 1px solid var(--el-border-color-lighter);
    font-size: 13px;
    color: var(--el-text-color-regular);

    &:last-child {
      border-bottom: none;
    }
  }
}

// 显示设置 checkbox 列表
.display-settings {
  padding: 4px 0;
}
.display-setting-item {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 6px 8px;
  border-radius: 4px;
  cursor: pointer;
  user-select: none;
  transition: background 0.12s;

  &:hover {
    background: var(--el-fill-color-light);
  }
}
.display-setting-checkbox {
  width: 14px;
  height: 14px;
  border-radius: 3px;
  border: 1.5px solid var(--el-border-color);
  display: inline-flex;
  align-items: center;
  justify-content: center;
  flex-shrink: 0;
  transition: background 0.12s, border-color 0.12s;
  color: #fff;

  &.is-checked {
    background: var(--el-color-primary);
    border-color: var(--el-color-primary);
  }
}
.display-setting-label {
  font-size: 13px;
  color: var(--el-text-color-regular);
}

// 自动刷新指示：倒计时进度环
.auto-refresh-indicator {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  cursor: pointer;
  user-select: none;
}
.arc-ring {
  position: relative;
  width: 28px;
  height: 28px;
  border-radius: 50%;
  display: inline-flex;
  align-items: center;
  justify-content: center;
  // 进度环：剩余时间越少，圆锥填充越少
  background: conic-gradient(
    var(--el-color-success) calc(var(--arc-progress, 100%) * 3.6 / 100 * 1deg),
    var(--el-color-success-light-8) 0
  );
  transition: background 0.95s linear;

  &::after {
    content: '';
    position: absolute;
    inset: 3px;
    border-radius: 50%;
    background: var(--el-bg-color);
  }
  &:hover {
    filter: brightness(0.97);
  }
}
.arc-ring__value {
  position: relative;
  z-index: 1;
  font-size: 11px;
  font-weight: 600;
  font-variant-numeric: tabular-nums;
  color: var(--el-color-success);
  line-height: 1;
}

// 计时器图标旋转（启用态）
.tc-timer-spin {
  animation: tc-timer-rotate 4s linear infinite;
}
@keyframes tc-timer-rotate {
  to {
    transform: rotate(360deg);
  }
}

// 自动刷新面板
.auto-refresh-panel {
  .arp-header {
    display: flex;
    align-items: center;
    padding-bottom: 10px;
    margin-bottom: 10px;
    border-bottom: 1px solid var(--el-border-color-lighter);
  }
  .arp-title {
    display: inline-flex;
    align-items: center;
    gap: 6px;
    font-size: 13px;
    font-weight: 600;
    color: var(--el-text-color-primary);
  }
  .arp-body {
    overflow: hidden;
  }
  .arp-intervals {
    display: flex;
    flex-direction: column;
    gap: 6px;
  }
  .arp-interval {
    width: 100%;
    height: 32px;
    border: 1px solid var(--el-border-color);
    border-radius: 6px;
    background: var(--el-bg-color);
    color: var(--el-text-color-regular);
    font-size: 12px;
    cursor: pointer;
    transition: border-color 0.15s ease, background 0.15s ease, color 0.15s ease;

    &:hover {
      border-color: var(--el-color-primary);
      color: var(--el-color-primary);
    }
    &.is-active {
      border-color: var(--el-color-primary);
      background: var(--el-color-primary);
      color: #fff;
      font-weight: 600;
    }
  }
  .arp-next {
    display: flex;
    align-items: center;
    gap: 6px;
    margin-top: 12px;
    padding: 8px 10px;
    border-radius: 6px;
    background: var(--el-color-success-light-9);
    font-size: 12px;
    color: var(--el-text-color-regular);

    b {
      color: var(--el-color-success);
      font-variant-numeric: tabular-nums;
      font-weight: 600;
    }
  }
  .arp-next-dot {
    width: 6px;
    height: 6px;
    border-radius: 50%;
    background: var(--el-color-success);
    flex-shrink: 0;
    animation: pulse-dot 2s ease-in-out infinite;
  }
}

@keyframes pulse-dot {
  0%,
  100% {
    opacity: 1;
  }
  50% {
    opacity: 0.4;
  }
}
</style>
