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

    <div class="add" @click="showRoleSelect = true" >+新增成员</div>
    <role-selector @confirm="handleSaveUsers" :defaultSelectedIds="defaultSelectedIds" v-model:show="showRoleSelect"></role-selector>
  </div>
</template>

<script setup>
  import { ref, onMounted } from 'vue';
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

  /**
   * 获取角色关联的用户列表
   */
  const fetchRoleUsers = async () => {
    if (!props.roleId) return;
    
    try {
      isLoading.value = true;
      const params = {
        roleId: Number(props.roleId)
      };
      
      const response = await requestGetUsersByRole(params);
      
      // 根据实际返回数据结构处理
      if (response.data && Array.isArray(response.data)) {
        userList.value = response.data;
      } else if (response.data && response.data.data && Array.isArray(response.data.data)) {
        userList.value = response.data.data;
      } else {
        userList.value = [];
      }


      defaultSelectedIds.value = userList.value.map(v=> v.id);
    } catch (error) {
      console.error('获取角色用户列表失败:', error);
      ElMessage.error('获取用户列表失败，请稍后重试');
      userList.value = [];
    } finally {
      isLoading.value = false;
    }
  };

  /**
   * 处理保存用户
   * @param {Object} selectedData - 选中的用户数据
   * @param {Array} selectedData.userIds - 选中的用户ID列表
   * @param {Array} selectedData.users - 选中的用户详细信息列表
   */
  const handleSaveUsers = async (selectedData) => {
    try {
      // if (!selectedData.userIds || selectedData.userIds.length === 0) {
      //   ElMessage.warning('请选择要添加的用户');
      //   return;
      // }

      // 调用角色绑定用户接口
      const params = {
        roleId: Number(props.roleId),
        userIds: selectedData.userIds.map(id => Number(id))
      };

      await requestPostRoleBindUsers(params);

      ElMessage.success(`成功添加 ${selectedData.userIds.length} 个用户到角色`);
      
      // 关闭选择器弹窗
      showRoleSelect.value = false;
      
      // 刷新用户列表
      await fetchRoleUsers();
      
    } catch (error) {
      console.error('保存用户失败:', error);
      // ElMessage.error('保存用户失败，请稍后重试');
    }
  };

  // 组件挂载时获取用户列表
  onMounted(() => {
    fetchRoleUsers();
  });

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
