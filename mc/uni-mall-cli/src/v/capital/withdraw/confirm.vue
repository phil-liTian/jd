<template>
  <view>
    <mc-head title="提现" :backgroundValue="backgroundValue"></mc-head>
    <view>
      <view class="top-banner" :style="wrapStyle"></view>
      <view class="page-wrap">
        <view class="confirm-info-form">
          <view class="confirm-info-title">提现信息</view>
          <view class="confirm-info-cells">
            <view class="confirm-info-cell">
              <view class="label">当前登录账号</view>
              <view class="con f_color333">{{ withdrawData.UserName ? withdrawData.UserName : '--' }}</view>
            </view>
            <view class="confirm-info-cell">
              <view class="label">本次提现金额</view>
              <view class="con fc_default">￥{{ withdrawData.TotalAmount }}</view>
            </view>
            <view class="confirm-info-cell">
              <view class="label">合计笔数</view>
              <view class="con fc_default">{{ withdrawData.TotalCount }}笔</view>
            </view>
          </view>
        </view>

        <view class="jj-cells jj-cells_form">
          <view class="jj-cell bt0">
            <view class="jj-cell__hd">
              <label class="jj-label f_color666">提现方式</label>
            </view>
            <view class="jj-cell__bd" @click="handleShowSelectChannel">
              <view class="jj-text taR">
                <view class="pay-type-select inline-block">
                  <view class="dis_flex" v-if="channelData.TransferChannel"> <image class="s-icon" :src="channelData.IconUrl" mode="widthFix"></image>{{ channelData.ChannelDescription }} </view>
                  <view class="dis_flex" v-else>当前环境暂无提现方式</view>
                </view>
              </view>
              <view class="jj-cell__arrow-right"></view>
            </view>
          </view>
          <view class="jj-cell bt0">
            <view class="jj-cell__hd">
              <label class="jj-label f_color666">提现人姓名</label>
            </view>
            <view class="jj-cell__bd">
              <input placeholder="请输入提现人姓名" placeholder-class="place-holder" class="jj-input taR" type="text" v-model.trim="realName" @input="bindNameInput" />
            </view>
          </view>
          <view class="withdraw-info" v-if="channelData.ChannelRemark && channelData.ChannelRemark.length">
            <view class="policy-rules-ul">
              <view v-for="(item, index) in channelData.ChannelRemark" :key="index" class="policy-rules-li">
                {{ item }}
              </view>
            </view>
          </view>
        </view>
      </view>
      <view v-if="channelData.TransferChannel" class="fixed-bottom">
        <view class="bottom-tip font12" v-if="channelData.Attention">
          {{ channelData.Attention }}
        </view>
        <view class="bill-bottom-btns">
          <button :class="'bill-bottom-btn font14 ' + (realName === '' || isDisabled2 ? 'bill-bottom-btn--disabled' : '')" @click="handleConfirm">
            {{ bottomBtnText }}
          </button>
        </view>
      </view>

      <view class="mask dis_block" v-if="showDialog" @click="closeShowDialog" @touchmove.stop.prevent="preventTouchMove" disabled="true"></view>
      <view :class="'withdraw-picker-dialog ' + (showDialog ? 'in' : '')" @touchmove.stop.prevent="preventTouchMove">
        <view class="picker-dialog">
          <view class="picker-dialog__header">
            <text class="picker-dialog__title">选择提现方式</text>
          </view>
          <scroll-view class="picker-dialog__body" scroll-y="true">
            <view class="picker-item-ul">
              <view v-for="(item, index) in withdrawData.TransferChannels" :key="index" class="picker-item-li" @click="handleChangeChannel" :data-index="index">
                <image class="icon" :src="item.IconUrl"></image>
                <view class="name">{{ item.ChannelDescription }}</view>
                <text class="arrow-r"></text>
              </view>
            </view>
          </scroll-view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  export default {
    data() {
      return {
        url: '',
        realName: '',
        isDisabled2: true,
        showDialog: false,
        bottomBtnText: '',
        tempWithdrawalId: '',
        dataSource: 4,
        withdrawData: {
          UserName: '',
          TotalAmount: '',
          TotalCount: '',
          TransferChannels: [],
        },
        channelData: {
          IconUrl: '',
          TransferChannel: false,
          ChannelRemark: [],
          Attention: '',
        },
        backgroundValue: 'rgba(255, 255, 255, 0)',
        channelUserId: '',
      }
    },
    computed: {
      ...mapGetters(['mid', 'appId', 'miniOpenId']),
    },
    onLoad() {
      const { id } = this.$Route.query
      this.tempWithdrawalId = id
      this.channelUserId = this.miniOpenId

      this.handleCountDown(5)
      this.getWithdrawData()
    },
    methods: {
      handleShowSelectChannel() {
        if (!this.withdrawData.TransferChannels.length) return
        this.showDialog = true
      },

      handleChangeChannel(e) {
        const index = e.currentTarget.dataset.key
        this.channelData = this.withdrawData.TransferChannels[index]
        this.showDialog = false
      },

      handleCountDown(count) {
        this.bottomBtnText = `请仔细确认以上信息（${count}s）`
        const timer = setInterval(() => {
          count--
          if (count < 0) {
            this.bottomBtnText = '确定提现'
            this.isDisabled2 = false
            clearInterval(timer)
          } else {
            this.bottomBtnText = `请仔细确认以上信息（${count}s）`
          }
        }, 1000)
      },

      async handleConfirm() {
        if (this.realName === '' || this.isDisabled2) return
        const res = await this.$axios({
          url: 'a/transfer/api/Withdrawal/ConfirmWithDrawal',
          data: {
            MallId: this.mid,
            TempWithdrawalId: this.tempWithdrawalId,
            DataSource: this.dataSource,
            RealName: this.realName,
            TransferChannel: this.channelData.TransferChannel,
            ChannelUserId: this.channelUserId,
          },
        })

        if (res.m === 1) {
          this.$common.goRoutePage({
            url: `/v/capital/withdraw/result`,
            query: {
              withdrawalOrderId: res.d.WithdrawOrderId,
              tempWithOrderId: res.d.TempWithdrawalId,
              description: res.d.ChannelDescription,
              amount: res.d.TotalAmount,
            },
            routeType: 'replace',
          })
        } else {
          this.$common.goRoutePage({
            url: '/v/capital/withdraw/result',
            query: {
              error: encodeURIComponent(res.e),
            },
            routeType: 'replace',
          })
        }
      },

      async getWithdrawData() {
        const res = await this.$axios({
          url: 'a/transfer/api/Withdrawal/GetTempWithdrawal',
          data: {
            MallId: this.mid,
            TempWithdrawalId: this.tempWithdrawalId,
            DataSource: this.dataSource,
          },
        })

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            res.d.TotalAmount = this.$common.priceToYuan(res.d.TotalAmount)
            this.withdrawData = res.d
            this.channelData = res.d.TransferChannels?.length ? res.d.TransferChannels[0] : {}
          }
        }
      },
      closeShowDialog() {
        this.showDialog = false
      },
    },
  }
