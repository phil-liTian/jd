<template>
<view>
<mc-head backdelta="1" homeurl="123123" :title="title"></mc-head>

<view :style="'padding-top:' + navigationBarHeight + 'px;'">
  <view class="title">
    <view class="ul">
      <view :class="'li ' + (currentStatus == 1 ? 'active' : '')" @tap="changeSelect" data-index="1">未使用<view class="line" v-if="currentStatus == 1"></view></view>
      <view :class="'li ' + (currentStatus == 2 ? 'active' : '')" @tap="changeSelect" data-index="2">已使用<view class="line" v-if="currentStatus == 2"></view></view>
      <view :class="'li ' + (currentStatus == 3 ? 'active' : '')" @tap="changeSelect" data-index="3">已过期<view class="line" v-if="currentStatus == 3"></view></view>
    </view>
  </view>

  <view class="list-main">
    <view class="list-ul">
      <view v-for="(item, index) in list" :key="index" class="list-li">
        <view class="left"><image :src="item.pic"></image></view>
        <view class="right">
          <view class="right-title">{{item.activityName}}</view>
          <view class="right-sub-title">{{item.validTimeStart}} - {{item.validTimeEnd}}</view>
          <view class="right-bottom">
            <view class="right-tip1" v-if="item.codeStatus == 1">未使用</view>
            <view class="right-tip2" v-if="item.codeStatus == 2">已使用</view>
            <view class="right-tip3" v-if="item.codeStatus == 3">已过期</view>
            <view class="right-tip3" v-if="item.codeStatus == 4">已失效</view>
            <view class="right-btn" v-if="item.codeStatus == 1" @tap="gotoDetail" :data-index="item.id">去使用</view>
            <view class="right-btn" v-if="item.codeStatus != 1" @tap="gotoDetail" :data-index="item.id">查看</view>
          </view>
        </view>
      </view>
      <view class="no-data" v-if="list.length == 0">
        <view class="img"><image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image></view>
        <view class="text">空空如也哦…</view>
      </view>
    </view>
  </view>
</view>
</view>
</template>

<script>
import mcHead from "../../../../components/mc-head/mc-head";

