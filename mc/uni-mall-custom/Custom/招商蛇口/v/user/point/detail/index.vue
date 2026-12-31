<template>
  <view>
    <mc-head :title="jifen + '详情'"></mc-head>
    <view class="wrap" :style="wrapStyle">
      <view class="worddetail">
        <view class="item-dt">{{ jifen }}变更</view>
        <view class="item-dd"
          >变更详情
          <block v-if="infos.Points>=0">
            <text class="fr f-green font18">+{{ infos.Points }}</text>
          </block>
          <block v-else>
            <text class="fr f-red font18">{{ infos.Points }}</text>
          </block>
        </view>
        <view class="item-dd"
          >变更时间
          <text class="fr f_color444">{{ infos.TransTime }}</text>
        </view>
        <view class="item-dd"
          >{{ jifen }}类型
          <text class="fr f_color444">{{ infos.SceneName }}</text>
        </view>
      </view>
      <view class="worddetail mart8">
        <view class="item-dt">详情信息</view>
        <view class="item-dd font-24">来源名称： <text>{{infos.BizAccountName}}</text>
        </view>
        <view class="item-dd font-24">业态信息： <text>{{infos.BizTypeName}}</text>
        </view>
        <view class="item-dd font-24" v-if="infos.OrderNo">订单单号：<text>{{infos.OrderNo}}</text>
        </view>
        <view class="item-dd font-24" v-if="infos.ShopName">商户名称：<text>{{infos.ShopName}}</text>
        </view>
        <view class="item-dd font-24" v-if="infos.Amount">消费金额：<text>{{infos.Amount}}元</text>
        </view>
        <view class="item-dd font-24" v-if="infos.TradeTime">消费时间：<text>{{infos.TradeTime}}</text>
        </view>
      </view>
      <!-- 消费明细 -->
      <view class="consume-details" v-if="infos.TotalAmount>0">
        <view class="title">订单信息</view>
        <view class="consume-ul border-none">
          <view class="consume-li">订单总金额：<text>{{infos.TotalAmount}}元</text></view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        jifen: '',
        transID: '',
        transType: '',
        infos: {},
      }
    },

    components: {},
    props: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.transID = options.transId
      this.transType = options.transType
      this.jifen = this.$store.getters.ext.jifen
      this.getBonusDetail()
    },
    methods: {
      async getBonusDetail() {
        const res = await this.$axios({
          url: `api/user/Bonus/ZsskGetHuiDouDetail`,
          data: {
            mallID: this.$store.getters.mid,
            transID: this.transID,
            transType: this.transType
          },
        })
        if(res?.d) {
          this.infos = res.d
        }
      },
    },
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
