<template>
  <view>
    <!--views/activity/record/index.wxml-->
    <mc-head title="开发票"></mc-head>
    <view class="bodyClass record" :style="'padding-top:' + navigationBarHeight + 'px'">
      <view class="recordMain" v-if="list.length > 0">
        <template v-for="(item, index) in list" :data-idx="index">
          <view class="record-item" :key="index" :data-index="index" :data-support="item.IsSupportBilling" @tap="select">
            <view class="record-item-m">
              <view :class="item.selectCss"></view>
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
                <view class="record-item-f-state fl r-success">报名成功</view>
              </template>
              <template v-else-if="item.OrderStatus == 2">
                <view class="record-item-f-state fl r-waitexam">退款审核中</view>
              </template>
              <template v-else-if="item.OrderStatus == 3">
                <view class="record-item-f-state fl r-waitexam">开票中</view>
              </template>
              <text class="record-item-f-time fr">{{ item.OperationTime }}</text>
            </view>
          </view>
        </template>
        <view v-if="hasLoadingText" class="loadnew">{{ loadText }}</view>
      </view>
      <view class="record-bottom">
        <view class="box" @tap="selectAll">
          <view :class="isAllSelect ? 'selected' : 'select'"></view>
          <view class="text">全选</view>
        </view>
        <view class="box">
          <view class="text">合计：</view>
          <view class="text r">{{ price }}</view>
          <view class="text">元</view>
          <button :class="'btn ' + (isBtCanClick ? '' : 'dis')" @tap="doBilling">确认开票</button>
        </view>
      </view>
      <view class="flm-footer" @tap="gotoPage" :data-url="invoiceList">开票中的订单可至<text class="b">开票记录</text>页面查看结果</view>
      <!-- 加载中，加载完毕，暂无数据 -->
      <view v-if="hasNoDataText" class="datanone" style="height: calc(100% - 88rpx); background: #f4f4f4">
        <view class="inner" style="top: 30%">
          <image src="https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/no-data.png"></image>
          <view class="state font16">空空如也哦...</view>
        </view>
      </view>
    </view>
    <mc-statistics title="开发票" signid="0" curentpage="wsk_home/activity/SignUpRecord" class="mc-statistics"></mc-statistics>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        pageID: 0,
        //页数
        pageSize: 10,
        //数量
        over: false,
        //是否结束加载数据（正常）
        loading: false,
        //加载状态
        list: [],
        idList: [],
        hasLoadingText: false,
        hasNoDataText: false,
        loadText: '',
        isAllSelect: false,
        price: 0,
        jifen: '',
        invoiceList: '',
        isBtCanClick: false,
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.jifen = this.$store.getters.ext.jifen
      this.invoiceList = `${this.$store.getters.domain}a/invoicecenter/${this.$store.getters.mid}/invoice/list`
      this.getList()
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
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      if (this.loading) {
        return
      }
      this.getList()
    },
    methods: {
      async getList() {
        if (this.over) {
          return
        }
        this.loading = true
        this.loadText = '正在加载中...'
        this.hasLoadingText = true
        uni.showLoading({
          mask: true,
          title: '加载中...',
        })
        var postData = {
          MallID: this.$store.getters.mid,
          SearchType: 2,
          PageID: this.pageID,
          PageSize: this.pageSize,
        }

        const res = await this.$axios({ url: `api/hui/Activity/GetBillingOrderList`, data: postData })
        uni.hideLoading()
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          var result = res.d.BillingList
          if (result.length < this.pageSize) {
            this.over = true
            this.loadText = '以上为全部'
            this.hasLoadingText = true
            this.hasNoDataText = false

            if (result.length == 0) {
              if (this.pageID == 0) {
                this.hasLoadingText = false
                this.hasNoDataText = true
              }
              return
            }
          }
          this.pageID = res.d.PageID
          if (result.length > 0) {
            for (var i = 0; i < result.length; i++) {
              result[i].Photo = this.$common.formatImgUrl(result[i].Photo, 100, 100, 1, 100, 'jpg')
              result[i].OperationTime = this.$common.dateFormat(result[i].OperationTime, 'yyyy-MM-dd HH:mm:ss')
              result[i].selectCss = result[i].IsSupportBilling ? 'select' : 'select dis'
              this.list.push(result[i])
            }
          }
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
        this.loading = false
      },
      async doBilling() {
        if (this.idList.length == 0) {
          return
        }

        const postData = {
          MallID: this.$store.getters.mid,
          OrderIDList: this.idList,
        }
        uni.showLoading({
          mask: true,
          title: '开票中...',
        })
        const res = await this.$axios({ url: `api/hui/Activity/DoBilling`, data: postData })
        uni.hideLoading()
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          this.$common.goRoutePage({ url: res.d.ReturnUrl, routeType: 'replace' })
        } else {
          uni.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      },
      select: function (e) {
        const idx = e.currentTarget.dataset.index
        const isSupportBilling = e.currentTarget.dataset.support

        if (!isSupportBilling) {
          return
        }
        this.isAllSelect = true
        let p = 0
        this.list.forEach((element, index) => {
          if (index == idx) {
            element.isSelect = !element.isSelect
            element.selectCss = element.isSelect ? 'selected' : 'select'

            if (element.isSelect) {
              this.idList.push(element.OrderID)
            } else {
              for (var i in this.idList) {
                if (this.idList[i] == element.OrderID) {
                  this.idList.splice(i, 1)
                }
              }
            }
          }
          if (element.isSelect) {
            p += element.PayAmount
          }
          if (element.IsSupportBilling && !element.isSelect) {
            this.isAllSelect = false
          }
        })
        const index = String(p).indexOf('.') + 1 //获取小数点的位置
        if (index > 0) {
          const count = String(p).length - index //获取小数点后的个数
          p = p.toFixed(count >= 2 ? 2 : 1)
        }
        this.price = p
        this.isBtCanClick = this.idList.length > 0
      },
      selectAll: function () {
        this.isAllSelect = !this.isAllSelect
        let p = 0
        this.list.forEach((element, index) => {
          if (element.IsSupportBilling) {
            element.isSelect = this.isAllSelect
            element.selectCss = this.isAllSelect ? 'selected' : 'select'
            this.idList.push(element.OrderID)
            p += element.PayAmount
          }
        })
        if (!this.isAllSelect) {
          this.idList = []
          p = 0
        }
        const index = String(p).indexOf('.') + 1 //获取小数点的位置
        if (index > 0) {
          const count = String(p).length - index //获取小数点后的个数
          p = p.toFixed(count >= 2 ? 2 : 1)
        }
        this.price = p
        this.isBtCanClick = this.idList.length > 0
      },
    },
  }
