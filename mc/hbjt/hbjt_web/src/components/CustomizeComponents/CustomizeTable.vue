<!--
 * @Author: jinyue
 * @Date: 2024/11/14
 * @Desc: 自定义表格组件
 -->
<script setup lang="ts">
import { ref } from 'vue';
import { generateUUID } from '@/utils/tool';
import { useSelection } from '@/hooks/useSelection';
import type { ElTable } from 'element-plus';
import { ColumnProps, IPageInfo, TypeProps } from '@/components/CustomizeComponents/types';

interface EmitEvent {
  (e: 'handleSizeChange', size: number): void;

  (e: 'handleCurrentChange', currentPage: number): void;
}

export interface CustomizeTableProps {
  columns: ColumnProps[]; // 列配置项
  data: any[]; // 表格数据
  pagination?: boolean; // 是否需要分页组件
  border?: boolean; // 是否带有纵向边框
  rowKey?: string; // 行数据的 Key，用来优化 Table 的渲染，当表格数据多选时，所指定的 id ==> 非必传（默认为 id）
  paginationOptions?: Record<string, any>; // 分页配置项
  paginationInfo?: IPageInfo;
}

// 接受父组件参数，配置默认值
const props = withDefaults(defineProps<CustomizeTableProps>(), {
  columns: () => [],
  data: () => [],
  pagination: true,
  border: true,
  rowKey: 'id',
  paginationOptions: () => ({}),
  paginationInfo: () => ({
    pageNum: 1,
    pageSize: 10,
    total: 0,
  }),
});

const emit = defineEmits<EmitEvent>();

// table 实例
const tableRef = ref<InstanceType<typeof ElTable>>();

// 生成组件唯一id
const uuid = ref(`id-${generateUUID()}`);

// column 列类型
const columnTypes: TypeProps[] = ['selection', 'radio', 'index', 'expand'];
// 单选值
const radio = ref('');

// 表格多选 Hooks
const { selectionChange, selectedList, selectedListIds, isSelected } = useSelection(props.rowKey);

// 清空选中数据列表
const clearSelection = () => tableRef.value!.clearSelection();

// 分页操作
const handleSizeChange = (size: number) => {
  emit('handleSizeChange', size);
};
const handleCurrentChange = (currentPage: number) => {
  emit('handleCurrentChange', currentPage);
};

defineExpose({
  element: tableRef,
  radio,
  isSelected,
  selectedList,
  selectedListIds,
  clearSelection,
});
</script>

<template>
  <div class="table-main">
    <el-table
      ref="tableRef"
      v-bind="$attrs"
      :id="uuid"
      :data="data"
      :border="border"
      :row-key="rowKey"
      @selection-change="selectionChange"
    >
      <!-- 默认插槽 -->
      <slot />
      <template v-for="item in columns" :key="item">
        <el-table-column
          v-if="item.type && columnTypes.includes(item.type)"
          v-bind="item"
          :align="item.align ?? 'center'"
          :reserve-selection="item.type == 'selection'"
        >
          <!--          <template v-if="item?.headerSlotName" #header="scope">-->
          <!--            <slot :name="item.headerSlotName" :column="scope.column" />-->
          <!--          </template>-->
          <template #default="scope">
            <!-- expand -->
            <template v-if="item.type == 'expand'">
              <slot :name="item.type" v-bind="scope" />
            </template>
            <!-- radio -->
            <el-radio v-if="item.type == 'radio'" v-model="radio" :label="scope.row[rowKey]">
              <i />
            </el-radio>
          </template>
        </el-table-column>
        <!-- other -->
        <el-table-column v-else v-bind="item" :align="item.align ?? 'center'">
          <!--自定义表头-->
          <template #header="scope">
            <slot :name="item.headerSlotName" :column="scope.column">
              {{ item.label }}
            </slot>
          </template>
          <!--column main-->
          <template #default="scope">
            <slot :name="item.prop" :row="scope.row" :index="scope.$index">
              {{ scope.row[item.prop!] }}
            </slot>
          </template>
        </el-table-column>
      </template>
      <!-- 插入表格最后一行之后的插槽 -->
      <template #append>
        <slot name="append" />
      </template>
      <!-- 无数据 -->
      <template #empty>
        <div class="table-empty">
          <slot name="empty">
            <el-text>暂无数据</el-text>
          </slot>
        </div>
      </template>
    </el-table>
    <!-- 分页组件 -->
    <div v-if="pagination" class="pagination-container">
      <el-pagination
        :page-sizes="[10, 20, 30, 50, 100]"
        v-bind="paginationOptions"
        :current-page="paginationInfo.pageNum"
        :page-size="paginationInfo.pageSize"
        :total="paginationInfo.total"
        @size-change="handleSizeChange"
        @current-change="handleCurrentChange"
      />
    </div>
  </div>
</template>

<style scoped>
.pagination-container {
  background: var(--el-bg-color);
  padding: 32px 16px;
}
</style>
