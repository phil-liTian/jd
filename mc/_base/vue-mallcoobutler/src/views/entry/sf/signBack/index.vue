<template>
  <div></div>
</template>

<script>
import wx from 'weixin-js-sdk'

export default {
  data() {
    return {}
  },
  mounted() {
    this.goBackMiniProgram()
  },
  methods: {
    goBackMiniProgram(){
      isMiniProgram(function(isWxMiniprogram){
        if(isWxMiniprogram){
          wx.miniProgram.reLaunch({
            url: `/entry/pages/entryList/index?type=jump&targeturl=${encodeURIComponent(config.local + "/entry/list")}`,
          })
        }
      })
    }
  },
}
</script>

<style>
</style>