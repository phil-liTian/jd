<template>
  <view>
    <!-- 顶部导航 -->
    <mc-head title="领取券"></mc-head>
    <!-- 主体内容 -->
    <view class="couponbagDetail" :style="wrapStyle + ';'">
      <view class="linner">
        <!-- 头部 -->
        <view class="detail-head mart10">
          <view class="event_bar event_bar2 no-shadow">
            <view class="cinner">
              <view class="cinner-con">
                <view :class="'left_inner icobg' + initData.Type">
                  <view class="text">{{ initData.TypeName }}</view>
                  <view class="Sicon-arch"></view>
                </view>
                <view class="inner">
                  <view class="event_title">{{ initData.Name }}</view>
                  <view class="event_sub" v-if="initData.Subtitle">
                    {{ initData.Subtitle }}
                  </view>
                </view>
              </view>
            </view>
          </view>
          <view class="detail-head-line"></view>
          <view class="detail-inner">
            <view class="detail-time">有效期：{{ initData.ValidityPeriod }}</view>
          </view>
        </view>
        <!-- 中间内容 -->
        <view class="detail-middle">
          <view class="middle-item" v-if="initData.Desc">
            <view class="middle-item-tit font12">券内容</view>
            <view class="middle-item-content">
              <mc-richtext class="rich-text" :text="initData.Desc"></mc-richtext>
            </view>
          </view>
          <view class="middle-item" v-if="initData.PartTime">
            <view class="middle-item-tit font12">使用时段</view>
            <view class="middle-item-content">{{ initData.PartTime }}</view>
          </view>
          <view class="middle-item" v-if="initData.ConsumerHotline">
            <view class="middle-item-tit font12">商家电话</view>
            <view class="middle-item-content">{{ initData.ConsumerHotline }}</view>
          </view>
          <view class="middle-item" v-if="initData.UseDesc">
            <view class="middle-item-tit font12">使用须知</view>
            <view class="middle-item-content rich-text">
              <mc-richtext :text="initData.UseDesc"></mc-richtext>
            </view>
          </view>
          <block v-if="applyMerchList.length">
            <view class="detail-middle-title font16 middle-up">适用范围</view>
            <view v-for="(item, index) in applyMerchList" :key="index" class="shopItembar">
              <view :class="'shopitemtog ' + (item.firisOpen ? 'open' : 'collapse')" v-if="item.showMallTitle" @click="togshop" :data-index="index">
                <text class="sname">{{ item.MallName }}</text>
                <text class="showtog">{{ item.firisOpen ? '收起' : '展开' }}</text>
              </view>
              <view class="shopitemcon" :style="item.firisOpen ? 'max-height:4260rpx' : 'max-height:0'">
                <view :class="'foot-item ' + (item.isOpen ? 'open' : 'collapse')">
                  <view class="foot-item-tit notUsed" v-if="item.TypeName">
                    <view>{{ item.TypeName }}</view>
                    <view class="shop-count">（{{ item.ShopList.length }}）</view>
                  </view>
                  <view class="foot-item-list" :id="'board' + index">
                    <view v-for="(itemS, indexS) in item.ShopList" :key="indexS" class="foot-tag-item" :id="'sbord_' + indexS" @click="gotoDetail" :data-mallid="item.MallID" :data-id="itemS.ShopID">
                      {{ itemS.ShopName }}
                    </view>
                  </view>
                  <view v-if="item.isShow" class="foot-item-tit notUsed foot-item-tit-bt" @click="checkapply" :data-index="index">
                    <text class="toggle-name">更多</text>
                  </view>
                  <view v-if="item.isShow" class="foot-mask"></view>
                </view>
              </view>
            </view>
          </block>
        </view>
      </view>
      <view class="flm-footer">
        <button class="acct-btn font16" @click="handleReceive">立即领取</button>
      </view>
    </view>

    <!-- 领券结果弹窗 -->
    <view v-if="isGiftPopShow" class="mask dis_block" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true"></view>
    <view v-if="isGiftPopShow" class="archdonatepop" @touchmove.stop.prevent="preventTouchMove" disable-scroll="true">
      <view class="con">
        <view class="tit">{{ errorTitle }}</view>
        <image src="https://i1.mallcoo.cn/sp_mall/69m9ye77-77ff-4c8a-a122-eed063699f9e.png" class="pic"></image>
        <text class="word">{{ errorInfo }}</text>
        <view class="more" @click="gotoHome">去看看更多内容</view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  const CUtil = require('../utils/index.js')
  export default {
    components: {},
    data() {
      return {
        // 券ID
        id: 0,
        // 领取类型
        type: '',
        // 券详情数据
        initData: {},
        // 适用商户列表
        applyMerchList: [],
        // 领取失败弹窗
        isGiftPopShow: false,
        errorTitle: '',
        errorInfo: '',
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.id = this.$Route.query.id || 0
      this.type = this.$Route.query.type
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.getDetail()
    },
    methods: {
      // 获取券详情
      async getDetail() {
        const [err, res] = await this.$axios({
          url: 'api/home/SmallTicketQrCode/GetInfoByID',
          data: {
            ID: this.id,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (err) {
          this.isGiftPopShow = true
          this.errorTitle = '领取失败'
          this.errorInfo = '请求失败，请稍后重试'
          return
        }
        if (res.d != null) {
          const tempData = res.d
          tempData.Desc = `<div style="word-break: break-word;white-space: pre-wrap;">${tempData.Desc}</div>`
          tempData.UseDesc = CUtil.toNullTrim(tempData.UseDesc) != '' ? this.$common.formatRichText(CUtil.toNullTrim(tempData.UseDesc)) : CUtil.toNullTrim(tempData.UseDesc)
          tempData.PartTime = CUtil.toNullTrim(tempData.PartTime)
          tempData.ConsumerHotline = CUtil.toNullTrim(tempData.ConsumerHotline)
          this.initData = tempData
          // 获取商户信息
          if (tempData.Verification == 3) {
            this.GetShop(tempData.ID)
          }
        } else {
          let info = res.e
          if (res.m == 0) {
            info = '数据不存在'
          } else if (res.m == 638) {
            info = '亲，这张券已经被领取过了哦'
          }
          this.isGiftPopShow = true
          this.errorTitle = '领取失败'
          this.errorInfo = info
        }
      },

      // 获取商户信息
      async GetShop(cvrID) {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/mycoupon/GetShopByCVRID?cvrID=` + cvrID,
          data: {},
        })
        if (res == null) return
        // 判断数据是否获取失败
        if (res.m == 0) {
          this.$common.showToast(res.e)
          return
        }
        const data = res.d || []
        // 过滤空名称商户
        data.forEach((item) => {
          if (item.ShopList) {
            item.ShopList = item.ShopList.filter(function (item) {
              return item.ShopName != null && item.ShopName != ''
            })
          }
        })
        // 初始化商场标题展示与展开状态
        let firstMallId = 0
        data.forEach((item, index) => {
          item.showMallTitle = true
          if (index == 0) {
            firstMallId = item.MallID
            item.firisOpen = true
          } else {
            if (item.MallID == firstMallId) {
              item.firisOpen = true
            } else {
              item.firisOpen = false
            }
            if (item.MallID == data[index - 1].MallID) {
              item.showMallTitle = false
            }
          }
        })
        this.applyMerchList = data

        // 处理商户信息展示中超过2行显示更多按钮
        this.$nextTick(async () => {
          for (let i = 0; i < data.length; i++) {
            if (data[i].ShopList && data[i].ShopList.length > 1) {
              let firstOne = 0
              let firstHeight = 0
              const res1 = await this.$common.queryElementInfoSync(`#sbord_${0}`, null)
              const res2 = await this.$common.queryElementInfoSync(`#sbord_${data[i].ShopList.length - 1}`, null)
              if (res1 != null) {
                firstOne = res1.top
                firstHeight = res1.height
              }
              if (res2 != null) {
                data[i].isShow = res2.top - firstOne >= 2 * (firstHeight + 10)
              }
            }
          }
          this.applyMerchList = data.concat()
          this.$forceUpdate()
        })
      },

      // 商场 展开/收起
      togshop(e) {
        const idx = e.currentTarget.dataset.index
        const applyMerchList = this.applyMerchList
        const mallid = applyMerchList[idx].MallID
        const firisOpen = applyMerchList[idx].firisOpen
        applyMerchList.forEach((item) => {
          if (item.MallID == mallid) {
            item.firisOpen = !firisOpen
          }
        })
        this.applyMerchList = applyMerchList
      },

      // 商户 - 更多
      checkapply(e) {
        const idx = e.currentTarget.dataset.index
        this.applyMerchList[idx].isOpen = !this.applyMerchList[idx].isOpen
        this.applyMerchList[idx].isShow = false
        this.applyMerchList = this.applyMerchList.concat()
      },

      // 点击商户跳转到商户详情页
      gotoDetail(e) {
        const id = e.currentTarget.dataset.id
        const mallid = e.currentTarget.dataset.mallid
        if (mallid == this.mid) {
          this.$common.goRoutePage({
            url: 'v/shop/detail/detail?id=' + id,
          })
        }
      },

      // 立即领取
      async handleReceive() {
        const [err, res] = await this.$axios({
          url: `${process.env.VUE_APP_API_COUPON}/MyCoupon/GetCoupon`,
          data: {
            ID: this.id,
            sendType: this.type,
            MallID: this.mid,
          },
        })
          .then((res) => [null, res])
          .catch((err) => [err, null])
        if (err) {
          this.isGiftPopShow = true
          this.errorTitle = '领取失败'
          this.errorInfo = '请求失败，请稍后重试'
          return
        }
        // 判断是否领取成功
        if (res.m == 1) {
          this.$common.showToast('领取成功')
          setTimeout(() => {
            this.$common.goRoutePage({
              url: 'v/coupon/mycoupon/details?couponID=' + res.d,
            })
          }, 1500)
        } else {
          let info = res.e
          if (res.m == 636) {
            info = '您今日已达到此券的领取数量上限'
          } else if (res.m == 637) {
            info = '您已达到此券的领取数量上限'
          } else if (res.m == 638) {
            info = '抱歉，此券已无库存'
          }
          this.isGiftPopShow = true
          this.errorTitle = '领取失败'
          this.errorInfo = info
        }
      },

      // 去看看更多内容
      gotoHome() {
        this.$common.goHomePage()
      },
    },
  }
