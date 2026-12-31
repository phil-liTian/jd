<template>
  <view :class="list.hasData ? 'pgindex' : ''">
    <mc-head title="活动促销" backgroundValue="transparent"></mc-head>
    <view :style="'padding-top:' + navigationBarHeight + 'px;'"></view>
    <view class="listindex">
      <view class="tabindex" v-if="navBarData.length && selectedData.type">
        <view
          v-for="(item, index) in navBarData"
          :key="index"
          :class="'title ' + (selectedData.type == 3 && item.type == 1 ? 'mar-l' : '') + ' ' + (selectedData.type == 2 && item.type == 1 ? 'mar-r' : '')"
          :data-type="item.type"
          @tap.stop="selectedNavMenu"
        >
          {{ item.title }}
        </view>
      </view>
      <view :class="'tab-cur ' + selectedData.bgStyle" v-if="selectedData.type">
        <view :class="'tab-lay ' + selectedData.bgStyle">
          <view>
            <image class="img-t" v-if="selectedData.type == 3" src="https://i1.mallcoo.cn/sp_mall/76m2r492-0d4f-4a24-b05e-1314de55349b.png"></image>
            <image class="img-a" v-if="selectedData.type == 1" src="https://i1.mallcoo.cn/sp_mall/7cmbrf48-f7dc-4bbe-b695-37af0a51b30a.png"></image>
            <image class="img-p" v-if="selectedData.type == 2" src="https://i1.mallcoo.cn/sp_mall/7em3rdc0-52d6-4349-b385-a34a31365e24.png"></image>
            <text>{{ selectedData.title }}</text>
          </view>
          <image class="img-cur" src="https://i1.mallcoo.cn/sp_mall/73m7ra36-a74d-4cda-a624-9466e7cb6e9a.png"></image>
        </view>
      </view>
      <scroll-view scroll-y :style="'height:' + scrollHeight + 'px;'">
        <view class="list-lay">
          <view class="total">{{ totalStr }}</view>
          <block v-if="selectedData.type == 3">
            <view class="tuan-item" v-for="(item, index) in list.tuan" :key="index" :data-url="item.url" @tap="gotoPage">
              <image :src="item.photo"></image>
              <view class="title">{{ item.name }}</view>
              <view class="btm-lay">
                <text
                  ><text class="sml" v-if="item.amount > 0">￥</text>{{ item.pay }}<text class="sml" v-if="item.bonus > 0"> 积分</text
                  ><text class="grey" v-if="item.scribePrice > 0">￥{{ item.scribePrice }}</text></text
                >
                <view>
                  <view class="Siconv2-funnel" v-if="item.tuanType == 2"></view>
                  <text v-if="item.tuanType == 2"><text class="sml">拼团</text></text>
                  <view class="Sicon-lightning" v-if="item.tuanType == 3"></view>
                  <text v-if="item.tuanType == 3"><text class="sml">秒杀</text></text>
                </view>
              </view>
            </view>
          </block>
          <block v-if="selectedData.type == 1">
            <view class="activ-item" v-for="(item, index) in list.activity" :key="index" :data-url="item.url" @tap="gotoPage">
              <image :src="item.photo"></image>
              <view class="corner">{{ item.actStatus == 1 ? '即将开始' : '进行中' }}</view>
              <view class="btm-lay">
                <view>
                  <view class="text">{{ item.name }}</view>
                  <view class="text sml">{{ item.startTime }} - {{ item.endTime }}</view>
                </view>
                <view class="btn">立即参与</view>
              </view>
            </view>
          </block>
          <block v-if="selectedData.type == 2">
            <view class="activ-item" v-for="(item, index) in list.promotion" :key="index" :data-url="item.url" @tap="gotoPage">
              <image :src="item.photo"></image>
              <view class="corner">{{ item.actStatus == 1 ? '即将开始' : '进行中' }}</view>
              <view class="btm-lay">
                <view>
                  <view class="text">{{ item.name }}</view>
                  <view class="text sml">{{ item.startTime }} - {{ item.endTime }}</view>
                </view>
                <view class="btn">立即领取</view>
              </view>
            </view>
          </block>
          <view class="checkmore" v-if="showMore" @tap="checkMore">查看更多</view>
          <view class="nodatalay" v-if="showNodata">
            <image class="nodataimg" src="https://i1.mallcoo.cn/sp_mall/71nfr0c9-e1ca-4b56-ab6b-35db7bfde443.png"></image>
            <text class="nodatatext">敬请期待</text>
          </view>
        </view>
      </scroll-view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        scrollHeight: '',
        navBarData: [
          { type: 3, title: '团购', bgStyle: '' },
          { type: 1, title: '活动', bgStyle: '' },
          { type: 2, title: '优惠', bgStyle: '' },
        ],
        selectedData: {
          type: '',
          title: '',
          bgStyle: '',
        },
        list: {
          tuan: [],
          activity: [],
          promotion: [],
          hasData: false,
        },
        showMore: false,
        showNodata: false,
        shopid: '',
        totalStr: '',
      }
    },

    components: {},
    props: {},

    onLoad: function (options) {
      this.options = this.$Route.query
      this.shopid = this.options.shopid || ''
      this.shareData.title = '活动促销'
      this.scrollHeight = uni.getSystemInfoSync().windowHeight - this.navigationBarHeight - 100
      this.declareHasMarket()
    },

    onShareAppMessage: function () {
      return this.shareData
    },
    onShareTimeline: function () {
      return {
        title: '活动促销',
      }
    },
    methods: {
      selectedNavMenu: function (e) {
        let selectedData = {}
        const type = e.currentTarget.dataset.type
        this.navBarData.forEach(function (item) {
          selectedData = item.type == type ? item : selectedData
        })
        this.selectedData = selectedData
        this.getMarketList(type)
      },
      deleteTab(navBarData, type) {
        const index = navBarData.findIndex((f) => f.type == type)
        navBarData.splice(index, 1)
        return navBarData
      },
      async declareHasMarket() {
        const that = this
        const postData = {
          MallID: this.$store.getters.mid,
          shopIdList: this.shopid ? [this.shopid] : [],
        }
        let navBarData = this.navBarData
        const res = await this.$axios({ url: `api/assistantcard/Market/declareHasMarket`, data: postData })
        if (res.d && res.d.bizCode == 1) {
          const data = res.d.data
          if (!data.hasTuan) {
            navBarData = that.deleteTab(navBarData, 3)
          }
          if (!data.hasActivity) {
            navBarData = that.deleteTab(navBarData, 1)
          }
          if (!data.hasPromotion) {
            navBarData = that.deleteTab(navBarData, 2)
          }
          const len = navBarData.length
          let showNodata = false
          switch (len) {
            case 0:
              showNodata = true
              break
            case 1:
              navBarData[0].bgStyle = 'only'
              break
            case 2:
              navBarData[0].bgStyle = 'left_w'
              navBarData[1].bgStyle = 'right_w'
              break
            case 3:
              navBarData[0].bgStyle = ''
              navBarData[1].bgStyle = 'center'
              navBarData[2].bgStyle = 'right'
              break
          }
          let selectedData
          if (!showNodata) {
            selectedData = navBarData[0]
            that.getMarketList(navBarData[0].type)
          }
          that.navBarData = navBarData
          that.showNodata = showNodata
          that.selectedData = selectedData || that.selectedData
        }
      },
      async getMarketList(type) {
        const that = this
        const postData = {
          MallID: this.$store.getters.mid,
          shopIdList: this.shopid ? [this.shopid] : [],
          marketType: type,
          pageIndex: 1,
          pageSize: 100,
        }
        const list = this.list
        let showMore = this.showMore
        const res = await this.$axios({ url: `api/assistantcard/Market/getMarketList`, data: postData })
        if (res.d && res.d.bizCode == 1) {
          const data = res.d.data.data
          let totalStr
          switch (type) {
            case 1:
              data.forEach((ele) => {
                ele.photo = that.$common.formatImgUrl(ele.photo, 750, 340, 1, 80, 'jpg')
              })
              list.activity = data
              totalStr = `共${res.d.data.totalCount}个活动`
              break
            case 2:
              data.forEach((ele) => {
                ele.photo = that.$common.formatImgUrl(ele.photo, 750, 340, 1, 80, 'jpg')
              })
              list.promotion = data
              totalStr = `共${res.d.data.totalCount}个优惠`
              break
            case 3:
              data.forEach((ele) => {
                ele.photo = that.$common.formatImgUrl(ele.photo, 738, 410, 1, 80, 'jpg')
                ele.pay = ele.amount > 0 ? ele.amount : ''
                ele.pay += ele.amount > 0 && ele.bonus > 0 ? '+' : ''
                ele.pay += ele.bonus > 0 ? ele.bonus : ''
              })
              list.tuan = data
              totalStr = `共${res.d.data.totalCount}个团购`
              break
          }
          showMore = data.length > 10
          list.hasData = true
          that.list = list
          that.totalStr = totalStr
          that.showMore = showMore
        }
      },
      checkMore: function () {
        const domain = this.$store.getters.domain
        const mid = this.$store.getters.mid
        switch (this.selectedData.type) {
          case 1:
            this.$common.goRoutePage({ url: `${domain}a/hui/${mid}/promotion/list?t=1&cateID=-1&subCateID=-1` })
            break
          case 2:
            this.$common.goRoutePage({ url: `${domain}a/hui/${mid}/promotion/list?t=2&subCateID=-1&cateID=-2` })
            break
          case 3:
            this.$common.goRoutePage({ url: `${domain}a/tuan/${mid}/tuan/index` })
            break
        }
      },
    },
  }
