<template>
  <div class="workbench"></div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useRouter } from 'vue-router'
const router = useRouter()
import { getProjectList } from '@/api/base.ts'

onMounted(async () => {
  const res: any = await getProjectList({
    paging: {
      index: 0,
      size: 20,
    },
  })
  const list = res?.data?.list ?? []
  if (list && list.length) {
    location.href = `/a/console/dashboard/index/${list[0].projectID}?projectID=${list[0].projectID}`
  } else {
    router.replace(`/workbench`)
  }
})
</script>
<style lang="scss" scoped>
.workbench {
  width: 100%;
  height: 100%;
  padding-top: 20px;
  border-radius: 10px;
  background: #fff;
  position: fixed;
  top: 0;
  z-index: 2222;
}
</style>
