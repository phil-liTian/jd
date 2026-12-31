<!--
 * @Author: phil
 * @Date: 2025-12-03 14:21:32
-->
<template>
  <div :class="prefixCls">
    <el-container>
      <!-- 侧边栏 -->
      <Sider
        :menuConfig="menuConfig.menuList ? menuConfig : state.iMenuConfig || {}"
        :open="!state.collapsed"
        :menuIdentify="menuIdentify"
        @toggle="show => (state.collapsed = !show)"
        @menuClick="handleClick"
      />
      <el-container direction="vertical">
        <!-- 头部内容 -->
        <Header
          v-model:collapsed="state.collapsed"
          :userInfo="userInfo || state.iUserInfo || {}"
          :passwordUrl="passwordUrl"
          :signoutUrl="signoutUrl"
        />
        <!-- 主要内容区域 -->
        <Main>
          <template #default>
            <slot></slot>
          </template>
        </Main>
      </el-container>
    </el-container>
  </div>
</template>

<script setup lang="ts">
  import { useDesign } from '@hooks/web/useDesign';
  import Sider from './sider/index.vue';
  import Header from './header/index.vue';
  import Main from './main/index.vue';
  import mpRequest from '@api/mp/index';
  import type { IMenu, IUserInfo } from '../types/menu';
  import { reactive } from 'vue';
  import { propTypes } from '@/utils/propTypes';
  const { prefixCls } = useDesign('layout');
  const emits = defineEmits(['menuClick']);

  const props = defineProps({
    logoImgBaseUrl: propTypes.string.def(import.meta.env.VITE_APP_IMG_URL),
    passwordUrl: propTypes.string,
    signoutUrl: propTypes.string,
    menuIdentify: propTypes.string.def('/a/pms2'), // 站点标识
    appId: propTypes.number.def(5),
    userInfo: propTypes.object.def({}),
    menuConfig: propTypes.object.def({}),
  });
  const state = reactive<{ iMenuConfig: IMenu | null; collapsed: boolean; iUserInfo: IUserInfo | null }>({
    iMenuConfig: null,
    collapsed: false,
    iUserInfo: null,
  });

  const handleClick = e => {
    emits('menuClick', e);
  };

  const getMenuList = async () => {
    const res: IMenu = await mpRequest.requestGetMenu2({
      // 运营层
      // appId: 4,
      // 商场层
      appId: props.appId,
    });

    state.iMenuConfig = res;
  };

  const getUserInfo = async () => {
    const res = await mpRequest.requestGetUserInfo();
    state.iUserInfo = res;
  };

  if (import.meta.env.MODE !== 'production') {
    getMenuList();
    getUserInfo();
  }

  defineExpose({
    state,
  });
</script>

<style lang="less">
  @import '@/design/var/index.less';
  @prefix-cls: ~'@{namespace}-layout';
  .@{prefix-cls}{
    height: 100vh;

    >.el-container {
      height: 100%;

      .el-container {
        background-color: #f2f6fc;
      }
    }
  }
</style>
