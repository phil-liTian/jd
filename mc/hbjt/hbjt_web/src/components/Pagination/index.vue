<template>
  <div :class="{ hidden: hidden }" class="pagination-container">
    <el-pagination
      :background="background"
      :current-page="currentPage"
      :page-size="pageSize"
      :layout="layout"
      :total="total"
      v-bind="$attrs"
      small
      @size-change="handleSizeChange"
      @current-change="handleCurrentChange"
    />
  </div>
</template>

<script setup lang="ts">
import { scrollTo } from '@/utils/scrollTo';
import { computed } from 'vue';

const props = defineProps({
  total: {
    required: true,
    type: Number,
  },
  page: {
    type: Number,
    default: 1,
  },
  limit: {
    type: Number,
    default: 20,
  },
  pageSizes: {
    type: Array,
    default() {
      return [10, 20, 30, 50];
    },
  },
  layout: {
    type: String,
    default: 'total, sizes, prev, pager, next, jumper',
  },
  background: {
    type: Boolean,
    default: true,
  },
  autoScroll: {
    type: Boolean,
    default: true,
  },
  hidden: {
    type: Boolean,
    default: false,
  },
});
const emit = defineEmits(['update:page', 'update:limit', 'pagination']);

function debounce(fn:any, interval:any) {
  let timer = <any>null;
  const gapTime = interval || 500;// 间隔时间，如果interval不传，则默认1000ms
  return function () {
    clearTimeout(timer);
    const context = this;
    const args = arguments;// 保存此处的arguments，因为setTimeout是全局的，arguments不是防抖函数需要的。
    timer = setTimeout(() => {
      fn.call(context, args);
    }, gapTime);
  };
}
const triggerEmit = debounce((pageNum:number, pageSize:number) => {
  emit('pagination', { page: pageNum, limit: pageSize });
  if (props.autoScroll) {
    scrollTo(0, 800);
  }
}, 100);
const currentPage = computed({
  get() {
    return props.page;
  },
  set(val: number) {
    emit('update:page', val);
  },
});
const pageSize = computed({
  get() {
    return props.limit;
  },
  set(val: number) {
    emit('update:limit', val);
  },
});
function handleSizeChange(val: number) {
  triggerEmit(currentPage.value, val);
  // if (currentPage.value * val > props.total) {
  //   currentPage.value = 1;
  // }
  // emit('pagination', { page: currentPage.value, limit: val });
  // if (props.autoScroll) {
  //   scrollTo(0, 800);
  // }
}
function handleCurrentChange(val: number) {
  triggerEmit(val, currentPage.value);
  // emit('pagination', { page: val, limit: pageSize.value });
  // if (props.autoScroll) {
  //   scrollTo(0, 800);
  // }
}
</script>

<style scoped lang="scss">
.pagination-container {
  background: var(--el-bg-color);
  padding: 32px 16px;
}
</style>
