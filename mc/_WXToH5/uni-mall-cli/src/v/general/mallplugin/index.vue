<template>
  <view></view>
</template>

<script>
  export default {
    data() {
      return {}
    },
    onShow() {
      // #ifdef MP-ALIPAY
      const { aliMallId, pluginName } = this.$Route.query
      if (!my.canIUse('plugin.dynamic') && !my.isIDE) {
        uni.showModal({
          title: '提示',
          content: '当前版本较低，暂不支持此功能，请升级应用后重试',
          cancelText: '取消',
          confirmText: '立即升级',
          success: (res) => {
            if (res.confirm) {
              my.ap && my.ap.updateAlipayClient && my.ap.updateAlipayClient()
            } else {
              this.$common.goBack()
            }
          },
        })
      } else {
        my.loadPlugin({
          plugin: `${pluginName}@*`,
          success: () => {
            if (aliMallId) {
              // 商圈到家插件
              this.$common.goRoutePage({
                url: `dynamic-plugin://${pluginName}/index?mallId=${aliMallId}`,
                routeType: 'replace',
              })
            } else {
              // TODO
            }
          },
          fail: () => {
            uni.showModal({
              title: '提示',
              content: '加载异常，请稍后重试',
              showCancel: false,
              confirmText: '确定',
              success: (res) => {
                if (res.confirm) {
                  this.$common.goBack()
                }
              },
            })
          },
        })
      }
      // #endif
    },
  }
</script>
<style scoped lang="scss">
  page {
    background: #fff;
  }
</style>
