<template>
  <view>
    <mc-head :title="headTitle" backgroundValue="#4870BF" colorValue="#fff"></mc-head>
    <view :style="wrapStyle">
      <view class="page-content">
        <!-- 企微码组件 -->
        <mc-qycode ref="mcQyCode" @pagechange="handlePageChange"></mc-qycode>
      </view>
    </view>

    <!-- 提示弹窗 -->
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'

  export default {
    data() {
      return {
        headTitle: '',
        normalTitle: '',
      }
    },
    computed: {
      ...mapGetters(['platform', 'isInsideWechat', 'isInsideWxwork', 'isWxMPH5']),
    },
    onLoad() {
      const { qrCodeId, qrCodeType, codeTitle = '', codeDesc = '' } = this.$Route.query

      if (qrCodeType == 1) {
        this.normalTitle = '添加企微客户经理'
      } else if (qrCodeType == 2) {
        this.normalTitle = '添加企微客户群'
      }

      if (this.platform === 'h5') {
        if ((this.isInsideWechat && !this.isInsideWxwork) || this.isWxMPH5) {
          this.$nextTick(() => {
            this.$refs.mcQyCode.init({
              qrCodeId,
              qrCodeType,
              extend: {
                codeType: 1,
                codeTitle,
                codeDesc,
              },
            })
          })
        } else {
          this.$nextTick(() => {
            this.$showModal({
              title: '提示',
              content: '当前页面仅支持在微信中访问',
              showCancel: false,
              success: (res) => {},
            })
          })
        }
      }
    },
    methods: {
      handlePageChange(e) {
        const { title } = e
        this.headTitle = title || this.normalTitle
        document.title = title || this.normalTitle
      },
    },
  }
</script>
<style scoped lang="scss">
  page {
    background: #f4f4f4;
  }
</style>
