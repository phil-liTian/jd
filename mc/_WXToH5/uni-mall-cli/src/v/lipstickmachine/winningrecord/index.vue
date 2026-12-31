<template>
  <view>
    <mc-head :title="title"></mc-head>

    <view :style="wrapStyle">
      <view class="record-top">
        <view class="record-title">{{ pageInfo.PrizeName }}</view>
        <view class="record-time">中奖时间：{{ pageInfo.JoinTime }}</view>
      </view>

      <view class="record-content" :style="tr ? 'transform: translateX(-800rpx)' : ''">
        <view class="content-title">充值手机号</view>
        <view class="ipt">
          <input @input="top_phone_input" @blur="iptChangeStatus" @focus="iptChangeStatus" maxlength="13" :value="kongge_phone" class="ipt-input" auto-focus type="number" />
          <view @tap.stop="clearValue" class="imgclick" :style="'display: ' + (iptStatus ? 'none' : 'flex')"><image class="img" src="https://i1.mallcoo.cn/sp_mall/67l3v255-7e95-4c96-b022-a34068e22a56.png"></image></view>
        </view>
        <view class="content-text"> 提交后，系统将尽快为您手机号对应的账号充值{{ pageInfo.PrizeName }}请注意查收，如有任何疑问，请联系客服 </view>
        <!-- #ifdef H5 -->
          <view :class="'btn ' + (kongge_phone.length >= 11 ? '' : 'unable')" @tap="submit" v-if="!isback">提交</view>
        <!-- #endif -->
        <!-- #ifndef H5 -->
          <view :class="'btn ' + (kongge_phone.length >= 13 ? '' : 'unable')" @tap="submit" v-if="!isback">提交</view>
        <!-- #endif -->
        <view class="btn unable" v-if="isback">您已兑换完成</view>
      </view>
    </view>
  </view>
</template>

