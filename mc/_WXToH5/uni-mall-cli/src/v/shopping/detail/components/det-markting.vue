<template>
  <view>
    <template v-if="skuInfoBoxTemp.showMarkting && marktingType == 1">
      <!--秒杀/拼团条-->
      <view :class="'strikebox ' + (skuInfoBoxTemp.OnGroupingType == 1 ? 'pintimebox' : '')" v-if="skuInfoBoxTemp.OnGroupingType == 1 || skuInfoBoxTemp.IsInSeckill">
        <view class="lbox">
          <view class="newprice">
            <text class="num" v-if="skuInfoBoxTemp.showPrice > 0">{{ skuInfoBoxTemp.showPrice }}</text>
            <text v-if="skuInfoBoxTemp.showPrice > 0">元</text>
            <text v-if="skuInfoBoxTemp.showPoint > 0 && skuInfoBoxTemp.showPrice > 0">+</text>
            <text class="num" v-if="skuInfoBoxTemp.showPoint > 0">{{ skuInfoBoxTemp.showPoint }}</text>
            <text v-if="skuInfoBoxTemp.showPoint > 0">{{ jifen }}</text>
          </view>
          <view class="oldprice">{{ skuInfoBoxTemp.MarketPrice }}元</view>
        </view>
        <view class="rbox" v-if="surTime.isShow">
          <view :class="'td ' + (skuInfoBoxTemp.OnGroupingType == 1 ? 'pintdcolor' : '')"> <view class="uiconfont uicon-wait"></view>距结束还剩： </view>
          <view :class="'bd ' + (skuInfoBoxTemp.OnGroupingType == 1 ? 'pintdcolor' : '')"
            ><text :class="skuInfoBoxTemp.OnGroupingType == 1 ? 'pindays' : 'days'" v-if="surTime.day > 0">{{ surTime.day }}天</text>
            <view :class="skuInfoBoxTemp.OnGroupingType == 1 ? 'pincoutdown' : 'countdown'">
              <text>{{ surTime.hour }}</text
              >:<text>{{ surTime.min }}</text
              >:<text>{{ surTime.sec }}</text>
            </view>
          </view>
        </view>
      </view>
      <!--秒杀/拼团预告-->
      <view :class="'strikeboxPreview ' + (skuInfoBoxTemp.showgroupPreview && skuInfoBoxTemp.showPreviewActiveTime ? 'pintimeboxPreview' : '')" v-if="skuInfoBoxTemp.showPreviewActiveTime">
        <view class="lboxPreview">
          <view class="newpricePreview">
            <text class="numPreview" v-if="skuInfoBoxTemp.showPrice > 0">{{ skuInfoBoxTemp.showPrice }}</text>
            <text v-if="skuInfoBoxTemp.showPrice > 0">元</text>
            <text v-if="skuInfoBoxTemp.showPrice > 0 && skuInfoBoxTemp.showPoint > 0">+</text>
            <text v-if="skuInfoBoxTemp.showPoint > 0">{{ skuInfoBoxTemp.showPoint }}</text>
            <text v-if="skuInfoBoxTemp.showPoint > 0">{{ jifen }}</text>
          </view>
          <view class="oldpricePreview" v-if="skuInfoBoxTemp.showskillPreview">{{ skuInfoBoxTemp.SkuPrice }}元 </view>
        </view>
        <view class="rboxPreview" v-if="surTime.isShow && surTime.type == 1">
          <view class="tdPreview">{{ surTime.str }}</view>
        </view>
        <view class="rboxPreview1" v-if="surTime.isShow && surTime.type == 2">
          <view class="tdPreview1">距开始 {{ surTime.time.hour }}:{{ surTime.time.min }}:{{ surTime.time.sec }}</view>
          <view class="bdPreview1">{{ surTime.str }}</view>
        </view>
      </view>
    </template>
    <template v-if="marktingType == 2">
      <!--优惠活动 -->
      <view class="d-actis">
        <view class="item" @click="discountbar1" v-if="!!shopdetail.promotionNewArray && shopdetail.promotionNewArray.length > 0 && !skuInfoBoxTemp.IsInSeckill">
          <view class="itemdiscount">
            <text class="name">优惠</text>
            <view class="discountContainer">
              <view v-for="(item, index) in shopdetail.promotionNewArray" :key="index" class="discountbox ellipsis" :style="item.widthcouponClass">
                <view class="symbolbox">{{ item.title }}</view>
                <block v-if="item.type == 200">
                  <text class="circlecounpon" v-for="(contentItem, index2) in item.content" :key="index2">{{ contentItem.PromotionName }}</text>
                </block>
                <text v-if="item.type == 300 || item.type == 600" class="word">{{ item.content }}</text>
              </view>
            </view>
            <view class="dfr">
              <view class="arrow-r"></view>
            </view>
          </view>
        </view>
        <view class="item" @click="discountbar2" v-if="skuInfoBoxTemp.isShowActiveMark">
          <view class="itemdiscount">
            <text class="name">活动</text>
            <view class="discountContainer">
              <view v-for="(item, index) in skuInfoBoxTemp.activeMarkData" :key="index" class="discountbox ellipsis">
                <view class="symbolbox">{{ item.tit }}</view>
                <text class="word">{{ item.subtit }}</text>
              </view>
            </view>
            <view class="dfr">
              <view class="arrow-r"></view>
            </view>
          </view>
        </view>
      </view>
      <!--优惠弹框-->
      <view :class="'mask ' + (isShowdiscount1 ? 'dis_block' : 'dis_none')" @touchmove.stop.prevent="preventTouchMove" @click="closediscount1" disable-scroll="true"></view>
      <view class="poppay_panel" :style="isShowdiscount1 ? 'bottom:0' : 'bottom:-100%'">
        <view class="inner">
          <!--标题-->
          <view class="tit font16"
            >优惠详情
            <text class="closebtn" @click="closediscount1">×</text>
          </view>
          <scroll-view class="discon" scroll-y bindscroll="scroll" style="height: 650rpx">
            <view class="item" v-for="(item, index) in shopdetail.promotionPopArray" :key="index">
              <view class="dtit">{{ item.title }}</view>
              <view class="lineContainer" @click="gotoDiscountShopList" :data-url="item.url">
                <view class="acon">{{ item.content }}</view>
                <view class="dfr">
                  <view class="arrow-r"></view>
                </view>
              </view>
            </view>
            <view class="item" v-if="shopdetail.showcoupontips">
              <view class="dtit" v-if="promotionCouponList != null || promotionCouponList.length > 0">可领优惠券 </view>
              <view class="con" v-if="promotionCouponList != null && promotionCouponList.length > 0">
                <view :class="'dcon ' + (!!shopdetail.promotionPopArray && shopdetail.promotionPopArray.length ? '' : 'fixheight')" v-if="promotionCouponList != null && promotionCouponList.length > 0">
                  <view v-for="(item, index) in promotionCouponList" :key="index" :class="'bar dis_flex ' + (item.IsReceived || item.NonStock ? 'disabled' : '')">
                    <view class="rightbox">
                      <view :class="'rightbox-top ' + (item.IsReceived || item.NonStock ? 'top-status--gray' : '')">
                        <view class="top-sign" v-if="item.CouponType == 1">￥</view>
                        <view :class="item.priceClass">{{ item.Price }}</view>
                        <view class="top-dismoney" v-if="item.CouponType == 2">折</view>
                      </view>
                      <view class="rightbox-bottom">{{ item.Deductible == 0 ? '无门槛' : '满' + item.Deductible + '可用' }}</view>
                    </view>
                    <view class="box_flex">
                      <view class="archname">{{ item.CouponName }}</view>
                      <view class="word">{{ item.CouponExp }}</view>
                    </view>
                    <view class="getbtn" v-if="item.NonStock">券已领光</view>
                    <view class="getbtn" @click="userGetCoupon" v-else-if="!item.IsReceived" :data-couponid="item.Id">立即领取 </view>
                    <view class="getbtn" v-else-if="item.IsReceived">已领取</view>
                  </view>
                </view>
              </view>
              <!--券领完-->
              <view class="sorrypop" v-if="promotionCouponList == null || promotionCouponList.length < 1">
                <image src="https://i1.mallcoo.cn/sp_mall/7du1lf45-0f10-4aec-9eda-0b1d570bd6b3.png"></image>
                <view class="txt">优惠券领完了</view>
              </view>
            </view>
          </scroll-view>
        </view>
      </view>
      <!--活动弹框-->
      <view :class="'mask ' + (isShowdiscount2 ? 'dis_block' : 'dis_none')" @touchmove.stop.prevent="preventTouchMove" @click="closediscount2"></view>
      <view class="poppay_panel" :style="isShowdiscount2 ? 'bottom:0' : 'bottom:-100%'" @touchmove.stop.prevent="preventTouchMove">
        <view class="inner">
          <!--标题-->
          <view class="tit font16"
            >活动详情
            <text class="closebtn" @click="closediscount2">×</text>
          </view>
          <view class="discon">
            <view class="item" v-if="skuInfoBoxTemp.OnDisType == 1">
              <view class="dtit">推广</view>
              <view class="disitem">
                <view class="topbox" @click="gotoPage" data-url="/v/shopping/pintuan/activelist?pageType=1">
                  <image class="img" src="https://i1.mallcoo.cn/sp_mall/6erehed6-8da9-48d3-a524-a8ad6df28803.png"> </image>
                  <view class="rightbox">
                    <view class="title">该商品正在参与小分享赚大钱活动</view>
                    <view class="subtit">分享此商品给好友，好友下单并确认收货后15天即可获得佣金</view>
                    <view class="btm">
                      <view class="notice">注意：分销商品最长维权期限为15天</view>
                      <view class="btn">查看详情</view>
                    </view>
                  </view>
                </view>
              </view>
            </view>
            <view class="item" v-if="skuInfoBoxTemp.IsInSeckill">
              <view class="dtit">秒杀</view>
              <view class="acon f-bold">该商品参与秒杀活动，不与其他优惠同享</view>
            </view>
          </view>
        </view>
      </view>
    </template>
  </view>
