<!--
 * @Author: phil
 * @Date: 2025-10-15 14:17:34
-->
<template>
  <div :class="getWrapperClass">
    <jd-form
      v-if="showForm"
      v-bind="getFormProps"
      @submit="handleSearchInfoChange"
    />
    <div
      :class="`${prefixCls}-tool-bar`"
      v-if="$slots.toolBar"
    >
      <slot name="toolBar"></slot>
    </div>
    <el-table v-bind="getBindValues">
      <!-- 处理columns -->
      <template
        v-for="item in getViewsColumns"
        :key="item.prop"
      >
        <el-table-column
          v-if="item.prop !== 'action'"
          v-bind="item"
        />
        <el-table-column
          v-else
          v-bind="item"
        >
          <template #default="scope">
            <!-- 操作按钮 -->
            <TableAction
              :list="item.list"
              :row="scope.row"
              v-bind="$attrs"
            />
          </template>
        </el-table-column>
      </template>
    </el-table>
    <TablePagination
      v-if="showPagination"
      v-bind="getPaginationInfo"
      @update:pagination="handlePageChange"
    />
  </div>
</template>

<script setup>
  import { computed, toRaw, unref, useAttrs } from 'vue';
  import { useDesign } from '@hooks/web/useDesign';
  import { basicProps } from './props';
  import { useColumns } from './hooks/useColumns';
  import { useDataSource } from './hooks/useDataSource';
  import { usePagination } from './hooks/usePagination';
  import TableAction from './components/TableAction.vue';
  import TablePagination from './components/TablePagination.vue';
  import JdForm from '@c/jd-form/BasicForm.vue';
  import { useTableForm } from './hooks/useTableForm';
  const { prefixCls } = useDesign('table');

  const emits = defineEmits(['register']);
  defineOptions({ inheritAttrs: false });

  const attrs = useAttrs();

  const props = defineProps(basicProps);

  const getProps = computed(() => {
    return {
      ...props,
    };
  });
  const { getPaginationInfo, setPagination } = usePagination();

  const { dataSourceRef, fetch, handlePageChange, reload } = useDataSource(getProps, {
    getPaginationInfo,
    setPagination,
  });

  const { getViewsColumns } = useColumns(getProps);
  const { getFormProps, handleSearchInfoChange } = useTableForm(getProps, fetch);

  const getBindValues = computed(() => {
    const data = unref(dataSourceRef);
    let propsData = {
      ...attrs,
      ...unref(getProps),
      // columns: toRaw(unref(getViewsColumns)),
      data,
    };

    return propsData;
  });

  const getWrapperClass = computed(() => {
    return [
      prefixCls,
      {
        [prefixCls + '--compact']: props.compact,
      },
    ];
  });

  const tableAction = {
    fetch,
    reload,
    dataSourceRef,
  };
  emits('register', tableAction);

  defineExpose({ ...tableAction });
</script>

<style lang="less">
  @import '@/design/var/index.less';
  @import '../../design/element/table.less';
  @prefix-cls: ~'@{namespace}-table';
  .@{prefix-cls} {
    position: relative;
    &-tool-bar {
      margin-bottom: 10px;
    }
    .jd-form {
      margin-bottom: 10px;
    }
  }
</style>
