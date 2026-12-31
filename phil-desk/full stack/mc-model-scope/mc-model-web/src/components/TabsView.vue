<template>
  <div class="tabs-view">
    <div class="tabs-top-line" :key="activeName"></div>
    <div class="tabs-wrapper">
      <button
        v-show="showScrollBtn"
        class="scroll-btn scroll-left"
        :class="{ visible: canScrollLeft }"
        @click="scrollTabs(-240)"
      >
        <Icon icon="ep:arrow-left" />
      </button>
      <div class="tabs-scroll" ref="tabsScrollRef" @scroll="onScroll" @wheel="onTabsWheel">
        <VueDraggable
          v-model="tabs"
          :animation="150"
          :filter="'.affix'"
          :prevent-on-filter="false"
          item-key="name"
          class="tabs-list"
          @update:model-value="onDragUpdate"
          @end="onDragEnd"
        >
          <div
            v-for="element in tabs"
            :key="element.name"
            :class="['tab-item', { active: isActive(element), affix: element.affix, closing: closingSet.has(element.name) }]"
            @click.middle.prevent="!element.affix && closeTabWithUndo(element)"
            @click="toTab(element)"
            @dblclick="isActive(element) && tabsStore.refreshTab(element.name)"
            @contextmenu.prevent="showContextMenu($event, element)"
          >
            <Icon
              :icon="element.affix && element.name !== 'home' ? 'ri:pushpin-fill' : getTabIcon(element.name)"
              class="tab-pin-icon"
            />
            <span class="tab-title">{{ element.title }}</span>
            <Icon
              v-if="!element.affix"
              icon="ep:close"
              class="tab-close"
              @click.stop="closeTabWithUndo(element)"
            />
          </div>
        </VueDraggable>
      </div>
      <button
        v-show="showScrollBtn"
        class="scroll-btn scroll-right"
        :class="{ visible: canScrollRight }"
        @click="scrollTabs(240)"
      >
        <Icon icon="ep:arrow-right" />
      </button>
    </div>

    <el-dropdown class="tabs-actions" trigger="click">
      <span class="tabs-actions-trigger">
        <Icon icon="ri:arrow-down-s-line" />
      </span>
      <template #dropdown>
        <el-dropdown-menu>
          <el-dropdown-item
            v-for="item in activeMenuItems"
            :key="item.key"
            :disabled="item.disabled"
            @click="!item.disabled && handleMenuAction(item.key, activeName)"
          >
            <Icon :icon="item.icon" class="dropdown-icon" />{{ item.label }}
          </el-dropdown-item>
        </el-dropdown-menu>
      </template>
    </el-dropdown>

    <div
      v-if="visibleMenu"
      class="tabs-context-menu"
      :style="{ left: menuX + 'px', top: menuY + 'px' }"
    >
      <div
        v-for="item in selectedMenuItems"
        :key="item.key"
        class="menu-item"
        :class="{ disabled: item.disabled }"
        @click="onContextMenuItemClick(item, selectedName)"
      >
        <Icon :icon="item.icon" class="menu-icon" />{{ item.label }}
      </div>
    </div>

    <transition name="undo-fade">
      <div v-if="undoInfo" class="tab-undo-toast">
        <span>已关闭「{{ undoInfo.title }}」</span>
        <a @click="doUndo">撤销</a>
      </div>
    </transition>
  </div>
</template>

