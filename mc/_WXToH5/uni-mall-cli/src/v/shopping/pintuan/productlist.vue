<template>
  <view>
    <mc-head backdelta="1" homeurl="123" backgroundValue="rgba(255,255,255,0)" capsuletype="tint"></mc-head>
    <view class="page">
      <view class="titletop" id="toptit">{{ activiList.Name }}</view>
      <view class="topview">
        <view class="titbox">
          <view class="coutdownbox">
            <text class="lefttime">{{ timestr.str }}</text>
            <view class="bd">
              <text :class="' ' + (timestr.lefttimetype == 1 ? 'daysred' : 'days') + ' '" v-if="timestr.day > 0">{{ timestr.day }}天</text>
              <view :class="(timestr.lefttimetype == 1 ? 'countdownred' : 'countdown') + ' '">
                <text :class="(timestr.lefttimetype == 1 ? 'diftext' : '') + ' '">{{ timestr.hour }}</text
                >: <text :class="(timestr.lefttimetype == 1 ? 'diftext' : '') + ' '">{{ timestr.min }}</text
                >:
                <text class="diftext">{{ timestr.sec }}</text>
              </view>
            </view>
          </view>
        </view>
        <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" @up="upCallback" top="230px" @down="downCallback">
          <view class="itembox">
            <view v-for="(item, index) in list" :key="index" class="pinitem fixitem" @tap="gotoPage" :data-url="pageType == 1 && item.IsSaleOut ? '' : item.goUrl">
              <view :class="'img ' + (item.showExtantLabel ? 'extanttips' : '')">
                <image mode="widthFix" :class="'img ' + (item.IsSaleOut ? 'disabled' : '')" :src="item.PhotoDefault"> </image>
                <view class="soldout" v-if="item.IsSaleOut">已售罄</view>
                <view v-if="!!item.goodsLable" class="goodslable">
                  <image class="goodslabelimage" :src="item.goodsLable" mode="aspectFit"></image>
                </view>
              </view>
              <view class="pinbtnbox leftmargin" v-if="pageType != 1">
                <view :class="item.JoinCount > 0 ? 'btn1' : 'btn3'" v-if="item.GAType == 2">阶梯团</view>
                <view :class="item.JoinCount > 0 ? 'btn1' : 'btn3'" v-if="item.GAType == 1">{{ item.Size }}人团 </view>
                <view class="btn2" v-if="item.JoinCount > 0">已拼{{ item.JoinCountStr }}件</view>
              </view>
              <view class="pinbtnbox leftmargin" v-if="pageType == 1">
                <view class="btn1">分享赚</view>
                <view class="btn2 font-bold">{{ item.DItemAmount }}元</view>
              </view>
              <view class="tit font28 leftmargin">{{ item.ProductName }}</view>
              <view class="price font32 leftmargin">
                <text v-if="item.Price > 0">{{ item.Price }}<text class="font10">元</text></text>
                <text v-if="item.Point > 0 && item.Price > 0"
                  >+{{ item.Point }}<text class="font10">{{ jifen }}</text></text
                >
                <text v-if="item.Point > 0 && item.Price <= 0"
                  >{{ item.Point }}<text class="font10">{{ jifen }}</text></text
                >
                <text v-if="item.Price <= 0 && item.Point <= 0">{{ item.Price }}<text class="font10">元</text></text>
              </view>
              <view class="orgprice leftmargin">{{ item.MarketPrice > 0 ? item.MarketPrice : ' ' }}<text v-if="item.MarketPrice > 0">元</text></view>
              <view class="bottombox">
                <view class="faudience" v-if="pageType != 1">
                  <view class="imgs">
                    <image v-for="(items, index2) in item.JoinAvatars" :key="index2" :data-idx="index" :src="items"></image>
                    <image v-if="!!item.JoinAvatars && item.JoinAvatars.length < 1" src="https://i1.mallcoo.cn/sp_mall/6ed71bc7-ada1-44cc-8222-e830fb1a634f.png"></image>
                  </view>
                </view>
                <button :class="'pinbtn ' + (timestr.lefttimetype == 1 || (pageType == 1 && item.IsSaleOut) ? 'disabled1' : '') + ' '">{{ pageType == 1 ? '去推广' : '马上拼' }}</button>
              </view>
            </view>
          </view>
        </mescroll-uni>
      </view>
    </view>
  </view>
