<!--
 * @Author: phil
 * @Date: 2025-12-10 17:32:37
-->
<template>
  <div class="role-members">
    <div class="title">角色成员</div>
    
    <!-- 用户列表展示区域 -->
    <div class="members-list">
      <div v-if="isLoading" class="loading">加载中...</div>
      <div v-else-if="userList.length === 0" class="no-data">暂无成员</div>
      <div v-else class="user-items">
        <div>{{ userList.map(v=> v.nickName || v.name).join('、') }}</div>
      </div>
    </div>

    <div v-if="membersLoaded && !isLoading && !isSaving" class="add" @click="showRoleSelect = true">+新增成员</div>
    <role-selector @confirm="handleSaveUsers" :defaultSelectedIds="defaultSelectedIds" v-model:show="showRoleSelect"></role-selector>
  </div>
</template>

<script setup>
  import { ref, watch } from 'vue';
  import { ElMessage } from 'element-plus';
  import RoleSelector from '@c/roleSelector/index.vue';
  import { requestPostRoleBindUsers } from '@/apis/role/index';
  import { requestGetUsersByRole } from '@/apis/account/index';

  // 定义props
  const props = defineProps({
    // 角色ID，必填
    roleId: {
      type: [String, Number],
      required: true
    }
  });

  const showRoleSelect = ref(false);
  const userList = ref([]); // 用户列表
  const isLoading = ref(false); // 加载状态
  const defaultSelectedIds = ref([]);
  const membersLoaded = ref(false);
  const isSaving = ref(false);
  let loadVersion = 0;

  /**
   * 获取角色关联的用户列表
   */
  const fetchRoleUsers = async () => {
    const version = ++loadVersion;
    membersLoaded.value = false;
    userList.value = [];
    defaultSelectedIds.value = [];
    if (!props.roleId) return;

    try {
      isLoading.value = true;
      const members = [];
      const pageSize = 200;
      for (let pageIndex = 1; ; pageIndex++) {
        const response = await requestGetUsersByRole({
          roleId: Number(props.roleId), pageIndex, pageSize,
        });
        if (version !== loadVersion) return;
        const page = response.data;
        const rows = Array.isArray(page) ? page : page?.data;
        if (!Array.isArray(rows)) throw new Error('角色成员数据格式异常');
        members.push(...rows);
        if (Array.isArray(page)) break;
        if (page.totalCount != null) {
          if (pageIndex * pageSize >= page.totalCount) break;
        } else if (rows.length < pageSize) {
          break;
        }
      }
      userList.value = members;
      defaultSelectedIds.value = [...new Set(members.map(user => user.id))];
      membersLoaded.value = true;
    } catch (error) {
      if (version !== loadVersion) return;
      console.error('获取角色用户列表失败:', error);
      ElMessage.error('获取用户列表失败，请稍后重试');
    } finally {
      if (version === loadVersion) isLoading.value = false;
    }
  };

  /**
   * 处理保存用户
   * @param {Object} selectedData - 选中的用户数据
   * @param {Array} selectedData.userIds - 选中的用户ID列表
   * @param {Array} selectedData.users - 选中的用户详细信息列表
   */
  const handleSaveUsers = async (selectedData) => {
    if (!membersLoaded.value || isLoading.value || isSaving.value) return;
    isSaving.value = true;
    try {
      // 调用角色绑定用户接口
      const params = {
        roleId: Number(props.roleId),
        userIds: selectedData.userIds.map(id => Number(id))
      };

      await requestPostRoleBindUsers(params);

      ElMessage.success('角色成员已保存');
      
      // 关闭选择器弹窗
      showRoleSelect.value = false;
      
      // 刷新用户列表
      await fetchRoleUsers();
      
    } catch (error) {
      console.error('保存用户失败:', error);
      // 请求层统一显示错误。
    } finally {
      isSaving.value = false;
    }
  };

  watch(() => props.roleId, fetchRoleUsers, { immediate: true });

</script>

<style scoped lang="less">
  .role-members {
    padding: 10px;
    .title {
      margin-bottom: 10px;
      font-weight: 500;
      font-size: 16px;
    }
    
    .members-list {
      .loading {
        text-align: center;
        color: #999;
        padding: 20px;
      }
      
      .no-data {
        text-align: center;
        color: #999;
        padding: 20px;
        font-size: 14px;
      }
      
      .user-items {
        display: inline-flex;
        border: 1px solid #e6e6e6;
        border-radius: 4px;
        padding: 6px 20px;
      }
    }
    
    .add {
      margin-top: 10px;
      color: #4ba5ea;
      cursor: pointer;
      font-size: 14px;
      
      &:hover {
        color: #3a8bd9;
      }
    }
  }
</style>