</script>
<style lang="scss" scoped>
  page {
    background-color: #fff;
  }
  .pgindex {
    background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
    background-size: 100% 50%;
    background-repeat: no-repeat;
  }
  .listindex {
    height: 100%;
    width: 100%;
    position: relative;
    padding-top: 48rpx;
    .tabindex {
      border-radius: 32rpx 32rpx 0px 0px;
      height: 90rpx;
      width: 100%;
      background: #faf6ee;
      display: flex;
      align-items: center;
      justify-content: space-around;
      .title {
        font-size: 30rpx;
        color: #f5a623;
        font-weight: 500;
        padding: 25rpx 50rpx;
        &.mar-l {
          margin-left: 90rpx;
        }
        &.mar-r {
          margin-right: 90rpx;
        }
      }
    }
    .tab-cur {
      position: absolute;
      height: 137rpx;
      width: 388rpx;
      left: 0;
      top: 0;
      background-image: url(https://i1.mallcoo.cn/sp_mall/7am2r561-a723-44f5-8323-b417a9308247.png);
      background-repeat: no-repeat;
      background-size: 100% 100%;
      &.center {
        left: 50%;
        transform: translateX(-50%);
        background-image: url(https://i1.mallcoo.cn/sp_mall/71marfd5-d8aa-4bca-b7e2-9734a6fae29d.png);
        width: 455.5rpx;
      }
      &.right {
        left: auto;
        right: 0;
        background-image: url(https://i1.mallcoo.cn/sp_mall/7amer330-db24-43df-9616-de2fdfdd2eb6.png);
      }
      &.left_w {
        height: 139rpx;
        width: 478rpx;
        background-image: url(https://i1.mallcoo.cn/sp_mall/78qcs211-f9d7-4943-ba0a-f05a0e7b37e6.png);
      }
      &.right_w {
        height: 139rpx;
        width: 474rpx;
        left: auto;
        right: 0;
        background-image: url(https://i1.mallcoo.cn/sp_mall/75qds04b-d48e-4305-ac60-1de9ad2adad4.png);
      }
      &.only {
        background: #ffffff;
        border-radius: 32rpx 32rpx 0 0;
        width: 100%;
        height: 139rpx;
        background-image: none;
        margin-top: 10rpx;
      }
      .tab-lay {
        position: absolute;
        left: 50%;
        top: 50%;
        transform: translate(-70%, -20%);
        &.center {
          transform: translate(-50%, -20%);
        }
        &.right {
          transform: translate(-20%, -20%);
        }
        &.left_w {
          transform: translate(-100%, -20%);
        }
        &.right_w {
          transform: translate(20%, -20%);
        }
        &.only {
          transform: translate(-50%, -50%);
        }
        .img-t {
          width: 31rpx;
          height: 30rpx;
          margin-top: 3rpx;
        }
        .img-a {
          width: 29rpx;
          height: 30rpx;
        }
        .img-p {
          width: 31rpx;
          height: 28rpx;
        }
        text {
          font-size: 32rpx;
          color: #000000;
          text-align: center;
          font-weight: 500;
          margin-left: 10rpx;
        }
        .img-cur {
          width: 54rpx;
          height: 18rpx;
          margin-top: 10rpx;
          margin-left: 50%;
          transform: translateX(-50%);
        }
      }
    }
    .list-lay {
      padding: 26rpx 32rpx;
      background: #fff;
      .total {
        font-size: 24rpx;
        color: #999999;
        text-align: right;
        margin-bottom: 20rpx;
      }
    }
    .checkmore {
      background: #eeeeee;
      border-radius: 88rpx;
      width: 100%;
      height: 80rpx;
      padding: 24rpx;
      font-size: 32rpx;
      color: #666666;
      text-align: center;
      font-weight: 400;
    }
    .nodatalay {
      width: 100%;
      text-align: center;
      display: flex;
      flex-direction: column;
      align-items: center;
      position: absolute;
      left: 50%;
      top: 50%;
      transform: translate(-50%, -50%);
    }
    .nodataimg {
      width: 500rpx;
      height: 266rpx;
    }
    .nodatatext {
      font-size: 28rpx;
      color: #909399;
      font-weight: 400;
    }
    .tuan-item {
      margin-bottom: 80rpx;
      image {
        width: 686rpx;
        height: 380rpx;
        border-radius: 16rpx;
      }
      .title {
        font-size: 32rpx;
        color: #444;
        font-weight: 500;
        margin-top: 32rpx;
      }
      .btm-lay {
        display: flex;
        justify-content: space-between;
        margin-top: 10rpx;
        text {
          font-size: 36rpx;
          color: #f5a623;
          font-weight: 500;
          .sml {
            font-size: 24rpx;
          }
          .grey {
            font-size: 24rpx;
            color: #999;
            font-weight: 400;
            margin-left: 10rpx;
            text-decoration: line-through;
          }
        }
        .Siconv2-funnel {
          vertical-align: middle;
          margin-right: 10rpx;
          margin-top: -4rpx;
          &:before {
            font-size: 24rpx;
            color: #f5a623;
          }
        }
        .Sicon-lightning {
          vertical-align: middle;
          margin-top: 12rpx;
          &:before {
            font-size: 24rpx;
            color: #f5a623;
          }
        }
      }
    }
    .activ-item {
      margin-bottom: 80rpx;
      position: relative;
      image {
        width: 686rpx;
        height: 310rpx;
        border-radius: 16rpx;
      }
      .corner {
        background-image: linear-gradient(135deg, #f5a623 0%, #ff722b 100%);
        border-radius: 16rpx 0px 16rpx 0px;
        position: absolute;
        left: 0;
        top: 0;
        font-size: 24rpx;
        color: #fff;
        text-align: center;
        font-weight: 400;
        padding: 12rpx 25rpx;
      }
      .btm-lay {
        display: flex;
        justify-content: space-between;
        align-items: center;
        margin-top: 32rpx;
        .text {
          font-size: 36rpx;
          color: #000;
          font-weight: 400;
          margin-bottom: 20rpx;
          &.sml {
            font-size: 28rpx;
            color: #999;
            margin-bottom: 0;
          }
        }
        .btn {
          background: #faf6ee;
          border-radius: 80rpx;
          font-size: 24rpx;
          color: #f5a623;
          font-weight: 500;
          padding: 15rpx 25rpx;
          flex-shrink: 0;
        }
      }
    }
  }
</style>