</script>
<style lang="scss" scoped>
  /* views/activity/record/index.wxss */
  page {
    background: $page-main-bg;
  }

  .record {
    height: 100vh;
  }
  .record .recordMain {
    padding-bottom: 200rpx;
  }
  .record .recordMain .record-item {
    padding: 0 32rpx;
    background: $white;
    margin-bottom: 16rpx;
  }
  .record .recordMain .record-item .record-item-m {
    overflow: hidden;
    padding: 32rpx 0;
    border-bottom: 1rpx solid #f4f4f4;
    display: flex;
    align-items: center;
  }
  .record .recordMain .record-item .record-item-m .select {
    width: 36rpx;
    height: 36rpx;
    border: 4rpx solid #aaaaaa;
    border-radius: 50rpx;
    margin-right: 32rpx;
  }
  .record .recordMain .record-item .record-item-m .select.dis {
    background: rgba(0, 0, 0, 0.1);
    border: 0;
  }
  .record .recordMain .record-item .record-item-m .selected {
    width: 36rpx;
    height: 36rpx;
    margin-right: 32rpx;
    background: url('https://i1.mallcoo.cn/sp_mall/7c40f395-c87f-492e-ae5b-1d366b0a38a5.png') no-repeat;
    background-size: 100%;
  }
  .record .recordMain .record-item .record-item-m image {
    width: 160rpx;
    height: 160rpx;
    float: left;
    border-radius: 16rpx;
  }
  .record .recordMain .record-item .record-item-m .record-item-m-r {
    float: left;
    height: 160rpx;
    margin-left: 20rpx;
    width: auto;
  }
  .record .recordMain .record-item .record-item-m .record-item-m-r .record-item-tit {
    font-size: 32rpx;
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
  .record .recordMain .record-item .record-item-m .record-item-m-r .record-item-point {
    width: 100%;
    color: $gray-300;
  }
  .record .recordMain .record-item .record-item-m .record-item-m-r .record-item-point .record-item-paybtn {
    float: right;
    width: 140rpx;
    height: 48rpx;
    line-height: 48rpx;
    background: rgba(214, 176, 114, 0.12);
    border-radius: 24rpx;
    text-align: center;
    font-size: 24rpx;
    color: $theme-color;
    padding: 0;
  }
  .record .recordMain .record-item .record-item-m .record-item-m-r .record-item-point text {
    color: $theme-color;
    font-size: 40rpx;
    margin-right: 5rpx;
    margin-left: 8rpx;
  }
  .record .recordMain .record-item .record-item-f {
    line-height: 80rpx;
    padding: 0 10rpx;
  }
  .record .recordMain .record-item .record-item-f .record-item-f-state {
    font-size: 28rpx;
  }
  .record .recordMain .record-item .record-item-f .record-item-f-state.r-waitexam {
    color: $theme-color;
  }
  .record .recordMain .record-item .record-item-f .record-item-f-state.r-success {
    color: $gray-500;
  }
  .record .recordMain .record-item .record-item-f .record-item-f-time {
    font-size: 24rpx;
    color: $gray-300;
  }
  .record .record-bottom {
    width: 100%;
    height: 150rpx;
    background: $white;
    box-shadow: 0px -2px 0px 0px #f4f4f4;
    position: fixed;
    bottom: 0;
    z-index: 10;
    display: flex;
    align-items: center;
    justify-content: space-between;
    padding: 0 32rpx;
  }
  .record .record-bottom .box {
    display: flex;
    align-items: center;
    margin-bottom: 22rpx;
  }
  .record .record-bottom .select {
    width: 36rpx;
    height: 36rpx;
    border: 4rpx solid #aaaaaa;
    border-radius: 50rpx;
    margin-right: 22rpx;
  }
  .record .record-bottom .selected {
    width: 36rpx;
    height: 36rpx;
    margin-right: 22rpx;
    background: url('https://i1.mallcoo.cn/sp_mall/7c40f395-c87f-492e-ae5b-1d366b0a38a5.png') no-repeat;
    background-size: 100%;
  }
  .record .record-bottom .text {
    font-size: 24rpx;
    color: $gray-300;
    margin-right: 8rpx;
  }
  .record .record-bottom .text.r {
    font-size: 44rpx;
    color: $theme-color;
    font-weight: bold;
  }
  .record .record-bottom .btn {
    background-image: $btn-bg;
    border-radius: 44rpx;
    margin-left: 15rpx;
    font-size: 32rpx;
    color: $white;
    text-align: center;
    padding: 22rpx 50rpx;
  }
  .record .record-bottom .btn.dis {
    background-color: $gray-100;
    background-image: none;
  }
  .flm-footer {
    position: fixed;
    width: 100%;
    background: $white;
    bottom: 150rpx;
    left: 0;
    border-top: 1rpx solid #e4e4e4;
    width: 100%;
    padding: 20rpx 0;
    background: #fff7d6;
    font-size: 24rpx;
    color: #c8924b;
    text-align: center;
    z-index: 11;
    .b {
      color: #38adff;
    }
  }
</style>
