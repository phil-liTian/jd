<template>
  <div class="common-layout">
    <lz-base-menu class="common-layout-side" :pem="pemData" />
    <div class="common-layout-body">
      <lz-base-header class="common-layout-header" />
      <router-tabs
        type="border-card"
        class="common-layout-nav"
        :tab-datas="allTabDataArr" />
      <div class="common-layout-main">
        <RouterViewKeepAliveWrapper
          :route-name-arr="allRoutes"
          :enable-route-transition="false"
          :enable-keep-alive="true"
        />
      </div>
    </div>
    <el-tooltip placement="top" content="返回顶部">
      <back-to-top :visibility-height="100" />
    </el-tooltip>
  </div>
</template>
<script lang="ts" setup>
import { getCurrentInstance } from 'vue';
import { getTagNavList, routeData } from '@/utils/menuList';
import RouterViewKeepAliveWrapper from '@/components/tagNav/router-view-keep-alive-wrapper/RouterViewKeepAliveWrapper.vue';
import { getUserInfo } from '@/api/login';
import { usePemStore } from '@/store/perms';
import Cache from '@/utils/cache';
import BackToTop from '@/components/BackToTop/index.vue';
import Auth from '@/utils/auth';

const root = getCurrentInstance()?.appContext.app;

const allTabDataArr: any = getTagNavList(routeData as any);
const allRoutes = allTabDataArr.map((item: any) => item.routeName);
const pemData = ref([]);

const router = useRouter();
router.beforeEach((to) => {
  const hasRoute = allRoutes.includes(to.name);
  if (!hasRoute) {
    allTabDataArr.push({ routeName: to.name, title: to.name });
    allRoutes.push(to.name);
  }
  return true;
});

const pemStore = usePemStore();

onMounted(() => {
  const token = Cache.getItem('token') as string;
  getUserInfo(token).then((response) => {
    const { perms } = response.data.data;
    pemStore.pem = perms;
    pemData.value = perms;
  }).catch(() => {
    Auth.toLogin();
  });
});
</script>
<style lang="scss" scoped>
.common-layout {
  height: 100vh;
  display: flex;
  align-items: stretch;
  min-width: 1280px;
  overflow-x: scroll;
  .common-layout-side {
    background-color: var(--lz-menu-bg-color);
  }

  .common-layout-body {
    display: flex;
    flex-direction: column;
    align-items: stretch;
    flex-grow: 1;
    flex-shrink: 1;
    overflow: hidden;
    .common-layout-header {
      border-bottom: 1px solid var(--el-border-color);
    }
    .common-layout-nav {
      margin: 2px 0;
      padding-bottom: 2px;
      border-bottom: 1px solid var(--el-border-color);
    }
    .common-layout-main {
      flex-grow: 1;
      flex-shrink: 1;
      overflow-y: scroll;
      padding: 8px;
      background: var(--lz-bg-color);
    }
  }
}
</style>
