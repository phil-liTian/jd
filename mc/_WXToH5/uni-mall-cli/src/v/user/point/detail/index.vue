<template>
  <view>
    <mc-head :title="jifen + '详情'"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <view class="worddetail">
        <view class="item-dt">{{ jifen }}变更</view>
        <view class="item-dd"
          >变更详情
          <block v-if="bonus >= 0">
            <text class="fr f-green font18">+{{ bonus }}</text>
          </block>
          <block v-else>
            <text class="fr f-red font18">{{ bonus }}</text>
          </block>
        </view>
        <view class="item-dd"
          >变更时间
          <text class="fr f_color444">{{ bonusTime }}</text>
        </view>
        <view class="item-dd"
          >{{ jifen }}类型
          <text class="fr f_color444">{{ bonusType }}</text>
        </view>
      </view>
      <view class="worddetail mart8">
        <view class="item-dt">详情信息</view>
        <view class="item-dd font-24" v-if="mallName != ''"
          >商场名称：
          <text>{{ mallName }}</text>
        </view>
        <view class="item-dd font-24" v-if="!re1IsNull"
          >订单单号：
          <text>{{ remark1 }}</text>
        </view>
        <view class="item-dd font-24" v-if="!re2IsNull"
          >商户名称：
          <text>{{ remark2 }}</text>
        </view>
        <view class="item-dd font-24" v-if="!re3IsNull"
          >消费金额：
          <text>{{ remark3 }}元</text>
        </view>
        <view class="item-dd font-24" v-if="!re4IsNull"
          >消费时间：
          <text>{{ remark4 }}</text>
        </view>
        <view class="item-dd font-24" v-if="re1IsNull && re2IsNull && re3IsNull && re4IsNull">
          <text>{{ desc }}</text>
        </view>
      </view>
      <!-- 消费明细 -->
      <view class="consume-details" v-if="consumeSkuList.length > 0 || totalAmount > 0 || promotionAmount > 0">
        <view class="title">订单信息</view>
        <template v-for="(item, index) in consumeSkuList">
          <view :key="index" class="consume-ul" v-if="consumeSkuList.length > 0">
            <view class="consume-li"
              >商品名称：<text>{{ item.ShopName }}</text></view
            >
            <view class="consume-li"
              >数量：<text>{{ item.ShopNumber }}</text></view
            >
            <view class="consume-li"
              >金额：<text>{{ item.DealWithAmount }}元</text></view
            >
          </view>
        </template>
        <view class="consume-ul border-none">
          <view class="consume-li" v-if="totalAmount > 0"
            >订单总金额：<text>{{ totalAmount }}元</text></view
          >
          <view class="consume-li" v-if="promotionAmount > 0"
            >优惠总金额：<text>{{ promotionAmount }}元</text></view
          >
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        consumeSkuList: [],
        totalAmount: '',
        promotionAmount: '',
        jifen: '',
        bonus: '',
        bonusTime: '',
        bonusType: '',
        mallName: '',
        remark1: '',
        remark2: '',
        remark3: '',
        remark4: '',
        desc: '',
        re1IsNull: '',
        re2IsNull: '',
        re3IsNull: '',
        re4IsNull: '',
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      const bonus = decodeURIComponent(options.Bonus)
      let bonusTime = decodeURIComponent(options.BonusTime)
      if (bonusTime.indexOf('+') > -1) {
        bonusTime = bonusTime.split('+').join(' ')
      }
      bonusTime = this.$common.dateFormat(bonusTime, 'yyyy-MM-dd HH:mm:ss')
      const bonusType = decodeURIComponent(options.BonusType)
      const desc = decodeURIComponent(options.Desc)
      const remark1 = decodeURIComponent(options.Remark1)
      const remark2 = decodeURIComponent(options.Remark2)
      const remark3 = decodeURIComponent(options.Remark3)
      let remark4 = decodeURIComponent(options.Remark4)
      if (remark4.indexOf('+') > -1) {
        remark4 = remark4.split('+').join(' ')
      }
      const consumeSkuList = this.$common.isNullOrEmpty(options.ConsumeSkuList) ? '' : JSON.parse(options.ConsumeSkuList)
      const totalAmount = decodeURIComponent(options.TotalAmount)
      const promotionAmount = decodeURIComponent(options.PromotionAmount)
      const mallName = this.$common.isNullOrEmpty(decodeURIComponent(options.MallName)) ? '' : decodeURIComponent(options.MallName)

      if (this.$common.isNullOrEmpty(remark1) || remark1 === 'null') {
        this.re1IsNull = true
      }

      if (this.$common.isNullOrEmpty(remark2) || remark2 === 'null') {
        this.re2IsNull = true
      }

      if (this.$common.isNullOrEmpty(remark3) || remark3 === 'null') {
        this.re3IsNull = true
      }

      if (this.$common.isNullOrEmpty(remark4) || remark4 === 'null') {
        this.re4IsNull = true
      }

      this.bonus = bonus
      this.bonusType = bonusType
      this.bonusTime = bonusTime
      this.desc = desc
      this.remark1 = remark1
      this.remark2 = remark2
      this.remark3 = remark3
      this.remark4 = remark4
      this.consumeSkuList = consumeSkuList
      this.totalAmount = totalAmount
      this.promotionAmount = promotionAmount
      this.mallName = mallName
      this.jifen = this.$store.getters.ext.jifen
    },
    methods: {},
  }
</script>
<style lang="scss" scoped>
  .f-blue {
    color: $bluetip-color !important;
  }
  .f-red {
    color: $redtip-color !important;
  }
  .f-green {
    color: $common-color !important;
  }
  .worddetail {
    padding: $padlr_normal;
    background-color: $block-bg-white;
    .item-dt {
      font-size: $h2-font-size;
      color: $level1-font-color;
    }
    .item-dd {
      margin-top: 30rpx;
      font-size: $h4-font-size;
      color: $level2-font-color;
      &.font-24 {
        font-size: $h5-font-size;
      }
      text.fr {
        display: inline-block;
        width: 70%;
        text-align: right;
        @extend %ellipsis;
        word-break: break-all;
      }
    }
  }
  .consume-details {
    padding: 32rpx;
    background: #fff;
    margin-top: 16rpx;
    .title {
      font-size: 36rpx;
      color: #000;
    }
    .consume-ul {
      font-size: 24rpx;
      color: #999;
      line-height: 24rpx;
      border-bottom: 2rpx solid #f4f4f4;
      margin-top: 30rpx;
      padding-bottom: 6rpx;
      .consume-li {
        margin-bottom: 24rpx;
      }
    }
  }
  .border-none {
    border: none;
  }
</style>
