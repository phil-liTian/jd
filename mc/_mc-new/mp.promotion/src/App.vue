<!--
 * @Author: phil
 * @Date: 2025-08-01 13:31:35
-->
<script setup lang="ts">
import JdForm from "remoteApp/JDForm";
</script>

<template>
  <JdForm
    :schemas="[
      {
        component: 'Input',
        label: '姓名',
        field: 'name',
        colSlot: 'IInput'
      },
    ]"
  >

      <template #IInput>asdasd</template>
  </JdForm>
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
