<!--
 * @Author: phil
 * @Date: 2025-12-09 17:37:44
-->
<template>
  <JDPage :title="config.title" class="role-edit-page">
    <div class="role-edit-wrapper">
      <div class="role-edit-left-menu">
        <div class="cur-role-view">
          <div class="name" @click="showRoleEdit = true">{{ roleInfo.name }}</div>
          <span>{{ roleInfo.desc }}</span>
        </div>

        <div class="role-menu">
          <div
            :class="['menu-item', activeKey === menu.key ? 'active' : '']"
            v-for="menu in roleEditMenu"
            :key="menu.key"
            @click="handleMenuClick(menu.key)"
          >
            {{ menu.label }}
          </div>
        </div>
      </div>
      <div class="role-edit-right">
        <component :is="showComponent" :roleInfo="roleInfo" :roleId="roleInfo.id" :operators="operators" />
      </div>
    </div>
    <RoleAdd v-model:show="showRoleEdit" :roleInfo="roleInfo" @refresh="getUserInfo" />
  </JDPage>
</template>

<script setup>
  import JDPage from 'remoteApp/JDPage';
  import config from './page';
  import roleEditMenu from './data.config';
  import RoleAdd from '../components/RoleAdd.vue';
  import DataPermission from './components/DataPermission.vue';
  import RoleMember from './components/RoleMember.vue';
  import FunctionPermission from './components/FunctionPermission.vue';
  import roleReq from '@a/role/index';
  import { useRoleStore } from '@s/modules/role';
  defineOptions({
    name: 'RoleEdit',
  });

  const activeKey = ref('function');
  const showRoleEdit = ref(false);
  const route = useRoute();
  const roleInfo = ref({});
  const roleStore = useRoleStore();
  const operators = ref([]);

  // 动态组件映射
  const componentMap = {
    FunctionPermission: FunctionPermission, // 临时使用DataPermission，需要创建FunctionPermission组件
    DataPermission: DataPermission,
    RoleMember: RoleMember, // 临时使用DataPermission，需要创建RoleMember组件
  };

  const showComponent = computed(() => {
    const currentMenu = roleEditMenu.find(v => v.key === activeKey.value);
    const componentName = currentMenu?.component;
    return componentMap[componentName] || DataPermission;
  });

  const handleMenuClick = key => {
    activeKey.value = key;
  };

  const getUserInfo = async () => {
    const { roleId } = route.query || {};
    const res = await roleReq.requestPostRoleGetBasic({ roleId });
    roleInfo.value = res.data;
  };

  // 获取所有操作符数据
  const fetchAllOperators = async () => {
    try {
      await roleStore.fetchAllOperators();
      operators.value = roleStore.getOperators;
    } catch (error) {
      console.error('获取操作符数据失败:', error);
      operators.value = [];
    }
  };

  // 初始化数据
  const initData = async () => {
    await Promise.all([
      getUserInfo(),
      fetchAllOperators()
    ]);
  };

  initData();
</script>

<style scoped lang="less">
  .role-edit-page {
    .role-edit-wrapper {
      display: flex;
      height: calc(100vh - 158px);
      .role-edit-left-menu {
        min-width: 292px;
        width: 292px;
        height: 100%;
        min-height: 100%;
        border-right: 10px solid #f8f9fa;

        .cur-role-view {
          height: 80px;
          border-bottom: 1px solid #e4e7ed;
          padding: 20px;

          .name {
            margin-bottom: 4px;
            font-size: 18px;
            font-weight: 500;
            cursor: pointer;
          }

          span {
            color: #999999;
            font-size: 12px;
          }
        }

        .role-menu {
          padding: 10px 20px;
          .menu-item {
            margin-bottom: 16px;
            cursor: pointer;
            color: #333;

            &.active {
              color: #409eff;
            }
          }
        }
      }

      .role-edit-right {
        flex: 1;
      }
    }
  }
</style>
