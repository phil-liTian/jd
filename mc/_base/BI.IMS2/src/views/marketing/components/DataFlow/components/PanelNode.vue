<template>
  <div
    ref="nodePanelRef"
    id="node-panel"
    v-if="isShow"
    @mousedown.stop=""
    @mouseup.stop=""
    @click.stop=""
    :style="{ top: top + 'px', left: left + 'px', transform: 'scale(' + props.scale + ')' }"
  >
    <template v-for="(item, index) in nextNodeList" :key="index">
      <el-popover :width="350" :show-after="450" :hide-after="0" :offset="5">
        <template #reference>
          <div class="item" :class="{ 'item--disabled': item.disabled }" @click.stop="createNode(item)">
            <div class="icon" :style="'background: ' + item.bgColor"><Icon :id="item.iconName"></Icon></div>
            <div class="name">{{ item.name }}</div>
          </div>
        </template>
        <template #default>
          <div style="font-size: 12px">{{ item.desc }}</div>
        </template>
      </el-popover>
    </template>
  </div>
</template>

<script setup lang="ts">
import _common from '../utils/index'
import { emitter } from '@/utils/eventBus'
import _ from 'lodash'

interface Props {
  scale: number
}

const props = withDefaults(defineProps<Props>(), {
  scale: 1,
})

const nextNodeList = ref([])
const isShow = ref(false)
const top = ref('')
const left = ref('')
const nodePanelRef = ref(null)

let prevNodeData = {}
let prevNodeIds = {}

const injectWorkflowData = inject('workflowData')
const workflowData = computed(() => injectWorkflowData.value)

const injectWorkflowDataSubmit = inject('workflowDataSubmit')
const workflowDataSubmit = computed(() => injectWorkflowDataSubmit.value)

const injectNodeList = inject('nodeList')
const nodeList = computed(() => injectNodeList.value)

// 点击图标创建节点
const createNode = (item) => {
  const { disabled } = item
  if (disabled) return
  isShow.value = false
  emitter.emit('change', { event: 'add', data: { data: item, parentId: prevNodeIds, parentNode: prevNodeData, buttonType: 'pannel' } })
}

const findNodeCount = (targetNode) => {
  let count = 0
  function getParentCount(node) {
    for (let i = 0; i < workflowDataSubmit.value.length; i++) {
      let item = workflowDataSubmit.value[i]
      const realNode = node.parentNodeType === 'decision' ? node.children[0] : node
      if (item.type === 4 && realNode?.parentId?.includes(item.id)) {
        count++
        getParentCount(item)
      }
      if (count >= 5) {
        break
      }
    }
  }
  getParentCount(targetNode)
  return count
}

// 是否需要过滤判断节点
const needFilterDecision = (targetNode) => {
  let isMatch = false
  /**
   *  1.如果上一个节点是条件节点则下一个节点不能添加条件节点
   *  2.条件节点是否分支中跟的条件节点上一个节点不能添加条件节点
   *  3.条件节点是否分支中添加条件节点需要判断嵌套层级，最多只能嵌套5层
   * */

  // 是否存在条件节点
  function findDecisionChildren(item) {
    let hasDecision = false
    if (targetNode.parentNodeType === 'decision') {
      hasDecision = item.parentId?.includes(targetNode.cid) && targetNode.children[0]?.type === 4
    } else {
      hasDecision = item.parentId?.includes(targetNode.id)
    }
    return hasDecision
  }

  if (
    (targetNode.type == 4 && targetNode.parentNodeType !== 'decision') ||
    workflowDataSubmit.value.some((item) => item.type === 4 && findDecisionChildren(item)) ||
    ((targetNode.parentNodeType === 'decision' || targetNode.type === 11) && findNodeCount(targetNode) >= 5)
  ) {
    isMatch = true
  }
  return isMatch
}