export default {
  data() {
    return {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      title: "领取记录",
      domain: this.$store.state.base.envConfig.domain,
      ruleStatus: false,
      details: {
        desc: '',
        machineChannel: ""
      },
      isShowModal: false,
      isDis: false,
      machineChannelId: '',
      dis: '0',
      la: '',
      noclick: false,
      list: [],
      currentObj: {
        point: ""
      },
      dis: '',
      currentStatus: 1,
      pageIndex: 0
    };
  },

  components: {
    mcHead,
  },
  props: {},

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.machineChannelId = options.machineChannelId
    this.currentStatus = 1
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {},

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.pageIndex = 1;
    this.list = []
    this.getList();
  },

  onShareAppMessage() {
    return {
      title: this.details.machineChannel.shareTitle,
      imageUrl: this.details.machineChannel.sharePic
    };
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
    this.pageIndex++;
    this.getList();
  },
  methods: {
    changeSelect({
      target: {
        dataset: {
          index
        }
      }
    }) {
      this.currentStatus = index
      this.list = []
      this.pageIndex = 1;
      this.getList();
    },
    cancel() {//取消积分兑换
    },

    getList() {
      uni.showLoading({
        title: '加载中'
      });
      var that = this;
      let postData = {
        mallId: this.$store.state.base.mid,
        machineChannelId: this.machineChannelId,
        pageIndex: this.pageIndex,
        pageSize: 10,
        codeStatus: this.currentStatus
      }
      this.$axios({
        url: 'api/smartvend/code/getList',
        data: postData,
      }).then((res) => {
        uni.hideLoading();
        if (res.m == 1 && res.d && res.d.data) {
          this.details = res.d.data
          this.list = [...that.list, ...res.d.data]
          uni.hideLoading();
        } else {
          uni.hideLoading();
        }
      }).catch(res => {
        uni.hideLoading();
      })
    },

    gotoDetail({
      currentTarget: {
        dataset: {
          index
        }
      }
    }) {
      let url = `${this.$store.state.base.envConfig.domain}a/sample/${this.$store.state.base.mid}/detail/index?id=${index}`;
      this.$common.goRoutePage({
        url
      });
    },

  }
};
</script>
<style>
.title .ul {
  display: flex;
  justify-content: space-around;
  margin-top: 16rpx; }
  .title .ul .li {
    font-size: 32rpx;
    line-height: 45rpx;
    position: relative; }
    .title .ul .li.active {
      color: #F5A623; }
  .title .ul .line {
    width: 44rpx;
    height: 5rpx;
    background: #F5A623;
    border-radius: 35rpx;
    position: absolute;
    left: 50%;
    bottom: -7rpx;
    transform: translateX(-50%); }

.list-ul {
  width: 702rpx;
  margin: 30rpx auto;
  overflow: hidden; }
  .list-ul .list-li {
    width: 100%;
    height: 240rpx;
    background: #FFFFFF;
    border-radius: 16rpx;
    padding: 40rpx 24rpx;
    display: flex;
    align-items: flex-end;
    margin-bottom: 20rpx; }
    .list-ul .list-li .left {
      width: 160rpx;
      height: 160rpx;
      border-radius: 10rpx;
      overflow: hidden; }
      .list-ul .list-li .left image {
        width: 100%;
        height: 100%; }
    .list-ul .list-li .right {
      margin-left: 24rpx; }
      .list-ul .list-li .right .right-title {
        font-size: 30rpx;
        color: #444444;
        letter-spacing: 0;
        line-height: 30rpx; }
      .list-ul .list-li .right .right-sub-title {
        font-size: 20rpx;
        color: #999999;
        letter-spacing: 0;
        line-height: 20rpx;
        margin-top: 12rpx; }
      .list-ul .list-li .right .right-bottom {
        display: flex;
        justify-content: space-between;
        align-items: center; }
        .list-ul .list-li .right .right-bottom .right-tip1 {
          font-size: 24rpx;
          color: #67C23A;
          line-height: 24rpx; }
        .list-ul .list-li .right .right-bottom .right-tip2 {
          font-size: 24rpx;
          color: #F5A623;
          line-height: 24rpx; }
        .list-ul .list-li .right .right-bottom .right-tip3 {
          font-size: 24rpx;
          color: #F56C6C;
          line-height: 24rpx; }
        .list-ul .list-li .right .right-bottom .right-btn {
          width: 160rpx;
          height: 56rpx;
          margin-top: 16rpx;
          background-image: linear-gradient(90deg, #F5A623 0%, #FF722B 100%);
          border-radius: 200rpx;
          text-align: center;
          line-height: 56rpx;
          color: #fff; }

.no-data {
  display: flex;
  flex-direction: column;
  justify-content: center;
  align-items: center;
  padding-top: 194rpx; }
  .no-data .img {
    width: 213rpx;
    height: 163rpx; }
    .no-data .img image {
      width: 100%;
      height: 100%; }
  .no-data .text {
    font-family: PingFangSC-Regular;
    font-size: 27rpx;
    color: #999999;
    letter-spacing: 0;
    text-align: center;
    font-weight: 400;
    line-height: 38rpx;
    margin-top: 45rpx; }

/*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIweF92MHJNJTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLDZDQUE2QztBQUM3QztFQUNFLGFBQWE7RUFDYiw2QkFBNkI7RUFDN0IsaUJBQWlCLEVBQUU7RUFDbkI7SUFDRSxnQkFBZ0I7SUFDaEIsa0JBQWtCO0lBQ2xCLGtCQUFrQixFQUFFO0lBQ3BCO01BQ0UsY0FBYyxFQUFFO0VBQ3BCO0lBQ0UsWUFBWTtJQUNaLFlBQVk7SUFDWixtQkFBbUI7SUFDbkIsb0JBQW9CO0lBQ3BCLGtCQUFrQjtJQUNsQixTQUFTO0lBQ1QsYUFBYTtJQUNiLDJCQUEyQixFQUFFOztBQUVqQztFQUNFLGFBQWE7RUFDYixrQkFBa0I7RUFDbEIsZ0JBQWdCLEVBQUU7RUFDbEI7SUFDRSxXQUFXO0lBQ1gsY0FBYztJQUNkLG1CQUFtQjtJQUNuQixvQkFBb0I7SUFDcEIsb0JBQW9CO0lBQ3BCLGFBQWE7SUFDYixxQkFBcUI7SUFDckIsb0JBQW9CLEVBQUU7SUFDdEI7TUFDRSxhQUFhO01BQ2IsY0FBYztNQUNkLG9CQUFvQjtNQUNwQixnQkFBZ0IsRUFBRTtNQUNsQjtRQUNFLFdBQVc7UUFDWCxZQUFZLEVBQUU7SUFDbEI7TUFDRSxrQkFBa0IsRUFBRTtNQUNwQjtRQUNFLGdCQUFnQjtRQUNoQixjQUFjO1FBQ2QsaUJBQWlCO1FBQ2pCLGtCQUFrQixFQUFFO01BQ3RCO1FBQ0UsZ0JBQWdCO1FBQ2hCLGNBQWM7UUFDZCxpQkFBaUI7UUFDakIsa0JBQWtCO1FBQ2xCLGlCQUFpQixFQUFFO01BQ3JCO1FBQ0UsYUFBYTtRQUNiLDhCQUE4QjtRQUM5QixtQkFBbUIsRUFBRTtRQUNyQjtVQUNFLGdCQUFnQjtVQUNoQixjQUFjO1VBQ2Qsa0JBQWtCLEVBQUU7UUFDdEI7VUFDRSxnQkFBZ0I7VUFDaEIsY0FBYztVQUNkLGtCQUFrQixFQUFFO1FBQ3RCO1VBQ0UsZ0JBQWdCO1VBQ2hCLGNBQWM7VUFDZCxrQkFBa0IsRUFBRTtRQUN0QjtVQUNFLGFBQWE7VUFDYixhQUFhO1VBQ2IsaUJBQWlCO1VBQ2pCLGtFQUFrRTtVQUNsRSxxQkFBcUI7VUFDckIsa0JBQWtCO1VBQ2xCLGtCQUFrQjtVQUNsQixXQUFXLEVBQUU7O0FBRXZCO0VBQ0UsYUFBYTtFQUNiLHNCQUFzQjtFQUN0Qix1QkFBdUI7RUFDdkIsbUJBQW1CO0VBQ25CLG1CQUFtQixFQUFFO0VBQ3JCO0lBQ0UsYUFBYTtJQUNiLGNBQWMsRUFBRTtJQUNoQjtNQUNFLFdBQVc7TUFDWCxZQUFZLEVBQUU7RUFDbEI7SUFDRSwrQkFBK0I7SUFDL0IsZ0JBQWdCO0lBQ2hCLGNBQWM7SUFDZCxpQkFBaUI7SUFDakIsa0JBQWtCO0lBQ2xCLGdCQUFnQjtJQUNoQixrQkFBa0I7SUFDbEIsaUJBQWlCLEVBQUUiLCJmaWxlIjoidG8uY3NzIiwic291cmNlc0NvbnRlbnQiOlsiQGltcG9ydCBcIi4uLy4uLy4uLy4uL3N0YXRpYy9hc3NldC9zbWNmb250X3YyXCI7XG4udGl0bGUgLnVsIHtcbiAgZGlzcGxheTogZmxleDtcbiAganVzdGlmeS1jb250ZW50OiBzcGFjZS1hcm91bmQ7XG4gIG1hcmdpbi10b3A6IDE2cnB4OyB9XG4gIC50aXRsZSAudWwgLmxpIHtcbiAgICBmb250LXNpemU6IDMycnB4O1xuICAgIGxpbmUtaGVpZ2h0OiA0NXJweDtcbiAgICBwb3NpdGlvbjogcmVsYXRpdmU7IH1cbiAgICAudGl0bGUgLnVsIC5saS5hY3RpdmUge1xuICAgICAgY29sb3I6ICNGNUE2MjM7IH1cbiAgLnRpdGxlIC51bCAubGluZSB7XG4gICAgd2lkdGg6IDQ0cnB4O1xuICAgIGhlaWdodDogNXJweDtcbiAgICBiYWNrZ3JvdW5kOiAjRjVBNjIzO1xuICAgIGJvcmRlci1yYWRpdXM6IDM1cnB4O1xuICAgIHBvc2l0aW9uOiBhYnNvbHV0ZTtcbiAgICBsZWZ0OiA1MCU7XG4gICAgYm90dG9tOiAtN3JweDtcbiAgICB0cmFuc2Zvcm06IHRyYW5zbGF0ZVgoLTUwJSk7IH1cblxuLmxpc3QtdWwge1xuICB3aWR0aDogNzAycnB4O1xuICBtYXJnaW46IDMwcnB4IGF1dG87XG4gIG92ZXJmbG93OiBoaWRkZW47IH1cbiAgLmxpc3QtdWwgLmxpc3QtbGkge1xuICAgIHdpZHRoOiAxMDAlO1xuICAgIGhlaWdodDogMjQwcnB4O1xuICAgIGJhY2tncm91bmQ6ICNGRkZGRkY7XG4gICAgYm9yZGVyLXJhZGl1czogMTZycHg7XG4gICAgcGFkZGluZzogNDBycHggMjRycHg7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBhbGlnbi1pdGVtczogZmxleC1lbmQ7XG4gICAgbWFyZ2luLWJvdHRvbTogMjBycHg7IH1cbiAgICAubGlzdC11bCAubGlzdC1saSAubGVmdCB7XG4gICAgICB3aWR0aDogMTYwcnB4O1xuICAgICAgaGVpZ2h0OiAxNjBycHg7XG4gICAgICBib3JkZXItcmFkaXVzOiAxMHJweDtcbiAgICAgIG92ZXJmbG93OiBoaWRkZW47IH1cbiAgICAgIC5saXN0LXVsIC5saXN0LWxpIC5sZWZ0IGltYWdlIHtcbiAgICAgICAgd2lkdGg6IDEwMCU7XG4gICAgICAgIGhlaWdodDogMTAwJTsgfVxuICAgIC5saXN0LXVsIC5saXN0LWxpIC5yaWdodCB7XG4gICAgICBtYXJnaW4tbGVmdDogMjRycHg7IH1cbiAgICAgIC5saXN0LXVsIC5saXN0LWxpIC5yaWdodCAucmlnaHQtdGl0bGUge1xuICAgICAgICBmb250LXNpemU6IDMwcnB4O1xuICAgICAgICBjb2xvcjogIzQ0NDQ0NDtcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiAzMHJweDsgfVxuICAgICAgLmxpc3QtdWwgLmxpc3QtbGkgLnJpZ2h0IC5yaWdodC1zdWItdGl0bGUge1xuICAgICAgICBmb250LXNpemU6IDIwcnB4O1xuICAgICAgICBjb2xvcjogIzk5OTk5OTtcbiAgICAgICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiAyMHJweDtcbiAgICAgICAgbWFyZ2luLXRvcDogMTJycHg7IH1cbiAgICAgIC5saXN0LXVsIC5saXN0LWxpIC5yaWdodCAucmlnaHQtYm90dG9tIHtcbiAgICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuO1xuICAgICAgICBhbGlnbi1pdGVtczogY2VudGVyOyB9XG4gICAgICAgIC5saXN0LXVsIC5saXN0LWxpIC5yaWdodCAucmlnaHQtYm90dG9tIC5yaWdodC10aXAxIHtcbiAgICAgICAgICBmb250LXNpemU6IDI0cnB4O1xuICAgICAgICAgIGNvbG9yOiAjNjdDMjNBO1xuICAgICAgICAgIGxpbmUtaGVpZ2h0OiAyNHJweDsgfVxuICAgICAgICAubGlzdC11bCAubGlzdC1saSAucmlnaHQgLnJpZ2h0LWJvdHRvbSAucmlnaHQtdGlwMiB7XG4gICAgICAgICAgZm9udC1zaXplOiAyNHJweDtcbiAgICAgICAgICBjb2xvcjogI0Y1QTYyMztcbiAgICAgICAgICBsaW5lLWhlaWdodDogMjRycHg7IH1cbiAgICAgICAgLmxpc3QtdWwgLmxpc3QtbGkgLnJpZ2h0IC5yaWdodC1ib3R0b20gLnJpZ2h0LXRpcDMge1xuICAgICAgICAgIGZvbnQtc2l6ZTogMjRycHg7XG4gICAgICAgICAgY29sb3I6ICNGNTZDNkM7XG4gICAgICAgICAgbGluZS1oZWlnaHQ6IDI0cnB4OyB9XG4gICAgICAgIC5saXN0LXVsIC5saXN0LWxpIC5yaWdodCAucmlnaHQtYm90dG9tIC5yaWdodC1idG4ge1xuICAgICAgICAgIHdpZHRoOiAxNjBycHg7XG4gICAgICAgICAgaGVpZ2h0OiA1NnJweDtcbiAgICAgICAgICBtYXJnaW4tdG9wOiAxNnJweDtcbiAgICAgICAgICBiYWNrZ3JvdW5kLWltYWdlOiBsaW5lYXItZ3JhZGllbnQoOTBkZWcsICNGNUE2MjMgMCUsICNGRjcyMkIgMTAwJSk7XG4gICAgICAgICAgYm9yZGVyLXJhZGl1czogMjAwcnB4O1xuICAgICAgICAgIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgICAgICAgICBsaW5lLWhlaWdodDogNTZycHg7XG4gICAgICAgICAgY29sb3I6ICNmZmY7IH1cblxuLm5vLWRhdGEge1xuICBkaXNwbGF5OiBmbGV4O1xuICBmbGV4LWRpcmVjdGlvbjogY29sdW1uO1xuICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcbiAgYWxpZ24taXRlbXM6IGNlbnRlcjtcbiAgcGFkZGluZy10b3A6IDE5NHJweDsgfVxuICAubm8tZGF0YSAuaW1nIHtcbiAgICB3aWR0aDogMjEzcnB4O1xuICAgIGhlaWdodDogMTYzcnB4OyB9XG4gICAgLm5vLWRhdGEgLmltZyBpbWFnZSB7XG4gICAgICB3aWR0aDogMTAwJTtcbiAgICAgIGhlaWdodDogMTAwJTsgfVxuICAubm8tZGF0YSAudGV4dCB7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICBmb250LXNpemU6IDI3cnB4O1xuICAgIGNvbG9yOiAjOTk5OTk5O1xuICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgICBmb250LXdlaWdodDogNDAwO1xuICAgIGxpbmUtaGVpZ2h0OiAzOHJweDtcbiAgICBtYXJnaW4tdG9wOiA0NXJweDsgfVxuIl19 */
</style>