<!--
 * @Author: phil
 * @Date: 2025-11-25 11:25:52
-->
<template>
  <JDPage class="role-page" :title="config.name">
    <JDTable
      :form-config="roleFormConfig"
      :columns="roleTableColumns"
      :api="roleReq.requestPostRoleQuery"
      @btnClick="handleBtnClick"
      @register="register"
    >
      <template #toolBar>
        <JDButton type="primary" plain @click="handleAdd">自定义角色</JDButton>
      </template>
    </JDTable>

    <RoleAdd v-model:show="showRoleEdit" @refresh="reload" />
  </JDPage>
</template>

<script setup>
  import { JDTable, useTable } from 'remoteApp/JDTable';
  import JDButton from 'remoteApp/JDButton';
  import RoleAdd from './components/RoleAdd.vue';
  import { useMessage } from 'remoteApp/JDHooks';
  import JDPage from 'remoteApp/JDPage';
  import { roleFormConfig, roleTableColumns } from './data.config';
  import { router } from '@/router';
  import roleReq from '@a/role/index';
  import config from './page';
  defineOptions({ name: 'roleIndex' });
  const { createConfirmModal, createMessage } = useMessage();
  const showRoleEdit = ref(false);

  const [register, { reload }] = useTable();

  const handleAdd = () => {
    showRoleEdit.value = true;
  };

  const handleBtnClick = async ({ item, row }) => {
    const roleId = row.id;

    if (item.key === 'edit') {
      // showRoleEdit.value = true;
      router.push({
        name: 'role-edit',
        query: { roleId },
      });
    } else if (item.key === 'delete') {
      const { data } = await roleReq.requestPostRoleCheckReferenced({ roleId });
      if (data) {
        createConfirmModal('此角色已被其他对象关联，不可删除。请取消关联后再删除角色', '温馨提示', {
          showConfirmButton: false,
          showClose: false,
        });

        return;
      }

      createConfirmModal('角色删除后将不可复原,是否确认删除？')
        .then(async () => {
          await roleReq.requestPostRoleDelete({ roleId });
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
  .role-page {
    .jd-table {
      padding: 20px;
      padding-bottom: 60px;
    }
  }
</style>
