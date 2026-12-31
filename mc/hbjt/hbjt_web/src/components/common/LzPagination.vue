<template>
  <div class="lz-pagination">
    <el-pagination
      v-model:current-page="props.pageNum"
      v-model:page-size="props.pageSize"
      :layout="layout"
      :page-sizes="pageSizes"
      :total="props.total"
      background
      small
      @size-change="handleSizeChange"
      @current-change="handleCurrentChange" />
    <!--      每页显示条目个数-->
    <!--    当前页数-->

  </div>
</template>

<script lang="ts" setup>
import { scrollTo } from '@/utils/scrollTo';

interface Props {
  pageNum: number
  pageSize: number
  total: number
  autoScroll?: boolean
}

const layout = 'total, sizes, prev, pager, next, jumper';
const pageSizes = [10, 20, 30, 40, 50, 100, 200];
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
const pageData = withDefaults(defineProps<Props>(), {
  pageNum: 1,
  //  每页显示条数，默认 10
  pageSize: 10,
  // 总数
  total: 0,
  // 滚动到页面顶部
  autoScroll: true,
});
const props = ref(pageData);
const emit = defineEmits(['change']);
const triggerEmit = debounce((pageNum:number, pageSize:number) => {
  emit('change', { pageNum, pageSize });
  if (props.value.autoScroll) {
    scrollTo(0, 800);
  }
},100);
const handleSizeChange = (val: number) => {
  triggerEmit(props.value.pageNum, val);
};
const handleCurrentChange = (val: number) => {
  triggerEmit(val, props.value.pageSize);
};
</script>

<style lang="scss" scoped>
:deep(.el-pagination__editor.el-input .el-input__inner) {
  line-height: 1;
}

.lz-pagination {
  padding: 18px 0;
  display: flex;
  justify-content: flex-start;
}
</style>
