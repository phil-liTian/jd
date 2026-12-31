<template>
  <view>
    <mc-head :backgroundValue="backgroundValue" :showHome="false"></mc-head>
    <!-- <view style='padding-top:{{navigationBarHeight}}px;'> -->

    <!-- <scroll-view scroll-y style="height:{{windowHeight+navigationBarHeight}}px;"> -->
    <view class="detail-layout">
      <view class="normal-header" id="normal-header">
        <view class="header-pic" :style="'background-image: url(' + activityDetail.Photo + ');'"> </view>
        <view class="info">
          <view class="title">
            <image v-if="activityDetail.Rank > 0" src="https://i1.mallcoo.cn/sp_mall/6blef560-b16a-4be1-b22c-8e0567c21032.png"></image>
            <text>{{ activityDetail.Name }} </text></view
          >
          <view class="price">
            <text class="score">{{ activityDetail.Bonus }}</text>
            <text class="text">{{ jifen }}</text>
            <!-- <text class="money" wx:if="{{prizeDetail.Price>0}}">{{prizeDetail.Price}}元</text> -->
            <view class="winner-num">
              <text class="highcolor">{{ activityDetail.PrizeCount }}名</text><text class="gray-color">中奖名额</text>
            </view>
          </view>
        </view>
      </view>
      <view class="info-content">
        <view class="info-tab" id="info-tab" :style="tabInfoStyle">
          <ul>
            <li>
              <view :class="'tab ' + (tabCurrentList[0] ? 'current' : '')" @tap="getTabList" data-index="0">
                <text class="word">活动说明</text>
                <text class="border"></text>
              </view>
            </li>
            <li>
              <view :class="'tab ' + (tabCurrentList[1] ? 'current' : '')" @tap="getTabList" data-index="1">
                <text class="word">奖品说明</text>
                <text class="border"></text>
              </view>
            </li>
            <li>
              <view :class="'tab ' + (tabCurrentList[2] ? 'current' : '')" @tap="getTabList" data-index="2">
                <text class="word">参与人</text>
                <text class="border"></text>
              </view>
            </li>
          </ul>
        </view>
        <view class="explain mb16" id="scroll0">
          <view class="explain-title">活动说明</view>
          <view>中奖人（{{ activityDetail.WinCount }}/{{ activityDetail.PrizeCount }}）</view>
          <ul class="winner-list" v-if="WinUser.length > 0">
            <block v-for="(item, index) in WinUser" :key="index">
              <li>
                <view class="winner-item">
                  <image :alt="item.Name" :src="item.UserPhoto"></image>
                  <text class="red-tag">中奖</text>
                </view>
              </li>
            </block>
          </ul>
          <view v-else style="font-size: 15px; margin-top: 12rpx">暂无中奖人</view>
          <view class="graycolor mt32"> 开奖条件 </view>
          <view>
            <mc-richtext :text="activityDetail.ConditionDesc ? activityDetail.ConditionDesc : '暂无开奖条件'"></mc-richtext>
            <!-- 活动截止时间：2020.05.10 00:00 或 参与人数满：2000 -->
          </view>
          <view class="graycolor mt32"> 领奖说明 </view>
          <view>
            <mc-richtext :text="activityDetail.Explain ? activityDetail.Explain : '暂无领奖说明'"></mc-richtext>
            <!-- 开奖后，中奖人需要7天内确认领奖，过期视为放弃 -->
          </view>
          <view class="graycolor mt32"> 详细介绍 </view>
          <view>
            <mc-richtext :text="activityDetail.Content ? activityDetail.Content : '暂无详细介绍'"></mc-richtext>
          </view>
        </view>
        <view class="explain mb16" id="scroll1">
          <view class="explain-title">奖品说明</view>
          <view class="explain-image">
            <view class="prize-info">
              <mc-richtext :text="activityDetail.PrizeDesc ? activityDetail.PrizeDesc : '暂无奖品说明'"></mc-richtext>
            </view>
          </view>
        </view>
        <view class="explain" id="scroll2">
          <view class="explain-title">参与人</view>
          <ul class="join-list" v-if="JoinUser.length > 0">
            <block v-for="(item, index) in JoinUser" :key="index">
              <li v-if="index < 10">
                <view class="join-item">
                  <image :alt="item.UserName" :src="item.UserPhoto"></image>
                </view>
              </li>
            </block>
          </ul>
          <view class="join-num">当前参与人数：{{ activityDetail.CurrentCount }}</view>
        </view>
      </view>
      <!----------按时间判断------------->
      <view class="fix-item" v-if="activityDetail.Status == 1 && !activityDetail.StartCountDown">
        <view class="time">
          <view class="black-item">距开奖开始还剩：</view>
          <view class="gray-item"><lottery-countdown :startDate="activityDetail.CurrentTime" :endDate="activityDetail.EndTime" @end="handleCountDownEnd"></lottery-countdown></view>
        </view>
        <view v-if="activityDetail.CurrentCount < activityDetail.LimitCount">
          <view class="btn" @tap="join" v-if="activityDetail.IsJoin">
            <text>已参加</text>
          </view>
          <view class="btn" v-else data-tap="join" @tap="join" data-eventarg="appstorexycjhdxqclickwycj">
            <text>我要参加</text>
          </view>
        </view>
        <view v-else>
          <view class="btn" @tap="join" v-if="activityDetail.IsJoin">
            <text>已参加</text>
          </view>
          <view class="btn" style="background-color: #ccc" v-else>
            <text>人数已满</text>
          </view>
        </view>
      </view>
      <!--------------------按抽奖人数判断---------------->
      <view class="fix-item" v-if="activityDetail.Status == 1 && !activityDetail.StartCountDown && !activityDetail.PrizeCountDown && activityDetail.CurrentCount < activityDetail.LimitCount">
        <view class="btn" @tap="join" style="width: 100%" v-if="activityDetail.IsJoin">
          <text>已参加</text>
        </view>
        <view class="btn" style="width: 100%" v-else data-tap="join" @tap="join" data-eventarg="appstorexycjhdxqclickwycj">
          <text>我要参加</text>
        </view>
      </view>
      <view class="fix-item" v-if="activityDetail.Status == 1 && !activityDetail.StartCountDown && !activityDetail.PrizeCountDown && activityDetail.CurrentCount >= activityDetail.LimitCount">
        <view class="btn" @tap="join" style="width: 100%" v-if="activityDetail.IsJoin">
          <text>已参加</text>
        </view>
        <view class="btn" style="width: 100%; background-color: #ccc" v-else>
          <text>人数已满</text>
        </view>
      </view>
      <!--------------------按抽奖人数判断end---------------->
      <view class="fix-item" v-if="activityDetail.StartCountDown" style="height: 80rpx; font-size: 40rpx; display: flex; justify-content: center">
        <view class="time">
          <view class="black-item">距活动开始还剩：<lottery-countdown :startDate="activityDetail.CurrentTime" :endDate="activityDetail.StartTime" @end="handleCountDownEnd"></lottery-countdown></view>
        </view>
      </view>
      <view class="fix-item" v-if="activityDetail.Status == 2">
        <view class="btn" style="width: 100%; background-color: #ccc">
          <text>已开奖</text>
        </view>
      </view>
    </view>
    <mc-modal ref="mcModal1">
      <view class="confirm-modal">
        <view class="content">
          <view>参加本次抽奖需要消耗</view>
          <view class="con">{{ Bonus }}{{ jifen }}</view>
        </view>
        <view class="modal-custom-btns">
          <view class="modal-btn modal-btn-cancel" @tap="btnCancel">再想想</view>
          <view class="modal-btn modal-btn-confirm" data-tap="btnConfirm" @tap="btnConfirm" data-eventarg="appstorexycjhdxqclickqrcj">确认参加</view>
        </view>
      </view>
    </mc-modal>
    <mc-modal ref="mcModal2">
      <view class="confirm-modal">
        <view class="content">
          <view>您已参加该抽奖活动</view>
          <view class="con" style="color: #999">请留意开奖结果，祝您好运！</view>
        </view>
        <view class="modal-custom-btns">
          <view class="modal-btn modal-btn-cancel" @tap="btnCancelJoined">取消</view>
          <view class="modal-btn modal-btn-confirm" @tap="btnConfirmJoined">我的抽奖</view>
        </view>
      </view>
    </mc-modal>
  </view>
