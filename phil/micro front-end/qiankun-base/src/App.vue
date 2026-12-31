<!--
 * @Author: phil
 * @Date: 2025-07-03 16:38:02
-->
<script setup lang="ts">
// import { ref } from "vue";
import { RouterView } from "vue-router";
// import { Button } from "ant-design-vue";
</script>

<!-- <template>
  <div>
    主应用: {{ message }}
    <Button @click="add">add</Button>
    <div id="subapp-viewport"></div>
  </div>

  <router-view>
    <div id="subapp-viewport"></div>
  </router-view>
  <router-view />
</template> -->

<template>
  <router-view />
</template>

<style>
.red {
  color: red;
}
</style>
