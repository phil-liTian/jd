<template>
  <view>
    <mc-head :title="headTitle" :backgroundValue="headBg"></mc-head>
    <view class="page-container" :style="containerStyle">
      <view class="user-tips">
        <view class="card-image">
          <c-mc-image :src="userInfo.CardPhoto"></c-mc-image>
        </view>
        <view class="tips">{{ userInfo.UserName || userInfo.NickName }}：您目前是{{ userInfo.CardTitle }}会员，可享受的权益如下，离场后自动扣减</view>
      </view>
      <view class="rule" :style="ruleStyle">
        <view class="rule-title">
          减免规则
          <view class="rule-detail">
            {{ ruleItem.rule }}
          </view>
        </view>
        <view class="rule-item rule-item-1">
          <view class="rule-item-title">{{ userInfo.CardTitle }}会员减免</view>
          <view class="discount-list">
            <view class="discount-item">
              <image mode="widthFix" class="discount-item-icon" src="https://i1.mallcoo.cn/sp_mall/7850i746-df1f-41c1-98d2-6844f3194815.png"></image>
              减免{{ ruleItem.hours }}小时
            </view>
          </view>
        </view>
        <view class="rule-item-2-title">
          <view class="rule-item-title">停车券抵扣减免</view>
        </view>
        <view class="rule-item" style="flex: 1; overflow: auto">
          <view class="discount-list" v-if="couponList.length">
            <view v-for="(item, index) in couponList" :key="index" class="discount-item">
              <image mode="widthFix" class="discount-item-icon discount-item-icon-2" src="https://i1.mallcoo.cn/sp_mall/7d5ci5ea-0e90-4006-81b5-38382a18b1dc.png"></image>
              {{ item.Name }}
            </view>
          </view>
          <view v-else class="no-coupon-list">暂无可用优惠券</view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        headTitle: '无感支付减免明细',
        headBg: 'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
        ruleList: [],
        couponList: [],
        pageIndex: 1,
        pageSize: 99,
        userInfo: {},
        ruleItem: {
          rule: '',
          hours: '',
        },
        isAll: false,
      }
    },
    computed: {
      ruleStyle() {
        return 'height: calc(100vh - ' + this.navigationBarHeight + 'px - 220rpx)'
      },
      containerStyle() {
        return this.wrapStyle + ';background-position:0 ' + this.navigationBarHeight + 'px'
      },
      ...mapGetters(['mid']),
    },
    onLoad() {
      if (this.$common.isLogin()) {
        Promise.all([this.getUserInfo()]).then(() => {
          this.config()
        })
        this.getCouponList()
      } else {
        this.config()
      }
    },
    onReachBottom() {
      if (!this.isAll) {
        this.pageIndex += 1
        this.getCouponList()
      }
    },
    methods: {
      async config() {
        const res = await this.$axios({
          url: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
          data: {
            ConfigKey: 'QTTGLNoPwdPayDiscountRule',
            mallID: this.mid,
          },
        })

        if (res.m === 1 && res.d) {
          const ruleList = JSON.parse(res.d.ConfigValue || '[]')
          if (this.userInfo.CardLevel) {
            this.ruleItem = ruleList.find((item) => item.cardLevel === this.userInfo.CardLevel) || {}
          }
          this.ruleList = ruleList
        }
      },

      async getCouponList() {
        const res = await this.$axios({
          url: 'a/coupon/API/mycoupon/GetCouponByType',
          data: {
            SearchType: 1,
            CouponTypeList: [5],
            PageSize: this.pageSize,
            PageIndex: this.pageIndex,
            mallID: this.mid,
          },
        })

        if (res.m === 1 && res.d) {
          this.isAll = res.d.length !== this.pageSize || res.d.length === 0
          this.couponList = this.couponList.concat(res.d)
        }
      },

      getUserInfo() {
        return new Promise(async (resolve) => {
          const res = await this.$axios({
            url: 'api/custom/common/GetUserAndMallCard',
            data: {
              mallID: this.mid,
            },
          })

          if (res.m === 1 && res.d) {
            this.userInfo = res.d
            if (this.ruleList.length) {
              this.ruleItem = this.ruleList.find((item) => item.cardLevel === res.d.CardLevel) || {}
            }
          }
          resolve()
        })
      },
    },
  }
