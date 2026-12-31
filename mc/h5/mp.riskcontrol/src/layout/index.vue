<template>
  <component :is="'mp-layout'" :app-id="AppId" :menu-identify="MenuIdentify">
    <RouterView>
      <template #default="{ Component }">
        <component :is="Component"></component>
      </template>
    </RouterView>
  </component>
</template>

<script setup>
  import { ref } from 'vue';
  import { RouterView } from 'vue-router';
  import { useUserStoreWithOut } from '@s/modules/user';
  import { MenuIdentify } from '@/constant';

  defineOptions({
    name: 'LayoutIndex',
  });

  const AppId = ref(0);

  const { appId } = useUserStoreWithOut();

  AppId.value = appId;
</script>

<style scoped lang="less"></style>
