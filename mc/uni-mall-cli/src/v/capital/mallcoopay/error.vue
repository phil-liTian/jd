<template>
  <view>
    <mc-head :backurl="backurl" backgroundValue="transparent" title="错误页"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <mc-resulttip btnCount="1" :describeText="errorText" primaryBtnText="返回" @primaryevent="handleGoBack" iconType="warn" iconColor="#fd6a5f"> </mc-resulttip>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        errorText: '',
        backurl: '',
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    onLoad() {
      const { error, sid } = this.$Route.query
      this.errorText = decodeURIComponent(error || '') || '下单失败'
      this.backurl = `/v/capital/mallcoopay/index?bt=4&mid=${this.mid}&sid=${sid}&payment_price=0&notpartin_price=0`
    },
    methods: {
      handleGoBack() {
        this.$common.goRoutePage({ url: this.backurl, routeType: 'replaceAll' })
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
    min-height: 100vh;
  }
</style>
