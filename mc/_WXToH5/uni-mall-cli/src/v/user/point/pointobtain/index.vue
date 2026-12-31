<template>
  <view>
    <mc-head :title="jifen + '领取'"></mc-head>
    <view :style="wrapStyle">
      <!-- 未开卡 -->
      <view class="posgetinner" v-if="!pointData.IsHasMallCard && (pointData.State == 1 || pointData.State == 2)">
        <view class="posgetcon taC">
          <view class="icon-getpoint disabled"></view>
          <view class="text font14">
            <text>请开通或绑定会员卡\n在{{ pointData.ConsumeConfig.ConsumeDay }}天有效期内领取{{ jifen }}</text>
          </view>
        </view>
        <view class="item" :data-url="pointData.JumpUrl" @tap="gotoPage">
          <view class="box_flex">
            <view class="font16 fc_default">{{ pointData.Type == 1 ? '开通会员卡' : pointData.Type == 2 ? '绑定会员卡' : pointData.Type == 3 ? '开通/绑定会员卡' : '' }}</view>
            <view class="cardnum">查看对应等级{{ jifen }}</view>
          </view>
        </view>
      </view>

      <!-- 领取 -->
      <view class="posgetinner" v-if="pointData.IsHasMallCard && (pointData.State == 1 || pointData.State == 2)">
        <view class="posgetcon taC">
          <view class="icon-getpoint"></view>
          <view class="text font14" v-if="pointData.IsShowPoint">
            <text
              >当前会员卡可领取<text class="fc_default">{{ pointData.Points }}</text
              >{{ jifen }}\n{{ jifen }}请尽快在{{ pointData.ConsumeConfig.ConsumeDay }}天有效期内领取</text
            >
          </view>
        </view>
        <view class="item">
          <view class="box_flex">
            <view class="font16 fc_default">{{ pointData.CardName }}</view>
            <view class="cardnum">卡号：{{ pointData.CardNo }}</view>
          </view>
          <view class="exicon" :data-url="pointData.JumpUrl + '&_type=changecard'" @tap="gotoPage" v-if="pointData.Type == 4">更换<view class="arrow-r"></view></view>
        </view>
      </view>

      <!-- 已被领取 -->
      <view v-if="pointData.State == 5 || pointData.State == 6">
        <view class="posgetinner">
          <view class="posgetcon taC">
            <view class="icon-nogetpoint"></view>
            <view class="text font14">
              <text>该小票消费{{ jifen }}已被领过了哦~\n关注微信，享受更多优惠~</text>
            </view>
          </view>
        </view>
        <view class="posinner noposmar" v-if="pointData.SerialNumber">
          <view class="detail-info">
            <text class="f_color999 left">小票流水号</text>
            <text class="fc_default right">{{ pointData.SerialNumber }}</text>
          </view>
        </view>
      </view>

      <!-- 消费信息 -->
      <view v-if="pointData.State == 1 || pointData.State == 2">
        <view class="sec_tit font14">消费信息</view>
        <view class="posinner">
          <view class="detail-info">
            <text class="f_color999">消费金额</text>
            <text class="fc_default">￥{{ pointData.Money }}</text>
          </view>
          <view class="detail-info">
            <text class="f_color999">消费商户</text>
            <text class="pname">{{ pointData.ShopName }}</text>
          </view>
          <view class="detail-info">
            <text class="f_color999">消费时间</text>
            <text class="pname">{{ pointData.UseTimeStr }}</text>
          </view>
        </view>
      </view>

      <!--立即领取按钮-->
      <view class="fixed_btn" v-if="pointData.IsHasMallCard && (pointData.State == 1 || pointData.State == 2)">
        <view class="s_btn_lg font16" @tap="getBonus">立即领取</view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        pointData: {
          ConsumeConfig: '',
          Type: 0,
          JumpUrl: '',
          IsHasMallCard: false,
          State: 0,
          Points: '',
          IsShowPoint: false,
          CardName: '',
          CardNo: '',
          SerialNumber: '',
          Money: '',
          ShopName: '',
          UseTimeStr: '',
        },
        jifen: '',
        postData: '',
      }
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.options = this.$Route.query
      let postData = {}

      for (var key in this.options) {
        if (key != 'pageUrl') {
          postData[key] = this.options[key]
        }
      }
      this.jifen = this.$store.getters.ext.jifen
      this.postData = postData
      this.consumeVerify()
      this.Sa = {
        ...this.Sa,
        id: this.options.opsdata,
      }
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    methods: {
      async consumeVerify() {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_P}/Consume/Verify`,
          data: this.postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const data = res.d
          const state = data.State
          var fixurl = data.JumpUrl

          if (!this.$common.isNullOrEmpty(fixurl)) {
            if (fixurl.indexOf('callbackUrl') > -1) {
              fixurl = fixurl.replace('callbackUrl', 'redirectUrl')
            }

            var options = {}
            var parametsArr = []

            if (fixurl.indexOf('?') > 0) {
              parametsArr = fixurl.substring(fixurl.indexOf('?') + 1).split('&')

              if (parametsArr.length > 0) {
                for (var i in parametsArr) {
                  options[parametsArr[i].split('=')[0]] = parametsArr[i].split('=')[1]
                }
              }
            }

            options.redirectUrl = decodeURIComponent(options.redirectUrl) + '&opsdata=' + options._ops_data
            fixurl = fixurl.substring(0, fixurl.indexOf('?') + 1) + 'redirectUrl=' + encodeURIComponent(options.redirectUrl)
            data.JumpUrl = fixurl
          }

          if (state == 3 || state == 4 || state == 7 || state == 8 || state == 9 || state == 10) {
            const url = `/v/user/point/pointresult/index?state=${state}&id=${res.d.ID}`
            this.$common.goRoutePage({
              url: url,
            })
          } else {
            this.pointData = data
          }
        }
      },
      async getBonus() {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_P}/Consume/GetBonus`,
          data: {
            MallID: this.$store.getters.mid,
            PprID: this.pointData.ID,
          },
        })
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          uni.hideLoading()
          const state = res.d.State
          const oUrl = `/v/user/point/pointresult/index?state=${state}&id=${res.d.ID}`
          this.$common.goRoutePage({
            url: oUrl,
          })
        } else {
          uni.hideLoading()
          const msg = res.e ? res.e : res.errMsg
          const oUrl = `/v/user/point/pointresult/index?state=-100&id=${res.d.ID}&errMsg=${msg}`
          this.$common.goRoutePage({
            url: oUrl,
          })
        }
      },
    },
  }
