<template>
  <el-dialog :title="props.title" v-model="showModal" width="1500" top="10vh" style="max-width: 90%" :show-close="false" :before-close="hanldeCloseModel">
    <div class="custom-tabs" :style="gradientStyle">
      <div class="tabs-header" v-if="subProject?.length > 1">
        <div class="tabs-nav-wrap">
          <span v-if="showPrevMore" class="tabs-nav-prev" @click="handlePrev">
            <el-icon><arrow-left /></el-icon>
          </span>
          <span v-if="showNextMore" class="tabs-nav-next" @click="handleNext">
            <el-icon><arrow-right /></el-icon>
          </span>
          <div class="tabs-nav-scroll" ref="navScroll">
            <div class="tabs-nav" ref="nav" :style="{ transform: `translateX(${navOffset}px)` }">
              <div
                v-for="(item, index) in subProject.slice(0, maxDisplayedTabs)"
                :key="item.mallID"
                class="tab-item"
                :class="{ active: currentMallId === item.mallID + '' }"
                @click="handleTabClick(item.mallID + '')"
              >
                {{ item.mallName }}
              </div>
              <el-dropdown v-if="subProject.length > maxDisplayedTabs" @command="handleMoreSelect" trigger="click" class="more-dropdown">
                <span class="more-text">
                  更多
                  <el-icon class="el-icon--right"><arrow-down /></el-icon>
                </span>
                <template #dropdown>
                  <el-dropdown-menu>
                    <el-dropdown-item
                      v-for="item in subProject.slice(maxDisplayedTabs)"
                      :key="item.mallID"
                      :command="item.mallID + ''"
                      :class="{ 'is-active': currentMallId === item.mallID + '' }"
                    >
                      {{ item.mallName }}
                    </el-dropdown-item>
                  </el-dropdown-menu>
                </template>
              </el-dropdown>
            </div>
          </div>
        </div>
      </div>
      <div class="tabs-content">
        <div class="custom-scroll-bar" v-for="(item, index) in subProject" :key="item.mallID" v-show="currentMallId === item.mallID + ''">
          <ShopBox
            v-if="activeComponents[item.mallID]"
            :mallId="item.mallID"
            :multiple="isMultiple"
            :ref="setItemRef(index)"
            @single-select="handleSingleSelect"
          />
        </div>
      </div>
    </div>
    <template #footer>
      <div class="dialog-footer">
        <el-button round type="primary" @click="handleConfirm" v-if="showConfirmBtn">确 定</el-button>
      </div>
    </template>
  </el-dialog>
</template>

<script setup lang="ts">
import useGlobalStore from '@/stores/global'
import ShopBox from './components/ShopBox.vue'

// 定义 GlobalStore 类型
interface GlobalStore {
  isGroupProject: boolean
  baseInfo: {
    groupModel?: {
      subProjs?: Array<{
        mallID: number | string
        mallName: string
      }>
    }
    project?: {
      mallID: number | string
      name: string
    }
  }
}

// 定义 emits
const emit = defineEmits<{
  (e: 'select-info', result: any, isMultiple: boolean): void
}>()

// 定义 props
const props = defineProps({
  title: {
    type: String,
    default: '选择商户',
  },
  status: {
    type: [Number, String],
    default: '', // 1: 正常, 0: 冻结, ''或不传(默认): 正常和冻结
  },
  data: {
    type: Array as () => (number | string)[],
    default: () => [],
  },
  showConfirmBtn: {
    type: Boolean,
    default: true,
  },
  showCancelBtn: {
    type: Boolean,
    default: true,
  },
  showDeleteBtn: {
    type: Boolean,
    default: false,
  },
})

const nav = ref<HTMLElement | null>(null)
const navScroll = ref<HTMLElement | null>(null)
const navOffset = ref(0)
const showPrevMore = ref(false)
const showNextMore = ref(false)
const activeComponents = ref<Record<string | number, boolean>>({})
const globalStore = useGlobalStore() as GlobalStore
const { isGroupProject, baseInfo } = globalStore
// 集团商场
const subProjs =
  baseInfo.groupModel?.subProjs?.map((item) => ({
    mallID: item.mallID,
    mallName: item.mallName,
  })) || []
// 单商场
const singleProjs = [{ mallID: baseInfo.project?.mallID, mallName: baseInfo.project?.name }]
const subProject = reactive(isGroupProject ? subProjs : singleProjs)
const showModal = ref(false)
const currentMallId = ref(baseInfo.project?.mallID + '')
const isMultiple = ref(true)
const itemRefs = ref([])
const maxDisplayedTabs = ref(5)

const gradientStyle = computed(() => ({
  '--before-opacity': showPrevMore.value ? 1 : 0,
  '--after-opacity': showNextMore.value ? 1 : 0,
}))

const setItemRef = (index) => {
  return (el) => {
    if (el) {
      itemRefs.value[index] = el
    }
  }
}

const hanldeCloseModel = (done: () => void) => {
  showModal.value = false
  // 重置选中态
  itemRefs.value.forEach((itemRef) => {
    itemRef?.resetSelectData()
  })
  done()
}

const handleConfirm = () => {
  showModal.value = false

  // 获取选中的商户数据
  const shopData: any = []
  itemRefs.value.forEach((itemRef) => {
    const subArr = itemRef?.getSelectData()
    shopData.push(...subArr)
  })

  // 重置选中态
  itemRefs.value.forEach((itemRef) => {
    itemRef?.resetSelectData()
  })

  emit('select-info', { data: shopData, isMultiple: isMultiple.value })
}

