<template>
  <el-tabs v-model="activeName">
    <el-tab-pane label="微信图文素材" name="first">
      <articleTemplate />
    </el-tab-pane>
    <el-tab-pane label="微信图片素材" name="second">
      <material />
    </el-tab-pane>
  </el-tabs>
</template>
<script lang="ts" setup>
import { ref } from 'vue'
import type { TabsPaneContext } from 'element-plus'
import articleTemplate from '@/views/weixin/articleTemplate/index.vue'
import material from '@/views/weixin/material/index.vue'

const activeName = ref('first')
</script>
