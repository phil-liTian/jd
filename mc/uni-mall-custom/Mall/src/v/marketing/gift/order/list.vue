<template>
  <view>
    <mc-head title="兑换记录"></mc-head>
    <view :style="wrapStyle">
      <view class="prokind">
        <view class="inner">
          <view v-for="(item, index) in items" :key="index" :class="currentTab == item.id ? 'cur' : ''" @tap="selectedtab" :data-index="item.id">{{ item.name }}</view>
        </view>
      </view>
      <scroll-view scroll-y :style="'padding-top:94rpx;height:calc(100vh - ' + navigationBarHeight + 'px);'" @scrolltolower="loadMore">
        <view class="grouponlist grouporder">
          <block v-if="listdata.length > 0">
            <view v-for="(item, index) in listdata" :key="index" class="group-sitem" @tap="gotoPage" :data-url="item.orderDetailUrl">
              <view class="inner dis_flex">
                <view class="pic">
                  <image :src="item.imgSrc" mode="aspectFill"></image>
                </view>
                <view class="con box_flex">
                  <view class="tit">{{ item.GiftName }}</view>
                  <view class="prices f_color999">
                    <text class="cost fc_default font18" v-if="item.GiftPayType == 0 || item.RealFeeOrg > 0">{{ item.RealFee }}</text
                    ><text v-if="item.GiftPayType == 0 || item.RealFeeOrg > 0">{{ jifen }}</text>
                    <block v-if="item.GiftPayType == 1">
                      <text v-if="item.RealFeeOrg > 0">+</text>
                      <text class="cost fc_default font18">{{ item.PayMoney }}</text>
                      <text>元</text>
                    </block>
                    <block v-if="item.Discount != null">
                      <view v-if="item.Discount.IsVipCard" class="vipicon"></view>
                      <view class="fc_default font12" v-if="!item.Discount.IsVipCard && item.Discount.Name != null">{{ item.Discount.Name }}</view>
                    </block>
                  </view>
                </view>
              </view>
              <view class="state" v-if="item.Status == 1">
                <text class="font14">兑换成功</text>
                <text class="fr f_color999">{{ item.CreateTime }}</text>
              </view>
              <view class="state" v-else-if="item.Status == 2">
                <text class="cor-blue font14">待支付</text>
                <text class="fr f_color999">剩余支付时间 {{ item.time.minute }}分{{ item.time.second }}秒</text>
              </view>
              <view class="state" v-else>
                <text class="cor-red font14">兑换失败</text>
                <text class="fr f_color999">{{ item.CreateTime }}</text>
              </view>
            </view>
          </block>
        </view>
        <view class="datanone" :style="'display:' + dataNone + ';'">
          <view class="inner">
            <image src="/@sources_i1/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png"></image>
            <view class="state font16">暂无数据</view>
          </view>
        </view>
        <view class="loadnew" id="loadmsg">{{ loadText }}</view>
      </scroll-view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        currentTab: '',
        items: [
          {
            id: '',
            name: '全部',
            isSelected: true,
          },
          {
            id: '2',
            name: '待支付',
            isSelected: false,
          },
          {
            id: '1',
            name: '兑换成功',
            isSelected: false,
          },
          {
            id: '12',
            name: '兑换失败',
            isSelected: false,
          },
        ],
        pageIndex: 1,
        pageSize: 10,
        listdata: [],
        //数据
        intervalStarted: false,
        //定时器是否开启
        setTimeInterval: '',
        //定时器
        over: false,
        //是否加载完成  true表示加载全部
        loadText: '',
        //加载提醒文案
        loading: false,
        //加载状态   true表示加载中
        dataNone: 'none',
        id: '',
        jifen: '',
      }
    },

    components: {},
    props: {},
    computed: {
      ...mapGetters(['mid', 'domain', 'ext', 'appId']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      //获取页面高度用于scroll分页加载
      this.jifen = this.ext.jifen
      this.getGiftOrderList(true)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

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
    onReachBottom: function () {},
    methods: {
      //tab切换
      selectedtab: function (e) {
        if (this.currentTab !== e.currentTarget.dataset.index) {
          this.currentTab = e.currentTarget.dataset.index
          this.getGiftOrderList(true)
        }
      },

      /**
       * 获取兑换列表
       */
      async getGiftOrderList(first) {
        if (this.loading) {
          //加载中
          return
        }

        if (first) {
          //如果重新加载则初始化pageIndex=1；items=[]
          this.pageIndex = 1
          this.listdata = []
          this.over = false
          this.dataNone = 'none'
        }

        if (this.over) {
          //加载完成
          return
        }

        var postData = {
          mid: this.mid,
          pi: this.pageIndex,
          ps: this.pageSize,
          m: this.$common.getUid(),
          st: this.currentTab,
        } // 加载中

        this.loading = true
        this.loadText = '正在加载中...'
        uni.showLoading({
          title: '加载中',
          mask: true,
        })
        const res = await this.$axios({
          url: 'api/gift/giftmanager/GetGiftOrderList',
          data: postData,
        })
        if (res.m === 1) {
          uni.hideLoading()
          var recordList = res.d
          const list = this.listdata
          this.dataNone = 'none'

          if (recordList == null || recordList.length == 0) {
            //没有数据的时候
            if (first) {
              this.loadText = ''
              this.dataNone = 'block'
            } else {
              this.loadText = '以上为全部'
            }

            this.over = true
          } else {
            for (var index in recordList) {
              const item = recordList[index]
              var imgSrc = '' //Logo

              if (!this.$common.isNullOrEmpty(item.Thumbnail)) {
                imgSrc = this.$common.formatImgUrl(item.Thumbnail, 750, 375, 4)
              } else {
                imgSrc = this.$common.formatImgUrl(item.Photo, 750, 375, 4)
              }

              item.imgSrc = imgSrc
              item.orderDetailUrl = '/v/marketing/gift/order/detail?rid=' + item.ID

              if (item.Status == 2 && item.PayStatus == 1 && item.CountdownSeconds > 0) {
                const time = {
                  minute: Math.floor(item.CountdownSeconds / 60).toFixed(0),
                  second: item.CountdownSeconds % 60,
                }
                item.time = time
              }

              item.RealFeeOrg = item.RealFee
              item.PayMoneyOrg = item.PayMoney
              item.RealFee = this.$common.numSeparateFormat(item.RealFee)
              item.PayMoney = this.$common.numSeparateFormat(item.PayMoney)
              // if (!common.isNullOrEmpty(item.Discount)){
              //   item.PayMoney = item.Discount.Price;
              //   item.RealFee = item.Discount.Bonus;
              // }
              list.push(item)
            }
            this.loadText = ''
            if (recordList.length < this.pageSize) {
              this.loadText = '以上为全部'
              this.over = true
            }
          }
          this.pageIndex = this.pageIndex + 1
          this.loading = false
          this.listdata = list
          this.handleInterval()
        } else {
          uni.hideLoading()
          this.loading = false
          this.loadText = ''
          if (res.Code === 320) {
            const pageUrl = this.pageUrl
            this.$common.goAuthPage({ url: pageUrl })
            return false
          }
          this.$common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
        }
      },

      /**
       *
       */
      countdown() {
        const list = this.listdata

        if (list.length === 0) return
        let num = 0

        for (var i in list) {
          var order = list[i]

          if (order.Status === 2 && order.PayStatus === 1 && order.CountdownSeconds > 0) {
            order.CountdownSeconds--

            if (order.CountdownSeconds > 0) {
              const time = {
                minute: Math.floor(order.CountdownSeconds / 60).toFixed(0),
                second: order.CountdownSeconds % 60,
              }
              order.time = time
              list[i] = order
              num++
            } else {
              if (this.currentTab === '2') {
                list.splice(order, 1)
              } else {
                order.Status = -1
                list[i] = order
              }
            }
          }
        }

        if (num <= 0) {
          this.intervalStarted = false
          clearInterval(this.setTimeInterval)
        }

        this.listdata = list
      },

      /**
       *  //处理定时器
       */
      handleInterval: function () {
        if (this.listdata == null || this.listdata.length == 0) {
          return
        }

        if (this.intervalStarted) {
          return
        }

        this.intervalStarted = true

        this.timeInterval()
      },

      /**
       * 开启定时器
       */
      timeInterval: function () {
        var setTimeInterval = setInterval(() => {
          this.countdown()
        }, 1000)
        this.setTimeInterval = setTimeInterval
      },

      /**
       * 加载更多
       */
      loadMore: function () {
        this.getGiftOrderList(false)
      },
    },
  }
</script>
<style scoped lang="scss">
  @import '../assets/css/_gift.scss';
  page {
    background-color: #f4f4f4;
  }
  .cor-red {
    color: #f76a49;
  }
</style>
