<!--
 * @Author: phil
 * @Date: 2025-11-25 11:25:52
-->
<template>
  <div class="role-page">
    <JDTable :form-config="roleFormConfig" :columns="roleTableColumns" :data="[{}]">
      <template #toolBar>
        <JDButton type="primary" plain @click="handleAdd">自定义角色</JDButton>
      </template>
    </JDTable>

    <RoleEdit v-model:show="showRoleEdit" />
  </div>
</template>

<script setup>
import { ref } from 'vue';
import JDTable from 'remoteApp/JDTable';
import JDButton from 'remoteApp/JDButton';
import RoleEdit from './components/RoleEdit.vue';
import { roleFormConfig, roleTableColumns } from './data.config';
defineOptions({ name: 'roleIndex' });
const showRoleEdit = ref(false);

const handleAdd = () => {
  showRoleEdit.value = true;
};
</script>

<style scoped lang="less">
.role-page {
  padding: 20px;
}
</style>
