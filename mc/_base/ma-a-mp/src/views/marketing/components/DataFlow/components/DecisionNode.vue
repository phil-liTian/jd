<template>
  <div class="decision-node-container">
    <NormalNode :data="props.data" :sendCount="sendCount"></NormalNode>
    <div class="decision-node-item-linklinetop"></div>
    <div class="decision-node-wrapper">
      <!-- 连接竖线和节点的水平线 -->
      <div class="node-tag node-tag--true">是</div>
      <div class="node-tag node-tag--false">否</div>
      <div class="node-count-tag node-count-tag--true">
        <CountTag :guid="props.data.id" :type="props.data.type" :isNewNode="props.data.isNewNode || false" @change="handleChangeCount1"></CountTag>
      </div>
      <div class="node-count-tag node-count-tag--false">
        <CountTag
          :guid="props.data.id"
          :type="props.data.type"
          :guid-index="0"
          :isNewNode="props.data.isNewNode || false"
          @change="handleChangeCount0"
        ></CountTag>
      </div>
      <div class="decision-node-item-list">
        <div class="decision-node-item" v-for="(node, index) in props.data.children" :key="node.id">
          <!-- 左侧的竖线 -->
          <div class="decision-node-item-line decision-node-item-line--first"></div>
          <!-- 右侧的竖线 -->
          <div class="decision-node-item-line decision-node-item-line--last"></div>
          <!-- 连接竖线和节点的水平线 -->
          <template v-if="node.children.length && !isEmptyNode(node)">
            <div class="decision-node-item-linkline" :class="{ 'has-arrow': node.children.length }">
              <ButtonNode buttonType="normal" :data="node"></ButtonNode>
            </div>
          </template>
          <template v-else>
            <div class="decision-node-item-linkline"></div>
            <ButtonNode buttonType="normal" :data="node"></ButtonNode>
          </template>

          <div class="decision-node-item-inner">
            <Node :data="node" v-if="!isEmptyNode(node)"></Node>
            <!-- 连接较短分支和分支整体右侧的水平线 -->
            <div class="decision-node-item-linkcrossline"></div>
          </div>
        </div>
      </div>
    </div>
    <!-- 箭头 -->
    <ArrowLine :showArrow="showArow">
      <ButtonNode buttonType="normal" :data="props.data"></ButtonNode>
    </ArrowLine>
  </div>
</template>

<script setup lang="ts">
import _common from '../utils/index'
import Node from './Node.vue'
import ButtonNode from './ButtonNode.vue'
import ArrowLine from './ArrowLine.vue'
import NormalNode from './NormalNode.vue'
import CountTag from './CountTag.vue'

interface Props {
  data: any
}
const props = withDefaults(defineProps<Props>(), {
  data: {},
})

const route = useRoute()
const showMode = ref(route.query.showMode || '')

const count1 = ref(0) // 是
const count0 = ref(0) // 否
const sendCount = computed(() => count1.value + count0.value)
const injectWorkflowData = inject('workflowData')
const workflowData = computed(() => injectWorkflowData.value)

const showArow = computed(() => {
  const isInnerLast = _common.isInnerLastChildren(workflowData.value, props.data.id, props.data.nodeType)
  return !isInnerLast
})

const handleChangeCount1 = (value: number) => {
  count1.value = value
}

const handleChangeCount0 = (value: number) => {
  count0.value = value
}

const isEmptyNode = (data) => {
  return data.children?.length === 1 && data.children[0].type === 11 && showMode.value === ''
}
</script>

<style lang="scss" scoped>
$line-color: #7389a7;
$line-height: 100px;

.decision-node-container {
  position: relative;
  display: flex;
  align-items: center;
  flex-direction: column;
  > .decision-node-item-linklinetop {
    height: 30px;
    border: 1px solid $line-color;
  }
  .decision-node-wrapper {
    position: relative;
    margin: 0 30px;
    .node-tag {
      display: flex;
      align-items: center;
      justify-content: center;
      font-size: 12px;
      position: absolute;
      top: -12px;
      width: 50px;
      height: 24px;
      background: #ffffff;
      border: 1px solid rgba(217, 224, 237, 1);
      border-radius: 20px;
      z-index: 2;
      &.node-tag--true {
        color: #67c23a;
        left: calc(50% - 80px);
      }
      &.node-tag--false {
        color: #f56c6c;
        left: calc(50% + 30px);
      }
    }
    .decision-node-item-list {
      display: flex;
      justify-content: space-between;
      .decision-node-item {
        padding-top: $line-height;
        position: relative;
        min-width: 460px;
        min-height: 200px;
        // 中间的竖线高度100%
        .decision-node-item-line {
          position: absolute;
          width: 50%;
          border: 1px solid $line-color;
          &.decision-node-item-line--first {
            top: 0;
          }
          &.decision-node-item-line--last {
            bottom: 0;
          }
        }
        .decision-node-item-linkline {
          position: absolute;
          top: 0;
          left: 50%;
          transform: translateX(-50%);
          height: $line-height;
          border: 1px solid $line-color;
          // &:not(.has-arrow) {
          //   :deep(.button-node--add) {
          //     top: calc(100px - 15px / 2); // 没有子元素 添加按钮居中显示
          //   }
          // }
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
        &:first-child {
          > .decision-node-item-line {
            left: 50%;
          }
        }
        &:last-child {
          > .decision-node-item-line {
            left: 0;
          }
        }
        .decision-node-item-inner {
          display: flex;
          align-items: center;
          flex-direction: column;
          height: 100%;

          // 连接较短分支和分支整体右侧的水平线
          .decision-node-item-linkcrossline {
            flex-grow: 1;
            border: 1px solid $line-color;
          }
        }
      }
    }
  }
}

.node-count-tag {
  position: absolute;
  top: -12px;
  z-index: 2;
  &--true {
    right: calc(50% + 100px);
    :deep(.count-tag) {
      .count-refresh {
        right: auto;
        left: -42px;
      }
    }
  }
  &--false {
    left: calc(50% + 100px);
  }
}
</style>