</script>

<style lang="scss" scoped>
  .page-container {
    padding-bottom: calc(10rpx + var(--safe-bottom));
    display: flex;
    flex-direction: column;
    height: 100vh;
    background-color: #fff;
    background-image: url('https://i1.mallcoo.cn/sp_mall/7753i1ce-68aa-4fe6-a4d0-3b1961a250c4.png');
    background-repeat: no-repeat;
    background-position: 64rpx 0;
    background-size: 100% auto;
  }
  .user-tips {
    width: 100%;
    height: 220rpx;
    padding: 45rpx 32rpx 0;
    display: flex;
    flex-shrink: 0;
    .tips {
      font-family: PingFangSC-Semibold;
      font-size: 28rpx;
      color: #a2927a;
      letter-spacing: 0;
      line-height: 36rpx;
      font-weight: 600;
      width: 556rpx;
      margin-left: 24rpx;
    }
  }
  .card-image {
    width: 106rpx;
    height: 64rpx;
    border-radius: 8rpx;
    overflow: hidden;
  }

  .rule {
    flex: 1;
    width: 100%;
    padding: 0 32rpx var(--safe-bottom);
    display: flex;
    flex-direction: column;
    &-title {
      font-family: PingFangSC-Semibold;
      font-size: 32rpx;
      color: #292825;
      letter-spacing: 0;
      line-height: 32rpx;
      font-weight: 600;
      margin-bottom: 16rpx;
      display: flex;
      justify-content: space-between;
    }
    &-detail {
      font-family: PingFangSC-Regular;
      font-size: 28rpx;
      color: #666666;
      text-align: left;
      line-height: 36rpx;
      font-weight: 400;
      margin-left: 24rpx;
    }
    &-item {
      background: rgba(240, 231, 224, 0.7);
      border-radius: 0 0 16rpx 16rpx;
      padding-bottom: 50rpx;
      position: relative;
    }
    &-item-1 {
      margin-bottom: 32rpx;
      margin-top: 40rpx;
      padding-bottom: 0;
    }
    .rule-item-2-title {
      background: rgba(240, 231, 224, 0.7);
      border-radius: 16rpx 16rpx 0 0;
    }
    &-item-title {
      width: 100%;
      height: 96rpx;
      line-height: 96rpx;
      padding: 0 32rpx;
      font-family: PingFangSC-Semibold;
      font-size: 32rpx;
      color: #292825;
      letter-spacing: 0;
      font-weight: 600;
      background: url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat left top/100%;
      border-radius: 16rpx;
    }
    .discount-list {
      padding: 24rpx 32rpx;
    }
    .discount-item {
      padding: 0 32rpx;
      margin-bottom: 24rpx;
      height: 128rpx;
      background: #ffffff;
      box-shadow: 0 16rpx 36rpx 0 rgba(217, 152, 106, 0.11);
      border-radius: 16prx;
      display: flex;
      align-items: center;
      font-family: PingFangSC-Medium;
      font-size: 32rpx;
      color: #292825;
      line-height: 32rpx;
      font-weight: 500;
      &:last-child {
        margin-bottom: 0;
      }
    }
    .discount-item-icon {
      width: 36rpx;
      height: 32rpx;
      margin-right: 16rpx;
    }
    .discount-item-icon-2 {
      width: 36rpx;
      height: 28rpx;
      margin-right: 16rpx;
    }
  }
  .no-coupon-list {
    font-size: 36rpx;
    padding-top: calc(50% - 18rpx);
    text-align: center;
  }
</style>
