<template>
  <nodecell :nodeData="nodeData" @nodeClick="nodeClick" />
</template>
<script lang="ts" setup>
import { ref, unref, reactive, onMounted, nextTick, inject } from 'vue'
import _ from 'lodash'
import { ElMessage, ElMessageBox } from 'element-plus'
import { useRouter, useRoute } from 'vue-router'
import nodecell from './nodecell.vue'

const node = inject('getNode')
const nodeData = node().getData()

const nodeClick = () => {
  console.log(123)
}
onMounted(() => {})
window.onresize = function () {}
</script>

<style lang="scss" scoped></style>
