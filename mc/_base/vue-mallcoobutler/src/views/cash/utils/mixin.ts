import enumData from '@/utils/enumData'
import { toDecimal2, isNullOrEmpty } from '@/utils/common'

const mixin = {
  data() {
    return {}
  },
  methods: {
    isAmount(price) {
      return !isNullOrEmpty(price)
    },
    toChannelIcon: function (BankType) {
      let item = enumData.accountBankEnum.find(item => item.AccountBank == BankType)
      if (BankType == undefined || !Object.keys(item).length) return ''
      return item.AccountBankIcon
    },
    toChannelName: function (BankType) {
      let item = enumData.accountBankEnum.find(item => item.AccountBank == BankType)
      if (BankType == undefined || !Object.keys(item).length) return ''
      return item.AccountBankName
    },
    toHaveComma: function (number) {
      if (number == undefined) return ''
      var n = toDecimal2(Number(number))
      var n = n.toString()
      var arr = n.split('.')
      var v = ''
      var decimal = ''
      if (arr.length == 2) {
        v = arr[0]
        decimal = arr[1]
      } else {
        v = n
      }
      var val = v.toString()
      var length = val.length
      for (var i = 1; i < length / 3; i++) {
        var temp = val.slice(0, -4 * i + 1)
        val = val.replace(temp, temp + ',')
      }
      return val + (arr.length == 2 ? '.' + decimal : '')
    },
  },
}

export default mixin
