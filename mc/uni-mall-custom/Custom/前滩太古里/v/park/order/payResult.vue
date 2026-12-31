<template>
  <view class="park-page" :style="wrapStyle">
    <mc-head :title="headTitle" :backgroundValue="headBg" :showBack="false"></mc-head>
    <view class="park-body">
      <template v-if="status == 1">
        <view class="wrap_content">
          <view class="park-leave-tips">
            <text class="uiconfont uicon-message message-icon"></text>
            {{ orderInfo.tips }}
          </view>

          <view class="park-result-content">
            <image src="https://i1.mallcoo.cn/sp_mall/6du5z14f-ddec-451f-a9c2-4b233fcc3358.png"></image>
            <text class="result_tip">{{ orderInfo.orderStatusStr }}</text>
            <view class="price f-bold-600">
              <text>{{ orderInfo.amount }}</text>
              <view class="unit">
                元
                <view v-if="orderInfo.discount > 0" class="discount_box">
                  <view class="triangle"></view>
                  <view class="discount_wrap">已优惠{{ orderInfo.discount }}元</view>
                </view>
              </view>
            </view>
          </view>

          <view class="list_item_wrap">
            <view v-if="orderInfo.amount * 1 > 0 && isOpenInvoice" class="list_item" @click="gotoInvoiceCenter">
              <view class="title">开发票</view>
              <view class="right_arrow"></view>
            </view>
            <view class="list_item" :data-url="pageLinkConfig.orderDetail" @click="gotoPage">
              <view class="title">订单详情</view>
              <view class="right_arrow"></view>
            </view>
          </view>
        </view>
        <view class="phone" v-if="orderInfo.contractTel">
          <view class="phone-inner" @click="showPhoneBox"><text class="uiconfont uicon-linetel"></text>客服电话</view></view
        >
      </template>

      <template v-if="status == -1">
        <view class="fail_box">
          <image src="https://i1.mallcoo.cn/sp_mall/62v1dd47-a943-451b-af1c-9925c77fb4af.png"></image>
          <view class="title">{{ orderInfo.orderStatusStr }}</view>
          <view class="fail_wrap">{{ orderInfo.failReason || '系统故障暂不可交费' }}</view>
          <view class="btn_box">
            <view class="btn btn_cancel" data-routetype="replace" :data-url="pageLinkConfig.parkIndex" @click="gotoPage">返回停车首页</view>
            <view v-if="orderInfo.plateNo" class="btn btn_main btnHigh f-bold-600" data-routetype="replace" :data-url="pageLinkConfig.feeDetails" @click="gotoPage">再试一次</view>
          </view>
          <view class="phone" v-if="orderInfo.contractTel">
            <view class="phone-inner" @click="showPhoneBox"><text class="uiconfont uicon-linetel"></text>客服电话</view></view
          >
        </view>
      </template>
      <view class='adv_place' data-url="adv.url" data-tap="gotoPage" @click="tapProxy" data-eventarg="5c68d8" v-if="adv.url && isShowAd">
        <image class='adv_img' mode='widthFix' :src="adv.img"></image>
      </view>
    </view>

    <view class="park-bottom-right-bg"></view>

    <!-- 定制开票按钮 -->
    <mc-park-invoice :isShow.sync="invoiceShow" @confirm="openInvoice"></mc-park-invoice>

    <!-- 查询缴费结果弹框 -->
    <mc-park-orderresult :isShow="orShow" :minu="minu" :move="orMove"> </mc-park-orderresult>

    <!-- 拨打客服电话 -->
    <mc-phonemodal :isShow.sync="isShowPhone" @close="closePhoneBox" :phone="orderInfo.contractTel"></mc-phonemodal>

    <!-- 弹框 -->
    <mc-modal ref="mcModal"></mc-modal>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import util from '../utils/index'

  import parkInvoiceMixin from '../utils/invoice-mixin'
  import parkDefaultMixin from '../utils/mixin'
  import mcParkOrderresult from '../components/mc-park-orderresult/mc-park-orderresult'
  import mcParkInvoice from '../components/mc-park-invoice/mc-park-invoice'

  export default {
    mixins: [parkDefaultMixin, parkInvoiceMixin],
    data() {
      return {
        headTitle: '缴费结果',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
        isShowPhone: false,
        orderInfo: {},
        orShow: false,
        minu: 0,
        orMove: false,
        isOpenInvoice: false,
        pid: '',
        orderid: '',
        orderNo: '',
        plateNo: '',
        loading: false,
        isPark: 0,
        invoiceShow: false, //定制开票控制
        parkType: 0,
        status: 0,
        isShowAd: false,
        adv: {
          url: '',
          img: ''
        }
      }
    },
    components: {
      mcParkOrderresult,
      mcParkInvoice,
    },
    onLoad() {
      const { pid, orderid, parkType, orderNo, plateNo } = this.$Route.query

      this.pid = pid ? parseInt(pid) : 0
      this.orderid = orderid || 0
      this.parkType = parkType || 0
      this.orderNo = orderNo || 0
      this.plateNo = plateNo || ''

      // 分享地址
      if (this.parkType) {
        this.shareData = Object.assign({}, this.shareData, {
          path: this.$common.getShareUrl({
            parameter: `parkType=${this.parkType}`,
          }),
        })
      }

      this.getOrderDetail()
      this.getInvocieSet()
      if(this.$common.isLogin()) {
        this.setIsShowAd()
        this.getAdv()

      }
    },
    onShareAppMessage() {
      return this.shareData
    },
    onShareTimeline() {
      return {
        title: this.shareData.title || '缴费结果',
      }
    },
    computed: {
      pageLinkConfig() {
        return {
          orderDetail: `/v/park/order/details?orderid=${this.orderid}&pid=${this.pid}&parkType=${this.parkType}&orderNo=${this.orderInfo.orderNo}`,
          parkIndex: `/v/park/index/index?pid=${this.pid}&parkType=${this.parkType}`,
          feeDetails: `/v/park/parkFee/feeDetails?pid=${this.pid}&plate=${encodeURIComponent(this.orderInfo.plateNo)}&parkType=${this.parkType}`,
        }
      },
      ...mapGetters(['mid', 'uid', 'lightUid', 'domain', 'platform']),
    },
    methods: {
      setIsShowAd() {
        Promise.all([
          this.$axios({
            url: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
            data: { ConfigKey: 'parkPayResultShowCouponRuleIds', mallID: this.mid,}
          }),
          this.getUserCoupon(),
        ]).then(([configRes, couponRes]) => {
          const configList = configRes.d?.ConfigValue?.split(';')
          const couponList = couponRes.d || []
          this.isShowAd = couponList.some(n => configList?.includes(n.RuleNo))

        })
      },
      getUserCoupon() {
        return this.$axios({
          url: 'a/coupon/API/mycoupon/GetNotAboutToExpireCoupon',
           data:{
             mallID: this.mid,
             MinID: 0,
             PageSize: 999,}
          })
      },

      getAdv() {
        let postData = {
          RefID: 0,
          MallID: this.mid,
          ModuleID: 2, //车场
          SubModuleID: 21, //车场缴费详情
        }
        this.$axios({
          url: 'api/content/Recommend/GetRecommend',
          data: postData
        }).then(res => {
          if (res.d != null) {
            let recommand = res.d
            this.adv.img = this.$common.formatImgUrl(recommand.Photo, 750, 240, 3, 80, '_raw')
            this.adv.url = recommand.ResUrl
          }
        })
      },
      async getOrderDetail() {
        this.loadingMoveShow()

        const res = await this.$axios({
          url: 'api/taikooli/ParkOrder/ParkOrderResult',
          data: {
            mallID: this.mid,
            orderID: this.orderid,
            uuid: this.lightUid,
            parkType: this.parkType,
            orderNo: this.orderNo,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.orderInfo = res.d
          if (res.d.orderStatus === 2) {
            this.status = 1
          } else {
            this.status = -1
          }
        } else {
          this.status = -1
          this.orderInfo = {
            orderStatusStr: '缴费失败',
            failReason: res.e || '',
            plateNo: this.plateNo,
            contractTel: '',
          }
          this.getContractTel()
        }

        this.loadingMoveHide()
      },
      async getContractTel() {
        if (this.pid) {
          const res = await this.$axios({
            url: 'api/taikooli/Park/ParkInfo',
            data: {
              mallID: this.mid,
              parkID: this.pid,
              parkType: this.parkType,
            },
          })
          if (res.m === 1 && res.d) {
            this.orderInfo.contractTel = res.d.contractTel
          }
        } else {
          const res = await this.$axios({
            url: 'api/taikooli/Park/ParkInfoList',
            data: {
              mallID: this.mid,
              parkType: this.parkType,
            },
          })
          if (res.m === 1 && res.d) {
            this.orderInfo.contractTel = res.d[0].contractTel
          }
        }
      },
      async getInvocieSet() {
        const res = await this.$axios({
          url: 'api/taikooli/Invoice/InvoiceSet',
          data: {
            mallID: this.mid,
            uuid: this.lightUid,
            parkType: this.parkType,
          },
        })

        if (res.m === 1) {
          this.isOpenInvoice = true
        }
      },
      async gotoInvoiceCenter() {
        if (this.loading || this.orderid === '') return
        this.loading = true

        const res = await this.$axios({
          url: 'api/taikooli/Invoice/InvoiceApply',
          data: {
            mallID: this.mid,
            orderNos: [this.orderNo],
            parkType: this.parkType,
            returnUrl: util.createWholeUrl(`/Order/List?pid=${this.pid}&parkType=${this.parkType}`),
            uuid: this.lightUid,
          },
        })


        this.loading = false

        if (res.m) {
          if (res.m === 1) {
            if (res?.d?.returnUrl) {
              this.$common.goRoutePage({ url: res.d.returnUrl })
            } else if (res?.d?.InvoiceOrderNo) {
              this.$common.goRoutePage({
                url: `/v/invoicecenter/apply?orderno=${res.d.InvoiceOrderNo}&parkType=${this.parkType}`,
              })
            }
          } else {
            this.$showModal({
              showCancel: false,
              content: res.e || '',
            })
          }
        } else {
          this.$common.showToast('开票失败')
        }
      },
      loadingMoveShow() {
        this.orShow = true
        this.orMove = true
      },
      loadingMoveHide() {
        this.orShow = false
        this.orMove = false
      },
      closePhoneBox() {
        this.isShowPhone = false
      },
      showPhoneBox() {
        this.isShowPhone = true
      },
    },
  }
</script>

<style>
  page {
    min-height: 100vh;
    background-color: #fff;
  }
</style>

<style lang="scss" scoped>
  @import '../assets/css/reset';
  .park-page {
    position: relative;
    min-height: 100vh;
    padding-bottom: 110rpx;
  }
  .animated {
    animation-duration: 2s;
  }
  .phone {
    position: absolute;
    left: 50%;
    transform: translateX(-50%);
    bottom: 0;
    padding: 24rpx 0 48rpx;
    text-align: center;
    .phone-inner {
      display: inline-block;
      vertical-align: middle;
      line-height: 26rpx;
      font-size: 26rpx;
      color: #5970a0;
      .uicon-linetel {
        &::before {
          font-size: 24rpx;
          margin-right: 4px;
        }
      }
    }
  }
  .park-leave-tips {
    display: flex;
    align-items: center;
    min-height: 60rpx;
    padding: 14rpx 32rpx;
    font-size: 28rpx;
    color: #fff;
    background-color: #d3714f;
    .message-icon {
      align-self: flex-start;
      margin-right: 4px;
    }
  }

  .park-result-content {
    position: relative;
    display: flex;
    flex-direction: column;
    align-items: center;
    height: 416rpx;
    image {
      width: 180rpx;
      height: 156rpx;
      margin-top: 64rpx;
    }
    .result_tip {
      margin-top: 32rpx;
      font-size: 32rpx;
      color: #bcd28a;
      text-align: center;
      line-height: 32rpx;
    }
    .price {
      display: flex;
      align-items: baseline;
      margin-top: 32rpx;
      font-size: 64rpx;
      color: $level1-font-color;
      text-align: center;
      line-height: 64rpx;
    }
    .unit {
      position: relative;
      font-size: 24rpx;
      color: $level2-font-color;
      line-height: 24rpx;
    }
  }

  .discount_box {
    position: absolute;
    left: 16rpx;
    top: -26rpx;
    display: flex;
    align-items: center;
    height: 48rpx;
    .triangle {
      width: 0;
      height: 0;
      border-width: 25rpx;
      border-style: solid;
      border-color: transparent rgba(211, 113, 79, 0.08) transparent transparent;
    }
    .discount_wrap {
      display: flex;
      align-items: center;
      min-width: 150rpx;
      height: 48rpx;
      padding: 0 16rpx 0 16rpx;
      font-size: 28rpx;
      color: #d3714f;
      text-align: center;
      white-space: nowrap;
      border: 1px solid transparent;
      border-radius: 0 4rpx 4rpx 0;
      background-color: rgba(211, 113, 79, 0.08);
    }
  }

  .card_box {
    width: 686rpx;
    height: 240rpx;
    margin: 0 auto;
    border-radius: 16rpx;
    .card_title {
      display: flex;
      align-items: center;
      justify-content: space-between;
      height: 80rpx;
      padding: 0 24rpx;
      background-color: rgba(245, 166, 35, 0.08);
      border-radius: 16rpx 16rpx 0px 0px;
      .title {
        font-size: 30rpx;
        color: $theme-color;
        line-height: 28rpx;
      }
      .tit_desc {
        font-size: 20rpx;
        color: $level2-font-color;
        line-height: 20rpx;
      }
      .weixin {
        font-size: 20rpx;
        color: $level2-font-color;
        line-height: 20rpx;
        background: url('https://i1.mallcoo.cn/mc/6277re11-ad2f-4c5c-b325-be1750a0b00f_800x1_3_0_0.png') no-repeat 0 center;
        background-size: 20rpx 20rpx;
        padding-left: 32rpx;
      }
    }
  }

  .card_wrap {
    display: flex;
    align-items: center;
    justify-content: space-between;
    height: 160rpx;
    padding: 0 24rpx;
    border-radius: 0px 0px 16rpx 16rpx;
    .wrap_left {
      display: flex;
      flex-direction: column;
      .title {
        display: flex;
        align-items: center;
        font-size: 28rpx;
        color: $level1-font-color;
        line-height: 50rpx;
        &::before {
          content: '';
          width: 10rpx;
          height: 10rpx;
          margin-right: 16rpx;
          border: 2rpx solid $theme-color;
          border-radius: 50%;
        }
      }
    }
    .bind_btn {
      display: flex;
      align-items: center;
      justify-content: center;
      width: 176rpx;
      height: 64rpx;
      font-size: 28rpx;
      line-height: 28rpx;
      border-radius: 32px;
    }
  }

  .list_item_wrap {
    padding: 0 32rpx;
    margin-top: -20rpx;
    .list_item {
      display: flex;
      align-items: center;
      justify-content: space-between;
      width: 100%;
      height: 120rpx;
      &:not(:last-child) {
        border-bottom: 2rpx solid #fdc82f;
      }
      .title {
        font-size: 32rpx;
        color: $level1-font-color;
        line-height: 32px;
      }
      .right_arrow {
        margin-right: 4rpx;

        &::after {
          width: 16rpx;
          height: 16rpx;
          border-top: solid 4rpx #ddd;
          border-right: solid 4rpx #ddd;
        }
      }
    }
  }

  .bind_plate_num {
    position: relative;
    padding: 4rpx 16rpx;
    font-size: 24rpx;
    color: $theme-color;
    border-radius: 20rpx;
    background-color: #f8f8f8;
    &::before {
      content: '\e610';
      font-family: 'uiconfont';
      font-size: 16rpx;
      color: currentColor;
      margin-right: 4rpx;
    }
  }

  .fail_box {
    padding: 64rpx 32rpx 0;

    image {
      display: block;
      width: 164rpx;
      height: 180rpx;
      margin: 0 auto;
    }

    .title {
      margin-top: 64rpx;
      font-size: 32rpx;
      color: #292825;
      text-align: center;
      line-height: 32rpx;
    }

    .fail_wrap {
      font-size: 28rpx;
      color: $level2-font-color;
      text-align: center;
      line-height: 40rpx;
      margin-top: 32rpx;
    }

    .fail_tip {
      width: 558rpx;
      margin-top: 32rpx;
      padding: 16rpx 32rpx 16rpx 64rpx;
      font-size: 24rpx;
      color: $level2-font-color;
      line-height: 32rpx;
      background: url('data:image/png;base64,iVBORw0KGgoAAAANSUhEUgAAACAAAAAgCAYAAABzenr0AAAAAXNSR0IArs4c6QAAA7ZJREFUWAm9l71rU1EYxvPRJhiXCg62Sdp8tODgYHGw1KU4FlEcHHXu6qIWoWDBUvwLOooOLk4iLoJ0sVRF6mbBJk2bpAERLAiVpE3i74n31tvbe5LcCD1w+r73Pe/zvE/OPR+3gcB/tHw+/1b9PygCwV7Bm5ubA41G46fwoVDoTDqd3u2FK9QLyCp6KB4Bh75fvp4FDA8P/6LYd3XL91u7lX9MAFN7nj7ViS0YDB7EYrEL6vI75YtT3J3yAiyqr7lcrkmf7ZjcZYK4xCluN6TPHeDXvGg2m4+ILwAoZzKZZ84cxkJbW1sT9Xp9gtwhjRHbCYfDqyMjI6vEGs58OO4wvqCYuJ1j8o8JYDXPo/Y0Y/cAHE4ZJJFCoTDDNM7inxMYK9NqCAowVqEvplKpJbA1DYjDynsi7r/Z//4aV2+pVErE4/EyBM1yuZysVquvILpoke7hLzNW0DN+Cn8KG7PGv0Sj0evgi8SC4OOJRKKkMXczCrATreIfIBqkyC52PhKJLCWTyd92jmyxWDxVq9VmyJkjZwBbQcRliXDmuf22AiCKMKUqrl++QeFpCn9zkzifETKGkDfERhGxxrRrrbRehzPP9o9tQ3tAVu9cxSHY7aa4MBKoXGHAjotDcVMzCgAcore2Ina+0y93FlCuMIphH9CNdYLaJuRds5LzbLuHqK+jfJKV/R5/r7+//yykR9658ts1rYn9/f0fFI+xRa+wM1bww9R7DGfGwr7uI6g9GrfJKPwUf137XDHGl/0WF04YtvMy7rTFtQL3GM/34cS02qTOgZtcJlf1yECORbMuH5VDSsQW9NxLE9biaB1Y4mYGbhHPio/b9F1fNpv9hK9+Io1X/NJZyLg4UL6jRGzKCfDj21ibywtrFKCzXQCma0oLygvcLiaMsMqxubzyjQKsi6WC+phOOC9wu5gwwiKiIi5TrlEAwAZ9UUDsnE44E4k7rlxhLOyiuNw59nM3R/Eqv2QcwMkfxSivcaHcwFYQMMrB8pG9fddrTSimMeUoVxgLa7wHNAttZ0AJaj1cx2sq3ukmFHdXApTIa2h9kGB1tg8q5m761fQjHyTuHPdz1wJsIMV9fZLZOJP1LYDvwUuc7RkvQvZ7ni332WvMFPMlgIU2yv5u+0HCt8AYF9GGqaA77ksA0x/lC+k51nMGeP/5dDp9G1t1FzI9+xLgJJGY7e3t1jXOf0b6eO26qJOnJwEqzrWag8j+jihxy2nv+xZhPIqdKj38A4qV7Ti+bs6O/57Z+U77B1ZwF8UH6QY6AAAAAElFTkSuQmCC')
        no-repeat 16rpx 16rpx;
      background-size: 32rpx 32rpx;
      background-color: #f8f8f8;
    }

    .btn_box {
      height: 96rpx;
      margin-top: 64rpx;
      display: flex;
      justify-content: space-between;
      .btn {
        display: flex;
        align-items: center;
        justify-content: center;
        flex: 1;
        border-radius: 48rpx;
        font-size: 36rpx;
        &:nth-child(2) {
          margin-left: 32rpx;
        }
        &.btn_cancel {
          background: rgba(var(--theme-color-rgb), 0.12);
          color: $theme-color;
          margin-right: 20rpx;
        }
        &.btn_main {
          box-shadow: none;
        }
      }
    }
  }

  .paricon {
    display: inline-block;
    margin-right: 5px;
  }

  .wxicon,
  .zfbicon,
  .yhkicon,
  .zsicon,
  .jdicon {
    width: 12px;
    height: 12px;
    vertical-align: middle;
  }
  .wxicon {
    background: url(https://i1.mallcoo.cn/sp_mall/64h3s78e-0a85-4120-aa6a-c798aded3818.png) no-repeat;
    background-size: 100% 100%;
  }
  .zfbicon {
    background: url(https://i1.mallcoo.cn/sp_mall/64hes5e8-b90c-4c8a-a100-22e7f55e5a58.png) no-repeat;
    background-size: 100% 100%;
  }
  .yhkicon {
    width: 16px;
    background: url(https://i1.mallcoo.cn/sp_mall/69h3s0d0-a7df-4b7c-88de-136541a47654.png) no-repeat;
    background-size: 100% 100%;
  }
  .zsicon {
    background: url(https://i1.mallcoo.cn/sp_mall/67h0s305-642a-49c4-9be5-0e39a0021fa2.png) no-repeat;
    background-size: 100% 100%;
  }
  .jdicon {
    background-size: 100% 100%;
  }

  // 车场底部右边背景图
  .park-bottom-right-bg {
    width: 340rpx;
    height: 230rpx;
    background: url(https://i1.mallcoo.cn/sp_mall/6bubc78d-ce5f-4a97-bff2-ed5c89dfb258.png) no-repeat;
    background-size: cover;
    position: fixed;
    right: 0;
    bottom: 0;
    z-index: -1;
  }
  .adv_place {
    width: 100%;
    padding: 0 32rpx;
    overflow: hidden;
    margin-top: 32rpx;
    .adv_img {
      width: 100%;
      height: 220rpx;
      border-radius: 16rpx;
    }
  }
</style>
