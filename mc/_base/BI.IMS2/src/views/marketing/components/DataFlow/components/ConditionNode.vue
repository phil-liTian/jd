<template>
  <div class="condition-node-container">
    <ButtonNode buttonType="condition" :data="props.data">+ 添加并行节点</ButtonNode>
    <div class="condition-node-list">
      <div class="condition-node-item" v-for="node in props.data.children" :key="node.id" :style="styleObj">
        <!-- 左侧的竖线 -->
        <div v-if="props.data.children.length > 1" class="condition-node-item-line condition-node-item-line--first"></div>
        <!-- 右侧的竖线 -->
        <div v-if="props.data.children.length > 1" class="condition-node-item-line condition-node-item-line--last"></div>
        <!-- 连接竖线和节点的水平线 -->
        <div class="condition-node-item-linkline" v-if="!isHideArrow"></div>

        <div class="condition-node-item-inner">
          <Node :data="node"></Node>
          <!-- 连接较短分支和分支整体右侧的水平线 -->
          <div class="condition-node-item-linkcrossline"></div>
        </div>
      </div>
    </div>
    <!-- 箭头 -->
    <ArrowLine :showArrow="showArow">
      <!-- 按钮 -->
      <ButtonNode v-if="props.data.children?.length > 1" buttonType="normal" :data="props.data"></ButtonNode>
    </ArrowLine>
  </div>
</template>

<script setup lang="ts">
import Node from './Node.vue'
import ButtonNode from './ButtonNode.vue'
import ArrowLine from './ArrowLine.vue'
import _common from '../utils/index'

interface Props {
  data: any
}
const props = withDefaults(defineProps<Props>(), {
  data: {},
})

const injectWorkflowData = inject('workflowData')
const workflowData = computed(() => injectWorkflowData.value)
const injectShowNodeButton = inject('showNodeButton')
const injectReadonly = inject('readonly')

const showArow = computed(() => {
  const isInnerLast = _common.isInnerLastChildren(workflowData.value, props.data.id, props.data.nodeType)
  return !isInnerLast
})

const showNodeButton = computed(() => injectShowNodeButton.value)
const readonly = computed(() => injectReadonly.value)

const isHideArrow = computed(() => {
  return (!showNodeButton.value || readonly.value) && props.data.children?.length === 1
})

const styleObj = computed(() => {
  if (isHideArrow.value) {
    return { paddingTop: '0px' }
  } else {
    return {}
  }
})
</script>

<style lang="scss" scoped>
$line-color: #7389a7;
$line-height: 50px;

.condition-node-container {
  position: relative;
  display: flex;
  align-items: center;
  flex-direction: column;

  .condition-node-list {
    display: flex;

    .condition-node-item {
      position: relative;
      padding-top: $line-height;

      .condition-node-item-line {
        position: absolute;
        left: 0;
        width: 100%;
        border: 1px solid $line-color;
        &.condition-node-item-line--first {
          top: 0;
        }
        &.condition-node-item-line--last {
          bottom: 0;
        }
      }

      &:first-of-type {
        > .condition-node-item-line {
          left: 50%;
          width: 50%;
        }
      }

      &:last-of-type {
        > .condition-node-item-line {
          left: 0;
          width: 50%;
        }
      }

      .condition-node-item-linkline {
        position: absolute;
        height: $line-height;
        top: 0px;
        left: 50%;
        transform: translateX(-50%);
        border: 1px solid $line-color;
        &::after {
          content: '';
          position: absolute;
          left: 50%;
          bottom: 0;
          border-top: 10px solid $line-color;
          border-left: 6px solid transparent;
          border-right: 6px solid transparent;
          border-bottom: none;
          transform: translateX(-50%);
        }
      }

      .condition-node-item-inner {
        display: flex;
        align-items: center;
        flex-direction: column;
        height: 100%;

        // 连接较短分支和分支整体右侧的水平线
        .condition-node-item-linkcrossline {
          flex-grow: 1;
          border: 1px solid $line-color;
        }
      }
    }
  }
}
</style>
