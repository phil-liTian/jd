<template>
  <div>
    <div class="cash-card-wrap">
      <div class="cash-card-list">
        <div class="cash-card-item">
          <div class="card-title">
            <div class="card-logo">
              <img :src="toChannelIcon(balanceDetail.Channel)" alt="" />
            </div>
            <div class="card-name">{{ toChannelName(balanceDetail.Channel) }}账户</div>
          </div>
          <div class="cash-classify-list">
            <div class="cash-classify-item">
              <div class="name">账户余额</div>
              <div class="content">
                <div class="amount">
                  <template v-if="isAmount(balanceDetail.AccountBalance)">
                    <span class="unit">¥</span>
                    <span>{{ toHaveComma(balanceDetail.AccountBalance) }}</span>
                  </template>
                </div>
                <div class="explain">账户所有销售收入所得资金</div>
              </div>
            </div>
            <div class="cash-classify-item">
              <div class="name">冻结资金</div>
              <div class="content">
                <div class="amount">
                  <template v-if="isAmount(balanceDetail.FreezeAmount)">
                    <span class="unit">¥</span>
                    <span>-{{ toHaveComma(balanceDetail.FreezeAmount) }}</span>
                  </template>
                </div>
                <div class="explain">因交易尚未完成而冻结的资金</div>
              </div>
            </div>
            <div class="cash-classify-item">
              <div class="name">保证金</div>
              <div class="content">
                <div class="amount">
                  <template v-if="isAmount(balanceDetail.DepositAmount)">
                    <span class="unit">¥</span>
                    <span>-{{ toHaveComma(balanceDetail.DepositAmount) }}</span>
                  </template>
                </div>
                <div class="explain">用于保证退款等资金流转所锁定的资金</div>
              </div>
            </div>
          </div>
          <div class="card-info-two">
            <div class="card-info-inner">
              <div class="card-amount-name">可提现余额</div>
              <div class="card-amount">
                <template v-if="isAmount(balanceDetail.CanWithdrawAmount)">
                  <span class="unit">¥</span>
                  <span>{{ toHaveComma(balanceDetail.CanWithdrawAmount) }}</span>
                </template>
              </div>
            </div>
          </div>
          <button @click.stop="gotoPage(`/m/butler/cash/withdrawal?cid=${balanceDetail.Channel}`)" class="withdrawal-btn">提现</button>
        </div>
      </div>
    </div>

    <div class="withdrawal-title">提现记录</div>

    <div class="withdrawal-cell-wrap">
      <div v-if="list.length" class="withdrawal-cell-list">
        <div class="withdrawal-cell-item" v-for="(item, index) in list" :key="index">
          <div class="cell-item-inner" @click.stop="gotoPage(`/m/butler/cash/detail?cid=${balanceDetail.Channel}&rid=${item.RecordId}`)">
            <img class="cash-logo" :src="toChannelIcon(item.BankType)" alt="" />
            <div class="withdrawal-card">
              <div class="withdrawal-card-title">
                <div class="withdrawal-card-name">{{ toChannelName(item.BankType) }}（{{ item.BankCardNo && item.BankCardNo.slice(-4) }}）</div>
                <div class="withdrawal-card-amount">¥{{ toHaveComma(item.Amount) }}</div>
              </div>
              <div class="withdrawal-card-desc">
                <div class="withdrawal-time">{{ item.Date }}</div>
                <div v-if="item.State === 1" class="withdrawal-status withdrawal-status-s0">处理中</div>
                <div v-if="item.State === 2" class="withdrawal-status withdrawal-status-s1">提现成功</div>
                <div v-if="item.State === 3 || item.State === 4 || item.State === 5" class="withdrawal-status withdrawal-status-s2">提现失败</div>
              </div>
            </div>
            <div class="arrow-r"></div>
          </div>
        </div>
      </div>

      <div class="loading-text" v-if="hasMore">加载中...</div>
      <div class="no-data-text" v-if="noData">暂无数据</div>
      <div class="no-more-text" v-if="isOver">—— 以上为全部 ——</div>
    </div>
  </div>
</template>

<script>
import { showToast } from '@nutui/nutui'
import mixin from '../utils/mixin'

export default {
  mixins: [mixin],
  data() {
    return {
      balanceDetail: {},
      list: [],
      searchData: {
        PageIndex: 1,
        PageSize: 10,
      },
      isLoading: true,
      hasMore: true,
      noData: false,
      isOver: false,
      rid: '',
      cid: '',
    }
  },
  created() {
    this.getBalanceDetail()
    this.getRecordList()
  },
  destroyed() {
    window.removeEventListener('scroll', this.onReachBottom)
  },
  mounted() {
    window.addEventListener('scroll', this.onReachBottom, false)
  },
  methods: {
    async getBalanceDetail() {
      let res = await fundBalanceQuery({ Channel: this.$route.query.cid })
      if (res.Code == 1) {
        let result = res.Data
        if (!isNullOrEmpty(result.ChannelBalance)) {
          this.balanceDetail = result.ChannelBalance[0]
        }
      }
    },
    async getRecordList() {
      let res = await fundWithDrawRecord({
        Channel: this.$route.query.cid,
        PageIndex: this.searchData.PageIndex,
        PageSize: this.searchData.PageSize,
      })
      if (res.Code == 1) {
        this.isLoading = false
        let result = res.Data
        if (isNullOrEmpty(result.FundWithDrawRecord) && this.searchData.PageIndex == 1) {
          this.hasMore = false
          this.noData = true
          return
        }
        if (!isNullOrEmpty(result.FundWithDrawRecord)) {
          result.FundWithDrawRecord.forEach(item => {
            if (item.Date) {
              item.Date = dateFormat(item.Date, 'yyyy-MM-dd HH:mm')
            }
          })
          this.list = this.list.concat(result.FundWithDrawRecord)
          if (result.FundWithDrawRecord.length < this.searchData.PageSize) {
            this.hasMore = false
            this.isOver = true
          } else {
            this.hasMore = true
            this.searchData.PageIndex++
          }
        } else {
          this.hasMore = false
          this.isOver = true
        }
      } else {
        if (isNullOrEmpty(this.list) && this.searchData.PageIndex == 1) {
          this.noData = true
          this.hasMore = false
        }
      }
    },
    onReachBottom() {
      onReachBottom(() => {
        if (this.hasMore && !this.isLoading) {
          this.isLoading = true
          this.getRecordList()
        }
      })
    },
    gotoPage(url) {
      openNewPage(url)
    }
  },
}
</script>

