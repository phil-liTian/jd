<!--
 * @Author: phil
 * @Date: 2026-06-02 15:33:21
-->
<template>
  <component :is="'mp-layout'" :key="AppId" :shop-id="shopId" :app-id="40" :menu-identify="MenuIdentify"
  :side-menu-bg-color="menuBgColor" 
  :side-menu-active-bg-color="menuBgAcColor" 
  :side-menu-text-color="textColor" 
  :side-menu-active-text-color="acTextColor"
  :side-sub-menu-active-text-color="secondActTextColor">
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
  // import { useUserStoreWithOut } from '@/modules/user';
  const MenuIdentify = '/a/shopping/'
  import store from '@/store';
  defineOptions({
    name: 'LayoutIndex',
  });
  const AppId =computed(()=>store.state.user?.appId ?? 0)  //ref(store.state.user?.appId ?? 0);
  const shopId = computed(()=> 1010462 || store.state.user?.shopId)
  const menuBgColor = computed(()=>shopId.value > 0? '#028BB2':'')
  const menuBgAcColor = computed(()=>shopId.value > 0? '#2BC6CF':'')
  const textColor = computed(()=>shopId.value > 0? '#fff':'')
  const acTextColor = computed(()=>shopId.value > 0? '#fff':'')
  const secondActTextColor = computed(()=>shopId.value > 0? '#028BB2':'')
  console.log(store.state,'yyyyyyyyy',menuBgColor.value,menuBgAcColor.value)

</script>

<style scoped lang="less"></style>
