<template>
  <div class="workbench"></div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useStore } from 'vuex'
import { useRouter } from 'vue-router'
const router = useRouter()
import { getProjectList } from '@/api/base'
const store = useStore()

onMounted(async () => {
  const res: any = await getProjectList({
    paging: {
      index: 0,
      size: 10000,
    },
  })
  const list = res?.data?.list ?? []
  if (list && list.length) {
    // 获取当前URL的callback参数
    const callback = window.location.search.includes('?callback=')
      ? window.location.search.substring('?callback='.length)
      : ''

    let findItem
    const IdentityType = store.state.user.userInfo.IdentityType
    if (IdentityType == 6) {
      findItem = list.find((x) => x.projectType == 'Group')
    } else if (IdentityType == 2) {
      findItem = list.find((x) => x.projectType == 'Single')
    } else if (IdentityType == 4) {
      findItem = list.find((x) => x.projectType == 'Group')
    }
    if (!findItem) {
      findItem = list[0]
    }
    if (callback) {
      // 如果存在callback参数，跳转到callback地址
      // 替换callback中的${projectID}或{projectID}为实际的projectID

      const processedCallback = callback.replace(
        /\$\{projectID\}|\{projectID\}/g,
        findItem.projectID,
      )
      location.href = processedCallback
    } else {
      // 如果没有callback参数，使用默认跳转
      location.href = `/a/console/dashboard/index/${findItem.projectID}?projectID=${findItem.projectID}`
    }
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
  left: 0;
  z-index: 2222;
}
</style>
