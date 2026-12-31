<template>
  <div class="ab-node-container">
    <NodeContent :data="props.data"></NodeContent>
    <div class="ab-node-item-linklinetop"></div>
    <div class="ab-node-wrapper">
      <!-- 连接竖线和节点的水平线 -->
      <div class="ab-node-item-list">
        <div class="ab-node-item" v-for="(node, index) in props.data.children" :key="node.id">
          <div class="node-tag">分支{{ index + 1 }}</div>
          <!-- 左侧的竖线 -->
          <div class="ab-node-item-line ab-node-item-line--first"></div>
          <!-- 右侧的竖线 -->
          <div class="ab-node-item-line ab-node-item-line--last"></div>
          <!-- 连接竖线和节点的水平线 -->
          <div class="ab-node-item-linkline has-arrow"></div>

          <div class="ab-node-item-inner">
            <Node :data="node"></Node>
            <!-- 连接较短分支和分支整体右侧的水平线 -->
            <div class="ab-node-item-linkcrossline"></div>
          </div>
        </div>
      </div>
    </div>
    <!-- 箭头 -->
    <ArrowLine :showArrow="showArow"></ArrowLine>
  </div>
</template>

<script setup lang="ts">
import _common from '../utils/index'
import Node from './Node.vue'
import ArrowLine from './ArrowLine.vue'
import NodeContent from './NodeContent.vue'

interface Props {
  data: any
}
const props = withDefaults(defineProps<Props>(), {
  data: {},
})

const injectWorkflowData = inject('workflowData')
const workflowData = computed(() => injectWorkflowData.value)

const showArow = computed(() => {
  const isInnerLast = _common.isInnerLastChildren(workflowData.value, props.data.id, props.data.nodeType)
  return !isInnerLast
})
</script>

<style lang="scss" scoped>
$line-color: #7389a7;
$line-height: 100px;

.ab-node-container {
  position: relative;
  display: flex;
  align-items: center;
  flex-direction: column;
  > .ab-node-item-linklinetop {
    height: 30px;
    border: 1px solid $line-color;
  }
  .ab-node-wrapper {
    position: relative;
    margin: 0 30px;
    .node-tag {
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 12px;
      position: absolute;
      transform: translateX(-50%);
      left: 50%;
      top: 20px;
      width: 50px;
      height: 24px;
      background: #ffffff;
      border: 1px solid #d9e0ed;
      color: #666;
      border-radius: 20px;
      z-index: 2;
    }
    .ab-node-item-list {
      display: flex;
      justify-content: space-between;
      .ab-node-item {
        padding-top: $line-height;
        position: relative;
        min-width: 460px;
        min-height: 200px;

        .ab-node-item-line {
          position: absolute;
          left: 0;
          width: 100%;
          border: 1px solid $line-color;
          &.ab-node-item-line--first {
            top: 0;
          }
          &.ab-node-item-line--last {
            bottom: 0;
          }
        }

        &:first-of-type {
          > .ab-node-item-line {
            left: 50%;
            width: 50%;
          }
        }
        &:last-of-type {
          > .ab-node-item-line {
            left: 0;
            width: 50%;
          }
        }

        .ab-node-item-linkline {
          position: absolute;
          height: $line-height;
          top: 0;
          left: 50%;
          transform: translateX(-50%);
          border: 1px solid $line-color;
          &.has-arrow {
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
        }

        .ab-node-item-inner {
          display: flex;
          align-items: center;
          flex-direction: column;
          height: 100%;

          // 连接较短分支和分支整体右侧的水平线
          .ab-node-item-linkcrossline {
            flex-grow: 1;
            border: 1px solid $line-color;
          }
        }
      }
    }
  }
}
</style>
