<template>
  <mp-layout :app-id="appId" :menu-identify="menuIdentify">
    <router-view />
  </mp-layout>
</template>
<script setup lang="ts">
import { computed } from 'vue'
import { useStore } from 'vuex'

const store = useStore()
const appId = computed(() => store.getters.appId || '5')
const menuIdentify = computed(() => '/a/chat')
</script>

<style>
@use '@/assets/iconfont/iconfont.css' as *;

.iconSymbol {
  width: 1em;
  height: 1em;
  vertical-align: -0.15em;
  fill: currentColor;
  overflow: hidden;
}

#template {
  height: 100%;
}
</style>
