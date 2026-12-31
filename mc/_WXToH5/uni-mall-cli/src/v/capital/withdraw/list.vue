<template>
  <view>
    <mc-head title="提现记录" :backgroundValue="backgroundValue"></mc-head>
    <view class="bill-top-gradient"></view>
    <view :style="wrapStyle">
      <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" :down="downOption" @up="upCallback" @down="downCallback" :top="topNum">
        <view class="order-content">
          <view class="order-list">
            <view v-for="(item, index) in list" :key="index" class="order-item" @click="gotoPage" :data-url="item.DataHref">
              <view class="order-item-title">
                <view class="title-inner">
                  <view class="date">{{ item.CreateTime }}</view>
                  <text :class="'status-name ' + (item.WithdrawState == 2 ? 'status-2' : '') + ' ' + (item.WithdrawState == 3 ? 'status-3' : '')">{{ item.WithdrawStateDescription }}</text>
                </view>
              </view>
              <view class="order-item-details">
                <view class="detail">
                  <view class="type-name"> {{ item.RealName }}-{{ item.TransferChannelDescription }} </view>
                  <view class="type-desc">{{ item.TotalCount }}笔订单合并提现</view>
                </view>
                <view class="amount font-bold fc_default font16">
                  {{ item.TotalAmount }}
                </view>
              </view>
            </view>
          </view>
        </view>
      </mescroll-uni>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        list: [],
        backgroundValue: 'rgba(255, 255, 255, 0)',
        upOption: {
          page: {
            size: 10,
          },
          onScroll: false,
          empty: {
            top: 180,
            iconWidth: 138,
            iconHeight: 144,
            tip: '暂无数据',
            icon: 'https://i1.mallcoo.cn/sp_mall/6ao53eff-4122-4ef7-8c85-f4285fd1febb.png',
          },
        },
        downOption: {
          auto: false,
        },
        topNum: 0,
      }
    },
    components: {
      MescrollUni,
    },
    computed: {
      ...mapGetters(['mid']),
    },
    onLoad() {
      this.topNum = this.navigationBarHeight * 2
    },
    onReachBottom() {},
    methods: {
      upCallback(page) {
        this.getOrderList(page)
      },

      downCallback() {
        this.mescroll.resetUpScroll()
      },

      async getOrderList(page) {
        if (page.num === 1) {
          this.list = []
        }

        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_TRANSFER}/api/Withdrawal/GetWithDrawalRecord`,
          data: {
            MallID: this.mid,
            PageIndex: page.num,
            PageSize: page.size,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d.Data
          result.forEach((item) => {
            item.TotalAmount = this.$common.priceToYuan(item.TotalAmount)
            item.CreateTime = this.$common.dateFormat(item.CreateTime, 'yyyy-MM-dd HH:mm:ss')
            item.DataHref = `/v/capital/withdraw/detail?withdrawalOrderId=${item.ID}&tempWithOrderId=${item.TempWithOrderId}`
          })
          this.list = [...this.list, ...result]
          this.mescroll.endSuccess(result?.length || 0, result?.length === page.size)
        } else {
          this.mescroll.endErr()
        }
      },
    },
  }
</script>
<style lang="scss">
  page {
    background: $block-bg-white;
  }
</style>

<style lang="scss" scoped>
  /deep/ .navbar {
    .title,
    .mc-head-title {
      color: $white;
    }
  }

  // .g-pullrefresh {
  //   position: relative;

  //   &::before {
  //     content: '';
  //     position: absolute;
  //     top: 100rpx;
  //     left: 0;
  //     right: 0;
  //     bottom: 0;
  //     background: $block-bg-white;
  //     z-index: -1;
  //   }
  // }
  // .page-nodata .g-pullrefresh .gap-text {
  //   display: none;
  // }

  // .no-data-con {
  //   background: #fff;
  //   border-radius: 16rpx;
  //   padding: 88rpx 0 80rpx;
  //   text-align: center;

  //   .no-data-img {
  //     display: inline-block;
  //     vertical-align: middle;
  //     width: 138rpx;
  //     height: 144rpx;
  //   }

  //   .no-data-text {
  //     margin-top: 28rpx;
  //     font-size: 22rpx;
  //     text-align: center;
  //     color: $gray-300;
  //   }
  // }

  .order-content {
    padding: 20rpx 32rpx;
  }

  .bill-top-gradient {
    position: fixed;
    left: 0;
    top: 0;
    width: 100%;
    height: 17vh;
    background: $btn-bg;
    z-index: -1;
  }

  .order-list {
    .order-item {
      border-radius: 16rpx;
      background: #fff;
      box-shadow: 0 0 32rpx 0 rgba(#000, 0.06);

      &:not(:first-child) {
        margin-top: 24rpx;
      }
    }

    .order-item-title {
      display: flex;
      padding: 26rpx 24rpx;
      position: relative;
      @include border('bottom', 1px, #f4f4f4);

      .check-box {
        display: flex;
        align-items: center;
        justify-content: center;
        border-radius: 50%;
        width: 28rpx;
        height: 28rpx;
        border: 1px solid $theme-color;
        margin-right: 10rpx;
        .uiconfont {
          display: none;
          font-size: 28rpx;
          color: $theme-color;
        }
        &.active {
          .uiconfont {
            display: inline-block;
          }
        }
      }

      .title-inner {
        display: flex;
        min-width: 0;
        flex: 1;
        color: #606266;
        .status-name {
          color: #909399;
          margin-left: auto;
          &.status-3 {
            //成功
            color: #303133;
          }
          &.status-2 {
            //提现中
            color: #409eff;
          }
        }
      }
    }

    .order-item-details {
      display: flex;
      align-items: center;
      padding: 28rpx 24rpx;
      .detail {
        flex: 1;
        min-width: 0;
      }
      .type-name {
        font-size: 28rpx;
        color: #303133;
        font-weight: bold;
      }
      .type-desc {
        color: #909399;
        margin-top: 12rpx;
        @extend %ellipsis;
      }
    }
  }
  // .page-nodata .gap-text {
  //   display: none !important;
  // }
</style>
