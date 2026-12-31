<template>
  <view>
    <mc-head title="提现详情" :backgroundValue="backgroundValue"></mc-head>
    <view>
      <view :style="wrapStyle">
        <mescroll-uni ref="mescrollRef" @init="mescrollInit" :up="upOption" :down="downOption" @up="upCallback" @down="downCallback" :top="topNum">
          <view class="rebate-header">
            <view class="rebate-calc-row">
              <view class="rebate-calc-col">
                <view class="tit">
                  <mc-numdot :number="withdrawData.AmountDesc" numSize="28" dotSize="28"></mc-numdot>
                </view>
                <view class="desc">
                  <view class="copy-btn-wrap" v-if="withdrawData.ID">
                    <view class="copy-btn" @click="handleClipboardData" :data-id="withdrawData.ID"></view>
                    <text class="icon--copy-w"></text>
                  </view>
                  <text>{{ withdrawData.ID }}</text>
                </view>
              </view>
            </view>
          </view>
          <view class="page-wrap" :class="{ pagebottom190: showButton }">
            <view :class="'bill-pannel ' + (isCloseOrderInfo ? 'bill-pannel--detailclose' : '')">
              <view class="bill-pannel-con">
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">提现状态</view>
                    </view>
                    <view class="content">
                      {{ withdrawData.WithdrawStateDescription }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p" v-if="withdrawData.WithdrawState == 4">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">失败原因</view>
                    </view>
                    <view class="content">
                      <text style="white-space: pre-wrap">{{ withdrawData.FailReason | filterWord(13) }}</text>
                    </view>
                  </view>
                </view>
                <view class="bill-item-p" v-if="withdrawData.WithdrawState == 3">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">提现成功时间</view>
                    </view>
                    <view class="content">
                      {{ withdrawData.CompleteTime ? withdrawData.CompleteTime : '--' }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">提现渠道</view>
                    </view>
                    <view class="content">
                      <text style="white-space: pre-wrap">{{ withdrawData.TransferChannelDescription | filterWord(20) }}</text>
                    </view>
                  </view>
                </view>
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">提现人真实姓名</view>
                    </view>
                    <view class="content">
                      {{ withdrawData.RealName }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">提现单号</view>
                    </view>
                    <view class="content">
                      <view class="copy-btn-wrap" v-if="withdrawData.ID">
                        <view class="copy-btn" @click="handleClipboardData" :data-id="withdrawData.ID"></view>
                        <text class="icon--copy f_color606266"></text>
                      </view>
                      <text style="white-space: pre-wrap">{{ withdrawData.ID | filterWord(20) }}</text>
                    </view>
                  </view>
                </view>
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">提现渠道单号</view>
                    </view>
                    <view class="content" v-if="withdrawData.TransactionId">
                      {{ withdrawData.TransactionId ? withdrawData.TransactionId : '--' }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">提现用户ID</view>
                    </view>
                    <view class="content">
                      {{ withdrawData.CreateUserId }}
                    </view>
                  </view>
                </view>
                <view class="bill-item-p">
                  <view class="bill-item-p-inner">
                    <view>
                      <view class="name f_color999">提现渠道用户ID</view>
                    </view>
                    <view class="content">
                      {{ withdrawData.ChannelUserId }}
                    </view>
                  </view>
                </view>
              </view>

              <view class="bill-pannel-unfoldbtn" v-if="isCloseOrderInfo" @click="isCloseOrderInfo = !isCloseOrderInfo">
                <view class="unfold-text">查看更多详情</view>
                <view class="unfold-arrow"></view>
              </view>
            </view>

            <view class="order-list">
              <view class="order-item">
                <view class="order-item-title">
                  <view class="title-inner">
                    <view class="date">本次提现包含的订单</view>
                    <text class="status-name">合计</text><text class="fc_default">{{ totalCount }}笔</text>
                  </view>
                </view>
                <view v-for="(item, index) in list" :key="index" class="order-item-details">
                  <view class="detail">
                    <view class="type-name"> {{ item.TransferBusinessDescription }}-{{ item.BusinessNodeDescription }} </view>
                    <view class="type-desc">{{ item.OrderNo }}</view>
                  </view>
                  <view class="amount font-bold font16"> ￥{{ item.Amount }} </view>
                </view>
              </view>
            </view>
          </view>
        </mescroll-uni>
        <!-- 去收款 -->
        <view class="fixb_btn" v-if="showButton">
          <button class="btn2" @click="handleMerchantTransfer">
            <view class="taC">
              去收款
              <view v-if="remainingTime" class="font11" style="opacity: 0.7">
                {{ remainingTime }}
              </view>
            </view>
          </button>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  import { mapGetters } from 'vuex'
  import mcNumdot from './components/mc-numdot/mc-numdot'
  import MescrollMixin from '@/components/mc-pull-refresh/mescroll-uni/mescroll-mixins.js'
  import MescrollUni from '@/components/mc-pull-refresh/mescroll-uni/mescroll-uni.vue'
  export default {
    mixins: [MescrollMixin],
    data() {
      return {
        withdrawalOrderId: 0,
        tempWithOrderId: 0,
        isCloseOrderInfo: true,
        list: [],
        withdrawData: {},
        totalCount: 0,
        backgroundValue: 'rgba(255, 255, 255, 0)',
        upOption: {
          page: {
            size: 10,
          },
          onScroll: false,
        },
        downOption: {
          auto: false,
        },
        topNum: 0,
        currentTime: new Date(),
        endTime: null,
        remainingTime: '剩余 00:00:00',
        timer: null,
        showButton: false,
        isConfirm: false,
      }
    },

    components: {
      mcNumdot,
      MescrollUni,
    },
    computed: {
      ...mapGetters(['mid', 'appId']),
    },
    filters: {
      filterWord(val, maxlength) {
        if (val && val.length > maxlength) {
          const count = Math.floor(val.length / maxlength)
          let str = ''
          for (var i = 0; i < count; i++) {
            str += val.slice(maxlength * i, maxlength * (i + 1)) + '\n'
          }
          return str + val.slice(maxlength * count, val.length)
        }
        return val
      },
    },
    onLoad() {
      const { withdrawalOrderId, tempWithOrderId } = this.$Route.query

      if (withdrawalOrderId) {
        this.withdrawalOrderId = withdrawalOrderId
      }

      if (tempWithOrderId) {
        this.tempWithOrderId = tempWithOrderId
      }

      this.topNum = this.navigationBarHeight * 2

      this.getOrderInfo()
    },
    onUnload() {
      this.timer && clearInterval(this.timer)
    },
    methods: {
      upCallback(page) {
        this.getOrderList(page)
      },

      downCallback() {
        this.getOrderInfo()
        this.mescroll.resetUpScroll()
      },

      handleClipboardData(e) {
        const { id } = e.currentTarget.dataset
        this.$common.setClipboardData(id).then(() => {
          this.$common.showToast('已复制提现单号：' + id)
        })
      },

      handleLoadMore() {
        this.getOrderList(false)
      },

      async getOrderList(page) {
        if (page.num === 1) {
          this.list = []
        }

        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_TRANSFER}/api/transferOrder/GetTransferOrders`,
          data: {
            MallId: this.mid,
            TempWithOrderId: this.tempWithOrderId,
            PageIndex: page.num,
            PageSize: page.size,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const result = res.d.Data
          result.forEach((item) => {
            item.Amount = this.$common.priceToYuan(item.Amount)
            item.CreateTime = this.$common.dateFormat(item.CreateTime, 'yyyy-MM-dd HH:mm:ss')
          })
          this.list = [...this.list, ...result]
          this.totalCount = res.d.TotalCount
          this.mescroll.endSuccess(result?.length || 0, result?.length === page.size)
        } else {
          this.mescroll.endErr()
        }
      },

      startCountdown() {
        this.timer = setInterval(() => {
          this.updateCountdown()
        }, 1000)
        this.updateCountdown()
      },

      updateCountdown() {
        this.currentTime = new Date()

        // 如果当前时间已经超过结束时间
        if (this.currentTime >= this.endTime) {
          this.remainingTime = '剩余 00:00:00'
          this.showButton = false
          clearInterval(this.timer)
          return
        }

        this.showButton = true

        // 计算剩余时间（毫秒）
        const diff = this.endTime - this.currentTime

        // 转换为小时、分钟、秒
        const hours = Math.floor(diff / (1000 * 60 * 60))
        const minutes = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60))
        const seconds = Math.floor((diff % (1000 * 60)) / 1000)

        // 格式化显示
        this.remainingTime = '剩余 ' + [hours.toString().padStart(2, '0'), minutes.toString().padStart(2, '0'), seconds.toString().padStart(2, '0')].join(':')

        // 如果剩余时间小于等于0，隐藏按钮
        if (diff <= 0) {
          this.showButton = false
          clearInterval(this.timer)
        }
      },
      handleMerchantTransfer() {
        if (!uni.canIUse('requestMerchantTransfer')) {
          uni.showModal({
            content: '你的微信版本过低，请更新至最新版本。',
            showCancel: false,
          })
          return
        }
        if (this.isConfirm) return
        this.isConfirm = true
        uni.requestMerchantTransfer({
          mchId: this.withdrawData.MchId,
          appId: this.appId,
          package: this.withdrawData.PackageInfo,
          success: async () => {
            this.isConfirm = false
            await this.confirmReceipt()
            this.getOrderInfo()
          },
          fail: (res) => {
            this.isConfirm = false
          },
        })
      },

      async getOrderInfo() {
        this.timer && clearInterval(this.timer)
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_TRANSFER}/api/Withdrawal/GetWithdrawalDetail`,
          data: {
            MallId: this.mid,
            WithdrawalOrderId: this.withdrawalOrderId,
          },
        })

        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          res.d.AmountDesc = this.$common.priceToYuan(res.d.Amount)
          if (res.d.CompleteTime) {
            res.d.CompleteTime = this.$common.dateFormat(res.d.CompleteTime, 'yyyy-MM-dd HH:mm:ss')
          }
          this.withdrawData = res.d

          // 提现中，判断是否展示去收款按钮
          if (res.d.IsUseUserConfirmMode && res.d.WithdrawState === 2) {
            clearInterval(this.timer)
            const applyTime = new Date(res.d.CreateTime)
            this.endTime = new Date(applyTime.getTime() + 24 * 60 * 60 * 1000)
            this.startCountdown()
          } else {
            this.showButton = false
          }
        }
      },

      confirmReceipt() {
        return new Promise(async (resolve) => {
          try {
            await this.$axios({
              url: `${process.env.VUE_APP_API_TRANSFER}/api/Withdrawal/ConfirmReceipt`,
              data: {
                MallId: this.mid,
                WithdrawalOrderId: this.withdrawalOrderId,
              },
            })
          } catch (e) {}
          resolve()
        })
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

  .bill-pannel {
    position: relative;
    border-radius: 16rpx;
    background: #fff;
    box-shadow: 0 0 32rpx 0 rgba(0, 0, 0, 0.12);

    & + .bill-pannel {
      margin-top: 28rpx;
    }

    .bill-pannel-title {
      font-size: 32rpx;
      padding: 34rpx 24rpx;
    }

    .bill-pannel-con {
      padding: 0 24rpx 37rpx;
    }

    .bill-pannel-con2 {
      padding: 32rpx;
    }

    .bill-pannel-item {
      padding: 24rpx 0;
      position: relative;

      &::after {
        content: '';
        position: absolute;
        top: 0;
        left: 0;
        right: 0;
        width: 100%;
        height: 1px;
        background: #eee;
        transform: scaleY(0.5);
        transform-origin: 0 0;
      }

      .bill-item-p {
        & + .bill-item-p {
          margin-top: 28rpx;
        }
      }
    }

    .bill-item-p {
      & + .bill-item-p {
        margin-top: 24rpx;
      }

      .bill-item-p-inner {
        display: flex;
        font-size: 28rpx;
        word-break: break-all;

        .name {
          color: $gray-400;
        }

        .remark {
          color: $gray-300;
          font-size: 24rpx;
          margin-top: 4rpx;
        }

        .content {
          flex: 1;
          min-width: 0;
          text-align: right;
          margin-left: auto;
          padding-left: 20rpx;
        }

        .img {
          width: 34rpx;
          height: 34rpx;
          border-radius: 4rpx;
          display: inline-block;
          vertical-align: middle;
        }
      }
    }

    &--sm {
      .bill-item-p {
        .bill-item-p-inner {
          font-size: 26rpx;
        }
      }
    }
  }

  .bill-pannel {
    .bill-pannel-con {
      padding-top: 30rpx;
      padding-bottom: 80rpx;
      .bill-item-p {
        & + .bill-item-p {
          margin-top: 30rpx;
        }
      }
    }
  }

  .copy-btn-wrap {
    display: inline-block;
    position: relative;
    margin-right: 6rpx;
    .copy-btn {
      position: absolute;
      top: 50%;
      left: 50%;
      width: 64rpx;
      height: 64rpx;
      transform: translate(-50%, -50%);
    }
  }

  .page-wrap {
    position: relative;
    padding: 0 $padlr_normal 20rpx;
  }

  .rebate-header {
    position: relative;
    padding: 36rpx 0;
    min-height: 174rpx;
    &::before {
      content: '';
      position: absolute;
      left: 0;
      top: 0;
      width: 100%;
      height: 23.5vh;
      background: $btn-bg;
    }
    .rebate-calc-row {
      position: relative;
      display: flex;
      & + .rebate-calc-row {
        margin-top: 20rpx;
      }
    }
    .rebate-calc-col {
      position: relative;
      flex: 1;
      width: 100%;
      color: #fff;
      text-align: center;
    }
    .desc {
      margin-top: 10rpx;
      color: rgba(#fff, 0.7);
    }
  }

  .order-list {
    margin-top: 24rpx;
    .order-item {
      border-radius: 16rpx;
      background: $block-bg-white;
      box-shadow: 0 0 32rpx 0 rgba(#000, 0.06);
      &:not(:first-child) {
        margin-top: 24rpx;
      }
    }
    .order-item-title {
      display: flex;
      padding: 26rpx 24rpx;
      position: relative;
      color: #606266;
      @include border('bottom', px(1), #f4f4f4);
      .title-inner {
        display: flex;
        min-width: 0;
        flex: 1;
        color: #606266;
        .status-name {
          margin-left: auto;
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

  .bill-pannel--detailclose {
    height: 396rpx;
    overflow: hidden;
  }
  .bill-pannel-unfoldbtn {
    display: flex;
    justify-content: center;
    position: absolute;
    left: 0;
    bottom: 0;
    width: 100%;
    padding: 46rpx 0 28rpx;
    background: linear-gradient(180deg, rgba(#fff, 0) 0%, rgba(#fff, 0.41) 24%, rgba(#fff, 0.85) 29%, #fff 50%);
    z-index: 2;
    .unfold-text {
      font-size: 24rpx;
      color: $gray-300;
      text-align: center;
    }
    .unfold-arrow {
      position: relative;
      text-align: center;
      @include arrow('bottom', #dedede, 16rpx, 16rpx);
      margin-left: 8rpx;
      margin-top: 4rpx;
    }
  }
  .icon--copy {
    width: 18rpx;
    display: inline-block;
    height: 18rpx;
    background: transparent url(https://i1.mallcoo.cn/sp_mall/66r3fcf6-1460-4059-8bca-41b38ffc6376.png) no-repeat;
    background-size: 18rpx 18rpx;
  }
  .icon--copy-w {
    width: 18rpx;
    display: inline-block;
    height: 18rpx;
    background: transparent url(https://i1.mallcoo.cn/sp_mall/6fr4fe55-b780-4199-b43c-533ed1a83fd2.png) no-repeat;
    background-size: 18rpx 18rpx;
  }
</style>