// 展示图片面板
const showPanel = (options) => {
  prevNodeData = options.data

  // 获取父元素和子元素,判断支持添加哪些节点类型
  const parentNodes = _common.getParentIdsAndTypes(prevNodeData)
  const ids = parentNodes.map((item) => item.id)
  prevNodeIds = ids

  // 排除空节点的父元素
  const realParentNodes = []
  parentNodes.forEach((item) => {
    if (item.type === 11) {
      const filterData = workflowDataSubmit.value.filter((item2) => item.parentId?.includes(item2.id))
      realParentNodes.push(...filterData)
    } else {
      realParentNodes.push(item)
    }
  })
  const types = realParentNodes.map((item) => item.type)

  let parentNodesType = [...new Set(types)]

  let filterType = parentNodesType.map((item) => nodeList.value.find((item1) => item1.type === item)?.children)
  let childrenTypes = _common.getIntersection(filterType)

  // 判断节点，特殊处理
  if (needFilterDecision(options.data)) {
    childrenTypes = childrenTypes.filter((item) => item !== 4)
  }

  let displayNode = nodeList.value.filter((item) => childrenTypes?.includes(item.type)) // 获取父元素支持添加的元素类型
  let childrenNodes =
    ids.length === 1 ? _common.getNodeChildrens(workflowData.value, prevNodeData) : _common.getNodeChildrensByParentIds(workflowData.value, ids)

  // 排除空节点的子元素
  const realChildrenNodes = []
  childrenNodes.forEach((item) => {
    if (item.type === 11) {
      // 如果子节点类型是空节点，则继续查找空节点的子节点
      const filterData = workflowDataSubmit.value.filter((item2) => item2.parentId?.includes(item.id))
      realChildrenNodes.push(...filterData)
    } else {
      realChildrenNodes.push(item)
    }
  })

  const types2 = realChildrenNodes.map((item) => item.type) // 获取子节点类型
  const childrenNodesType = [...new Set(types2)]

  // 注意：一个营销计划只能添加一个A/B测试节点
  if (displayNode.find((item) => item.type === 10)) {
    const isMatch = workflowDataSubmit.value.find((item) => item.type === 10)
    if (isMatch) {
      displayNode = displayNode.filter((item) => item.type !== 10)
    }
  }

  if (childrenNodesType.length) {
    displayNode.forEach((item) => {
      let showNode = childrenNodesType.some((item2) => {
        return item.children.includes(item2)
      })
      if (showNode) {
        item.disabled = false
      } else {
        item.disabled = true
      }
    })
  } else {
    displayNode.forEach((item) => {
      item.disabled = false
    })
  }

  nextNodeList.value = displayNode.filter((item) => !item.disabled)

  if (nextNodeList.value.length) {
    // 显示面板
    isShow.value = true

    nextTick(() => {
      const panelWidth = nodePanelRef.value?.clientWidth
      let topVal = options.position.pageY - options.position.offsetY
      let leftVal = options.position.pageX - options.position.offsetX + 30

      if (panelWidth > window.innerWidth - leftVal) {
        leftVal = leftVal - panelWidth - 40
      }

      top.value = topVal
      left.value = leftVal
      // 监听滚动事件
      addEvent()
    })
  } else {
    ElMessage.error({ message: '当前位置暂不支持添加营销节点', duration: 1500 })
  }
}

// 隐藏面板
const hidePanel = () => {
  isShow.value = false
  removeEvent()
}

const handleScroll = () => {
  hidePanel()
}

const handleMouseDown = (event) => {
  const myRegion = document.getElementById('node-panel')
  if (myRegion) {
    // 检查点击是否在特定区域内
    const rect = myRegion.getBoundingClientRect()
    let isInsideRegion = event.clientX >= rect.left && event.clientX <= rect.right && event.clientY >= rect.top && event.clientY <= rect.bottom
    // 根据点击位置隐藏或显示特定区域
    if (!isInsideRegion) {
      isShow.value = false
    }
  }
}

const addEvent = () => {
  document.getElementById('dragger')?.addEventListener('scroll', handleScroll)
  document.addEventListener('mousedown', handleMouseDown)
}

const removeEvent = () => {
  document.getElementById('dragger')?.removeEventListener('scroll', handleScroll)
  document.removeEventListener('mousedown', handleMouseDown)
}

onBeforeUnmount(() => {
  removeEvent()
})

defineExpose({
  showPanel,
  hidePanel,
})
</script>

<style lang="scss" scoped>
#node-panel {
  display: flex;
  transform-origin: 0 center;
  align-items: center;
  justify-content: center;
  position: fixed;
  z-index: 101;
  padding: 0 10px;
  background: #ffffff;
  box-shadow: 0px 1px 4px 1px rgba(0, 0, 0, 0.15);
  border-radius: 8px;
  .item {
    position: relative;
    display: flex;
    margin: 6px;
    align-items: center;
    justify-content: center;
    flex-direction: column;
    cursor: pointer;
    &.item--disabled {
      filter: grayscale(100);
      cursor: not-allowed;
    }
    &:hover {
      .icon {
        box-shadow: 0px 0px 10px 0 rgba(173, 173, 173, 0.5);
      }
    }
    .icon {
      display: flex;
      align-items: center;
      justify-content: center;
      flex-direction: column;
      width: 45px;
      height: 45px;
      margin: 4px 4px;
      font-size: 12px;
      border-radius: 50%;
    }
    .iconfont {
      font-size: 22px;
      color: #fff;
    }
    .name {
      font-size: 12px;
      color: #666;
    }
  }
}
</style>
