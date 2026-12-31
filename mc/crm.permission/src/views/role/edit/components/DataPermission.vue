<!--
 * @Author: phil
 * @Date: 2025-12-10 17:32:32
-->
<template>
  <div class="data-permission">
    <JDTable
      :form-config="dataPermissionFormConfig"
      :columns="dataPermissionTableColumns"
      :data="tableData"
      :showPagination="false"
      :immediate="false"
      :api="roleReq.requestGetRoleDataPermissionList"
      @btnClick="handleBtnClick"
      @register="register"
    >
      <template #toolBar>
        <JDButton type="primary" plain @click="showRuleSet = true">新增规则</JDButton>
      </template>
    </JDTable>
    <SetRules
      v-model:show="showRuleSet"
      :appList="appList"
      :ruleId="ruleId"
      :roleInfo="roleInfo"
      @save="handleSave"
    />
  </div>
</template>

<script setup>
  import { ref, watch } from 'vue';
  import { JDTable, useTable } from 'remoteApp/JDTable';
  import JDButton from 'remoteApp/JDButton';
  import { useMessage } from 'remoteApp/JDHooks';
  import SetRules from './modules/SetRules.vue';
  import roleReq from '@a/role/index';
  import {
    initDataPermissionFormConfig,
    dataPermissionTableColumns,
  } from './data-permission.config';
  import role from '@a/role/index';

  const { createConfirmModal, createMessage } = useMessage();
  defineOptions({ name: 'DataPermission' });
  const props = defineProps({
    roleInfo: {
      type: Object,
      default: () => ({}),
    },
  });

  const appList = ref([]);
  const dataPermissionFormConfig = computed(() => initDataPermissionFormConfig(appList));

  const ruleId = ref();

  const [register, { reload, getDataSource }] = useTable();

  const showRuleSet = ref(false);

  // 表格数据
  const tableData = ref();

  watch(
    () => props.roleInfo,
    info => {
      if (info.id) {
        console.log('info.id', info.id);

        reload({ searchInfo: { roleId: info.id } });
      }
    }
  );

  // 使用watchEffect监听异步数据源变化
  const getAppList = async () => {
    const res = await roleReq.requestGetApplications();
    const data = await getDataSource();
    const appTypeList = (data || []).map(v => v.appType);
    appList.value = res.data.map(item => {
      item.label = item.appName;
      item.value = item.appCode;
      if (appTypeList.includes(item.appCode)) {
        item.disabled = true;
      }
      return item;
    });
  };

  // 处理按钮点击事件
  const handleBtnClick = ({ item, row }) => {
    if (item.key === 'edit') {
      handleEdit(row);
    } else if (item.key === 'delete') {
      handleDelete(row);
    }
  };

  // 编辑处理
  const handleEdit = row => {
    ruleId.value = row.id;
    showRuleSet.value = true;
  };

  // 删除处理
  const handleDelete = row => {
    createConfirmModal('确认删除当前应用规则设置吗？').then(async res => {
      if (res === 'confirm') {
        await role.requestDeleteRoleDataPermission({ id: row.id });
        createMessage('删除成功');
        reload();
      }
    });
  };

  const handleSave = () => {
    showRuleSet.value = false;
    reload();
  };

  setTimeout(() => {
    getAppList();
  }, 100);
</script>

<style scoped lang="less">
  .data-permission {
    padding: 20px;

    .jd-table {
      background: #fff;
      border-radius: 4px;
    }
  }
</style>
