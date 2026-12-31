<template>
  <el-config-provider namespace="ec">
    <router-view />
  </el-config-provider>
</template>

<script lang="ts">
import { defineComponent } from 'vue'

export default defineComponent({
  setup() {
    return {}
  },
})
</script>

<style lang="scss">
html,
body {
  background-color: #f2f6fc;
}
</style>
