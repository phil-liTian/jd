<template>
  <div class="cash-content">
    <div class="cash-record-title">
      <div class="logo">
        <img :src="toChannelIcon(balanceDetail.Channel)" alt="" />
      </div>
      <div class="name" v-if="balanceDetail.MchNo">
        {{ toChannelName(balanceDetail.Channel)  }}账户提现
        <span class="cardno">（{{ balanceDetail.MchNo }}）</span>
      </div>
    </div>

    <div class="cash-cell cash-cell-mt10">
      <div class="cash-cell-item">
        <span class="cash-cell-label">提现订单号</span>
        <div class="cash-cell-content">{{ recordDetail.OutOrderNo }}</div>
      </div>
      <div class="cash-cell-item">
        <span class="cash-cell-label">支付渠道提现单号</span>
        <div class="cash-cell-content">{{ recordDetail.WithdrawOrderNo }}</div>
      </div>
    </div>

    <div class="cash-cell cash-cell-mt10">
      <div class="cash-cell-item">
        <span class="cash-cell-label">提现银行</span>
        <div class="cash-cell-content" v-if="recordDetail.FundAccount">{{  toChannelName(recordDetail.FundAccount.BankType) }}</div>
      </div>
      <div class="cash-cell-item">
        <span class="cash-cell-label">提现银行账号</span>
        <div class="cash-cell-content">{{ recordDetail.FundAccount && recordDetail.FundAccount.BankCardNo }}</div>
      </div>
      <div class="cash-cell-item">
        <span class="cash-cell-label">备注/银行附言</span>
        <div class="cash-cell-content">{{ recordDetail.Remark }}</div>
      </div>
    </div>

    <div class="cash-cell cash-cell-mt10">
      <div class="cash-cell-item">
        <span class="cash-cell-label">提现申请时间</span>
        <div class="cash-cell-content">{{ recordDetail.Date }}</div>
      </div>
      <div class="cash-cell-item">
        <span class="cash-cell-label">提现状态</span>
        <div class="cash-cell-content" v-if="recordDetail.State == 1">受理成功</div>
        <div class="cash-cell-content" v-else-if="recordDetail.State == 2">提现成功</div>
        <div class="cash-cell-content" v-else-if="recordDetail.State == 3">提现失败</div>
        <div class="cash-cell-content" v-else-if="recordDetail.State == 4">提现退票</div>
        <div class="cash-cell-content" v-else-if="recordDetail.State == 5">关单</div>
      </div>
      <div class="cash-cell-item" v-if="recordDetail.State == 3">
        <span class="cash-cell-label">失败原因</span>
        <div class="cash-cell-content">{{ recordDetail.FailDescription }}</div>
      </div>
      <div class="cash-cell-item">
        <span class="cash-cell-label">最终状态更新时间</span>
        <div class="cash-cell-content">{{ recordDetail.UpdateTime }}</div>
      </div>
    </div>

    <div class="cash-record-footer">
      <div class="footer-name">提现金额</div>
      <div class="footer-total-amount" v-if="isAmount(recordDetail.WithdrawAmount)">
        <span class="unit">¥</span>
        <span>{{ toHaveComma(recordDetail.WithdrawAmount) }}</span>
      </div>
    </div>
  </div>
</template>

<script>
import { showToast } from '@nutui/nutui'
import mixin from "../utils/mixin"
export default {
  mixins: [mixin],
  data() {
    return {
      recordDetail: {},
      balanceDetail: {}
    }
  },
  mounted() {
    this.getBalanceInfo()
    this.getDetail()
  },
  methods: {
    async getBalanceInfo() {
      let res = await fundBalanceQuery({ Channel: this.$route.query.cid })
      if (res.Code == 1) {
        let result = res.Data
        if (!isNullOrEmpty(result.ChannelBalance)) {
          this.balanceDetail = result.ChannelBalance[0]
        }
      }
    },
    async getDetail() {
      let res = await fundWithDrawRecordDetail({
        Channel: this.$route.query.cid,
        RecordId: this.$route.query.rid
      })
      if (res.Code == 1) {
        let result = res.Data
        if (!isNullOrEmpty(result)) {
          if (result.Date) {
            result.Date = dateFormat(result.Date, "yyyy.MM.dd HH:mm:ss")
          }
          if (result.UpdateTime) {
            result.UpdateTime = dateFormat(result.UpdateTime, "yyyy.MM.dd HH:mm:ss")
          }
          this.recordDetail = result
        }
      }
    }
  }
}
</script>

<style lang="scss" scoped>
.cash-record-title {
  padding: 18px 12px;
  background: #fff;
  display: flex;
  align-items: center;
  .logo {
    height: 30px;
    margin-right: 12px;
    img {
      height: 100%;
      object-fit: contain;
    }
  }
  .name {
    font-size: 14px;
    font-weight: bold;
    flex: 1;
    min-width: 0;
    word-break: break-all;
    .cardno {
      font-size: 12px;
      color: #999;
    }
  }
}
.cash-cell {
  .cash-cell-item {
    padding: 6px 12px;
    min-height: 50px;
    background: #fff;
    display: flex;
    align-items: center;
    font-size: 14px;
    & + .cash-cell-item {
      border-top: 1px solid #f4f4f4;
    }
    .cash-cell-label {
      color: #534e4e;
    }
    .cash-cell-content {
      flex: 1;
      text-align: right;
      word-break: break-all;
      padding-left: 20px;
    }
  }
}
.cash-cell-mt10 {
  margin-top: 10px;
}

.cash-record-footer {
  position: fixed;
  bottom: 0;
  left: 50%;
  width: 100%;
  transform: translateX(-50%);
  padding: 5px 12px;
  background: #fff;
  display: flex;
  align-items: center;
  min-height: 64px;
  box-sizing: border-box;
  z-index: 2;
  .footer-name {
    font-size: 14px;
    color: #534e4e;
  }
  .footer-total-amount {
    flex: 1;
    min-width: 0;
    font-size: 30px;
    font-weight: bold;
    text-align: right;
    padding-left: 15px;
    word-break: break-all;
    .unit {
      font-size: 14px;
      margin-right: 6px;
      vertical-align: middle;
    }
  }
}
.cash-content {
  padding-bottom: 80px;
}
</style>
