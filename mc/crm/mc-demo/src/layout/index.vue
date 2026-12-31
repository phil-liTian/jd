<!--
 * @Author: phil
 * @Date: 2025-12-05 16:56:24
-->
<template>
  <!-- <MpLayout v-bind="layoutOptions" @menuClick="handleMenuClick">
    <RouterView>
      <template #default="{ Component }">
        <component :is="Component"></component>
      </template>
    </RouterView>
  </MpLayout> -->

  <mp-layout :app-id="AppId" :menuIdentify="MenuIdentify">
    <RouterView>
      <template #default="{ Component }">
        <component :is="Component"></component>
      </template>
    </RouterView>
  </mp-layout>
</template>

<script setup>
  // import MpLayout from 'remoteApp/MpLayout';
  // import { computed } from 'vue';
  import { RouterView } from 'vue-router';
  // import { useUserStoreWithOut } from '@s/modules/user';
  // import { router } from '@/router';
  import { MenuIdentify, AppId } from '@/constant';
  defineOptions({
    name: 'LayoutIndex',
  });

  // const handleMenuClick = ({ path }) => {
  //   router.push({
  //     path,
  //   });
  // };

  // const layoutOptions = computed(() => {
  //   const { iUserInfo, iMenuConfig } = useUserStoreWithOut();

  //   return {
  //     appId: 4,
  //     userInfo: iUserInfo,
  //     menuConfig: iMenuConfig,
  //     menuIdentify: MenuIdentify,
  //   };
  // });
</script>

<style scoped lang="less"></style>
