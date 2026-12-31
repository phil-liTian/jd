<template>
  <view>
    <!--views/activity/record/index.wxml-->
    <mc-head title="报名记录"></mc-head>
    <view class="bodyClass record" :style="'padding-top:' + navigationBarHeight + 'px'">
      <view class="record-head">
        <view v-for="(item, index) in navList" :key="index" :class="'record-head-item ' + (currentTab == index ? 'checked' : '')" :data-index="index" @tap="checkednav">{{ item.name }}</view>
      </view>
      <view class="recordMain" v-if="list.length > 0">
        <template v-for="(item, index) in list" :data-idx="index">
          <view :key="index" class="record-item" @tap="gotoPage" :data-url="item.href">
            <view class="record-item-m">
              <image :src="item.Photo"></image>
              <view class="record-item-m-r">
                <view class="record-item-tit">{{ item.PromotionName }}</view>
                <view class="record-item-point">
                  <template v-if="item.PayType == 0">
                    <text>免费参与</text>
                  </template>
                  <template v-else-if="item.PayType == 1">
                    <text>{{ item.PayBonus }}</text
                    >{{ jifen }}
                  </template>
                  <template v-else-if="item.PayType == 2">
                    <text>{{ item.PayAmount }}</text
                    >元
                  </template>
                  <template v-else-if="item.PayType == 3">
                    <text>{{ item.PayBonus }}</text
                    >{{ jifen }}+ <text>{{ item.PayAmount }}</text
                    >元
                  </template>
                </view>
              </view>
            </view>
            <view class="record-item-f clearfix">
              <!-- r-waitexam待审核 r-waitpay待支付 r-success成功 r-fail失败 r-close订单关闭-->
              <template v-if="item.OrderStatus == 1">
                <view class="record-item-f-state fl r-waitpay">待支付</view>
              </template>
              <template v-else-if="item.OrderStatus == 2">
                <view class="record-item-f-state fl r-waitexam">报名审核中</view>
              </template>
              <template v-else-if="item.OrderStatus == 3">
                <view class="record-item-f-state fl r-success">已报名</view>
              </template>
              <template v-else-if="item.OrderStatus == 4">
                <view class="record-item-f-state fl r-fail">已取消</view>
              </template>
              <template v-else-if="item.OrderStatus == 5 || item.OrderStatus == 6">
                <view class="record-item-f-state fl r-close">订单关闭</view>
              </template>
              <template v-else-if="item.OrderStatus == 7">
                <view class="record-item-f-state fl r-fail">退款审核中</view>
              </template>
              <template v-else-if="item.OrderStatus == 8">
                <view class="record-item-f-state fl r-fail">退款审核驳回</view>
              </template>
              <template v-if="item.OrderStatus == 1">
                <text class="record-item-f-time fr">剩余支付时间 {{ item.times ? item.times : '' }}</text>
              </template>
              <template v-else>
                <text class="record-item-f-time fr">{{ item.OperationTime }}</text>
              </template>
            </view>
          </view>
        </template>
        <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
      </view>
      <view class="record-invoice" v-if="!hasNoDataText && isSupportBilling">
        <view class="invoice-txt" @tap="invoiceRecord">开票记录</view>
        <view class="line"></view>
        <view class="right">
          <image class="img" src="https://i1.mallcoo.cn/sp_mall/7b41f19d-9fc3-4e9b-9cb5-cc3548e8f249.png"></image>
          <view class="invoice-txt r" @tap="invoice">开发票</view>
        </view>
      </view>
      <!-- 加载中，加载完毕，暂无数据 -->
      <view v-if="hasNoDataText" class="datanone" style="height: calc(100% - 88rpx); background: #f4f4f4">
        <view class="inner" style="top: 30%">
          <image src="https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/no-data.png"></image>
          <view class="state font16">空空如也哦...</view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  // views/activity/record/index.js
  export default {
    data() {
      return {
        navList: [
          {
            name: '全部',
            type: 0,
          },
          {
            name: '待支付',
            type: 4,
          },
          {
            name: '已报名',
            type: 2,
          },
          {
            name: '已取消',
            type: 3,
          },
          {
            name: '待审核',
            type: 1,
          },
        ],
        currentTab: '0',
        searchType: 0,
        //类型
        pageIndex: 1,
        //页数
        pageSize: 10,
        //数量
        over: false,
        //是否结束加载数据（正常）
        loading: false,
        //加载状态
        list: [],
        hasLoadingText: false,
        hasNoDataText: false,
        loadText: '',
        currentTime: '',
        setTimeInterval: '',
        timer: 0,
        timeDiff: 0,
        jifen: '',
        SessionID: '',
        isSupportBilling: false,
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.jifen = this.$store.getters.ext.jifen
      this.getSignList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.list != null && this.list.length > 0) {
        const dateNow = Date.now() - this.timeDiff
        this.currentTime = new Date(dateNow).toLocaleDateString() + ' ' + new Date(dateNow).getHours() + ':' + new Date(dateNow).getMinutes() + ':' + new Date(dateNow).getSeconds()
        this.timeInterval()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.timer = 0
      clearInterval(this.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.timer = 0
      clearInterval(this.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {
      uni.stopPullDownRefresh()
      if (this.loading) {
        return
      }
      this.pageIndex = 1
      this.over = false
      this.list = []
      this.hasLoadingText = false
      this.hasNoDataText = false
      this.getSignList()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      if (this.loading) {
        return
      }
      this.getSignList()
    },
    methods: {
      async getSignList() {
        let pageIndex = this.pageIndex
        let currentTime = this.currentTime
        let timeDiff = this.timeDiff
        const list = this.list
        const that = this

        if (this.over) {
          return
        }
        this.loading = true
        this.loadText = '正在加载中..'
        this.hasLoadingText = true
        uni.showLoading({
          mask: true,
          title: '加载中...',
        })
        var postData = {
          MallID: this.$store.getters.mid,
          SearchType: this.searchType,
          PageIndex: pageIndex,
          PageSize: this.pageSize,
          Version: 1,
        }
        const res = await this.$axios({ url: `api/hui/Activity/GetSignListV2`, data: postData })
        uni.hideLoading()
        if (res.m === 1) {
          var result = res.d.SignList
          this.isSupportBilling = res.d.IsSupportBilling
          if (result.length < that.pageSize) {
            that.over = true
            that.loadText = '以上为全部'
            that.hasLoadingText = true
            that.hasNoDataText = false

            if (result.length == 0) {
              if (pageIndex == 1) {
                that.hasLoadingText = false
                that.hasNoDataText = true
              }

              uni.hideLoading()
              return
            }
          }

          pageIndex += 1

          if (result.length > 0) {
            clearInterval(that.setTimeInterval)
            that.timer = 0

            for (var i = 0; i < result.length; i++) {
              if (i == 0) {
                currentTime = result[i].CurrentTime
                const now = Date.now()
                timeDiff = now - +new Date(currentTime)
              }

              result[i].Photo = that.$common.formatImgUrl(result[i].Photo, 100, 100, 1, 100, 'jpg')
              result[i].OperationTime = that.$common.dateFormat(result[i].OperationTime, 'yyyy-MM-dd HH:mm:ss')
              let href = ''

              if (result[i].Version == 2) {
                href = `v/marketing/activity/record/detail?id=${result[i].PromotionID}&oid=${result[i].OrderID}&sessionid=${result[i].SessionID}`
              } else {
                href = `${that.$store.getters.domain}a/hui/${that.$store.getters.mid}/activity/Detail?id=${result[i].PromotionID}`
              }
              result[i].href = href
              list.push(result[i])
            }

            that.timeInterval()
          }
          that.list = list
          that.pageIndex = pageIndex
          that.currentTime = currentTime
          that.timeDiff = timeDiff
          that.loading = false
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      timeInterval: function () {
        var self = this
        this.setTimeInterval = setInterval(function () {
          self.countDown()
        }, 1000)
      },
      countDown: function () {
        if (this.list.length == 0) {
          return
        }

        const currentTime = this.currentTime

        for (var i in this.list) {
          const expire = this.list[i].ExpireTime

          if (!this.$common.isNullOrEmpty(expire)) {
            const nowTimw = new Date(currentTime) //当前时间

            const expireTime = new Date(expire) //过期时间

            const timeDifference = expireTime.getTime() - nowTimw.getTime() - this.timer //时间差的毫秒数

            const leave1 = timeDifference % (24 * 3600 * 1000) //计算相差分钟数

            const leave2 = leave1 % (3600 * 1000) //计算小时数后剩余的毫秒数

            let minutes = Math.floor(leave2 / (60 * 1000)) //计算相差秒数

            const leave3 = leave2 % (60 * 1000) //计算分钟数后剩余的毫秒数

            let seconds = Math.round(leave3 / 1000)

            if (minutes <= 0) {
              minutes = 0
            }

            if (seconds == 60) {
              minutes += 1
              seconds = 0
            }

            if (minutes == 0 && seconds <= 0) {
              seconds = 0
            }

            this.list[i].times = minutes + '分' + seconds + '秒'
            if (minutes == 0 && seconds == 0) {
              this.list[i].OrderStatus = 6
            }
            this.$forceUpdate()
          }
        }

        this.timer += 1000
      },
      //tab切换
      checkednav: function (e) {
        const index = e.currentTarget.dataset.index
        if (this.currentTab != index) {
          const searchType = this.navList[index].type
          this.currentTab = index
          this.searchType = searchType
          this.pageIndex = 1
          this.over = false
          this.list = []
          this.hasLoadingText = false
          this.hasNoDataText = false
          this.getSignList(true)
        }
      },
      invoice: function () {
        const invoiceUrl = `${this.$store.getters.domain}a/hui/${this.$store.getters.mid}/activity/invoice`
        this.$common.goRoutePage({ url: invoiceUrl })
      },
      invoiceRecord: function () {
        const invoiceList = `${this.$store.getters.domain}a/invoicecenter/${this.$store.getters.mid}/invoice/list`
        this.$common.goRoutePage({ url: invoiceList })
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background: $bg-gray-color;
  }
  .record {
    height: 100vh;
    .record-head {
      background: $white;
      overflow: hidden;
      height: 96rpx;
      border-bottom: 1rpx solid $bg-gray-color;
      .record-head-item {
        float: left;
        width: 20%;
        text-align: center;
        line-height: 86rpx;
        font-size: $h4-font-size;
        color: $gray-300;
        &.checked::after {
          content: '';
          height: 4px;
          background-color: $theme-color;
          display: block;
          border-radius: 2px;
          width: 30%;
          margin: 0 auto;
        }
      }
    }
    .recordMain {
      padding-bottom: 120rpx;
      .record-item {
        padding: 0 32rpx;
        background: $white;
        margin-bottom: 16rpx;
        .record-item-m {
          overflow: hidden;
          padding: 32rpx 0;
          border-bottom: 1rpx solid $bg-gray-color;
          image {
            width: 160rpx;
            height: 160rpx;
            float: left;
            border-radius: 16rpx;
          }
          .record-item-m-r {
            float: left;
            height: 160rpx;
            margin-left: 20rpx;
            position: relative;
            width: calc(100% - 180rpx);
            .record-item-tit {
              font-size: $h3-font-size;
              color: $gray-500;
              max-width: 420rpx;
              line-height: 44rpx;
              height: 88rpx;
              word-break: break-all;
              overflow: hidden;
              text-overflow: ellipsis;
              display: -webkit-box;
              -webkit-box-orient: vertical;
              -webkit-line-clamp: 2;
            }
            .record-item-point {
              width: 100%;
              position: absolute;
              left: 0;
              bottom: 5rpx;
              color: $gray-300;
              .record-item-paybtn {
                float: right;
                width: 140rpx;
                height: 48rpx;
                line-height: 48rpx;
                background: rgba(214, 176, 114, 0.12);
                border-radius: 24rpx;
                text-align: center;
                font-size: $h5-font-size;
                color: $theme-color;
                padding: 0;
              }
            }
            .record-item-point text {
              color: $theme-color;
              font-size: $h1-font-size;
              margin-right: 5rpx;
              margin-left: 8rpx;
            }
          }
        }
        .record-item-f {
          line-height: 80rpx;
          padding: 0 10rpx;
          .record-item-f-state {
            font-size: $h4-font-size;
            &.r-waitexam {
              color: #4a90e2;
            }
            &.r-waitpay {
              color: #4a90e2;
            }
            &.r-success {
              color: $gray-500;
            }
            &.r-fail {
              color: $redtip-color;
            }
            &.r-close {
              color: $gray-300;
            }
          }
          .record-item-f-time {
            font-size: $h5-font-size;
            color: $gray-300;
          }
        }
      }
    }
    .record-invoice {
      width: 100%;
      height: 120rpx;
      background: $white;
      box-shadow: 0px -2px 0px 0px rgba(244, 244, 244, 1);
      position: fixed;
      padding-top: 25rpx;
      bottom: 0;
      z-index: 10;
      display: flex;
      justify-content: space-evenly;
      .invoice-txt {
        font-size: 28rpx;
        color: $gray-300;
        margin-top: 2rpx;
        &.r {
          color: $theme-color;
          margin-left: 15rpx;
        }
      }
      .right {
        display: flex;
      }
      .img {
        width: 32rpx;
        height: 32rpx;
      }
      .line {
        width: 1rpx;
        height: 32rpx;
        box-shadow: -1px 0px 0px 0px rgba(238, 238, 238, 1);
      }
    }
  }
</style>
