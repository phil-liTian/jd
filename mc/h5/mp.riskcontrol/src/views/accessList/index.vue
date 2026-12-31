<!--用户黑名单-->
<template>
  <div class="page-container">
    <div class="page-header">
      <div class="page-title">{{ $route.meta.title }}</div>
    </div>
    <div class="page-body">
      <el-tabs v-model="type" @tab-click="handleClick">
        <el-tab-pane
          label="黑名单管理"
          :name="1"
          v-if="
            checkPermission([
              {
                appId: '5',
                operator: 'AND',
                permissions: [qyPermisstion.PrjBlacklistManage],
              },
            ])
          "
        >
          <user-black-list></user-black-list>
        </el-tab-pane>
        <el-tab-pane
          label="白名单管理"
          :name="2"
          v-if="
            checkPermission([
              {
                appId: '5',
                operator: 'AND',
                permissions: [qyPermisstion.PrjWhitelistManage],
              },
            ])
          "
        >
          <user-white-list></user-white-list>
        </el-tab-pane>
      </el-tabs>
    </div>
  </div>
</template>
<script lang="ts" setup>
  import { onMounted, ref, getCurrentInstance } from 'vue';
  import { useRouter, useRoute } from 'vue-router';
  import { ElMessage } from 'element-plus';
  import type { TabsPaneContext } from 'element-plus';
  import userWhiteList from './userWhiteList/detail.vue';
  import userBlackList from './userBlackList/detail.vue';

  const route = useRoute();
  const router = useRouter();
  const { proxy } = getCurrentInstance() as any;
  const type = ref(Number(route.query.type) || 1);
  const pageType = ref(Number(route.query.type) || 1);

  const checkPagePermission = () => {
    const noPermission = [
      {
        isFalse:
          pageType.value == 1 &&
          !proxy.checkPermission([
            {
              appId: '5',
              operator: 'AND',
              permissions: [proxy.qyPermisstion.PrjBlacklistManage],
            },
          ]),
      },
      {
        isFalse: !proxy.checkPermission([
          {
            appId: '5',
            operator: 'AND',
            permissions: [proxy.qyPermisstion.PrjWhitelistManage],
          },
        ]),
      },
    ];
    if (noPermission.some(item => item.isFalse)) {
      ElMessage.error('无访问权限');
    }
  };
  //切换一级tab
  const handleClick = (tab: TabsPaneContext) => {
    let queryParams: any = {};
    if (route.query.mgroupID) {
      // 集团层
      queryParams = {
        mgroupID: route.query.mgroupID,
      };
    } else if (route.query.mallID) {
      // 项目层
      queryParams = {
        mallID: route.query.mallID,
      };
    }

    router.push({
      path: '/accessList',
      query: {
        type: tab.props.name,
        ...queryParams,
      },
    });
  };

  onMounted(() => {
    checkPagePermission();
  });
</script>
<style lang="scss" scoped>
  .mg-tit-bar {
    display: flex;
    justify-content: space-between;
    height: 57px;
    line-height: 57px;
    padding: 0 20px;
    border-bottom: 1px solid #e4e7ed;
    background-color: #fff;
    h1 {
      margin: 0;
      font-size: 18px;
      color: #303133;
      line-height: 57px;
    }
  }

  .mg-container-box {
    margin: 20px 0 0 20px;
  }
</style>
