<template>
  <view class="_page">
    <mc-head :title="(pagetype === 'ocr' ? jifen : '提交') + '成功'" :showBack="false"></mc-head>
    <block v-if="pageLoading > 0">
      <view class="wrap" :style="wrapStyle" v-if="pagetype === 'ocr'">
        <view class="ocr_sus_top">
          <view class="ocr_sb_status">{{ jifen }}成功</view>
        </view>
        <view class="ocr_sus_main" v-if="infos">
          <view class="ocr_sus_t"></view>
          <view class="ocr_sus_b">
            <view class="inner_bg_w">
              <view class="sm_item_p" v-if="infos.consumeBonus">
                <text class="p1">+</text><text class="p2">{{ infos.consumeBonus }}</text
                ><text class="p3">{{ jifen }}</text>
              </view>
              <view class="ocr_sb_msg">
                <view class="sm_item">
                  <view class="sm_l">消费金额</view>
                  <view class="sm_r">¥{{ infos.amount || 0 }}</view>
                </view>
                <view class="sm_item">
                  <view class="sm_l">消费商户</view>
                  <view class="sm_r_shop" v-if="infos.shopList && infos.shopList.length">
                    <image class="_image" mode="aspectFit" :src="infos.shopList[0].shopLogo" />
                    <text>{{ infos.shopList[0].shopName }}</text>
                  </view>
                </view>
                <view class="sm_item">
                  <view class="sm_l">消费时间</view>
                  <view class="sm_r">{{ infos.consumptionTime || '' }}</view>
                </view>
              </view>
            </view>
            <view class="ocr_sus_b_bg">
              <view class="b_bg_c" v-for="i in 15" :key="i"></view>
            </view>
          </view>
        </view>
        <view class="ocr_bth">
          <view class="ocr-bb_btn" @tap="backpoint">再积一笔</view>
        </view>
      </view>
      <view class="wrap" v-else>
        <mc-resulttip statusText="提交成功" describeText="我们将尽快完成审核\n在此期间请您保留小票以便核对" defaultBtnText="再积一笔" primaryBtnText="查看申请记录" @defaultevent="continuepoint" @primaryevent="seerecord"> </mc-resulttip>

        <mc-featured :linkUrl="recommendData.ResUrl" :customStyle="'padding: 46rpx 0 24rpx;'" :imgUrl="recommendData.Photo"></mc-featured> </view
    ></block>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        recommendData: {
          Photo: '',
          ResUrl: '',
        },
        orderNo: '',
        pagetype: '',
        infos: null,
        pageLoading: 0,
        scanType: '',
        jifen: '积分'
      }
    },
    onLoad: function (options) {
      this.jifen = this.$store.getters.ext.jifen
      this.getrecommend()
      this.scanType = options.scanType
      this.orderNo = options.orderNo
      this.pagetype = options.pagetype
      if (options.orderNo) {
        this.handleBonus()
      }
      this.pageLoading = 1
      this.$common.setNavigationBarTitle({
        title: options.pagetype === 'ocr' ? this.jifen + '成功' : '提交成功',
      })
    },
    methods: {
      async handleBonus() {
        const self = this
        const res = await self.$axios({
          url: 'api/photobonus/Ticket/ReviewSuccess',
          data: {
            mallId: self.$store.getters.mid,
            orderNo: self.orderNo,
          },
        })
        if (res?.d?.data) {
          const infos = res.d.data
          if (infos.avatar) {
            infos.avatar = self.$common.formatImgUrl(infos.avatar, 70, 70, 3, 100, '_row')
          }
          self.infos = infos
        }
      },
      backpoint: function () {
        uni.navigateBack({
          delta: 1
        })
      },
      //继续积分
      continuepoint: function () {
        const self = this
        var url = 'v/user/selfintegral/index'

        self.$common.goRoutePage({ url: url })
      },
      //获取商场推荐位
      async getrecommend() {
        var self = this
        const res = await self.$axios({
          url: 'api/content/Recommend/GetRecommend',
          data: {
            MallID: self.$store.getters.mid,
            ModuleID: 6,
            RefID: '',
            SubModuleID: 62,
          },
        })
        if (res != null && res.d != null) {
          var imgUrl = self.$common.formatImgUrl(res.d.Photo)
          res.d.Photo = imgUrl

          if (self.$common.isNullOrEmpty(res.d.ResUrl)) {
            res.d.ResUrl = ''
          }

          self.recommendData = res.d
        }
      },
      //查看申请记录
      seerecord: function () {
        const self = this
        self.$common.goRoutePage({
          url: 'v/user/applyrecord/index',
        })
      },
    },
  }
</script>

<style lang="scss">
  @import './index.scss';
</style>