const scrollTop = () => {
  // 在下一个事件循环中重置滚动条位置
  nextTick(() => {
    const resultElements = document.querySelectorAll('.s-result')
    resultElements.forEach((el) => {
      el.scrollTop = 0
    })
  })
}

// 修改 handleClick
const handleTabClick = (mallId: string) => {
  currentMallId.value = mallId
  activeComponents.value[mallId] = true
  scrollTop()
}

// 新增处理单选的方法
const handleSingleSelect = (selectedMallId: string | number) => {
  if (!isMultiple.value) {
    itemRefs.value.forEach((itemRef, index) => {
      const mallId = subProject[index].mallID
      if (mallId !== selectedMallId && itemRef?.resetSelectData) {
        itemRef.resetSelectData()
      }
    })
  }
}

// 新增处理更多选项的方法
const handleMoreSelect = (mallId: string) => {
  currentMallId.value = mallId
  activeComponents.value[mallId] = true
  scrollTop()
}

const updateNavScroll = () => {
  if (!nav.value || !navScroll.value) return

  const navWidth = nav.value.offsetWidth
  const containerWidth = navScroll.value.offsetWidth
  const currentOffset = Math.abs(navOffset.value)

  // 只有当内容宽度大于容器宽度时才显示按钮
  const shouldShowButtons = navWidth > containerWidth

  showPrevMore.value = shouldShowButtons && currentOffset > 0
  showNextMore.value = shouldShowButtons && navWidth - containerWidth - currentOffset > 20

  // 处理边界情况
  if (!shouldShowButtons) {
    navOffset.value = 0
  } else if (currentOffset > navWidth - containerWidth) {
    // 防止过度滚动
    navOffset.value = -(navWidth - containerWidth)
  }
}

const handleNext = () => {
  if (!nav.value || !navScroll.value) return
  const navWidth = nav.value.offsetWidth
  const containerWidth = navScroll.value.offsetWidth
  const currentOffset = Math.abs(navOffset.value)

  // 每次滚动固定距离或剩余距离
  const scrollDistance = Math.min(containerWidth / 2, navWidth - containerWidth - currentOffset)
  navOffset.value = -(currentOffset + scrollDistance)
  updateNavScroll()
}

const handlePrev = () => {
  if (!navScroll.value) return
  const containerWidth = navScroll.value.offsetWidth
  const currentOffset = Math.abs(navOffset.value)

  // 每次滚动固定距离或剩余距离
  const scrollDistance = Math.min(containerWidth / 2, currentOffset)
  navOffset.value = -(currentOffset - scrollDistance)
  updateNavScroll()
}

// 监听窗口大小变化
const handleResize = () => {
  updateNavScroll()
}

onMounted(() => {
  nextTick(() => {
    setTimeout(() => {
      updateNavScroll()
    }, 1000)
  })
  window.addEventListener('resize', handleResize)
})

onBeforeUnmount(() => {
  window.removeEventListener('resize', handleResize)
})

// 修改 init 方法
const init = (e: any) => {
  isMultiple.value = e.isMultiple
  showModal.value = true
  const currentId = currentMallId.value
  if (currentId) {
    activeComponents.value[currentId] = true
    scrollTop()
  }
}

defineExpose({
  init,
})
</script>

<style lang="scss" scoped>
:deep(.el-dropdown-menu__item) {
  &.is-active {
    color: var(--el-color-primary);
    background-color: var(--el-color-primary-light-9);
  }
}

.custom-tabs {
  .tabs-header {
    border-bottom: 2px solid #e4e7ed;
    position: relative;
  }

  .tabs-nav-wrap {
    overflow: hidden;
    margin-bottom: -1px;
    position: relative;

    &::before,
    &::after {
      content: '';
      position: absolute;
      top: 0;
      bottom: 0;
      width: 30px;
      z-index: 1;
      pointer-events: none;
      transition: opacity 0.3s;
    }

    &::before {
      left: 0;
      background: linear-gradient(to right, #fff, rgba(255, 255, 255, 0));
      opacity: var(--before-opacity);
    }

    &::after {
      right: 0;
      background: linear-gradient(to left, #fff, rgba(255, 255, 255, 0));
      opacity: var(--after-opacity);
    }
  }

  .tabs-nav-scroll {
    overflow: hidden;
    white-space: nowrap;
  }

  .tabs-nav-prev,
  .tabs-nav-next {
    position: absolute;
    cursor: pointer;
    line-height: 40px;
    font-size: 18px;
    color: #909399;
    width: 20px;
    text-align: center;
    z-index: 2;

    &:hover {
      color: var(--el-color-primary);
    }
  }

  .tabs-nav-prev {
    left: 0;
  }

  .tabs-nav-next {
    right: 0;
  }

  .tabs-nav {
    position: relative;
    transition: transform 0.3s ease-in-out;
    white-space: nowrap;
    display: inline-block;
  }

  .tab-item {
    padding: 0 20px;
    height: 40px;
    box-sizing: border-box;
    line-height: 40px;
    display: inline-block;
    list-style: none;
    font-size: 14px;
    font-weight: 500;
    color: #303133;
    position: relative;
    cursor: pointer;

    &:hover {
      color: var(--el-color-primary);
    }

    &.active {
      color: var(--el-color-primary);
      border-bottom: 2px solid var(--el-color-primary);
    }
  }

  .more-text {
    font-size: 14px;
    color: #303133;
    cursor: pointer;
    display: inline-flex;
    align-items: center;
    padding: 0 20px;
    height: 40px;

    &:hover {
      color: var(--el-color-primary);
    }
  }
}

.tabs-content {
  padding: 15px 0;
}
</style>
