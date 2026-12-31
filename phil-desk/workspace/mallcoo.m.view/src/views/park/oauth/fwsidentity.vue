<template>
  <div></div>
</template>

<script lang="ts" setup>
import { ref, onMounted, nextTick } from 'vue'
import { useRoute } from 'vue-router'
import Storage from '@/utils/storage'
import { GetOpenId } from '@/api/park'
import { useAppStore } from '@/stores/app'

const route = useRoute()
const appStore = useAppStore()

const fromurl = ref('')
const mFwsName = ref('MCOpendID')
const from_env = ref('')

const getOpenId = async (code) => {
  let mCOpendID = ''
  try {
    const res: any = await GetOpenId({
      Code: code,
    })
    if (res.m === 1) {
      mCOpendID = res.d || ''
    }
  } catch (e) {
    console.error(e)
  }
  redirectToFromPage(mCOpendID)
}

const redirectToFromPage = (mcOpendID) => {
  let url = fromurl.value
  if (mcOpendID) {
    url = `${fromurl.value}${fromurl.value.indexOf('?') !== -1 ? '&' : '?'}MCOpendID=${mcOpendID}`
  }

  if (appStore.isWxMPH5) {
    nextTick(() => {
      if (from_env.value === 'old_miniProgram') {
        wx.miniProgram.reLaunch({
          url: `/pages/index/index?url=${encodeURIComponent(url)}`,
        })
      } else {
        wx.miniProgram.reLaunch({
          url: `/v/index/index?url=${encodeURIComponent(url)}`,
        })
      }
    })
  } else if (appStore.isInsideWechat) {
    location.replace(url)
  }
}

const goAuthPage = () => {
  const appId = 'wx322404ef0719893d' // 服务商公众号appId
  const url = `https://open.weixin.qq.com/connect/oauth2/authorize?appid=${appId}&redirect_uri=${encodeURIComponent(
    location.href
  )}&response_type=code&scope=snsapi_base&state=park#wechat_redirect`
  location.replace(url)
}

onMounted(() => {
  const { code, fromurl: url, state } = route.query
  fromurl.value = decodeURIComponent(url)
  let mCOpendID = Storage.getCookie(mFwsName.value)
  if (mCOpendID?.includes('invaild')) {
    mCOpendID = ''
    Storage.removeCookie(mFwsName.value)
  }
  if (mCOpendID) {
    redirectToFromPage(mCOpendID)
  } else {
    if (code && state === 'park') {
      getOpenId(code)
    } else {
      goAuthPage()
    }
  }
})
</script>

<style lang="scss" scoped></style>