</script>
<style>
  page {
    background-color: #fff;
    height: 100vh;
  }
</style>
<style lang="scss" scoped>
  .posinner {
    background-color: #fff;
    padding: 0 32rpx;
    .detail-info {
      padding: 36rpx 0;
      border-bottom: 1px solid $border-gray-color;
      font-size: $h3-font-size;
      display: flex;
      justify-content: space-between;
      .pname {
        @include ellipsis;
        max-width: 70%;
      }
    }
  }

  .posgetinner {
    background-color: #fff;
    .icon-getpoint {
      display: block;
      background-image: url('https://i1.mallcoo.cn/sp_mall/6cy8y71e-54c7-43f4-86dc-edb5002914d1.png');
      width: 300rpx;
      height: 292rpx;
      background-size: 100% auto;
      margin: 0 auto 24rpx;
      &.disabled {
        background-image: url('https://i1.mallcoo.cn/sp_mall/6ay1y110-d554-4c92-b1b3-e4ac2b120a60.png');
      }
    }
    .icon-nogetpoint {
      display: block;
      background: url('https://i1.mallcoo.cn/sp_mall/7du1lf45-0f10-4aec-9eda-0b1d570bd6b3.png');
      width: 217rpx;
      height: 163rpx;
      background-size: 100% auto;
      margin: 0 auto 50rpx;
    }
    .item {
      border: $border-gray-color solid;
      border-width: 1rpx 0 1rpx 0;
      padding: 22rpx 20rpx 22rpx 130rpx;
      position: relative;
      display: flex;
      align-items: center;
      &:before {
        content: '';
        background: url('https://i1.mallcoo.cn/sp_mall/65yay034-6c0e-4c5a-892f-ceba1dd2032d.png');
        background-size: 100% auto;
        display: inline-block;
        width: 68rpx;
        height: 68rpx;
        position: absolute;
        left: 32rpx;
      }
      .exicon {
        font-size: 28rpx;
        color: $level2-font-color;
        margin-right: 10rpx;
        .arrow-r {
          display: inline-block;
          margin-left: 6rpx;
        }
      }
      .cardnum {
        color: $level2-font-color;
        margin-top: 8rpx;
      }
    }
    .posgetcon {
      padding: 60rpx 32rpx 50rpx;
      .text {
        color: $level2-font-color;
        line-height: 40rpx;
      }
    }
  }
  .noposmar {
    padding-top: 60rpx;
    background-color: #fff;
    .detail-info {
      border-top: 1px $border-gray-color solid;
      border-bottom: 0;
      .left {
        white-space: nowrap;
      }
      .right {
        text-align: right;
        width: 70%;
        word-wrap: break-word;
      }
    }
  }

  .fixed_btn {
    position: fixed;
    bottom: 0;
    width: 100%;
    background-color: #fff;
    padding: 16rpx 32rpx 0;
    padding-bottom: calc(16rpx + var(--safe-bottom));
  }
</style>
