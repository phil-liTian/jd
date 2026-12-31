<template>
  <view class="_page">
    <mc-head :title="pagetype === 'ocr' ? '积分成功' : '提交成功'" :showBack="false"></mc-head>
    <block v-if="pageLoading > 0">
      <view class="wrap" :style="wrapStyle" v-if="pagetype === 'ocr'">
        <view class="ocr_sus_main" v-if="infos">
          <view class="ocr_sus_t"></view>
          <view class="ocr_sus_b">
            <view class="ocr_sus_i_img">
              <image class="_image" mode="aspectFit" src="/@sources_i1/sp_mall/7fn7rba2-ff9f-4b26-92b4-b35d02ac4210.png" />
            </view>
            <view class="ocr_sb_status">积分成功</view>
            <view class="ocr_sb_card" @tap="goPoint">
              <view class="sc_ava">
                <image class="_image" mode="aspectFit" :src="infos.avatar" />
              </view>
              <view class="sc_center">
                <view class="sc_cname">{{ infos.nickName }}</view>
                <view class="sc_ct">{{ infos.cardTitle }}</view>
              </view>
              <view class="sc_r">
                <view class="sc_rj">{{ infos.bonus }}积分</view>
                <view class="iconfont iconarrow-right-copy sc_ri"></view>
              </view>
            </view>
            <view class="ocr_sb_msg">
              <view class="sm_item">
                <view class="sm_l">获得积分</view>
                <view class="sm_r bonus">{{ infos.consumeBonus }}</view>
              </view>
              <view class="sm_item">
                <view class="sm_l">消费金额</view>
                <view class="sm_r">¥{{ infos.amount }}</view>
              </view>
              <view class="sm_item">
                <view class="sm_l">消费商户</view>
                <view class="sm_r">{{ infos.shopList && infos.shopList.length ? infos.shopList[0].shopName : '' }}</view>
              </view>
              <view class="sm_item">
                <view class="sm_l">消费时间</view>
                <view class="sm_r">{{ infos.consumptionTime }}</view>
              </view>
            </view>
            <view class="ocr_lines"></view>
            <view class="ocr_bth">
              <view class="ocr-bb_btn" @tap="continuepoint">再积一笔</view>
            </view>
          </view>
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
      }
    },
    onLoad: function (options) {
      this.getrecommend()
      this.scanType = options.scanType
      this.orderNo = options.orderNo
      this.pagetype = options.pagetype
      if (options.orderNo) {
        this.handleBonus()
      }
      this.pageLoading = 1
      this.$common.setNavigationBarTitle({
        title: options.pagetype === 'ocr' ? '积分成功' : '提交成功',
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
      //继续积分
      continuepoint: function () {
        const self = this
        var url = 'v/user/selfintegral/index'

        self.$common.goRoutePage({ url: url, routeType: 'replace' })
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
