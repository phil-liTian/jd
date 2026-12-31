<template>
  <view>
    <!-- views/applysuccess/index.wxml -->
    <mc-head title="申请开票" :backurl="backurl"></mc-head>
    <view :style="scrollBodyHeight">
      <mc-resulttip :isCustomSlot="isCustomSlot" :statusText="statusText"></mc-resulttip>
      <view class="ei-flow">
        <view class="ei-suc-ul">
          <view class="ei-suc-li cur">
            <view class="ei-flow-inner">
              <view class="ei-flow-title">
                <text class="circle-bar"></text>
                提交申请
              </view>
              <view class="ei-record-ul" v-if="invoiceResultText">
                <view class="ei-record-li">{{invoiceResultText}}</view>
              </view>
            </view>
          </view>
          <view class="ei-suc-li">
            <view class="ei-flow-inner">
              <view class="ei-flow-title">
                <text class="circle-bar"></text>
                开票完成
              </view>
              <view class="ei-record-ul">
                <!--  #ifdef  MP-ALIPAY -->
                <view class="ei-record-li">• 添加至支付宝卡包的，可到卡包-票查看</view>
                <!--  #endif  -->
                <!--  #ifdef  MP-WEIXIN -->
                <view class="ei-record-li">• 添加至微信卡包的，可到卡包-我的票券查看</view>
                <!--  #endif  -->
                <view class="ei-record-li">• 邮箱接受的请查阅您的邮箱</view>
                <view class="ei-record-li">• 可在您的发票申请记录中查看</view>
              </view>
            </view>
          </view>
        </view>
      </view>
      <view class="fixb_btn">
        <button hover-class="none" class="btn2" @tap="finishSend">完成</button>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        orderNo: '',
        wxAuthUrl: '',
        statusText: '已提交开票申请',
        isCustomSlot: true,
        hiddenPop: true,
        wxDisabled: true,
        emailDisabled: true,
        emailAddress: '',
        authurl: '',
        appid: '',
        backurl: '',
        inputName: '',
        invoiceResultText: ''
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.options = this.$Route.query
      this.getConfig()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},
    methods: {
      getConfig() {
        this.$axios({
          url: 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
          data: {
            mallID: this.mid,
            ConfigKey: 'invoiceResultText'
          }
        }).then(res => {
          if(res.d) {
            this.invoiceResultText = res.d.ConfigValue
          }
        })
      },
      finishSend() {
        if (!this.$common.isNullOrEmpty(this.options.callbackurl)) {
          this.$common.goRoutePage({
            url: decodeURIComponent(this.options.callbackurl),
          })
        } else {
          uni.navigateBack({
            delta: 2,
          })
        }
      },
    },
  }
</script>
<style lang="scss">
  page {
    background-color: $block-bg-white;
    min-height: 100vh;
  }
</style>
<style lang="scss">
  @import './assets/common';

  page {
    background-color: $block-bg-white;
  }

  $ei-line-color: #edeff7;

  .ei-finish-btn {
    width: 310rpx;
    height: 96rpx;
    color: $white;
    background: $btn-bg;
    border-radius: 44rpx;
    font-size: 36rpx;
    display: flex;
    align-items: center;
    justify-content: center;
  }

  .ei-flow {
    padding: 40rpx $padlr_normal;
    .ei-suc-ul {
      .ei-suc-li {
        position: relative;
        padding-left: 52rpx;
        .ei-flow-title {
          position: relative;
          font-size: $h3-font-size;
          color: $gray-300;
          word-break: break-all;
        }
        .circle-bar {
          position: absolute;
          left: -46rpx;
          top: 50%;
          width: 18rpx;
          height: 18rpx;
          background: #ccc;
          border-radius: 50%;
          transform: translateY(-50%);
          z-index: 2;
        }
        .ei-flow-inner {
          padding: 50rpx 0;
          .ei-record-ul {
            margin-top: 24rpx;
            font-size: $h4-font-size;
            color: $gray-300;
            word-break: break-all;
            .ei-record-li {
              word-break: break-all;
              &:not(:first-child) {
                margin-top: 20rpx;
              }
            }
          }
        }
        &::after {
          content: '';
          position: absolute;
          top: 70rpx;
          left: 14rpx;
          border-left: 2rpx dashed #e9e9e9;
          height: 100%;
          width: 0;
        }
        &:not(:first-child) {
          .ei-flow-inner {
            border-top: 1rpx solid #edeff7;
          }
        }
        &:last-child {
          &:after {
            height: 0;
          }
        }
        &.cur {
          .ei-flow-title {
            color: $theme-color;
          }
          .circle-bar {
            left: -48rpx;
            width: 22rpx;
            height: 22rpx;
            background: $theme-color;
            box-shadow: 0 0 0 4rpx rgba(255, 133, 0, 0.33);
          }
        }
      }
    }
  }
</style>