</template>

<script>
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  import shoppingUtil from '../util.js'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        activiList: {
          Name: '',
        },
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        timer: 0,
        serverTime: '',
        gaid: 0,
        timestr: {
          str: '',
          day: '',
          lefttimetype: 0,
          hour: '',
          min: '',
          sec: '',
        },
        list: [],
        pageType: '', //拼团 以及个人分销1
        titleTop: 40,
        jifen: '',
        upOption: {},
      }
    },

    components: { MescrollUni },
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      const options = this.$Route.query
      this.gaid = options.GAID || 0
      this.jifen = this.$store.getters.ext.jifen
      this.pageType = this.$common.isNullOrEmpty(options.pageType) ? '' : options.pageType
      if (this?.pageType == 1) {
        this.$common.setNavigationBarTitle({
          title: '分销',
        })
      }
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (!this.$common.isNullOrEmpty(this.activiList)) {
        this.getServerTime()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.intervalStarted = false
      clearInterval(this.setTimeInterval)
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return Object.assign({}, this.shareData, {
        title: this.activiList.Name,
      })
    },
    methods: {
      getTittop() {
        uni
          .createSelectorQuery()
          .in(this)
          .select('#toptit')
          .boundingClientRect((rect) => {
            if (rect?.height > 20) {
              this.titleTop = 20
            }
          })
          .exec()
      },
      //获取拼团活动详情
      async getPinTuanAcitveList(page) {
        const urltype = this.pageType == 1 ? 'Distribution/GetDAByID' : 'Group/GetGAByID'
        const url = 'api/shopping/' + urltype + '?_mid=' + this.$store.getters.mid + '&pi=' + page.num + '&ps=' + page.size + '&id=' + this.gaid
        const res = await this.$axios({ url: url, data: {} })
        if (res.m === 1 && res?.d) {
          this.getTittop()
          this.getServerTime()
          if (this.pageType == 1) {
            this.handleDisData(res, page)
          } else {
            this.handlePintuanData(res, page)
          }
        } else {
          this.mescroll.endErr()
        }
      },

      handleDisData(res, page) {
        const goodsIds = []
        this.mescroll.endSuccess(res.d.DA.DisItems?.length || 0, res.d.DA.DisItems?.length === page.size)
        if (page.num === 1) this.list = []
        const list = this.list
        res.d.DA.DisItems.forEach((item, index) => {
          goodsIds.push(item.ProductID)
          item.ProductId = item.ProductID
          item.goUrl = `/v/shopping/detail/detail?id=${item.ProductID}&DAID=${item.DAID}&propertyValueIds=${item.PropertyValueIds}`
          item.PhotoDefault = this.$common.formatImgUrl(item.PhotoUrl.replace('//i1.mallcoo.cn/', ''), 330, 330, 0, 100, 'jpg', 1)
          list.push(item)
        })
        this.activiList = res.d.DA
        this.$common
          .handleOrignalData(
            {
              goodsMark: 'imageLabal',
              goodsIds: goodsIds,
              dataType: '',
            },
            res.d.DA.DisItems
          )
          .then((result) => {
            this.list = list
          })
      },

      handlePintuanData(res, page) {
        const goodsIds = []
        this.mescroll.endSuccess(res.d.GA.GroupItems?.length || 0, res.d.GA.GroupItems?.length === page.size)
        if (page.num === 1) this.list = []
        const list = this.list
        res.d.GA.GroupItems.forEach((item, index) => {
          goodsIds.push(item.ProductID)
          item.ProductId = item.ProductID
          item.goUrl = `/v/shopping/detail/detail?id=${item.ProductID}&GAID=${item.GAID}&propertyValueIds=${item.PropertyValueIds}`
          item.PhotoDefault = this.$common.formatImgUrl(item.PhotoDefault?.replace('//i1.mallcoo.cn/', ''), 330, 330, 0, 100, 'jpg', 1)
          const defaultimg = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          if (item.JoinAvatars?.length > 4) {
            item.JoinAvatars = item.JoinAvatars.slice(0, 4)
          }
          for (let j in item.JoinAvatars) {
            const itemjdata = item.JoinAvatars[j]
            item.JoinAvatars[j] = this.$common.isNullOrEmpty(itemjdata) ? defaultimg : this.$common.formatImgUrl(itemjdata, 48, 48, 1, 80)
          }
          item.JoinCountStr = item.JoinCount
          if (item.JoinCount > 9999 && item.JoinCount < 100000) {
            item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
          } else if (item.JoinCount > 99999 && item.JoinCount < 1000000) {
            item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
          } else if (item.JoinCount > 999999 && item.JoinCount < 10000000) {
            item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
          }
          list.push(item)
        })
        this.activiList = res.d.GA
        this.$common
          .handleOrignalData(
            {
              goodsMark: 'imageLabal',
              goodsIds: goodsIds,
              dataType: '',
            },
            res.d.GA.GroupItems
          )
          .then((result) => {
            this.list = list
          })
      },

      //处理定时器
      handleInterval: function () {
        if (this.intervalStarted) {
          return
        }
        this.intervalStarted = true //todo 开启定时器
        this.timeInterval()
      },
      timeInterval: function () {
        this.setTimeInterval = setInterval(() => {
          this.countdown()
        }, 1000)
      },
      //列表倒计时
      countdown: function () {
        const listtime = this.activiList
        if (this.$common.isNullOrEmpty(listtime)) {
          return
        }
        let timer = this.timer
        const serverTime = this.serverTime
        let timestr = {}
        const expire = +new Date(this.$common.dateFormat(listtime.ETime, 'yyyy/MM/dd HH:mm:ss'))
        const starttime = +new Date(this.$common.dateFormat(listtime.STime, 'yyyy/MM/dd HH:mm:ss'))

        if (!this.$common.isNullOrEmpty(expire) || !this.$common.isNullOrEmpty(starttime)) {
          let timeDifference = 0
          let lastTimestr = ''
          let lefttimetype = 0
          let timeobj = {}
          if (starttime > serverTime) {
            //未开始
            timeDifference = starttime - serverTime - timer //时间差的毫秒数
            lastTimestr = '距开始还剩：'
            lefttimetype = 1 //距离开始
            timeobj = timeDifference > 0 ? shoppingUtil.handleCoutdownTimes(timer, starttime - serverTime) : {}
          } else if (expire > serverTime) {
            //未结束
            timeDifference = expire - serverTime - timer //时间差的毫秒数
            lastTimestr = '距结束还剩：'
            lefttimetype = 2 //距离结束
            timeobj = timeDifference > 0 ? shoppingUtil.handleCoutdownTimes(timer, expire - serverTime) : {}
          }
          if (timeDifference > 0) {
            timestr = {
              str: lastTimestr,
              ...timeobj,
              lefttimetype: lefttimetype,
            }
          } else if (timeDifference == 0) {
            this.mescroll().resetUpScroll()
          }
        }
        timer += 1000
        this.timer = timer
        this.timestr = timestr
      },
      //获取服务器时间
      async getServerTime() {
        if (this.intervalStarted) {
          return
        }
        const res = await this.$axios({ url: `api/shopping/seckill/getservertime`, data: {} })
        if (res.m === 1 && res?.d) {
          this.serverTime = +new Date(this.$common.dateFormat(res.d, 'yyyy/MM/dd HH:mm:ss'))
          this.handleInterval()
        }
      },
      downCallback() {
        this.mescroll.resetUpScroll()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        //联网加载数据
        this.getPinTuanAcitveList(page)
      },
    },
  }
