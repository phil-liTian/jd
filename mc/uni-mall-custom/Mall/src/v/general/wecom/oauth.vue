<template>
  <view></view>
</template>

<script>
  // #ifdef H5
  import _jWeixin from 'weixin-js-sdk'
  // #endif
  export default {
    data() {
      return {}
    },
    onLoad() {
      // #ifdef H5
      const { code, corpId } = this.$Route.query
      if (code) {
        this.$nextTick(() => {
          if (uni.getSystemInfoSync().platform === 'ios') {
            _jWeixin?.miniProgram?.navigateTo({
              url: `/pages/index/index?wxOauthCode=${encodeURIComponent(code)}&corpId=${corpId}`,
            })
          } else {
            jWeixin?.miniProgram?.navigateTo({
              url: `/pages/index/index?wxOauthCode=${encodeURIComponent(code)}&corpId=${corpId}`,
            })
          }
        })
      }
      // #endif
    },
  }
</script>

<style lang="scss" scoped></style>
