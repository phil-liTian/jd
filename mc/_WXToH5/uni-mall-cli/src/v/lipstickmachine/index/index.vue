/* eslint-disable prettier/prettier */
<template>
  <view>
    <mc-head :title="'口红机'" backgroundValue="rgba(255,255,255,0)" capsuletype="tint"></mc-head>

    <view :style="wrapStyle" class="page-all">
      <!-- 规则 -->
      <view class="rule-main" :style="wrapStyle" @tap="showRule">
        <view class="rule">规则</view>
      </view>

      <!-- 内容 -->
      <!-- #ifdef MP-ALIPAY -->
      <view class="alipay-height"></view>
      <!-- #endif  -->
      <!-- #ifdef H5 -->
      <view class="alipay-height"></view>
      <!-- #endif  -->
      <view class="main-content">
        <view class="no-data" v-if="dataList.length == 0">暂无活动数据</view>
        <!-- 头部 -->
        <view class="head" v-if="isLogin">
          <view class="head-left">
            <view class="head-img"><image class="img" :src="userInfo.Avatar"></image></view>
            <view class="head-left-text"
              >我的{{ jifen }}：<text class="f1">{{ userInfo.Bonus ? userInfo.Bonus : '0' }}</text> {{ jifen }}</view
            >
          </view>
          <view class="head-right" @tap="gotoPage" :data-url="winningListUrl">
            <image class="right-img" src="https://i1.mallcoo.cn/sp_mall/6cm62fd5-d665-41c5-8b0a-5bd498a16b1c.png"></image>
            我的中奖
          </view>
        </view>
        <view class="list-content">
          <!-- 选项 -->
          <view class="select">
            <view class="select-btn" @tap="showType">
              <view>奖品列表</view>
              <view :class="typeStatus ? 'iconjiantou-copy-copy-copy' : 'iconjiantou-copy-copy'"></view>
            </view>

            <view class="select-btn select-btn-type-2" @tap="changePoint">
              <view>闯关{{ jifen }}</view>
              <view class="iconfont-parent">
                <view class="icon-img">
                  <image src="https://i1.mallcoo.cn/sp_mall/67mc6497-d0ed-4fc5-8011-f2b98467c82e.png"></image>
                </view>
                <view class="icon-img">
                  <image src="https://i1.mallcoo.cn/sp_mall/66m26256-ea4c-4bb7-836c-5e634b6b4d4f.png"></image>
                </view>
              </view>
            </view>

            <view class="select-btn select-btn-type-2" @tap="changePeople">
              <view>参与人数</view>
              <view class="iconfont-parent">
                <view class="icon-img">
                  <image src="https://i1.mallcoo.cn/sp_mall/67mc6497-d0ed-4fc5-8011-f2b98467c82e.png"></image>
                </view>
                <view class="icon-img">
                  <image src="https://i1.mallcoo.cn/sp_mall/66m26256-ea4c-4bb7-836c-5e634b6b4d4f.png"></image>
                </view>
              </view>
            </view>
          </view>
          <!-- 奖品分类 -->
          <view class="list-type" :style="'display: ' + (typeStatus ? 'block' : 'none')">
            <view :class="'list-li ' + (formObj.PrizeType ? '' : 'active')" @tap="changeSelect" data-select="0">全部</view>
            <view :class="'list-li ' + (formObj.PrizeType == 1 ? 'active' : '')" @tap="changeSelect" data-select="1">实物奖品</view>
            <view :class="'list-li ' + (formObj.PrizeType == 2 ? 'active' : '')" @tap="changeSelect" data-select="2">虚拟奖品</view>
            <view :class="'list-li ' + (formObj.PrizeType == 3 ? 'active' : '')" @tap="changeSelect" data-select="3">券</view>
            <view :class="'list-li ' + (formObj.PrizeType == 4 ? 'active' : '')" @tap="changeSelect" data-select="4">积分</view>
          </view>
        </view>

        <!-- 奖品列表 -->
        <view class="price-list">
          <!-- 蒙层 -->
          <view class="mongolia" @tap="showType" :style="'display: ' + (typeStatus ? 'block' : 'none')"></view>
          <view v-for="(item, index) in dataList" :key="index" class="price-li" :style="index == dataList.length - 1 ? 'border:none' : ''">
            <view class="left-img">
              <image :src="item.Photo"></image>
            </view>
            <view class="list-right">
              <view class="list-title">{{ item.Name }}</view>
              <view class="list-tag" v-if="item.FreeCountByDay > 0">每天前{{ item.FreeCountByDay }}次免费</view>
              <view class="list-price">
                <view>
                  <text class="price-f1">{{ item.Bonus }}</text
                  >{{ jifen }}/次
                  <text v-if="item.Price" class="original-price">{{ item.Price }}元</text>
                </view>
                <view class="btn" @tap="startGame" :data-index="index">
                  <view class="people-num">{{ item.InitCount }}人在玩</view>
                  <view>开始游戏</view>
                  <view class="btn-jian">></view>
                </view>
              </view>
            </view>
          </view>
          <view class="is-all" v-if="isAll && dataList.length != 0">以上为全部</view>
        </view>
      </view>
    </view>
    <!-- 退出口红机 -->
    <mc-game-alert v-if="false">
      <view class="content">
        <view class="expression"><image class="expression-img" src="http://iph.href.lu/80x80"></image></view>
        <view class="pop-text">确认要退出口红机吗？</view>
        <!-- 按钮 -->
        <view :class="'game-btn animated ' + (ab ? 'swing' : 'swing')">
          <view class="io"></view>
          <view class="icon"><image class="img" src="https://i1.mallcoo.cn/sp_mall/61l5yfb0-5d9c-4858-b025-772d6dc640c0.png"></image></view>
          <view class="btn-text">继续游戏夺奖</view>
        </view>
        <view class="btn-back">退出口红机</view>
      </view>
    </mc-game-alert>
    <!-- <view class=""  bindtap='_click'>点击</view> -->
    <mc-alert :isShow="ruleStatus">
      <view class="rule-content">
        <view class="rule-title">规则</view>
        <view class="rule-text">
          <mc-richtext class="xheditorReset" :text="ruleText"></mc-richtext>
        </view>
        <view class="rule-btn" @tap="showRule">知道了</view>
      </view>
    </mc-alert>
  </view>
</template>

