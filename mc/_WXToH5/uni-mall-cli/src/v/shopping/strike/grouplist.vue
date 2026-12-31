<template>
  <view>
    <!--秒杀聚合页-->
    <mc-head backdelta="1" homeurl="123" :title="skillTypeArray.length > 1 ? '' : '限时秒杀'" backgroundValue="transparent"></mc-head>
    <view class="top-check" :style="'height:88rpx;top:' + statusBarHeight + 'px'">
      <template v-if="skillTypeArray.length > 1">
        <view v-for="(item, index) in skillTypeArray" :key="index" class="check-btn" @tap="checkSkillType" :data-index="index">
          <text :class="'btn-top ' + (item.selected ? 'btn-selectd' : 'btn-status')">{{ item.tit }}</text>
          <text class="btn-btm" v-if="item.selected"></text>
        </view>
      </template>
    </view>
    <view class="strikegroup" :style="wrapStyle + ';'">
      <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" @up="upCallback" :down="downOption" @down="downCallback" top="88">
        <scroll-view v-if="skillType == 1" style="height: 160rpx" class="swiper-box hd" :current="indexNum" scroll-x="true" :scroll-left="scrollLeft" scroll-with-animation="true">
          <view v-for="(item, index) in seckillTimeList" :key="index" :class="'item ' + item.itemCur" :data-index="index" @tap="checkviolation">
            <view :class="item.stateClass">{{ item.showTime }}</view>
            <view :class="'state ' + item.bold">{{ item.state }}</view>
          </view>
        </scroll-view>
        <view :class="'slist ' + (skillType == 2 ? 'slistcustome' : '')">
          <view v-for="(item, index) in list" :key="index" class="Sitem" :data-index="index">
            <view class="STitle">
              <view class="box_flex">
                <view class="pic dis_none">
                  <image src="https://iph.href.lu/80x80"></image>
                </view>
                <view class="con">
                  <view class="shopname ellipsis">{{ item.Name }}</view>
                  <view class="statebox" v-if="item.clickState == 1 && !!item.surTime"
                    >距结束还剩：
                    <view class="days" v-if="item.surTime.day > 0">{{ item.surTime.day }}天</view>
                    <view class="counttime">
                      <text>{{ item.surTime.hour }}</text
                      >：<text>{{ item.surTime.min }}</text
                      >：<text>{{ item.surTime.sec }}</text>
                    </view>
                  </view>
                  <view class="statebox" v-if="item.clickState == 2 && !!item.surTime"
                    >距开始还剩：
                    <view class="readydays" v-if="item.surTime.day > 0">{{ item.surTime.day }}天</view>
                    <view class="readytime">
                      <text>{{ item.surTime.hour }}</text
                      >：<text>{{ item.surTime.min }}</text
                      >：<text>{{ item.surTime.sec }}</text>
                    </view>
                  </view>
                  <view class="statebox" v-if="item.clickState == 3">敬请期待</view>
                  <view class="statebox" v-if="item.clickState == 0">本场秒杀已结束</view>
                </view>
              </view>
              <view class="golink" @tap="gotoShop" :data-id="item.ID" :data-period="item.Period">
                秒杀商品<text class="fc_default">{{ item.ItemCount }}</text
                >件<text class="arrow-r"></text>
              </view>
            </view>
            <view class="Scon">
              <view v-for="(item, index2) in item.Products" :key="index2" class="Sbar" @tap="gotoPage" :data-url="item.goUrl">
                <view class="pic">
                  <image :src="item.PhotoDefault" :class="item.IsSaleOut ? 'opacity:0.6' : ''"></image>
                  <view class="soldout" v-if="item.IsSaleOut">抢光了</view>
                  <text class="tag" v-if="clickState != 0">省{{ item.DiscountPrice }}元</text>
                </view>
                <view class="inner">
                  <view class="tit doubleline">{{ item.ProductName }}</view>
                  <view class="money">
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
                </view>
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
        period: -1,
        surTime: {},
        //倒计时消息
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        seckillTimeList: [],
        //时间段
        list: [],
        clickState: -1,
        //选择了 0,已结束；1，抢购中；2，即将开始；3，预告
        loadmsgCustome: '',
        skillType: 1,
        //1 限时秒杀 2 普通秒杀
        skillTypeArray: [],
        dateNow: 0,
        //服务器当前时间
        timeDiff: 0,
        //服务器当前时间与手机当前时间差
        jifen: '积分',
        customeList: [],
        hasSkill: false,
        hasCustomeSkill: false,
        scrollLeft: '',
        indexNum: '',
        loading: false,
        dataNow: '',
        serverTime: '',
        isHavePre: '',
        downOption: {
          auto: false,
        },
        upOption: {
          auto: false,
        },
        getListParametersData: {}, //请求getslit接口时候传的参数以及类型
      }
    },

    components: { MescrollUni },
    props: {},
    onLoad: function () {
      const option = this.$Route.query
      this.jifen = this.$store.getters.ext.jifen
      this.clickState = option.clickState ? option.clickState : -1
      this.period = option.period ? option.period : -1
      this.skillType = this.$common.isNullOrEmpty(option.skillType) ? 0 : option.skillType
      Promise.all([this.getPreGoodsList(true), this.getListCustome()]).then(() => {
        this.dealTitArray()
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.list.length > 0 || (this.seckillTimeList != null && this.seckillTimeList.length > 0 && (this.clickState == 1 || this.clickState == 2))) {
        const timeDiff = this.timeDiff
        const dateNow = Date.now() - timeDiff
        this.dateNow = dateNow
        this.intervalStarted = false
        this.handleInterval()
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
        title: '限时秒杀',
      })
    },
    methods: {
      downCallback() {
        this.getListParametersData = {}
        if (this.skillType == 1) {
          this.getPreGoodsList()
        } else {
          this.getListParametersData = { data: {}, type: 2 }
          this.getList({ num: 1, size: 10 })
        }
        this.getServerTime()
      },
      /*上拉加载的回调: 其中page.num:当前页 从1开始, page.size:每页数据条数,默认10 */
      upCallback(page) {
        if (this.skillType == 1) {
          const curindex = this.seckillTimeList.findIndex((item) => {
            return item.itemCur === 'cur'
          })
          this.getListParametersData = { data: this.seckillTimeList[curindex], type: 1 }
        } else {
          this.getListParametersData = { data: {}, type: 2 }
        }
        this.getList(page)
      },
      checkSkillType: function (e) {
        const index = e.currentTarget.dataset.index
        this.skillTypeArray.forEach((item, idx) => {
          if (idx == index) {
            item.selected = true
          } else {
            item.selected = false
          }
        })
        this.skillType = index + 1
        this.intervalStarted = false
        this.dateNow = 0
        this.timeDiff = 0
        this.period = -1
        if (index + 1 == 1) {
          this.getPreGoodsList()
        } else {
          this.getListParametersData = { data: {}, type: 2 }
          this.mescroll.resetUpScroll()
        }
        clearInterval(this.setTimeInterval)
        this.getServerTime()
      },
      async getPeriodList() {
        const date = this.$common.dateFormat(new Date(), 'yyyy-MM-dd')
        const res = await this.$axios({
          url: `api/shopping/seckill/GetPeriodList?mid=${this.$store.getters.mid}&activityDate=${date}`,
          data: {
            activityDate: date,
          },
        })
        if (res.m === 1 && res?.d?.length) {
          this.getSeckillTimelist(res.d)
        }
      },
      getSeckillTimelist: function (list) {
        clearInterval(this.setTimeInterval)
        this.intervalStarted = false
        const seckillTimeList = []
        const today = this.$common.dateFormat(new Date(), 'yyyy-MM-dd')
        let isHaveBuying = false
        let isHaveBeginSoon = false
        let clickState = this.clickState
        const period = this.period
        for (const i in list) {
          const d = this.$common.getTimePeriod(list[i])
          const data = {}
          data.stateClass = 'time'
          data.startTime = today + ' ' + d.start
          data.endTime = today + ' ' + d.end
          data.showTime = this.$common.dateFormat(data.startTime, 'HH:mm')
          data.period = d.period
          if (period == data.period) {
            data.itemCur = 'cur'
            data.bold = 'f-bold'
          } else {
            data.itemCur = ''
            data.bold = ''
          }
          const startT = +new Date(this.$common.dateFormat(data.startTime, 'yyyy/MM/dd HH:mm:ss'))
          const endT = +new Date(this.$common.dateFormat(data.endTime, 'yyyy/MM/dd HH:mm:ss'))
          const now = +new Date()
          if (now >= startT && now <= endT) {
            data.state = '抢购中'
            isHaveBuying = true
            if (period == -1) {
              data.itemCur = 'cur'
              data.bold = 'f-bold'
              clickState = 1
            }
          } else {
            if (now > endT) {
              data.state = '已结束'
            }
            if (now < startT) {
              data.state = '即将开始'
              isHaveBeginSoon = true
            }
          }
          seckillTimeList.push(data)
        }
        if (!isHaveBuying && period == -1) {
          for (const i in seckillTimeList) {
            if (seckillTimeList[i].state === '即将开始') {
              seckillTimeList[i].itemCur = 'cur'
              seckillTimeList[i].bold = 'f-bold'
              clickState = 2
              break
            }
          }
        }
        const isHavePre = this.isHavePre
        if (isHavePre) {
          const data = {
            itemCur: '',
            stateClass: 'uiconfont uicon-miaosha',
            startTime: this.$common.getDay(1, '-'),
            endTime: this.$common.getDay(300, '-'),
            state: '秒杀预告',
          }
          if (!isHaveBeginSoon && !isHaveBuying && period == -1) {
            data.itemCur = 'cur'
            data.bold = 'f-bold'
            clickState = 3
          }
          if (clickState == 3) {
            data.itemCur = 'cur'
            data.bold = 'f-bold'
          } else {
            data.itemCur = ''
            data.bold = ''
          }
          seckillTimeList.push(data)
        } else {
          if (!isHaveBeginSoon && !isHaveBuying && period == -1) {
            //没有抢购中、即将开始、秒杀预告时默认选中最后一个已结束
            for (const i in seckillTimeList) {
              if (i == seckillTimeList.length - 1) {
                seckillTimeList[i].itemCur = 'cur'
                seckillTimeList[i].bold = 'f-bold'
                clickState = 0
              }
            }
          }
        }
        this.seckillTimeList = seckillTimeList
        this.clickState = clickState
        for (const i in seckillTimeList) {
          if (seckillTimeList[i].itemCur == 'cur') {
            this.getListParametersData = { data: seckillTimeList[i], type: 1 }
            this.mescroll.resetUpScroll()
            if (i >= 3) {
              this.scrollLeft = 300
            } else {
              this.scrollLeft = 0
            }
            break
          }
        }
        if (clickState == 1 || clickState == 2) {
          this.handleInterval()
        }
      },
      checkviolation: function (e) {
        this.intervalStarted = false
        let clickState = this.clickState
        clearInterval(this.setTimeInterval)
        const seckillTimeList = this.seckillTimeList
        const index = e.currentTarget.dataset.index
        for (const i in seckillTimeList) {
          seckillTimeList[i].itemCur = ''
          seckillTimeList[i].bold = ''
          if (index == i) {
            seckillTimeList[i].itemCur = 'cur'
            seckillTimeList[i].bold = 'f-bold'
            if (seckillTimeList[i].state === '已结束') {
              clickState = 0
            } else if (seckillTimeList[i].state === '抢购中') {
              clickState = 1
            } else if (seckillTimeList[i].state === '即将开始') {
              clickState = 2
            } else if (seckillTimeList[i].state === '秒杀预告') {
              clickState = 3
            }
          }
        }
        this.seckillTimeList = seckillTimeList
        this.clickState = clickState
        this.period = seckillTimeList[index].period
        this.getListParametersData = { data: seckillTimeList[index], type: 1 }
        this.mescroll.resetUpScroll()
        if (clickState == 1 || clickState == 2) {
          this.handleInterval()
        }
        if (index >= 3) {
          this.scrollLeft = 300
        } else {
          this.scrollLeft = 0
        }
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
        this.setTimeInterval = setInterval(() => {
          this.countdown()
        }, 1000)
      },
      countdown() {
        const list = this.list
        let dateNow = this.dateNow
        if (list.length == 0) return
        for (const i in list) {
          const item = list[i]
          const end = +new Date(this.$common.dateFormat(item.ActivityTime, 'yyyy/MM/dd HH:mm:ss'))
          const now = this.dateNow
          if (now < end) {
            item.surTime = shoppingUtil.handleCoutdownTimes(now, end)
            list[i] = item
          } else {
            if (item.clickState == 2) {
              item.clickState = 1
              item.ActivityTime = item.endTime
            } else if (item.clickState == 1) {
              item.clickState = 0
            }
          }
        }
        dateNow += 1000
        this.list = list
        this.dateNow = dateNow
        this.$forceUpdate()
      },
      //倒计时处理
      countdown1: function (time) {
        const end = +new Date(this.$common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
        let now = this.dateNow
        if (now < end) {
          now += 1000
          this.surTime = shoppingUtil.handleCoutdownTimes(now, end)
          this.dataNow = now
        } else {
          clearInterval(this.setTimeInterval)
          this.period = -1
          this.intervalStarted = false
          this.surTime = {
            hour: '00',
            min: '00',
            sec: '00',
          }
          this.getPreGoodsList()
        }
      },
      //获取服务器时间
      async getServerTime() {
        const res = await this.$axios({ url: `api/shopping/seckill/getservertime`, data: {} })
        if (res.m === 1 && res?.d) {
          const time = res.d
          const serverTime = +new Date(this.$common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
          const dateNow = +new Date(this.$common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
          const timeDiff = Date.now() - dateNow
          this.timeDiff = timeDiff
          this.dateNow = dateNow
          this.serverTime = serverTime
          this.handleInterval()
        }
      },
      //获取是否有预告
      async getPreGoodsList(onlyCheck) {
        let beginDate = this.$common.dateFormat(this.$common.getDay(1, '-'), 'yyyy-MM-dd')
        if (!onlyCheck) {
          uni.showLoading({
            mask: true,
            title: '加载中...',
          })
        } else {
          beginDate = this.$common.dateFormat(this.$common.getDay(0, '-'), 'yyyy-MM-dd')
        }
        let url = `api/shopping/seckill/GetList?mid=${this.$store.getters.mid}&beginDate=${beginDate}&endDate=${this.$common.dateFormat(this.$common.getDay(300, '-'), 'yyyy-MM-dd')}&pi=1&ps=10`
        if (this.period != -1) {
          url += '&period=' + this.period
        }
        const res = await this.$axios({ url, data: {} })
        if (res.m === 1 && res?.d) {
          uni.hideLoading()
          if (res.d.length > 0 && onlyCheck) {
            this.hasSkill = true
          } else {
            this.isHavePre = res.d.length > 0
            this.getPeriodList()
          }
        } else {
          uni.hideLoading()
        }
      },
      async getListCustome() {
        const res = await this.$axios({ url: `api/shopping/Seckill/GetActiviyList?mid=${this.$store.getters.mid}&pi=1&ps=10`, data: {} })
        if (res.m === 1 && res?.d?.length) {
          this.hasCustomeSkill = true
        }
      },
      async getList(page) {
        let url = ''
        let postData = {}
        if (this.getListParametersData.type == 2) {
          url = `api/shopping/Seckill/GetActiviyList?mid=${this.$store.getters.mid}&pi=${page.num}&ps=10`
        } else {
          url =
            'api/shopping/seckill/GetList?mid=' +
            this.$store.getters.mid +
            '&beginDate=' +
            this.$common.dateFormat(this.getListParametersData.data.startTime, 'yyyy-MM-dd') +
            '&endDate=' +
            this.$common.dateFormat(this.getListParametersData.data.endTime, 'yyyy-MM-dd') +
            '&pi=' +
            page.num +
            '&ps=10'
          postData = {
            mid: this.$store.getters.mid,
            beginDate: this.$common.dateFormat(this.getListParametersData.data.startTime, 'yyyy-MM-dd'),
            endDate: this.$common.dateFormat(this.getListParametersData.data.endTime, 'yyyy-MM-dd'),
            pi: page.num,
            ps: page.size,
          }
          if (this.clickState != 3) {
            postData.period = this.getListParametersData.data.period
            url = url + '&period=' + this.getListParametersData.data.period
          }
        }
        const res = await this.$axios({ url, postData })
        if (res.m === 1 && res?.d) {
          this.mescroll.endSuccess(res.d.length, res.d?.length === page.size)
          if (page.num === 1) this.list = []
          const lists = this.list
          res.d.forEach((item) => {
            item.Products.forEach((products) => {
              products.PhotoDefault = this.$common.formatImgUrl(products.PhotoDefault.replace('//i1.mallcoo.cn/', ''), 192, 192, 4, 80, 'jpg')
              products.goUrl = `/v/shopping/detail/detail?id=${products.ProductID}&seckillID=${products.SeckillID}&propertyValueIds=${products.PropertyValueIds}`
            })
            let activeTime = ''
            if (this.skillType == 1) {
              if (this.clickState == 1) {
                activeTime = this.getListParametersData.data.endTime
              } else {
                activeTime = this.getListParametersData.data.startTime
              }
            }
            let clickState = this.clickState
            if (this.skillType == 2) {
              activeTime = item.ActivityTime
              switch (item.TimeType) {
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
            }
            item.ID = this.skillType == 1 ? item.ID : item.Id
            item.ActivityTime = activeTime
            item.clickState = clickState
            lists.push(item)
          })
          this.list = lists
        } else {
          this.mescroll.endErr()
        }
      },
      dealTitArray() {
        const titarr = []
        let skillType = 0
        if (this.hasSkill) {
          titarr.push({
            tit: '限时秒杀',
            type: 1,
            selected: this.skillType == 1,
          })
          skillType = 1
        }
        if (this.hasCustomeSkill) {
          titarr.push({
            tit: '普通秒杀',
            type: 2,
            selected: this.skillType == 2,
          })
          skillType = 2
        }
        const skillType1 = this.skillType == 0 ? (titarr.length < 2 ? skillType : 1) : this.skillType
        titarr.forEach((item) => {
          if (item.type == skillType1) {
            item.selected = true
          } else {
            item.selected = false
          }
        })
        this.skillTypeArray = titarr
        this.skillType = skillType1
        if (this.skillType == 1) {
          this.getPreGoodsList()
        } else {
          this.getListParametersData = { data: {}, type: 2 }
          this.mescroll.resetUpScroll()
        }
        this.getServerTime()
      },
      gotoShop: function (e) {
        const id = e.currentTarget.dataset.id
        this.$common.goRoutePage({ url: `/v/shopping/strike/shoplist?id=${id}&skillType=${this.skillType}` })
      },
    },
  }
</script>
<style>
  page {
    background-image: url('https://i1.mallcoo.cn/sp_mall/6cr4v338-105e-4087-908a-77569f03b4c9.png');
    height: 100vh;
    background-repeat: no-repeat;
    background-size: 100% auto;
    background-attachment: scroll;
  }
</style>
<style lang="scss" scoped>
  .navbar .mc-head-title {
    background: url(https://i1.mallcoo.cn/sp_mall/64kc9b8d-3258-4ca3-9769-f5b3f1285491.png) no-repeat;
    background-size: 100% auto;
    width: 184rpx;
    height: 88rpx;
    color: transparent;
    position: absolute;
    top: 50%;
    transform: translate(-50%, -50%);
    left: 50%;
    margin-top: 26rpx;
  }
  .strikegroup {
    .hd {
      white-space: nowrap;
      display: flex;
      align-items: flex-start;
      padding: 0 40rpx;
      .item {
        display: inline-block;
        opacity: 0.6;
        color: #fff;
        text-align: center;
        padding: 36rpx 0;
        margin-right: 44rpx;
        .time {
          font-weight: bold;
          font-size: 36rpx;
        }
        .state {
          margin-top: 12rpx;
        }
        &.cur {
          opacity: 1;
          .state {
            background: #fff;
            border-radius: 20rpx;
            color: #ff0e49;
            padding: 2rpx 16rpx 0;
            margin-top: 8rpx;
            line-height: 28rpx;
            vertical-align: middle;
          }
        }
      }
    }
    .slist {
      padding: 0 32rpx;
      .Sitem {
        background: #fff;
        box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.04);
        border-radius: 16rpx;
        margin-bottom: 16rpx;
        padding: 0 32rpx;
        .STitle {
          display: flex;
          align-items: center;
          padding: 32rpx 0;
          border-bottom: 1rpx #eee solid;
          justify-content: space-between;
          .box_flex {
            max-width: 72%;
          }
          .pic {
            margin-right: 16rpx;
            display: inline-block;
            vertical-align: top;
            image {
              width: 80rpx;
              height: 80rpx;
              border: 1rpx #eee solid;
              border-radius: 100%;
            }
          }
          .con {
            display: inline-block;
            max-width: 95%;
            .shopname {
              font-weight: bold;
              font-size: 32rpx;
              margin-bottom: 12rpx;
            }
            .statebox {
              color: #999;
              font-size: 22rpx;
              display: flex;
              align-items: center;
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
              .counttime {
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
                //display:inline-block;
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
          }
          .golink {
            float: right;
            color: #999;
            .arrow-r {
              display: inline-block;
              width: 16rpx;
              height: 16rpx;
              border-color: #ccc;
              border-width: 4rpx 4rpx 0 0;
            }
          }
        }
        .Scon {
          padding: 32rpx 0;
          display: flex;
          .Sbar {
            max-width: 32%;
            &:not(:last-child) {
              margin-right: 23rpx;
            }
            .pic {
              position: relative;
              image {
                width: 192rpx;
                height: 192rpx;
                border-radius: 16rpx;
              }
              .tag {
                position: absolute;
                bottom: -4rpx;
                left: -4rpx;
                background-image: linear-gradient(90deg, #ff0e49 0%, #ff4609 100%);
                border-radius: 16rpx 16rpx 16rpx 4rpx;
                color: #fff;
                font-size: 20rpx;
                padding: 6rpx 10rpx;
              }
              .soldout {
                background: rgba(0, 0, 0, 0.5);
                color: #fff;
                text-align: center;
                width: 112rpx;
                line-height: 48rpx;
                position: absolute;
                top: 50%;
                left: 50%;
                transform: translate(-50%, -50%);
                border-radius: 24rpx;
                z-index: 1;
              }
            }
            .inner {
              .tit {
                margin-top: 8rpx;
                line-height: 32rpx;
                margin-bottom: 10rpx;
                height: 64rpx;
              }
              .money {
                font-size: 20rpx;
                .newprice {
                  color: #ff0e49;
                  .num {
                    font-size: 28rpx;
                    font-weight: bold;
                  }
                }
                .oldprice {
                  text-decoration: line-through;
                  color: #999;
                  margin-left: 4rpx;
                }
              }
            }
          }
        }
      }
    }
    .slistcustome {
      padding: 32rpx;
    }
  }
  .top-check {
    position: absolute;
    background: transparent;
    z-index: 2001;
    width: 380rpx;
    left: 25%;
    border-bottom: 0;
    display: flex;
    top: 44rpx;
    justify-content: center;
    .check-btn {
      display: flex;
      flex-direction: column;
      align-items: center;
      padding: 0 16rpx;
      .btn-top {
        font-size: 30rpx;
        color: #ffffff;
        text-align: center;
        line-height: 30rpx;
        margin-top: 25rpx;
      }
      .btn-btm {
        background: #ffffff;
        border-radius: 2px;
        border-radius: 2px;
        width: 60rpx;
        height: 4rpx;
        margin-top: 15rpx;
      }
      .btn-status {
        opacity: 0.6;
      }
      .btn-selectd {
        font-weight: bold;
      }
    }
  }
</style>