</template>
<script>
  import shoppingcommon from '../../util'
  export default {
    data() {
      return {
        skuInfoBoxTemp: {},
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        surTime: { isShow: false },
        servertimeStr: '',
        isShowdiscount1: false,
        isShowdiscount2: false,
        shopdetail: {},
        promotionCouponList: [],
        jifen: '积分',
      }
    },
    props: {
      skuInfoBoxObj: {
        type: Object,
        default: () => {},
      },
      shopdetailObj: {
        type: Object,
        default: () => {},
      },
      // 用于区分拼团秒杀1，活动优惠2
      marktingType: {
        type: [Number, String],
        default: 0,
      },
    },
    watch: {
      skuInfoBoxObj: {
        handler: function (val) {
          this.skuInfoBoxTemp = val
          if (this.skuInfoBoxTemp?.showMarkting && this.marktingType == 1) {
            clearInterval(this.setTimeInterval)
            this.getServerTime()
          }
        },
        immediate: true,
        deep: true,
      },
      shopdetailObj: {
        handler: function (val) {
          if (val?.PromotionTypeList != null && !this.$common.isNullOrEmpty(this.$store.getters.token) && this.marktingType == 2 && !!this.shopdetail) {
            this.handlepromotionAndQuan(JSON.parse(JSON.stringify(val)))
          }
        },
        immediate: true,
        deep: true,
      },
    },
    mounted() {
      this.jifen = this.$store.getters.ext.jifen
    },
    methods: {
      preventTouchMove() {},
      handlepromotionAndQuan(data) {
        data.promotionNewArray = []
        data.discountStr = ''
        // 有优惠去获取商户的券
        if (data?.PromotionTypeList && this.$common.isLogin()) {
          let discountStr = ''
          const discountID = []
          let medalStr = ''
          const medalID = []
          const couponarry = []
          data.PromotionTypeList.forEach((itemPro, index) => {
            if (itemPro.PromotionType == 200) {
              couponarry.push(itemPro)
            }
            //  //满减优惠新增  以及勋章需要具体到SKU
            const promotionIsContainNowSKU = itemPro.Extent?.PropertyValueIds.findIndex((items) => {
              return data.choosePropertyIds == items
            })
            if (itemPro?.Extent?.IsAll || promotionIsContainNowSKU > -1) {
              if (itemPro.PromotionType == 300) {
                discountStr += itemPro.PromotionName
                discountID.push(itemPro.RefId)
              }
              if (itemPro.PromotionType == 600) {
                medalStr += itemPro.PromotionName
                medalID.push(itemPro.RefId)
              }
            }
          })
          const widthc = 560 * (this.windowWidth / 750)
          if (couponarry.length > 0) {
            data.promotionNewArray.push({ type: 200, title: '领券', content: couponarry.slice(0, 3), widthcouponClass: `width:${widthc}px`, suba: [] })
          }
          const promotionPopArray = []
          if (discountStr !== '') {
            data.promotionNewArray.push({ type: 300, title: '满减', content: discountStr, widthcouponClass: `width:${widthc}px` })
            promotionPopArray.push({ title: '满减', content: discountStr, url: `v/shopping/productlist?refids=${JSON.stringify(discountID)}&refType=1` })
          }
          if (medalStr !== '') {
            medalStr = medalStr.replace(/\\n/g, '\n')
            data.promotionNewArray.push({ type: 600, title: '勋章', content: medalStr, widthcouponClass: `width:${widthc}px` })
            promotionPopArray.push({ title: '勋章', content: medalStr, url: `v/shopping/productlist?refids=${JSON.stringify(medalID)}&refType=10` })
          }
          data.promotionPopArray = promotionPopArray
          data.showcoupontips = false
          if (couponarry.length > 0) {
            this.getShopCoupon()
            data.showcoupontips = true
          }
          this.shopdetail = data
        }
      },
      //用户领取优惠券
      async userGetCoupon(e) {
        const couponid = e.currentTarget.dataset.couponid
        const res = await this.$axios({ url: `api/shopping/Promotion/UserGetCoupon?_mid=${this.$store.getters.mid}&id=${couponid}&openid=${this.$store.getters.miniOpenId || ''}`, data: {} })
        if (res.m === 1) {
          this.getShopCoupon()
          this.$common.showToast('领取成功')
        } else {
          this.$common.showToast(this.$common.isNullOrEmpty(res?.e) ? '领取失败' : res.e)
        }
      },
      //获取商户券
      async getShopCoupon() {
        const res = await this.$axios({ url: `api/shopping/Promotion/GetReceiveCouponList?_mid=${this.$store.getters.mid}`, data: { shopIds: [this.shopdetail.ShopID] } })
        if (res?.d?.length) {
          res.d.forEach((item) => {
            item.priceClass = (item.Price + '').length >= 5 ? 'top-moneys' : 'top-money'
          })
          this.promotionCouponList = res.d
        } else {
          this.promotionCouponList = []
        }
        this.$forceUpdate()
      },
      //跳转到优惠商品列表
      gotoDiscountShopList(e) {
        this.$common.goRoutePage({ url: e.currentTarget.dataset.url })
        this.isShowdiscount1 = false
      },
      //获取服务器时间
      async getServerTime() {
        const res = await this.$axios({ url: `api/shopping/seckill/getservertime`, data: {} })
        if (res?.d) {
          this.serverTime = +new Date(this.$common.dateFormat(res.d, 'yyyy/MM/dd HH:mm:ss'))
          this.servertimeStr = new Date(this.$common.dateFormat(res.d, 'yyyy/MM/dd HH:mm:ss'))
          this.intervalStarted = false
          this.handleInterval()
        }
      },
      //处理定时器
      handleInterval() {
        if (this.intervalStarted) {
          return
        }
        this.intervalStarted = true
        this.timeInterval()
      },
      timeInterval() {
        this.setTimeInterval = setInterval(() => {
          this.countdown()
        }, 1000)
      },
      //倒计时处理
      countdown() {
        //obj:dom对象 end:过期时间
        const skudata = this.skuInfoBoxTemp
        const time = skudata.onactiveTime
        let now = this.serverTime
        if (this.$common.isNullOrEmpty(time)) {
          clearInterval(this.setTimeInterval)
          return
        }
        const end = +new Date(this.$common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
        let strtime = {}
        if (now < end) {
          const strtimes = shoppingcommon.handleCoutdownTimes(now, end)
          now += 1000
          if (skudata.showPreviewActiveTime) {
            var iday = this.time2(this.$common.dateFormat(time, 'yyyyMMddHHmmss'))
            strtime.type = 1
            if (iday > 2) {
              strtime.str = `${iday}天后开抢`
              clearInterval(this.setTimeInterval)
            } else if (iday === 2) {
              strtime.str = `后天${this.$common.dateFormat(time, 'HH:mm')}开抢`
              clearInterval(this.setTimeInterval)
            } else if (iday === 1) {
              strtime.str = `明天${this.$common.dateFormat(time, 'HH:mm')}开抢`
              clearInterval(this.setTimeInterval)
            } else if (iday < 1) {
              strtime.type = 2
              strtime.str = `今天${this.$common.dateFormat(time, 'HH:mm')}开抢`
              strtime.time = {
                hour: strtimes.hour,
                min: strtimes.min,
                sec: strtimes.sec,
              }
            }
          }
          if (skudata.showOnActiveTime) {
            strtime = strtimes
          }
        } else {
          // if (skudata.showOnActiveTime ){
          clearInterval(this.setTimeInterval)
          this.intervalStarted = false
          this.surTime = {
            day: '0',
            hour: '00',
            min: '00',
            sec: '00',
          }
          // this.getdetail()
        }
        strtime.isShow = true
        this.surTime = strtime
        this.serverTime = now
      },
      time2(data) {
        const date = data.toString()
        const year = date.substring(0, 4)
        const month = date.substring(4, 6)
        const day = date.substring(6, 8)
        const d1 = new Date(year + '/' + month + '/' + day) //服务器时间
        const dd = this.servertimeStr
        const y = dd.getFullYear()
        const m = dd.getMonth() + 1
        const d = dd.getDate()
        const d2 = new Date(y + '/' + m + '/' + d)
        const iday = parseInt(d1 - d2) / 1000 / 60 / 60 / 24
        return iday
      },
      //优惠弹框
      discountbar1() {
        if (!this.$common.isNullOrEmpty(this.$store.getters.token)) {
          this.isShowdiscount1 = true
          this.handlepopscroll(true)
        } else {
          this.$common.goAuthPage({ url: this.pageUrl })
        }
      },
      closediscount1() {
        this.isShowdiscount1 = false
        this.handlepopscroll(false)
      },
      //活动弹框
      discountbar2() {
        this.isShowdiscount2 = true
        this.handlepopscroll(true)
      },
      closediscount2() {
        this.isShowdiscount2 = false
        this.handlepopscroll(false)
      },
      handlepopscroll(popstatus) {
        this.$emit('popscroll', popstatus)
      },
    },
  }
</script>
<style lang="scss" scoped>
  .strikebox {
    background: url(https://i1.mallcoo.cn/sp_mall/6dk74998-517a-4395-b463-f20153f42d94.png) no-repeat;
    background-size: 100% auto;
    height: 104rpx;
    display: flex;
    justify-content: space-between;
    align-items: center;

    .lbox {
      color: #fff;
      padding-left: 130rpx;
      .newprice {
        font-weight: bold;
        .num {
          font-size: 48rpx;
        }
      }
      .oldprice {
        opacity: 0.6;
        text-decoration: line-through;
      }
    }
    .rbox {
      text-align: center;
      width: 262rpx;
      margin-top: -10rpx;
      padding-left: 20rpx;

      .td {
        color: #fe6700;
        margin-bottom: 24rpx;
        font-size: 20rpx;
        .uiconfont {
          font-size: 20rpx;
          margin-right: 8rpx;
          display: inline-block;
        }
      }

      .bd {
        font-size: 22rpx;
        display: flex;
        justify-content: center;
        color: #e2d7cf;
        margin-top: 12rpx;
        .days {
          color: #fe6700;
          margin-right: 6rpx;
          font-weight: bold;
          white-space: nowrap;
        }
        .pindays {
          color: #f71471;
          margin-right: 6rpx;
          font-weight: bold;
          white-space: nowrap;
        }
        .countdown {
          text {
            background: #fe6700;
            border-radius: 8rpx;
            color: #fff;
            padding: 8rpx 6rpx;
            margin: 0 6rpx;
          }
        }
        .pincoutdown {
          text {
            background: #f71471;
            border-radius: 8rpx;
            color: #fff;
            padding: 8rpx 6rpx;
            margin: 0 6rpx;
          }
        }
      }
      .pintdcolor {
        color: #f71471;
      }
    }
  }
  .pintimebox {
    background: url(https://i1.mallcoo.cn/sp_mall/60mdt29e-925a-484e-b89f-121a9be43cfb.png) no-repeat;
    background-size: 100% auto;
  }
  .strikeboxPreview {
    background: url(https://i1.mallcoo.cn/sp_mall/6bl8d93b-c1b6-4ac3-9c99-798d4bdeda44.png) no-repeat;
    background-size: 100% auto;
    height: 104rpx;
    display: flex;
    justify-content: space-between;
    align-items: center;
    .lboxPreview {
      color: #fff;
      padding-left: 150rpx;
      .newpricePreview {
        font-weight: bold;
        .numPreview {
          font-size: 48rpx;
        }
      }
      .oldpricePreview {
        opacity: 0.6;
        text-decoration: line-through;
      }
    }
    .rboxPreview {
      text-align: center;
      width: 262rpx;
      padding-left: 20rpx;
      .tdPreview {
        background: linear-gradient(to right, #fd5c4c 100%, #f83c60 100%);
        font-size: 28rpx;
        letter-spacing: 0;
        font-weight: bold;
        background-clip: content-box;
        -webkit-background-clip: text;
        color: transparent;
      }
    }
    .rboxPreview1 {
      text-align: center;
      width: 262rpx;
      padding-left: 20rpx;
      display: block;
      .tdPreview1 {
        font-size: 20rpx;
        line-height: 20rpx;
        letter-spacing: 0;
        font-weight: bold;
        color: #f83d60;
        padding: 10rpx;
      }
      .bdPreview1 {
        background: linear-gradient(to right, #fd5c4c 100%, #f83c60 100%);
        font-size: 24rpx;
        line-height: 24rpx;
        letter-spacing: 0;
        font-weight: bold;
        text-align: center;
        border-radius: 8rpx;
        color: #fff;
        padding: 10rpx;
        width: 210rpx;
        height: 44rpx;
        margin-left: 20rpx;
      }
    }
  }
  .pintimeboxPreview {
    background: url(https://i1.mallcoo.cn/sp_mall/6dm4t5a2-ae89-4d25-a372-07ae45d5af03.png) no-repeat;
    background-size: 100% auto;
  }
  .d-actis {
    border-top: 1rpx $border-gray-color solid;
    padding: 0 32rpx;
    background: #fff;
    .item {
      padding: 30rpx 0;
      display: flex;
      align-items: center;
      .itemdiscount {
        display: flex;
        flex-direction: row;
      }
      .name {
        font-size: 26rpx;
        color: #444444;
        margin-right: 24rpx;
        vertical-align: middle;
        width: 55rpx;
        font-family: PingFangSC-Semibold;
        padding-bottom: 10rpx;
        padding-top: 10rpx;
      }
      .word {
        margin-top: 3rpx;
        .tag {
          border-radius: 8rpx;
          width: 56rpx;
          height: 30rpx;
          background: #f76a49;
          font-size: 20rpx;
          line-height: 20rpx;
          opacity: 0.96;
          color: #fff;
          text-align: center;
          padding: 5rpx;
        }
        .text {
          max-width: 80%;
          color: #444444;
          font-size: 24rpx;
          margin-left: 20rpx;
        }
        .contents {
          padding-left: 10rpx;
        }
      }
      .getarch {
        background-image: $btn-bg;
        color: #fff;
        text-align: center;
        padding: 10rpx 20rpx 8rpx;
        border-radius: 28rpx;
        font-weight: bold;
        display: inline-block;
        margin-right: 10rpx;
      }
      .arrow-r {
        width: 16rpx;
        height: 16rpx;
        display: inline-block;
        margin-right: 6rpx;
        margin-top: 20rpx;
      }
      &:not(:last-child) {
        border-bottom: 1rpx $border-gray-color solid;
      }
      .discountContainer {
        display: flex;
        flex-direction: column;
        align-content: space-between;
        .discountbox {
          padding-bottom: 10rpx;
          display: flex;
          flex-direction: row;
          padding-top: 10rpx;

          .symbolbox {
            border-radius: 4rpx;
            background: #f76a49;
            font-size: 20rpx;
            opacity: 0.96;
            color: #fff;
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 4rpx;
            height: 30rpx;
          }
          .word {
            margin-left: 15rpx;
            font-size: 24rpx;
            color: #444444;
            overflow: hidden;
            text-overflow: ellipsis; //超出部分以省略号显示
            white-space: nowrap;
            width: 500rpx;
          }

          .circlecounpon {
            background: rgba(255, 255, 255, 0.6);
            display: flex;
            flex-direction: column;
            position: relative; //设置定位
            border: 1rpx solid rgba(247, 106, 73, 0.6);
            margin-left: 16rpx;
            font-size: 20rpx;
            color: #f76a49;
            text-align: center;
            padding: 5rpx 15rpx;
            border-radius: 5rpx;

            &::before {
              content: '';
              width: 15rpx;
              height: 15rpx;
              display: block;
              background: #fff;
              position: absolute;
              top: 50%;
              left: -10rpx;
              transform: translateY(-50%);
              border-right: 1rpx solid rgba(247, 106, 73, 0.6);
              border-radius: 0 50% 50% 0;
            }

            &::after {
              content: '';
              width: 15rpx;
              height: 15rpx;
              display: block;
              background: #fff;
              position: absolute;
              top: 50%;
              right: -10rpx;
              transform: translateY(-50%);
              border-radius: 50% 0 50% 50%;
              border-left: 1rpx solid rgba(247, 106, 73, 0.6);
            }
          }
        }
      }
      .dfr {
        padding-left: 25rpx;
      }
    }
  }
  /*弹框*/
  .poppay_panel {
    transition: bottom 0.5s ease;
    height: calc(764rpx + var(--safe-bottom));
    border-radius: 30rpx 30rpx 0 0;
    background-color: $block-bg-white;
    position: fixed;
    bottom: -100%;
    left: 0;
    right: 0;
    z-index: 101;
    padding-bottom: var(--safe-bottom);

    .tit {
      text-align: center;
      font-size: $h3-font-size;
      line-height: 32rpx;
      color: $gray-500;
      position: relative;
      padding: 30rpx 0;
      .closebtn {
        display: block;
        position: absolute;
        top: 16rpx;
        right: 16rpx;
        width: 60rpx;
        line-height: 60rpx;
        text-align: center;
        color: $gray-300;
        z-index: 101;
        font-size: 50rpx;
      }
    }

    .discon {
      padding-top: 32rpx;
      .item {
        margin-bottom: 28rpx;
        font-size: 28rpx;
        .dtit {
          margin-bottom: 16rpx;
          padding: 0 32rpx;
          font-size: 26rpx;
          color: #999999;
        }
        .disitem {
          background: rgba(247, 106, 73, 0.08);
          border: 4rpx solid rgba(247, 106, 73, 0.8);
          border-radius: 24rpx;
          border-radius: 24rpx;
          padding: 10rpx 32rpx;
          margin: 32rpx;
          .topbox {
            display: flex;
            justify-content: space-between;
            margin: 32rpx 0;
            .img {
              width: 64rpx;
              height: 80rpx;
            }
            .rightbox {
              display: flex;
              flex-direction: column;
              margin-left: 24rpx;
              .title {
                font-size: 28rpx;
                color: #f76a49;
                letter-spacing: 0;
                line-height: 28rpx;
                margin-bottom: 8rpx;
              }
              .subtit {
                font-size: 22rpx;
                color: #999999;
                letter-spacing: 0;
                line-height: 30rpx;
              }
            }
            .btm {
              display: flex;
              justify-content: space-between;
              margin-top: 32rpx;
              .notice {
                font-size: 22rpx;
                color: #f76a49;
                letter-spacing: 0;
                line-height: 22rpx;
                margin-bottom: 8rpx;
                margin-bottom: 24rpx;
              }
              .btn {
                width: 144rpx;
                height: 48rpx;
                line-height: 48rpx;
                color: #fff;
                font-size: 24rpx;
                text-align: center;
                background: #f76a49;
                border-radius: 28rpx;
                border-radius: 28rpx;
              }
            }
          }
        }
        .lineContainer {
          display: flex;
          flex-direction: row;
          justify-content: space-between;
          .acon {
            padding: 0 0 0 32rpx;
            white-space: pre-wrap;
          }
          .dfr {
            padding-right: 30rpx;
            padding-top: 8rpx;
          }
        }

        .con {
          .bar {
            background: #fff;
            box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
            border-radius: 16rpx;
            padding: 44rpx 20rpx;
            margin-top: 16rpx;
            justify-content: space-between;
            .rightbox {
              border-right: 1rpx solid #e8e8f1;
              display: flex;
              flex-direction: column;
              margin-right: 20rpx;
              padding-right: 20rpx;
              width: 150rpx;
              .rightbox-top {
                display: flex;
                color: $theme-color;
                margin-bottom: 10rpx;
                justify-content: center;
                .top-sign {
                  font-size: 28rpx;
                  padding-top: 10rpx;
                }
                .top-money {
                  font-size: 60rpx;
                  font-weight: bold;
                }
                .top-moneys {
                  font-size: 40rpx;
                  font-weight: bold;
                }
                .top-dismoney {
                  font-size: 28rpx;
                  padding-top: 28rpx;
                  margin-left: 5rpx;
                }
              }
              .top-status--gray {
                color: #999;
              }
              .rightbox-bottom {
                font-size: 20rpx;
                color: #666;
                text-align: center;
              }
            }
            .box_flex {
              max-width: 50%;
            }
            .archname {
              color: #444;
              font-size: 28rpx;
              margin-bottom: 16rpx;
              font-weight: bold;
              @extend %ellipsis;
            }
            .word {
              color: #999;
              font-size: 22rpx;
              @extend %ellipsis;
            }
            .word--red {
              color: #f76a49;
            }
            .getbtn {
              background-image: $btn-bg;
              color: #fff;
              border-radius: 200rpx;
              text-align: center;
              padding: 16rpx 22rpx;
              font-size: 24rpx;
            }
            &.disabled {
              .archname {
                color: #444;
                opacity: 0.5;
              }
              .word {
                color: #444;
                opacity: 0.5;
              }
              .getbtn {
                background-image: none;
                background: $gray-100;
              }
            }
          }
        }

        .dcon {
          height: 520rpx;
          padding: 0 32rpx;
        }
        .fixheight {
          height: 600rpx;
        }
        .acon {
          padding: 0 0 0 32rpx;
        }
      }
    }
  }
  .sorrypop {
    text-align: center;
    image {
      width: 217rpx;
      height: 163rpx;
      margin: 108rpx auto 37rpx;
    }
    .txt {
      font-size: 28rpx;
    }
  }
</style>
