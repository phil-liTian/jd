<template>
  <view>
    <mc-head :title="jifen + '明细'"></mc-head>
    <view class="wrap" :style="wrapStyle" v-if="totalBonus">
      <!--提示-->
<!--      <view class="marqueebox" v-if="expiredBounsTips">-->
<!--        <view class="uiconfont uicon-message"></view>-->
<!--        <text>{{ expiredBounsTips }}</text>-->
<!--      </view>-->
      <view class="clear-point-tips">
        <clearPointBar></clearPointBar>
      </view>
      <!--联系客服-->
      <view class="jf-vu">
        <view class="total-count">
          <view class="t0">
            <text class="font16 f_color999">总{{ jifen }}</text>
            <view class="score fc_default font14">
              <text class="score-em">{{ totalBonus }}</text>
              {{ jifen }}
            </view>
          </view>
          <view class="fc_default font16 tel" @tap="openPhoneModal">联系客服</view>
          <mc-phonemodal :isShow="isShowPhoneModal" :phone="phoneNumber" @close="closePhoneModal"></mc-phonemodal>
        </view>

        <!--积分信息列表-->
        <view class="r_title">{{ jifen }}信息</view>
        <view v-for="(item, index) in bonusHistoryList" :key="index" class="jf-list" :data-idx="index">
          <view class="item dis_flex" @tap="gotoPage" :data-url="item.url">
            <view class="box_flex">
              <view class="name ellipsis">{{ item.Desc ? item.Desc : item.BonusType }}</view>
              <view class="time">{{ item.BonusTime }}</view>
            </view>
            <view class="taR">
              <block v-if="item.Bonus >= 0">
                <view class="score f-green">+{{ item.Bonus }}</view>
              </block>
              <block v-else>
                <view class="score f-red">{{ item.Bonus }}</view>
              </block>
              <view class="type ellipsis">{{ item.BonusType }}</view>
            </view>
          </view>
        </view>
        <!-- 加载中，加载完毕，暂无数据 -->
        <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
        <view v-if="hasNoDataText" class="nodata">暂无数据</view>
      </view>
    </view>
  </view>
</template>

