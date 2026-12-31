<template>
  <div class="normal-node-container">
    <div class="normal-node-wrapper">
      <template v-if="props.data.parentNodeType !== 'decision'">
        <!-- 节点内容 -->
        <NodeContent :data="props.data" :sendCount="sendCount"></NodeContent>
        <!-- 箭头 -->
        <ArrowLine v-if="!['decision'].includes(props.data.nodeType)" :showArrow="showArrow">
          <div class="normal-node-count-tag">
            <CountTag :guid="props.data.id" :type="props.data.type" :isNewNode="props.data.isNewNode || false" @change="handleChangeCount"></CountTag>
          </div>
          <!-- 按钮 -->
          <ButtonNode v-if="showButtun" buttonType="normal" :data="props.data"></ButtonNode>
        </ArrowLine>
      </template>
    </div>

    <!-- 递归渲染后续节点 -->
    <template v-if="props.data.nodeType !== 'decision'">
      <Node v-for="node in props.data.children || []" :key="node.id" :data="node"></Node>
    </template>
  </div>
</template>

<script setup lang="ts">
import _common from '../utils/index'
import ArrowLine from './ArrowLine.vue'
import Node from './Node.vue'
import ButtonNode from './ButtonNode.vue'
import NodeContent from './NodeContent.vue'
import CountTag from './CountTag.vue'

interface Props {
  sendCount?: number
  data: any
}
const props = withDefaults(defineProps<Props>(), {
  sendCount: 0,
  data: {},
})

const count1 = ref(0)
const sendCount = computed(() => Math.max(props.sendCount, count1.value))

const injectWorkflowData = inject('workflowData')
const workflowData = computed(() => injectWorkflowData.value)

const injectWorkflowDataSubmit = inject('workflowDataSubmit')
const workflowDataSubmit = computed(() => injectWorkflowDataSubmit.value)

const injectSendEvents = inject('sendEvents')
const sendEvents = computed(() => injectSendEvents.value)

const injectReadonly = inject('readonly')
const readonly = computed(() => injectReadonly.value)

const injectShowNodeButton = inject('showNodeButton')
const showNodeButton = computed(() => injectShowNodeButton.value)

const showArrow = computed(() => {
  const parentNodeType = _common.getNodeParentNodeType(workflowData.value, props.data.id)?.nodeType
  // 行为事件、营销关系节点后面跟并行节点，特殊处理
  if ([0, 12].includes(props.data.type)) {
    const findItems = workflowDataSubmit.value.filter((item) => item.parentId?.includes(props.data.id) && item.type !== 0)
    const isCondition = findItems?.length && findItems.every((item) => item.type === 3)
    if ((readonly.value || !showNodeButton.value) && isCondition && findItems?.length === 1) return true
    if (isCondition) return false
  }
  if (['decision', 'condition'].includes(props.data.nodeType) || ['ab', 'decision', 'condition'].includes(parentNodeType)) {
    return props.data.children?.length > 0
  }
  return !_common.isOutsideLastChildren(workflowData.value, props.data.id)
})

const showButtun = computed(() => {
  return (
    props.data.type !== 'start' &&
    !(props.data.type === 0 && workflowData.value[props.data.index]?.type === '') &&
    !(props.data.type === 0 && !sendEvents.value.length)
  )
})

const handleChangeCount = (value: number) => {
  count1.value = value
}
</script>

<style lang="scss" scoped>
.normal-node-container {
  position: relative;
  display: flex;
  align-items: center;
  flex-direction: column;
  flex-shrink: 0;
}

.normal-node-wrapper {
  display: flex;
  align-items: center;
  flex-direction: column;
}

.normal-node-count-tag {
  position: absolute;
  top: 10px;
  left: 50%;
  transform: translateX(-50%);
  z-index: 2;
}
</style>
