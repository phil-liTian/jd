<template>
  <div></div>
</template>

<script lang="ts" setup>
import { onMounted, ref } from 'vue'
import { GetMiniProgramInfo } from '@/api/wecom'
import { useUserStore } from '@/stores/user'
import formatUtil from '@/utils/format.js'
import { useRoute } from 'vue-router'

const userStore = useUserStore()
const router = useRoute()
const kfId: any = ref('')
const extParams: any = ref(null)

const concatUrlParams = (url: string, paramsStr: string) => {
  return url + (paramsStr ? (url.indexOf('?') > -1 ? '&' : '?') + paramsStr : '')
}

const getCustomServiceConfig = async () => {
  const res: any = await GetMiniProgramInfo({
    kfId: kfId.value,
  })
  if (res.m === 1 && res.d && res.d.bizCode === 1) {
    let { kfUrl } = res.d.data
    if (kfUrl) {
      if (userStore.uid) {
        kfUrl = concatUrlParams(kfUrl, `uid=${userStore.uid}`)
      }
      if (extParams.value) {
        kfUrl = concatUrlParams(kfUrl, formatUtil.objToQueryString(extParams.value))
      }
      location.replace(kfUrl)
    }
  }
}
onMounted(() => {
  const { id, mid, ...params } = router.query
  kfId.value = id
  if (params && Object.keys(params).length) {
    extParams.value = params
  }
  if (kfId.value) {
    getCustomServiceConfig()
  }
})
</script>

<style lang="scss" scope></style>
