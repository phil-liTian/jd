<!--
 * @Author: phil
 * @Date: 2025-12-10 17:32:37
-->
<template>
  <div class="role-members">
    <div class="title">角色成员</div>
    <div @click="showRoleSelect = true">指定成员</div>

    <div class="add">+新增成员</div>
    <role-selector v-model:show="showRoleSelect"></role-selector>
  </div>
</template>

<script setup>
  import RoleSelector from '@c/roleSelector/index.vue';
  const showRoleSelect = ref(false);
</script>

<style scoped lang="less">
  .role-members {
    padding: 10px;
    .title {
      margin-bottom: 10px;
      font-weight: 500;
      font-size: 16px;
    }
    .add {
      color: #4ba5ea;
    }
  }
</style>