<script>
  import mcHead from '../../../components/mc-head/mc-head'

  export default {
    data() {
      return {
        title: '奖品兑换',
        isShowModal: true,
        kongge_phone: '',
        focusStatus: false,
        isable: false,
        iptStatus: true,
        pageInfo: {
          PrizeName: '',
          JoinTime: '--',
        },
        isback: false,
        jifen: this.$store.state.base.ext.jifen,
        tr: false,
      }
    },

    components: {
      mcHead,
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.pageInfo = this.$Route.query
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
    methods: {
      kongge_string: function (e) {
        var kongge_phone = e.replace(/\s*/g, '')
        var result = []

        for (var i = 0; i < kongge_phone.length; i++) {
          if (i === 3 || i === 7) {
            result.push(' ' + kongge_phone.charAt(i))
          } else {
            result.push(kongge_phone.charAt(i))
          }
        }

        kongge_phone = result.join('')
        this.kongge_phone = kongge_phone
      },

      iptChangeStatus() {
        this.iptStatus = !this.iptStatus
      },

      top_phone_input: function (e) {
        var phone = e.detail.value
        console.log(phone.length)
        // #ifdef H5
        if (phone.length >= 11) {
          this.kongge_phone = phone
          uni.hideKeyboard()
        }
          return
        // #endif
        if (phone.length >= 13) {
          uni.hideKeyboard()
        }

        this.kongge_string(phone)
      },

      phonekG(str) {
        return str.replace(/^(.{3})(.*)(.{4})$/, '$1 $2 $3')
      },

      clearValue() {
        this.kongge_phone = ''
      },

      isMobile(s) {
        return /^1[0-9]{10}$/.test(s)
      },

      _click() {
        this.tr = true
      },

      submit() {
        if (this.loading) return
        var str = this.kongge_phone.replace(/\s*/g, '')

        if (str.length !== 11 || !this.isMobile(Number(str))) {
          return
        }

        var that = this
        uni.showLoading()
        that.loading = true
        const data = {
          WinRecordID: that.pageInfo.WinRecordId,
          UserID: this.$store.getters.uid,
          Phone: str,
          Address: '',
          AddressRemark: '',
        }
        this.$axios({
          url: 'api/fun/Lottery/V1/Record/User/Receive',
          data,
        })
          .then((res) => {
            that.loading = false
            uni.hideLoading()

            if (res.m === 1) {
              uni.showToast({
                icon: 'success',
                title: '兑换成功',
              })

              if (that.pageInfo.from && that.pageInfo.from == 1) {
                this.$common.goRoutePage({
                  url: '/v/lottery/mylottery/index',
                  query: {
                    tabIndex: '2',
                  },
                })
              } else {
                if (that.pageInfo && that.pageInfo.LotteryType == '0') {
                  this.$common.goRoutePage({
                    url: '/v/lipstickmachine/winninglist/index',
                    query: {
                      LotteryType: '',
                    },
                  })
                } else {
                  this.$common.goRoutePage({
                    url: '/v/lipstickmachine/winninglist/index',
                    query: {
                      LotteryType: that.pageInfo.LotteryType,
                    },
                  })
                }
              }

              that.isback = true
            }
          })
          .catch((res) => {
            that.loading = false
            uni.hideLoading()
          })
      },
    },
  }
</script>
<style>
  page {
    background-color: #f4f4f4;
  }

  .record-top {
    margin-top: 64rpx;
  }
  .record-top .record-title {
    font-family: PingFangSC-Semibold;
    font-size: 40rpx;
    color: #444444;
    letter-spacing: 0;
    text-align: center;
    line-height: 40rpx;
  }
  .record-top .record-time {
    font-family: PingFangSC-Regular;
    font-size: 24rpx;
    color: #999999;
    letter-spacing: 0;
    text-align: center;
    line-height: 24rpx;
    margin-top: 16rpx;
  }

  .record-content {
    transition: all 0.2s;
    width: 702rpx;
    height: 481rpx;
    margin-top: 32rpx;
    margin-left: auto;
    margin-right: auto;
    background: #ffffff;
    border-radius: 16rpx;
    padding: 64rpx 40rpx;
  }
  .record-content .content-title {
    font-family: PingFangSC-Regular;
    font-size: 28rpx;
    color: #666666;
    letter-spacing: 0;
    line-height: 28rpx;
  }
  .record-content .content-text {
    font-family: PingFangSC-Regular;
    font-size: 22rpx;
    color: #999999;
    letter-spacing: 0;
    text-align: center;
    line-height: 30rpx;
    margin-top: 48rpx;
  }
  .record-content .ipt {
    margin-top: 24rpx;
    padding-bottom: 8rpx;
    border-bottom: 1rpx solid #eee;
    box-sizing: content-box;
    position: relative;
    padding-right: 80rpx;
  }
  .record-content .ipt .ipt-input {
    font-family: PingFangSC-Semibold;
    font-size: 64rpx;
    color: #444444;
    letter-spacing: 2rpx;
    line-height: 64rpx;
    height: 88rpx;
    font-weight: 500;
    position: relative;
    z-index: 90;
  }
  .record-content .ipt .imgclick {
    width: 80rpx;
    height: 80rpx;
    z-index: 999;
    position: absolute;
    right: 0;
    top: 50%;
    transform: translateY(-50%);
    display: flex;
    align-items: center;
    justify-content: center;
  }
  .record-content .ipt .img {
    width: 24rpx;
    height: 24rpx;
  }
  .record-content .btn {
    background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
    border-radius: 44rpx;
    margin-top: 24rpx;
    height: 88rpx;
    font-family: PingFangSC-Semibold;
    font-size: 32rpx;
    color: #ffffff;
    letter-spacing: 10rpx;
    text-align: center;
    line-height: 88rpx;
  }
  .record-content .btn.unable {
    opacity: 0.4;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwNkJnNm9yJTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLDBDQUEwQztBQUMxQztFQUNFLHlCQUF5QixFQUFFOztBQUU3QjtFQUNFLGlCQUFpQixFQUFFO0VBQ25CO0lBQ0UsZ0NBQWdDO0lBQ2hDLGdCQUFnQjtJQUNoQixjQUFjO0lBQ2QsaUJBQWlCO0lBQ2pCLGtCQUFrQjtJQUNsQixrQkFBa0IsRUFBRTtFQUN0QjtJQUNFLCtCQUErQjtJQUMvQixnQkFBZ0I7SUFDaEIsY0FBYztJQUNkLGlCQUFpQjtJQUNqQixrQkFBa0I7SUFDbEIsa0JBQWtCO0lBQ2xCLGlCQUFpQixFQUFFOztBQUV2QjtFQUNFLG1CQUFtQjtFQUNuQixhQUFhO0VBQ2IsY0FBYztFQUNkLGlCQUFpQjtFQUNqQixpQkFBaUI7RUFDakIsa0JBQWtCO0VBQ2xCLG1CQUFtQjtFQUNuQixvQkFBb0I7RUFDcEIsb0JBQW9CLEVBQUU7RUFDdEI7SUFDRSwrQkFBK0I7SUFDL0IsZ0JBQWdCO0lBQ2hCLGNBQWM7SUFDZCxpQkFBaUI7SUFDakIsa0JBQWtCLEVBQUU7RUFDdEI7SUFDRSwrQkFBK0I7SUFDL0IsZ0JBQWdCO0lBQ2hCLGNBQWM7SUFDZCxpQkFBaUI7SUFDakIsa0JBQWtCO0lBQ2xCLGtCQUFrQjtJQUNsQixpQkFBaUIsRUFBRTtFQUNyQjtJQUNFLGlCQUFpQjtJQUNqQixvQkFBb0I7SUFDcEIsOEJBQThCO0lBQzlCLHVCQUF1QjtJQUN2QixrQkFBa0I7SUFDbEIsb0JBQW9CLEVBQUU7SUFDdEI7TUFDRSxnQ0FBZ0M7TUFDaEMsZ0JBQWdCO01BQ2hCLGNBQWM7TUFDZCxvQkFBb0I7TUFDcEIsa0JBQWtCO01BQ2xCLGFBQWE7TUFDYixnQkFBZ0I7TUFDaEIsa0JBQWtCO01BQ2xCLFdBQVcsRUFBRTtJQUNmO01BQ0UsWUFBWTtNQUNaLGFBQWE7TUFDYixZQUFZO01BQ1osa0JBQWtCO01BQ2xCLFFBQVE7TUFDUixRQUFRO01BQ1IsMkJBQTJCO01BQzNCLGFBQWE7TUFDYixtQkFBbUI7TUFDbkIsdUJBQXVCLEVBQUU7SUFDM0I7TUFDRSxZQUFZO01BQ1osYUFBYSxFQUFFO0VBQ25CO0lBQ0Usa0VBQWtFO0lBQ2xFLG9CQUFvQjtJQUNwQixpQkFBaUI7SUFDakIsYUFBYTtJQUNiLGdDQUFnQztJQUNoQyxnQkFBZ0I7SUFDaEIsY0FBYztJQUNkLHFCQUFxQjtJQUNyQixrQkFBa0I7SUFDbEIsa0JBQWtCLEVBQUU7SUFDcEI7TUFDRSxZQUFZLEVBQUUiLCJmaWxlIjoidG8uY3NzIiwic291cmNlc0NvbnRlbnQiOlsiQGltcG9ydCBcIi4uLy4uLy4uL3N0YXRpYy9hc3NldC9zbWNmb250X3YyXCI7XG5wYWdlIHtcbiAgYmFja2dyb3VuZC1jb2xvcjogI2Y0ZjRmNDsgfVxuXG4ucmVjb3JkLXRvcCB7XG4gIG1hcmdpbi10b3A6IDY0cnB4OyB9XG4gIC5yZWNvcmQtdG9wIC5yZWNvcmQtdGl0bGUge1xuICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVNlbWlib2xkO1xuICAgIGZvbnQtc2l6ZTogNDBycHg7XG4gICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgIGxpbmUtaGVpZ2h0OiA0MHJweDsgfVxuICAucmVjb3JkLXRvcCAucmVjb3JkLXRpbWUge1xuICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVJlZ3VsYXI7XG4gICAgZm9udC1zaXplOiAyNHJweDtcbiAgICBjb2xvcjogIzk5OTk5OTtcbiAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICB0ZXh0LWFsaWduOiBjZW50ZXI7XG4gICAgbGluZS1oZWlnaHQ6IDI0cnB4O1xuICAgIG1hcmdpbi10b3A6IDE2cnB4OyB9XG5cbi5yZWNvcmQtY29udGVudCB7XG4gIHRyYW5zaXRpb246IGFsbCAuMnM7XG4gIHdpZHRoOiA3MDJycHg7XG4gIGhlaWdodDogNDgxcnB4O1xuICBtYXJnaW4tdG9wOiAzMnJweDtcbiAgbWFyZ2luLWxlZnQ6IGF1dG87XG4gIG1hcmdpbi1yaWdodDogYXV0bztcbiAgYmFja2dyb3VuZDogI0ZGRkZGRjtcbiAgYm9yZGVyLXJhZGl1czogMTZycHg7XG4gIHBhZGRpbmc6IDY0cnB4IDQwcnB4OyB9XG4gIC5yZWNvcmQtY29udGVudCAuY29udGVudC10aXRsZSB7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICBmb250LXNpemU6IDI4cnB4O1xuICAgIGNvbG9yOiAjNjY2NjY2O1xuICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgIGxpbmUtaGVpZ2h0OiAyOHJweDsgfVxuICAucmVjb3JkLWNvbnRlbnQgLmNvbnRlbnQtdGV4dCB7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICBmb250LXNpemU6IDIycnB4O1xuICAgIGNvbG9yOiAjOTk5OTk5O1xuICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgICBsaW5lLWhlaWdodDogMzBycHg7XG4gICAgbWFyZ2luLXRvcDogNDhycHg7IH1cbiAgLnJlY29yZC1jb250ZW50IC5pcHQge1xuICAgIG1hcmdpbi10b3A6IDI0cnB4O1xuICAgIHBhZGRpbmctYm90dG9tOiA4cnB4O1xuICAgIGJvcmRlci1ib3R0b206IDFycHggc29saWQgI2VlZTtcbiAgICBib3gtc2l6aW5nOiBjb250ZW50LWJveDtcbiAgICBwb3NpdGlvbjogcmVsYXRpdmU7XG4gICAgcGFkZGluZy1yaWdodDogODBycHg7IH1cbiAgICAucmVjb3JkLWNvbnRlbnQgLmlwdCAuaXB0LWlucHV0IHtcbiAgICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVNlbWlib2xkO1xuICAgICAgZm9udC1zaXplOiA2NHJweDtcbiAgICAgIGNvbG9yOiAjNDQ0NDQ0O1xuICAgICAgbGV0dGVyLXNwYWNpbmc6IDJycHg7XG4gICAgICBsaW5lLWhlaWdodDogNjRycHg7XG4gICAgICBoZWlnaHQ6IDY4cnB4O1xuICAgICAgZm9udC13ZWlnaHQ6IDUwMDtcbiAgICAgIHBvc2l0aW9uOiByZWxhdGl2ZTtcbiAgICAgIHotaW5kZXg6IDkwOyB9XG4gICAgLnJlY29yZC1jb250ZW50IC5pcHQgLmltZ2NsaWNrIHtcbiAgICAgIHdpZHRoOiA4MHJweDtcbiAgICAgIGhlaWdodDogODBycHg7XG4gICAgICB6LWluZGV4OiA5OTk7XG4gICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gICAgICByaWdodDogMDtcbiAgICAgIHRvcDogNTAlO1xuICAgICAgdHJhbnNmb3JtOiB0cmFuc2xhdGVZKC01MCUpO1xuICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XG4gICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjsgfVxuICAgIC5yZWNvcmQtY29udGVudCAuaXB0IC5pbWcge1xuICAgICAgd2lkdGg6IDI0cnB4O1xuICAgICAgaGVpZ2h0OiAyNHJweDsgfVxuICAucmVjb3JkLWNvbnRlbnQgLmJ0biB7XG4gICAgYmFja2dyb3VuZC1pbWFnZTogbGluZWFyLWdyYWRpZW50KDkwZGVnLCAjRjVBNjIzIDAlLCAjRkY3MjJCIDEwMCUpO1xuICAgIGJvcmRlci1yYWRpdXM6IDQ0cnB4O1xuICAgIG1hcmdpbi10b3A6IDI0cnB4O1xuICAgIGhlaWdodDogODhycHg7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtU2VtaWJvbGQ7XG4gICAgZm9udC1zaXplOiAzMnJweDtcbiAgICBjb2xvcjogI0ZGRkZGRjtcbiAgICBsZXR0ZXItc3BhY2luZzogMTBycHg7XG4gICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgIGxpbmUtaGVpZ2h0OiA4OHJweDsgfVxuICAgIC5yZWNvcmQtY29udGVudCAuYnRuLnVuYWJsZSB7XG4gICAgICBvcGFjaXR5OiAwLjQ7IH1cbiJdfQ== */
</style>