<style lang="scss" scoped>
.cash-card-wrap {
  padding: 12px 10px;
}
.cash-card-list {
  .cash-card-item {
    background: #fff;
    border-radius: 10px;
    overflow: hidden;
    &:not(:first-child) {
      margin-top: 12px;
    }
    .card-title {
      padding: 14px 17px 0;
      display: flex;
      align-items: center;
      .card-logo {
        height: 30px;
        margin-right: 12px;
        img {
          height: 100%;
          object-fit: contain;
        }
      }
      .card-name {
        flex: 1;
        min-width: 0;
        font-size: 14px;
        font-weight: bold;
        word-break: break-all;
      }
    }
    .card-info-two {
      position: relative;
      padding: 17px 14px 20px;
      &::before {
        content: '';
        position: absolute;
        top: 0;
        left: 14px;
        right: 14px;
        height: 1px;
        background: #c0c4cc;
      }
      .card-amount-name {
        font-size: 12px;
        color: #666;
        font-weight: bold;
      }
      .card-info-inner {
        display: flex;
        align-items: center;
        .card-amount {
          flex: 1;
          text-align: right;
          font-size: 26px;
          font-weight: bold;
          min-height: 30px;
          word-break: break-all;
          .unit {
            font-size: 14px;
            vertical-align: middle;
            margin-right: 6px;
          }
        }
      }
    }
    .card-info {
      display: flex;
      align-items: center;
      padding: 14px 14px 15px;
      .card-info-inner {
        flex: 1;
      }
      .card-amount-name {
        font-size: 12px;
        color: #666;
      }
      .card-amount {
        font-size: 26px;
        font-weight: bold;
        margin-top: 6px;
        .unit {
          font-size: 14px;
        }
      }
    }
    .withdrawal-btn {
      width: 100%;
      height: 40px;
      font-size: 14px;
      color: #fff;
      font-weight: bold;
      background: $btn-bg;
      display: flex;
      justify-content: center;
      align-items: center;
      border: 0;
    }
  }
}

.cash-classify-list {
  padding: 0 15px;
  .cash-classify-item {
    display: flex;
    align-items: center;
    padding: 15px 0;
    .name {
      font-size: 12px;
      color: #666;
      font-weight: bold;
    }
    .content {
      flex: 1;
      min-width: 0;
      text-align: right;
    }
    .amount {
      font-size: 16px;
      font-weight: bold;
      min-height: 18px;
      word-break: break-all;
      .unit {
        font-size: 12px;
        margin-right: 3px;
      }
    }
    .explain {
      font-size: 10px;
      color: #999;
      @include ellipsis(1);
      margin-top: 2px;
    }
  }
}

.withdrawal-title {
  font-size: 16px;
  font-weight: bold;
  padding: 0 12px;
}

.withdrawal-cell-wrap {
  padding: 10px 12px;
}

.withdrawal-cell-list {
  border-radius: 8px;
  overflow: hidden;
  .withdrawal-cell-item {
    padding: 0 14px;
    background: #fff;
    .cell-item-inner {
      position: relative;
      display: flex;
      align-items: center;
      height: 70px;
    }
    &:not(:last-child) {
      .cell-item-inner {
        &::after {
          content: '';
          position: absolute;
          left: 0;
          bottom: 0;
          height: 1px;
          width: 100%;
          background: #dcdfe6;
          transform: scaleY(0.5);
        }
      }
    }
  }
  .cash-logo {
    height: 30px;
    object-fit: contain;
    margin-right: 10px;
  }
  .withdrawal-card {
    flex: 1;
    min-width: 0;
  }
  .withdrawal-card-title {
    display: flex;
    font-size: 14px;
    color: #444;
    .withdrawal-card-amount {
      padding-left: 5px;
      flex: 1;
      min-width: 0;
      text-align: right;
      @include ellipsis(1);
    }
  }
  .withdrawal-card-desc {
    display: flex;
    font-size: 12px;
    margin-top: 5px;
    .withdrawal-time {
      flex: 1;
      @include ellipsis(1);
      color: #999;
    }
    .withdrawal-status {
      &-s0 {
        color: #f5a623;
      }
      &-s1 {
        color: #67c239;
      }
      &-s2 {
        color: #f56c6c;
      }
    }
  }
  .arrow-r {
    margin-left: 5px;
  }
}
</style>