</script>
<scripe lang="scss">
page {
  background: $block-bg-white;
}
</scripe>

<style lang="scss" scoped>
  ::v-deep .navbar {
    .title,
    .mc-head-title {
      color: $white;
    }
  }

  .page-wrap {
    padding: 20rpx 32rpx;
  }

  .top-banner {
    position: relative;
    &::after {
      content: '';
      position: absolute;
      top: 0;
      left: 0;
      right: 0;
      bottom: -80rpx;
      background: $btn-bg;
      z-index: -1;
    }
  }

  .confirm-info-form {
    background: $block-bg-white;
    box-shadow: 0 0 32rpx 0 rgba(#000, 0.06);
    border-radius: 16rpx;

    .confirm-info-title {
      padding: 24rpx 28rpx;
      font-size: 28rpx;
    }

    .confirm-info-cells {
      padding: 28rpx 24rpx 36rpx;
    }

    .confirm-info-cell {
      display: flex;

      .label {
        font-size: 28rpx;
        color: $gray-400;
      }

      .con {
        flex: 1;
        font-size: 28rpx;
        text-align: right;
        min-width: 0;
        @extend %ellipsis;
      }

      & + .confirm-info-cell {
        margin-top: 30rpx;
      }
    }

    & + .confirm-info-form {
      margin-top: 24rpx;
    }
  }

  .jj-cells_form {
    margin-top: 24rpx;
    box-shadow: 0 0 32rpx 0 rgba(#000, 0.06);
    border-radius: 16rpx;
  }

  .jj-cells {
    position: relative;
    line-height: 1.41176471;
    overflow: hidden;
    background: #fff;
    font-size: 28rpx;
  }

  .jj-cell {
    position: relative;
    display: flex;
    align-items: center;
    padding: 30rpx 24rpx;

    &::before {
      content: '';
      position: absolute;
      top: 0;
      left: 0;
      right: 0;
      height: 2rpx;
      background-color: rgba(#000, 0.1);
      transform-origin: 0 0;
      transform: scaleY(0.5);
      z-index: 2;
    }

    &.bt0 {
      &::before {
        display: none;
      }
    }
  }

  .jj-cell-c {
    flex-direction: column;
    align-items: normal;
  }

  .jj-cells_form .jj-cell__bd {
    display: flex;
  }

  .jj-cell__bd {
    position: relative;
    flex: 1;
    min-width: 0;
    margin-left: 20rpx;
  }

  .jj-picker {
    width: 100%;
    height: 100%;
  }

  .jj-input {
    background-color: transparent;
    font-size: inherit;
    height: 1.41176471em;
    line-height: 1.41176471;
  }

  .jj-text {
    min-height: 1.41176471em;
    line-height: 1.41176471;
    width: 100%;
    font-size: 28rpx;
    color: inherit;

    &.placeholder {
      color: #ccc;
    }
  }

  .jj-input,
  .jj-textarea {
    border: 0;
    width: 100%;
    outline: 0;
    font-size: 28rpx;
    color: inherit;
    -webkit-appearance: none;

    &.placeholder,
    &::placeholder {
      color: #ccc;
    }
  }

  .jj-cell__arrow-right {
    width: 16rpx;
    height: 16rpx;
    border-width: 2rpx 2rpx 0 0;
    border-style: solid;
    border-color: #555;
    transform: rotate(45deg);
    align-self: center;
    margin-left: 10rpx;
  }

  .withdraw-info {
    padding: 0 24rpx 24rpx;
  }

  .pay-type-select {
    padding-top: 6rpx;
  }

  .policy-rules-ul {
    padding: 14rpx 16rpx;
    border-radius: 16rpx;
    color: #f86d64;
    background: rgba(#f56c6c, 0.2);
    line-height: 1.5;

    .policy-rules-li {
      &:before {
        content: '·';
        font-size: 24rpx;
        font-weight: 1000;
        color: #f56c6c;
      }
    }
  }

  .s-icon {
    width: 32rpx;
    height: auto;
    margin-right: 8rpx;
  }

  .fixed-bottom {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 100%;
    z-index: 100;
  }

  .bottom-tip {
    padding: 13rpx $padlr_normal;
    background: rgba(var(--theme-color-rgb), 0.34); //lighten(var(--theme-color), 34%);
    color: $theme-color;
    font-size: $h5-font-size;
  }

  .bottom-btns {
    padding: 16rpx $padlr_normal calc(16rpx + var(--safe-bottom)) !important;
    background: $block-bg-white;
    display: flex;

    .btn {
      flex: 1;
      display: flex;
      align-items: center;
      justify-content: center;
      height: 80rpx;
      font-size: $h3-font-size;
      border-radius: 44rpx;
      &-default {
        color: $gray-300;
        border: 2rpx solid #eee;
      }
      &-primary {
        font-weight: bold;
        background: $btn-bg;
        color: $white;
      }
      & + .btn {
        margin-left: 38rpx;
      }
    }
  }

  .bill-bottom-btns {
    display: flex;
    align-items: center;
    padding: 16rpx $padlr_normal;
    background: $page-bg;
    padding-bottom: calc(16rpx + var(--safe-bottom)) !important;
    .bill-bottom-btn {
      flex: 1;
    }
  }

  .bill-bottom-btn {
    width: 100%;
    height: 80rpx;
    line-height: 80rpx;
    text-align: center;
    border: 0 none;
    font-size: 32rpx;
    color: $white;
    background: $btn-bg;
    border-radius: 44rpx;

    &--disabled {
      background: #ddd;
    }

    &--default {
      background: #ebeef5;
      color: #606266;
    }
  }

  .withdraw-picker-dialog {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 100%;
    z-index: 100;
    background: $block-bg-white;
    border-radius: 16rpx 16rpx 0 0;
    overflow: hidden;
    transform: translate3d(0, 100%, 0);
    transition: transform 0.3s ease-out;

    &.in {
      transform: translate3d(0, 0, 0);
      transition: transform 0.3s ease-in-out;
    }

    .picker-dialog {
      &__header {
        padding: 40rpx 0 32rpx;
        text-align: center;
      }

      &__title {
        font-size: 32rpx;
      }

      &__body {
        max-height: 50vh;
        padding: 0 32rpx 32rpx;
      }
    }
  }

  .picker-item-ul {
    .picker-item-li {
      display: flex;
      height: 120rpx;
      align-items: center;

      .icon {
        width: 32rpx;
        height: 32rpx;
        margin-right: 20rpx;
        // background: #ddd;
      }

      .name {
        flex: 1;
        min-width: 0;
        font-size: 28rpx;
        color: $gray-500;
        @extend %ellipsis;
      }

      .arrow-r {
        @include arrow('right', #555, 20rpx, 20rpx);
        margin-right: 6rpx;
      }

      & + .picker-item-li {
        position: relative;
        @include border('top', 1px, #f4f4f4);
      }
    }
  }
  .inline-block {
    display: inline-block;
  }
</style>
