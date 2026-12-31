<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" :title="title"></mc-head>
    <view class="main" :style="'padding-top:' + navigationBarHeight + 'px;'">
      <view class="part1">
        <view class="top">
          <view class="top-left">
            <image :src="details.pic"></image>
          </view>
          <view class="top-right">
            <view class="top-title">{{ details.activityName }}</view>
            <view class="top-status color1" v-if="details.codeStatus == 1">未使用</view>
            <view class="top-status" v-if="details.codeStatus == 2">已使用</view>
            <view class="top-status color2" v-if="details.codeStatus == 3">已过期</view>
            <view class="top-status color2" v-if="details.codeStatus == 4">已失效</view>
          </view>
        </view>
        <view class="top-line">
          <view class="yuan1 yuan"></view>
          <view class="yuan2 yuan"></view>
        </view>
        <view class="bottom">
          <view class="bottom-image1" v-if="details.codeStatus == 1">
            <image :src="barCodeUrl"></image>
          </view>
          <view class="bottom-image2" v-if="details.codeStatus == 1">
            <image :src="qrCodeUrl"></image>
          </view>
          <view class="bottom-status1">
            <view class="num" v-if="details.codeStatus != 1">{{ code }}</view>
            <view class="num num2" v-if="details.codeStatus == 1">{{ code }}</view>
          </view>
          <view class="date">有效期 {{ details.validTimeStart }} ~ {{ details.validTimeEnd }}</view>
          <view class="date" v-if="details.codeStatus == 3">已于{{ details.validTimeEnd }}过期</view>
          <view class="date" v-if="details.codeStatus == 2">已于{{ details.useTime }}使用</view>
          <view class="date" v-if="details.codeStatus == 4">已于{{ details.validTimeEnd }}失效</view>
        </view>
      </view>
      <view class="part2">
        <view class="part2-title">使用说明</view>
        <view><mc-richtext class="xheditorReset" :text="details.useInstructions"></mc-richtext></view>
      </view>
    </view>
  </view>
</template>

