<template>
  <div>
    <div class="cash-transfer">
      <div class="cash-item">
        <div class="logo">
          <img :src="toChannelIcon(balanceDetail.Channel)" alt="" />
        </div>
        <div class="name" v-if="balanceDetail.MchNo">
          {{ toChannelName(balanceDetail.Channel) }}账户提现
          <span class="cardno">（{{ balanceDetail.MchNo }}）</span>
        </div>
      </div>
      <div class="cancat-line">
        <span class="icon icon-down-arrow"></span>
        <div class="name">次日到账</div>
      </div>
      <div class="cash-item">
        <div class="logo">
          <img :src="toChannelIcon(balanceDetail.BankType)" alt="" />
        </div>
        <div class="name" v-if="balanceDetail.BankCardNo">
          {{ toChannelName(balanceDetail.BankType) }}
          <span class="cardno">（尾号{{ balanceDetail.BankCardNo.slice(-4) }}）</span>
        </div>
      </div>
    </div>

    <div class="cash-form">
      <div class="title">提现金额</div>
      <div class="amount-input">
        <div class="amount-input-inner">
          <span class="unit">¥</span>
          <input v-if="isFocus" class="input-control" ref="myInput" type="text" v-model="price" placeholder="请输入提现金额" maxlength="14" @blur="inputBlur" @input="inputVal($event)" />
          <div class="input-control" :class="{ placeholder: price.length == 0 }" v-else @click="inputToggleFocus">
            <template v-if="price.length">{{ toHaveComma(price) }}</template>
            <template v-else>请输入提现金额</template>
          </div>
          <button @click="handleWidthDrawalAll">全部提现</button>
        </div>
        <div class="tip error-tip" v-if="showInputError" v-text="errorText"></div>
        <div class="tip" v-else>
          当前可提现余额
          <template v-if="isAmount(balanceDetail.CanWithdrawAmount)">¥ {{ toHaveComma(balanceDetail.CanWithdrawAmount) }}</template>
        </div>
      </div>
      <div class="leave-word">
        <textarea v-model="Remark" name="" id="" placeholder="添加备注/银行附言（20字以内）" maxlength="20"></textarea>
      </div>
      <button :disabled="isDisabled" class="confirm-btn" @click="handleWidthDrawal">确定提现</button>
    </div>

    <div v-if="showMaskLoading" class="loading-mask" @touchmove.stop.prevent></div>
    <div v-if="showMaskLoading" class="loading-dialog" @touchmove.stop.prevent>
      <div class="loading-body">
        <img class="loading-img" :src="loadingImg" alt="" />
        <div class="loading-tip" v-text="loadingText"></div>
      </div>
      <div class="loading-footer">
        <button class="confirm-btn" @click.stop="closeLoadingDialog" v-text="conformText"></button>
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
      price: '',
      Remark: '',
      BusinessNo: '',
      showInputError: false,
      errorText: '',
      showMaskLoading: false,
      loadingText: '',
      loadingImg: '',
      conformText: '确定',
      isFocus: true,
      isSuccess: false,
      timer: null,
    }
  },
  computed: {
    isDisabled() {
      this.price = (this.price + '').replace(/,/gi, '')
      return isNaN(this.price) || this.price == 0 || +this.price > +this.balanceDetail.CanWithdrawAmount
    },
  },
  created() {
    iosInputHandle()
    this.getBalanceDetail()
    this.BusinessNo = this.RandomRange(25, 25)
  },
  mounted() {
    this.$nextTick(() => {
      this.$refs.myInput.focus()
    })
  },
  destroyed() {
    clearInterval(this.timer)
    this.timer = null
  },
  methods: {
    async getBalanceDetail() {
      let res = await fundBalanceQuery({
        Channel: this.$route.query.cid,
      })
      if (res.Code == 1) {
        let result = res.Data
        if (!isNullOrEmpty(result.ChannelBalance)) {
          this.balanceDetail = result.ChannelBalance[0]
        }
      } else {
        showToast.text(res.Message)
      }
    },
    async handleWidthDrawal() {
      if (this.price === '' || isNaN(Number(this.price))) {
        //开启二次验证
        showToast.text('金额输入格式错误')
        return
      }
      this.updateApplyStatus('init', '提现中...')
      let res = await fundWithdraw(
        {
          Channel: this.$route.query.cid,
          WithdrawAmount: Number(this.price),
          Remark: this.Remark,
          BusinessNo: this.BusinessNo,
        },
        () => {
          this.updateApplyStatus('fail', '提现申请失败')
        }
      )
      if (res.Code == 1) {
        this.updateApplyStatus('success', '提现申请成功')
      } else {
        this.updateApplyStatus('fail', '提现申请失败')
      }
    },
    RandomRange(min, max) {
      var returnStr = '',
        range = max ? Math.round(Math.random() * (max - min)) + min : min,
        s = '0123456789abcdefghijklmnopqrstuvwxyzABCDEFJHIJKLMNOPQRSTUVWXYZ',
        arr = s.split('')
      for (var i = 0; i < range; i++) {
        var index = Math.round(Math.random() * (arr.length - 1))
        returnStr += arr[index]
      }
      return returnStr
    },
    inputToggleFocus() {
      this.isFocus = !this.isFocus
      this.$nextTick(() => {
        this.$refs.myInput.focus()
      })
    },
    updateApplyStatus(status, tip) {
      if (status == 'init') {
        this.showMaskLoading = true
        this.loadingText = tip
        this.conformText = '确定'
        this.loadingImg = `${config.pic}/sp_mall/65k4bc59-f437-4c28-bbb0-b75583a1ec55.gif`
      } else if (status == 'success') {
        let t = 2
        this.showMaskLoading = true
        this.isSuccess = true
        this.loadingText = tip
        this.loadingImg = `${config.pic}/sp_mall/64kea56c-7d41-43e8-b354-6150a21862d8.png`
        this.conformText = `确定(${t})`
        this.timer = setInterval(() => {
          t -= 1
          if (t == -1) {
            this.closeLoadingDialog()
            clearInterval(this.timer)
            this.timer = null
          } else {
            this.conformText = `确定(${t})`
          }
        }, 1000)
      } else if (status == 'fail') {
        this.showMaskLoading = true
        this.isSuccess = false
        this.loadingText = tip
        this.conformText = '确定'
        this.loadingImg = `${config.pic}/sp_mall/61k8e681-50bf-4809-bbb6-86bfe25aeea2.png`
      }
    },
    closeLoadingDialog() {
      if (!this.timer) {
        clearInterval(this.timer)
        this.timer = null
      }
      this.showMaskLoading = !this.showMaskLoading
      if (this.isSuccess) {
        openNewPage(`/m/butler/cash/record?cid=${this.$route.query.cid}`)
      }
    },
    handleWidthDrawalAll() {
      if (this.balanceDetail.CanWithdrawAmount) {
        this.showInputError = false
        this.price = toDecimal2(this.balanceDetail.CanWithdrawAmount)
      }
      this.isFocus = false
    },
    isInteger(num) {
      return !isNaN(num) && num % 1 === 0
    },
    inputBlur() {
      var a = this.price
      if (this.price !== '' && !isNaN(Number(a))) {
        var n = a.toString()
        var arr = n.split('.')
        var v = ''
        var decimal = ''
        if (arr.length == 2) {
          v = arr[0]
          decimal = arr[1]
          if (decimal.length == 1) {
            this.price = v + '.' + decimal + '0'
          }
        } else {
          v = parseInt(n)
          this.price = v + '.00'
        }

        this.isFocus = !this.isFocus
      }
      window.scrollTo({ top: 0, left: 0, behavior: 'smooth' })
    },
    getDotLength(s) {
      var i = 0
      s.split('').forEach(item => {
        if (item === '.') {
          i++
        }
      })
      return i
    },
    inputVal(e) {
      var a = this.price

      var n = a.toString()
      var arr = n.split('.')
      var v = ''
      var decimal = ''
      var startPos = this.$refs.myInput.selectionStart
      if (arr.length == 2) {
        v = arr[0]
        decimal = arr[1]
      } else {
        v = n
      }

      this.price = a.replace(/[^\d.]/g, '')
      if (this.getDotLength(n) > 1 && e.data == '.') {
        this.price = a.slice(0, startPos - 1) + a.slice(startPos, a.length)
      }
      if (decimal.length > 1 && !isNaN(e.data)) {
        if (startPos == a.length) {
          this.price = v + '.' + decimal.slice(0, 2)
        } else if (startPos >= a.length - 2) {
          this.price = a.slice(0, startPos - 1) + a.slice(startPos, a.length)
        }
      }

      if (isNaN(Number(this.price))) {
        this.showInputError = true
        this.errorText = '金额输入格式错误'
      } else {
        if (+this.price > +this.balanceDetail.CanWithdrawAmount) {
          this.showInputError = true
          this.errorText = '超过可提现余额'
        } else {
          this.showInputError = false
        }
      }
    },
  },
}
</script>
<style lang="scss" scoped>
.cash-transfer {
  padding: 20px 23px;
  background: #fff;
  .cash-item {
    display: flex;
    align-items: center;
    .logo {
      height: 30px;
      margin-right: 13px;
      img {
        height: 100%;
        object-fit: contain;
      }
    }
    .name {
      flex: 1;
      min-width: 0;
      font-size: 14px;
      font-weight: bold;
      word-break: break-all;
      .cardno {
        font-size: 12px;
        color: #999;
      }
    }
    .edit-btn {
      font-size: 12px;
      color: $theme-color;
      font-weight: bold;
      .icon-edit {
        font-size: 12px;
      }
    }
  }
  .cancat-line {
    display: flex;
    align-items: center;
    margin: 11px 0;
    .icon-down-arrow {
      display: inline-block;
      margin-right: 21px;
      margin-left: 6px;
      font-size: 18px;
      color: #d8d8d8;
    }
    .name {
      font-size: 12px;
      color: #999;
      font-weight: bold;
    }
  }
}

