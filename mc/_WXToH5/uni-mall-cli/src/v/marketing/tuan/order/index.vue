<template>
  <view>
    <mc-head title="团购订单"></mc-head>

    <view class="wrap" :style="wrapStyle">
      <view class="prokind" :style="'top:' + navigationBarHeight + 'px'">
        <view class="inner">
          <template v-for="(item, index) in categories">
            <view :class="indexNum == index ? 'cur' : ''" @tap="orderstateBtnClicked" :key="index" :data-state="item.Id" :data-index="index">{{ item.Name }}</view>
          </template>
        </view>
      </view>
      <view scroll-y style="padding-top:96rpx!important;" class="grouponlist grouporder tuansinner">
        <template v-for="(item, index) in listdata" :data-index="index">
          <view class="group-sitem" :key="index">
            <view class="inner dis_flex" @tap="gotoPage" :data-url="item.orderRedirect">
              <view class="pic">
                <image :src="item.imgSrc" mode="widthFix"></image>
              </view>
              <view class="con box_flex">
                <view class="tit font16">{{ item.TuanName }}</view>
                <view class="prices">
                  <text class="cost fc_default font18">{{ item.payInfo }}</text>
                  <!--秒杀-->
                  <view v-if="item.TuanType == 3" class="num fc_default"> <text class="uiconfont uicon-seckill"></text>秒杀 </view>
                  <!--拼团-->
                  <view v-if="item.TuanType == 2" class="num fc_default"> <text class="uiconfont uicon-funnel"></text>拼团 </view>
                </view>
              </view>
            </view>
            <view class="state">
              <view :class="item.statusClass + ' font14'"
                >{{ item.statusText }}<button v-if="item.showbt" :data-tid="item.TuanId" @tap="reGroup" class="invitebtn">{{ item.btText }}</button></view
              >
              <view v-if="item.OrderStatus == 10 && dateNow < item.exprimdata" class="f_color999">
                <view class="time"
                  >剩余支付时间 <text id="m">{{ item.time.minute }}</text
                  >分 <text id="s">{{ item.time.second }}</text
                  >秒
                </view>
              </view>
              <text v-else class="f_color999">{{ item.c_time }}</text>
            </view>
          </view>
        </template>
        <view class="loadnew" id="loadmsg">
          {{ loadmsg }}
        </view>

        <view class="datanone" :style="'display:' + dataNone + ';'">
          <view class="inner">
            <image src="https://i1.mallcoo.cn/sp_mall/79u7ld73-1b2d-4fda-907c-fbce0a34d41c.png"></image>
            <view class="state font16">空空如也哦...</view>
          </view>
        </view>
      </view>

      <!--固底按钮-->
      <view class="fixedgb dis_flex">
        <view class="item" @tap="gotoTuan">
          <icon class="icon1" type="null"></icon>
          <text>团购首页</text>
        </view>
        <view class="item cur">
          <icon class="icon2" type="null"></icon>
          <text>我的订单</text>
        </view>
        <view class="item" @tap="gotoPage" :data-url="quanUrl">
          <icon class="icon3" type="null"></icon>
          <text>我的券包</text>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        loading: false,
        //加载状态
        count: 5,
        //订单查询数量
        last: '',
        //最后一条记录ID
        pi: 1,
        orderStatus: '',
        loadmsg: '加载中',
        dataNone: 'none',
        loadlist: true,
        //是否加载列表，如果列表已到达尾部，不需要再加载
        listdata: [],
        //列表数据
        dateNow: '',
        //服务器时间，
        expriemData: '',
        time: {},
        //倒计时时间
        statusText: '',
        //订单状态
        statusClass: '',
        //订单状态颜色
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        categories: [
          {
            Id: '',
            Name: '全部',
          },
          {
            Id: '0-10',
            Name: '待支付',
          },
          {
            Id: '40-50-60-61',
            Name: '已支付',
          },
          {
            Id: '20-30-70-80',
            Name: '订单关闭',
          },
        ],
        indexNum: 0,
        quanUrl: '',
        tuanUrl: '',
        orderUrl: '',
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.tuanUrl = `v/marketing/tuan/index`
      this.orderUrl = `v/marketing/tuan/order/index`
      this.quanUrl = 'v/coupon/mycoupon/index'
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.getList(true)
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.listdata != null && this.listdata.length > 0) {
        this.dateNow = Date.now() - this.timeDiff
        this.handleInterval()
      } //this.getList(true);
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
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      this.getList(false)
    },
    methods: {
      async getList(first) {
        //first:是否初次加载
        const self = this

        if (!this.loadlist) {
          return
        }

        const postData = {
          MallId: this.$store.getters.mid,
          Count: self.count,
          CutId: self.last,
          OrderStatus: self.orderStatus,
          DataSource: this.$store.getters.tuanDataSource,
          PageIndex: self.pi,
        }
        this.loading = true
        const res = await this.$axios({ url: `api/tuan/Order/ListById2`, data: postData })
        if (res.m === 1) {
          let list = null //订单List
          if (res != null && res.d != null) list = res.d.Orders

          if (list == null) {
            self.dataNone = 'none'
            if (first) {
              self.loadmsg = ''
              self.dataNone = 'contents'
            } else {
              self.loadmsg = '以上为全部'
            }
            self.loadlist = false
          } else {
            self.dataNone = 'none'

            if (list.length == 0) {
              if (first) {
                self.loadmsg = ''
                self.dataNone = 'contents'
              } else {
                self.loadmsg = '以上为全部'
              }
            } else {
              if (list.length < self.count) {
                self.loadlist = false
                self.loadmsg = '以上为全部'
              }
              self.handel(list, res.d.NewPay)
            }
          }
          self.handleInterval()
          self.loading = false
        }
      },
      handel: function (data, newPay) {
        const self = this
        var list = self.listdata
        if (data.length > 0) {
          self.pi++
        }

        for (var i in data) {
          self.last = data[i].Id
          let imgSrc = '' //Logo

          if (!self.$common.isNullOrEmpty(data[i].TuanSmallImage)) {
            imgSrc = self.$common.formatImgUrl(data[i].TuanSmallImage, 160, 160)
          } else {
            imgSrc = self.$common.formatImgUrl(data[i].TuanBigImage, 750, 750, 1)
          }
          data[i].imgSrc = imgSrc
          data[i].TuanPrice = self.ShowMoney(data[i].TuanPrice)
          data[i].type = data[i].TuanType == 1 ? '普通团购' : data[i].TuanType == 3 ? '秒杀' : '多人拼团'
          data[i].c_time = self.$common.dateFormat(new Date(data[i].CreateTimestamp * 1000), 'yyyy-MM-dd HH:mm:ss')
          data[i].timeCounter = self.$common.dateFormat(new Date(data[i].CreateTimestamp * 1000), 'yyyy-MM-dd HH:mm:ss')

          if (data[i].PayCash > 0) {
            data[i].payInfo = '￥' + data[i].PayCash

            if (data[i].UsedScore > 0) {
              data[i].payInfo += '+' + data[i].UsedScore + self.$store.getters.ext.jifen
            }
          } else if (data[i].UsedScore > 0) {
            data[i].payInfo = data[i].UsedScore + self.$store.getters.ext.jifen
          }

          //let orderRedirect = ''
          const orderDetailUri = `v/marketing/tuan/order/detail?oid=${data[i].Id}`

          switch (data[i].OrderStatus) {
            case 0: //初始化
            case 10:
              //待支付
              // self.data.statusText = '待支付';
              // self.data.statusClass = 'cor-blue';
              // if (newPay) {
              //   if (data[i].PayOrderCreated) {
              //     orderRedirect = orderDetailUri
              //   }
              // } else {
              //   orderRedirect = oldPayUri
              // }
              break

            case 20: //已取消
            case 30:
              //已过期
              self.statusText = '订单关闭'
              self.statusClass = 'f_color999'
              //orderRedirect = orderDetailUri
              break
            case 40: //已支付
            case 50: //等待发货
            case 60: //已完成
            case 61:
              //发货失败
              self.statusText = '已支付'
              self.statusClass = 'f-green'
              //orderRedirect = orderDetailUri
              break
            case 70: //订单关闭
            case 80:
              //订单关闭
              self.statusText = '订单关闭'
              self.statusClass = 'f_color999'
              //orderRedirect = orderDetailUri
              break
          }

          if (data[i].TuanType == 2) {
            switch (data[i].GroupStatus) {
              case 0:
                //初始化
                break
              case 10:
                //待开团
                self.statusText = '待支付'
                self.statusClass = 'cor-blue'
                break
              case 20:
                //拼团中
                self.statusText = '已支付，待拼单'
                self.statusClass = 'fc_default' //data[i].showbt = true;
                //data[i].btText = "邀请好友";
                break
              case 30:
                //拼团失败
                self.statusText = '拼单失败'
                self.statusClass = 'f_tipcolor'
                data[i].showbt = true
                data[i].btText = '重新发起'
                break
              case 40:
                //拼团成功
                self.statusText = '拼团成功'
                self.statusClass = 'f-green'
                break
            }

            if (data[i].OrderStatus == 30) {
              self.statusText = '订单关闭'
            }
          }

          data[i].statusText = self.statusText
          data[i].statusClass = self.statusClass
          data[i].orderRedirect = orderDetailUri
          list.push(data[i])
        }
        self.listdata = list
      },
      reGroup: function (e) {
        const routeUrl = `v/marketing/tuan/detail?tid=${e.currentTarget.dataset.tid}` //跳转链接;
        this.$common.goRoutePage({ url: routeUrl })
      },
      ShowMoney: function (money) {
        return money.toFixed(2)
      },
      //处理定时器
      handleInterval: function () {
        if (this.listdata == null || this.listdata.length == 0) {
          return
        }

        if (this.intervalStarted) {
          return
        }
        this.intervalStarted = true
        //todo 开启定时器
        this.timeInterval()
      },
      timeInterval: function () {
        var self = this
        self.countdown()
        this.setTimeInterval = setInterval(function () {
          self.countdown()
        }, 1000)
      },
      countdown: function () {
        const list = this.listdata
        const now = +new Date()
        const dateNow = +new Date() // +new Date(order.ServiceTimestamp * 1000);//ServiceTimestamp +new Date();

        if (list.length == 0) return

        for (var i in list) {
          switch (list[i].OrderStatus) {
            case 10:
              //待支付
              list[i].exprimdata = +new Date(list[i].ExpireTimestamp * 1000)

              if (dateNow < +new Date(list[i].ExpireTimestamp * 1000)) {
                list[i].statusText = '待支付'
                list[i].statusClass = 'cor-blue'
                const leftTime = parseInt((+new Date(list[i].ExpireTimestamp * 1000) - now) / 1000)
                const s = leftTime % 60 //秒
                const m = parseInt((leftTime / 60) % 60) //分
                const time = {
                  minute: m,
                  second: s,
                }
                list[i].time = time
              } else {
                list[i].statusText = '订单关闭'
                list[i].statusClass = 'f_color999'
              }
          }
        }

        if (list.length > 0) {
          this.listdata = list
          this.dateNow = dateNow
        } else {
          this.loadmsg = ''
          this.dataNone = 'contents'
        }
      },
      //订单状态按钮点击
      orderstateBtnClicked: function (e) {
        const self = this
        this.$common.throttle(() => {
          const navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.indexNum
          this.orderStatus = self.categories[navigitionIndex].Id
          this.indexNum = navigitionIndex
          this.loadlist = true
          this.dataNone = 'none'
          this.last = ''
          this.loadmsg = ''
          this.pi = 1
          this.listdata = []
          if (e != undefined) {
            this.getList(true)
          }
        }, 300)()
      },
      onReachBottom: function () {
        this.getList(false)
      },
      gotoTuan: function () {
        this.$common.goRoutePage({ url: this.tuanUrl, routeType: 'replace' })
      },
    },
  }