</script>
<style>
  page {
    background-image: url('https://i1.mallcoo.cn/sp_mall/6dm8zc0d-145b-432d-b2f4-62324578297f.png');
    background-repeat: no-repeat;
    background-size: 100% auto;
    background-attachment: scroll;
    min-height: 100vh;
  }
</style>
<style lang="scss" scoped>
  @import '../asset/smc_pintuan';
  @import '../asset/common';
  .titletop {
    font-family: PingFangSC-Semibold;
    font-size: 40rpx;
    color: #ffffff;
    letter-spacing: 0;
    text-align: center;
    line-height: 40rpx;
    position: absolute;
    top: 106px;
    left: 40%;
  }

  .topview {
    border-radius: 20rpx;
    background-color: #f8f8f8;
    display: flex;
    flex-direction: column;
    width: 100%;
    position: absolute;
    top: 180px;
    .titbox {
      display: flex;
      justify-content: center;
      border-radius: 20rpx;
      padding-top: 36rpx;
      margin-bottom: 32rpx;
      .coutdownbox {
        height: 24rpx;
        display: flex;
        .lefttime {
          font-family: PingFangSC-Regular;
          font-size: 24rpx;
          color: #999999;
          letter-spacing: 0;
          line-height: 24rpx;
        }
        .bd {
          display: flex;
          justify-content: center;
          .days {
            color: #444444;
            margin-right: 6rpx;
            font-weight: bold;
            font-size: 24rpx;
          }
          .daysred {
            color: #ff0e49;
            margin-right: 6rpx;
            font-weight: bold;
            font-size: 24rpx;
          }
          .countdownred {
            margin-top: -5rpx;
            .diftext {
              background: linear-gradient(90deg, #ff0e49 0%, #ff4609 100%);
              border-radius: 30rpx;
              color: #ffffff;
              padding: 10rpx;
              margin: 0 6rpx;
              font-size: 24rpx;
              width: 40rpx;
              height: 40rpx;
            }
          }
          .countdown {
            margin-top: -4rpx;
            text {
              background: #eeeeee;
              color: #444444;
              padding: 8rpx;
              margin: 0 6rpx;
              font-size: 20rpx;
              width: 36rpx;
              height: 36rpx;
              border-radius: 20rpx;
            }
            .diftext {
              background: #444444;
              color: #ffffff;
              padding: 8rpx;
              margin: 0 6rpx;
              font-size: 20rpx;
              width: 36rpx;
              height: 36rpx;
              border-radius: 20rpx;
            }
          }
        }
      }
      .more {
        font-family: PingFangSC-Regular;
        font-size: 24rpx;
        color: #999999;
        text-align: right;
        line-height: 24rpx;
      }
    }
    .itembox {
      padding: 0rpx 32rpx 32rpx 32rpx;
      flex-wrap: wrap;
      display: flex;

      .fixitem {
        width: 48%;
        margin-right: 26rpx;
        &:nth-child(2n) {
          margin-right: 0;
        }
      }

      .itemimage {
        width: 298rpx;
        height: 298rpx;
      }
      .bottombox {
        display: flex;
        justify-content: space-between;
        height: 44rpx;
        width: 100%;
        margin: 24rpx;

        .faudience {
          position: relative;
          display: inline-block;
          .tag {
            color: $theme-color;
            border: 1rpx $theme-color solid;
            border-radius: 8rpx;
            text-align: center;
            font-size: 20rpx;
            width: 80rpx;
            padding: 2rpx 0;
            position: absolute;
          }
          .imgs {
            margin-left: 10rpx;
          }
          image {
            width: 44rpx;
            height: 44rpx;
            border-radius: 100%;
            margin-left: -10rpx;
          }
        }

        .pinbtn {
          font-size: 24rpx;
          background-image: linear-gradient(90deg, #ff0e49 0%, #ff4609 100%);
          color: #ffffff;
          border-radius: 22rpx;
          line-height: 44rpx;
          height: 44rpx;
          margin-right: 45rpx;
          padding: 0 20rpx;
        }
        .disabled1 {
          opacity: 0.2;
        }
      }
      .leftmargin {
        margin: 8rpx 24rpx 0 24rpx;
      }
    }
  }
</style>
