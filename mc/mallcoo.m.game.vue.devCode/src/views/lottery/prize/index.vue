<template>
  <view>
    <mc-head backdelta="1" homeurl="123123" title="奖品信息"></mc-head>
    <view :style="wrapStyle">
      <view class="confirm-head" v-if="addrId > 0" @tap="gotoPage" :data-url="chooseAddressUrl">
        <!--有数据时-->
        <view>
          <view class="user dis_flex">
            <view class="name">{{ userAddressBox.UserName }}</view>
            <text>{{ userAddressBox.Mobile }}</text>
          </view>
          <view class="address">
            <text>收货地址：{{ userAddressBox.Province }}{{ userAddressBox.City }}{{ userAddressBox.District }}{{ userAddressBox.Address }}</text>
            <view class="righticon"></view>
          </view>
        </view>
        <view class="headborder dis_flex">
          <view v-for="(item, index) in headborder" :key="index" class="item"></view>
        </view>
      </view>
      <!-- <view class="confirm-head" bindtap='gotoPage' data-url='{{chooseAddressUrl}}'> -->
      <!-- <view class="confirm-head" v-if="addrId <= 0" @tap="gotoPage" :data-url="chooseAddressUrl"> -->
      <view class="confirm-head" v-if="addrId <= 0" @tap="addAdress">
        <!--没数据时-->
        <view class="waitinput">
          <view class="box_flex"> <image src="https://i1.mallcoo.cn/sp_mall/6ci0x9b7-57b2-4f92-8cc7-06299620d180.png"></image>请先完善地址资料 </view>
          <view class="arrow-r"></view>
        </view>
        <view class="headborder dis_flex">
          <view v-for="(item, index) in headborder" :key="index" class="item"></view>
        </view>
      </view>
      <view class="prize-info">
        <view class="pic">
          <image :src="prizeDetail.Photos || prizeDetail.Photos[0]"></image>
        </view>
        <view class="desc">
          <view class="name">{{ prizeDetail.Name }}</view>
          <view class="price">{{ prizeDetail.Price }}元</view>
        </view>
      </view>
      <view class="confirm" v-if="addrId > 0" @tap="receive">
        <view class="confirm-btn">确认</view>
      </view>
    </view>
  </view>
</template>