</script>
<style lang="scss" scoped>
  .prokind {
    background-color: $block-bg-white;
    z-index: 11;
    position: fixed;
    left: 0;
    right: 0;
    border-bottom: 1rpx #eee solid;
    .swiper-box {
      height: 100rpx;
      white-space: nowrap;
      .sitem {
        font-size: $h4-font-size;
        line-height: 100rpx;
        text-align: center;
        position: relative;
        color: $gray-300;
        display: inline-block;
        padding: 0 40rpx;
        margin-right: 30rpx;
        white-space: nowrap;
        &:last-child {
          margin-right: 100rpx;
        }
        &.cur {
          color: $black;
        }
        &.cur::after {
          content: '';
          display: block;
          position: absolute;
          bottom: 0;
          left: 50%;
          transform: translate(-50%, 0);
          border-radius: 3px;
          width: 40rpx;
          height: 3px;
          background-color: $theme-color;
        }
      }
    }
    .switchbtn {
      position: absolute;
      right: 0;
      top: 0;
      width: 100rpx;
      height: 100rpx;
      padding: 0 20rpx;
      vertical-align: top;
      text-align: right;
      background: $white;
      z-index: 1;
      icon:before {
        font-size: 16rpx;
      }
    }
    .inner {
      padding: 0 $padlr_normal;
      width: 80%;
      white-space: nowrap;
      & > view {
        display: inline-block;
        line-height: 88rpx;
        font-size: $h4-font-size;
        text-align: center;
        color: $gray-300;
        margin-right: 100rpx;
      }
      & > view.cur {
        color: $black;
      }
      & > view.cur:after {
        content: '';
        display: block;
        margin: 0 auto;
        height: 6rpx;
        width: 40rpx;
        border-radius: 8rpx;
        background-color: $theme-color;
      }
    }
  }
  .prokind::-webkit-scrollbar {
    width: 10rpx;
    height: 4rpx;
  } /*滚动条样式*/
  .prokind::-webkit-scrollbar-thumb {
    background: rgba(221, 221, 221, 0.8);
  }
  .grouponlist {
    .group-sitem {
      .inner {
        padding: 32rpx 0;
      }
      .con {
        border-bottom: 0 !important;
      }
    }
  }

  .grouponlist .con .tit {
    // font-size: $h3-font-size;
    // overflow: hidden;
    // text-overflow: ellipsis;
    // display: -webkit-box;
    // -webkit-line-clamp: 2;
    // -webkit-box-orient: vertical;
    // text-align: justify;
    line-height: 44rpx;
    height: 88rpx;
    word-break: break-all;
    overflow: hidden;
    text-overflow: ellipsis;
    display: -webkit-box;
    -webkit-box-orient: vertical;
    -webkit-line-clamp: 2;

    .kind {
      display: inline-block;
      vertical-align: top;
      margin-top: 4rpx;
      margin-left: 10rpx;
      color: $theme-color;
    }
  }
  /*团购订单*/
  .grouporder {
    padding-top: 72rpx;
    .group-sitem {
      // padding-bottom: 24rpx;
      .state {
        font-size: $h5-font-size;
        padding: 22rpx 0 27rpx;
        display: flex;
        justify-content: space-between;
        align-items: center;
        .invitebtn {
          display: inline-block;
          width: 112rpx;
          height: 48rpx;
          line-height: 48rpx;
          border-radius: 24rpx;
          color: $white;
          font-size: 20rpx;
          background: $btn-bg;
          padding: 0;
          text-align: center;
          margin-left: 14rpx;
          vertical-align: middle;
        }
      }
    }
    .pic image {
      width: 160rpx;
      height: 160rpx;
      border-radius: 20rpx;
    }
    .inner {
      padding: 32rpx 0;
      // border-bottom: 1rpx $border-gray-color solid;
      // padding-bottom: 32rpx;
      .con {
        height: 160rpx;
        min-width: 0;
        // border: 0;
        // padding: 10rpx 0;
      }
    }
  }
  .group-sitem.disabled {
    opacity: 0.6;
  }

  .group-sitem {
    padding: 0 $padlr_normal; //32rpx
    margin-bottom: 16rpx;
    background-color: $block-bg-white;
    .secbtns {
      margin-top: 30rpx;
      button {
        font-size: $font-size-base;
        border-radius: 30rpx;
        color: $white;
        white-space: nowrap;
        padding: 0 10rpx;
        margin: 0 16rpx 0 0;
        line-height: $h2-font-size;
        background: $lg-btn-bg;
        border-color: transparent;
      }
    }
    .pic image {
      width: 240rpx;
      height: 240rpx;
      border-radius: 10rpx;
    }
    .inner {
      position: relative;
      .pic {
        position: relative;
        margin-right: 32rpx;
        .picmask {
          position: absolute;
          top: 0rpx;
          background-color: #ffffff90;
          width: 240rpx;
          height: 240rpx;
          border-radius: 10rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          .maskbox {
            background-color: $black;
            padding: 15rpx 20rpx 15rpx 20rpx;
            width: fit-content;
            height: fit-content;
            text-align: center;
            border-radius: 50rpx;
            color: $white;
            opacity: 0.5;
            .txt {
              color: $white;
              text-align: center;
              font-size: 24rpx;
            }
          }
        }
      }
      .con {
        position: relative;
        height: 240rpx;
      }
    }
    .state {
      border-top: 1rpx $border-gray-color solid;
      font-size: $h5-font-size;
      // padding-top: 22rpx;
      padding: 22rpx 0 27rpx;
      .start text {
        font-size: $h3-font-size;
        color: $theme-color;
        margin: 0 8rpx;
        line-height: 24rpx;
        vertical-align: middle;
      }
      .end,
      .start {
        display: inline-block;
        vertical-align: top;
        margin-top: -4rpx;
      }
      .end .bar {
        margin: 0 8rpx;
        display: inline-block;
        width: 44rpx;
        line-height: 44rpx;
        border-radius: 10rpx;
        background-color: $theme-color;
        color: $white;
        text-align: center;
      }
      .kind {
        float: right;
        margin-top: 8rpx;
        color: $theme-color;
        line-height: 30rpx;
      }
    }
    .con {
      .prices {
        &.prices--fb {
          position: absolute;
          left: 0;
          right: 0;
          // bottom: 10rpx;
          bottom: 0;
          height: 50rpx;
        }
        &:not(.prices--fb) {
          margin-top: 30rpx;
        }
      }
      .cost {
        font-size: $h3-font-size;
      }
      .prices {
        display: flex;
        align-items: center;
        .oldnum {
          color: $gray-300;
          margin-left: 10rpx;
          font-size: $h5-font-size;
          text-decoration: line-through;
          margin-top: 6rpx;
        }
        .num {
          margin-left: auto;
          color: $gray-300;
          font-size: $h5-font-size;
          text-align: right;
          margin-top: 10rpx;
          .uicon-funnel {
            margin-right: 10rpx;
            &:before {
              color: $theme-color;
            }
          }
          .uicon-seckill {
            margin-right: 10rpx;
            &:before {
              color: $theme-color;
            }
          }
        }
      }
    }
  }
  /*订单详情*/
  .cor-blue {
    color: $bluetip-color;
  }
  .fixedgb {
    position: fixed;
    bottom: 0;
    width: 100%;
    background: $white;
    padding: 12rpx 0 4px;
    border: 1rpx $bg-gray-color solid;
    z-index: 10;
    padding-bottom: calc(4rpx + var(--safe-bottom)) !important;
    .item {
      flex: 1px;
      text-align: center;
      color: $gray-300;
      icon {
        display: block;
        width: 42rpx;
        height: 44rpx;
        background: url(https://i1.mallcoo.cn/sp_mall/67f03700-9766-4bf3-8f1d-dbd42539b03e.png) no-repeat 0 center;
        background-size: 100% auto;
        margin: 0 auto 4rpx;
      }
      .icon2 {
        background-image: url(https://i1.mallcoo.cn/sp_mall/6af4319b-d29c-4321-9316-09b12430533b.png);
      }
      .icon3 {
        background-image: url(https://i1.mallcoo.cn/sp_mall/63f23ec6-f469-4c79-a860-223219d7ca78.png);
      }
      &.cur {
        color: $theme-color;
        .icon1 {
          background-image: url(https://i1.mallcoo.cn/sp_mall/64f63cf1-a88f-4aaa-838b-05f9ad9040e2.png);
        }
        .icon2 {
          background-image: url(https://i1.mallcoo.cn/sp_mall/60fa328a-67e7-4388-b054-d95cc260555d.png);
        }
        .icon3 {
          background-image: url(https://i1.mallcoo.cn/sp_mall/6af73774-39cb-49bd-8bce-9d4c0c9be319.png);
        }
      }
    }
  }
  .tuansinner {
    padding-bottom: calc(98rpx + var(--safe-bottom));
  }
</style>
