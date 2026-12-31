<template>
  <el-drawer v-model="drawerVisible" title="消息发送详情" size="85%" @close="handleClose">
    <iframe :src="iframeUrl" frameborder="0" style="width: 100%; height: 100%"></iframe>
  </el-drawer>
</template>
<script setup lang="ts">
const props = defineProps<{}>()

const drawerVisible = ref(false)
const iframeUrl = ref('')

const handleOpen = ({ iframeUrl: url = '' } = {}) => {
  iframeUrl.value = url
  drawerVisible.value = true
}

const handleClose = () => {
  drawerVisible.value = false
}

defineExpose({
  handleOpen,
})

onMounted(() => {})
</script>

<style lang="scss" scoped></style>