<script>
  import mcHead from '../../../components/mc-head/mc-head'

  export default {
    data() {
      return {
        windowHeight: '',
        prizeDetail: {
          Photos: '',
          Name: '',
          Price: '',
        },
        uniPrizeID: '',
        uniWinRecordID: '',
        APIDomain: this.$store.state.base.envConfig.domain + 'api/fun/',
        //api域名
        WebDomain: this.$store.state.base.envConfig.domain + 'a/fun/',
        //web域名
        pageUrl: '/v/index/index',
        addrId: 0,
        chooseAddressUrl: '',
        userAddressBox: {
          UserName: '',
          Mobile: '',
          Address: '',
          District: '',
          City: '',
          Province: '',
        },
        headborder: [],
        uniFortuneID: '',
        tabIndex: 0,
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
      const headborderList = Array.prototype.map.call([...Array(22)], (_, i) => {
        return i
      })
      this.uniFortuneID = options.FortuneID
      this.uniWinRecordID = options.WinRecordID
      this.uniPrizeID = options.PrizeID
      this.headborder = headborderList
      this.getPrizeDetail()
      this.getAddressUrlData()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},
    methods: {
      /**
       * 获取详情页信息
       */
      getPrizeDetail: function () {
        const postData = {
          PrizeID: this.uniPrizeID,
        }

        const _this = this

        this.$axios({
          url: 'api/fun/Lottery/V1/Prize/GetPrizeDetail',
          data: postData,
        })
          .then((res) => {
            if (res.d) {
              const resData = res.d // let Photos = resData.Photos;

              if (resData.Photos != null) {
                for (const j in resData.Photos) {
                  resData.Photos[j] = this.$common.formatImgUrl(resData.Photos[j], 160, 160, 0, 100, '_raw')
                }
              } else {
                resData.Photos = this.$common.formatImgUrl(resData.Photos, 160, 160, 0, 100, '_raw')
              }

              _this.prizeDetail = resData
            }
          })
          .catch((res) => {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          })
      },

      getAddressUrlData() {
        this.addAdress(0)
      },
      //根据地质id获取用户相关消息
      getdata: function () {
        uni.showLoading({
          title: '',
        })
      },
      receive: function () {
        const postData = {
          WinRecordID: this.uniWinRecordID,
          UserID: this.$common.getUid(),
          Receiver: this.userAddressBox.UserName,
          Phone: this.userAddressBox.Mobile,
          Address: this.userAddressBox.Province + this.userAddressBox.City + this.userAddressBox.District + this.userAddressBox.Address,
          AddressRemark: '',
        }

        this.$axios({
          url: 'api/fun/Lottery/V1/Record/User/Receive',
          data: postData,
        })
          .then((res) => {
            if (res.m == 1) {
              uni.showToast({
                icon: 'none',
                duration: 2000,
                title: '领取成功',
                success: function (res) {
                  if (getCurrentPages().length > 1) {
                    const pages = getCurrentPages()[getCurrentPages().length - 2]
                    pages.tabIndex = 2
                  }

                  uni.navigateBack({
                    delta: 1,
                  })
                },
              })
            }
          })
          .catch((res) => {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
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

  .confirm-head {
    background: #fff;
    margin: 20rpx 24rpx;
    padding: 20rpx 20rpx 0;
    border-radius: 16rpx;
  }
  .confirm-head .waitinput {
    font-size: 32rpx;
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding-top: 15rpx;
    line-height: 44rpx;
  }
  .confirm-head .waitinput image {
    width: 44rpx;
    height: 44rpx;
    margin-right: 16rpx;
  }
  .confirm-head .waitinput .arrow-r {
    width: 16rpx;
    height: 16rpx;
    float: right;
  }
  .confirm-head .user {
    color: #000;
    font-size: 32rpx;
    line-height: 50rpx;
    margin-bottom: 6rpx;
    font-weight: bold;
  }
  .confirm-head .user .name {
    min-width: 120rpx;
  }
  .confirm-head .user text {
    margin-left: 20rpx;
  }
  .confirm-head .address {
    color: #666;
    font-size: 28rpx;
    line-height: 36rpx;
    display: flex;
  }
  .confirm-head .address text {
    flex: 1;
  }
  .confirm-head .address .righticon {
    position: relative;
    margin-right: 20rpx;
    margin-top: 6rpx;
  }
  .confirm-head .address .righticon::before {
    content: '';
    display: block;
    width: 16rpx;
    height: 16rpx;
    border-top: 2rpx solid #999;
    border-right: 2rpx solid #999;
    transform: rotate(45deg);
  }
  .confirm-head .headborder {
    width: 682rpx;
    margin-left: -10rpx;
    margin-top: 26rpx;
  }
  .confirm-head .headborder .item {
    width: 20rpx;
    height: 6rpx;
    background: #ffb5b5;
    transform: skewX(-45deg);
    margin-right: 15rpx;
  }
  .confirm-head .headborder .item:nth-of-type(odd) {
    background: #97cdff;
  }
  .confirm-head .headborder .item:last-of-type {
    margin-right: 0;
  }

  .prize-info {
    display: flex;
    align-items: center;
    background: #fff;
    margin: 20rpx 24rpx;
    padding: 20rpx;
    border-radius: 16rpx;
  }
  .prize-info .pic {
    margin-right: 20rpx;
  }
  .prize-info .pic image {
    width: 160rpx;
    height: 160rpx;
    border-radius: 8rpx;
  }
  .prize-info .desc .name {
    font-size: 32rpx;
    margin-bottom: 20rpx;
  }
  .prize-info .desc .price {
    color: #f5a623;
    font-size: 28rpx;
  }

  .confirm {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 100%;
    padding: 16rpx 38rpx;
    background-color: #fff;
  }
  .confirm .confirm-btn {
    width: 674rpx;
    height: 80rpx;
    line-height: 80rpx;
    text-align: center;
    background-image: linear-gradient(132deg, #f5a623 0%, #ff722b 100%);
    color: #fff;
    border-radius: 44rpx;
    font-size: 32rpx;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwM1IxV3F2JTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLG1DQUFtQztBQUNuQztFQUNFLHlCQUF5QixFQUFFOztBQUU3QjtFQUNFLGFBQWEsRUFBRTs7QUFFakI7RUFDRSxjQUFjLEVBQUU7O0FBRWxCO0VBQ0UsV0FBVyxFQUFFOztBQUVmO0VBQ0UsZ0JBQWdCLEVBQUU7O0FBRXBCO0VBQ0UsZ0JBQWdCLEVBQUU7O0FBRXBCO0VBQ0UsZ0JBQWdCO0VBQ2hCLG1CQUFtQjtFQUNuQixzQkFBc0I7RUFDdEIsb0JBQW9CLEVBQUU7RUFDdEI7SUFDRSxnQkFBZ0I7SUFDaEIsYUFBYTtJQUNiLG1CQUFtQjtJQUNuQiw4QkFBOEI7SUFDOUIsa0JBQWtCO0lBQ2xCLGtCQUFrQixFQUFFO0lBQ3BCO01BQ0UsWUFBWTtNQUNaLGFBQWE7TUFDYixtQkFBbUIsRUFBRTtJQUN2QjtNQUNFLFlBQVk7TUFDWixhQUFhO01BQ2IsWUFBWSxFQUFFO0VBQ2xCO0lBQ0UsV0FBVztJQUNYLGdCQUFnQjtJQUNoQixrQkFBa0I7SUFDbEIsbUJBQW1CO0lBQ25CLGlCQUFpQixFQUFFO0lBQ25CO01BQ0UsaUJBQWlCLEVBQUU7SUFDckI7TUFDRSxrQkFBa0IsRUFBRTtFQUN4QjtJQUNFLFdBQVc7SUFDWCxnQkFBZ0I7SUFDaEIsa0JBQWtCO0lBQ2xCLGFBQWEsRUFBRTtJQUNmO01BQ0UsT0FBTyxFQUFFO0lBQ1g7TUFDRSxrQkFBa0I7TUFDbEIsbUJBQW1CO01BQ25CLGdCQUFnQixFQUFFO01BQ2xCO1FBQ0UsV0FBVztRQUNYLGNBQWM7UUFDZCxZQUFZO1FBQ1osYUFBYTtRQUNiLDJCQUEyQjtRQUMzQiw2QkFBNkI7UUFDN0Isd0JBQXdCLEVBQUU7RUFDaEM7SUFDRSxhQUFhO0lBQ2IsbUJBQW1CO0lBQ25CLGlCQUFpQixFQUFFO0lBQ25CO01BQ0UsWUFBWTtNQUNaLFlBQVk7TUFDWixtQkFBbUI7TUFDbkIsd0JBQXdCO01BQ3hCLG1CQUFtQixFQUFFO01BQ3JCO1FBQ0UsbUJBQW1CLEVBQUU7TUFDdkI7UUFDRSxlQUFlLEVBQUU7O0FBRXpCO0VBQ0UsYUFBYTtFQUNiLG1CQUFtQjtFQUNuQixnQkFBZ0I7RUFDaEIsbUJBQW1CO0VBQ25CLGNBQWM7RUFDZCxvQkFBb0IsRUFBRTtFQUN0QjtJQUNFLG1CQUFtQixFQUFFO0lBQ3JCO01BQ0UsYUFBYTtNQUNiLGNBQWM7TUFDZCxtQkFBbUIsRUFBRTtFQUN6QjtJQUNFLGdCQUFnQjtJQUNoQixvQkFBb0IsRUFBRTtFQUN4QjtJQUNFLGNBQWM7SUFDZCxnQkFBZ0IsRUFBRTs7QUFFdEI7RUFDRSxlQUFlO0VBQ2YsU0FBUztFQUNULE9BQU87RUFDUCxXQUFXO0VBQ1gsb0JBQW9CO0VBQ3BCLHNCQUFzQixFQUFFO0VBQ3hCO0lBQ0UsYUFBYTtJQUNiLGFBQWE7SUFDYixrQkFBa0I7SUFDbEIsa0JBQWtCO0lBQ2xCLG1FQUFtRTtJQUNuRSxXQUFXO0lBQ1gsb0JBQW9CO0lBQ3BCLGdCQUFnQixFQUFFIiwiZmlsZSI6InRvLmNzcyIsInNvdXJjZXNDb250ZW50IjpbIi8qIHZpZXdzL2FjdGl2aXR5L2xpc3QvaW5kZXgud3hzcyAqL1xucGFnZSB7XG4gIGJhY2tncm91bmQtY29sb3I6ICNmNWY1ZjU7IH1cblxuLnNjYW4tbG9naW4tYm9keSB7XG4gIGhlaWdodDogMTAwdmg7IH1cblxuLmhpZ2hjb2xvciB7XG4gIGNvbG9yOiAjZmYwZTQ5OyB9XG5cbi5ncmF5Y29sb3Ige1xuICBjb2xvcjogIzk5OTsgfVxuXG4uc21hbGx3b3JkIHtcbiAgZm9udC1zaXplOiAyMnJweDsgfVxuXG4uY29udGVudC1sYXlvdXQge1xuICBwYWRkaW5nOiAwIDI0cnB4OyB9XG5cbi5jb25maXJtLWhlYWQge1xuICBiYWNrZ3JvdW5kOiAjZmZmO1xuICBtYXJnaW46IDIwcnB4IDI0cnB4O1xuICBwYWRkaW5nOiAyMHJweCAyMHJweCAwO1xuICBib3JkZXItcmFkaXVzOiAxNnJweDsgfVxuICAuY29uZmlybS1oZWFkIC53YWl0aW5wdXQge1xuICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBhbGlnbi1pdGVtczogY2VudGVyO1xuICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcbiAgICBwYWRkaW5nLXRvcDogMTVycHg7XG4gICAgbGluZS1oZWlnaHQ6IDQ0cnB4OyB9XG4gICAgLmNvbmZpcm0taGVhZCAud2FpdGlucHV0IGltYWdlIHtcbiAgICAgIHdpZHRoOiA0NHJweDtcbiAgICAgIGhlaWdodDogNDRycHg7XG4gICAgICBtYXJnaW4tcmlnaHQ6IDE2cnB4OyB9XG4gICAgLmNvbmZpcm0taGVhZCAud2FpdGlucHV0IC5hcnJvdy1yIHtcbiAgICAgIHdpZHRoOiAxNnJweDtcbiAgICAgIGhlaWdodDogMTZycHg7XG4gICAgICBmbG9hdDogcmlnaHQ7IH1cbiAgLmNvbmZpcm0taGVhZCAudXNlciB7XG4gICAgY29sb3I6ICMwMDA7XG4gICAgZm9udC1zaXplOiAzMnJweDtcbiAgICBsaW5lLWhlaWdodDogNTBycHg7XG4gICAgbWFyZ2luLWJvdHRvbTogNnJweDtcbiAgICBmb250LXdlaWdodDogYm9sZDsgfVxuICAgIC5jb25maXJtLWhlYWQgLnVzZXIgLm5hbWUge1xuICAgICAgbWluLXdpZHRoOiAxMjBycHg7IH1cbiAgICAuY29uZmlybS1oZWFkIC51c2VyIHRleHQge1xuICAgICAgbWFyZ2luLWxlZnQ6IDIwcnB4OyB9XG4gIC5jb25maXJtLWhlYWQgLmFkZHJlc3Mge1xuICAgIGNvbG9yOiAjNjY2O1xuICAgIGZvbnQtc2l6ZTogMjhycHg7XG4gICAgbGluZS1oZWlnaHQ6IDM2cnB4O1xuICAgIGRpc3BsYXk6IGZsZXg7IH1cbiAgICAuY29uZmlybS1oZWFkIC5hZGRyZXNzIHRleHQge1xuICAgICAgZmxleDogMTsgfVxuICAgIC5jb25maXJtLWhlYWQgLmFkZHJlc3MgLnJpZ2h0aWNvbiB7XG4gICAgICBwb3NpdGlvbjogcmVsYXRpdmU7XG4gICAgICBtYXJnaW4tcmlnaHQ6IDIwcnB4O1xuICAgICAgbWFyZ2luLXRvcDogNnJweDsgfVxuICAgICAgLmNvbmZpcm0taGVhZCAuYWRkcmVzcyAucmlnaHRpY29uOjpiZWZvcmUge1xuICAgICAgICBjb250ZW50OiAnJztcbiAgICAgICAgZGlzcGxheTogYmxvY2s7XG4gICAgICAgIHdpZHRoOiAxNnJweDtcbiAgICAgICAgaGVpZ2h0OiAxNnJweDtcbiAgICAgICAgYm9yZGVyLXRvcDogMnJweCBzb2xpZCAjOTk5O1xuICAgICAgICBib3JkZXItcmlnaHQ6IDJycHggc29saWQgIzk5OTtcbiAgICAgICAgdHJhbnNmb3JtOiByb3RhdGUoNDVkZWcpOyB9XG4gIC5jb25maXJtLWhlYWQgLmhlYWRib3JkZXIge1xuICAgIHdpZHRoOiA2ODJycHg7XG4gICAgbWFyZ2luLWxlZnQ6IC0xMHJweDtcbiAgICBtYXJnaW4tdG9wOiAyNnJweDsgfVxuICAgIC5jb25maXJtLWhlYWQgLmhlYWRib3JkZXIgLml0ZW0ge1xuICAgICAgd2lkdGg6IDIwcnB4O1xuICAgICAgaGVpZ2h0OiA2cnB4O1xuICAgICAgYmFja2dyb3VuZDogI2ZmYjViNTtcbiAgICAgIHRyYW5zZm9ybTogc2tld1goLTQ1ZGVnKTtcbiAgICAgIG1hcmdpbi1yaWdodDogMTVycHg7IH1cbiAgICAgIC5jb25maXJtLWhlYWQgLmhlYWRib3JkZXIgLml0ZW06bnRoLW9mLXR5cGUob2RkKSB7XG4gICAgICAgIGJhY2tncm91bmQ6ICM5N2NkZmY7IH1cbiAgICAgIC5jb25maXJtLWhlYWQgLmhlYWRib3JkZXIgLml0ZW06bGFzdC1vZi10eXBlIHtcbiAgICAgICAgbWFyZ2luLXJpZ2h0OiAwOyB9XG5cbi5wcml6ZS1pbmZvIHtcbiAgZGlzcGxheTogZmxleDtcbiAgYWxpZ24taXRlbXM6IGNlbnRlcjtcbiAgYmFja2dyb3VuZDogI2ZmZjtcbiAgbWFyZ2luOiAyMHJweCAyNHJweDtcbiAgcGFkZGluZzogMjBycHg7XG4gIGJvcmRlci1yYWRpdXM6IDE2cnB4OyB9XG4gIC5wcml6ZS1pbmZvIC5waWMge1xuICAgIG1hcmdpbi1yaWdodDogMjBycHg7IH1cbiAgICAucHJpemUtaW5mbyAucGljIGltYWdlIHtcbiAgICAgIHdpZHRoOiAxNjBycHg7XG4gICAgICBoZWlnaHQ6IDE2MHJweDtcbiAgICAgIGJvcmRlci1yYWRpdXM6IDhycHg7IH1cbiAgLnByaXplLWluZm8gLmRlc2MgLm5hbWUge1xuICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgbWFyZ2luLWJvdHRvbTogMjBycHg7IH1cbiAgLnByaXplLWluZm8gLmRlc2MgLnByaWNlIHtcbiAgICBjb2xvcjogI2Y1YTYyMztcbiAgICBmb250LXNpemU6IDI4cnB4OyB9XG5cbi5jb25maXJtIHtcbiAgcG9zaXRpb246IGZpeGVkO1xuICBib3R0b206IDA7XG4gIGxlZnQ6IDA7XG4gIHdpZHRoOiAxMDAlO1xuICBwYWRkaW5nOiAxNnJweCAzOHJweDtcbiAgYmFja2dyb3VuZC1jb2xvcjogI2ZmZjsgfVxuICAuY29uZmlybSAuY29uZmlybS1idG4ge1xuICAgIHdpZHRoOiA2NzRycHg7XG4gICAgaGVpZ2h0OiA4MHJweDtcbiAgICBsaW5lLWhlaWdodDogODBycHg7XG4gICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgIGJhY2tncm91bmQtaW1hZ2U6IGxpbmVhci1ncmFkaWVudCgxMzJkZWcsICNmNWE2MjMgMCUsICNmZjcyMmIgMTAwJSk7XG4gICAgY29sb3I6ICNmZmY7XG4gICAgYm9yZGVyLXJhZGl1czogNDRycHg7XG4gICAgZm9udC1zaXplOiAzMnJweDsgfVxuIl19 */
</style>
