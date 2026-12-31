<template>
  <!--秒杀-->
  <view class="timespike" v-if="isSeckillDisplay && goodsList.length > 0">
    <!--tab-->
    <view class="tline dis_flex">
      <view class="tag">
        <image src="https://i1.mallcoo.cn/sp_mall/6cj6peff-a800-46e1-a200-a3c4759a1398.png"></image>
      </view>
      <scroll-view style="height: 104rpx" class="swiper-box" :current="indexNum" scroll-x="true" :scroll-left="scrollLeft" scroll-with-animation="true" :scroll-into-view="indexNum">
        <view v-for="(item, index) in seckillTimeList" :key="index" :class="'sitem ' + item.itemCur + ' customtime'" :data-index="index" @tap="checkviolation">
          <view :class="item.stateClass">{{ item.showTime }}</view>
          <view class="state">{{ item.state }}</view>
        </view>
      </scroll-view>
    </view>

    <!--列表-->
    <!--秒杀结束提示-->
    <view class="statebox" v-if="clickState == 0"> <view class="iconfont iconmiaosha"></view>本场限时秒杀已结束 </view>
    <!--敬请期待提示-->
    <view class="statebox" v-if="clickState == 3"> <view class="iconfont iconjingqingqidai"></view>敬请期待 </view>
    <!--秒杀提示-->
    <view class="statebox" v-if="clickState == 1 || clickState == 2">
      <view class="iconfont iconshijian"></view>{{ clickState == 1 ? '距结束还剩：' : '距开始还剩：' }}
      <text v-if="surTime.days > 0">{{ surTime.days }}天</text>
      <view class="counttime">
        <text>{{ surTime.hour }}</text
        >：<text>{{ surTime.min }}</text
        >：<text>{{ surTime.sec }}</text>
      </view>
    </view>
    <view class="tlist">
      <view class="inner">
        <view v-for="(item, index) in goodsList" :key="index" class="item" :data-index="index" @tap="gotoPage" :data-url="item.goUrl">
          <view class="pic">
            <image :src="item.PhotoDefault"></image>
            <view class="soldout" v-if="item.IsSaleOut">抢光了</view>
          </view>
          <view class="con">
            <view class="tit doubleline">{{ item.ProductName }}</view>
            <view class="sectit">{{ item.PropertyValueNames }}</view>
            <view class="savenum" v-if="clickState != 0">
              <image src="https://i1.mallcoo.cn/sp_mall/6djep0cf-a0ca-4d50-8ea1-b523291d1426.png"></image>
              省{{ item.DiscountPrice }}元
            </view>
            <view class="price"
              ><text class="num">{{ item.SeckillPrice }}</text
              >元<text class="oldprice">{{ item.MarketPrice }}元</text></view
            >
          </view>
          <view class="purchasebtn" v-if="!item.IsSaleOut">{{ clickState == 1 ? '马上抢' : '看看' }}<text :class="clickState == 1 ? 'arrow-r' : ''"></text></view>
          <view class="purchasebtn" v-if="item.IsSaleOut">看看<text></text></view>
        </view>
      </view>
      <view class="hollowbtn" @tap="checkMore" data-type="1">查看更多</view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        surTime: {
          days: '',
          hour: '',
          min: '',
          sec: '',
        },
        //倒计时消息
        intervalStarted: false,
        //定时器是否开启
        customIntervalStarted: false,
        //普通秒杀定时器
        setTimeInterval: '',
        setTimeIntervalCustome: '',
        seckillTimeList: [],
        //时间段
        goodsList: [],
        //秒杀商品集合
        clickState: 0,
        //选择了 0,已结束；1，抢购中；2，即将开始；3，预告
        isSeckillDisplay: true,
        customeSkillData: {},
        indexNum: '',
        scrollLeft: '',
        dateNow: '',
        dateNowSkill: '',
        dateNowCustomeSkill: '',
        isHavePre: '',
        period: '',
        showCustomeMoreBtn: '',
        customeScrollLeft: '',
        customSkillItemList: '',
        customeLastX: '',
        customeSkillGoodsList: '',
        skillCountDownEnd: false,
        customeSkillCountDownEnd: false,
        customesurTime: {},
        timeDiff: '',
        categoryLineMove: '',
      }
    },

    components: {},
    props: {},
    onShow() {
      this.loadfuc()
    },
    onHide() {
      this.intervalStarted = false
      this.customIntervalStarted = false
      clearInterval(this.setTimeInterval)
      clearInterval(this.setTimeIntervalCustome)
    },

    mounted() {
      this.loadfuc()
    },
    destroyed() {
      this.intervalStarted = false
      this.customIntervalStarted = false
      clearInterval(this.setTimeInterval)
      clearInterval(this.setTimeIntervalCustome)
    },

    methods: {
      loadfuc() {
        if ((this.seckillTimeList != null && this.seckillTimeList.length > 0) || (!!this.customeSkillGoodsList && this.customeSkillGoodsList.length > 0)) {
          if (this.clickState == 1 || this.clickState == 2 || this.customeSkillData.TimeType != 4) {
            const timeDiff = this.timeDiff
            const dateNow = Date.now() - timeDiff
            this.dateNow = dateNow
            this.dateNowSkill = dateNow
            this.dateNowCustomeSkill = dateNow
            this.intervalStarted = false
            this.customIntervalStarted = false
            this.handleInterval()
            this.customeHandleInterval()
          }
        }
        this.getPreGoodsList()
        this.getServerTime()
      },

      //获取是否有预告
      async getPreGoodsList() {
        const self = this
        const url =
          'api/shopping/seckill/index?mid=' + self.$store.getters.mid + '&beginDate=' + self.$common.dateFormat(self.$common.getDay(1, '-'), 'yyyy-MM-dd') + '&endDate=' + self.$common.dateFormat(self.$common.getDay(300, '-'), 'yyyy-MM-dd')
        const res = await this.$axios({
          url: url,
        })
        if (res) {
          let isSeckillDisplay = true

          if (res.d2 != null) {
            isSeckillDisplay = res.d2.IsDisplayIndex
            self.setData({
              isSeckillDisplay: isSeckillDisplay,
            })
          }

          if (res.d != null) {
            let isHavePre = true

            if (res.d.length == 0) {
              isHavePre = false
            }

            self.setData({
              isHavePre: isHavePre,
            })

            if (isSeckillDisplay) {
              self.getPeriodList()
            }
          }
        }
      },
      async getAllPeriodList(data) {
        const self = this
        let url = 'api/shopping/seckill/index?mid=' + self.$store.getters.mid + '&beginDate=' + self.$common.dateFormat(data.startTime, 'yyyy-MM-dd') + '&endDate=' + self.$common.dateFormat(data.endTime, 'yyyy-MM-dd')
        var postData = {
          mid: self.$store.getters.mid,
          beginDate: self.$common.dateFormat(data.startTime, 'yyyy-MM-dd'),
          endDate: self.$common.dateFormat(data.endTime, 'yyyy-MM-dd'),
        }

        if (this.clickState != 3) {
          postData.period = data.period
          url = url + '&period=' + data.period
          this.period = data.period
        }
        const res = await this.$axios({
          url: url,
          data: postData,
        })
        if (res != null && res.d != null) {
          const goodsList = []

          for (var i in res.d) {
            var urlold = 'i1.mallcoo.cn/'
            let url = res.d[i].PhotoDefault

            if (url && url.indexOf(urlold) != -1) {
              url = url.substring(url.indexOf(urlold) + urlold.length)
            }

            res.d[i].PhotoDefault = self.$common.formatImgUrl(url, 180, 180, 4, 80, 'jpg')
            var goUrl = '/v/shopping/detail/detail?id=' + res.d[i].ProductID + '&seckillID=' + res.d[i].SeckillID + '&propertyValueIds=' + res.d[i].PropertyValueIds
            res.d[i].goUrl = goUrl
            goodsList.push(res.d[i])
          }

          self.setData({
            goodsList: goodsList,
          })
        }

        if (res != null && res.d2 != null) {
          const isSeckillDisplay = res.d2.IsDisplayIndex
          self.setData({
            isSeckillDisplay: isSeckillDisplay,
          })
        }
      },
      getSeckillTimelist(list) {
        const self = this
        clearInterval(this.setTimeInterval)

        const seckillTimeList = []
        const today = this.$common.dateFormat(new Date(), 'yyyy-MM-dd')
        let isHaveBuying = false
        let isHaveBeginSoon = false
        let clickState = 0

        for (var i in list) {
          const d = this.$common.getTimePeriod(list[i])
          const data = {}
          data.stateClass = 'time'
          data.startTime = today + ' ' + d.start
          data.endTime = today + ' ' + d.end
          data.showTime = self.$common.dateFormat(data.startTime, 'HH:mm')
          data.period = d.period
          const startT = +new Date(self.$common.dateFormat(data.startTime, 'yyyy/MM/dd HH:mm:ss'))
          const endT = +new Date(self.$common.dateFormat(data.endTime, 'yyyy/MM/dd HH:mm:ss'))
          const now = +new Date()

          if (now >= startT && now <= endT) {
            data.itemCur = 'cur'
            clickState = 1
            data.state = '抢购中'
            isHaveBuying = true
          } else {
            data.itemCur = ''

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

        if (!isHaveBuying) {
          for (const i in seckillTimeList) {
            if (seckillTimeList[i].state == '即将开始') {
              seckillTimeList[i].itemCur = 'cur'
              clickState = 2
              break
            }
          }
        }

        const isHavePre = this.isHavePre

        if (isHavePre) {
          const data = {
            itemCur: '',
            stateClass: 'iconfont iconmiaosha',
            startTime: self.$common.getDay(1, '-'),
            endTime: self.$common.getDay(300, '-'),
            state: '秒杀预告',
          }

          if (!isHaveBeginSoon && !isHaveBuying) {
            data.itemCur = 'cur'
            clickState = 3
          }

          seckillTimeList.push(data)
        } else {
          if (!isHaveBeginSoon && !isHaveBuying) {
            //没有抢购中、即将开始、秒杀预告时默认选中最后一个已结束
            for (const i in seckillTimeList) {
              if (i == seckillTimeList.length - 1) {
                seckillTimeList[i].itemCur = 'cur'
                clickState = 0
              }
            }
          }
        }

        this.seckillTimeList = seckillTimeList
        this.clickState = clickState

        for (const i in seckillTimeList) {
          if (seckillTimeList[i].itemCur == 'cur') {
            this.getAllPeriodList(seckillTimeList[i])
            this.lastX = i
            // console.log('this.data.lastX', this.lastX)

            if (i >= 3) {
              this.scrollLeft = 72 * (i - 1)
            }

            break
          }
        }

        if (clickState == 1 || clickState == 2) {
          this.intervalStarted = false
          this.handleInterval()
        }
      },

      scrollTopEvent(e) {
        const self = this
        const { scrollLeft } = e.detail
        // console.log('scrollLeft', scrollLeft, self.customeScrollWidth)

        if (scrollLeft > self.customeScrollWidth * 2) {
          // if (scrollLeft >= self.data.customeScrollWidth * 3 && self.data.showCustomeMoreBtn) {
          //   self.checkMore({ currentTarget: { dataset: { type: 2 } } })
          // }
          self.setData({
            showCustomeMoreBtn: self.customSkillItemList.length > 6,
          })
        } else {
          self.setData({
            showCustomeMoreBtn: false,
          })
        }
      },

      customcheckviolation(e) {
        const self = this
        clearInterval(this.setTimeIntervalCustome)
        const seckillTimeList = this.customSkillItemList
        const index = e.currentTarget.dataset.index
        if (index == 6) return
        seckillTimeList.forEach((item, idx) => {
          if (index == idx) {
            item.itemCur = 'cur'
          } else {
            item.itemCur = ''
          }
        })
        const LastX = this.customeLastX
        var scrollLeft = 0
        var needScroll = false //点击时在最后一排时 index>leng - 2 ，不用滑动

        if (seckillTimeList.length > 3) {
          if ((index >= 2) & (LastX < index)) {
            scrollLeft = (index - 1) * 144
          } else {
            scrollLeft = (index - 1) * 80
          }

          needScroll = true
        }

        if (needScroll) {
          this.customeScrollLeft = scrollLeft
        }

        this.customSkillItemList = seckillTimeList
        this.customeLastX = index
        self.getSkillItem()
      },

      checkviolation: function (e) {
        let clickState = this.clickState
        let period = 0
        clearInterval(this.setTimeInterval)
        const seckillTimeList = this.seckillTimeList
        const index = e.currentTarget.dataset.index

        for (var i in seckillTimeList) {
          seckillTimeList[i].itemCur = ''

          if (index == i) {
            seckillTimeList[i].itemCur = 'cur'
            period = seckillTimeList[i].period

            if (seckillTimeList[i].state == '已结束') {
              clickState = 0
            } else if (seckillTimeList[i].state == '抢购中') {
              clickState = 1
            } else if (seckillTimeList[i].state == '即将开始') {
              clickState = 2
            } else if (seckillTimeList[i].state == '秒杀预告') {
              clickState = 3
            }
          }
        }

        const LastX = this.lastX
        var scrollLeft = 0
        var needScroll = false //点击时在最后一排时 index>leng - 2 ，不用滑动

        if (seckillTimeList.length > 3) {
          if ((index >= 2) & (LastX < index)) {
            scrollLeft = (index - 1) * 144
          } else {
            scrollLeft = (index - 1) * 72
          }

          needScroll = true
        }

        if (needScroll) {
          this.seckillTimeList = seckillTimeList
          this.clickState = clickState
          this.period = period
          this.scrollLeft = scrollLeft
        } else {
          this.seckillTimeList = seckillTimeList
          this.clickState = clickState
          this.period = period
        }

        this.getAllPeriodList(seckillTimeList[index])

        if (clickState == 1 || clickState == 2) {
          this.intervalStarted = false
          this.handleInterval()
        }
      },
      async getPeriodList() {
        const self = this
        const date = self.$common.dateFormat(new Date(), 'yyyy-MM-dd')
        var postData = {
          activityDate: date,
        }
        const res = await this.$axios({
          url: 'api/shopping/seckill/GetPeriodList?mid=' + self.$store.getters.mid + '&activityDate=' + date,
          data: postData,
        })
        if (res != null && res.d != null) {
          self.getSeckillTimelist(res.d)
        }
      },

      async getCustomeSkillList() {
        const self = this
        const url = `api/shopping/Seckill/GetIndex?mid=${self.$store.getters.mid}&ps=7`
        const res = await this.$axios({
          url: url,
        })
        if (!!res && !!res.d && res.d.IsDisplayIndex && !!res.d.Activities && res.d.Activities.length > 0) {
          const acArr = res.d.Activities
          acArr.forEach((item, index) => {
            if (index == 0) {
              item.itemCur = 'cur'
            } else {
              item.itemCur = ''
            }
          })

          if (acArr.length > 6) {
            acArr.splice(6, 1, {
              Name: '查看更多',
            })
          }

          self.setData({
            customSkillItemList: acArr,
          })
          self.getSkillItem()
        }
      },

      async getSkillItem() {
        const self = this
        const sekillId = self.customSkillItemList.find((items) => items.itemCur == 'cur').Id
        const url = `api/shopping/Seckill/GetActiviy?mid=${self.$store.getters.mid}&seckillId=${sekillId}&pi=1&ps=3`
        const res = await this.$axios({
          url: url,
        })
        if (!!res && !!res.d && !!res.d.Products && res.d.Products.length > 0) {
          const product = res.d.Products
          product.forEach((item) => {
            var urlold = 'i1.mallcoo.cn/'
            var url = item.PhotoDefault

            if (url && url.indexOf(urlold) != -1) {
              url = url.substring(url.indexOf(urlold) + urlold.length)
            }

            item.PhotoDefault = self.$common.formatImgUrl(url, 180, 180, 4, 80, 'jpg')
            var goUrl = '/v/shopping/detail/detail?id=' + item.ProductID + '&seckillID=' + item.SeckillID + '&propertyValueIds=' + item.PropertyValueIds
            item.goUrl = goUrl
          })
          self.setData({
            customeSkillData: res.d,
            customeSkillGoodsList: product,
          })

          if (res.d.TimeType != 4) {
            self.setData({
              customIntervalStarted: false,
            })
            self.customeHandleInterval()
          }
        }
      },

      //处理定时器
      handleInterval: function () {
        if (this.intervalStarted) {
          return
        }

        //todo 开启定时器
        this.intervalStarted = true
        this.skillCountDownEnd = false

        this.timeInterval()
      },
      customeHandleInterval: function () {
        if (this.customIntervalStarted) {
          return
        }

        //todo 开启定时器
        this.customIntervalStarted = true
        this.customeSkillCountDownEnd = false

        this.customeTimeInterval()
      },
      customeTimeInterval: function () {
        const self = this
        const customeSkillTime = self.customeSkillData.ActivityTime

        if (!self.$common.isNullOrEmpty(customeSkillTime)) {
          clearInterval(self.setTimeIntervalCustome)
          var setTimeIntervalCustome = setInterval(function () {
            self.countdown1(customeSkillTime)
          }, 1000)
          self.setData({
            setTimeIntervalCustome: setTimeIntervalCustome,
          })
        }
      },
      timeInterval: function () {
        var self = this
        let skillTime = ''
        const seckillTimeList = this.seckillTimeList

        for (var i in seckillTimeList) {
          if (seckillTimeList[i].itemCur == 'cur') {
            if (this.clickState == 1) {
              skillTime = seckillTimeList[i].endTime
            } else {
              skillTime = seckillTimeList[i].startTime
            }
          }
        }

        if (!self.$common.isNullOrEmpty(skillTime)) {
          clearInterval(self.setTimeInterval)
          var setTimeInterval = setInterval(function () {
            self.countdown(skillTime)
          }, 1000)
          self.setData({
            setTimeInterval: setTimeInterval,
          })
        }
      },
      //倒计时处理
      countdown: function (time) {
        //obj:dom对象 end:过期时间
        const self = this
        var end = +new Date(self.$common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss')) //var customeEnd = +new Date(this.$common.dateFormat(customTime, 'yyyy/MM/dd HH:mm:ss'))

        var now = self.dateNowSkill

        if (now < end) {
          var leftTime = parseInt(end - now)
          var s = Math.floor((leftTime / 1000) % 60)
          var m = Math.floor((leftTime / 1000 / 60) % 60)
          var h = Math.floor((leftTime / 1000 / 60 / 60) % 24)
          var d = Math.floor(leftTime / 1000 / 60 / 60 / 24)

          if (h < 10) {
            h = '0' + h
          }

          if (s < 10) {
            s = '0' + s
          }

          if (m < 10) {
            m = '0' + m
          }

          now += 1000
          self.setData({
            dateNowSkill: now,
          })
          self.setData({
            surTime: {
              hour: h,
              min: m,
              sec: s,
              days: d,
            },
          })
        } else {
          clearInterval(self.setTimeInterval)
          self.setData({
            surTime: {
              hour: '00',
              min: '00',
              sec: '00',
              days: 0,
            },
            skillCountDownEnd: true,
          })
          this.getPreGoodsList()

          if (self.skillCountDownEnd) {
            self.setData({
              intervalStarted: false,
            })
          }
        }
      },
      //倒计时处理
      countdown1: function (time) {
        //obj:dom对象 end:过期时间
        const self = this
        var end = +new Date(self.$common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss')) //var customeEnd = +new Date(this.$common.dateFormat(customTime, 'yyyy/MM/dd HH:mm:ss'))

        var now = self.dateNowCustomeSkill

        if (now < end) {
          var leftTime = parseInt(end - now)
          var s = Math.floor((leftTime / 1000) % 60)
          var m = Math.floor((leftTime / 1000 / 60) % 60)
          var h = Math.floor((leftTime / 1000 / 60 / 60) % 24)
          var d = Math.floor(leftTime / 1000 / 60 / 60 / 24)

          if (h < 10) {
            h = '0' + h
          }

          if (s < 10) {
            s = '0' + s
          }

          if (m < 10) {
            m = '0' + m
          }

          now += 1000
          self.setData({
            dateNowCustomeSkill: now,
          })
          self.setData({
            customesurTime: {
              hour: h,
              min: m,
              sec: s,
              days: d,
            },
          })
        } else {
          clearInterval(self.setTimeIntervalCustome)
          self.setData({
            customesurTime: {
              hour: '00',
              min: '00',
              sec: '00',
              days: 0,
            },
            customeSkillCountDownEnd: true,
          })
          this.getSkillItem()

          if (self.customeSkillCountDownEnd) {
            self.setData({
              customIntervalStarted: false,
            })
          }
        }
      },
      //获取服务器时间
      async getServerTime() {
        const self = this
        const url = 'api/shopping/seckill/getservertime'
        const res = await this.$axios({
          url: url,
        })
        if (res.d != null) {
          const time = res.d
          const dateNow = +new Date(self.$common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
          const timeDiff = Date.now() - dateNow

          self.setData({
            timeDiff: timeDiff,
            dateNowSkill: dateNow,
            dateNowCustomeSkill: dateNow,
            dateNow: dateNow,
          })
        }
      },
      checkMore: function (e) {
        const self = this
        const type = e.currentTarget.dataset.type
        const skillTypeCount = [] //

        if (self.isSeckillDisplay && self.goodsList.length > 0) {
          skillTypeCount.push({
            tit: '限时秒杀',
            type: 1,
            selected: type == 1,
          })
        }

        if (self.customeSkillGoodsList) {
          skillTypeCount.push({
            tit: '普通秒杀',
            type: 2,
            selected: type == 2,
          })
        }

        let url = '/v/shopping/strike/grouplist?clickState=' + this.clickState + '&period=' + this.period + '&skillType=' + type

        if (type == 3) {
          const id = self.customSkillItemList.find((item) => item.itemCur == 'cur').Id
          url = '/v/shopping/strike/shoplist?id=' + id + '&skillType=2'
        }

        this.$common.goRoutePage({ url }) // wx.navigateTo({
        //   url: '../strike/grouplist/index?clickState=' + self.data.clickState + "&period=" + self.data.period,
        // })
      },
      getMorePinTuan: function () {
        const url = 'v/shopping/pintuan/activelist?title=' + this.pinTuanData.Title
        this.$common.goRoutePage({ url })
      },
      eventhandle: function (e) {
        var b = e.detail.scrollLeft / (e.detail.scrollWidth - uni.getSystemInfoSync().windowWidth)
        var categoryLineMove = b * 32
        this.categoryLineMove = categoryLineMove
      },
      // 跳转
      redirectTo: function (e) {
        const url = e.currentTarget.dataset.url //一级页redirectTo

        if (url == this.tabbarList[1].src) {
          this.$common.goRoutePage({ url, routeType: 'replace' })
        } else {
          this.$common.goRoutePage({ url })
        }
      },

      setData(obj) {
        const arr = Object.keys(obj)
        if (!arr.length) return
        arr.forEach((f) => {
          this[f] = obj[f]
        })
      },
    },
  }
</script>

<style lang="scss" scoped>
  @import './mc-shopping-limit.scss';
</style>
