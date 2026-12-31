<template>
  <!--普通秒杀-->
  <view class="timespike" v-if="customeSkillGoodsList.length > 0">
    <!--tab-->
    <view class="tline dis_flex">
      <view class="tag">
        <image src="https://i1.mallcoo.cn/sp_mall/6ft11b01-e5cc-4694-be83-202ee8b50f51.png"></image>
      </view>
      <scroll-view style="height: 104rpx" class="swiper-box" :current="indexNum" scroll-x="true" :scroll-left="customeScrollLeft" scroll-with-animation="true" :scroll-into-view="indexNum" @scroll="scrollTopEvent">
        <view v-for="(item, index) in customSkillItemList" :key="index" :class="'sitem ' + item.itemCur" id="itemScroll" :data-index="index" @click="customcheckviolation">
          <view class="time timecustome" v-if="index < 6"
            ><text class="customeSize">{{ item.Name | nameFilter }}</text>
          </view>
          <view class="getmores" v-if="index == 6" @click="checkMore" data-type="2">{{ item.Name }}</view>
        </view>
      </scroll-view>
    </view>

    <!--列表-->
    <!--普通秒杀结束提示-->
    <view class="statebox" v-if="customeSkillData.TimeType == 4"> <view class="iconfont iconmiaosha"></view>本场限时秒杀已结束 </view>
    <!--敬请期待提示-->
    <!-- <view class="statebox" wx:if="{{customeSkillData.TimeType==1 || customeSkillData.TimeType==3}}">
    <view class="iconfont iconjingqingqidai"></view>敬请期待
  </view> -->
    <!--普通秒杀提示-->
    <view class="statebox" v-if="customeSkillData.TimeType == 1 || customeSkillData.TimeType == 3 || customeSkillData.TimeType == 2">
      <view class="iconfont iconshijian"></view>{{ customeSkillData.TimeType == 2 ? '距结束还剩：' : '距开始还剩：' }}
      <text class="days" v-if="customesurTime.days > 0">{{ customesurTime.days }}天</text>
      <view class="counttime">
        <text>{{ customesurTime.hour }}</text
        >：<text>{{ customesurTime.min }}</text
        >：<text>{{ customesurTime.sec }}</text>
      </view>
    </view>
    <view class="tlist">
      <view class="inner">
        <view v-for="(item, index) in customeSkillGoodsList" :key="index" class="item" :data-index="index" @click="gotoPage" :data-url="item.goUrl">
          <view class="pic">
            <image :src="item.PhotoDefault"></image>
            <view class="soldout" v-if="item.IsSaleOut">抢光了</view>
          </view>
          <view class="con">
            <view class="tit doubleline">{{ item.ProductName }}</view>
            <view class="sectit">{{ item.PropertyValueNames }}</view>
            <view class="savenum" v-if="customeSkillData.TimeType != 4">
              <image src="https://i1.mallcoo.cn/sp_mall/6djep0cf-a0ca-4d50-8ea1-b523291d1426.png"></image>
              省{{ item.DiscountPrice }}元
            </view>
            <view class="price">
              <text class="num" v-if="item.SKPrice > 0">{{ item.SKPrice }}<text class="font12">元</text></text>
              <text class="num" v-if="item.SKPoints > 0 && item.SKPrice > 0"
                >+{{ item.SKPoints }}<text class="font12">{{ jifen }}</text></text
              >
              <text class="num" v-if="item.SKPoints > 0 && item.SKPrice <= 0"
                >{{ item.SKPoints }}<text class="font12">{{ jifen }}</text></text
              >
              <text class="num" v-if="item.SKPrice <= 0 && item.SKPoints <= 0">{{ item.SKPrice }}<text class="font12">元</text></text>
              <text class="oldprice">{{ item.MarketPrice }}元</text>
            </view>
          </view>
          <view class="purchasebtn" v-if="!item.IsSaleOut"> {{ customeSkillData.TimeType == 2 ? '马上抢' : '去看看' }}<text class="arrow-r"></text></view>
          <view class="purchasebtn" v-if="item.IsSaleOut">去看看<text class="arrow-r"></text></view>
        </view>
      </view>
      <view class="hollowbtn" v-if="customeSkillGoodsList.length > 2" @click="checkMore" data-type="3">查看更多 </view>
    </view>
  </view>
