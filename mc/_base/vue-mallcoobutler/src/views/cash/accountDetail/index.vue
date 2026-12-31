<template>
  <div>
    <div class="cash-card-wrap">
      <div class="cash-card-list">
        <div class="cash-card-item">
          <div class="card-title">
            <div class="card-logo">
              <img :src="toChannelIcon(cid)" alt="" />
            </div>
            <div class="card-name">{{ toChannelName(cid) }}账户</div>
          </div>
          <div class="cash-classify-title">
            <div class="name">商户收入统计</div>
            <div class="content" @click="toggleType">
              <span class="icon icon-switch"></span>
              <span :class="{ fc_default: type === 1 }">累计</span>
              /
              <span :class="{ fc_default: type === 2 }">本月</span>
            </div>
          </div>
          <div class="cash-classify-list">
            <div class="cash-classify-item">
              <div class="name">应收金额</div>
              <div class="content">
                <div class="amount">
                  <template v-if="isAmount(balanceDetail.ReceivableAmount)">
                    <span class="unit">¥</span>
                    <span>{{ toHaveComma(balanceDetail.ReceivableAmount) }}</span>
                  </template>
                </div>
                <div class="explain">账户所有销售收入所得资金</div>
              </div>
            </div>
            <div class="cash-classify-item">
              <div class="name">当前冻结金额</div>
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
              <div class="name">手续费支出</div>
              <div class="content">
                <div class="amount">
                  <template v-if="isAmount(balanceDetail.ChargeFeeExpense)">
                    <span class="unit">¥</span>
                    <span>-{{ toHaveComma(balanceDetail.ChargeFeeExpense) }}</span>
                  </template>
                </div>
                <div class="explain">交易过程中微信收取的手续费支出</div>
              </div>
            </div>
          </div>
          <div class="card-info-two">
            <div class="card-info-inner">
              <div class="card-amount-name">实收金额</div>
              <div class="card-amount">
                <div class="amount">
                  <span class="unit">¥</span>
                  <span>{{ toHaveComma(balanceDetail.ActualCollectedAmount) }}</span>
                </div>
                <div class="explain">已收款至商户微信收款账号的资金</div>
              </div>
            </div>
          </div>
        </div>
      </div>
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
      cid: '',
      type: 1,
    }
  },
  created() {
    this.cid = this.$route.query.cid
    this.getBalanceDetail()
  },
  methods: {
    toggleType() {
      if (this.type === 1) {
        this.type = 2
      } else {
        this.type = 1
      }
      this.getBalanceDetail()
    },
    async getBalanceDetail() {
      let res = await getBalanceAccountDetail({ Channel: this.cid, Type: this.type })
      if (res.Code == 1) {
        let result = res.Data
        if (result != null) {
          result.ReceivableAmount = toDecimal2(priceToYuan(result.ReceivableAmount))
          result.FreezeAmount = toDecimal2(priceToYuan(result.FreezeAmount))
          result.ChargeFeeExpense = toDecimal2(priceToYuan(result.ChargeFeeExpense))
          result.ActualCollectedAmount = toDecimal2(priceToYuan(result.ActualCollectedAmount))

          this.balanceDetail = result
        }
      }
    },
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
          .amount {
            font-size: 26px;
            font-weight: bold;
            min-height: 30px;
            word-break: break-all;
          }
          .unit {
            font-size: 14px;
            vertical-align: middle;
            margin-right: 6px;
          }
          .explain {
            font-size: 10px;
            color: #999;
            @include ellipsis(1);
            margin-top: 2px;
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
    }
  }
}

.cash-classify-title {
  display: flex;
  padding: 10px 15px;
  .name {
    flex: 1;
    min-width: 0;
    font-size: 14px;
    font-weight: bold;
    color: #666;
  }
  .content {
    font-size: 12px;
    .icon-switch {
      color: $theme-color;
      vertical-align: middle;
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
      align-self: flex-start;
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
</style>
