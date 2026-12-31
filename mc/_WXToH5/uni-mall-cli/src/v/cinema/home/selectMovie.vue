<template>
  <view>
    <mc-head :title="pageTitle" homeurl="123" backdelta="1"></mc-head>
    <view class="selectMovie pagebottom190" :style="wrapStyle">
      <view class="head dis_flex">
        <view class="head-l" @tap="gotoMap">
          <view class="title-wrap">
            <view class="title">{{ title }}</view>
            <view class="order-link-btn" @tap="gotoPage" :data-url="myOrderUrl">我的订单</view>
          </view>
          <view class="address ellipsis">{{ address }}</view>
        </view>
        <!-- <view class="righticon" wx:if='{{_hasMap}}'></view> -->
      </view>
      <block v-if="!status">
        <view class="loadingbox">
          <image src="https://i1.mallcoo.cn/sp_mall/71ucr34b-8619-438d-9dd5-94024c32d9ee.gif" mode="widthFix"></image>
          正在获取影片中...
        </view>
      </block>
      <block v-if="status">
        <view class="movies">
          <view class="movie-list">
            <!-- <view class="bgimg" style="background:url({movieData.dayList[currentItem].pic}) no-repeat;background-size: 100%"></view> -->
            <image :src="movieData.dayList[currentItem].pic" class="bgimg"></image>
            <swiper
              :current="currentItem"
              :indicator-dots="false"
              duration="10"
              easing-function="linear"
              :previous-margin="platform === 'mp-alipay' ? '142rpx' : '285rpx'"
              :next-margin="platform === 'mp-alipay' ? '142rpx' : '285rpx'"
              @change="bindchange"
              @animationfinish="bindanimationfinish"
              class="movie-list-banner"
            >
              <swiper-item v-for="(dayItem, idx) in movieData.dayList" :key="idx">
                <view :class="'banner-item ' + (currentItem == idx ? 'cur' : '')">
                  <image :src="dayItem.pic" class="slide-image" @click="selectItem" :data-itemidx="idx"></image>
                </view>
              </swiper-item>
            </swiper>
          </view>
          <view class="movie-name" @tap="gotoPage" :data-url="movieData.dayList[currentItem].filmDetailUrl">
            <view class="name">{{ movieData.dayList[currentItem].name }}</view>
            <view class="info">
              {{ movieData.dayList[currentItem].duration }}分钟 | {{ movieData.dayList[currentItem].filmTypes_Desc }} |
              {{ movieData.dayList[currentItem].cast_Desc }}
            </view>
          </view>
        </view>
        <view class="selectDay" v-if="isShowselectDay">
          <scroll-view scroll-x style="height: 90rpx" @scroll="dayhandle">
            <view class="dayList" :style="'width:' + 200 * movieData.playList.length + 'rpx;'">
              <block v-for="(item, idx) in movieData.playList" :key="idx">
                <view :class="'list-item ' + (currentDay == idx ? 'currentday' : '')" :data-dayidx="idx" @tap="selectDay">
                  {{ item.day }}
                </view>
              </block>
            </view>
          </scroll-view>
        </view>
        <view class="scenes">
          <view :class="'scene-top ' + (defaultAllowanceIsOpen || firstAllowanceIsOpen || memberAllowanceIsOpen ? '' : 'dis_none')" :style="showHui ? '' : 'max-height: 90rpx;overflow: hidden;'">
            <view class="tit dis_flex" @tap="switchHui">
              <view class="tehui">特惠</view>
              <view>{{ fisrtDiscount[0].tit }}</view>
              <view :class="'righticon ' + (showHui ? 'open' : '')"></view>
            </view>
            <view class="detail">
              <view class="hui-item">
                <view v-for="(item, index) in fisrtDiscount[0].con" :key="index" class="tips">{{ item }}</view>
              </view>
              <view v-for="(secItem, index) in secDiscount" :key="index" class="hui-item">
                <view class="item-h">{{ secItem.tit }}</view>
                <view v-for="(secConItem, secConIndex) in secItem.con" :key="secConIndex" class="item-p item-p2">{{ secConItem }}</view>
              </view>
            </view>
          </view>
          <view v-if="isLoading" style="width: 24px; height: 24px; margin: 45px auto">
            <image style="width: 24px; height: 24px" src="https://i1.mallcoo.cn/sp_mall/71ucr34b-8619-438d-9dd5-94024c32d9ee.gif"></image>
          </view>
          <block v-else>
            <view v-for="(payItem, idx) in movieData.playList" :key="idx" :class="'scene-list ' + (currentDay == idx ? '' : 'dis_none')">
              <block v-for="(dayItem, didx) in payItem.dayList" :key="didx">
                <view class="scene-item dis_flex" @tap="tapFilm" :data-fid="dayItem.filmId" :data-showid="dayItem.showId" :data-stoptime="dayItem.stopSellTime">
                  <view class="time">
                    {{ dayItem.showTime_Desc }}
                    <text>{{ dayItem.endTime_Desc }}{{ dayItem.endTime_Desc != '' ? '散场' : '' }}</text>
                  </view>
                  <view class="language">
                    {{ dayItem.showVersionType }}
                    <text>{{ dayItem.hallName }}</text>
                  </view>
                  <view class="price">
                    <view class="oldPrice" v-if="dayItem.price != dayItem.settlePrice">￥{{ dayItem.price }}</view>
                    <view class="oldPrice" v-else-if="didx == -1">￥{{ dayItem.price }}</view>
                    <view class="newPrice"
                      >￥<text>{{ dayItem.settlePrice }}</text
                      >{{ dayItem.isSupportArea ? '起' : '' }}</view
                    >
                  </view>
                  <view class="righticon"></view>
                  <view class="tips" v-if="isIntegral">{{ jifen }}抵扣</view>
                </view>
              </block>
              <block v-if="payItem.dayList.length == 0">
                <view class="font30 mart20" style="text-align: center">当前电影无排片计划</view>
              </block>
            </view>
            <block v-if="movieData.playList.length == 0">
              <view class="font30 mart20" style="text-align: center">当前电影无排片计划</view>
            </block>
          </block>
        </view>
      </block>
    </view>
    <!-- <mc-share :isShow="beginShare" @closeCB="closepal"></mc-share> -->
    <!-- 提示框 -->
    <mc-modal ref="mcModal"></mc-modal>
    <!-- <mc-confirm @confirmCallBack="confirmCallBack" @cancelCallBack="cancelCallBack" :isShow="isShow" :title="cTitle" :cancelText="cBtnCancel" :confirmText="cBtnCon" :isShowTitle="isShowTitle" :content="content" :btnType="btnType">
    </mc-confirm> -->
  </view>
