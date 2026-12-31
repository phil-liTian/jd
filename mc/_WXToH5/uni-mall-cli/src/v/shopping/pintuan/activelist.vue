<template>
  <view>
    <mc-head backdelta="1" homeurl="123" backgroundValue="rgba(255,255,255,0)" capsuletype="tint"></mc-head>
    <view class="page" :style="pageType == 1 ? disPageBack : ''" disable-scroll="true"> </view>
    <mescroll-uni mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" @up="upCallback" top="176px" @down="downCallback">
      <view v-for="(fitem, index) in activiList" :key="index" class="pinactivelist">
        <view class="tit1">{{ fitem.Name }}</view>
        <view class="titbox">
          <view class="coutdownbox" v-if="!!fitem.timestr">
            <text class="lefttime">{{ fitem.timestr.str }}</text>
            <view class="bd">
              <text class="days" v-if="fitem.timestr.day > 0">{{ fitem.timestr.day }}天</text>
              <view class="countdown">
                <text>{{ fitem.timestr.hour }}</text
                >: <text>{{ fitem.timestr.min }}</text
                >:
                <text class="diftext">{{ fitem.timestr.sec }}</text>
              </view>
            </view>
          </view>
          <view class="more" @tap="gotoPage" :data-url="fitem.gomoreurl"
            >热{{ pageType == 1 ? '销' : '拼' }}商品<text class="fc_red">{{ fitem.ItemTotalCounts }}</text
            >件<view class="arrow-r"></view>
          </view>
        </view>
        <view class="line"></view>
        <view class="itembox">
          <view v-for="(item, index2) in fitem.GroupItems" :key="index2" class="pinitem fixitem" @tap="gotoPage" :data-url="item.goUrl">
            <view class="img">
              <image mode="widthFix" :class="'img ' + (item.IsSaleOut ? 'disabled' : '')" :src="item.PhotoDefault"> </image>
              <view class="soldout" v-if="item.IsSaleOut">已售罄</view>
            </view>
            <view class="pinbtnbox" v-if="pageType != 1">
              <view :class="item.JoinCount > 0 ? 'btn1' : 'btn3'" v-if="item.GAType == 2">阶梯团</view>
              <view :class="item.JoinCount > 0 ? 'btn1' : 'btn3'" v-if="item.GAType == 1">{{ item.Size }}人团 </view>
              <view class="btn2" v-if="item.JoinCount > 0">已拼{{ item.JoinCountStr }}件</view>
            </view>
            <view class="pinbtnbox" v-if="pageType == 1">
              <view class="btn1 dis-width">分享赚 </view>
              <view class="btn2 dis-width">{{ item.DItemAmount }}元</view>
            </view>
            <view class="tit">{{ item.ProductName }}</view>
            <view class="price">
              <text v-if="item.Price > 0">{{ item.Price }}<text class="font10">元</text></text>
              <text v-if="item.Point > 0 && item.Price > 0"
                >+{{ item.Point }}<text class="font10">{{ jifen }}</text></text
              >
              <text v-if="item.Point > 0 && item.Price <= 0"
                >{{ item.Point }}<text class="font10">{{ jifen }}</text></text
              >
              <text v-if="item.Price <= 0 && item.Point <= 0">{{ item.Price }}<text class="font10">元</text></text>
            </view>
            <view class="orgprice noworgprice" v-if="item.MarketPrice > 0">{{ item.MarketPrice }}元</view>
          </view>
        </view>
        <button class="getmorebtn" @tap="gotoPage" :data-url="fitem.gomoreurl" v-if="fitem.ItemTotalCounts > 6">查看更多<view class="arrow-r"></view></button>
      </view>
    </mescroll-uni>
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
        activiList: [],
        intervalStarted: false,
        //定时器是否开启
        timer: 0,
        pageType: '', //拼团 以及个人分销1
        disPageBack: 'background-image:url(https://i1.mallcoo.cn/sp_mall/67rag16d-5f4b-4479-9b33-5734bea86320.png)',
        jifen: '',
        setTimeInterval: '',
        serverTime: '',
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
      if (this.activiList?.length) {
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
        title: this.title,
      })
    },
    methods: {
      //获取拼团列表
      async getPinTuanAcitveList(page) {
        const urltype = this.pageType == 1 ? 'Distribution/GetList' : 'Group/GetList'
        const res = await this.$axios({ url: `api/shopping/${urltype}?_mid=${this.$store.getters.mid}&pageSize=6&pi=${page.num}&ps=10`, data: {} })
        if (res.m === 1 && res?.d) {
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
        const data = res.d
        this.mescroll.endSuccess(data.DAList?.length || 0, data.DAList?.length === page.size)
        if (page.num === 1) this.activiList = []
        const list = this.activiList
        data.DAList?.forEach((items) => {
          items.ItemTotalCounts = items.ItemsCount
          items.gomoreurl = `/v/shopping/pintuan/productlist?pageType=1&GAID=${items.DAID}`
          items.DisItems.forEach((item, index) => {
            item.goUrl = `/v/shopping/detail/detail?id=${item.ProductID}&DAID=${item.DAID}&propertyValueIds=${item.PropertyValueIds}`
            item.PhotoDefault = this.$common.formatImgUrl(item.PhotoUrl.replace('//i1.mallcoo.cn/', ''), 192, 192, 0, 100, 'jpg', 1)
          })
          items.GroupItems = items.DisItems
          list.push(items)
        })
        this.activiList = list
        this.getServerTime()
      },
      handlePintuanData(res, page) {
        let data = res.d
        this.mescroll.endSuccess(data.GAList?.length || 0, data.GAList?.length === page.size)
        if (page.num === 1) this.activiList = []
        const list = this.activiList
        data.GAList?.forEach((items) => {
          items.gomoreurl = `/v/shopping/pintuan/productlist?GAID=${items.GAID}`
          items.GroupItems.forEach((item) => {
            item.goUrl = `/v/shopping/detail/detail?id=${item.ProductID}&GAID=${item.GAID}&propertyValueIds=${item.PropertyValueIds}`
            item.PhotoDefault = this.$common.formatImgUrl(item.PhotoDefault.replace('//i1.mallcoo.cn/', ''), 192, 192, 0, 100, 'jpg', 1)
            item.JoinCountStr = item.JoinCount
            if (item.JoinCount > 9999 && item.JoinCount < 100000) {
              item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
            } else if (item.JoinCount > 99999 && item.JoinCount < 1000000) {
              item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
            } else if (item.JoinCount > 999999 && item.JoinCount < 10000000) {
              item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
            }
          })
          list.push(items)
        })
        this.activiList = list
        this.getServerTime()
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
        let list = this.activiList
        let timer = this.timer
        let serverTime = this.serverTime
        for (var i in list) {
          let expire = +new Date(this.$common.dateFormat(list[i].ETime, 'yyyy/MM/dd HH:mm:ss'))
          let starttime = +new Date(this.$common.dateFormat(list[i].STime, 'yyyy/MM/dd HH:mm:ss'))
          if (!this.$common.isNullOrEmpty(expire) || !this.$common.isNullOrEmpty(starttime)) {
            let timeDifference
            let lastTimestr = ''
            let timeobj = {}
            if (starttime > serverTime) {
              //未开始
              timeDifference = starttime - serverTime - timer //时间差的毫秒数
              lastTimestr = '距开始还剩：'
              timeobj = timeDifference > 0 ? shoppingUtil.handleCoutdownTimes(timer, starttime - serverTime) : {}
            } else if (expire > serverTime) {
              //未结束
              timeDifference = expire - serverTime - timer //时间差的毫秒数
              lastTimestr = '距结束还剩：'
              timeobj = timeDifference > 0 ? shoppingUtil.handleCoutdownTimes(timer, expire - serverTime) : {}
            }

            if (timeDifference > 0) {
              list[i].timestr = {
                str: lastTimestr,
                ...timeobj,
              }
            } else if (timeDifference == 0) {
              this.mescroll().resetUpScroll()
              return
            }
          }
        }
        timer += 1000
        this.timer = timer
        this.activiList = list
        this.$forceUpdate()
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
  .page {
    background-image: url('https://i1.mallcoo.cn/sp_mall/6fm8t1f2-79bd-402f-9612-6b27f3e58fe5.png');
    background-repeat: no-repeat;
    background-size: 100% auto;
    background-attachment: scroll;
    height: 100vh;
  }
</style>
<style lang="scss" scoped>
  @import '../asset/smc_pintuan';
  .pinactivelist {
    border-radius: 16rpx;
    background-color: #ffffff;
    margin: 10px;
    padding: 36rpx 32rpx 10rpx 32rpx;
    .tit1 {
      font-family: PingFangSC-Semibold;
      font-size: 32rpx;
      color: #444444;
      letter-spacing: 0;
      line-height: 32rpx;
      font-weight: bold;
      margin-bottom: 20rpx;
    }
    .titbox {
      display: flex;
      justify-content: space-between;
      .coutdownbox {
        margin-top: 10rpx;
        display: flex;
        .lefttime {
          font-family: PingFangSC-Regular;
          font-size: 22rpx;
          color: #999999;
          letter-spacing: 0;
          line-height: 22rpx;
        }
        .bd {
          display: flex;
          justify-content: center;
          .days {
            color: #444444;
            margin-right: 6rpx;
            font-weight: bold;
            font-size: 20rpx;
          }
          .countdown {
            margin-top: -5rpx;
            text {
              background: #eeeeee;
              border-radius: 20rpx;
              color: #444444;
              padding: 8rpx;
              margin: 0 6rpx;
              font-size: 20rpx;
              width: 36rpx;
              height: 36rpx;
            }
            .diftext {
              background: #444444;
              border-radius: 20rpx;
              color: #ffffff;
              padding: 8rpx;
              margin: 0 6rpx;
              font-size: 20rpx;
              width: 36rpx;
              height: 36rpx;
            }
          }
        }
      }
      .more {
        font-size: 24rpx;
        color: #999999;
        text-align: right;
        line-height: 24rpx;
        display: flex;
        margin-top: 10rpx;
        .arrow-r {
          width: 8px;
          height: 8px;
          border: #ccc solid;
          border-width: 1rpx 1rpx 0 0;
          transform: rotate(45deg);
          margin-top: 6rpx;
        }
      }
    }
    .line {
      background-color: #eeeeee;
      height: 1rpx;
      margin-top: 30rpx;
    }
    .itembox {
      padding: 32rpx 0;
      flex-wrap: wrap;
      display: flex;
      .fixitem {
        margin-right: 22rpx;
        background-color: $block-bg-white;
      }
      .fixitem:nth-child(3n) {
        margin-right: 0;
      }
      .noworgprice {
        margin: 8rpx 0 20rpx 8rpx;
      }
    }
    .getmorebtn {
      border: 1px solid #dddddd;
      border-radius: 32rpx;
      width: 200rpx;
      height: 64rpx;
      padding-top: 18rpx;
      font-size: 24rpx;
      color: #444444;
      display: flex;
      justify-content: center;
      margin-bottom: 32rpx;
      margin-left: 35%;
      .arrow-r {
        width: 6px;
        height: 6px;
        border: #979797 solid;
        border-width: 2rpx 2rpx 0 0;
        transform: rotate(45deg);
        margin-top: 4px;
      }
    }
  }
  .dis-width {
    width: 50%;
    text-align: center;
  }
</style>