</template>

<script>
  import mcHead from '../../../components/mc-head/mc-head'
  // import mcRichtext from '../../../components/mc-richtext/html2wxml'
  import lotteryCountdown from '../components/lottery-countdown/lottery-countdown'

  export default {
    data() {
      return {
        windowHeight: '',
        activityDetail: {
          Rank: 0,
          Name: '',
          Bonus: '',
          PrizeCount: '',
          WinCount: '',
          ConditionDesc: '',
          Explain: '',
          Content: '',
          PrizeDesc: '',
          CurrentCount: '',
          EndTime: '',
          CurrentTime: '',
          IsJoin: false,
          LimitCount: 0,
          Status: 0,
          StartCountDown: false,
          PrizeCountDown: false,
          StartTime: '',
        },
        uniID: '',
        backgroundValue: 'rgba(255, 255, 255, 0)',
        Bonus: '0',
        showConfirm: false,
        showConfirmJoined: false,
        tabCurrentList: [true, false, false],
        scrollIntoId: 'scroll0',
        scrollTop0: '',
        scrollTop1: '',
        scrollTop2: '',
        tabInfoTop: '',
        tabInfoStyle: '',
        tabInfoHeight: '',
        normalHeaderHeigh: '',
        prizeDetail: '',
        winUser: [],
        JoinUser: [],
        jifen: this.$store.state.base.ext.jifen,
        WinUser: [],
        key: '',
      }
    },

    components: {
      mcHead,
      lotteryCountdown,
    },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.uniID = options.ID
      this.getDetail() //获取页面高度用于scroll分页加载
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},
    onShareAppMessage: function (options) {
      return this.shareData
    },
    methods: {
      setHeight() {
        const that = this
        uni.getSystemInfo({
          success: function (res) {
            that.windowHeight = res.windowHeight - that.navigationBarHeight
          },
        })
        this.getTopHeight()
      },

      //获取吸顶元素距离顶部的高度
      getTopHeight() {
        const that = this
        const query = uni.createSelectorQuery()
        const len = this.tabCurrentList.length

        for (let i = 0; i < len; i++) {
          query
            .select('#scroll' + i)
            .boundingClientRect(function (res) {
              const key = 'scrollTop' + i
              that[key] = res.top
            })
            .exec()
        }

        query
          .select('#info-tab')
          .boundingClientRect(function (res) {
            that.tabInfoTop = res.top
            that.tabInfoHeight = res.height
          })
          .exec()
        query
          .select('#normal-header')
          .boundingClientRect(function (res) {
            that.normalHeaderHeigh = res.height
          })
          .exec()
      },

      /**
       * 获取详情页信息
       */
      getDetail: function () {
        const data = {
          MallID: this.$store.state.base.mid,
          UserID: this.$common.getUid(),
          FortuneID: this.uniID,
        }

        const _this = this

        this.$axios({
          url: 'api/fun/Lottery/V1/Fortune/GetDetail',
          data,
        })
          .then((res) => {
            if (res.d) {
              const resData = res.d
              const Bonus = resData.Bonus
              resData.Photo = _this.$common.formatImgUrl(resData.Photo, 750, 750, 0, 100, '_raw')
              _this.activityDetail = resData
              _this.Bonus = Bonus
              this.Sa = {
                ...this.Sa,
                id: this.uniID,
              }
              _this.setHeight()

              _this.getPrizeDetail()

              _this.getWinUser()

              _this.getJoinUser()
      
              // 动态设置分享数据
              const url = _this.$store.state.base.envConfig.domain + 'a/fun/' + _this.$store.state.base.mid + '/lottery/detail?ID=' + _this.uniID
              const path = '/v/index/index?url=' + encodeURIComponent(url)
              this.shareData = Object.assign(
                {},
                {
                  title: _this.activityDetail.WeixinRelay.Title,
                  path: path,
                  imageUrl: _this.activityDetail.WeixinRelay.Photo ? _this.$common.formatImgUrl(_this.activityDetail.WeixinRelay.Photo) : '',
                }
              )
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

      /**
       * 获取奖品信息
       */
      getPrizeDetail: function () {
        const _this = this

        const postData = {
          PrizeID: _this.activityDetail.PrizeID,
        }
        this.$axios({
          url: 'api/fun/Lottery/V1/Prize/GetPrizeDetail',
          data: postData,
        })
          .then((res) => {
            if (res.d) {
              const resData = res.d

              for (const j in resData.Photos) {
                resData.Photos[j] = _this.$common.formatImgUrl(resData.Photos[j], 750, 750, 0, 100, '_raw')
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

      /**
       *获取中奖人
       */
      getWinUser: function () {
        const _this = this

        const postData = {
          LotteryID: this.uniID,
          PageSize: 100,
          PageIndex: 1,
        }

        this.$axios({
          url: 'api/fun/Lottery/V1/Record/GetWinUser',
          data: postData,
        })
          .then((res) => {
            if (res.d) {
              const resData = res.d
              const WinUser = resData.DataList

              for (const j in WinUser) {
                WinUser[j].UserPhoto = this.$common.formatImgUrl(WinUser[j].UserPhoto, 80, 80, 0, 100, '_raw')
              }
              _this.WinUser = WinUser
            }
          })
          .catch((res) => {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg || '中奖人请求失败',
            })
          })
      },

      /**
       *获取参与人
       */
      getJoinUser: function () {
        const _this = this

        const postData = {
          LotteryID: this.uniID,
          PageSize: 100,
          PageIndex: 1,
        }

        this.$axios({
          url: 'api/fun/Lottery/V1/Record/GetJoinUser',
          data: postData,
        })
          .then((res) => {
            if (res.d) {
              const resData = res.d
              const JoinUser = resData.DataList
              for (const j in JoinUser) {
                JoinUser[j].UserPhoto = this.$common.getAvatar(JoinUser[j].UserPhoto, 80, 80, 0, 100, '_raw')
              }
              _this.JoinUser = JoinUser
            }
          })
          .catch((res) => {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg || '参与人请求失败',
            })
          })
      },
      join: function () {
        if (!this.$common.isLogin()) {
          this.$common.goAuthPage({ url: this.pageUrl })
          return
        }

        const _this = this

        const IsJoin = this.activityDetail.IsJoin

        if (IsJoin) {
          _this.$showModal({
            name: 'mcModal2',
            showConfirm: false,
            showCancel: false,
          })
        } else {
          _this.$showModal({
            name: 'mcModal1',
            showConfirm: false,
            showCancel: false,
          })
        }
      },
      joinMethod: function () {
        const postData = {
          MallID: this.$store.state.base.mid,
          UserID: this.$common.getUid(),
          FortuneID: this.uniID,
        }

        const _this = this

        this.$axios({
          url: 'api/fun/Lottery/V1/Fortune/Join',
          data: postData,
        })
          .then((res) => {
            if (res.m === 1) {
              uni.showToast({
                icon: 'none',
                duration: 2000,
                title: '参与成功',
              })
              _this.$hideModal({ name: 'mcModal1' })

              _this.getDetail()
            }

            if (res.m === 320) {
              const pageUrl = _this.pageUrl
              this.$common.goAuthPage({ url: pageUrl })
            }
          })
          .catch((res) => {
            uni.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
            _this.$hideModal({ name: 'mcModal1' })
          })
      },

      btnCancel() {
        this.$hideModal({ name: 'mcModal1' })
      },

      btnConfirm() {
        this.joinMethod()
      },

      btnCancelJoined: function () {
        this.$hideModal({ name: 'mcModal2' })
      },

      btnConfirmJoined() {
        this.$hideModal({ name: 'mcModal2' })
        this.$common.goRoutePage({
          url: '/v/lottery/mylottery/index',
        })
      },

      handleCountDownEnd() {
        this.getDetail()
      },

      getTabList: function (e) {
        const index = e.currentTarget.dataset.index
        const tabCurrentList = [false, false, false]
        tabCurrentList[index] = true
        this.tabCurrentList = tabCurrentList

        if (index === 0) {
          const scrollTop = this.scrollTop0 - this.navigationBarHeight - this.tabInfoHeight
          uni.pageScrollTo({
            scrollTop: scrollTop,
            duration: 300,
          })
        } else if (index === 1) {
          const scrollTop = this.scrollTop1 - this.navigationBarHeight - this.tabInfoHeight
          uni.pageScrollTo({
            scrollTop: scrollTop,
            duration: 300,
          })
        } else {
          const scrollTop = this.scrollTop2 - this.navigationBarHeight - this.tabInfoHeight
          uni.pageScrollTo({
            scrollTop: scrollTop,
            duration: 300,
          })
        }
      },
      //页面滚动控制navbar变化
      onPageScroll: function ({ scrollTop }) {
        var opacity = (scrollTop / 44) * 0.2
        var backgroundValue = 'rgba(255, 255, 255,' + opacity + ')' // backgroundValue = this.$common.hexToRgba('#ffffff', opacity);

        if (opacity < 2) {
          this.backgroundValue = backgroundValue
        } // console.log("tabInfoHeighttabInfoHeig" + this.data.tabInfoHeight);

        if (scrollTop >= this.normalHeaderHeigh - this.navigationBarHeight + 8) {
          // const sty = 'position:fixed;top:' + this.navigationBarHeight + 'px;'
          // this.tabInfoStyle = sty
        }

        if (scrollTop < this.normalHeaderHeigh - this.navigationBarHeight + 8) {
          const sty = ''
          this.tabInfoStyle = sty
        }
      },
    },
  }
</script>
<style>
  @charset "UTF-8";
  /* views/activity/list/index.wxss */
  page {
    background-color: #f5f5f5;
  }
  ._ul,
  ._li {
    list-style-type: none;
    padding-left: 0;
  }
  ul,li{
    padding-left: 0;
    list-style: none;
  }

  /****************定义弹框按钮******************/
  .modal-btn {
    border-radius: 40rpx;
    text-align: center;
    width: 252rpx;
    height: 80rpx;
    line-height: 80rpx;
  }

  .modal-btn-confirm {
    background: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
    color: #fff;
  }

  .modal-btn-cancel {
    background: #f8f8f8;
    color: #444;
    border: 1rpx solid rgba(5, 5, 5, 0.1);
  }

  .confirm-modal {
    padding: 64rpx 32rpx 0rpx 32rpx;
    text-align: center;
  }
  .confirm-modal .content {
    margin-bottom: 64rpx;
    font-size: 36rpx;
  }
  .confirm-modal .content .con {
    color: #f5a623;
    margin-top: 24rpx;
  }
  .confirm-modal .modal-custom-btns {
    font-size: 32rpx;
    display: flex;
    align-items: center;
    justify-content: space-between;
  }

  /****************定义弹框按钮end******************/
  .detail-layout {
    position: relative;
    padding-bottom: 120rpx;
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

  .mt16 {
    margin-top: 16rpx;
  }

  .mb16 {
    margin-bottom: 16rpx;
  }

  .header-pic {
    width: 100%;
    height: 0;
    padding-bottom: 100%;
    overflow: hidden;
    background-position: center center;
    background-repeat: no-repeat;
    -webkit-background-size: cover;
    -moz-background-size: cover;
    background-size: cover;
  }

  .info {
    padding: 44rpx 32rpx;
    border-radius: 20rpx 20rpx 0 0;
    margin-top: -20rpx;
    position: relative;
    background-color: #fff;
  }
  .info .title {
    margin-bottom: 18rpx;
  }
  .info .title image {
    width: 117rpx;
    height: 38rpx;
    margin-right: 23.5rpx;
    vertical-align: middle;
  }
  .info .title text {
    font-size: 34rpx;
    color: #333333;
    vertical-align: middle;
  }
  .info .num {
    color: #999;
    margin-bottom: 24rpx;
  }
  .info .price {
    display: flex;
    align-items: flex-end;
    position: relative;
  }
  .info .price .score {
    font-size: 48rpx;
    color: #ff0e49;
    display: inline-block;
    font-weight: bold;
  }
  .info .price .text {
    color: #ff0e49;
    font-size: 28rpx;
    display: inline-block;
    margin-left: 5rpx;
    margin-right: 10rpx;
    line-height: 46rpx;
    font-weight: bold;
  }
  .info .price .money {
    color: #999;
    font-size: 28rpx;
    text-decoration: line-through;
    display: inline-block;
    line-height: 43rpx;
  }
  .info .winner-num {
    position: absolute;
    right: 0;
    bottom: 8rpx;
  }

  .info-content {
    position: relative;
    padding-top: 86rpx;
    margin-top: 16rpx;
  }

  .info-tab {
    border-bottom: 1px solid #eee;
    background-color: #fff;
    position: absolute;
    top: 0;
    width: 100%;
    z-index: 100;
  }
  .info-tab ul {
    display: flex;
    justify-content: space-around;
  }
  .info-tab ul li .tab {
    display: inline-block;
    height: 86rpx;
    position: relative;
  }
  .info-tab ul li .tab .word {
    display: inline-block;
    height: 82rpx;
    line-height: 82rpx;
    font-size: 28rpx;
  }
  .info-tab ul li .tab .border {
    display: none;
    height: 6rpx;
    width: 40rpx;
    background-color: #ff0e49;
    border-radius: 4rpx;
    position: absolute;
    bottom: 0;
    left: 50%;
    margin-left: -20rpx;
  }
  .info-tab ul li .current {
    color: #ff0e49;
    font-weight: bold;
  }
  .info-tab ul li .current .border {
    display: inline-block;
  }

  .explain {
    padding: 48rpx 32rpx;
    color: #444;
    font-size: 26rpx;
    background-color: #fff;
  }

  .explain-title {
    font-size: 32rpx;
    margin-bottom: 32rpx;
    font-weight: bold;
    margin-top: 20rpx;
  }

  .prize-name {
    font-size: 32rpx;
    color: #444444;
    line-height: 32rpx;
    font-weight: bold;
    margin-top: 25rpx;
    text-align: center;
  }

  .prize-info {
    font-size: 26rpx !important;
    color: #999 !important;
    line-height: 34rpx !important;
  }

  .mt32 {
    margin-top: 32rpx;
    margin-bottom: 12rpx;
  }

  .winner-list {
    padding-top: 12rpx;
    display: flex;
    flex-wrap: wrap;
  }
  .winner-list .winner-item {
    width: 80rpx;
    height: 80rpx;
    border-radius: 80rpx;
    overflow: hidden;
    position: relative;
    margin-right: 21rpx;
    margin-bottom: 21rpx;
  }
  .winner-list .winner-item image {
    max-width: 80rpx;
    max-height: 80rpx;
    min-width: 80rpx;
    min-height: 80rpx;
    border: none;
  }
  .winner-list .winner-item .red-tag {
    display: inline-block;
    height: 30rpx;
    width: 100%;
    line-height: 30rpx;
    color: #fff;
    position: absolute;
    bottom: 0;
    left: 0;
    background-color: #ff0e49;
    text-align: center;
    font-size: 18rpx;
  }
  .winner-list li:nth-child(7n) .winner-item {
    margin-right: 0;
  }

  .explain-image .photos {
    width: 100%;
    height: 0;
    padding-bottom: 100%;
    overflow: hidden;
    background-position: center center;
    background-repeat: no-repeat;
    background-size: cover;
  }

  .join-list {
    display: flex;
    flex-wrap: nowrap;
  }
  .join-list li {
    margin-left: -12rpx;
  }
  .join-list li .join-item {
    border-radius: 80rpx;
    overflow: hidden;
  }
  .join-list li .join-item image {
    width: 80rpx;
    height: 80rpx;
  }
  .join-list li:first-child {
    margin-left: 0;
  }

  .join-num {
    text-align: center;
    color: #999;
    font-size: 24rpx;
    margin-top: 24rpx;
  }

  .fix-item {
    width: 100%;
    position: fixed;
    bottom: 0;
    left: 0;
    padding: 16rpx 32rpx;
    background-color: #fff;
    box-shadow: 0 0 16rpx 0 rgba(0, 0, 0, 0.08);
    display: flex;
    justify-content: space-between;
    align-items: center;
  }
  .fix-item .time {
    line-height: 35rpx;
  }
  .fix-item .time .black-item {
    font-size: 26rpx;
  }
  .fix-item .time .gray-item {
    font-size: 24rpx;
    color: #999;
    width: 220rpx;
    height: 35rpx;
  }
  .fix-item .btn {
    width: 428rpx;
    height: 80rpx;
    line-height: 80rpx;
    text-align: center;
    background-color: #ff0e49;
    color: #fff;
    border-radius: 44rpx;
    font-size: 32rpx;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwd1B0cE10JTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLGdCQUFnQjtBQUNoQixtQ0FBbUM7QUFDbkM7RUFDRSx5QkFBeUIsRUFBRTs7QUFFN0IseUNBQXlDO0FBQ3pDO0VBQ0Usb0JBQW9CO0VBQ3BCLGtCQUFrQjtFQUNsQixhQUFhO0VBQ2IsYUFBYTtFQUNiLGtCQUFrQixFQUFFOztBQUV0QjtFQUNFLDREQUE0RDtFQUM1RCxXQUFXLEVBQUU7O0FBRWY7RUFDRSxtQkFBbUI7RUFDbkIsV0FBVztFQUNYLHFDQUFxQyxFQUFFOztBQUV6QztFQUNFLGdDQUFnQztFQUNoQyxrQkFBa0IsRUFBRTtFQUNwQjtJQUNFLG9CQUFvQjtJQUNwQixnQkFBZ0IsRUFBRTtJQUNsQjtNQUNFLGNBQWM7TUFDZCxpQkFBaUIsRUFBRTtFQUN2QjtJQUNFLGdCQUFnQjtJQUNoQixhQUFhO0lBQ2IsbUJBQW1CO0lBQ25CLDhCQUE4QixFQUFFOztBQUVwQyw0Q0FBNEM7QUFDNUM7RUFDRSxrQkFBa0I7RUFDbEIsb0JBQW9CLEVBQUU7O0FBRXhCO0VBQ0UsYUFBYSxFQUFFOztBQUVqQjtFQUNFLGNBQWMsRUFBRTs7QUFFbEI7RUFDRSxXQUFXLEVBQUU7O0FBRWY7RUFDRSxpQkFBaUIsRUFBRTs7QUFFckI7RUFDRSxvQkFBb0IsRUFBRTs7QUFFeEI7RUFDRSxXQUFXO0VBQ1gsU0FBUztFQUNULG9CQUFvQjtFQUNwQixnQkFBZ0I7RUFDaEIsa0NBQWtDO0VBQ2xDLDRCQUE0QjtFQUM1Qiw4QkFBOEI7RUFDOUIsMkJBQTJCO0VBQzNCLHNCQUFzQixFQUFFOztBQUUxQjtFQUNFLG9CQUFvQjtFQUNwQiw4QkFBOEI7RUFDOUIsa0JBQWtCO0VBQ2xCLGtCQUFrQjtFQUNsQixzQkFBc0IsRUFBRTtFQUN4QjtJQUNFLG9CQUFvQixFQUFFO0lBQ3RCO01BQ0UsYUFBYTtNQUNiLGFBQWE7TUFDYixxQkFBcUI7TUFDckIsc0JBQXNCLEVBQUU7SUFDMUI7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O0VBQ1gsZUFBZTtFQUNmLFNBQVM7RUFDVCxPQUFPO0VBQ1Asb0JBQW9CO0VBQ3BCLHNCQUFzQjtFQUN0QiwyQ0FBMkM7RUFDM0MsYUFBYTtFQUNiLDhCQUE4QjtFQUM5QixtQkFBbUIsRUFBRTtFQUNyQjtJQUNFLGtCQUFrQixFQUFFO0lBQ3BCO01BQ0UsZ0JBQWdCLEVBQUU7SUFDcEI7TUFDRSxnQkFBZ0I7TUFDaEIsV0FBVztNQUNYLGFBQWE7TUFDYixhQUFhLEVBQUU7RUFDbkI7SUFDRSxhQUFhO0lBQ2IsYUFBYTtJQUNiLGtCQUFrQjtJQUNsQixrQkFBa0I7SUFDbEIseUJBQXlCO0lBQ3pCLFdBQVc7SUFDWCxvQkFBb0I7SUFDcEIsZ0JBQWdCLEVBQUUiLCJmaWxlIjoidG8uY3NzIiwic291cmNlc0NvbnRlbnQiOlsiQGNoYXJzZXQgXCJVVEYtOFwiO1xuLyogdmlld3MvYWN0aXZpdHkvbGlzdC9pbmRleC53eHNzICovXG5wYWdlIHtcbiAgYmFja2dyb3VuZC1jb2xvcjogI2Y1ZjVmNTsgfVxuXG4vKioqKioqKioqKioqKioqKuWumuS5ieW8ueahhuaMiemSrioqKioqKioqKioqKioqKioqKi9cbi5tb2RhbC1idG4ge1xuICBib3JkZXItcmFkaXVzOiA0MHJweDtcbiAgdGV4dC1hbGlnbjogY2VudGVyO1xuICB3aWR0aDogMjUycnB4O1xuICBoZWlnaHQ6IDgwcnB4O1xuICBsaW5lLWhlaWdodDogODBycHg7IH1cblxuLm1vZGFsLWJ0bi1jb25maXJtIHtcbiAgYmFja2dyb3VuZDogbGluZWFyLWdyYWRpZW50KDkwZGVnLCAjZjVhNjIzIDAlLCAjZmY3MjJiIDEwMCUpO1xuICBjb2xvcjogI2ZmZjsgfVxuXG4ubW9kYWwtYnRuLWNhbmNlbCB7XG4gIGJhY2tncm91bmQ6ICNmOGY4Zjg7XG4gIGNvbG9yOiAjNDQ0O1xuICBib3JkZXI6IDFycHggc29saWQgcmdiYSg1LCA1LCA1LCAwLjEpOyB9XG5cbi5jb25maXJtLW1vZGFsIHtcbiAgcGFkZGluZzogNjRycHggMzJycHggNDhycHggMzJycHg7XG4gIHRleHQtYWxpZ246IGNlbnRlcjsgfVxuICAuY29uZmlybS1tb2RhbCAuY29udGVudCB7XG4gICAgbWFyZ2luLWJvdHRvbTogNjRycHg7XG4gICAgZm9udC1zaXplOiAzNnJweDsgfVxuICAgIC5jb25maXJtLW1vZGFsIC5jb250ZW50IC5jb24ge1xuICAgICAgY29sb3I6ICNmNWE2MjM7XG4gICAgICBtYXJnaW4tdG9wOiAyNHJweDsgfVxuICAuY29uZmlybS1tb2RhbCAubW9kYWwtY3VzdG9tLWJ0bnMge1xuICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBhbGlnbi1pdGVtczogY2VudGVyO1xuICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjsgfVxuXG4vKioqKioqKioqKioqKioqKuWumuS5ieW8ueahhuaMiemSrmVuZCoqKioqKioqKioqKioqKioqKi9cbi5kZXRhaWwtbGF5b3V0IHtcbiAgcG9zaXRpb246IHJlbGF0aXZlO1xuICBwYWRkaW5nLWJvdHRvbTogOHJweDsgfVxuXG4uc2Nhbi1sb2dpbi1ib2R5IHtcbiAgaGVpZ2h0OiAxMDB2aDsgfVxuXG4uaGlnaGNvbG9yIHtcbiAgY29sb3I6ICNmZjBlNDk7IH1cblxuLmdyYXljb2xvciB7XG4gIGNvbG9yOiAjOTk5OyB9XG5cbi5tdDE2IHtcbiAgbWFyZ2luLXRvcDogMTZycHg7IH1cblxuLm1iMTYge1xuICBtYXJnaW4tYm90dG9tOiAxNnJweDsgfVxuXG4uaGVhZGVyLXBpYyB7XG4gIHdpZHRoOiAxMDAlO1xuICBoZWlnaHQ6IDA7XG4gIHBhZGRpbmctYm90dG9tOiAxMDAlO1xuICBvdmVyZmxvdzogaGlkZGVuO1xuICBiYWNrZ3JvdW5kLXBvc2l0aW9uOiBjZW50ZXIgY2VudGVyO1xuICBiYWNrZ3JvdW5kLXJlcGVhdDogbm8tcmVwZWF0O1xuICAtd2Via2l0LWJhY2tncm91bmQtc2l6ZTogY292ZXI7XG4gIC1tb3otYmFja2dyb3VuZC1zaXplOiBjb3ZlcjtcbiAgYmFja2dyb3VuZC1zaXplOiBjb3ZlcjsgfVxuXG4uaW5mbyB7XG4gIHBhZGRpbmc6IDQ0cnB4IDMycnB4O1xuICBib3JkZXItcmFkaXVzOiAyMHJweCAyMHJweCAwIDA7XG4gIG1hcmdpbi10b3A6IC0yMHJweDtcbiAgcG9zaXRpb246IHJlbGF0aXZlO1xuICBiYWNrZ3JvdW5kLWNvbG9yOiAjZmZmOyB9XG4gIC5pbmZvIC50aXRsZSB7XG4gICAgbWFyZ2luLWJvdHRvbTogMThycHg7IH1cbiAgICAuaW5mbyAudGl0bGUgaW1hZ2Uge1xuICAgICAgd2lkdGg6IDExN3JweDtcbiAgICAgIGhlaWdodDogMzhycHg7XG4gICAgICBtYXJnaW4tcmlnaHQ6IDIzLjVycHg7XG4gICAgICB2ZXJ0aWNhbC1hbGlnbjogbWlkZGxlOyB9XG4gICAgLmluZm8gLnRpdGxlIHRleHQge1xuICAgICAgZm9udC1zaXplOiAzNHJweDtcbiAgICAgIGNvbG9yOiAjMzMzMzMzO1xuICAgICAgdmVydGljYWwtYWxpZ246IG1pZGRsZTsgfVxuICAuaW5mbyAubnVtIHtcbiAgICBjb2xvcjogIzk5OTtcbiAgICBtYXJnaW4tYm90dG9tOiAyNHJweDsgfVxuICAuaW5mbyAucHJpY2Uge1xuICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgYWxpZ24taXRlbXM6IGZsZXgtZW5kO1xuICAgIHBvc2l0aW9uOiByZWxhdGl2ZTsgfVxuICAgIC5pbmZvIC5wcmljZSAuc2NvcmUge1xuICAgICAgZm9udC1zaXplOiA0OHJweDtcbiAgICAgIGNvbG9yOiAjZmYwZTQ5O1xuICAgICAgZGlzcGxheTogaW5saW5lLWJsb2NrO1xuICAgICAgZm9udC13ZWlnaHQ6IGJvbGQ7IH1cbiAgICAuaW5mbyAucHJpY2UgLnRleHQge1xuICAgICAgY29sb3I6ICNmZjBlNDk7XG4gICAgICBmb250LXNpemU6IDI4cnB4O1xuICAgICAgZGlzcGxheTogaW5saW5lLWJsb2NrO1xuICAgICAgbWFyZ2luLWxlZnQ6IDVycHg7XG4gICAgICBtYXJnaW4tcmlnaHQ6IDEwcnB4O1xuICAgICAgbGluZS1oZWlnaHQ6IDQ2cnB4O1xuICAgICAgZm9udC13ZWlnaHQ6IGJvbGQ7IH1cbiAgICAuaW5mbyAucHJpY2UgLm1vbmV5IHtcbiAgICAgIGNvbG9yOiAjOTk5O1xuICAgICAgZm9udC1zaXplOiAyOHJweDtcbiAgICAgIHRleHQtZGVjb3JhdGlvbjogbGluZS10aHJvdWdoO1xuICAgICAgZGlzcGxheTogaW5saW5lLWJsb2NrO1xuICAgICAgbGluZS1oZWlnaHQ6IDQzcnB4OyB9XG4gIC5pbmZvIC53aW5uZXItbnVtIHtcbiAgICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gICAgcmlnaHQ6IDA7XG4gICAgYm90dG9tOiA4cnB4OyB9XG5cbi5pbmZvLWNvbnRlbnQge1xuICBwb3NpdGlvbjogcmVsYXRpdmU7XG4gIHBhZGRpbmctdG9wOiA4NnJweDtcbiAgbWFyZ2luLXRvcDogMTZycHg7IH1cblxuLmluZm8tdGFiIHtcbiAgYm9yZGVyLWJvdHRvbTogMXB4IHNvbGlkICNlZWU7XG4gIGJhY2tncm91bmQtY29sb3I6ICNmZmY7XG4gIHBvc2l0aW9uOiBhYnNvbHV0ZTtcbiAgdG9wOiAwO1xuICB3aWR0aDogMTAwJTtcbiAgei1pbmRleDogMTAwOyB9XG4gIC5pbmZvLXRhYiB1bCB7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBqdXN0aWZ5LWNvbnRlbnQ6IHNwYWNlLWFyb3VuZDsgfVxuICAgIC5pbmZvLXRhYiB1bCBsaSAudGFiIHtcbiAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcbiAgICAgIGhlaWdodDogODZycHg7XG4gICAgICBwb3NpdGlvbjogcmVsYXRpdmU7IH1cbiAgICAgIC5pbmZvLXRhYiB1bCBsaSAudGFiIC53b3JkIHtcbiAgICAgICAgZGlzcGxheTogaW5saW5lLWJsb2NrO1xuICAgICAgICBoZWlnaHQ6IDgycnB4O1xuICAgICAgICBsaW5lLWhlaWdodDogODJycHg7XG4gICAgICAgIGZvbnQtc2l6ZTogMjhycHg7IH1cbiAgICAgIC5pbmZvLXRhYiB1bCBsaSAudGFiIC5ib3JkZXIge1xuICAgICAgICBkaXNwbGF5OiBub25lO1xuICAgICAgICBoZWlnaHQ6IDZycHg7XG4gICAgICAgIHdpZHRoOiA0MHJweDtcbiAgICAgICAgYmFja2dyb3VuZC1jb2xvcjogI2ZmMGU0OTtcbiAgICAgICAgYm9yZGVyLXJhZGl1czogNHJweDtcbiAgICAgICAgcG9zaXRpb246IGFic29sdXRlO1xuICAgICAgICBib3R0b206IDA7XG4gICAgICAgIGxlZnQ6IDUwJTtcbiAgICAgICAgbWFyZ2luLWxlZnQ6IC0yMHJweDsgfVxuICAgIC5pbmZvLXRhYiB1bCBsaSAuY3VycmVudCB7XG4gICAgICBjb2xvcjogI2ZmMGU0OTtcbiAgICAgIGZvbnQtd2VpZ2h0OiBib2xkOyB9XG4gICAgICAuaW5mby10YWIgdWwgbGkgLmN1cnJlbnQgLmJvcmRlciB7XG4gICAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jazsgfVxuXG4uZXhwbGFpbiB7XG4gIHBhZGRpbmc6IDQ4cnB4IDMycnB4O1xuICBjb2xvcjogIzQ0NDtcbiAgZm9udC1zaXplOiAyNnJweDtcbiAgYmFja2dyb3VuZC1jb2xvcjogI2ZmZjsgfVxuXG4uZXhwbGFpbi10aXRsZSB7XG4gIGZvbnQtc2l6ZTogMzJycHg7XG4gIG1hcmdpbi1ib3R0b206IDMycnB4O1xuICBmb250LXdlaWdodDogYm9sZDsgfVxuXG4ucHJpemUtbmFtZSB7XG4gIGZvbnQtc2l6ZTogMzJycHg7XG4gIGNvbG9yOiAjNDQ0NDQ0O1xuICBsaW5lLWhlaWdodDogMzJycHg7XG4gIGZvbnQtd2VpZ2h0OiBib2xkO1xuICBtYXJnaW4tdG9wOiAyNXJweDtcbiAgdGV4dC1hbGlnbjogY2VudGVyOyB9XG5cbi5wcml6ZS1pbmZvIHtcbiAgZm9udC1zaXplOiAyNnJweCAhaW1wb3J0YW50O1xuICBjb2xvcjogIzk5OSAhaW1wb3J0YW50O1xuICBsaW5lLWhlaWdodDogMzRycHggIWltcG9ydGFudDsgfVxuXG4ubXQzMiB7XG4gIG1hcmdpbi10b3A6IDMycnB4O1xuICBtYXJnaW4tYm90dG9tOiAxMnJweDsgfVxuXG4ud2lubmVyLWxpc3Qge1xuICBwYWRkaW5nLXRvcDogMTJycHg7XG4gIGRpc3BsYXk6IGZsZXg7XG4gIGZsZXgtd3JhcDogd3JhcDsgfVxuICAud2lubmVyLWxpc3QgLndpbm5lci1pdGVtIHtcbiAgICB3aWR0aDogODBycHg7XG4gICAgaGVpZ2h0OiA4MHJweDtcbiAgICBib3JkZXItcmFkaXVzOiA4MHJweDtcbiAgICBvdmVyZmxvdzogaGlkZGVuO1xuICAgIHBvc2l0aW9uOiByZWxhdGl2ZTtcbiAgICBtYXJnaW4tcmlnaHQ6IDIxcnB4O1xuICAgIG1hcmdpbi1ib3R0b206IDIxcnB4OyB9XG4gICAgLndpbm5lci1saXN0IC53aW5uZXItaXRlbSBpbWFnZSB7XG4gICAgICBtYXgtd2lkdGg6IDgwcnB4O1xuICAgICAgbWF4LWhlaWdodDogODBycHg7XG4gICAgICBtaW4td2lkdGg6IDgwcnB4O1xuICAgICAgbWluLWhlaWdodDogODBycHg7XG4gICAgICBib3JkZXI6IG5vbmU7IH1cbiAgICAud2lubmVyLWxpc3QgLndpbm5lci1pdGVtIC5yZWQtdGFnIHtcbiAgICAgIGRpc3BsYXk6IGlubGluZS1ibG9jaztcbiAgICAgIGhlaWdodDogMzBycHg7XG4gICAgICB3aWR0aDogMTAwJTtcbiAgICAgIGxpbmUtaGVpZ2h0OiAzMHJweDtcbiAgICAgIGNvbG9yOiAjZmZmO1xuICAgICAgcG9zaXRpb246IGFic29sdXRlO1xuICAgICAgYm90dG9tOiAwO1xuICAgICAgbGVmdDogMDtcbiAgICAgIGJhY2tncm91bmQtY29sb3I6ICNmZjBlNDk7XG4gICAgICB0ZXh0LWFsaWduOiBjZW50ZXI7XG4gICAgICBmb250LXNpemU6IDE4cnB4OyB9XG4gIC53aW5uZXItbGlzdCBsaTpudGgtY2hpbGQoN24pIC53aW5uZXItaXRlbSB7XG4gICAgbWFyZ2luLXJpZ2h0OiAwOyB9XG5cbi5leHBsYWluLWltYWdlIC5waG90b3Mge1xuICB3aWR0aDogMTAwJTtcbiAgaGVpZ2h0OiAwO1xuICBwYWRkaW5nLWJvdHRvbTogMTAwJTtcbiAgb3ZlcmZsb3c6IGhpZGRlbjtcbiAgYmFja2dyb3VuZC1wb3NpdGlvbjogY2VudGVyIGNlbnRlcjtcbiAgYmFja2dyb3VuZC1yZXBlYXQ6IG5vLXJlcGVhdDtcbiAgYmFja2dyb3VuZC1zaXplOiBjb3ZlcjsgfVxuXG4uam9pbi1saXN0IHtcbiAgZGlzcGxheTogZmxleDtcbiAgZmxleC13cmFwOiBub3dyYXA7IH1cbiAgLmpvaW4tbGlzdCBsaSB7XG4gICAgbWFyZ2luLWxlZnQ6IC0xMnJweDsgfVxuICAgIC5qb2luLWxpc3QgbGkgLmpvaW4taXRlbSB7XG4gICAgICBib3JkZXItcmFkaXVzOiA4MHJweDtcbiAgICAgIG92ZXJmbG93OiBoaWRkZW47IH1cbiAgICAgIC5qb2luLWxpc3QgbGkgLmpvaW4taXRlbSBpbWFnZSB7XG4gICAgICAgIHdpZHRoOiA4MHJweDtcbiAgICAgICAgaGVpZ2h0OiA4MHJweDsgfVxuICAuam9pbi1saXN0IGxpOmZpcnN0LWNoaWxkIHtcbiAgICBtYXJnaW4tbGVmdDogMDsgfVxuXG4uam9pbi1udW0ge1xuICB0ZXh0LWFsaWduOiBjZW50ZXI7XG4gIGNvbG9yOiAjOTk5O1xuICBmb250LXNpemU6IDI0cnB4O1xuICBtYXJnaW4tdG9wOiAyNHJweDsgfVxuXG4uZml4LWl0ZW0ge1xuICB3aWR0aDogMTAwJTtcbiAgcG9zaXRpb246IGZpeGVkO1xuICBib3R0b206IDA7XG4gIGxlZnQ6IDA7XG4gIHBhZGRpbmc6IDE2cnB4IDMycnB4O1xuICBiYWNrZ3JvdW5kLWNvbG9yOiAjZmZmO1xuICBib3gtc2hhZG93OiAwIDAgMTZycHggMCByZ2JhKDAsIDAsIDAsIDAuMDgpO1xuICBkaXNwbGF5OiBmbGV4O1xuICBqdXN0aWZ5LWNvbnRlbnQ6IHNwYWNlLWJldHdlZW47XG4gIGFsaWduLWl0ZW1zOiBjZW50ZXI7IH1cbiAgLmZpeC1pdGVtIC50aW1lIHtcbiAgICBsaW5lLWhlaWdodDogMzVycHg7IH1cbiAgICAuZml4LWl0ZW0gLnRpbWUgLmJsYWNrLWl0ZW0ge1xuICAgICAgZm9udC1zaXplOiAyNnJweDsgfVxuICAgIC5maXgtaXRlbSAudGltZSAuZ3JheS1pdGVtIHtcbiAgICAgIGZvbnQtc2l6ZTogMjRycHg7XG4gICAgICBjb2xvcjogIzk5OTtcbiAgICAgIHdpZHRoOiAyMjBycHg7XG4gICAgICBoZWlnaHQ6IDM1cnB4OyB9XG4gIC5maXgtaXRlbSAuYnRuIHtcbiAgICB3aWR0aDogNDI4cnB4O1xuICAgIGhlaWdodDogODBycHg7XG4gICAgbGluZS1oZWlnaHQ6IDgwcnB4O1xuICAgIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgICBiYWNrZ3JvdW5kLWNvbG9yOiAjZmYwZTQ5O1xuICAgIGNvbG9yOiAjZmZmO1xuICAgIGJvcmRlci1yYWRpdXM6IDQ0cnB4O1xuICAgIGZvbnQtc2l6ZTogMzJycHg7IH1cbiJdfQ== */
</style>
