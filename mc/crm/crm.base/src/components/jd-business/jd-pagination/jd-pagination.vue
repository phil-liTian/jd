<template>
  <div
    class="jd-pagination"
    :class="[
      `jd-pagination--${layout}`,
      { 'jd-pagination--background': background },
    ]"
  >
    <el-pagination
      v-bind="$attrs"
      :layout="layout"
      :page-sizes="pageSizes"
      :total="total"
      :page-size="pageSize"
      :current-page="currentPage"
      :background="background"
      :small="small"
      :disabled="disabled"
      :pager-count="pagerCount"
      @size-change="handleSizeChange"
      @current-change="handleCurrentChange"
      @prev-click="handlePrevClick"
      @next-click="handleNextClick"
    />
  </div>
</template>

<script setup lang="ts">
/*
 * @Author: phil
 * @Date: 2026-08-21
 */
import { computed } from 'vue';

defineOptions({ name: 'JdPagination' });

const props = withDefaults(
  defineProps<{
    /** 当前页码，支持 v-model:current-page */
    currentPage?: number;
    /** 每页条数，支持 v-model:page-size */
    pageSize?: number;
    /** 数据总条数 */
    total?: number;
    /** 组件布局，子组件间用逗号分隔 */
    layout?: string;
    /** 每页显示个数选择器的选项 */
    pageSizes?: number[];
    /** 是否为分页按钮添加背景色 */
    background?: boolean;
    /** 是否使用小型分页样式 */
    small?: boolean;
    /** 是否禁用分页 */
    disabled?: boolean;
    /** 移动端页码按钮的最大数量 */
    pagerCount?: number;
  }>(),
  {
    currentPage: 1,
    pageSize: 10,
    total: 0,
    layout: 'total, sizes, prev, pager, next, jumper, ->, slot',
    pageSizes: () => [10, 20, 50, 100, 200],
    background: true,
    small: false,
    disabled: false,
    pagerCount: 7,
  },
);

const emit = defineEmits<{
  (e: 'update:current-page', page: number): void;
  (e: 'update:page-size', size: number): void;
  (e: 'size-change', size: number): void;
  (e: 'current-change', page: number): void;
  (e: 'prev-click', page: number): void;
  (e: 'next-click', page: number): void;
}>();

// 实际绑定的当前页（受控/非受控兼容）
const _currentPage = computed({
  get: () => props.currentPage,
  set: (val: number) => emit('update:current-page', val),
});

// 实际绑定的每页条数（受控/非受控兼容）
const _pageSize = computed({
  get: () => props.pageSize,
  set: (val: number) => emit('update:page-size', val),
});

const handleSizeChange = (size: number) => {
  _pageSize.value = size;
  // 切换每页条数时，通常需要重置到第一页
  if (props.currentPage !== 1) {
    _currentPage.value = 1;
  }
  emit('size-change', size);
};

const handleCurrentChange = (page: number) => {
  _currentPage.value = page;
  emit('current-change', page);
};

const handlePrevClick = (page: number) => {
  emit('prev-click', page);
};

const handleNextClick = (page: number) => {
  emit('next-click', page);
};

defineExpose({
  /** 当前页 */
  currentPage: _currentPage,
  /** 每页条数 */
  pageSize: _pageSize,
});
</script>

<style scoped lang="scss">
.jd-pagination {
  display: flex;
  justify-content: flex-end;
  align-items: center;
  padding: 16px 0;
  width: 100%;
  box-sizing: border-box;

  // 内部 el-pagination 使用 flex 撑开
  :deep(.el-pagination) {
    --el-pagination-bg-color: #f4f4f5;
    --el-pagination-button-bg-color: #f4f4f5;
    --el-pagination-hover-color: var(--el-color-primary);
    justify-content: flex-end;
    flex-wrap: wrap;
    row-gap: 8px;
  }

  // 左侧插槽（layout 中 -> 之前的部分）靠左对齐
  &--start :deep(.el-pagination__sizes),
  &--start :deep(.el-pagination__total) {
    margin-right: auto;
  }

  // 右侧插槽（layout 中 -> 之后的部分）靠右对齐
  :deep(.el-pagination__rightwrapper) {
    margin-left: auto;
  }

  // 简洁模式：去掉背景，仅保留按钮轮廓
  &:not(.jd-pagination--background) :deep(.el-pager li),
  &:not(.jd-pagination--background) :deep(.btn-prev),
  &:not(.jd-pagination--background) :deep(.btn-next) {
    background: transparent !important;
  }
}
</style>