<script>
  import mcHead from '../../../../components/mc-head/mc-head'
  import mcRichtext from '../../../../components/mc-richtext/mc-richtext'

  export default {
    data() {
      return {
        navigationBarHeight: getApp().globalData.statusBarHeight + 44,
        title: '兑换码详情',
        domain: this.$store.state.base.envConfig.domain,
        ruleStatus: false,
        details: {
          desc: '',
          pic: '',
          activityName: '',
          codeStatus: 0,
          code: '',
          validTimeEnd: '',
          validTimeStart: '',
          useTime: '',
          useInstructions: '',
          machineChannel: '',
        },
        isShowModal: false,
        isDis: false,
        machineChannelId: '',
        dis: '0',
        la: '',
        noclick: false,
        list: [],
        currentObj: {
          point: '',
        },
        dis: '',
        currentStatus: 1,
        qrCodeUrl: '',
        barCodeUrl: '',
        id: '',
        type: '',
        code: '',
      }
    },

    components: {
      mcHead,
      mcRichtext,
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.id = options.id
      this.type = options.type
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.pageIndex = 1
      this.list = []
      this.getList()
    },

    onShareAppMessage() {
      return {
        title: this.details.machineChannel.shareTitle,
        imageUrl: this.details.machineChannel.sharePic,
      }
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
    onReachBottom: function () {
      this.pageIndex++
      this.getList()
    },
    methods: {
      changeSelect({
        target: {
          dataset: { index },
        },
      }) {
        this.currentStatus = index
      },

      cancel() {
        //取消积分兑换
      },

      getList() {
        uni.showLoading({
          title: '加载中',
        })
        var that = this
        let postData = {
          id: this.id,
          type: this.type ? this.type : 1,
        }

        this.$axios({
          url: 'api/smartvend/code/detail',
          data: postData,
        })
          .then((res) => {
            if (res.m == 1 && res.d && res.d.data) {
              that.details = res.d.data
              that.getCode(that.details.code) //计算距离是否有两公里
              // that.computedDis(res.d.data.machine)
              //如果码未使用 实时的拉取码的状态
              if (that.details.codeStatus == 1) {
                that.getCodeStatus(that.details.code)
              }
              uni.hideLoading()
            } else {
              uni.hideLoading()
            }
          })
          .catch(() => {
            uni.hideLoading()
          })
      },

      getCode(code) {
        this.qrCodeUrl = this.$store.state.base.envConfig.domain + 'a/home/' + this.$store.state.base.mid + '/service/CreateQrCode?code=' + code + '&w=440&h=440'
        this.barCodeUrl = this.$store.state.base.envConfig.domain + 'a/home/' + this.$store.state.base.mid + '/service/CreateBarCode?code=' + code + '&w=524&h=134'
        this.code = code.replace(/(\d{4})/g, '$1 ').replace(/\s*$/, '')
      },

      //实时查询码的状态
      getCodeStatus(code) {
        let that = this
        clearTimeout(this.timer)
        let postData = {
          code,
        }
        common.invokeAPI(this.domain + 'api/smartvend/code/codeStatus', postData, {
          successCallback(res) {
            if (res.m == 1 && res.d && res.d.data) {
              if (res.d.data.codeStatus != 1) {
                that.setData({
                  popStatus: true,
                })
                that.getList()
                return
              }
              that.timer = setTimeout(that.getCodeStatus, 3000, code)
            }
          },
          errorCallback(res) {},
        })
      },
    },
  }
</script>
<style>
  /* @import "../../../../static/asset/smcfont_v2"; */
  .main .part1 {
    width: 686rpx;
    background: #ffffff;
    margin: 22rpx auto;
    padding: 28rpx 21rpx;
    border-radius: 15rpx;
  }
  .main .part1 .top {
    display: flex;
    align-items: center;
  }
  .main .part1 .top .top-left {
    width: 120rpx;
    height: 120rpx;
    border-radius: 8rpx;
    overflow: hidden;
  }
  .main .part1 .top .top-left image {
    width: 100%;
    height: 100%;
  }
  .main .part1 .top .top-right {
    margin-left: 23rpx;
    display: flex;
    align-items: center;
    flex: 1;
    justify-content: space-between;
  }
  .main .part1 .top .top-right .top-title {
    width: 373rpx;
    height: 84rpx;
    font-family: PingFangSC-Regular;
    font-size: 30rpx;
    color: #444444;
    letter-spacing: 0;
    font-weight: 400;
    line-height: 42rpx;
    display: flex;
    align-items: center;
  }
  .main .part1 .top .top-right .top-status {
    padding: 8rpx 10rpx;
    background: #f5a623;
    border-radius: 8rpx;
    color: #fff;
    font-size: 20rpx;
  }
  .main .part1 .top .top-right .color2 {
    background: #f56c6c;
  }
  .main .part1 .top .top-right .color1 {
    background: #6bc240;
  }
  .main .part1 .top-line {
    width: 632rpx;
    height: 1rpx;
    border: 2rpx dashed #f4f4f4;
    margin: 28rpx auto;
    position: relative;
  }
  .main .part1 .top-line .yuan {
    width: 32rpx;
    height: 32rpx;
    background: #f4f4f4;
    border-radius: 50%;
    position: absolute;
    top: 50%;
    transform: translateY(-50%);
  }
  .main .part1 .top-line .yuan1 {
    left: -45rpx;
  }
  .main .part1 .top-line .yuan2 {
    right: -45rpx;
  }
  .main .part1 .bottom .bottom-status1 .num {
    font-family: PingFangSC-Medium;
    font-size: 40rpx;
    color: #999999;
    text-align: center;
    line-height: 40rpx;
    font-weight: 500;
    text-decoration: line-through;
    margin-bottom: 51rpx;
  }
  .main .part1 .bottom .bottom-status1 .num2 {
    color: #444;
    text-decoration: none;
  }
  .main .part1 .bottom .date {
    font-family: PingFangSC-Regular;
    font-size: 24rpx;
    color: #999999;
    letter-spacing: 0;
    line-height: 28rpx;
    font-weight: 400;
    text-align: center;
    margin-bottom: 17rpx;
  }

  .main .part2 {
    padding: 37rpx 31rpx;
    background: #fff;
    width: 686rpx;
    background: #ffffff;
    border-radius: 16rpx;
    margin: 20rpx auto;
  }
  .main .part2 .part2-title {
    font-size: 32rpx;
    color: #000000;
    letter-spacing: 0;
    line-height: 32rpx;
    font-weight: 400;
    margin-bottom: 20rpx;
  }

  .bottom-image1 {
    width: 660rpx;
    height: 134rpx;
    margin: 54rpx auto 32rpx auto;
  }
  .bottom-image1 image {
    width: 100%;
    height: 100%;
  }

  .bottom-image2 {
    width: 368rpx;
    height: 368rpx;
    margin: 10rpx auto;
  }
  .bottom-image2 image {
    width: 100%;
    height: 100%;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwYTd4VDd3JTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLDZDQUE2QztBQUM3QztFQUNFLGFBQWE7RUFDYixtQkFBbUI7RUFDbkIsa0JBQWtCO0VBQ2xCLG9CQUFvQjtFQUNwQixvQkFBb0IsRUFBRTtFQUN0QjtJQUNFLGFBQWE7SUFDYixtQkFBbUIsRUFBRTtJQUNyQjtNQUNFLGFBQWE7TUFDYixjQUFjO01BQ2QsbUJBQW1CO01BQ25CLGdCQUFnQixFQUFFO01BQ2xCO1FBQ0UsV0FBVztRQUNYLFlBQVksRUFBRTtJQUNsQjtNQUNFLGtCQUFrQjtNQUNsQixhQUFhO01BQ2IsbUJBQW1CO01BQ25CLE9BQU87TUFDUCw4QkFBOEIsRUFBRTtNQUNoQztRQUNFLGFBQWE7UUFDYixhQUFhO1FBQ2IsK0JBQStCO1FBQy9CLGdCQUFnQjtRQUNoQixjQUFjO1FBQ2QsaUJBQWlCO1FBQ2pCLGdCQUFnQjtRQUNoQixrQkFBa0I7UUFDbEIsYUFBYTtRQUNiLG1CQUFtQixFQUFFO01BQ3ZCO1FBQ0UsbUJBQW1CO1FBQ25CLG1CQUFtQjtRQUNuQixtQkFBbUI7UUFDbkIsV0FBVztRQUNYLGdCQUFnQixFQUFFO01BQ3BCO1FBQ0UsbUJBQW1CLEVBQUU7TUFDdkI7UUFDRSxtQkFBbUIsRUFBRTtFQUMzQjtJQUNFLGFBQWE7SUFDYixZQUFZO0lBQ1osMkJBQTJCO0lBQzNCLGtCQUFrQjtJQUNsQixrQkFBa0IsRUFBRTtJQUNwQjtNQUNFLFlBQVk7TUFDWixhQUFhO01BQ2IsbUJBQW1CO01BQ25CLGtCQUFrQjtNQUNsQixrQkFBa0I7TUFDbEIsUUFBUTtNQUNSLDJCQUEyQixFQUFFO0lBQy9CO01BQ0UsWUFBWSxFQUFFO0lBQ2hCO01BQ0UsYUFBYSxFQUFFO0VBQ25CO0lBQ0UsOEJBQThCO0lBQzlCLGdCQUFnQjtJQUNoQixjQUFjO0lBQ2Qsa0JBQWtCO0lBQ2xCLGtCQUFrQjtJQUNsQixnQkFBZ0I7SUFDaEIsNkJBQTZCO0lBQzdCLG9CQUFvQixFQUFFO0VBQ3hCO0lBQ0UsV0FBVztJQUNYLHFCQUFxQixFQUFFO0VBQ3pCO0lBQ0UsK0JBQStCO0lBQy9CLGdCQUFnQjtJQUNoQixjQUFjO0lBQ2QsaUJBQWlCO0lBQ2pCLGtCQUFrQjtJQUNsQixnQkFBZ0I7SUFDaEIsa0JBQWtCO0lBQ2xCLG9CQUFvQixFQUFFOztBQUUxQjtFQUNFLG9CQUFvQjtFQUNwQixnQkFBZ0I7RUFDaEIsYUFBYTtFQUNiLG1CQUFtQjtFQUNuQixvQkFBb0I7RUFDcEIsa0JBQWtCLEVBQUU7RUFDcEI7SUFDRSxnQkFBZ0I7SUFDaEIsY0FBYztJQUNkLGlCQUFpQjtJQUNqQixrQkFBa0I7SUFDbEIsZ0JBQWdCO0lBQ2hCLG9CQUFvQixFQUFFOztBQUUxQjtFQUNFLGFBQWE7RUFDYixjQUFjO0VBQ2QsNkJBQTZCLEVBQUU7RUFDL0I7SUFDRSxXQUFXO0lBQ1gsWUFBWSxFQUFFOztBQUVsQjtFQUNFLGFBQWE7RUFDYixjQUFjO0VBQ2Qsa0JBQWtCLEVBQUU7RUFDcEI7SUFDRSxXQUFXO0lBQ1gsWUFBWSxFQUFFIiwiZmlsZSI6InRvLmNzcyIsInNvdXJjZXNDb250ZW50IjpbIkBpbXBvcnQgXCIuLi8uLi8uLi8uLi9zdGF0aWMvYXNzZXQvc21jZm9udF92MlwiO1xuLm1haW4gLnBhcnQxIHtcbiAgd2lkdGg6IDY4NnJweDtcbiAgYmFja2dyb3VuZDogI0ZGRkZGRjtcbiAgbWFyZ2luOiAyMnJweCBhdXRvO1xuICBwYWRkaW5nOiAyOHJweCAyMXJweDtcbiAgYm9yZGVyLXJhZGl1czogMTVycHg7IH1cbiAgLm1haW4gLnBhcnQxIC50b3Age1xuICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgYWxpZ24taXRlbXM6IGNlbnRlcjsgfVxuICAgIC5tYWluIC5wYXJ0MSAudG9wIC50b3AtbGVmdCB7XG4gICAgICB3aWR0aDogMTIwcnB4O1xuICAgICAgaGVpZ2h0OiAxMjBycHg7XG4gICAgICBib3JkZXItcmFkaXVzOiA4cnB4O1xuICAgICAgb3ZlcmZsb3c6IGhpZGRlbjsgfVxuICAgICAgLm1haW4gLnBhcnQxIC50b3AgLnRvcC1sZWZ0IGltYWdlIHtcbiAgICAgICAgd2lkdGg6IDEwMCU7XG4gICAgICAgIGhlaWdodDogMTAwJTsgfVxuICAgIC5tYWluIC5wYXJ0MSAudG9wIC50b3AtcmlnaHQge1xuICAgICAgbWFyZ2luLWxlZnQ6IDIzcnB4O1xuICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XG4gICAgICBmbGV4OiAxO1xuICAgICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuOyB9XG4gICAgICAubWFpbiAucGFydDEgLnRvcCAudG9wLXJpZ2h0IC50b3AtdGl0bGUge1xuICAgICAgICB3aWR0aDogMzczcnB4O1xuICAgICAgICBoZWlnaHQ6IDg0cnB4O1xuICAgICAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1SZWd1bGFyO1xuICAgICAgICBmb250LXNpemU6IDMwcnB4O1xuICAgICAgICBjb2xvcjogIzQ0NDQ0NDtcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgICAgIGZvbnQtd2VpZ2h0OiA0MDA7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiA0MnJweDtcbiAgICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjsgfVxuICAgICAgLm1haW4gLnBhcnQxIC50b3AgLnRvcC1yaWdodCAudG9wLXN0YXR1cyB7XG4gICAgICAgIHBhZGRpbmc6IDhycHggMTBycHg7XG4gICAgICAgIGJhY2tncm91bmQ6ICNGNUE2MjM7XG4gICAgICAgIGJvcmRlci1yYWRpdXM6IDhycHg7XG4gICAgICAgIGNvbG9yOiAjZmZmO1xuICAgICAgICBmb250LXNpemU6IDIwcnB4OyB9XG4gICAgICAubWFpbiAucGFydDEgLnRvcCAudG9wLXJpZ2h0IC5jb2xvcjIge1xuICAgICAgICBiYWNrZ3JvdW5kOiAjRjU2QzZDOyB9XG4gICAgICAubWFpbiAucGFydDEgLnRvcCAudG9wLXJpZ2h0IC5jb2xvcjEge1xuICAgICAgICBiYWNrZ3JvdW5kOiAjNkJDMjQwOyB9XG4gIC5tYWluIC5wYXJ0MSAudG9wLWxpbmUge1xuICAgIHdpZHRoOiA2MzJycHg7XG4gICAgaGVpZ2h0OiAxcnB4O1xuICAgIGJvcmRlcjogMnJweCBkYXNoZWQgI2Y0ZjRmNDtcbiAgICBtYXJnaW46IDI4cnB4IGF1dG87XG4gICAgcG9zaXRpb246IHJlbGF0aXZlOyB9XG4gICAgLm1haW4gLnBhcnQxIC50b3AtbGluZSAueXVhbiB7XG4gICAgICB3aWR0aDogMzJycHg7XG4gICAgICBoZWlnaHQ6IDMycnB4O1xuICAgICAgYmFja2dyb3VuZDogI2Y0ZjRmNDtcbiAgICAgIGJvcmRlci1yYWRpdXM6IDUwJTtcbiAgICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcbiAgICAgIHRvcDogNTAlO1xuICAgICAgdHJhbnNmb3JtOiB0cmFuc2xhdGVZKC01MCUpOyB9XG4gICAgLm1haW4gLnBhcnQxIC50b3AtbGluZSAueXVhbjEge1xuICAgICAgbGVmdDogLTQ1cnB4OyB9XG4gICAgLm1haW4gLnBhcnQxIC50b3AtbGluZSAueXVhbjIge1xuICAgICAgcmlnaHQ6IC00NXJweDsgfVxuICAubWFpbiAucGFydDEgLmJvdHRvbSAuYm90dG9tLXN0YXR1czEgLm51bSB7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtTWVkaXVtO1xuICAgIGZvbnQtc2l6ZTogNDBycHg7XG4gICAgY29sb3I6ICM5OTk5OTk7XG4gICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgIGxpbmUtaGVpZ2h0OiA0MHJweDtcbiAgICBmb250LXdlaWdodDogNTAwO1xuICAgIHRleHQtZGVjb3JhdGlvbjogbGluZS10aHJvdWdoO1xuICAgIG1hcmdpbi1ib3R0b206IDUxcnB4OyB9XG4gIC5tYWluIC5wYXJ0MSAuYm90dG9tIC5ib3R0b20tc3RhdHVzMSAubnVtMiB7XG4gICAgY29sb3I6ICM0NDQ7XG4gICAgdGV4dC1kZWNvcmF0aW9uOiBub25lOyB9XG4gIC5tYWluIC5wYXJ0MSAuYm90dG9tIC5kYXRlIHtcbiAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1SZWd1bGFyO1xuICAgIGZvbnQtc2l6ZTogMjRycHg7XG4gICAgY29sb3I6ICM5OTk5OTk7XG4gICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgbGluZS1oZWlnaHQ6IDI4cnB4O1xuICAgIGZvbnQtd2VpZ2h0OiA0MDA7XG4gICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgIG1hcmdpbi1ib3R0b206IDE3cnB4OyB9XG5cbi5tYWluIC5wYXJ0MiB7XG4gIHBhZGRpbmc6IDM3cnB4IDMxcnB4O1xuICBiYWNrZ3JvdW5kOiAjZmZmO1xuICB3aWR0aDogNjg2cnB4O1xuICBiYWNrZ3JvdW5kOiAjRkZGRkZGO1xuICBib3JkZXItcmFkaXVzOiAxNnJweDtcbiAgbWFyZ2luOiAyMHJweCBhdXRvOyB9XG4gIC5tYWluIC5wYXJ0MiAucGFydDItdGl0bGUge1xuICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgY29sb3I6ICMwMDAwMDA7XG4gICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgbGluZS1oZWlnaHQ6IDMycnB4O1xuICAgIGZvbnQtd2VpZ2h0OiA0MDA7XG4gICAgbWFyZ2luLWJvdHRvbTogMjBycHg7IH1cblxuLmJvdHRvbS1pbWFnZTEge1xuICB3aWR0aDogNjYwcnB4O1xuICBoZWlnaHQ6IDEzNHJweDtcbiAgbWFyZ2luOiA1NHJweCBhdXRvIDMycnB4IGF1dG87IH1cbiAgLmJvdHRvbS1pbWFnZTEgaW1hZ2Uge1xuICAgIHdpZHRoOiAxMDAlO1xuICAgIGhlaWdodDogMTAwJTsgfVxuXG4uYm90dG9tLWltYWdlMiB7XG4gIHdpZHRoOiAzNjhycHg7XG4gIGhlaWdodDogMzY4cnB4O1xuICBtYXJnaW46IDEwcnB4IGF1dG87IH1cbiAgLmJvdHRvbS1pbWFnZTIgaW1hZ2Uge1xuICAgIHdpZHRoOiAxMDAlO1xuICAgIGhlaWdodDogMTAwJTsgfVxuIl19 */
</style>