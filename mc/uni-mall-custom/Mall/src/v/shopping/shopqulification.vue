<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="经营资质"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <view class="richtext">
        <mc-richtext class="xheditorReset" :text="pageData"></mc-richtext>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        pageData: '',
        //页面数据
        shopID: '',
        wrapStyle: '',
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const options = this.$Route.query
      this.shopID = this.$common.isNullOrEmpty(options.shopid) ? '' : options.shopid
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getdata()
    },
    methods: {
      async getdata() {
        let url = `api/shopping/Config/Mall/Qualify`
        if (!this.$common.isNullOrEmpty(this.shopID)) {
          url = `api/shopping/Config/Shop/Qualify`
        }
        const res = await this.$axios({ url, data: { MallID: this.$store.getters.mid, shopId: this.shopID } })
        if (res.m === 1) {
          this.pageData = res.d.Desc == null ? '' : res.d.Desc
        }
      },
    },
  }
</script>
<style>
  page {
    background: $bg-gray-color;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .richtext {
    padding: 32rpx;
  }
</style>