</template>

<script>
  const util = require('../utils/util.js')
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        status: false,
        pageTitle: '影院详情',
        sid: 0,
        cid: 0,
        title: '',
        address: '',
        movieData: {
          dayList: [],
          playList: [],
        },
        currentItem: 0,
        currentDay: 0,
        showHui: false,
        laudCount: 0,
        //点赞数
        isCancel: false,
        //是否取消收藏，true：取消；false：收藏
        laudClass: '',
        //点赞高亮class
        cellectClass: '',
        //收藏高亮class
        beginShare: false,
        defaultAllowanceIsOpen: false,
        //是否有优惠
        firstAllowanceIsOpen: false,
        //是否有优惠
        memberAllowanceIsOpen: false,
        //是否有优惠
        fisrtDiscount: [
          {
            tit: '',
            con: [],
          },
        ],
        secDiscount: [],
        // _hasMap: false, //是否支持地图
        //isShow: false,
        cTitle: '',
        isShowTitle: false,
        cBtnCancel: '取消',
        cBtnCon: '确定',
        content: '',
        btnType: 1,
        isShowselectDay: false,
        myOrderUrl: '',
        isLoading: false,
        didx: '',
        jifen: '',
        isIntegral: false,
        wrapStyle: '',
        filmDetailUrl: '',
        commentListData: '',
      }
    },
    computed: {
      ...mapGetters(['mid', 'domain', 'ext', 'platform']),
    },
    components: {},
    props: {},
    onLoad: function () {
      const { SID } = this.$Route.query
      this.jifen = this.ext.jifen
      this.sid = SID || 0
      this.filmDetailUrl = `/v/cinema/home/detail`
      this.myOrderUrl = `/v/cinema/order/list?type=0`
      this.getCinemaConfig()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      const { SID } = this.$Route.query
      this.sid = SID || 0
      this.filmDetailUrl = `/v/cinema/home/detail`
      this.myOrderUrl = `/v/cinema/order/list?type=0`
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      const shareUrl = this.shareUrl
      return {
        path: shareUrl,
      }
    },
    methods: {
      showModalTips() {
        this.$showModal({
          name: 'mcModal',
          content: this.content,
          cancelText: this.cBtnCancel,
          confirmText: this.cBtnCon,
          showCancel: false,
          success: (res) => {
            if (res.confirm) {
              this.confirmCallBack()
            }
          },
        })
      },
      hideModalTips() {
        this.$hideModal({ name: 'mcModal' })
      },
      /**
       * 获取电影院配置
       */
      async getCinemaConfig() {
        const postData = {
          ShopID: this.sid,
          MallID: this.mid,
        }
        const res = await this.$axios({
          url: 'api/cinema/Cinema/GetCinemaConfig',
          data: postData,
        })
        if (res.m == 1) {
          const data = res.d
          this.cid = data.CinemaID
          this.title = data.ShopName || ''
          this.address = data.Position || ''
          this.getMvieData()
          this.getCinemaDiscount()
        } else {
          this.content = '请先配置影院相关信息'
          this.showModalTips()
          return
        }
      },

      gotoMap(e) {
        if (!this._hasMap) {
          return
        }
        const url = this._mapURL
        this.$common.goRoutePage({ url })
      },
      tapFilm(e) {
        const stopTime = e.currentTarget.dataset.stoptime
        const now = new Date()
        const showID = e.currentTarget.dataset.showid
        const fid = e.currentTarget.dataset.fid
        if (!this.$common.isNullOrEmpty(stopTime) && new Date(this.$common.dateFormat(stopTime, 'yyyy/MM/dd HH:mm:ss')) < now) {
          uni.showModal({
            title: '已停售',
            content: '该场次已停售，请选择其他场次',
            showCancel: false,
          })
          return
        }
        const url = 'v/cinema/home/seat'
        const query = {
          SID: this.sid,
          CID: this.cid,
          ShowID: encodeURIComponent(showID),
          FID: fid,
          title: encodeURIComponent(this.title),
        }
        this.$common.goRoutePage({ url, query })
      },

      /**
       * 获取电影院配置
       */
      async getCinemaDiscount() {
        const postData = {
          ShopID: this.sid,
          MallID: this.mid,
          isNeed: true,
        }
        const res = await this.$axios({
          url: 'api/cinema/Cinema/GetCinemaDiscount',
          data: postData,
        })

        if (res.m == 1) {
          const data = res.d
          const dList = []

          if (data.FirstAllowanceIsOpen) {
            dList.push({
              tit: `新用户首单购票立减${util.priceToYuan(data.FirstAllowance.Discount)}元`,
              con: [`${data.FirstAllowance.Desc}`],
            })
          }

          if (data.DefaultAllowanceIsOpen) {
            dList.push({
              tit: `购票立减${util.priceToYuan(data.DefaultAllowance.Discount)}元`,
              con: [`${data.DefaultAllowance.Desc}`],
            })
          }

          if (data.MemberAllowanceIsOpen) {
            const tit = `${data.MemberAllowance.Desc}` || '会员优惠特权'
            const con = []

            if (!data.MemberAllowance.IsUnify) {
              data.MemberAllowance.MemberGradeAllowance.forEach((item) => {
                if (item.Discount > 0) {
                  con.push(`${item.MemberLevel}会员享受：${util.priceToYuan(item.Discount)}元/每单`)
                }
              })
            } else {
              if (data.MemberAllowance.UnifyDiscount > 0) {
                con.push(`会员享受：${util.priceToYuan(data.MemberAllowance.UnifyDiscount)}元/每单`)
              }
            }

            if (data.PaidMemberDiscount > 0) {
              con.push(`付费会员享受：${util.priceToYuan(data.PaidMemberDiscount)}元/每单`)
            }

            dList.push({
              tit: tit,
              con: con,
            })
          }
          this.defaultAllowanceIsOpen = data.DefaultAllowanceIsOpen
          this.firstAllowanceIsOpen = data.FirstAllowanceIsOpen
          this.memberAllowanceIsOpen = data.MemberAllowanceIsOpen
          this.isIntegral = data.CinemaPayType == 2
          // 2为混合支付
          if (dList.length > 0) {
            this.fisrtDiscount = dList.slice(0, 1)
          }
          if (dList.length > 1) {
            this.secDiscount = dList.slice(1)
          }
        }
      },

      //获取电影列表
      async getMvieData() {
        const postData = {
          ShopID: this.sid,
          MallID: this.mid,
          CinemaID: this.cid,
        }
        const res = await this.$axios({
          url: 'api/cinema/Cinema/GetFilmList',
          data: postData,
        })

        if (res.m == 1) {
          if (res.d == null || res.d.length == 0) {
            this.content = '当前影院暂无电影上映'
            this.showModalTips()
            return
          }

          const data = res.d
          const payList = data.length > 0 && data[0].Plays != null && data[0].Plays.CinemaPlayList && data[0].Plays.CinemaPlayList != null ? data[0].Plays.CinemaPlayList : []
          data.forEach((x, i) => {
            x.filmTypes_Desc = util.getStrSplit(x.filmTypes)
            x.cast_Desc = util.getStrSplit(x.cast, ' ', 3)
            x.filmDetailUrl = `${this.filmDetailUrl}?CID=${this.cid}&FID=${x.filmId}`
          })
          this.status = true
          this.currentItem = 0
          this.$set(this.movieData, 'dayList', data)
          payList.forEach((x, i) => {
            x.dayList.forEach((y, iy) => {
              x.dayList[iy].showTime_Desc = util.showTimeFormat(y.showTime)
              x.dayList[iy].endTime_Desc = util.showTimeFormat(y.endTime)
            })
          })
          this.$set(this.movieData, 'playList', payList)
          this.isShowselectDay = payList.length > 0
        }
      },
      //获取单电影信息
      async getPlayList() {
        const fid = this.movieData.dayList[this.currentItem].filmId
        const postData = {
          FilmID: fid,
          MallID: this.mid,
          CinemaID: this.cid,
        }
        const res = await this.$axios({
          url: 'api/cinema/Cinema/GetPlayList',
          data: postData,
        })
        if (res.m == 1) {
          const data = res.d
          const payList = data != null && data.CinemaPlayList && data.CinemaPlayList != null ? data.CinemaPlayList : []
          payList.forEach((x, i) => {
            x.dayList.forEach((y, iy) => {
              x.dayList[iy].showTime_Desc = util.showTimeFormat(y.showTime)
              x.dayList[iy].endTime_Desc = util.showTimeFormat(y.endTime)
            })
          })
          this.isLoading = false
          this.currentDay = 0
          this.$set(this.movieData, 'playList', payList)
          this.isShowselectDay = payList.length > 0
        } else {
          this.isLoading = false
          this.currentDay = 0
          this.$set(this.movieData, 'playList', [])
          this.isShowselectDay = false
        }
      },
      bindanimationfinish: function (e) {
        const curidx = e.detail.current
        this.currentItem = curidx
        this.getPlayList()
      },
      bindchange: function (e) {
        this.isLoading = true
      },
      selectItem: function (e) {
        const curidx = e.currentTarget.dataset.itemidx
        if (curidx == this.currentItem) {
          const url = this.filmDetailUrl
          const query = {
            CID: this.cid,
            FID: this.movieData.dayList[this.currentItem].filmId,
          }
          this.$common.goRoutePage({ url, query })
          return
        }
        this.currentItem = curidx
        this.bindchange()
      },
      selectDay: function (e) {
        const curidx = e.currentTarget.dataset.dayidx
        this.currentDay = curidx
      },
      switchHui: function () {
        this.showHui = !this.showHui
      },
      //点击分享操作
      // shareThis: function () {
      //   if (Object.keys(this.movieData.dayList).length == 0) return
      //   this.beginShare = true
      // },
      // closepal: function () {
      //   this.beginShare = false
      // },
      //评论列表
      async commentList() {
        const postData = {
          RID: this.sid,
          MallID: this.mid,
          CommentType: 1,
        }
        const res = await this.$axios({
          url: 'api/home/Comment/GetList',
          data: postData,
        })
        if (res.d) {
          const result = res.d
          result.addCommentUrl = this.domain + 'a/home/' + this.mid + '/Comment/Add?rid=' + this.sid
          this.commentListData = result
        } else {
          console.log('errorCallback = ' + JSON.stringify(res))
        }
      },
      //点赞数
      async laudCountFun() {
        const postData = {
          RID: this.sid,
          MID: this.mid,
          Type: 1,
        }
        const res = await this.$axios({
          url: 'api/home/shop/IsLaud',
          data: postData,
        })

        var laudClass = ''
        if (res.d != null && res.d.IsLaud) {
          var laudClass = 'Siconv2-assist cur'
        }
        if (res.d != null) {
          var laudCount = '0'
          var count = res.d.LaudCount

          if (count > 0 && count < 1000) {
            laudCount = count
          } else if (count >= 1000) {
            laudCount = '999+'
          }
        }
        this.laudCount = laudCount
        this.laudClass = laudClass
      },
      //是否收藏
      async favourite() {
        const postData = {
          RID: this.sid,
          MID: this.mid,
          Type: 3,
        }
        const res = await this.$axios({
          url: 'api/home/shop/IsCollection',
          data: postData,
        })
        var cellectClass = ''
        if (res.d) {
          //true 收藏
          cellectClass = 'Siconv2-store cur'
          var isCancel = true
          this.isCancel = isCancel
          this.cellectClass = cellectClass
        } else {
          //false 未收藏
          var isCancel = false
          this.isCancel = isCancel
          this.cellectClass = cellectClass
        }
      },
      //点赞
      async toLaud() {
        if (!this.$common.isLogin()) {
          const url = this.pageUrl
          this.$common.goAuthPage({ url }) // 去登陆界面
        } else {
          var postData = {
            RID: this.sid,
            MID: this.mid,
            Type: 1,
          }
          const res = await this.$axios({
            url: 'api/home/shop/LaudInsertAsy',
            data: postData,
          })
          var laudClass = 'Siconv2-assist cur' //更新点赞数
          const count = res.d
          const laudCount = '0'
          if (count > 0 && count < 1000) {
            laudCount = count
            this.laudCount = laudCount
          } else if (count >= 1000) {
            laudCount = '999+'
            this.laudCount = laudCount
          }
          this.laudClass = laudClass
        }
      },
      //收藏
      async collection() {
        var that = this

        if (!this.$common.isLogin()) {
          // 去登陆界面
          const url = this.pageUrl
          this.$common.goAuthPage({ url }) // wx.showModal({
        } else {
          const postData = {
            RID: this.sid,
            MID: this.mid,
            Type: 3,
            IsCancel: this.isCancel,
          }
          const res = await this.$axios({
            url: 'api/home/shop/Favourite',
            data: postData,
          })
          var cellectClass = ''
          if (res.d) {
            //true收藏
            cellectClass = 'Siconv2-store cur'
            var isCancel = true
            this.isCancel = isCancel
            this.cellectClass = cellectClass
          } else {
            //false 取消收藏
            const isCancel = false
            this.isCancel = isCancel
            this.cellectClass = cellectClass
          }
        }
      },

      confirmCallBack() {
        this.content = ''
        this.hideModalTips()
        uni.navigateBack({
          delta: 1,
        })
      },

      cancelCallBack() {},

      dayhandle() {
        console.log('占位：函数 dayhandle 未声明')
      },

      // gotoPage() {
      //   console.log('占位：函数 gotoPage 未声明')
      // },
    },
  }
