<template>
  <view>
    <mc-head title="我的抽奖"></mc-head>
    <scroll-view scroll-y :style="wrapStyle">
      <view v-if="rechargeInfo != null">
        <view class="content-layout">
          <view class="status" v-if="rechargeInfo.RechargeStatus == 0">
            <image src="https://i1.mallcoo.cn/sp_mall/60m40d4d-9b1c-4e43-aee2-e16b9e6f9652.png"></image>
            <view class="normal-text">充值中</view>
          </view>
          <view class="status" v-if="rechargeInfo.RechargeStatus == 1">
            <image src="https://i1.mallcoo.cn/sp_mall/62m109d3-546c-43d9-b99a-45e7439d458c.png"></image>
            <view class="green-text">充值成功</view>
          </view>
          <view class="prize-content">
            <view class="name">{{ rechargeInfo.PrizeName ? rechargeInfo.PrizeName : '--' }}</view>
            <view class="normal-text"><text class="label">中奖时间：</text><text></text>{{ rechargeInfo.WinTime ? rechargeInfo.WinTime : '--' }}</view>
            <view class="normal-text"
              ><text class="label">充值号码：</text><text>{{ rechargeInfo.ReceiverPhone ? rechargeInfo.ReceiverPhone : '--' }}</text></view
            >
            <view class="normal-text" v-if="rechargeInfo.RechargeStatus == 1"
              ><text class="label">充值时间：</text><text>{{ rechargeInfo.RechargeTime ? rechargeInfo.RechargeTime : '--' }}</text></view
            >
          </view>
        </view>
      </view>
    </scroll-view>

  </view>
</template>

<script>
  // views/activity/list/index.js
  import mcHead from '../../../components/mc-head/mc-head'

  export default {
    data() {
      return {
        windowHeight: '',
        uniWinRecordID: '',
        rechargeInfo: {
          RechargeStatus: 0,
          PrizeName: '',
          WinTime: '',
          ReceiverPhone: '',
          RechargeTime: '',
        },
        null: '',
      }
    },

    components: {
      mcHead,
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      options = this.$Route.query
      const that = this //获取页面高度用于scroll分页加载

      uni.getSystemInfo({
        success: function (res) {
          that.windowHeight = res.windowHeight - that.navigationBarHeight
        },
      })
      this.uniWinRecordID = options.WinRecordID
      this.getRechargeInfo()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},
    methods: {
      getRechargeInfo: function () {
        const _this = this
        const data = {
          WinRecordID: _this.$Route.query.WinRecordID,
        }

        this.$axios({
          url: 'api/fun/Lottery/V1/Record/GetRechargeInfo',
          data,
        })
          .then((res) => {
            if (res.d) {
              const resData = res.d
              _this.rechargeInfo = resData
            }
          })
          .catch((res) => {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg || '获取信息失败',
            })
          })
      },
    },
  }
