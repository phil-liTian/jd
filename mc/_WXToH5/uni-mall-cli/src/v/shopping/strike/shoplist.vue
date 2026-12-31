<template>
  <view>
    <!--秒杀列表-->
    <mc-head backdelta="1" homeurl="123" backgroundValue="rgba(255,255,255,0)" capsuletype="tint"></mc-head>
    <view :class="'strikelist ' + (clickState == 0 || clickState == 2 || clickState == 3 ? 'disabled' : '')" :style="wrapStyle">
      <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" @up="upCallback" @down="downCallback">
        <view class="strike_shopname">
          <view class="uiconfont uicon-seckill"></view>
          <view class="con">{{ title }}</view>
        </view>
        <view class="strike_shop">
          <view class="statebox" v-if="clickState == 0"> <view class="uiconfont uicon-miaosha"></view>本场秒杀已结束 </view>
          <view class="statebox" v-if="clickState == 1">
            <view class="uiconfont uicon-wait"></view>距结束还剩：<text class="days" v-if="surTime.day > 0">{{ surTime.day }}天</text>
            <view class="counttime">
              <text>{{ surTime.hour }}</text
              >：<text>{{ surTime.min }}</text
              >：<text>{{ surTime.sec }}</text>
            </view>
          </view>
          <view class="statebox" v-if="clickState == 2">
            <view class="uiconfont uicon-wait"></view>距开始还剩：<text class="readydays" v-if="surTime.day > 0">{{ surTime.day }}天</text>
            <view class="readytime">
              <text>{{ surTime.hour }}</text
              >：<text>{{ surTime.min }}</text
              >：<text>{{ surTime.sec }}</text>
            </view>
          </view>
          <view class="statebox" v-if="clickState == 3"> <view class="uiconfont uicon-waiting"></view>敬请期待 </view>

          <view class="list">
            <view v-for="(item, index) in list" :key="index" class="item" :data-index="index" @tap="gotoPage" :data-url="item.goUrl">
              <view :class="'pic ' + (item.showExtantLabel ? 'extanttips' : '')">
                <image class="picimage" :src="item.PhotoDefault"></image>
                <view class="savenum" v-if="clickState != 0">
                  <image src="https://i1.mallcoo.cn/sp_mall/6djep0cf-a0ca-4d50-8ea1-b523291d1426.png"></image>
                  省{{ item.DiscountPrice }}元
                </view>
                <view class="soldout" v-if="item.IsSaleOut">抢光了</view>
                <view v-if="!!item.goodsLable" class="goodslable">
                  <image class="goodslabelimage" mode="aspectFit" :src="item.goodsLable"></image>
                </view>
              </view>
              <view class="con">
                <view class="tit doubleline">{{ item.ProductName }}</view>
                <view class="price">
                  <block v-if="skillType == 2">
                    <text class="newprice" v-if="item.SKPrice > 0"
                      ><text class="num">{{ item.SKPrice }}</text
                      >元</text
                    >
                    <text class="newprice" v-if="item.SKPoints > 0 && item.SKPrice > 0"
                      ><text class="num">+{{ item.SKPoints }}</text
                      >{{ jifen }}</text
                    >
                    <text class="newprice" v-if="item.SKPoints > 0 && item.SKPrice <= 0"
                      ><text class="num">{{ item.SKPoints }}</text
                      >{{ jifen }}</text
                    >
                    <text class="newprice" v-if="item.SKPrice <= 0 && item.SKPoints <= 0"
                      ><text class="num">{{ item.SKPrice }}</text
                      >元</text
                    >
                  </block>
                  <block v-if="skillType == 1">
                    <text class="newprice"
                      ><text class="num">{{ item.SeckillPrice }}</text
                      >元</text
                    >
                  </block>
                  <text class="oldprice">{{ item.MarketPrice }}元</text>
                </view>
                <view class="grabbtn" v-if="!item.IsSaleOut">{{ clickState == 0 ? '看看' : '抢' }}</view>
              </view>
            </view>
          </view>
        </view>
      </mescroll-uni>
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
        seckillId: 0,
        period: 0,
        time: '',
        //截止时间
        title: '',
        surTime: {
          day: '',
          hour: '',
          min: '',
          sec: '',
        },
        //倒计时消息
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        list: [],
        clickState: -1,
        //选择了 0,已结束；1，抢购中；2，即将开始；3，预告
        windowScrollHeight: this.$store.getters.windowHeight - this.$store.getters.statusBarHeight - 44,
        skillType: 1,
        //秒杀类型1 限时秒杀 2 普通秒杀
        jifen: '积分',
        serverTime: '',
        activityDate: '',
        upOption: {},
      }
    },

    components: { MescrollUni },
    props: {},
    onLoad: function () {
      const option = this.$Route.query
      this.jifen = this.$store.getters.ext.jifen
      this.seckillId = option.id
      this.skillType = this.$common.isNullOrEmpty(option.skillType) ? 1 : option.skillType
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.clickState == 1 || this.clickState == 2) {
        this.getServerTime()
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      return Object.assign({}, this.shareData, {
        title: this.title,
      })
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
    methods: {
      downCallback() {
        this.mescroll.resetUpScroll()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        //联网加载数据
        this.getList(page)
      },
      //处理定时器
      handleInterval: function () {
        if (this.intervalStarted) {
          return
        }
        this.intervalStarted = true
        this.timeInterval()
      },
      timeInterval: function () {
        let time = ''
        if (this.skillType == 1) {
          const period = this.period
          const data = this.$common.getTimePeriod(period)
          time = this.time
          const today = this.$common.dateFormat(new Date(), 'yyyy/MM/dd')
          const activityDate = this.$common.dateFormat(this.activityDate, 'yyyy/MM/dd')
          let clickState = 0
          if (today != activityDate) {
            clickState = 3
          } else {
            const startTime = today + ' ' + data.start
            const endTime = today + ' ' + data.end
            const serverTime = this.serverTime
            if (serverTime > +new Date(endTime)) {
              clickState = 0
            } else if (serverTime < +new Date(endTime) && serverTime >= +new Date(startTime)) {
              clickState = 1
            } else if (serverTime < +new Date(startTime)) {
              clickState = 2
            }
          }
          if (clickState == 1) {
            time = today + ' ' + data.end
          } else {
            time = today + ' ' + data.start
          }
          this.clickState = clickState
        } else if (this.skillType == 2) {
          time = this.activityDate
        }
        if (this.clickState == 1 || this.clickState == 2) {
          this.setTimeInterval = setInterval(() => {
            this.countdown(time)
          }, 1000)
        }
      },
      //倒计时处理
      countdown: function (time) {
        //obj:dom对象 end:过期时间
        const end = +new Date(this.$common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss')) //var now = +new Date()
        let now = this.serverTime
        if (now < end) {
          this.surTime = shoppingUtil.handleCoutdownTimes(now, end)
          now += 1000
          this.serverTime = now
        } else {
          clearInterval(this.setTimeInterval)
          this.intervalStarted = false
          this.surTime = {
            hour: '00',
            min: '00',
            sec: '00',
            day: 0,
          }
          this.mescroll.resetUpScroll()
        }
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
      async getList(page) {
        let url = ''
        let postData = {}
        if (this.skillType == 2) {
          url = `api/shopping/Seckill/GetActiviy?mid=${this.$store.getters.mid}&seckillId=${this.seckillId}&pi=${page.num}&ps=10`
        } else {
          url = 'api/shopping/seckill/GetProductListBySeckillID?mid=' + this.$store.getters.mid + '&seckillID=' + this.seckillId + '&pi=' + page.num + '&ps=10'
          postData = {
            mid: this.$store.getters.mid,
            seckillID: this.seckillId,
            pi: page.num,
            ps: page.size,
          }
        }
        const res = await this.$axios({ url, data: postData })
        if (res.m === 1 && res?.d) {
          this.mescroll.endSuccess(res.d.Products?.length || 0, res.d.Products?.length === page.size)
          if (page.num === 1) this.list = []
          const lists = this.list
          if (this.skillType == 1) {
            const period = res.d.Period
            this.title = this.$common.isNullOrEmpty(res.d.Name) ? '' : res.d.Name
            this.period = period
            this.activityDate = res.d.ActivityDate
          } else {
            this.activityDate = res.d.ActivityTime
          }
          this.title = res.d.Name
          this.getServerTime()
          const goodsIds = []
          res.d.Products.forEach((products, index) => {
            goodsIds.push(products.ProductID)
            products.ProductId = products.ProductID
            products.PhotoDefault = this.$common.formatImgUrl(products.PhotoDefault.replace('//i1.mallcoo.cn/', ''), 298, 298, 4, 80, 'jpg')
            products.goUrl = `/v/shopping/detail/detail?id=${products.ProductID}&seckillID=${products.SeckillID}&propertyValueIds=${products.PropertyValueIds}`
            lists.push(products)
          })
          this.list = lists
          if (this.skillType == 2) {
            let clickState = 0
            switch (res.d.TimeType) {
              case 2:
                clickState = 1
                break
              case 1:
              case 3:
                clickState = 2
                break
              case 4:
                clickState = 0
                break
            }
            this.clickState = clickState
          }
          this.$common
            .handleOrignalData(
              {
                goodsMark: 'imageLabal',
                goodsIds: goodsIds,
                dataType: '',
              },
              res.d.Products
            )
            .then((res1) => {
              this.list = lists
            })
        } else {
          this.mescroll.endErr()
        }
      },
    },
  }
</script>
<style>
  page {
    background: url('https://i1.mallcoo.cn/sp_mall/65j7q0ab-67f7-4b9c-aa1c-e0e7c3dffef1.png') no-repeat;
    height: 100vh;
    background-repeat: no-repeat;
    background-size: 100% auto;
    background-attachment: scroll;
    background-color: #f8f8f8;
  }
</style>
<style lang="scss" scoped>
  @import '../asset/common.scss';
  .strike_shopname {
    font-size: 40rpx;
    font-weight: bold;
    color: #fff;
    padding: 44rpx 32rpx 32rpx;
    display: flex;
    align-items: flex-start;
    justify-content: center;
    .uiconfont {
      display: inline-block;
      margin-right: 16rpx;
      color: #ffdd00;
      vertical-align: top;
      margin-top: 4rpx;
    }
    image {
      width: 22rpx;
      height: 32rpx;
      display: inline-block;
    }
    .con {
      // display:inline-block;
      max-height: 96rpx;
      overflow: hidden;
      text-overflow: ellipsis;
      display: -webkit-box;
      -webkit-box-orient: vertical;
      -webkit-line-clamp: 2;
    }
  }
  .strike_shop {
    background: #f8f8f8;
    border-radius: 16px 16px 0 0;
    margin: 0 32rpx;
    .statebox {
      padding: 28rpx 0;
      text-align: center;
      color: #999;
      .days {
        color: #444444;
        margin-right: 6rpx;
        font-weight: bold;
        font-size: 24rpx;
      }
      .readydays {
        color: #ff0e49;
        margin-right: 6rpx;
        font-weight: bold;
        font-size: 24rpx;
      }
      .uiconfont {
        display: inline-block;
        margin-right: 8rpx;
        font-size: 20rpx;
      }
      .counttime {
        display: inline-block;
        text {
          background: #eee;
          border-radius: 50%;
          font-size: 22rpx;
          font-weight: bold;
          padding: 10rpx;
          display: inline-block;
          margin-right: 10rpx;
          text-align: center;
          &:last-child {
            background: #444;
            color: #fff;
          }
        }
      }
      .readytime {
        display: inline-block;
        text {
          background-image: linear-gradient(90deg, #ff0e49 0%, #ff4609 100%);
          border-radius: 50%;
          font-size: 22rpx;
          font-weight: bold;
          padding: 10rpx;
          display: inline-block;
          margin-right: 10rpx;
          text-align: center;
          color: #fff;
        }
      }
    }
    .list {
      background: #fff;
      padding: 32rpx 32rpx 8rpx;
      display: flex;
      flex-wrap: wrap;
      justify-content: space-between;
      .item {
        background: #fff;
        box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.08);
        border-radius: 16rpx;
        width: 46%;
        overflow: hidden;
        position: relative;
        margin-bottom: 24rpx;
        &:nth-child(2n-1) {
          margin-right: 20rpx;
        }
        .pic {
          position: relative;
          .picimage {
            width: 298rpx;
            height: 298rpx;
            margin: 0 auto;
            display: block;
          }
          .soldout {
            background: rgba(0, 0, 0, 0.5);
            color: #fff;
            text-align: center;
            width: 144rpx;
            line-height: 64rpx;
            position: absolute;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            border-radius: 32rpx;
            z-index: 1;
          }

          .savenum {
            background-image: linear-gradient(90deg, #ff0e49 0%, #ff4609 100%);
            border-radius: 20rpx 20rpx 20rpx 4rpx;
            color: #fff;
            padding-right: 6rpx;
            line-height: 40rpx;
            font-size: 22rpx;
            position: absolute;
            bottom: 0;
            left: 17rpx;
            image {
              display: inline-block;
              width: 48rpx;
              height: 28rpx;
              margin-top: 6rpx;
            }
          }
        }
        .con {
          padding: 16rpx 16rpx 24rpx;
          .tit {
            font-size: 28rpx;
            line-height: 36rpx;
            height: 72rpx;
          }
          .price {
            margin-top: 12rpx;
            font-size: 20rpx;
            font-weight: bold;
            max-width: 75%;
            .newprice {
              color: #ff0e49;
              margin-right: 8rpx;
              .num {
                font-size: 30rpx;
              }
            }
            .oldprice {
              text-decoration: line-through;
              color: #999;
              font-size: 22rpx;
              font-weight: normal;
            }
          }
          .grabbtn {
            background-image: linear-gradient(90deg, #ff0e49 0%, #ff4609 100%);
            border-radius: 20rpx;
            color: #fff;
            font-size: 22rpx;
            text-align: center;
            padding: 0 15rpx;
            line-height: 40rpx;
            display: inline-block;
            position: absolute;
            right: 16rpx;
            bottom: 18rpx;
            min-width: 64rpx;
          }
        }
      }
    }
  }
  .disabled {
    .strike_shopname .uiconfont {
      color: #fff;
      opacity: 0.6;
    }
    .grabbtn {
      opacity: 0.2;
    }
  }
</style>
