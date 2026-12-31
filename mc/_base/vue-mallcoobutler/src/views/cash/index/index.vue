<template>
  <div v-if="balanceData">
    <div class="cash-m-banner">
      <div class="m-banner-shopinfo">
        <div class="logo">
          <img :src="shopInfo.Logo" alt="" />
        </div>
        <div class="shop-name" v-text="shopInfo.ShopName"></div>
        <div class="icon icon-user2"></div>
        <div class="shop-user">{{ userInfor.Name }}</div>
      </div>

      <div class="cash-info">
        <div class="total-name">各账户合计余额</div>
        <div class="total-amount" v-if="isAmount(balanceData.TotalBalance)">
          <span class="unit">¥</span>
          <span>{{ toHaveComma(balanceData.TotalBalance) }}</span>
        </div>
        <div class="cash-recent-row">
          <div class="cash-recent-col">
            <div class="recent-total-name">本月收入</div>
            <div class="recent-total-amount" v-if="isAmount(balanceData.MonthBalance.ReceiptAmount)">
              <span class="unit">¥</span>
              <span>{{ toHaveComma(balanceData.MonthBalance.ReceiptAmount) }}</span>
            </div>
          </div>
          <div class="cash-recent-col">
            <div class="recent-total-name">本月支出</div>
            <div class="recent-total-amount" v-if="isAmount(balanceData.MonthBalance.ExpenseAmount)">
              <span class="unit">¥</span>
              <span>{{ toHaveComma(balanceData.MonthBalance.ExpenseAmount) }}</span>
            </div>
          </div>
        </div>
      </div>
    </div>
    <div class="cash-card-wrap">
      <div v-if="balanceData.ChannelBalance && balanceData.ChannelBalance.length" class="cash-card-list">
        <div class="cash-card-item" v-for="(item, index) in balanceData.ChannelBalance" :key="index">
          <div class="card-title">
            <div class="card-logo">
              <img :src="toChannelIcon(item.Channel)" alt="" />
            </div>
            <div class="card-name">{{ toChannelName(item.Channel) }}账户</div>
          </div>
          <template v-if="item.Channel == 47">
            <template v-if="item.CanGetReceivedAmount">
              <div class="card-info" @click.stop="gotoPage(`/m/butler/cash/accountDetail?cid=${item.Channel}`)">
                <div class="card-info-inner">
                  <div class="card-amount-name">累计到账金额</div>
                  <div class="card-amount">
                    <span class="unit">¥</span>
                    <span>{{ toHaveComma(item.ReceivedAmount) }}</span>
                  </div>
                </div>
                <div class="arrow-r"></div>
              </div>
            </template>
            <div class="card-info">
              <div class="card-amount-remark">{{ item.Remark }}</div>
            </div>
          </template>
          <template v-else>
            <template v-if="item.CanGetAmount">
              <div class="card-info" @click.stop="gotoPage(`/m/butler/cash/record?cid=${item.Channel}`)">
                <div class="card-info-inner">
                  <div class="card-amount-name">可提现余额</div>
                  <div class="card-amount">
                    <span class="unit">¥</span>
                    <span>{{ toHaveComma(item.CanWithdrawAmount) }}</span>
                  </div>
                </div>
                <div class="arrow-r"></div>
              </div>
            </template>
            <div class="card-info" v-else>
              <div class="card-amount-remark">{{ item.Remark }}</div>
            </div>
            <div class="bottomBtnbox">
              <div v-if="item.CanGetFundDetail" :class="{ oneBtn: !item.CanWithdrawal }" class="graybtn" @click.stop="gotoPage(`/m/butler/cash/cashDetail?cid=${item.Channel}`)">获取资金明细</div>
              <div v-if="item.CanWithdrawal" :class="{ oneBtn: !item.CanGetFundDetail }" class="bluebtn" @click.stop="gotoPage(`/m/butler/cash/withdrawal?cid=${item.Channel}`)">提现</div>
            </div>
          </template>
        </div>
      </div>
    </div>
  </div>
</template>

<script lang="ts">
import { showToast } from '@nutui/nutui'
import mixin from '../utils/mixin'

