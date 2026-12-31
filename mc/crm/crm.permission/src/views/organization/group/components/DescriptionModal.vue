<!--
 * @Author: phil
 * @Date: 2025-12-18 20:14:20
 * @Description: 使用情况弹窗组件
-->
<template>
  <!-- 使用情况弹窗组件 开始 -->
  <JDModal v-model:show="show" title="使用情况" :width="800">
    <div class="usage-modal">
      <JDTable
        :columns="columns"
        :data-source="dataSource"
        :showPagination="false"
        :showForm="false"
        :bordered="true"
        size="middle"
      />
    </div>
  </JDModal>
  <!-- 使用情况弹窗组件 结束 -->
</template>

<script setup>
  import { ref, watch, computed } from 'vue';
  import JDModal from 'remoteApp/JDModal';
  import { JDTable } from 'remoteApp/JDTable';

  // 定义props
  const props = defineProps({
    // 控制弹窗显示/隐藏
    visible: {
      type: Boolean,
      required: true,
    },
    // 弹窗数据
    modalData: {
      type: Object,
      default: () => ({}),
    },
  });

  // 定义emits
  const emit = defineEmits(['update:visible']);

  // 响应式数据
  const show = computed({
    get: () => props.visible,
    set: val => emit('update:visible', val),
  });

  // 表格列配置
  const columns = ref([
    {
      label: '应用',
      dataIndex: 'application',
      key: 'application',
    },
    {
      label: '功能',
      dataIndex: 'function',
      key: 'function',
      width: 200,
    },
    {
      label: '实例编码',
      dataIndex: 'instanceCode',
      key: 'instanceCode',
      width: 150,
    },
    {
      label: '使用时间',
      dataIndex: 'usageTime',
      key: 'usageTime',
      width: 180,
    },
  ]);

  // 表格数据源
  const dataSource = ref([
    {
      key: '1',
      application: 'CRM',
      function: '客户关系管理',
      instanceCode: '110112',
      usageTime: '2025/10/10 23:39:40',
    },
    // 可以根据实际需求添加更多数据
  ]);

  // 监听modalData变化，更新表格数据
  watch(
    () => props.modalData,
    newVal => {
      if (newVal && newVal.dataSource) {
        dataSource.value = newVal.dataSource;
      }
    },
    { immediate: true }
  );
</script>

<style scoped lang="less">
  .usage-modal {
    padding: 16px;

    :deep(.ant-table) {
      .ant-table-thead > tr > th {
        background-color: #f5f5f5;
        font-weight: 500;
      }

      .ant-table-tbody > tr > td {
        padding: 12px 16px;
      }
    }
  }
</style>