</script>
<style>
  /* views/activity/list/index.wxss */
  page {
    background-color: #f5f5f5;
  }

  .scan-login-body {
    height: 100vh;
  }

  .highcolor {
    color: #ff0e49;
  }

  .graycolor {
    color: #999;
  }

  .smallword {
    font-size: 22rpx;
  }

  .content-layout {
    padding: 0 24rpx;
  }
  .content-layout .status {
    padding: 88rpx 0 48rpx;
    text-align: center;
  }
  .content-layout .status image {
    width: 80rpx;
    height: 80rpx;
  }
  .content-layout .status .normal-text {
    font-size: 32rpx;
    color: #444;
    padding-top: 24rpx;
  }
  .content-layout .status .green-text {
    font-size: 32rpx;
    color: #45bb44;
    padding-top: 24rpx;
  }

  .tips {
    background: #feede9;
    border-radius: 16rpx;
    padding: 20rpx 25rpx;
    font-size: 24rpx;
    color: #f66f4f;
    letter-spacing: 0;
    line-height: 24rpx;
    margin-bottom: 16rpx;
    margin-top: 16rpx;
    line-height: 34rpx;
  }
  .tips .iconmessage {
    display: inline-block;
    line-height: 30rpx;
    font-size: 22rpx;
    margin-right: 7rpx;
  }

  .prize-content {
    background: #ffffff;
    border-radius: 16px;
    padding: 80rpx 72rpx;
  }
  .prize-content .name {
    font-size: 40rpx;
    color: #444444;
    line-height: 40rpx;
  }
  .prize-content .normal-text {
    font-size: 28rpx;
    color: #444;
    line-height: 24rpx;
    margin-top: 35rpx;
  }
  .prize-content .normal-text .label {
    color: #999;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwcmxLanVFJTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLG1DQUFtQztBQUNuQztFQUNFLHlCQUF5QixFQUFFOztBQUU3QjtFQUNFLGFBQWEsRUFBRTs7QUFFakI7RUFDRSxjQUFjLEVBQUU7O0FBRWxCO0VBQ0UsV0FBVyxFQUFFOztBQUVmO0VBQ0UsZ0JBQWdCLEVBQUU7O0FBRXBCO0VBQ0UsZ0JBQWdCLEVBQUU7RUFDbEI7SUFDRSxzQkFBc0I7SUFDdEIsa0JBQWtCLEVBQUU7SUFDcEI7TUFDRSxZQUFZO01BQ1osYUFBYSxFQUFFO0lBQ2pCO01BQ0UsZ0JBQWdCO01BQ2hCLFdBQVc7TUFDWCxrQkFBa0IsRUFBRTtJQUN0QjtNQUNFLGdCQUFnQjtNQUNoQixjQUFjO01BQ2Qsa0JBQWtCLEVBQUU7O0FBRTFCO0VBQ0UsbUJBQW1CO0VBQ25CLG9CQUFvQjtFQUNwQixvQkFBb0I7RUFDcEIsZ0JBQWdCO0VBQ2hCLGNBQWM7RUFDZCxpQkFBaUI7RUFDakIsa0JBQWtCO0VBQ2xCLG9CQUFvQjtFQUNwQixpQkFBaUI7RUFDakIsa0JBQWtCLEVBQUU7RUFDcEI7SUFDRSxxQkFBcUI7SUFDckIsa0JBQWtCO0lBQ2xCLGdCQUFnQjtJQUNoQixrQkFBa0IsRUFBRTs7QUFFeEI7RUFDRSxtQkFBbUI7RUFDbkIsbUJBQW1CO0VBQ25CLG9CQUFvQixFQUFFO0VBQ3RCO0lBQ0UsZ0JBQWdCO0lBQ2hCLGNBQWM7SUFDZCxrQkFBa0IsRUFBRTtFQUN0QjtJQUNFLGdCQUFnQjtJQUNoQixXQUFXO0lBQ1gsa0JBQWtCO0lBQ2xCLGlCQUFpQixFQUFFO0lBQ25CO01BQ0UsV0FBVyxFQUFFIiwiZmlsZSI6InRvLmNzcyIsInNvdXJjZXNDb250ZW50IjpbIi8qIHZpZXdzL2FjdGl2aXR5L2xpc3QvaW5kZXgud3hzcyAqL1xucGFnZSB7XG4gIGJhY2tncm91bmQtY29sb3I6ICNmNWY1ZjU7IH1cblxuLnNjYW4tbG9naW4tYm9keSB7XG4gIGhlaWdodDogMTAwdmg7IH1cblxuLmhpZ2hjb2xvciB7XG4gIGNvbG9yOiAjZmYwZTQ5OyB9XG5cbi5ncmF5Y29sb3Ige1xuICBjb2xvcjogIzk5OTsgfVxuXG4uc21hbGx3b3JkIHtcbiAgZm9udC1zaXplOiAyMnJweDsgfVxuXG4uY29udGVudC1sYXlvdXQge1xuICBwYWRkaW5nOiAwIDI0cnB4OyB9XG4gIC5jb250ZW50LWxheW91dCAuc3RhdHVzIHtcbiAgICBwYWRkaW5nOiA4OHJweCAwIDQ4cnB4O1xuICAgIHRleHQtYWxpZ246IGNlbnRlcjsgfVxuICAgIC5jb250ZW50LWxheW91dCAuc3RhdHVzIGltYWdlIHtcbiAgICAgIHdpZHRoOiA4MHJweDtcbiAgICAgIGhlaWdodDogODBycHg7IH1cbiAgICAuY29udGVudC1sYXlvdXQgLnN0YXR1cyAubm9ybWFsLXRleHQge1xuICAgICAgZm9udC1zaXplOiAzMnJweDtcbiAgICAgIGNvbG9yOiAjNDQ0O1xuICAgICAgcGFkZGluZy10b3A6IDI0cnB4OyB9XG4gICAgLmNvbnRlbnQtbGF5b3V0IC5zdGF0dXMgLmdyZWVuLXRleHQge1xuICAgICAgZm9udC1zaXplOiAzMnJweDtcbiAgICAgIGNvbG9yOiAjNDVCQjQ0O1xuICAgICAgcGFkZGluZy10b3A6IDI0cnB4OyB9XG5cbi50aXBzIHtcbiAgYmFja2dyb3VuZDogI2ZlZWRlOTtcbiAgYm9yZGVyLXJhZGl1czogMTZycHg7XG4gIHBhZGRpbmc6IDIwcnB4IDI1cnB4O1xuICBmb250LXNpemU6IDI0cnB4O1xuICBjb2xvcjogI2Y2NmY0ZjtcbiAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gIGxpbmUtaGVpZ2h0OiAyNHJweDtcbiAgbWFyZ2luLWJvdHRvbTogMTZycHg7XG4gIG1hcmdpbi10b3A6IDE2cnB4O1xuICBsaW5lLWhlaWdodDogMzRycHg7IH1cbiAgLnRpcHMgLmljb25tZXNzYWdlIHtcbiAgICBkaXNwbGF5OiBpbmxpbmUtYmxvY2s7XG4gICAgbGluZS1oZWlnaHQ6IDMwcnB4O1xuICAgIGZvbnQtc2l6ZTogMjJycHg7XG4gICAgbWFyZ2luLXJpZ2h0OiA3cnB4OyB9XG5cbi5wcml6ZS1jb250ZW50IHtcbiAgYmFja2dyb3VuZDogI2ZmZmZmZjtcbiAgYm9yZGVyLXJhZGl1czogMTZweDtcbiAgcGFkZGluZzogODBycHggNzJycHg7IH1cbiAgLnByaXplLWNvbnRlbnQgLm5hbWUge1xuICAgIGZvbnQtc2l6ZTogNDBycHg7XG4gICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgbGluZS1oZWlnaHQ6IDQwcnB4OyB9XG4gIC5wcml6ZS1jb250ZW50IC5ub3JtYWwtdGV4dCB7XG4gICAgZm9udC1zaXplOiAyOHJweDtcbiAgICBjb2xvcjogIzQ0NDtcbiAgICBsaW5lLWhlaWdodDogMjRycHg7XG4gICAgbWFyZ2luLXRvcDogMzVycHg7IH1cbiAgICAucHJpemUtY29udGVudCAubm9ybWFsLXRleHQgLmxhYmVsIHtcbiAgICAgIGNvbG9yOiAjOTk5OyB9XG4iXX0= */
</style>
