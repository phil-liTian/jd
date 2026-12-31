<template>
  <div class="pagination-container">
    <el-pagination
      v-model:current-page="currentPage"
      v-model:page-size="pageSize"
      v-bind="$attrs"
      :layout="layout"
:page-sizes="pageSizes"
      :background="background"
      @size-change="handleSizeChange"
      @current-change="handleCurrentChange"
    />
  </div>
</template>

<script lang="ts" setup>
  import { computed } from 'vue';

  const emit = defineEmits<{
    (e: 'update:page', data: any): void;
    (e: 'update:limit', data: any): void;
    (e: 'pagination', data: any): void;
  }>();

  interface Props {
    page: number;
    limit: number;
    pageSizes?: number[];
    layout?: string;
    background?: boolean;
    autoScroll?: boolean;
    hidde?: false;
  }

  const props = withDefaults(defineProps<Props>(), {
    page: 1,
    limit: 10,
    pageSizes: [5, 10, 15, 20, 30, 50],
    layout: 'total, sizes, prev, pager, next, jumper',
    background: true,
    autoScroll: true,
    hidden: false,
  });

  const currentPage = computed({
    get() {
      return props.page;
    },
    set(value) {
      emit('update:page', value);
    },
  });

  const pageSize = computed({
    get() {
      return props.limit;
    },
    set(value) {
      emit('update:limit', value);
    },
  });

  const handleSizeChange = value => {
    emit('pagination', { page: currentPage.value, limit: value });
  };

  const handleCurrentChange = value => {
    emit('pagination', { page: value, limit: pageSize.value });
  };
</script>

<style lang="scss" scoped>
  .pagination-container {
    overflow-x: auto;
    margin-top: 20px;
  }
</style>
