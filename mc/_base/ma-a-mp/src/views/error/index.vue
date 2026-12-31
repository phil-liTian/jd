<template></template>

<script setup lang="ts">
import config from '@/utils/config'

const route = useRoute()
const router = useRouter()
const projectID = ref(route.query.projectID || '')
ElMessageBox.confirm('当前页面不存在', '提示', {
  type: 'error',
  confirmButtonText: '确定',
  roundButton: true,
  showClose: false,
  showCancelButton: false,
  closeOnClickModal: false,
  closeOnPressEscape: false,
  closeOnHashChange: false,
})
  .then(() => {
    if (projectID.value) {
      router.replace({
        name: 'planList',
        query: {
          projectID: projectID.value,
        }
      })
    }
  })
  .catch((res) => {})
</script>