export default {
  mixins: [mixin],
  data() {
    return {
      shopInfo: {},
      userInfor: {},
      balanceData: null,
      MonthBalanceData: {},
    }
  },
  created() {
    this.getShopInfo()
    this.getUserInfo()
    this.queryShopApplyAccounts()
  },
  methods: {
    async getShopInfo() {
      let res = await getShopInfo()
      if (res.m == 1) {
        if (!isNullOrEmpty(res.d)) {
          res.d.Logo = !isNullOrEmpty(res.d.Logo) ? formatImgUrl(res.d.Logo, 48, 48, 1, 100) : 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
          this.shopInfo = res.d
        }
      }
    },
    async getUserInfo() {
      let res = await getUserInfo()
      if (res.m == 1) {
        if (!isNullOrEmpty(res.d)) {
          this.userInfor = res.d
        }
      }
    },
    async getBalanceDetail(channel, i) {
      const res = await fundBalanceQuery({
        Channel: channel,
      })
      if (res.Code == 1) {
        const result = res.Data
        if (!isNullOrEmpty(res.Data) && !isNullOrEmpty(result.ChannelBalance)) {
          if (i == 0) {
            try {
              let res2 = await getShopFundReceiptExpense({
                Channel: 0,
              })
              if (res2.Code == 1) {
                if (!isNullOrEmpty(res2.Data) && !inNullOrEmpty(res2.Data.MonthReceiptExpense)) {
                  result.MonthBalance = res2.Data.MonthReceiptExpense
                }
              }
              return result
            } catch (e) {
              return result
            }
          }
          return result
        } else {
          return null
        }
      } else {
        return null
      }
    },
    async queryShopApplyAccounts() {
      let res = await queryShopApplyAccounts()
      if (res.Code == 1) {
        if (!isNullOrEmpty(res.Data)) {
          const result = res.Data

          //累加已进件商户资金数据
          if (result.ApplyAccounts.length) {
            let arr = result.ApplyAccounts.filter(item => item.IsExistApplySuccess).map(item => item.Channel)

            if (arr.length) {
              let resultObj = {
                ChannelBalance: [],
                MonthBalance: {
                  ReceiptAmount: 0,
                  ExpenseAmount: 0,
                  ReceiptCount: 0,
                  ExpenseCount: 0,
                },
                TotalBalance: 0,
              }

              for (let i = 0; i < arr.length; i++) {
                try {
                  let result = await this.getBalanceDetail(arr[i], i)
                  if (result != null) {
                    resultObj.ChannelBalance = resultObj.ChannelBalance.concat(result.ChannelBalance)

                    if (result.MonthBalance.ReceiptCount) {
                      resultObj.MonthBalance.ReceiptCount += result.MonthBalance.ReceiptCount
                    }

                    if (result.MonthBalance.ExpenseCount) {
                      resultObj.MonthBalance.ExpenseCount += result.MonthBalance.ExpenseCount
                    }

                    if (result.MonthBalance.ReceiptAmount) {
                      resultObj.MonthBalance.ReceiptAmount += result.MonthBalance.ReceiptAmount
                    }

                    if (result.MonthBalance.ExpenseAmount) {
                      resultObj.MonthBalance.ExpenseAmount += result.MonthBalance.ExpenseAmount
                    }

                    resultObj.TotalBalance += result.TotalBalance
                  }
                } catch (e) {}
              }

              if (resultObj.ChannelBalance.length) {
                this.balanceData = resultObj
              }
            } else {
              showToast.text('当前商户支付业务未激活，请完成任意支付渠道进件后重试')
            }
          }
        }
      }
    },
    gotoPage(url) {
      openNewPage(url)
    }
  },
}
</script>

<style lang="scss" scoped>
.cash-m-banner {
  position: relative;
  padding: 10px 10px 0;
  &::after {
    content: '';
    position: absolute;
    left: 0;
    top: 0;
    width: 100%;
    height: 170px;
    background: $btn-bg;
    border-radius: 0 0 100% 100%/40%;
  }
  .m-banner-shopinfo {
    position: relative;
    display: flex;
    align-items: center;
    z-index: 2;
    .logo {
      width: 24px;
      height: 24px;
      border-radius: 4px;
      margin-right: 6px;
      overflow: hidden;
      img {
        width: 100%;
        height: 100%;
      }
    }
    .shop-name {
      font-size: 14px;
      color: #fff;
      font-weight: bold;
      flex: 1;
      min-width: 0;
      @include ellipsis(1);
    }
    .shop-user {
      font-size: 14px;
      color: #fff;
    }
    .icon {
      color: #fff;
      font-size: 14px;
    }
  }

  .cash-info {
    position: relative;
    min-height: 150px;
    z-index: 2;
    margin-top: 12px;
    padding: 20px 0 12px;
    background: #ffffff;
    border-radius: 4px;
    text-align: center;
    .total-name {
      font-size: 12px;
      color: #999;
      font-weight: bold;
    }
    .total-amount {
      font-size: 30px;
      font-weight: bold;
      margin-top: 8px;
      word-break: break-all;
      .unit {
        font-size: 14px;
        vertical-align: middle;
        margin-right: 6px;
      }
    }
  }

  .cash-recent-row {
    display: flex;
    margin-top: 20px;
    .cash-recent-col {
      flex: 1;
      .recent-total-name {
        font-size: 10px;
        color: #999;
        font-weight: bold;
      }
      .recent-total-amount {
        font-size: 18px;
        color: #666;
        margin-top: 6px;
        .unit {
          font-size: 12px;
          margin-right: 3px;
        }
      }
      & + .cash-recent-col {
        border-left: 1px solid rgba(#000, 0.1);
      }
    }
  }
}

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
        color: #444;
        font-weight: bold;
        margin-top: 6px;
        word-break: break-all;
        .unit {
          font-size: 14px;
          vertical-align: middle;
          margin-right: 6px;
        }
      }
      .card-amount-remark {
        font-size: 12px;
        color: #666;
      }
    }
    .bottomBtnbox {
      display: flex;
      // bottom: 10px;
      justify-content: space-between;
      padding: 12px 16px;
      .graybtn {
        // left: 16px;
        background: #f3f3f3;
        height: 40px;
        // width: 180px;
        flex: 1;
        min-width: 0;
        border-radius: 40px;
        justify-content: center;
        font-size: 14px;
        color: #303133;
        line-height: 40px;
        display: flex;
        margin-right: 10px;
      }
      .bluebtn {
        // left: 16px;
        background: $btn-bg;
        height: 40px;
        // width: 180px;
        flex: 1;
        min-width: 0;
        border-radius: 40px;
        justify-content: center;
        font-size: 14px;
        color: #fff;
        line-height: 40px;
        display: flex;
      }
      .oneBtn {
        // width: 100%;
        flex: 1;
        min-width: 0;
        background: $btn-bg;
        color: #fff;
      }
    }
    .withdrawal-btn {
      width: 100%;
      height: 40px;
      background: $btn-bg;
      font-size: 14px;
      color: #fff;
      font-weight: bold;
      display: flex;
      align-items: center;
      justify-content: center;
    }
  }
}
</style>
