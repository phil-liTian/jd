<script>
  export default {
    created() {},
    mounted() {},
    onLaunch(options) {
      this.bindMiniOpenId()
    },
    onShow(options) {
      const qrCode = options?.query?.qrCode
      if (qrCode) {
        getApp().globalData.qrCode = qrCode
      }
    },
    onHide() {},
    methods: {
      bindMiniOpenId() {
        if (!this.$common.isLogin()) {
          return
        }
        this.$axios({
          url: 'api/customv3/XADYC/bindMiniOpenId',
          data: {
            MallID: this.$store.getters.mid,
          },
        })
      },
    },
    globalData: {
      initResolved: false,
    },
  }
</script>

<style lang="scss"></style>
