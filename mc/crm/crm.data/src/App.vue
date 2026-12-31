<!--
 * @Author: phil
 * @Date: 2025-10-15 13:53:20
-->
<script setup lang="ts">
import JDTable from "remoteApp/JDTable";
import { simpleColumns, simpleData, formConfig } from "./data.config";
</script>

<template>
  <JDTable
    :columns="simpleColumns"
    :data="simpleData"
    :formConfig="formConfig"
  />
</template>

<style scoped>
.logo {
  height: 6em;
  padding: 1.5em;
  will-change: filter;
  transition: filter 300ms;
}
.logo:hover {
  filter: drop-shadow(0 0 2em #646cffaa);
}
.logo.vue:hover {
  filter: drop-shadow(0 0 2em #42b883aa);
}
</style>
