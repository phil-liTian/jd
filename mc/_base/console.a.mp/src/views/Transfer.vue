<template>
  <div class="workbench"></div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useRouter } from 'vue-router'
const router = useRouter()
import { getProjectDropdown } from '@/api/base.ts'

onMounted(async () => {
  const res: any = await getProjectDropdown({
    paging: {
      index: 0,
      size: 20,
    },
  })
  const list = res?.data ?? []
  if (list && list.length) {
    const projectID = list[0].id
    location.href = `/a/console/dashboard/index/${projectID}?projectID=${projectID}`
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