</script>

<style lang="scss">
  page {
    min-height: 100vh;
    background-color: #fff;
  }
</style>
<style lang="scss" scoped>
  @import '/assets/coupon.scss';
  .couponbagDetail {
    .linner {
      padding: 20rpx 30rpx 160rpx;
      padding-bottom: calc(160rpx + var(--safe-bottom));
    }
    .detail-head {
      width: 100%;
      background-color: $block-bg-white;
      border-radius: 16rpx;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
      .event_bar .left_inner {
        width: 80rpx;
        height: 80rpx;
        position: relative;
        justify-content: center;
        &.icobg1 {
          color: #f7c328;
        }
        &.icobg2 {
          color: #f47498;
        }
        &.icobg3 {
          color: #d798e9;
        }
        &.icobg4 {
          color: #1dd2a6;
        }
        &.icobg5 {
          color: #56b9f2;
        }
        &.icobg6 {
          color: #ff8453;
        }
        &.icobg7 {
          color: #86d332;
        }
        .text {
          position: relative;
          z-index: 2;
          font-size: 24rpx;
          color: #fff;
        }
        .Sicon-arch {
          font-size: 80rpx;
          color: inherit;
          line-height: 80rpx;
          position: absolute;
          left: 0;
          top: 0;
        }
      }
      .detail-head-line {
        width: 100%;
        height: 2rpx;
        border-bottom: 2rpx dashed $bg-gray-color;
        position: relative;
        &::before {
          position: absolute;
          content: '';
          width: 20rpx;
          height: 20rpx;
          top: -9rpx;
          left: -10rpx;
          background: $bg-gray-color;
          border-radius: 10rpx;
          z-index: 3;
        }
        &::after {
          position: absolute;
          content: '';
          width: 20rpx;
          height: 20rpx;
          top: -9rpx;
          right: -10rpx;
          background: $bg-gray-color;
          border-radius: 10rpx;
          z-index: 3;
        }
      }
      .detail-inner {
        position: relative;
        padding: 40rpx 32rpx;
        .detail-time {
          font-size: 24rpx;
          color: $gray-300;
        }
      }
    }
    .detail-middle {
      margin-top: 16rpx;
      background-color: $block-bg-white;
      border-radius: 16rpx;
      padding: 38rpx 32rpx;
      box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.06);
      .detail-middle-title {
        font-weight: bold;
      }
      .middle-up {
        margin-top: 68rpx;
      }
      .middle-item {
        margin: 32rpx 0 0;
        &:first-child {
          margin: 0;
        }
        .middle-item-tit {
          color: $gray-300;
          line-height: 24rpx;
          margin-bottom: 12rpx;
        }
        .middle-item-content {
          color: $gray-500;
          font-size: 28rpx;
          &:not(.rich-text) {
            line-height: 34rpx;
          }
          .rich-text {
            line-height: 1.4;
          }
        }
      }
      .foot-item {
        margin: 36rpx 0 0;
        position: relative;
        .foot-item-tit {
          display: flex;
          align-items: flex-end;
          font-size: 28rpx;
          color: $gray-300;
          position: relative;
          .shop-count {
            color: $gray-200;
            font-size: 24rpx;
          }
          &.notUsed .toggle-name {
            float: right;
            padding-right: 25rpx;
            position: relative;
            &::after {
              display: block;
              content: '';
              width: 12rpx;
              height: 12rpx;
              border: $gray-300 solid;
              border-width: 1rpx 1rpx 0 0;
              transform: rotate(-45deg);
              position: absolute;
              top: 12rpx;
              right: 0;
            }
          }
        }
        .foot-item-tit-bt {
          margin-top: 10rpx;
          display: flex;
          align-items: center;
          justify-content: center;
          .toggle-name {
            float: none;
          }
        }
        .foot-item-list {
          margin-top: 32rpx;
          max-height: 6000rpx;
          transition: max-height 2s cubic-bezier(0, 0, 0.5, 1);
          .foot-tag-item {
            display: inline-block;
            font-size: 24rpx;
            color: #f5a623;
            background: rgba(254, 242, 223, 0.8);
            padding: 0 20rpx;
            margin: 0 20rpx 24rpx 0;
            border-radius: 20rpx;
            line-height: 36rpx;
          }
        }
        &.collapse .notUsed .toggle-name::after {
          top: 6rpx;
          transform: rotate(135deg);
        }
        &.collapse .foot-item-list {
          max-height: 120rpx;
          overflow: hidden;
          transition: max-height 0.6s cubic-bezier(0, 0, 0.1, 1);
        }
      }
    }
  }

  .foot-mask {
    position: absolute;
    left: 0;
    bottom: 32rpx;
    width: 100%;
    height: 60rpx;
    background-image: linear-gradient(180deg, rgba(255, 255, 255, 0.5) 0%, white 100%);
  }

  .shopitemtog {
    display: flex;
    justify-content: space-between;
    padding-top: 28rpx;
    &.open .showtog::after {
      content: '';
      transform: rotate(135deg);
      top: 6rpx;
    }
    .sname {
      color: #333;
      font-size: 28rpx;
    }
    .showtog {
      color: $gray-300;
      padding-right: 32rpx;
      position: relative;
      &::after {
        display: block;
        content: '';
        width: 12rpx;
        height: 12rpx;
        position: absolute;
        border: $gray-300 solid;
        border-width: 1rpx 1rpx 0 0;
        transform: rotate(-45deg);
        top: 14rpx;
        right: 8rpx;
      }
    }
  }

  .shopitemcon {
    transition: max-height ease 0.5s;
    overflow: hidden;
  }

  .flm-footer {
    position: fixed;
    left: 0;
    bottom: 0;
    padding: 18rpx 30rpx;
    padding-bottom: calc(18rpx + var(--safe-bottom));
    width: 100%;
    background: #fff;
    border-top: 1rpx solid $border-gray-color;
    .acct-btn {
      height: 80rpx;
      line-height: 80rpx;
      border-radius: 44rpx;
      color: #fff;
      background: $lg-btn-bg;
    }
  }

  .archdonatepop {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%);
    z-index: 100;
    width: 80%;
    .con {
      background: #fff;
      border-radius: 16px;
      padding: 21px 15px 18px;
      text-align: center;
      .tit {
        color: #333;
        font-weight: bold;
        text-align: center;
        font-size: 18px;
      }
      .pic {
        width: 148px;
        height: 77px;
        display: block;
        margin: 32px auto;
      }
      .word {
        font-size: 14px;
        color: $gray-300;
        text-align: center;
        line-height: 20px;
      }
      .more {
        border-radius: 40px;
        background-image: $lg-btn-bg;
        color: #fff;
        font-weight: bold;
        text-align: center;
        margin: 20px auto 10px;
        display: block;
        font-size: 16px;
        width: 190px;
        height: 40px;
        padding-top: 12px;
      }
    }
  }
</style>