<script>
  import clearPointBar from '@/components/c-mc-clearPointBar'
  export default {
    components: { clearPointBar },
    data() {
      return {
        expiredBounsTips: '',
        totalBonus: '',
        phoneNumber: '',
        bonusHistoryList: [],
        pageIndex: 1,
        pageSize: 10,
        over: false,
        loading: false,
        hasLoadingText: false,
        hasNoDataText: false,
        loadText: '',
        jifen: '',
        ID: '',
        isShowPhoneModal: false,
      }
    },

    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {},
    onShow() {
      this.jifen = this.$store.getters.ext.jifen
      this.checkOBC()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      const loading = this.loading

      if (loading) {
        return
      }

      this.getBonusHistoryList()
    },

    methods: {
      //获取所有数据
      async checkOBC() {
        const res = await this.$axios({
          url: `api/user/user/GetMallCard`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.getBonusTips()
          this.getBonusHistoryList()
        } else {
          const redirect = `/v/user/point/list/index`
          const obcUrl = `/v/user/obc/index?redirectUrl=${encodeURIComponent(redirect)}`
          this.$common.goRoutePage({ url: obcUrl })
        }
      },

      //提示
      async getBonusTips() {
        const res = await this.$axios({
          url: `api/user/Bonus/GetUserExpiredBonus`,
          data: {
            MallID: this.$store.getters.mid,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          if (!this.$common.isNullOrEmpty(res) && !this.$common.isNullOrEmpty(res.d) && !this.$common.isNullOrEmpty(res.d.ExpiredBounsTips)) {
            this.expiredBounsTips = res.d.ExpiredBounsTips
          }
        }
      },

      //总积分数和电话及列表
      async getBonusHistoryList() {
        let over = this.over

        if (over) {
          return
        }

        this.loading = true

        let pageIndex = this.pageIndex
        const pageSize = this.pageSize
        const bonusHistoryList = this.bonusHistoryList
        let loadText = this.loadText
        let hasLoadingText = this.hasLoadingText
        let hasNoDataText = this.hasNoDataText
        const res = await this.$axios({
          url: `api/user/Bonus/GetBonusHistoryList`,
          data: {
            MallID: this.$store.getters.mid,
            PageIndex: pageIndex,
            PageSize: pageSize,
          },
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d
          this.phoneNumber = result.TelPhone
          this.totalBonus = result.TotalBonusStr

          if (result.GetBonusHistoryList.length < pageSize) {
            over = true
            loadText = '以上为全部'
            hasLoadingText = true
            this.over = over
            this.loadText = loadText
            this.hasLoadingText = hasLoadingText
            this.hasNoDataText = false

            if (result.GetBonusHistoryList.length === 0) {
              if (pageIndex === 1) {
                hasLoadingText = false
                hasNoDataText = true
                this.hasNoDataText = hasNoDataText
                this.hasLoadingText = hasLoadingText
              }

              return
            }
          }

          pageIndex += 1

          result.GetBonusHistoryList.forEach((item) => {
            const desc = item.Desc ? item.Desc : item.BonusType
            const TotalAmount = this.$common.isNullOrEmpty(item.TotalAmount) ? '' : encodeURIComponent(item.TotalAmount)
            const PromotionAmount = this.$common.isNullOrEmpty(item.PromotionAmount) ? '' : encodeURIComponent(item.PromotionAmount)
            const ConsumeSkuList = this.$common.isNullOrEmpty(item.ConsumeSkuList) ? '' : JSON.stringify(item.ConsumeSkuList)
            const data =
              'BonusType=' +
              encodeURIComponent(item.BonusType) +
              '&BonusTime=' +
              encodeURIComponent(item.BonusTime) +
              '&Bonus=' +
              encodeURIComponent(item.Bonus) +
              '&Desc=' +
              encodeURIComponent(desc) +
              '&Remark1=' +
              encodeURIComponent(item.Remark1) +
              '&Remark2=' +
              encodeURIComponent(item.Remark2) +
              '&Remark3=' +
              encodeURIComponent(item.Remark3) +
              '&Remark4=' +
              encodeURIComponent(item.Remark4) +
              '&MallName=' +
              encodeURIComponent(item.MallName) +
              '&TotalAmount=' +
              TotalAmount +
              '&PromotionAmount=' +
              PromotionAmount +
              '&ConsumeSkuList=' +
              ConsumeSkuList
            item.url = `/v/user/point/detail/index?${data}`
            bonusHistoryList.push(item)
          })

          this.bonusHistoryList = bonusHistoryList
          this.loading = false
          this.pageIndex = pageIndex
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },

      // 打开电话弹窗
      openPhoneModal() {
        this.isShowPhoneModal = true
      },
      // 关闭电话弹窗
      closePhoneModal() {
        this.isShowPhoneModal = false
      },
    },
  }
</script>
<style lang="scss" scoped>
  .f-blue {
    color: $bluetip-color !important;
  }
  .f-red {
    color: $redtip-color !important;
  }
  .f-green {
    color: $common-color !important;
  }
  .jf-vu {
    padding-top: 20rpx;
  }
  .total-count {
    position: relative;
    padding: 44rpx 24rpx;
    border-radius: 16px;
    margin: 0 $padlr_normal;
    background: url(https://res.mallcoo.net/2.0.0/smc_user/images/totalpoint.png) right bottom no-repeat $white;
    background-size: auto 100%;
    .score {
      margin-top: 28rpx;
      .score-em {
        font-size: 64rpx;
        margin-right: 5px;
      }
    }
    .tel {
      position: absolute;
      right: 24rpx;
      top: 44rpx;
    }
  }

  .r_title {
    padding: 24rpx 32rpx;
    font-size: 28rpx;
    color: $level2-font-color;
  }

  .jf-list {
    padding: 0 $padlr_normal;
    .item {
      padding: 22rpx 24rpx;
      position: relative;
      background-color: $block-bg-white;
      margin-bottom: 16rpx;
      border-radius: 16rpx;
      .box_flex {
        margin-right: 20rpx;
        min-width: 0;
      }
      .name {
        font-size: $h4-font-size;
        color: $level1-font-color;
      }
      .time {
        color: $level2-font-color;
        font-size: $h5-font-size;
        margin-top: 14rpx;
      }
      .score {
        font-size: $h2-font-size;
      }
      .type {
        font-size: $h5-font-size;
        color: $level2-font-color;
        margin-top: 2rpx;
      }
      .taR {
        width: 50%;
      }
    }
  }

  //跑马灯
  .marqueebox {
    background: rgba(245, 166, 35, 0.1);
    font-size: $h4-font-size;
    color: $theme-color;
    display: flex;
    align-items: flex-start;
    padding: 24rpx 16rpx;
    line-height: 36rpx;
    .uicon-message {
      margin-right: 16rpx;
      font-size: $h4-font-size;
    }
  }

  .clear-point-tips{
    background: #D3714F;

    ::v-deep.moving-container{
      .moving-bar{
        -webkit-animation: 10s rowupNew linear infinite normal!important;
        animation: 10s rowupNew linear infinite normal!important;
      }
    }
  }

  @keyframes rowupNew {
    0% {
      -webkit-transform: translate3d(750rpx, 0, 0);
      transform: translate3d(750rpx, 0, 0);
    }
    100% {
      -webkit-transform: translate3d(-100%, 0, 0);
      transform: translate3d(-100%, 0, 0);
    }
  }


</style>