</template>

<script>
  import common from '@/libs/utils/common.js'

  export default {
    data() {
      return {
        surTime: {},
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
        customeSkillData: {
          TimeType: 0,
        },
        customSkillItemList: [],
        indexNum: '',
        customeScrollLeft: '',
        customesurTime: {
          days: [],
          hour: '',
          min: '',
          sec: '',
        },
        jifen: '',
        customeSkillGoodsList: [],
        dateNow: '',
        dateNowSkill: '',
        dateNowCustomeSkill: '',
        isHavePre: '',
        period: '',
        scrollLeft: '',
        showCustomeMoreBtn: '',
        customeLastX: '',
        skillCountDownEnd: false,
        customeSkillCountDownEnd: false,
        timeDiff: '',
        categoryLineMove: '',
      }
    },

    components: {},
    props: {},
    onShow: function () {
      this.loadfuc()
    },
    onHide: function () {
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
    filters: {
      nameFilter(val) {
        if (!val || !val.length) return ''
        if (val.length > 10) {
          return val.slice(0, 10) + '...'
        }
        return val
      },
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
        this.getCustomeSkillList()
        this.getServerTime()
      },

      //获取是否有预告
      async getPreGoodsList() {
        const self = this
        const url = 'api/shopping/seckill/index?mid=' + self.$store.getters.mid + '&beginDate=' + common.dateFormat(common.getDay(1, '-'), 'yyyy-MM-dd') + '&endDate=' + common.dateFormat(common.getDay(300, '-'), 'yyyy-MM-dd')
        const res = await this.$axios({
          url: url,
        })
        if (res) {
          let isSeckillDisplay = true

          if (res != null && res.d2 != null) {
            isSeckillDisplay = res.d2.IsDisplayIndex
            self.setData({
              isSeckillDisplay: isSeckillDisplay,
            })
          }

          if (res != null && res.d != null) {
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
        let url = 'api/shopping/seckill/index?mid=' + self.$store.getters.mid + '&beginDate=' + common.dateFormat(data.startTime, 'yyyy-MM-dd') + '&endDate=' + common.dateFormat(data.endTime, 'yyyy-MM-dd')
        var postData = {
          mid: self.$store.getters.mid,
          beginDate: common.dateFormat(data.startTime, 'yyyy-MM-dd'),
          endDate: common.dateFormat(data.endTime, 'yyyy-MM-dd'),
        }

        if (this.clickState != 3) {
          postData.period = data.period
          url = url + '&period=' + data.period
          this.setData({
            period: data.period,
          })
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

            res.d[i].PhotoDefault = common.formatImgUrl(url, 180, 180, 4, 80, 'jpg')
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
        clearInterval(this.setTimeInterval) // this.setData({
        //   intervalStarted: false,
        // })

        const seckillTimeList = []
        const today = common.dateFormat(new Date(), 'yyyy-MM-dd')
        let isHaveBuying = false
        let isHaveBeginSoon = false
        let clickState = 0

        for (var i in list) {
          const d = common.getTimePeriod(list[i])
          const data = {}
          data.stateClass = 'time'
          data.startTime = today + ' ' + d.start
          data.endTime = today + ' ' + d.end
          data.showTime = common.dateFormat(data.startTime, 'HH:mm')
          data.period = d.period
          const startT = +new Date(common.dateFormat(data.startTime, 'yyyy/MM/dd HH:mm:ss'))
          const endT = +new Date(common.dateFormat(data.endTime, 'yyyy/MM/dd HH:mm:ss'))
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
            startTime: common.getDay(1, '-'),
            endTime: common.getDay(300, '-'),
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

        this.setData({
          seckillTimeList: seckillTimeList,
          clickState: clickState,
        }) //console.log(JSON.stringify(seckillTimeList))

        for (const i in seckillTimeList) {
          if (seckillTimeList[i].itemCur == 'cur') {
            this.getAllPeriodList(seckillTimeList[i])
            this.lastX = i

            if (i >= 3) {
              this.setData({
                scrollLeft: 72 * (i - 1),
              })
            }

            break
          }
        }

        if (clickState == 1 || clickState == 2) {
          this.setData({
            intervalStarted: false,
          })
          this.handleInterval()
        }
      },

      scrollTopEvent(e) {
        const self = this
        const { scrollLeft } = e.detail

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
          this.setData({
            customeScrollLeft: scrollLeft,
          })
        }

        this.setData({
          customSkillItemList: seckillTimeList,
          customeLastX: index,
        })
        self.getSkillItem()
      },

      checkviolation: function (e) {
        // this.setData({
        //   intervalStarted: false,
        // })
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
          this.setData({
            seckillTimeList: seckillTimeList,
            clickState: clickState,
            period: period,
            scrollLeft: scrollLeft,
          })
        } else {
          this.setData({
            seckillTimeList: seckillTimeList,
            clickState: clickState,
            period: period,
          })
        }

        this.getAllPeriodList(seckillTimeList[index])

        if (clickState == 1 || clickState == 2) {
          this.setData({
            intervalStarted: false,
          })
          this.handleInterval()
        }
      },
      async getPeriodList() {
        const self = this
        const date = common.dateFormat(new Date(), 'yyyy-MM-dd')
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

            item.PhotoDefault = common.formatImgUrl(url, 180, 180, 4, 80, 'jpg')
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

        this.setData({
          intervalStarted: true,
          skillCountDownEnd: false,
        }) //todo 开启定时器

        this.timeInterval()
      },
      customeHandleInterval: function () {
        if (this.customIntervalStarted) {
          return
        }

        this.setData({
          customIntervalStarted: true,
          customeSkillCountDownEnd: false,
        }) //todo 开启定时器

        this.customeTimeInterval()
      },
      customeTimeInterval: function () {
        const self = this
        const customeSkillTime = self.customeSkillData.ActivityTime

        if (!common.isNullOrEmpty(customeSkillTime)) {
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
        const self = this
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

        if (!common.isNullOrEmpty(skillTime)) {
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
        var end = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss')) //var customeEnd = +new Date(common.dateFormat(customTime, 'yyyy/MM/dd HH:mm:ss'))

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
        var end = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss')) //var customeEnd = +new Date(common.dateFormat(customTime, 'yyyy/MM/dd HH:mm:ss'))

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
          const dateNow = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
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

        let url = 'v/shopping/strike/grouplist?clickState=' + this.clickState + '&period=' + this.period + '&skillType=' + type

        if (type == 3) {
          const id = self.customSkillItemList.find((item) => item.itemCur == 'cur').Id
          url = 'v/shopping/strike/shoplist?id=' + id + '&skillType=2'
        }

        common.goRoutePage({ url }) // wx.navigateTo({
        //   url: '../strike/grouplist/index?clickState=' + self.data.clickState + "&period=" + self.data.period,
        // })
      },
      getMorePinTuan: function () {
        const url = 'v/shopping/pintuan/activelist?title=' + this.pinTuanData.Title
        common.goRoutePage({ url })
      },
      eventhandle: function (e) {
        var b = e.detail.scrollLeft / (e.detail.scrollWidth - uni.getSystemInfoSync().windowWidth)
        var categoryLineMove = b * 32
        this.setData({
          categoryLineMove: categoryLineMove,
        })
      },
      // 跳转
      redirectTo: function (e) {
        const url = e.currentTarget.dataset.url //一级页redirectTo

        if (url == this.tabbarList[1].src) {
          common.goRoutePage({ url, routeType: 'replace' })
        } else {
          common.goRoutePage({ url })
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
<style>
  @import './mc-shopping-limitnormal.scss';
</style>