<script setup lang="ts">
import { ref, reactive, watch, onMounted, onUnmounted, nextTick, computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { Icon } from '@iconify/vue'
import { VueDraggable } from 'vue-draggable-plus'
import useTabsStore, { type TabItem, getTabIcon } from '@s/modules/tabs'

const route = useRoute()
const router = useRouter()
const tabsStore = useTabsStore()

const tabs = ref<TabItem[]>([...tabsStore.tabs])

watch(() => tabsStore.tabs, (val) => {
  tabs.value = [...val]
}, { deep: true })

const isActive = (tab: TabItem) => route.name === tab.name

const toTab = (tab: TabItem) => {
  if (route.name !== tab.name || route.fullPath !== tab.path) {
    router.push(tab.path)
  }
}

const closeTabWithUndo = (tab: TabItem) => {
  if (tab.affix) return
  const rawName = tab.name
  const rawPath = tab.path
  const rawTitle = tab.title
  const wasActive = route.name === rawName

  const doClose = () => {
    closingSet.delete(rawName)
    tabsStore.closeTab(rawName, router)

    if (undoTimer.value) clearTimeout(undoTimer.value)

    undoInfo.value = { name: rawName, path: rawPath, title: rawTitle, wasActive }

    undoTimer.value = setTimeout(() => {
      undoInfo.value = null
      undoTimer.value = null
    }, 5000)
  }

  if (prefersReducedMotion()) {
    doClose()
    return
  }
  closingSet.add(rawName)
  setTimeout(doClose, EXIT_MS)
}

const undoInfo = ref<{ name: string; path: string; title: string; wasActive: boolean } | null>(null)
const undoTimer = ref<ReturnType<typeof setTimeout> | null>(null)

const doUndo = () => {
  const info = undoInfo.value
  if (!info) return
  if (undoTimer.value) clearTimeout(undoTimer.value)
  undoTimer.value = null
  undoInfo.value = null

  if (!tabsStore.tabs.some((t) => t.name === info.name)) {
    tabsStore.tabs.push({ name: info.name, path: info.path, title: info.title })
    if (info.wasActive && route.name !== info.name) {
      router.push(info.path)
    }
  }
}

const visibleMenu = ref(false)
const menuX = ref(0)
const menuY = ref(0)
const selected = ref<TabItem | null>(null)

const tabsScrollRef = ref<HTMLElement | null>(null)

const showScrollBtn = ref(false)
const canScrollLeft = ref(false)
const canScrollRight = ref(false)

const checkScroll = () => {
  const el = tabsScrollRef.value
  if (!el) return
  const overflowed = el.scrollWidth > el.clientWidth + 2
  showScrollBtn.value = overflowed
  if (overflowed) {
    canScrollLeft.value = el.scrollLeft > 2
    canScrollRight.value = el.scrollLeft + el.clientWidth < el.scrollWidth - 2
  } else {
    canScrollLeft.value = false
    canScrollRight.value = false
  }
}

const onScroll = () => checkScroll()

const scrollTabs = (offset: number) => {
  tabsScrollRef.value?.scrollBy({ left: offset, behavior: 'smooth' })
}

let resizeObserver: ResizeObserver | null = null

watch(() => route.fullPath, () => { nextTick(checkScroll) })
watch(() => tabsStore.tabs.length, () => { nextTick(checkScroll) })
watch(tabs, () => { nextTick(checkScroll) }, { flush: 'post' })

const onTabsWheel = (e: WheelEvent) => {
  const el = tabsScrollRef.value
  if (!el) return
  if (el.scrollWidth > el.clientWidth) {
    const delta = Math.abs(e.deltaX) > Math.abs(e.deltaY) ? e.deltaX : e.deltaY
    el.scrollLeft += delta
    e.preventDefault()
  }
}

const showContextMenu = (e: MouseEvent, tab: TabItem) => {
  selected.value = tab
  menuX.value = e.clientX
  menuY.value = e.clientY
  visibleMenu.value = true
  nextTick(() => {
    const menuEl = document.querySelector('.tabs-context-menu') as HTMLElement | null
    if (!menuEl) return
    const rect = menuEl.getBoundingClientRect()
    if (rect.right > window.innerWidth) {
      menuX.value = window.innerWidth - rect.width - 12
    }
    if (rect.bottom > window.innerHeight) {
      menuY.value = window.innerHeight - rect.height - 12
    }
    menuEl.style.left = menuX.value + 'px'
    menuEl.style.top = menuY.value + 'px'
  })
}

const hideMenu = () => {
  visibleMenu.value = false
}

interface MenuItem {
  key: string
  icon: string
  label: string
  disabled: boolean
}

const getMenuItems = (name: string | undefined): MenuItem[] => {
  const idx = name ? tabsStore.tabs.findIndex((t) => t.name === name) : -1
  const tab = idx !== -1 ? tabsStore.tabs[idx] : undefined
  const canCloseLeft = tab ? idx > 0 && tabsStore.tabs.slice(0, idx).some((t) => !t.affix) : false
  const canCloseRight = tab ? idx < tabsStore.tabs.length - 1 && tabsStore.tabs.slice(idx + 1).some((t) => !t.affix) : false
  const canCloseOthers = name ? tabsStore.tabs.some((t) => t.name !== name && !t.affix) : false
  return [
    { key: 'refresh', icon: 'ri:refresh-line', label: '刷新当前', disabled: !tab },
    { key: 'pin', icon: tab?.affix ? 'ri:pushpin-off-line' : 'ri:pushpin-line', label: tab?.affix ? '取消固定' : '固定当前', disabled: !tab },
    { key: 'closeLeft', icon: 'ri:arrow-left-line', label: '关闭左侧', disabled: !canCloseLeft },
    { key: 'closeRight', icon: 'ri:arrow-right-line', label: '关闭右侧', disabled: !canCloseRight },
    { key: 'closeOthers', icon: 'ri:close-line', label: '关闭其他', disabled: !canCloseOthers },
    { key: 'closeAll', icon: 'ri:close-all-line', label: '关闭全部', disabled: false },
  ]
}

const activeName = computed(() => (route.name ? String(route.name) : undefined))
const selectedName = computed(() => selected.value?.name)
const activeMenuItems = computed(() => getMenuItems(activeName.value))
const selectedMenuItems = computed(() => getMenuItems(selectedName.value))

// 批量关闭：记录正在淡出的标签名（用于 :class 触发退出动画）
const closingSet = reactive(new Set<string>())
const STAGGER_MS = 45
const EXIT_MS = 200

const prefersReducedMotion = () =>
  typeof window !== 'undefined' &&
  window.matchMedia?.('(prefers-reduced-motion: reduce)').matches

// 依次渐隐后再真正删除；afterClose 在 store 更新后修正路由
const batchCloseWithStagger = (names: string[], afterClose: () => void) => {
  const targets = names.filter((n) => {
    const t = tabsStore.tabs.find((x) => x.name === n)
    return t && !t.affix
  })
  if (!targets.length) return

  if (prefersReducedMotion()) {
    tabsStore.closeMultiple(targets)
    afterClose()
    nextTick(checkScroll)
    return
  }

  targets.forEach((n, i) => {
    setTimeout(() => closingSet.add(n), i * STAGGER_MS)
  })
  const totalDelay = (targets.length - 1) * STAGGER_MS + EXIT_MS
  setTimeout(() => {
    tabsStore.closeMultiple(targets)
    targets.forEach((n) => closingSet.delete(n))
    afterClose()
    nextTick(checkScroll)
  }, totalDelay)
}

const fixActiveAfterClose = (name: string) => {
  if (route.name && !tabsStore.tabs.some((t) => t.name === route.name)) {
    const target = tabsStore.tabs.find((t) => t.name === name) || tabsStore.tabs[tabsStore.tabs.length - 1]
    if (target) router.push(target.path)
  }
}

const handleMenuAction = (action: string, name: string | undefined) => {
  if (!name) return
  const idx = tabsStore.tabs.findIndex((t) => t.name === name)
  const tab = idx !== -1 ? tabsStore.tabs[idx] : undefined
  switch (action) {
    case 'refresh':
      if (!tab) return
      tabsStore.refreshTab(name)
      break
    case 'pin':
      tabsStore.toggleAffix(name)
      break
    case 'closeLeft': {
      const names = tabsStore.tabs.slice(0, idx).map((t) => t.name)
      batchCloseWithStagger(names, () => fixActiveAfterClose(name))
      break
    }
    case 'closeRight': {
      const names = tabsStore.tabs.slice(idx + 1).map((t) => t.name)
      batchCloseWithStagger(names, () => fixActiveAfterClose(name))
      break
    }
    case 'closeOthers': {
      const names = tabsStore.tabs.filter((t) => t.name !== name).map((t) => t.name)
      batchCloseWithStagger(names, () => fixActiveAfterClose(name))
      break
    }
    case 'closeAll': {
      const names = tabsStore.tabs.map((t) => t.name)
      batchCloseWithStagger(names, () => {
        if (route.name && !tabsStore.tabs.some((t) => t.name === route.name)) {
          const target = tabsStore.tabs[tabsStore.tabs.length - 1]
          if (target) router.push(target.path)
        }
      })
      break
    }
  }
}

const onContextMenuItemClick = (item: MenuItem, name: string | undefined) => {
  if (item.disabled) return
  handleMenuAction(item.key, name)
  hideMenu()
}

const onDragUpdate = () => {
  tabsStore.$patch({ tabs: [...tabs.value] })
}

const onDragEnd = () => {
  const affixIdx = tabs.value.findIndex((t) => t.affix)
  if (affixIdx > 0) {
    const [affix] = tabs.value.splice(affixIdx, 1)
    if (affix) tabs.value.unshift(affix)
  }
  tabsStore.$patch({ tabs: [...tabs.value] })
  nextTick(checkScroll)
}

onMounted(() => {
  document.addEventListener('click', hideMenu)
  nextTick(checkScroll)
  resizeObserver = new ResizeObserver(() => {
    checkScroll()
  })
  if (tabsScrollRef.value) {
    resizeObserver.observe(tabsScrollRef.value)
  }
})
onUnmounted(() => {
  document.removeEventListener('click', hideMenu)
  resizeObserver?.disconnect()
})
</script>

<style lang="scss" scoped>
.tabs-view {
  position: relative;
  flex-shrink: 0;
  display: flex;
  align-items: center;
  justify-content: space-between;
  background:  rgb(250, 251, 252);
  padding: 5px 10px 0px;
  .tabs-top-line {
    position: absolute;
    top: 0;
    left: 0;
    height: 2px;
    width: 100%;
    background: linear-gradient(
      90deg,
      rgba(99, 102, 241, 0) 0%,
      #6366f1 20%,
      #8b5cf6 50%,
      #3b82f6 80%,
      rgba(59, 130, 246, 0) 100%
    );
    background-size: 200% 100%;
    transform-origin: left center;
    opacity: 0;
    box-shadow: 0 0 8px rgba(139, 92, 246, 0.6);
    animation: tab-line-slide 0.7s cubic-bezier(0.22, 1, 0.36, 1);
    &::after {
      content: '';
      position: absolute;
      top: 0;
      left: 0;
      height: 100%;
      width: 40%;
      background: linear-gradient(
        90deg,
        rgba(255, 255, 255, 0),
        rgba(255, 255, 255, 0.9),
        rgba(255, 255, 255, 0)
      );
      filter: blur(1px);
      animation: tab-line-shimmer 0.7s cubic-bezier(0.22, 1, 0.36, 1);
    }
  }
  .tabs-wrapper {
    position: relative;
    flex: 1;
    min-width: 0;
    overflow: hidden;
    display: flex;
    align-items: center;
  }
  .tabs-scroll {
    flex: 1;
    min-width: 0;
    overflow-x: auto;
    overflow-y: hidden;
    scrollbar-width: none;
    &::-webkit-scrollbar { display: none; }
  }
  .tabs-list {
    display: flex;
    gap: 8px;
    padding: 0 2px;
  }
  .tab-item {
    display: flex;
    align-items: center;
    max-width: 160px;
    height: 30px;
    padding: 0 10px;
    font-size: 13px;
    color: var(--el-text-color-secondary);
    background: var(--el-bg-color);
    border: 1px solid var(--el-border-color-light);
    border-radius: 8px;
    cursor: pointer;
    user-select: none;
    transition: color 0.25s ease-out, background 0.25s ease-out, border-color 0.25s ease-out;
    animation: tab-enter 0.3s ease-out;
    &.closing {
      transition: opacity 0.2s ease-in, transform 0.2s ease-in;
      opacity: 0;
      transform: scale(0.8);
      pointer-events: none;
    }
    &.active {
      color: var(--el-color-primary);
      .tab-pin-icon {
        color: var(--el-color-primary);
      }
    }
    &:hover:not(.active) {
      color: var(--el-color-primary);
    }
    .tab-title {
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }
    .tab-pin-icon {
      margin-right: 4px;
      font-size: 12px;
      flex-shrink: 0;
      color: var(--el-text-color-secondary);
    }
    .tab-close {
      margin-left: 6px;
      font-size: 12px;
      color: var(--el-text-color-secondary);
      transition: transform 0.2s, color 0.2s;
      &:hover {
        color: var(--el-color-danger);
        transform: rotate(90deg) scale(1.2);
      }
    }
  }
  @keyframes tab-enter {
    from {
      opacity: 0;
    }
    to {
      opacity: 1;
    }
  }
  @keyframes tab-line-slide {
    0% {
      transform: scaleX(0);
      opacity: 1;
      background-position: 0% 50%;
    }
    55% {
      transform: scaleX(1);
      opacity: 1;
    }
    100% {
      transform: scaleX(1);
      opacity: 0;
      background-position: 100% 50%;
    }
  }
  @keyframes tab-line-shimmer {
    0% {
      transform: translateX(-100%);
      opacity: 0;
    }
    20% {
      opacity: 1;
    }
    100% {
      transform: translateX(350%);
      opacity: 0;
    }
  }
  .scroll-btn {
    position: absolute;
    top: 0;
    bottom: 0;
    width: 22px;
    z-index: 3;
    display: flex;
    align-items: center;
    justify-content: center;
    padding: 0;
    margin: 0;
    cursor: pointer;
    border: 1px solid var(--el-border-color-light);
    background: var(--el-bg-color-overlay);
    color: var(--el-text-color-secondary);
    font-size: 13px;
    transition: opacity 0.2s, color 0.2s, background 0.2s;
    opacity: 0;
    pointer-events: none;
    &.visible {
      opacity: 1;
      pointer-events: auto;
    }
    &:hover {
      color: var(--el-color-primary);
      background: var(--el-fill-color-light);
    }
    &.scroll-left {
      left: 0;
      border-radius: 0 4px 4px 0;
      border-left: none;
    }
    &.scroll-right {
      right: 0;
      border-radius: 4px 0 0 4px;
      border-right: none;
    }
  }
  .tabs-indicator {
    display: none;
  }
}
.tabs-actions {
  flex-shrink: 0;
  margin-left: 8px;
  &-trigger {
    display: flex;
    align-items: center;
    justify-content: center;
    width: 30px;
    height: 30px;
    font-size: 18px;
    color: var(--el-text-color-regular);
    cursor: pointer;
    border: 1px solid var(--el-border-color-light);
    border-radius: 8px;
    background: var(--el-bg-color);
    &:hover {
      color: var(--el-color-primary);
      border-color: var(--el-color-primary);
    }
  }
}
.dropdown-icon {
  margin-right: 6px;
  font-size: 14px;
}
.tabs-context-menu {
  position: fixed;
  z-index: 2000;
  min-width: 140px;
  padding: 4px 0;
  background: var(--el-bg-color-overlay);
  border: 1px solid var(--el-border-color-light);
  border-radius: 4px;
  box-shadow: 0 2px 12px 0 rgba(0, 0, 0, 0.1);
  .menu-item {
    display: flex;
    align-items: center;
    padding: 6px 12px;
    font-size: 13px;
    color: var(--el-text-color-regular);
    cursor: pointer;
    &:hover {
      background: var(--el-fill-color-light);
    }
    &.disabled {
      color: #909399;
      cursor: not-allowed;
    }
    .menu-icon {
      margin-right: 6px;
      font-size: 14px;
    }
  }
}
@media (prefers-reduced-motion: reduce) {
  .tabs-view .tab-item {
    transition: none;
    animation: none;
  }
  .tabs-view .tabs-top-line {
    animation: none;
  }
  .tabs-view .tabs-top-line::after {
    animation: none;
    display: none;
  }
}
</style>

<style lang="scss" scoped>
.tab-undo-toast {
  position: fixed;
  bottom: 24px;
  right: 24px;
  z-index: 9999;
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 7px 14px;
  background: var(--el-bg-color-overlay);
  border: 1px solid var(--el-border-color-light);
  border-radius: 8px;
  box-shadow: 0 4px 12px rgba(0, 0, 0, 0.1);
  font-size: 13px;
  line-height: 1.4;
  color: var(--el-text-color-regular);
  a {
    color: var(--el-color-primary);
    cursor: pointer;
    font-weight: 500;
    flex-shrink: 0;
    &:hover {
      text-decoration: underline;
    }
  }
}
.undo-fade-enter-active {
  transition: opacity 0.25s ease-out, transform 0.25s ease-out;
}
.undo-fade-leave-active {
  transition: opacity 0.15s ease-in, transform 0.15s ease-in;
}
.undo-fade-enter-from,
.undo-fade-leave-to {
  opacity: 0;
  transform: translateY(8px);
}
</style>