.cash-form {
  padding: 20px 17px 15px;
  background: #fff;
  .title {
    font-size: 16px;
    font-weight: bold;
  }
  .amount-input {
    margin-top: 13px;
    .amount-input-inner {
      padding: 12px 0;
      display: flex;
      align-items: center;
      border-bottom: 1px solid #dcdfe6;
    }
    .unit {
      font-size: 32px;
    }
    .input-control {
      flex: 1;
      min-width: 0;
      border: 0;
      background: transparent;
      font-size: 18px;
      margin-right: 10px;
      margin-left: 10px;
      color: #444;
      &::placeholder,
      &.placeholder {
        color: #ccc;
      }
    }
    button {
      background: none;
      font-size: 12px;
      color: $theme-color;
      font-weight: bold;
      padding: 10px 0;
      border: 0;
    }
    .tip {
      padding-top: 14px;
      padding-bottom: 14px;
      font-size: 12px;
      &.error-tip {
        color: #f56c6c;
      }
    }
  }
  .leave-word {
    textarea {
      padding: 5px 0;
      width: 100%;
      resize: none;
      font-size: 14px;
      border: 0;
      &::placeholder {
        color: #ccc;
      }
    }
  }
  .confirm-btn {
    border: 0;
    margin-top: 12px;
    width: 100%;
    height: 40px;
    background: $btn-bg;
    font-size: 14px;
    color: #fff;
    font-weight: bold;
    border-radius: 20px;
    display: flex;
    align-items: center;
    justify-content: center;
    &:disabled {
      opacity: 0.5;
    }
  }
}

.loading-mask {
  position: fixed;
  width: 100%;
  height: 100%;
  top: 0;
  left: 50%;
  transform: translateX(-50%);
  background: rgba(#000, 0.5);
  z-index: 1000;
}
.loading-dialog {
  position: fixed;
  top: 50%;
  left: 50%;
  transform: translate(-50%, -50%);
  width: 254px;
  background: #fff;
  border-radius: 5px;
  overflow: hidden;
  z-index: 5000;
  .loading-body {
    padding: 36px 0 27px;
    text-align: center;
    .loading-img {
      width: 49px;
      height: 49px;
    }
    .loading-tip {
      margin-top: 18px;
      font-size: 14px;
      padding: 0 20px;
      word-break: break-all;
    }
  }
  .loading-footer {
    border-top: 1px solid #ddd;
    .confirm-btn {
      border: 0;
      width: 100%;
      height: 44px;
      color: $theme-color;
      font-size: 16px;
      display: flex;
      align-items: center;
      justify-content: center;
      background: none;
    }
  }
}
</style>