</script>
<style lang="scss">
  page {
    min-height: 100vh;
    background-color: #fff;
  }
</style>
<style lang="scss">
  .loadingbox {
    display: flex;
    align-items: center;
    justify-content: center;
    font-size: 28rpx;
    margin: 144rpx 0;
  }
  .loadingbox image {
    width: 64rpx;
    height: 64rpx;
    display: inline-block;
    vertical-align: middle;
    margin-right: 30rpx;
  }
  .selectMovie {
    .head {
      position: relative;
      height: 160rpx;
      padding: 0 32rpx;
      .head-l {
        padding-right: 110rpx;
        .title-wrap {
          .title {
            max-height: 80rpx;
            line-height: 40rpx;
            word-break: break-all;
            overflow: hidden;
            text-overflow: ellipsis;
            display: -webkit-box;
            -webkit-box-orient: vertical;
            -webkit-line-clamp: 2;
            font-size: 40rpx;
            color: #333;
          }
        }
        .order-link-btn {
          position: absolute;
          top: 58rpx;
          right: 0;
          color: #fff;
          height: 48rpx;
          padding: 0 19rpx;
          display: flex;
          align-items: center;
          background: $btn-bg;
          border-radius: 24rpx 0 0 24rpx;
          font-size: 24rpx;
        }
        .address {
          font-size: 28rpx;
          color: #333;
          margin-top: 20rpx;
        }
      }
      .righticon {
        position: relative;
        margin-right: 20rpx;
        &::before {
          content: '';
          display: block;
          width: 16rpx;
          height: 16rpx;
          border-top: 1rpx solid #999;
          border-right: 1rpx solid #999;
          transform: rotate(45deg);
        }
      }
    }
    .movies {
      .movie-list {
        min-height: 290rpx;
        padding-top: 4rpx;
        position: relative;
        overflow: hidden;
        .bgimg {
          position: absolute;
          width: 100%;
          height: 344rpx;
          top: 0;
          left: 0;
          -webkit-filter: blur(20px);
          filter: blur(20px);
          transform: scale(1.2);
        }
        .movie-list-banner {
          height: 300rpx !important;
          swiper-item {
            width: 100% !important;
          }
          .banner-item {
            display: flex;
            width: 100% !important;
            height: 100% !important;
            justify-content: center;
            align-items: center;
            &.cur {
              .slide-image {
                transform: scale(1.14);
                transition: 0.5s;
                border: 2rpx solid #fff;
              }
            }
            .slide-image {
              display: block;
              width: 140rpx;
              height: 210rpx;
            }
          }
        }
        &::after {
          display: block;
          content: '';
          width: 0;
          height: 0;
          border-width: 0 20rpx 15rpx;
          border-style: solid;
          border-color: transparent transparent #fff;
          position: absolute;
          bottom: -1rpx;
          left: 50%;
          margin-left: -15rpx;
        }
      }
      .movie-name {
        padding: 30rpx 0 40rpx;
        text-align: center;
        .name {
          font-size: 40rpx;
          color: #333;
        }
        .info {
          font-size: 28rpx;
          color: #999;
          margin-top: 20rpx;
        }
      }
    }
  }

  .selectDay {
    height: 90rpx;
    background: #fff;
    position: relative;
    border-top: 1rpx solid #f4f4f4;
    border-bottom: 1rpx solid #f4f4f4;
    scroll-view {
      .dayList {
        .list-item {
          width: 200rpx;
          height: 78rpx;
          line-height: 78rpx;
          text-align: center;
          float: left;
          margin-bottom: 20rpx;
          font-size: 28rpx;
          color: #333;
          &.currentday {
            color: $theme-color;
            &::after {
              display: block;
              content: '';
              width: 28rpx;
              height: 9rpx;
              border-radius: 5rpx;
              background: $theme-color;
              margin: 0 auto;
            }
          }
        }
      }
    }
  }

  .scenes {
    padding: 0 32rpx;
    .scene-top {
      .tit {
        height: 90rpx;
        position: relative;
        .tehui {
          width: 60rpx;
          height: 40rpx;
          text-align: center;
          line-height: 40rpx;
          background-image: linear-gradient(168deg, #f7666b 0%, rgba(255, 143, 60, 0.54) 100%);
          border-radius: 20rpx;
          margin-right: 20rpx;
          color: #fff;
          font-size: 20rpx;
        }
        .righticon {
          position: absolute;
          margin-right: 20rpx;
          right: 0;
          transform: rotate(90deg);
          &.open {
            transform: rotate(-90deg);
          }
          &::before {
            content: '';
            display: block;
            width: 16rpx;
            height: 16rpx;
            border-top: 1rpx solid #999;
            border-right: 1rpx solid #999;
            transform: rotate(45deg);
          }
        }
      }
      .detail {
        margin-left: 80rpx;
        .tips {
          font-size: 24rpx;
          color: #999;
        }
        .hui-item {
          .tips {
            line-height: 40rpx;
          }
          .item-h {
            font-size: 28rpx;
            color: #666;
            margin: 30rpx 0 20rpx;
          }
          .item-p {
            font-size: 24rpx;
            color: #999;
            line-height: 40rpx;
          }
          .item-p1 {
            font-size: 24rpx;
            color: #999;
            text {
              margin-right: 30rpx;
            }
          }
        }
      }
    }
    .scene-list {
      .scene-item {
        display: flex;
        height: 130rpx;
        background: #fff;
        border-radius: 16rpx;
        border: 1rpx solid $bg-gray-color;
        box-shadow: 0 0 10px 10rpx $bg-gray-color;
        margin: 20rpx 0;
        padding: 0 20rpx 0 32rpx;
        position: relative;
        .time {
          font-size: 36rpx;
          color: #333;
          text-align: center;
          margin-right: 70rpx;
          text {
            display: block;
            font-size: 20rpx;
            color: #999;
            margin-top: 6rpx;
          }
        }
        .language {
          flex: 1;
          min-width: 0;
          font-size: 24rpx;
          color: #333;
          margin-right: 10rpx;
          text {
            display: block;
            font-size: 20rpx;
            color: #999;
            margin-top: 14rpx;
            overflow: hidden;
            line-height: 24rpx;
            max-height: 48rpx;
            display: -webkit-box;
            -webkit-line-clamp: 2;
            -webkit-box-orient: vertical;
            text-overflow: ellipsis;
          }
        }
        .price {
          .oldPrice {
            display: inline-block;
            font-size: 24rpx;
            color: #999;
            margin-right: 10rpx;
            text-decoration: line-through;
          }
          .newPrice {
            display: inline-block;
            font-size: 24rpx;
            color: $theme-color;
            text {
              font-size: 36rpx;
            }
          }
        }
        .righticon {
          &::before {
            content: '';
            display: block;
            width: 16rpx;
            height: 16rpx;
            border-top: 1rpx solid #999;
            border-right: 1rpx solid #999;
            transform: rotate(45deg);
          }
        }
        .tips {
          position: absolute;
          top: -1rpx;
          right: -1rpx;
          padding: 0 10rpx;
          height: 36rpx;
          line-height: 36rpx;
          color: #fff;
          font-size: 20rpx;
          border-radius: 0 16rpx 0 16rpx;
          background-image: linear-gradient(132deg, #fecd56 0%, #ff9f5a 100%);
        }
      }
    }
  }

  /* -固底菜单 */
  .shop-footer {
    background-color: $block-bg-white;
    position: fixed;
    bottom: 0;
    padding: 30rpx 32rpx;
    padding-bottom: calc(30rpx + var(--safe-bottom));
    left: 0;
    width: 100%;
    border-top: 1rpx $border-gray-color solid;
    z-index: 3;
    display: -webkit-flex;
    display: flex;
    justify-content: space-between;
    -webkit-justify-content: space-between;
    align-items: center;
    overflow: hidden;
    .item {
      text-align: center;
      font-size: $h4-font-size;
      button {
        padding: 0;
      }
      [class^='Siconv2-']::before {
        font-size: 44rpx;
        color: $gray-500;
      }
      .cur {
        background-image: $theme-color;
        -webkit-background-clip: text;
        -webkit-text-fill-color: transparent;
      }
      .Siconv2-store::before,
      .Siconv2-store-o::before {
        font-size: 50rpx;
      }
    }
    .item-inner {
      position: relative;
    }
    .bill-num {
      font-size: $h4-font-size;
      color: $gray-300;
      position: absolute;
      top: -10rpx;
      left: 125%;
    }
  }
  .pagebottom190 {
    padding-bottom: 120rpx !important;
  }
  @media only screen and (device-width: 375px) and (device-height: 812px) and (-webkit-device-pixel-ratio: 3) {
    .pagebottom190 {
      padding-bottom: 190rpx !important;
    }
  }

  @media only screen and (device-width: 414px) and (device-height: 896px) and (-webkit-device-pixel-ratio: 2) {
    .pagebottom190 {
      padding-bottom: 190rpx !important;
    }
  }

  @media only screen and (device-width: 414px) and (device-height: 896px) and (-webkit-device-pixel-ratio: 3) {
    .pagebottom190 {
      padding-bottom: 190rpx !important;
    }
  }
</style>
