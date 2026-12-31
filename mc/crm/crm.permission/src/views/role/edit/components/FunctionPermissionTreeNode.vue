<template>
  <div class="function-permission-node" :class="{ 'has-children': childNodes.length }">
    <div
      class="function-permission-node__item"
      :style="{ marginLeft: `${depth * 24}px` }"
    >
      <el-checkbox
        :model-value="isChecked(node.id)"
        :indeterminate="isIndeterminate(node)"
        @change="val => emit('toggle', node, val)"
      />
      <span
        class="function-permission-node__label"
        :class="{ 'is-disabled': node.disabled }"
      >
        {{ node.label }}
      </span>
      <el-tooltip
        v-if="node.menuPath"
        :content="node.menuPath"
        placement="top"
      >
        <span class="function-permission-node__chip">联动勾选</span>
      </el-tooltip>
    </div>

    <div v-if="childNodes.length" class="function-permission-node__children">
      <FunctionPermissionTreeNode
        v-for="child in childNodes"
        :key="child.id"
        :node="child"
        :depth="depth + 1"
        :is-checked="isChecked"
        :is-indeterminate="isIndeterminate"
        @toggle="(target, val) => emit('toggle', target, val)"
      />
    </div>
  </div>
</template>

<script setup>
import { computed } from 'vue';

const props = defineProps({
  node: {
    type: Object,
    required: true
  },
  depth: {
    type: Number,
    default: 0
  },
  isChecked: {
    type: Function,
    required: true
  },
  isIndeterminate: {
    type: Function,
    required: true
  }
});

const emit = defineEmits(['toggle']);

// menuList 转换为 children，权限点存放在 permissions；两者统一递归渲染。
const childNodes = computed(() => [
  ...(props.node.children || []),
  ...(props.node.permissions || [])
]);
</script>

<style lang="less" scoped>
.function-permission-node {
  display: flex;
  align-items: center;
  min-height: 32px;

  &.has-children {
    width: 100%;
    flex-wrap: wrap;
  }

  &__item {
    display: flex;
    align-items: center;
    min-height: 32px;

    .el-checkbox {
      margin-right: 8px;
    }
  }

  &__children {
    display: flex;
    width: 100%;
    flex-wrap: wrap;
    gap: 8px;
  }

  &__label {
    color: #303133;
    user-select: none;

    &:hover {
      color: #409eff;
    }

    &.is-disabled {
      color: #f59e0b;
    }
  }

  &__chip {
    display: inline-flex;
    align-items: center;
    height: 22px;
    padding: 0 8px;
    margin-left: 8px;
    color: #909399;
    font-size: 12px;
    line-height: 22px;
    white-space: nowrap;
    background: #f5f7fa;
    border: 1px solid #ebeef5;
    border-radius: 12px;
  }
}
</style>
