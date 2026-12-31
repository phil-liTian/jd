<template>
  <view>
    <mc-head title="提现" :backgroundValue="backgroundValue"></mc-head>
    <view class="page-body">
      <view class="rebate-header-wrap" :style="wrapStyle">
        <view class="rebate-header">
          <view class="rebate-select-btn" @click="gotoRecordPage"> 提现记录 </view>
          <view class="rebate-calc-row">
            <view class="rebate-calc-col">
              <view class="tit">可提现金额(元)</view>
              <view class="desc font28">{{ withdrawData.CanWithdrawAmount ? withdrawData.CanWithdrawAmount : '--' }}</view>
            </view>
          </view>
          <view class="rebate-calc-row">
            <view class="rebate-calc-col">
              <view class="tit font10">未解冻金额(元)</view>
              <view class="desc font18">{{ withdrawData.FrozenAmount ? withdrawData.FrozenAmount : '--' }}</view>
            </view>
            <view class="rebate-calc-col">
              <view class="tit font10">已提现金额(元)</view>
              <view class="desc font18">
                {{ withdrawData.AlreadyWithDrawAmount ? withdrawData.AlreadyWithDrawAmount : '' }}
              </view>
            </view>
          </view>
        </view>
      </view>

      <view class="order-wrap">
        <view class="dropdown-select">
          <view class="dropdown-select-item" @click="handleShowDialog" data-type="1">
            <text>{{ businessDescription }}</text>
            <text v-if="businessDescription" class="select-icon"></text>
          </view>
          <view class="dropdown-select-item" @click="handleShowDialog" data-type="2">
            <text>{{ statusDescription }}</text>
            <text v-if="statusDescription" class="select-icon"></text>
          </view>
        </view>

        <view class="order-list">
          <view v-for="(item, index) in list" :key="index" class="order-item" @click="handleToggleItem" :data-index="index">
            <view class="order-item-title">
              <view :class="'check-box ' + (item.Selected ? 'active' : '')" v-if="item.TransferOrderState == 2">
                <text class="uiconfont uicon-duihao"></text>
              </view>
              <view class="title-inner">
                <view class="date">{{ item.CreateTime }}</view>
                <text class="status-name">{{ item.TransferOrderStateDesciption }}</text>
              </view>
            </view>
            <view class="order-item-details">
              <view class="detail">
                <view class="type-name">
                  {{ item.TransferBusinessDescription }}
                </view>
                <view class="type-desc">
                  {{ item.BusinessNodeDescription }}
                </view>
              </view>
              <view class="amount font-bold fc_default font16">
                {{ item.Amount }}
              </view>
            </view>
          </view>
        </view>

        <view class="more-loading">
          {{ noData ? '暂无数据' : isOver ? '以上为全部' : loading ? '加载中...' : '' }}
        </view>
      </view>

      <view class="withdraw-submit" v-if="statusKey == 2">
        <view class="check-box-wrap">
          <view class="check-box-btn" @click="handleToggleSelectAllItem"></view>
          <view :class="'check-box ' + (selectedAll ? 'active' : '')">
            <text class="uiconfont uicon-duihao"></text>
          </view>
          全选
        </view>
        <view class="submit-info">
          <text class="num">{{ totalNum }}笔</text>合计：<text class="fc_default">{{ totalAmount }}</text
          >元
          <button @click="gotoConfirmPage" :class="'withdraw-submitbtn ' + (isDisabled ? 'withdraw-submitbtn--disabled' : '')"> 提现 </button>
        </view>
      </view>

      <view class="mask dis_block" v-if="showDialog" @touchmove.stop.prevent="preventTouchMove" disabled="true"></view>
      <view :class="'withdraw-picker-dialog ' + (showDialog ? 'in' : '')" @touchmove.stop.prevent="preventTouchMove" disabled="true">
        <view class="picker-dialog">
          <view class="picker-dialog__header">
            <text class="picker-dialog__title">{{ dialogTitle }}</text>
          </view>
          <view class="picker-dialog__body">
            <view class="withdraw-filter-list">
              <view
                v-for="(item, index) in filterList"
                :key="index"
                :class="'withdraw-filter-item ' + ((dialogType == 1 ? item.BusinessKey == businessKey : item.StatusKey == statusKey) ? 'active' : '')"
                :data-key="dialogType == 1 ? item.BusinessKey : item.StatusKey"
                @click="handleClickFilterItem"
              >
                {{ dialogType == 1 ? item.BusinessDescription : item.StatusDescription }}
              </view>
            </view>
          </view>
          <view class="bill-bottom-btns">
            <button class="bill-bottom-btn bill-bottom-btn--default font14" @click="handleHideDialog"> 取消 </button>
          </view>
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
        dialogTitle: '',
        dialogType: '',
        businessDescription: '',
        statusDescription: '',
        businessKey: 0,
        statusKey: 1,
        totalNum: 0,
        totalAmount: '0.00',
        showDialog: false,
        selectedAll: false,
        isDisabled: true,
        withdrawData: {
          CanWithdrawAmount: '0.0',
          AlreadyWithDrawAmount: '0.0',
          FrozenAmount: '0.0',
        },
        orderBusiness: [],
        orderStatus: [],
        filterList: [],
        loading: true,
        noData: false,
        isOver: false,
        list: [],
        transferOrderIds: [],
        PageIndex: 1,
        pageSize: 10,
        backgroundValue: 'rgba(255, 255, 255, 0)',
      }
    },
    computed: {
      ...mapGetters(['mid']),
    },
    onLoad() {
      const { businesskey, statuskey } = this.$Route.query
      this.businessKey = businesskey || 0
      this.statusKey = statuskey || 2
    },
    onShow() {
      this.resetSelectData()
      this.getBaseSetting()
      if (this.statusKey == 2) {
        this.getList()
      } else {
        this.getPagingList()
      }
    },
    onReachBottom: function () {
      if (this.loading || this.isOver || this.statusKey == 2) return
      this.getPagingList(false)
    },
    methods: {
      gotoRecordPage() {
        this.$common.goRoutePage({
          url: '/v/capital/withdraw/list',
        })
      },

      async gotoConfirmPage() {
        if (this.isDisabled) return
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_TRANSFER}/api/Withdrawal/CreateTempWithdrawal`,
          data: {
            Mallid: this.mid,
            TransferOrderIds: this.transferOrderIds,
          },
        })
        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            this.$common.goRoutePage({
              url: '/v/capital/withdraw/confirm',
              query: {
                id: res.d.TempWithDrawalId,
              },
            })
          }
        }
      },

      async getBaseSetting() {
        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_TRANSFER}/api/transferOrder/GetCurrentAccount`,
          data: {
            Mallid: this.mid,
          },
        })

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            const businessDescription = res.d.OrderBusiness.find((item) => item.BusinessKey == this.businessKey).BusinessDescription
            const statusDescription = res.d.OrderStatus.find((item) => item.StatusKey == this.statusKey).StatusDescription

            this.withdrawData = {
              AlreadyWithDrawAmount: this.$common.priceToYuan(res.d.AlreadyWithDrawAmount),
              CanWithdrawAmount: this.$common.priceToYuan(res.d.CanWithdrawAmount),
              FrozenAmount: this.$common.priceToYuan(res.d.FrozenAmount),
            }
            this.orderBusiness = res.d.OrderBusiness
            this.orderStatus = res.d.OrderStatus
            this.businessDescription = businessDescription || ''
            this.statusDescription = statusDescription || ''
          }
        }
      },

      async getPagingList(first = true) {
        uni.showLoading({
          title: '加载中',
          mask: true,
        })

        if (first) {
          this.pageIndex = 1
          this.noData = false
          this.isOver = false
          this.list = []
        }

        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_TRANSFER}/api/transferOrder/GetTransferOrders`,
          data: {
            Mallid: this.mid,
            TransferOrderState: this.statusKey,
            SystemTransferBusiness: this.businessKey,
            PageIndex: this.pageIndex,
            PageSize: this.pageSize,
          },
        })

        uni.hideLoading()

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            const result = res.d.Data

            result.forEach((item) => {
              item.Amount = this.$common.priceToYuan(item.Amount)
              item.Selected = false
              item.CreateTime = this.$common.dateFormat(`${item.CreateTime}`, 'yyyy-MM-dd HH:mm')
            })

            this.list = this.list.concat(result)

            if (result.length < this.pageSize) {
              if (this.pageIndex === 1 && result.length === 0) {
                this.noData = true
              }

              this.isOver = true
            } else {
              this.pageIndex++
            }

            this.loading = false
          } else {
            if (first) {
              this.noData = true
            }
            this.isOver = true
            this.loading = false
          }
        }
      },

      async getList() {
        this.noData = false
        this.isOver = false
        this.list = []

        const res = await this.$axios({
          url: `${process.env.VUE_APP_API_TRANSFER}/api/transferOrder/GetTransferOrders`,
          data: {
            Mallid: this.mid,
            TransferOrderState: this.statusKey,
            SystemTransferBusiness: this.businessKey,
            PageIndex: 1,
            PageSize: 500,
          },
        })

        if (res.m === 1) {
          if (!this.$common.isNullOrEmpty(res.d)) {
            const result = res.d.Data
            result.forEach((item) => {
              item.Amount = this.$common.priceToYuan(item.Amount)
              item.Selected = false
              item.CreateTime = this.$common.dateFormat(`${item.CreateTime}`, 'yyyy-MM-dd HH:mm')
            })

            this.list = result

            if (!result.length) {
              this.noData = true
              this.isOver = true
            } else {
              this.noData = false
              this.isOver = true
            }
          } else {
            this.noData = true
            this.isOver = true
          }
        }
      },

      handleHideDialog() {
        this.showDialog = false
      },

      resetSelectData() {
        this.totalNum = 0
        this.totalAmount = '0.00'
        this.isDisabled = true
        this.selectedAll = false
        this.transferOrderIds = []
      },

      handleClickFilterItem(e) {
        const key = e.currentTarget.dataset.key

        if (this.dialogType == 1) {
          this.businessKey = key
          this.businessDescription = this.orderBusiness.find((item) => item.BusinessKey == key).BusinessDescription
        } else {
          this.statusKey = key
          this.statusDescription = this.orderStatus.find((item) => item.StatusKey == key).StatusDescription
        }

        this.showDialog = false
        this.resetSelectData()

        if (this.statusKey == 2) {
          this.getList()
        } else {
          this.getPagingList()
        }
      },

      handleShowDialog(e) {
        const type = e.currentTarget.dataset.type
        this.filterList = JSON.parse(JSON.stringify(+type === 1 ? this.orderBusiness : this.orderStatus))
        this.dialogTitle = +type === 1 ? '按场景筛选' : '按提现状态筛选'
        this.dialogType = type
        this.showDialog = true
      },

      handleToggleItem(e) {
        const { index } = e.currentTarget.dataset
        this.list[index].Selected = !this.list[index].Selected
        this.selectedAll = this.list.every((item) => item.Selected)
        this.getResult()
      },

      handleToggleSelectAllItem() {
        if (!this.list.length) return
        this.selectedAll = !this.selectedAll
        this.list.forEach((item) => (item.Selected = this.selectedAll))
        this.getResult()
      },

      getResult() {
        const filterData = this.list.filter((item) => item.Selected)
        const amount = filterData.reduce((total, item) => total + this.$common.signFigures(item.Amount * 100), 0)

        this.transferOrderIds = filterData.map((item) => item.ID)
        this.totalNum = filterData.length
        this.totalAmount = this.$common.priceToYuan(amount)
        this.isDisabled = !filterData.length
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

  /deep/ .custom-header {
    background: $btn-bg;
    &__title {
      color: $white !important;
    }
  }

  .bill-bottom-btns {
    display: flex;
    align-items: center;
    padding: 16rpx $padlr_normal;
    background: $page-bg;
    padding-bottom: calc(16rpx + var(--safe-bottom)) !important;
    gap: 14rpx;
    .bill-bottom-btn {
      flex: 1;
    }
  }

  .bill-bottom-btn {
    width: 100%;
    height: 80rpx;
    display: flex;
    align-items: center;
    justify-content: center;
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

  .font28 {
    font-size: 56rpx !important;
  }

  .rebate-header-wrap {
    position: relative;
    &::before {
      content: '';
      position: absolute;
      bottom: -44rpx;
      left: 0;
      right: 0;
      top: 0;
      background: $btn-bg;
    }
    .rebate-header {
      position: relative;
      padding: 36rpx 0 24rpx;
      .rebate-select-btn {
        position: absolute;
        top: 14rpx;
        right: $padlr_normal;
        padding: 6rpx 20rpx;
        border-radius: 36rpx;
        background: rgba(#fff, 0.2);
        font-size: 28rpx;
        color: #fff;
        z-index: 2;
      }
      .rebate-calc-row {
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
        .tit {
          color: rgba(#fff, 0.7);
        }
        & + .rebate-calc-col {
          @include border('left', 1px, rgba(#fff, 0.5));
        }
      }
      .desc {
        margin-top: 10rpx;
        font-weight: bold;
      }
    }
  }

  .order-wrap {
    position: relative;
    padding: 0 $padlr_normal calc(100rpx + var(--safe-bottom));
    @at-root .dropdown-select {
      display: flex;
      border-radius: 16rpx;
      background: #fff;
      box-shadow: 0 0 32rpx 0 rgba(#000, 0.06);
      .dropdown-select-item {
        flex: 1;
        display: flex;
        align-items: center;
        justify-content: center;
        padding: 34rpx 10rpx 38rpx;
        min-height: 104rpx;
        font-size: 24rpx;
        color: #606266;
        .select-icon {
          width: 0;
          height: 0;
          border: 8rpx solid;
          border-color: #c0c4cc transparent transparent;
          margin-left: 8rpx;
          margin-top: 8rpx;
        }
      }
    }

    @at-root .order-list {
      margin-top: 24rpx;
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
          line-height: 28rpx;
          border: 1px solid $theme-color;
          margin-right: 10rpx;
          .uiconfont {
            display: none;
            font-size: 24rpx;
          }
          &.active {
            background-color: $theme-color;
            .uiconfont {
              display: inline-block;
              font-size: 16rpx;
              color: #fff;
            }
          }
        }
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

    @at-root .more-loading {
      padding: 40rpx 0;
      text-align: center;
      font-size: 24rpx;
      color: #888;
    }
  }

  .withdraw-submit {
    display: flex;
    align-items: center;
    position: fixed;
    bottom: 0;
    left: 0;
    z-index: 99;
    width: 100%;
    background: #fff;
    padding: 16rpx $padlr_normal;
    color: #606266;
    box-shadow: 0 0 32rpx 0 rgba(#000, 0.06);
    padding-bottom: calc(16rpx + var(--safe-bottom)) !important;
    .check-box-wrap {
      display: flex;
      align-items: center;
      position: relative;
      .check-box-btn {
        position: absolute;
        top: 50%;
        left: -10rpx;
        right: -10rpx;
        height: 64rpx;
        transform: translateY(-50%);
      }
    }
    .check-box {
      display: flex;
      align-items: center;
      justify-content: center;
      border-radius: 50%;
      width: 28rpx;
      height: 28rpx;
      line-height: 28rpx;
      border: 1px solid $theme-color;
      margin-right: 10rpx;
      margin-left: 24rpx;
      .uiconfont {
        display: none;
        font-size: 28rpx;
      }
      &.active {
        background-color: $theme-color;
        .uiconfont {
          display: inline-block;
          font-size: 16rpx;
          color: #fff;
        }
      }
    }
    .submit-info {
      margin-left: auto;
      display: flex;
      align-items: center;
      .num {
        margin: 8rpx;
      }
    }
    .withdraw-submitbtn {
      min-width: 180rpx;
      height: 70rpx;
      margin-left: 10rpx;
      line-height: 70rpx;
      color: #fff;
      border-radius: 44rpx;
      background: $btn-bg;
      text-align: center;
      &--disabled {
        background: #ddd;
      }
    }
  }

  .withdraw-picker-dialog {
    position: fixed;
    bottom: 0;
    left: 0;
    width: 100%;
    z-index: 100;
    background: $white;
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
        font-size: 28rpx;
      }
      &__body {
        max-height: 50vh;
        -webkit-overflow-scrolling: touch;
      }
    }
    .withdraw-filter-list {
      padding: 0 $padlr_normal;
      .withdraw-filter-item {
        display: inline-block;
        width: 32.5%;
        height: 80rpx;
        line-height: 80rpx;
        border-radius: 8rpx;
        margin-bottom: 36rpx;
        background: #ebeef5;
        text-align: center;
        font-size: 28rpx;
        color: #606266;
        &:not(:nth-child(3n + 3)) {
          margin-right: 1.25%;
        }
        &.active {
          color: #fff;
          background: $btn-bg;
        }
      }
    }
  }
</style>
