<template>
  <el-container class="layout-container">
    <Sidebar :collapsed="collapsed" />
    <el-container>
      <Header :collapsed="collapsed" @toggle-collapse="collapsed = !collapsed" />
      <el-main>
        <slot />
      </el-main>
    </el-container>
  </el-container>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import Sidebar from './components/Sidebar.vue'
import Header from './components/Header.vue'

const collapsed = ref(false)
</script>

<style scoped>
.layout-container {
  height: 100vh;
}
</style>
