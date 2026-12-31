<!--
 * @Author: phil
 * @Date: 2026-01-23 17:11:40
-->
<template>
  <JDPage class="group-page" :title="'项目组管理'">
    <!-- :api="groupReq.requestPostGroupQuery" -->
    <JDTable
      :form-config="groupFormConfig"
      :columns="groupTableColumns"
      :api="BusinessPoolReq.requestPostBusinessPoolPage"
      @btnClick="handleBtnClick"
      @register="register"
    >
      <template #toolBar>
        <JDButton type="primary" plain @click="handleAdd">创建项目组</JDButton>
      </template>
    </JDTable>

    <GroupAdd v-model:show="showGroupEdit" :group-info="currentGroupInfo" @refresh="reload" />

    <!-- 使用情况弹窗 开始 -->
    <DescriptionModal v-model:visible="showDescriptionModal" :modal-data="descriptionModalData" />
    <!-- 使用情况弹窗 结束 -->
  </JDPage>
</template>

<script setup>
  import { JDTable, useTable } from 'remoteApp/JDTable';
  import JDButton from 'remoteApp/JDButton';
  import GroupAdd from './components/GroupAdd.vue';
  import DescriptionModal from './components/DescriptionModal.vue';
  import { useMessage } from 'remoteApp/JDHooks';
  import JDPage from 'remoteApp/JDPage';
  import { groupFormConfig, getGroupTableColumns } from './data.config.tsx';
  import BusinessPoolReq from '@/apis/organization/businessPool';
  import { ref, computed } from 'vue';
  // import groupReq from '@a/group/index';
  defineOptions({ name: 'groupIndex' });
  const { createConfirmModal, createMessage } = useMessage();
  const showGroupEdit = ref(false);
  const currentGroupInfo = ref({});
  const showDescriptionModal = ref(false);
  const descriptionModalData = ref({});

  const [register, { reload }] = useTable();

  const handleAdd = () => {
    currentGroupInfo.value = {};
    showGroupEdit.value = true;
  };

  const handleEdit = async groupId => {
    try {
      const detail = await BusinessPoolReq.requestGetBusinessPoolDetail(groupId);
      currentGroupInfo.value = detail.data;
      showGroupEdit.value = true;
    } catch (error) {
      console.error('获取项目组详情失败:', error);
      createMessage('获取项目组详情失败', 'error');
    }
  };

  const handleViewUsage = async row => {
    try {
      const response = await BusinessPoolReq.requestGetBusinessPoolUsageDescriptions(row.id);
      descriptionModalData.value = {
        dataSource: response.data || [],
      };
      showDescriptionModal.value = true;
    } catch (error) {
      console.error('获取使用情况列表失败:', error);
      createMessage('获取使用情况列表失败', 'error');
    }
  };

  // 计算属性：根据handleViewUsage函数生成表格列配置
  const groupTableColumns = computed(() => getGroupTableColumns(handleViewUsage));

  const handleBtnClick = async ({ item, row }) => {
    const groupId = row.id;

    if (item.key === 'edit') {
      await handleEdit(groupId);
    } else if (item.key === 'delete') {
      createConfirmModal('项目组删除后将不可复原,是否确认删除？')
        .then(async () => {
          await BusinessPoolReq.requestPostBusinessPoolDelete({ id: groupId });
          createMessage('删除成功');
          reload();
        })
        .catch(() => {
          createMessage('操作已取消', 'info');
        });
    }
  };
</script>

<style scoped lang="less">
  .group-page {
    .jd-table {
      padding: 20px;
      padding-bottom: 60px;
    }
  }
</style>
