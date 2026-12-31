<template>
  <view>
    <mc-head :title="title"></mc-head>

    <view :style="'padding-top:' + navigationBarHeight + 'px;'" class="main-par">
      <view class="main">
        <view class="head">
          <view class="head-f1">{{ displayObj.ExpressCompony }}</view>
          <view class="head-f2">{{ displayObj.ExpressNumber }}</view>
          <view class="head-f3" @tap="copyNum">复制运单号</view>
        </view>
        <!-- 物流信息 -->
        <view class="ul">
          <view v-for="(item, index) in dataList" :key="index" class="li">
            <view :class="'text ' + (index == 0 ? '' : 'active')">{{ item.ExpressConetext }}</view>
            <view :class="'ball ' + (index == 0 ? '' : 'active')"></view>
            <view class="time">
              <view :class="index == 0 ? '' : 'active'">{{ item.h }}</view>
              <view class="time-bottom">{{ item.s }}</view>
            </view>
          </view>
          <view class="no-data" v-if="dataList.length == 0">暂无数据</view>
        </view>
      </view>
    </view>
    <!-- <view class="" bindtap='_click'>点击</view> -->

  </view>
</template>

<script>
  import mcHead from '../../../components/mc-head/mc-head'

  export default {
    data() {
      return {
        title: '物流信息',
        isShowModal: true,
        kongge_phone: '',
        focusStatus: false,
        isable: false,
        iptStatus: true,
        pageInfo: {},
        isback: false,
        dataList: [],
        //数据列表
        displayObj: {
          ExpressCompony: '',
          ExpressNumber: '',
        },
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
      this.pageInfo = this.$Route.query
      this.getDetails() // console.log(options)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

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

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return this.shareData
    },
    methods: {
      copyNum() {
        // uni.setClipboardData({
        //   data: this.pageInfo.num,
        //   success(res) {
            
        //   },
        // })
        this.$common.setClipboardData(this.pageInfo.num)
      },

      getDetails() {
        uni.showLoading({
          title: '加载中',
        })
        const that = this
        const data = {
          ExpressCompanyCode: that.pageInfo.companyCode,
          ExpressNumber: that.pageInfo.num,
          SourceType: this.pageInfo.type,
        }
        this.$axios({
          url: 'api/shopping/Express/GetExpressList',
          data,
        })
          .then((res) => {
            uni.hideLoading()
            if (res.d) {
              this.dataList = that.handleData(res.d.ExpressFollows)
              this.displayObj = res.d.ExpressList[0]
            }
          })
          .catch(() => {
            uni.hideLoading()
          })
      },

      handleData(data) {
        const arr = data.map((item) => {
          item.h = this.$common.dateFormat(item.FollowTime, 'MM-dd')
          item.s = this.$common.dateFormat(item.FollowTime, 'HH:mm')
          return item
        })
        return arr
      },
    },
  }
</script>
<style>
  page {
    background-color: #f4f4f4;
  }
  .main-par{
    overflow: auto;
  }
  .main {
    width: 702rpx;
    background: #ffffff;
    border-radius: 16rpx;
    padding: 48rpx 24rpx;
    margin: 16rpx auto 0 auto;
  }
  .main .head {
    display: flex;
    align-items: center;
    padding-bottom: 48rpx;
    border-bottom: 1rpx solid #e2e2ed;
  }
  .main .head-f1 {
    font-family: PingFangSC-Regular;
    font-size: 28rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 28rpx;
    margin-right: 24rpx;
  }
  .main .head-f2 {
    font-family: PingFangSC-Regular;
    font-size: 28rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 28rpx;
    margin-right: 16rpx;
  }
  .main .head-f3 {
    font-family: PingFangSC-Regular;
    font-size: 24rpx;
    color: #5970a0;
    line-height: 24rpx;
  }
  .main .ul {
    padding: 48rpx 0;
  }
  .main .ul .li {
    position: relative;
    padding-left: 29rpx;
    margin-left: 116rpx;
    border-left: 1rpx solid #dddddd;
    padding-bottom: 48rpx;
  }
  .main .ul .li:last-child {
    border: none;
  }
  .main .ul .li .text {
    font-family: PingFangSC-Regular;
    font-size: 24rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 32rpx;
  }
  .main .ul .li .text.active {
    color: #999999;
  }
  .main .ul .li .ball {
    width: 12rpx;
    height: 12rpx;
    background-image: linear-gradient(132deg, #fecd56 0%, #ff9f5a 100%);
    border: 12rpx solid #fff;
    box-sizing: content-box;
    border-radius: 50%;
    position: absolute;
    left: -18rpx;
    top: 0;
  }
  .main .ul .li .ball.active {
    background: #d8d8d8;
  }
  .main .ul .li .time {
    position: absolute;
    left: -100rpx;
    top: 0;
  }
  .main .ul .li .time .active {
    color: #999999;
  }
  .main .ul .li .time .time-bottom {
    font-family: PingFangSC-Regular;
    font-size: 20rpx;
    color: #999999;
    letter-spacing: 0;
    text-align: right;
    line-height: 20rpx;
    margin-top: 8rpx;
  }

  .no-data {
    display: flex;
    justify-content: center;
    align-items: center;
    min-height: 300rpx;
    font-size: 28rpx;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwS2VSQXVsJTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLDBDQUEwQztBQUMxQztFQUNFLHlCQUF5QixFQUFFOztBQUU3QjtFQUNFLGFBQWE7RUFDYixtQkFBbUI7RUFDbkIsb0JBQW9CO0VBQ3BCLG9CQUFvQjtFQUNwQix5QkFBeUIsRUFBRTtFQUMzQjtJQUNFLGFBQWE7SUFDYixtQkFBbUI7SUFDbkIscUJBQXFCO0lBQ3JCLGlDQUFpQyxFQUFFO0VBQ3JDO0lBQ0UsK0JBQStCO0lBQy9CLGdCQUFnQjtJQUNoQixjQUFjO0lBQ2QsaUJBQWlCO0lBQ2pCLGtCQUFrQjtJQUNsQixtQkFBbUIsRUFBRTtFQUN2QjtJQUNFLCtCQUErQjtJQUMvQixnQkFBZ0I7SUFDaEIsY0FBYztJQUNkLGlCQUFpQjtJQUNqQixrQkFBa0I7SUFDbEIsbUJBQW1CLEVBQUU7RUFDdkI7SUFDRSwrQkFBK0I7SUFDL0IsZ0JBQWdCO0lBQ2hCLGNBQWM7SUFDZCxrQkFBa0IsRUFBRTtFQUN0QjtJQUNFLGdCQUFnQixFQUFFO0lBQ2xCO01BQ0Usa0JBQWtCO01BQ2xCLG1CQUFtQjtNQUNuQixtQkFBbUI7TUFDbkIsK0JBQStCO01BQy9CLHFCQUFxQixFQUFFO01BQ3ZCO1FBQ0UsWUFBWSxFQUFFO01BQ2hCO1FBQ0UsK0JBQStCO1FBQy9CLGdCQUFnQjtRQUNoQixjQUFjO1FBQ2QsaUJBQWlCO1FBQ2pCLGtCQUFrQixFQUFFO1FBQ3BCO1VBQ0UsY0FBYyxFQUFFO01BQ3BCO1FBQ0UsWUFBWTtRQUNaLGFBQWE7UUFDYixtRUFBbUU7UUFDbkUsd0JBQXdCO1FBQ3hCLHVCQUF1QjtRQUN2QixrQkFBa0I7UUFDbEIsa0JBQWtCO1FBQ2xCLFlBQVk7UUFDWixNQUFNLEVBQUU7UUFDUjtVQUNFLG1CQUFtQixFQUFFO01BQ3pCO1FBQ0Usa0JBQWtCO1FBQ2xCLGFBQWE7UUFDYixNQUFNLEVBQUU7UUFDUjtVQUNFLGNBQWMsRUFBRTtRQUNsQjtVQUNFLCtCQUErQjtVQUMvQixnQkFBZ0I7VUFDaEIsY0FBYztVQUNkLGlCQUFpQjtVQUNqQixpQkFBaUI7VUFDakIsa0JBQWtCO1VBQ2xCLGdCQUFnQixFQUFFOztBQUU1QjtFQUNFLGFBQWE7RUFDYix1QkFBdUI7RUFDdkIsbUJBQW1CO0VBQ25CLGtCQUFrQjtFQUNsQixnQkFBZ0IsRUFBRSIsImZpbGUiOiJ0by5jc3MiLCJzb3VyY2VzQ29udGVudCI6WyJAaW1wb3J0IFwiLi4vLi4vLi4vc3RhdGljL2Fzc2V0L3NtY2ZvbnRfdjJcIjtcbnBhZ2Uge1xuICBiYWNrZ3JvdW5kLWNvbG9yOiAjZjRmNGY0OyB9XG5cbi5tYWluIHtcbiAgd2lkdGg6IDcwMnJweDtcbiAgYmFja2dyb3VuZDogI0ZGRkZGRjtcbiAgYm9yZGVyLXJhZGl1czogMTZycHg7XG4gIHBhZGRpbmc6IDQ4cnB4IDI0cnB4O1xuICBtYXJnaW46IDE2cnB4IGF1dG8gMCBhdXRvOyB9XG4gIC5tYWluIC5oZWFkIHtcbiAgICBkaXNwbGF5OiBmbGV4O1xuICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XG4gICAgcGFkZGluZy1ib3R0b206IDQ4cnB4O1xuICAgIGJvcmRlci1ib3R0b206IDFycHggc29saWQgI0UyRTJFRDsgfVxuICAubWFpbiAuaGVhZC1mMSB7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICBmb250LXNpemU6IDI4cnB4O1xuICAgIGNvbG9yOiAjNDQ0NDQ0O1xuICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgIGxpbmUtaGVpZ2h0OiAyOHJweDtcbiAgICBtYXJnaW4tcmlnaHQ6IDI0cnB4OyB9XG4gIC5tYWluIC5oZWFkLWYyIHtcbiAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1SZWd1bGFyO1xuICAgIGZvbnQtc2l6ZTogMjhycHg7XG4gICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgbGluZS1oZWlnaHQ6IDI4cnB4O1xuICAgIG1hcmdpbi1yaWdodDogMTZycHg7IH1cbiAgLm1haW4gLmhlYWQtZjMge1xuICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVJlZ3VsYXI7XG4gICAgZm9udC1zaXplOiAyNHJweDtcbiAgICBjb2xvcjogIzU5NzBBMDtcbiAgICBsaW5lLWhlaWdodDogMjRycHg7IH1cbiAgLm1haW4gLnVsIHtcbiAgICBwYWRkaW5nOiA0OHJweCAwOyB9XG4gICAgLm1haW4gLnVsIC5saSB7XG4gICAgICBwb3NpdGlvbjogcmVsYXRpdmU7XG4gICAgICBwYWRkaW5nLWxlZnQ6IDI5cnB4O1xuICAgICAgbWFyZ2luLWxlZnQ6IDExNnJweDtcbiAgICAgIGJvcmRlci1sZWZ0OiAxcnB4IHNvbGlkICNEREREREQ7XG4gICAgICBwYWRkaW5nLWJvdHRvbTogNDhycHg7IH1cbiAgICAgIC5tYWluIC51bCAubGk6bGFzdC1jaGlsZCB7XG4gICAgICAgIGJvcmRlcjogbm9uZTsgfVxuICAgICAgLm1haW4gLnVsIC5saSAudGV4dCB7XG4gICAgICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVJlZ3VsYXI7XG4gICAgICAgIGZvbnQtc2l6ZTogMjRycHg7XG4gICAgICAgIGNvbG9yOiAjNDQ0NDQ0O1xuICAgICAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICAgICAgbGluZS1oZWlnaHQ6IDMycnB4OyB9XG4gICAgICAgIC5tYWluIC51bCAubGkgLnRleHQuYWN0aXZlIHtcbiAgICAgICAgICBjb2xvcjogIzk5OTk5OTsgfVxuICAgICAgLm1haW4gLnVsIC5saSAuYmFsbCB7XG4gICAgICAgIHdpZHRoOiAxMnJweDtcbiAgICAgICAgaGVpZ2h0OiAxMnJweDtcbiAgICAgICAgYmFja2dyb3VuZC1pbWFnZTogbGluZWFyLWdyYWRpZW50KDEzMmRlZywgI0ZFQ0Q1NiAwJSwgI0ZGOUY1QSAxMDAlKTtcbiAgICAgICAgYm9yZGVyOiAxMnJweCBzb2xpZCAjZmZmO1xuICAgICAgICBib3gtc2l6aW5nOiBjb250ZW50LWJveDtcbiAgICAgICAgYm9yZGVyLXJhZGl1czogNTAlO1xuICAgICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gICAgICAgIGxlZnQ6IC0xOHJweDtcbiAgICAgICAgdG9wOiAwOyB9XG4gICAgICAgIC5tYWluIC51bCAubGkgLmJhbGwuYWN0aXZlIHtcbiAgICAgICAgICBiYWNrZ3JvdW5kOiAjRDhEOEQ4OyB9XG4gICAgICAubWFpbiAudWwgLmxpIC50aW1lIHtcbiAgICAgICAgcG9zaXRpb246IGFic29sdXRlO1xuICAgICAgICBsZWZ0OiAtMTAwcnB4O1xuICAgICAgICB0b3A6IDA7IH1cbiAgICAgICAgLm1haW4gLnVsIC5saSAudGltZSAuYWN0aXZlIHtcbiAgICAgICAgICBjb2xvcjogIzk5OTk5OTsgfVxuICAgICAgICAubWFpbiAudWwgLmxpIC50aW1lIC50aW1lLWJvdHRvbSB7XG4gICAgICAgICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICAgICAgICBmb250LXNpemU6IDIwcnB4O1xuICAgICAgICAgIGNvbG9yOiAjOTk5OTk5O1xuICAgICAgICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgICAgICAgIHRleHQtYWxpZ246IHJpZ2h0O1xuICAgICAgICAgIGxpbmUtaGVpZ2h0OiAyMHJweDtcbiAgICAgICAgICBtYXJnaW4tdG9wOiA4cnB4OyB9XG5cbi5uby1kYXRhIHtcbiAgZGlzcGxheTogZmxleDtcbiAganVzdGlmeS1jb250ZW50OiBjZW50ZXI7XG4gIGFsaWduLWl0ZW1zOiBjZW50ZXI7XG4gIG1pbi1oZWlnaHQ6IDMwMHJweDtcbiAgZm9udC1zaXplOiAyOHJweDsgfVxuIl19 */
</style>