<script>
  import mcHead from '../../../components/mc-head/mc-head'
  import mcRichtext from '../../../components/mc-richtext/mc-richtext'

  export default {
    data() {
      return {
        title: '我的中奖',
        isShowModal: true,
        ab: false,
        typeStatus: false,
        userInfo: {
          Avatar: '',
          Bonus: '',
        },
        formObj: {
          PrizeType: '',
          BonusSort: '',
          CountSort: '',
          PageSize: 10,
          PageIndex: 1,
        },
        dataList: [],
        isAll: false,
        winningListUrl: '/v/lipstickmachine/winninglist/index?LotteryType=2',
        ruleStatus: false,
        ruleText: '',
        jifen: this.$store.state.base.ext.jifen,
        isLogin: true,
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
      this.isLogin = this.$common.isLogin()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.getList()
      this.getConfig()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getPersonInfo()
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
    onPullDownRefresh: function () {
      this.formObj = {
        PrizeType: '',
        BonusSort: '',
        CountSort: '',
        PageSize: 10,
        PageIndex: 1,
      }
      this.dataList = []
      this.getList()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      if (!this.loading && !this.isAll) {
        this.formObj.PageIndex++
        this.getList()
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function (res) {
      return this.shareData
    },
    methods: {
      _click() {
        this.ab = !this.ab
      },

      setData(data) {
        // Object.keys(data).forEach
      },

      showRule() {
        this.ruleStatus = !this.ruleStatus
      },

      showType() {
        this.typeStatus = !this.typeStatus
      },

      getPersonInfo() {
        if (!this.$common.isLogin()) {
          return
        }

        const that = this
        const data = {
          MallId: this.$store.state.base.mid,
        }
        this.$axios({
          url: 'api/user/user/GetUserAndMallCard',
          data,
        }).then((res) => {
          if (res.d) {
            var userInfo = res.d

            if (this.$common.isNullOrEmpty(userInfo.Avatar)) {
              userInfo.Avatar = 'https://i1.mallcoo.cn/mc/56465fb0-7d5f-4940-bb9e-a09cb3002f0b_158x159_0_0_80.jpg'
            } else if (userInfo.Avatar.indexOf('http') < 0) {
              userInfo.Avatar = 'https://i1.mallcoo.cn/' + userInfo.Avatar.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')
            }
            that.userInfo = userInfo
          }
        })
      },

      //获取商场的全局配置
      getConfig() {
        var that = this
        const data = {
          MallId: this.$store.state.base.mid,
        }
        this.$axios({
          url: 'api/fun/Lottery/V1/Lipstic/GetLSConfig',
          data,
        }).then((res) => {
          if (res.d) {
            that.ruleText = res.d.RuleDesc
            that.shareObj = res.d.WeixinRelay
            // 动态设置分享数据
            this.shareData = Object.assign(
              {},
              {
                title: this.shareObj.Title || '',
                path: '/v/index/index?url=' + encodeURIComponent('/v/lipstickmachine/index/index'),
                imageUrl: this.shareObj.Photo ? this.$common.formatImgUrl(this.shareObj.Photo) : '',
              }
            )
          }
        })
      },

      getList() {
        const that = this
        that.loading = true
        uni.showLoading({
          title: '加载中',
        })
        const data = {
          MallId: this.$store.state.base.mid,
          ...this.formObj,
        }
        this.$axios({
          url: 'api/fun/Lottery/V1/Lipstic/GetList',
          data,
        })
          .then((res) => {
            uni.stopPullDownRefresh()
            that.loading = false
            // var arr = []

            if (res.d.DataList.length < 10) {
              that.isAll = true
            }

            if (res.d) {
              that.dataList = [...that.dataList, ...that.handleData(res.d.DataList)]
            }

            uni.hideLoading()
          })
          .catch((res) => {
            that.loading = false
            uni.hideLoading()
          })
      },

      handleData(data) {
        if (data.length > 0) {
          data = data.map((item) => {
            item.Photo = this.$common.formatImgUrl(item.Photo)
            return item
          })
        }

        return data
      },

      startGame({
        currentTarget: {
          dataset: { index },
        },
      }) {
        const obj = this.dataList[index]
        this.$common.goRoutePage({
          url: '/v/lipstickmachine/webview/index',
          query: {
            ID: obj.ID,
            points: this.userInfo.Bonus || '0',
          },
        })
      },

      //选择不同的分类
      changeSelect({
        currentTarget: {
          dataset: { select },
        },
      }) {
        this.formObj.PrizeType = parseInt(select) ? select : ''
        this.dataList = []
        this.showType()
        this.formObj.PageIndex = 1
        this.getList()
      },

      //
      changePeople() {
        this.formObj.CountSort = !this.formObj.CountSort || this.formObj.CountSort == 2 ? 1 : 2
        this.dataList = []
        this.formObj.PageIndex = 1
        this.formObj.BonusSort = ''
        this.getList()
      },

      changePoint() {
        this.formObj.BonusSort = !this.formObj.BonusSort || this.formObj.BonusSort == 2 ? 1 : 2
        this.dataList = []
        this.formObj.CountSort = ''
        this.formObj.PageIndex = 1
        this.getList()
      },

      cancelCallBack() {},

      confirmCallBack() {},

      gotoPage() {
        this.$common.goRoutePage({
          url: '/v/lipstickmachine/winninglist/index?LotteryType=2',
        })
      },
    },
  }
</script>
<style lang="scss">
  page {
    background-color: #f4f4f4;
  }
  .alipay-height {
    height: 100rpx;
  }
  .iconjiantou-copy-copy-copy {
    @include kxtriangle(top, 8rpx, #999, 2rpx);
    width: 13rpx;
    height: 13rpx;
    margin-left: 10rpx;
    margin-top: 5rpx;
  }
  .iconjiantou-copy-copy {
    @include kxtriangle(bottom, 8rpx, #999, 2rpx);
    width: 13rpx;
    height: 13rpx;
    margin-left: 10rpx;
  }

  .game-btn {
    background-image: linear-gradient(90deg, #ffd846 0%, #ffb800 100%);
    box-shadow: 0 8rpx 0 0 rgba(232, 147, 0, 0.84);
    border-radius: 44rpx;
    width: 400rpx;
    height: 88rpx;
    position: relative;
    display: flex;
    align-items: center;
    justify-content: center;
    margin-top: 64rpx;
  }

  .game-btn .io {
    opacity: 0.48;
    background-image: linear-gradient(80deg, #ffffff 0%, rgba(255, 255, 255, 0) 100%);
    border-radius: 100px 0 0 100rpx;
    width: 68rpx;
    height: 14rpx;
    position: absolute;
    top: 10rpx;
    left: 27rpx;
  }

  .game-btn .icon {
    width: 34rpx;
    height: 34rpx;
    margin-right: 25rpx;
  }

  .game-btn .icon .img {
    width: 100%;
    height: 100%;
  }

  .content {
    display: flex;
    flex-direction: column;
    align-items: center;
  }

  .btn-text {
    opacity: 0.93;
    font-family: PingFangSC-Semibold;
    font-size: 34rpx;
    color: #462403;
    letter-spacing: 0;
    text-align: center;
    line-height: 88rpx;
  }

  .pop-text {
    opacity: 0.9;
    font-family: PingFangSC-Semibold;
    font-size: 36rpx;
    color: #ffffff;
    letter-spacing: 1.12rpx;
    text-align: center;
    line-height: 36rpx;
    margin-top: 32rpx;
  }

  .expression {
    width: 80rpx;
    height: 80rpx;
    margin-top: 70rpx;
    border-radius: 50%;
    overflow: hidden;
  }

  .expression .expression-img {
    width: 100%;
    height: 100%;
  }

  .btn-back {
    font-family: PingFangSC-Semibold;
    font-size: 28rpx;
    color: #ffd846;
    letter-spacing: 0;
    text-align: center;
    line-height: 28rpx;
    margin-top: 48rpx;
    margin-bottom: 68rpx;
  }

  .page-all {
    width: 100%;
    min-height: 1500rpx;
    background: url('https://i1.mallcoo.cn/sp_mall/66lay960-c816-4af8-84f4-efc0b69d7374.png') no-repeat;
    background-size: 100% auto;
  }

  .page-all .rule-main {
    position: absolute;
    right: 0;
    top: 151rpx;
  }

  .page-all .rule {
    opacity: 0.9;
    background-image: linear-gradient(138deg, #f78f00 1%, #f72a9d 49%, #ff2b5c 100%);
    box-shadow: 0 4rpx 24rpx 0 rgba(225, 16, 13, 0.92);
    border-radius: 16rpx 0 0 16rpx;
    width: 48rpx;
    height: 88rpx;
    font-family: PingFangSC-Medium;
    font-size: 22rpx;
    color: #ffeccc;
    letter-spacing: 10rpx;
    text-align: right;
    line-height: 30rpx;
    text-shadow: 0 4rpx 16rpx rgba(239, 27, 20, 0.83);
    padding-top: 14rpx;
  }

  .main-content {
    width: 702rpx;
    min-height: 800rpx;
    background: #fff;
    box-shadow: 0 4rpx 24rpx 0 rgba(184, 139, 159, 0.13);
    border-radius: 12rpx;
    margin-top: 295rpx;
    margin-left: 24rpx;
    position: relative;
    display: inline-block;
  }

  .main-content .head {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-top: -32rpx;
  }

  .main-content .head .head-left {
    min-width: 302rpx;
    padding: 0 16rpx;
    height: 64rpx;
    font-family: PingFangSC-Medium;
    font-size: 26rpx;
    color: #ff0e49;
    letter-spacing: 0;
    line-height: 64rpx;
    background: #ffe3ea;
    box-shadow: 0 4rpx 24rpx 0 rgba(184, 139, 159, 0.13);
    border-radius: 12rpx;
    display: flex;
    justify-content: center;
    align-items: center;
    position: relative;
    margin-left: 32rpx;
  }

  .main-content .head .head-left .head-left-text {
    vertical-align: middle;
    padding-left: 32rpx;
  }

  .main-content .head .head-left .f1 {
    font-family: DINAlternate-Bold;
    font-size: 36rpx;
    color: #ff0e49;
    letter-spacing: 0;
    line-height: 64rpx;
  }

  .main-content .head .head-left .head-img {
    width: 64rpx;
    height: 64rpx;
    position: absolute;
    left: -32rpx;
    top: 0;
  }

  .main-content .head .head-left .head-img .img {
    width: 100%;
    height: 100%;
    border-radius: 50%;
  }

  .main-content .head .head-right {
    display: flex;
    justify-content: center;
    align-items: center;
    background: #ffffff;
    box-shadow: 0 4rpx 24rpx 0 rgba(179, 31, 98, 0.13);
    border-radius: 100rpx 32rpx 0 100rpx;
    width: 177rpx;
    height: 64rpx;
    font-family: PingFangSC-Semibold;
    font-size: 24rpx;
    color: #ff0e49;
    letter-spacing: 0;
    line-height: 64rpx;
  }

  .main-content .head .head-right .right-img {
    width: 24rpx;
    height: 24rpx;
    margin-right: 8rpx;
  }

  .main-content .list-content {
    border-radius: 0 0 32rpx 32rpx;
    padding-bottom: 10rpx;
    position: relative;
  }

  .main-content .list-content .select {
    display: flex;
    margin-top: 40rpx;
    padding: 0 24rpx;
  }

  .main-content .list-content .select .select-btn {
    background: #f4f4f4;
    border-radius: 28rpx;
    width: 168rpx;
    height: 56rpx;
    line-height: 56rpx;
    text-align: center;
    margin-right: 24rpx;
    display: flex;
    justify-content: center;
    align-items: center;
  }

  .main-content .list-content .select .select-btn .iconfont {
    font-size: 18rpx;
    margin-left: 5rpx;
  }

  .main-content .list-content .select .select-btn .iconfont-parent {
    display: flex;
    flex-direction: column;
  }

  .main-content .list-content .select .select-btn .iconfont-parent .icon-img {
    width: 16rpx;
    height: 16rpx;
    padding-left: 5rpx;
    padding-right: 5rpx;
    box-sizing: content-box;
  }

  .main-content .list-content .select .select-btn .iconfont-parent .icon-img image {
    width: 100%;
    height: 100%;
  }

  .price-list {
    position: relative;
    padding: 0 24rpx;
  }

  .price-list .mongolia {
    width: 100%;
    height: 100%;
    background: rgba(0, 0, 0, 0.4);
    position: absolute;
    left: 0;
    top: 0;
    min-height: 800rpx;
  }

  .price-list .price-li {
    display: flex;
    align-items: center;
    padding-bottom: 40rpx;
    border-bottom: 1px solid #eee;
    padding-top: 40rpx;
  }

  .price-list .price-li:last-child {
    border: none;
  }

  .price-list .left-img {
    flex: 0 0 180rpx;
    width: 180rpx;
    height: 180rpx;
    border-radius: 21.33rpx;
    overflow: hidden;
    margin-right: 24rpx;
  }

  .price-list .left-img image {
    width: 100%;
    height: 100%;
  }

  .list-right {
    flex: 1;
  }

  .list-right .list-title {
    font-family: PingFangSC-Regular;
    font-size: 30rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 30rpx;
  }

  .list-right .list-tag {
    border: 1px solid #f76a49;
    border-radius: 4px;
    padding: 4rpx 10rpx;
    margin-top: 12rpx;
    display: inline-block;
    color: #f76a49;
  }

  .list-right .list-price {
    display: flex;
    justify-content: space-between;
    align-items: center;
    font-family: PingFangSC-Semibold;
    font-size: 24rpx;
    color: #ff0e49;
    letter-spacing: 0;
    line-height: 24rpx;
    vertical-align: baseline;
    margin-top: 16rpx;
  }

  .list-right .list-price .original-price {
    font-family: DINAlternate-Bold;
    font-size: 24rpx;
    color: #999999;
    letter-spacing: 0;
    line-height: 24rpx;
    text-decoration: line-through;
    margin-left: 12rpx;
  }

  .list-right .list-price .price-f1 {
    font-family: DINAlternate-Bold;
    font-size: 40rpx;
    color: #ff0e49;
    letter-spacing: 0;
    line-height: 40rpx;
  }

  .list-right .btn {
    width: 168rpx;
    height: 56rpx;
    background-image: linear-gradient(90deg, #ff0e49 0%, #ff4609 100%);
    border-radius: 28rpx;
    font-family: PingFangSC-Semibold;
    font-size: 26rpx;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    line-height: 56rpx;
    display: flex;
    justify-content: center;
    align-items: center;
    position: relative;
  }

  .list-right .btn .btn-jian {
    width: 24rpx;
    height: 24rpx;
    font-size: 24rpx;
    line-height: 24rpx;
    border-radius: 50%;
    margin-left: 4rpx;
    background-image: linear-gradient(90deg, #ff2a05 0%, #f2003b 100%);
  }

  .list-type {
    z-index: 99;
    position: absolute;
    left: 0;
    top: 60rpx;
    width: 100%;
    overflow: auto;
    background: #fff;
    border-radius: 0 0 32rpx 32rpx;
    padding: 0 48rpx;
    padding-top: 48rpx;
  }

  .list-type .list-li {
    font-family: PingFangSC-Regular;
    font-size: 28rpx;
    color: #444444;
    letter-spacing: 0;
    line-height: 28rpx;
    margin-bottom: 56rpx;
  }

  .list-type .list-li.active {
    color: #ff0e49;
    font-family: PingFangSC-Semibold;
  }

  .is-all {
    text-align: center;
    padding: 20rpx;
  }

  .people-num {
    width: 100%;
    font-family: PingFangSC-Regular;
    font-size: 10px;
    color: #999999;
    letter-spacing: 0;
    text-align: center;
    line-height: 10px;
    position: absolute;
    top: -28rpx;
    left: 50%;
    transform: translateX(-50%);
  }

  .navbar {
    background: transparent !important;
  }

  .no-data {
    position: absolute;
    left: 50%;
    top: 50%;
    transform: translate(-50%, -50%);
  }

  .rule-content {
    width: 654rpx;
    min-height: 400rpx;
    background: #ffffff;
    border-radius: 32rpx;
    padding: 47rpx;
  }

  .rule-content .rule-title {
    font-family: PingFangSC-Medium;
    font-size: 32rpx;
    color: #444444;
    text-align: center;
  }

  .rule-content .rule-btn {
    background-image: linear-gradient(90deg, #f5a623 0%, #ff722b 100%);
    border-radius: 40rpx;
    width: 588rpx;
    height: 80rpx;
    font-family: PingFangSC-Regular;
    font-size: 32rpx;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    margin: 32rpx auto;
    margin-bottom: 0;
    line-height: 80rpx;
  }

  .rule-content .rule-text {
    min-height: 200rpx;
  }

  /*# sourceMappingURL=data:application/json;base64,eyJ2ZXJzaW9uIjozLCJzb3VyY2VzIjpbIiUzQ2lucHV0JTIwY3NzJTIwZmlDUFBOJTNFIl0sIm5hbWVzIjpbXSwibWFwcGluZ3MiOiJBQUFBLDBDQUEwQztBQUMxQztFQUNFLHlCQUF5QixFQUFFOztBQUU3QjtFQUNFLGtFQUFrRTtFQUNsRSw4Q0FBOEM7RUFDOUMsb0JBQW9CO0VBQ3BCLGFBQWE7RUFDYixhQUFhO0VBQ2Isa0JBQWtCO0VBQ2xCLGFBQWE7RUFDYixtQkFBbUI7RUFDbkIsdUJBQXVCO0VBQ3ZCLGlCQUFpQixFQUFFO0VBQ25CO0lBQ0UsYUFBYTtJQUNiLGlGQUFpRjtJQUNqRiwrQkFBK0I7SUFDL0IsWUFBWTtJQUNaLGFBQWE7SUFDYixrQkFBa0I7SUFDbEIsVUFBVTtJQUNWLFdBQVcsRUFBRTtFQUNmO0lBQ0UsWUFBWTtJQUNaLGFBQWE7SUFDYixtQkFBbUIsRUFBRTtJQUNyQjtNQUNFLFdBQVc7TUFDWCxZQUFZLEVBQUU7O0FBRXBCO0VBQ0UsYUFBYTtFQUNiLHNCQUFzQjtFQUN0QixtQkFBbUIsRUFBRTs7QUFFdkI7RUFDRSxhQUFhO0VBQ2IsZ0NBQWdDO0VBQ2hDLGdCQUFnQjtFQUNoQixjQUFjO0VBQ2QsaUJBQWlCO0VBQ2pCLGtCQUFrQjtFQUNsQixrQkFBa0IsRUFBRTs7QUFFdEI7RUFDRSxZQUFZO0VBQ1osZ0NBQWdDO0VBQ2hDLGdCQUFnQjtFQUNoQixjQUFjO0VBQ2QsdUJBQXVCO0VBQ3ZCLGtCQUFrQjtFQUNsQixrQkFBa0I7RUFDbEIsaUJBQWlCLEVBQUU7O0FBRXJCO0VBQ0UsWUFBWTtFQUNaLGFBQWE7RUFDYixpQkFBaUI7RUFDakIsa0JBQWtCO0VBQ2xCLGdCQUFnQixFQUFFO0VBQ2xCO0lBQ0UsV0FBVztJQUNYLFlBQVksRUFBRTs7QUFFbEI7RUFDRSxnQ0FBZ0M7RUFDaEMsZ0JBQWdCO0VBQ2hCLGNBQWM7RUFDZCxpQkFBaUI7RUFDakIsa0JBQWtCO0VBQ2xCLGtCQUFrQjtFQUNsQixpQkFBaUI7RUFDakIsb0JBQW9CLEVBQUU7O0FBRXhCO0VBQ0UsV0FBVztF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QUNFLCtCQUErQjtJQUMvQixnQkFBZ0I7SUFDaEIsY0FBYztJQUNkLGlCQUFpQjtJQUNqQixrQkFBa0I7SUFDbEIsb0JBQW9CLEVBQUU7SUFDdEI7TUFDRSxjQUFjO01BQ2QsZ0NBQWdDLEVBQUU7O0FBRXhDO0VBQ0Usa0JBQWtCO0VBQ2xCLGNBQWMsRUFBRTs7QUFFbEI7RUFDRSxXQUFXO0VBQ1gsK0JBQStCO0VBQy9CLGVBQWU7RUFDZixjQUFjO0VBQ2QsaUJBQWlCO0VBQ2pCLGtCQUFrQjtFQUNsQixpQkFBaUI7RUFDakIsa0JBQWtCO0VBQ2xCLFdBQVc7RUFDWCxTQUFTO0VBQ1QsMkJBQTJCLEVBQUU7O0FBRS9CO0VBQ0Usa0NBQWtDLEVBQUU7O0FBRXRDO0VBQ0Usa0JBQWtCO0VBQ2xCLFNBQVM7RUFDVCxRQUFRO0VBQ1IsZ0NBQWdDLEVBQUU7O0FBRXBDO0VBQ0UsYUFBYTtFQUNiLGtCQUFrQjtFQUNsQixtQkFBbUI7RUFDbkIsb0JBQW9CO0VBQ3BCLGNBQWMsRUFBRTtFQUNoQjtJQUNFLDhCQUE4QjtJQUM5QixnQkFBZ0I7SUFDaEIsY0FBYztJQUNkLGtCQUFrQixFQUFFO0VBQ3RCO0lBQ0Usa0VBQWtFO0lBQ2xFLG9CQUFvQjtJQUNwQixhQUFhO0lBQ2IsYUFBYTtJQUNiLCtCQUErQjtJQUMvQixnQkFBZ0I7SUFDaEIsY0FBYztJQUNkLGlCQUFpQjtJQUNqQixrQkFBa0I7SUFDbEIsa0JBQWtCO0lBQ2xCLGdCQUFnQjtJQUNoQixrQkFBa0IsRUFBRTtFQUN0QjtJQUNFLGtCQUFrQixFQUFFIiwiZmlsZSI6InRvLmNzcyIsInNvdXJjZXNDb250ZW50IjpbIkBpbXBvcnQgXCIuLi8uLi8uLi9zdGF0aWMvYXNzZXQvc21jZm9udF92MlwiO1xucGFnZSB7XG4gIGJhY2tncm91bmQtY29sb3I6ICNmNGY0ZjQ7IH1cblxuLmdhbWUtYnRuIHtcbiAgYmFja2dyb3VuZC1pbWFnZTogbGluZWFyLWdyYWRpZW50KDkwZGVnLCAjRkZEODQ2IDAlLCAjRkZCODAwIDEwMCUpO1xuICBib3gtc2hhZG93OiAwIDhycHggMCAwIHJnYmEoMjMyLCAxNDcsIDAsIDAuODQpO1xuICBib3JkZXItcmFkaXVzOiA0NHJweDtcbiAgd2lkdGg6IDQwMHJweDtcbiAgaGVpZ2h0OiA4OHJweDtcbiAgcG9zaXRpb246IHJlbGF0aXZlO1xuICBkaXNwbGF5OiBmbGV4O1xuICBhbGlnbi1pdGVtczogY2VudGVyO1xuICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcbiAgbWFyZ2luLXRvcDogNjRycHg7IH1cbiAgLmdhbWUtYnRuIC5pbyB7XG4gICAgb3BhY2l0eTogMC40ODtcbiAgICBiYWNrZ3JvdW5kLWltYWdlOiBsaW5lYXItZ3JhZGllbnQoODBkZWcsICNGRkZGRkYgMCUsIHJnYmEoMjU1LCAyNTUsIDI1NSwgMCkgMTAwJSk7XG4gICAgYm9yZGVyLXJhZGl1czogMTAwcHggMCAwIDEwMHJweDtcbiAgICB3aWR0aDogNjhycHg7XG4gICAgaGVpZ2h0OiAxNHJweDtcbiAgICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gICAgdG9wOiAxMHJweDtcbiAgICBsZWZ0OiAyN3JweDsgfVxuICAuZ2FtZS1idG4gLmljb24ge1xuICAgIHdpZHRoOiAzNHJweDtcbiAgICBoZWlnaHQ6IDM0cnB4O1xuICAgIG1hcmdpbi1yaWdodDogMjVycHg7IH1cbiAgICAuZ2FtZS1idG4gLmljb24gLmltZyB7XG4gICAgICB3aWR0aDogMTAwJTtcbiAgICAgIGhlaWdodDogMTAwJTsgfVxuXG4uY29udGVudCB7XG4gIGRpc3BsYXk6IGZsZXg7XG4gIGZsZXgtZGlyZWN0aW9uOiBjb2x1bW47XG4gIGFsaWduLWl0ZW1zOiBjZW50ZXI7IH1cblxuLmJ0bi10ZXh0IHtcbiAgb3BhY2l0eTogMC45MztcbiAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtU2VtaWJvbGQ7XG4gIGZvbnQtc2l6ZTogMzRycHg7XG4gIGNvbG9yOiAjNDYyNDAzO1xuICBsZXR0ZXItc3BhY2luZzogMDtcbiAgdGV4dC1hbGlnbjogY2VudGVyO1xuICBsaW5lLWhlaWdodDogODhycHg7IH1cblxuLnBvcC10ZXh0IHtcbiAgb3BhY2l0eTogMC45O1xuICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1TZW1pYm9sZDtcbiAgZm9udC1zaXplOiAzNnJweDtcbiAgY29sb3I6ICNGRkZGRkY7XG4gIGxldHRlci1zcGFjaW5nOiAxLjEycnB4O1xuICB0ZXh0LWFsaWduOiBjZW50ZXI7XG4gIGxpbmUtaGVpZ2h0OiAzNnJweDtcbiAgbWFyZ2luLXRvcDogMzJycHg7IH1cblxuLmV4cHJlc3Npb24ge1xuICB3aWR0aDogODBycHg7XG4gIGhlaWdodDogODBycHg7XG4gIG1hcmdpbi10b3A6IDcwcnB4O1xuICBib3JkZXItcmFkaXVzOiA1MCU7XG4gIG92ZXJmbG93OiBoaWRkZW47IH1cbiAgLmV4cHJlc3Npb24gLmV4cHJlc3Npb24taW1nIHtcbiAgICB3aWR0aDogMTAwJTtcbiAgICBoZWlnaHQ6IDEwMCU7IH1cblxuLmJ0bi1iYWNrIHtcbiAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtU2VtaWJvbGQ7XG4gIGZvbnQtc2l6ZTogMjhycHg7XG4gIGNvbG9yOiAjRkZEODQ2O1xuICBsZXR0ZXItc3BhY2luZzogMDtcbiAgdGV4dC1hbGlnbjogY2VudGVyO1xuICBsaW5lLWhlaWdodDogMjhycHg7XG4gIG1hcmdpbi10b3A6IDQ4cnB4O1xuICBtYXJnaW4tYm90dG9tOiA2OHJweDsgfVxuXG4ucGFnZS1hbGwge1xuICB3aWR0aDogMTAwJTtcbiAgbWluLWhlaWdodDogMTUwMHJweDtcbiAgYmFja2dyb3VuZDogdXJsKFwiaHR0cHM6Ly9pMS5tYWxsY29vLmNuL3NwX21hbGwvNjZsYXk5NjAtYzgxNi00YWY4LTg0ZjQtZWZjMGI2OWQ3Mzc0LnBuZ1wiKSBuby1yZXBlYXQ7XG4gIGJhY2tncm91bmQtc2l6ZTogMTAwJSBhdXRvOyB9XG4gIC5wYWdlLWFsbCAucnVsZS1tYWluIHtcbiAgICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gICAgcmlnaHQ6IDA7XG4gICAgdG9wOiAxNTFycHg7IH1cbiAgLnBhZ2UtYWxsIC5ydWxlIHtcbiAgICBvcGFjaXR5OiAwLjk7XG4gICAgYmFja2dyb3VuZC1pbWFnZTogbGluZWFyLWdyYWRpZW50KDEzOGRlZywgI0Y3OEYwMCAxJSwgI0Y3MkE5RCA0OSUsICNGRjJCNUMgMTAwJSk7XG4gICAgYm94LXNoYWRvdzogMCA0cnB4IDI0cnB4IDAgcmdiYSgyMjUsIDE2LCAxMywgMC45Mik7XG4gICAgYm9yZGVyLXJhZGl1czogMTZycHggMCAwIDE2cnB4O1xuICAgIHdpZHRoOiA0OHJweDtcbiAgICBoZWlnaHQ6IDg4cnB4O1xuICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLU1lZGl1bTtcbiAgICBmb250LXNpemU6IDIycnB4O1xuICAgIGNvbG9yOiAjRkZFQ0NDO1xuICAgIGxldHRlci1zcGFjaW5nOiAxMHJweDtcbiAgICB0ZXh0LWFsaWduOiByaWdodDtcbiAgICBsaW5lLWhlaWdodDogMzBycHg7XG4gICAgdGV4dC1zaGFkb3c6IDAgNHJweCAxNnJweCByZ2JhKDIzOSwgMjcsIDIwLCAwLjgzKTtcbiAgICBwYWRkaW5nLXRvcDogMTRycHg7IH1cblxuLm1haW4tY29udGVudCB7XG4gIHdpZHRoOiA3MDJycHg7XG4gIG1pbi1oZWlnaHQ6IDgwMHJweDtcbiAgYmFja2dyb3VuZDogI2ZmZjtcbiAgYm94LXNoYWRvdzogMCA0cnB4IDI0cnB4IDAgcmdiYSgxODQsIDEzOSwgMTU5LCAwLjEzKTtcbiAgYm9yZGVyLXJhZGl1czogMTJycHg7XG4gIG1hcmdpbi10b3A6IDI5NXJweDtcbiAgbWFyZ2luLWxlZnQ6IDI0cnB4O1xuICBwb3NpdGlvbjogcmVsYXRpdmU7XG4gIGRpc3BsYXk6IGlubGluZS1ibG9jazsgfVxuICAubWFpbi1jb250ZW50IC5oZWFkIHtcbiAgICBkaXNwbGF5OiBmbGV4O1xuICAgIGp1c3RpZnktY29udGVudDogc3BhY2UtYmV0d2VlbjtcbiAgICBhbGlnbi1pdGVtczogY2VudGVyO1xuICAgIG1hcmdpbi10b3A6IC0zMnJweDsgfVxuICAgIC5tYWluLWNvbnRlbnQgLmhlYWQgLmhlYWQtbGVmdCB7XG4gICAgICBtaW4td2lkdGg6IDMwMnJweDtcbiAgICAgIHBhZGRpbmc6IDAgMTZycHg7XG4gICAgICBoZWlnaHQ6IDY0cnB4O1xuICAgICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtTWVkaXVtO1xuICAgICAgZm9udC1zaXplOiAyNnJweDtcbiAgICAgIGNvbG9yOiAjRkYwRTQ5O1xuICAgICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgICBsaW5lLWhlaWdodDogNjRycHg7XG4gICAgICBiYWNrZ3JvdW5kOiAjRkZFM0VBO1xuICAgICAgYm94LXNoYWRvdzogMCA0cnB4IDI0cnB4IDAgcmdiYSgxODQsIDEzOSwgMTU5LCAwLjEzKTtcbiAgICAgIGJvcmRlci1yYWRpdXM6IDEycnB4O1xuICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xuICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcbiAgICAgIHBvc2l0aW9uOiByZWxhdGl2ZTtcbiAgICAgIG1hcmdpbi1sZWZ0OiAzMnJweDsgfVxuICAgICAgLm1haW4tY29udGVudCAuaGVhZCAuaGVhZC1sZWZ0IC5oZWFkLWxlZnQtdGV4dCB7XG4gICAgICAgIHZlcnRpY2FsLWFsaWduOiBtaWRkbGU7XG4gICAgICAgIHBhZGRpbmctbGVmdDogMzJycHg7IH1cbiAgICAgIC5tYWluLWNvbnRlbnQgLmhlYWQgLmhlYWQtbGVmdCAuZjEge1xuICAgICAgICBmb250LWZhbWlseTogRElOQWx0ZXJuYXRlLUJvbGQ7XG4gICAgICAgIGZvbnQtc2l6ZTogMzZycHg7XG4gICAgICAgIGNvbG9yOiAjRkYwRTQ5O1xuICAgICAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICAgICAgbGluZS1oZWlnaHQ6IDY0cnB4OyB9XG4gICAgICAubWFpbi1jb250ZW50IC5oZWFkIC5oZWFkLWxlZnQgLmhlYWQtaW1nIHtcbiAgICAgICAgd2lkdGg6IDY0cnB4O1xuICAgICAgICBoZWlnaHQ6IDY0cnB4O1xuICAgICAgICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gICAgICAgIGxlZnQ6IC0zMnJweDtcbiAgICAgICAgdG9wOiAwOyB9XG4gICAgICAgIC5tYWluLWNvbnRlbnQgLmhlYWQgLmhlYWQtbGVmdCAuaGVhZC1pbWcgLmltZyB7XG4gICAgICAgICAgd2lkdGg6IDEwMCU7XG4gICAgICAgICAgaGVpZ2h0OiAxMDAlO1xuICAgICAgICAgIGJvcmRlci1yYWRpdXM6IDUwJTsgfVxuICAgIC5tYWluLWNvbnRlbnQgLmhlYWQgLmhlYWQtcmlnaHQge1xuICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgIGp1c3RpZnktY29udGVudDogY2VudGVyO1xuICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjtcbiAgICAgIGJhY2tncm91bmQ6ICNGRkZGRkY7XG4gICAgICBib3gtc2hhZG93OiAwIDRycHggMjRycHggMCByZ2JhKDE3OSwgMzEsIDk4LCAwLjEzKTtcbiAgICAgIGJvcmRlci1yYWRpdXM6IDEwMHJweCAzMnJweCAwIDEwMHJweDtcbiAgICAgIHdpZHRoOiAxNzdycHg7XG4gICAgICBoZWlnaHQ6IDY0cnB4O1xuICAgICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtU2VtaWJvbGQ7XG4gICAgICBmb250LXNpemU6IDI0cnB4O1xuICAgICAgY29sb3I6ICNGRjBFNDk7XG4gICAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICAgIGxpbmUtaGVpZ2h0OiA2NHJweDsgfVxuICAgICAgLm1haW4tY29udGVudCAuaGVhZCAuaGVhZC1yaWdodCAucmlnaHQtaW1nIHtcbiAgICAgICAgd2lkdGg6IDI0cnB4O1xuICAgICAgICBoZWlnaHQ6IDI0cnB4O1xuICAgICAgICBtYXJnaW4tcmlnaHQ6IDhycHg7IH1cbiAgLm1haW4tY29udGVudCAubGlzdC1jb250ZW50IHtcbiAgICBib3JkZXItcmFkaXVzOiAwIDAgMzJycHggMzJycHg7XG4gICAgcGFkZGluZy1ib3R0b206IDEwcnB4O1xuICAgIHBvc2l0aW9uOiByZWxhdGl2ZTsgfVxuICAgIC5tYWluLWNvbnRlbnQgLmxpc3QtY29udGVudCAuc2VsZWN0IHtcbiAgICAgIGRpc3BsYXk6IGZsZXg7XG4gICAgICBtYXJnaW4tdG9wOiA0MHJweDtcbiAgICAgIHBhZGRpbmc6IDAgMjRycHg7IH1cbiAgICAgIC5tYWluLWNvbnRlbnQgLmxpc3QtY29udGVudCAuc2VsZWN0IC5zZWxlY3QtYnRuIHtcbiAgICAgICAgYmFja2dyb3VuZDogI0Y0RjRGNDtcbiAgICAgICAgYm9yZGVyLXJhZGl1czogMjhycHg7XG4gICAgICAgIHdpZHRoOiAxNjhycHg7XG4gICAgICAgIGhlaWdodDogNTZycHg7XG4gICAgICAgIGxpbmUtaGVpZ2h0OiA1NnJweDtcbiAgICAgICAgdGV4dC1hbGlnbjogY2VudGVyO1xuICAgICAgICBtYXJnaW4tcmlnaHQ6IDI0cnB4O1xuICAgICAgICBkaXNwbGF5OiBmbGV4O1xuICAgICAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcbiAgICAgICAgYWxpZ24taXRlbXM6IGNlbnRlcjsgfVxuICAgICAgICAubWFpbi1jb250ZW50IC5saXN0LWNvbnRlbnQgLnNlbGVjdCAuc2VsZWN0LWJ0biAuaWNvbmZvbnQge1xuICAgICAgICAgIGZvbnQtc2l6ZTogMThycHg7XG4gICAgICAgICAgbWFyZ2luLWxlZnQ6IDVycHg7IH1cbiAgICAgICAgLm1haW4tY29udGVudCAubGlzdC1jb250ZW50IC5zZWxlY3QgLnNlbGVjdC1idG4gLmljb25mb250LXBhcmVudCB7XG4gICAgICAgICAgZGlzcGxheTogZmxleDtcbiAgICAgICAgICBmbGV4LWRpcmVjdGlvbjogY29sdW1uOyB9XG4gICAgICAgICAgLm1haW4tY29udGVudCAubGlzdC1jb250ZW50IC5zZWxlY3QgLnNlbGVjdC1idG4gLmljb25mb250LXBhcmVudCAuaWNvbi1pbWcge1xuICAgICAgICAgICAgd2lkdGg6IDE2cnB4O1xuICAgICAgICAgICAgaGVpZ2h0OiAxNnJweDtcbiAgICAgICAgICAgIHBhZGRpbmctbGVmdDogNXJweDtcbiAgICAgICAgICAgIHBhZGRpbmctcmlnaHQ6IDVycHg7XG4gICAgICAgICAgICBib3gtc2l6aW5nOiBjb250ZW50LWJveDsgfVxuICAgICAgICAgICAgLm1haW4tY29udGVudCAubGlzdC1jb250ZW50IC5zZWxlY3QgLnNlbGVjdC1idG4gLmljb25mb250LXBhcmVudCAuaWNvbi1pbWcgaW1hZ2Uge1xuICAgICAgICAgICAgICB3aWR0aDogMTAwJTtcbiAgICAgICAgICAgICAgaGVpZ2h0OiAxMDAlOyB9XG5cbi5wcmljZS1saXN0IHtcbiAgcG9zaXRpb246IHJlbGF0aXZlO1xuICBwYWRkaW5nOiAwIDI0cnB4OyB9XG4gIC5wcmljZS1saXN0IC5tb25nb2xpYSB7XG4gICAgd2lkdGg6IDEwMCU7XG4gICAgaGVpZ2h0OiAxMDAlO1xuICAgIGJhY2tncm91bmQ6IHJnYmEoMCwgMCwgMCwgMC40KTtcbiAgICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gICAgbGVmdDogMDtcbiAgICB0b3A6IDA7XG4gICAgbWluLWhlaWdodDogODAwcnB4OyB9XG4gIC5wcmljZS1saXN0IC5wcmljZS1saSB7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBhbGlnbi1pdGVtczogY2VudGVyO1xuICAgIHBhZGRpbmctYm90dG9tOiA0MHJweDtcbiAgICBib3JkZXItYm90dG9tOiAxcHggc29saWQgI2VlZTtcbiAgICBwYWRkaW5nLXRvcDogNDBycHg7IH1cbiAgLnByaWNlLWxpc3QgLnByaWNlLWxpOmxhc3QtY2hpbGQge1xuICAgIGJvcmRlcjogbm9uZTsgfVxuICAucHJpY2UtbGlzdCAubGVmdC1pbWcge1xuICAgIGZsZXg6IDAgMCAxODBycHg7XG4gICAgd2lkdGg6IDE4MHJweDtcbiAgICBoZWlnaHQ6IDE4MHJweDtcbiAgICBib3JkZXItcmFkaXVzOiAyMS4zM3JweDtcbiAgICBvdmVyZmxvdzogaGlkZGVuO1xuICAgIG1hcmdpbi1yaWdodDogMjRycHg7IH1cbiAgICAucHJpY2UtbGlzdCAubGVmdC1pbWcgaW1hZ2Uge1xuICAgICAgd2lkdGg6IDEwMCU7XG4gICAgICBoZWlnaHQ6IDEwMCU7IH1cblxuLmxpc3QtcmlnaHQge1xuICBmbGV4OiAxOyB9XG4gIC5saXN0LXJpZ2h0IC5saXN0LXRpdGxlIHtcbiAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1SZWd1bGFyO1xuICAgIGZvbnQtc2l6ZTogMzBycHg7XG4gICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgbGluZS1oZWlnaHQ6IDMwcnB4OyB9XG4gIC5saXN0LXJpZ2h0IC5saXN0LXRhZyB7XG4gICAgYm9yZGVyOiAxcHggc29saWQgI0Y3NkE0OTtcbiAgICBib3JkZXItcmFkaXVzOiA0cHg7XG4gICAgcGFkZGluZzogNHJweCAxMHJweDtcbiAgICBtYXJnaW4tdG9wOiAxMnJweDtcbiAgICBkaXNwbGF5OiBpbmxpbmUtYmxvY2s7XG4gICAgY29sb3I6ICNGNzZBNDk7IH1cbiAgLmxpc3QtcmlnaHQgLmxpc3QtcHJpY2Uge1xuICAgIGRpc3BsYXk6IGZsZXg7XG4gICAganVzdGlmeS1jb250ZW50OiBzcGFjZS1iZXR3ZWVuO1xuICAgIGFsaWduLWl0ZW1zOiBjZW50ZXI7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtU2VtaWJvbGQ7XG4gICAgZm9udC1zaXplOiAyNHJweDtcbiAgICBjb2xvcjogI0ZGMEU0OTtcbiAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICBsaW5lLWhlaWdodDogMjRycHg7XG4gICAgdmVydGljYWwtYWxpZ246IGJhc2VsaW5lO1xuICAgIG1hcmdpbi10b3A6IDE2cnB4OyB9XG4gICAgLmxpc3QtcmlnaHQgLmxpc3QtcHJpY2UgLm9yaWdpbmFsLXByaWNlIHtcbiAgICAgIGZvbnQtZmFtaWx5OiBESU5BbHRlcm5hdGUtQm9sZDtcbiAgICAgIGZvbnQtc2l6ZTogMjRycHg7XG4gICAgICBjb2xvcjogIzk5OTk5OTtcbiAgICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgICAgbGluZS1oZWlnaHQ6IDI0cnB4O1xuICAgICAgdGV4dC1kZWNvcmF0aW9uOiBsaW5lLXRocm91Z2g7XG4gICAgICBtYXJnaW4tbGVmdDogMTJycHg7IH1cbiAgICAubGlzdC1yaWdodCAubGlzdC1wcmljZSAucHJpY2UtZjEge1xuICAgICAgZm9udC1mYW1pbHk6IERJTkFsdGVybmF0ZS1Cb2xkO1xuICAgICAgZm9udC1zaXplOiA0MHJweDtcbiAgICAgIGNvbG9yOiAjRkYwRTQ5O1xuICAgICAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gICAgICBsaW5lLWhlaWdodDogNDBycHg7IH1cbiAgLmxpc3QtcmlnaHQgLmJ0biB7XG4gICAgd2lkdGg6IDE2OHJweDtcbiAgICBoZWlnaHQ6IDU2cnB4O1xuICAgIGJhY2tncm91bmQtaW1hZ2U6IGxpbmVhci1ncmFkaWVudCg5MGRlZywgI0ZGMEU0OSAwJSwgI0ZGNDYwOSAxMDAlKTtcbiAgICBib3JkZXItcmFkaXVzOiAyOHJweDtcbiAgICBmb250LWZhbWlseTogUGluZ0ZhbmdTQy1TZW1pYm9sZDtcbiAgICBmb250LXNpemU6IDI2cnB4O1xuICAgIGNvbG9yOiAjRkZGRkZGO1xuICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgICBsaW5lLWhlaWdodDogNTZycHg7XG4gICAgZGlzcGxheTogZmxleDtcbiAgICBqdXN0aWZ5LWNvbnRlbnQ6IGNlbnRlcjtcbiAgICBhbGlnbi1pdGVtczogY2VudGVyO1xuICAgIHBvc2l0aW9uOiByZWxhdGl2ZTsgfVxuICAgIC5saXN0LXJpZ2h0IC5idG4gLmJ0bi1qaWFuIHtcbiAgICAgIHdpZHRoOiAyNHJweDtcbiAgICAgIGhlaWdodDogMjRycHg7XG4gICAgICBmb250LXNpemU6IDI0cnB4O1xuICAgICAgbGluZS1oZWlnaHQ6IDI0cnB4O1xuICAgICAgYm9yZGVyLXJhZGl1czogNTAlO1xuICAgICAgbWFyZ2luLWxlZnQ6IDRycHg7XG4gICAgICBiYWNrZ3JvdW5kLWltYWdlOiBsaW5lYXItZ3JhZGllbnQoOTBkZWcsICNGRjJBMDUgMCUsICNGMjAwM0IgMTAwJSk7IH1cblxuLmxpc3QtdHlwZSB7XG4gIHotaW5kZXg6IDk5O1xuICBwb3NpdGlvbjogYWJzb2x1dGU7XG4gIGxlZnQ6IDA7XG4gIHRvcDogNjBycHg7XG4gIHdpZHRoOiAxMDAlO1xuICBvdmVyZmxvdzogYXV0bztcbiAgYmFja2dyb3VuZDogI2ZmZjtcbiAgYm9yZGVyLXJhZGl1czogMCAwIDMycnB4IDMycnB4O1xuICBwYWRkaW5nOiAwIDQ4cnB4O1xuICBwYWRkaW5nLXRvcDogNDhycHg7IH1cbiAgLmxpc3QtdHlwZSAubGlzdC1saSB7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgICBmb250LXNpemU6IDI4cnB4O1xuICAgIGNvbG9yOiAjNDQ0NDQ0O1xuICAgIGxldHRlci1zcGFjaW5nOiAwO1xuICAgIGxpbmUtaGVpZ2h0OiAyOHJweDtcbiAgICBtYXJnaW4tYm90dG9tOiA1NnJweDsgfVxuICAgIC5saXN0LXR5cGUgLmxpc3QtbGkuYWN0aXZlIHtcbiAgICAgIGNvbG9yOiAjRkYwRTQ5O1xuICAgICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtU2VtaWJvbGQ7IH1cblxuLmlzLWFsbCB7XG4gIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgcGFkZGluZzogMjBycHg7IH1cblxuLnBlb3BsZS1udW0ge1xuICB3aWR0aDogMTAwJTtcbiAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtUmVndWxhcjtcbiAgZm9udC1zaXplOiAxMHB4O1xuICBjb2xvcjogIzk5OTk5OTtcbiAgbGV0dGVyLXNwYWNpbmc6IDA7XG4gIHRleHQtYWxpZ246IGNlbnRlcjtcbiAgbGluZS1oZWlnaHQ6IDEwcHg7XG4gIHBvc2l0aW9uOiBhYnNvbHV0ZTtcbiAgdG9wOiAtMjhycHg7XG4gIGxlZnQ6IDUwJTtcbiAgdHJhbnNmb3JtOiB0cmFuc2xhdGVYKC01MCUpOyB9XG5cbi5uYXZiYXIge1xuICBiYWNrZ3JvdW5kOiB0cmFuc3BhcmVudCAhaW1wb3J0YW50OyB9XG5cbi5uby1kYXRhIHtcbiAgcG9zaXRpb246IGFic29sdXRlO1xuICBsZWZ0OiA1MCU7XG4gIHRvcDogNTAlO1xuICB0cmFuc2Zvcm06IHRyYW5zbGF0ZSgtNTAlLCAtNTAlKTsgfVxuXG4ucnVsZS1jb250ZW50IHtcbiAgd2lkdGg6IDY1NHJweDtcbiAgbWluLWhlaWdodDogNDAwcnB4O1xuICBiYWNrZ3JvdW5kOiAjRkZGRkZGO1xuICBib3JkZXItcmFkaXVzOiAzMnJweDtcbiAgcGFkZGluZzogNDdycHg7IH1cbiAgLnJ1bGUtY29udGVudCAucnVsZS10aXRsZSB7XG4gICAgZm9udC1mYW1pbHk6IFBpbmdGYW5nU0MtTWVkaXVtO1xuICAgIGZvbnQtc2l6ZTogMzJycHg7XG4gICAgY29sb3I6ICM0NDQ0NDQ7XG4gICAgdGV4dC1hbGlnbjogY2VudGVyOyB9XG4gIC5ydWxlLWNvbnRlbnQgLnJ1bGUtYnRuIHtcbiAgICBiYWNrZ3JvdW5kLWltYWdlOiBsaW5lYXItZ3JhZGllbnQoOTBkZWcsICNGNUE2MjMgMCUsICNGRjcyMkIgMTAwJSk7XG4gICAgYm9yZGVyLXJhZGl1czogNDBycHg7XG4gICAgd2lkdGg6IDU4OHJweDtcbiAgICBoZWlnaHQ6IDgwcnB4O1xuICAgIGZvbnQtZmFtaWx5OiBQaW5nRmFuZ1NDLVJlZ3VsYXI7XG4gICAgZm9udC1zaXplOiAzMnJweDtcbiAgICBjb2xvcjogI0ZGRkZGRjtcbiAgICBsZXR0ZXItc3BhY2luZzogMDtcbiAgICB0ZXh0LWFsaWduOiBjZW50ZXI7XG4gICAgbWFyZ2luOiAzMnJweCBhdXRvO1xuICAgIG1hcmdpbi1ib3R0b206IDA7XG4gICAgbGluZS1oZWlnaHQ6IDgwcnB4OyB9XG4gIC5ydWxlLWNvbnRlbnQgLnJ1bGUtdGV4dCB7XG4gICAgbWluLWhlaWdodDogMjAwcnB4OyB9XG4iXX0= */
</style>
