<script>
  export default {
    created() {},
    mounted() {},
    onLaunch(options) {},
    onShow(options) {
      const qrCode = options?.query?.qrCode
      if (qrCode) {
        getApp().globalData.qrCode = qrCode
      }
    },
    onHide() {},
    methods: {},
    globalData: {
      initResolved: false,
    },
  }
</script>

<style lang="scss">
</style>
