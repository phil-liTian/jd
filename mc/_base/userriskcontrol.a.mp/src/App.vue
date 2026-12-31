<script setup lang="ts">
import { computed } from 'vue'
import { useStore } from 'vuex'
const store = useStore()
const appId = computed(() => store.getters.appId)
const menuidentify = '/a/userriskcontrol/'
</script>

<template>
  <mp-layout :app-id="appId" :menu-identify="menuidentify">
    <router-view></router-view>
  </mp-layout>
</template>

<style scoped></style>
