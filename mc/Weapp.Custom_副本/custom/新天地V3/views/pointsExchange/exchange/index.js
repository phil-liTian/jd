import { build } from '../../../utils/app/master.js'
import common from '../../../utils/common'
import { getExchangeRule, doExchange } from '../../../extra/apis/pointsExchange'
import { getUserAndMallCard } from '../../../extra/apis/user/index'

Page(
  build({
    data: {
      inputValue: '',
      outputValue: 0,
      maxPoints: 0,
      agreed: false,
      canExchange: false,
      rule: {},
      destCurrentPoints: 0,
      showTerms: false,
    },

    onLoad() {
      this.loadRule()
      this.loadSystemBonus()
    },

    // 获取积分转换规则
    loadRule() {
      const { mallId } = getApp().globalData
      getExchangeRule({ MallID: mallId }).then(res => {
        if (res.d && res.d.bizCode === 1 && res.d.data) {
          const rule = res.d.data
          // remainPoint 为瑞安荟（转出积分）可转换余额，作为输入上限
          this.setData({
            rule,
            maxPoints: rule.remainPoint != null ? rule.remainPoint : 0,
          })
        } else {
          wx.showToast({
            title: (res.d && res.d.msg) || '获取规则失败',
            icon: 'none',
          })
        }
      })
    },

    // 系统积分（ONE XTD）现有余额 → getUserAndMallCard.Bonus
    loadSystemBonus() {
      getUserAndMallCard()
        .then(cardRes => {
          const card = (cardRes && cardRes.d) || {}
          this.setData({ destCurrentPoints: card.Bonus || 0 })
        })
        .catch(() => {})
    },

    // 输入积分
    onInputValue(e) {
      const { value } = e.detail
      const { rule } = this.data
      const originPoints = rule.originPoints || 1
      const destPoints = rule.destPoints || 2
      let inputVal = value.replace(/[^\d]/g, '')
      if (inputVal && +inputVal > this.data.maxPoints) {
        inputVal = String(this.data.maxPoints)
      }
      const outputVal = inputVal ? Math.floor((+inputVal / originPoints) * destPoints) : 0
      this.setData({
        inputValue: inputVal,
        outputValue: outputVal,
        canExchange: !!inputVal && +inputVal > 0 && this.data.agreed,
      })
    },

    // 点击最大
    onMaxClick() {
      const { maxPoints, rule } = this.data
      const originPoints = rule.originPoints || 1
      const destPoints = rule.destPoints || 2
      const outputVal = maxPoints ? Math.floor((maxPoints / originPoints) * destPoints) : 0
      this.setData({
        inputValue: String(maxPoints),
        outputValue: outputVal,
        canExchange: maxPoints > 0 && this.data.agreed,
      })
    },

    // 同意条款
    onAgreementToggle() {
      const agreed = !this.data.agreed
      this.setData({
        agreed,
        canExchange: !!this.data.inputValue && +this.data.inputValue > 0 && agreed,
      })
    },

    // 查看条款
    onShowTerms() {
      this.setData({ showTerms: true })
    },

    // 关闭条款弹窗
    onCloseTerms() {
      this.setData({ showTerms: false })
    },

    // 阻止冒泡空方法
    noop() {},

    // 执行积分转换
    onExchange() {
      const { inputValue, outputValue, agreed, rule } = this.data
      if (!inputValue || +inputValue <= 0) {
        wx.showToast({ title: '请输入转换积分', icon: 'none' })
        return
      }
      if (!agreed) {
        wx.showToast({ title: '请先同意条款', icon: 'none' })
        return
      }
      const minExUnit = rule.minExUnit || 1
      if (+inputValue % minExUnit !== 0) {
        wx.showToast({ title: `转换积分需为${minExUnit}的倍数`, icon: 'none' })
        return
      }
      wx.showLoading({ title: '转换中...', mask: true })
      const { mallId } = getApp().globalData
      doExchange({ MallID: mallId, bonus: +inputValue })
        .then(res => {
          wx.hideLoading()
          if (res.d && res.d.bizCode === 1 && res.d.data) {
            // 动作埋点：兑换成功补报积分交易额
            // 596e9c 积分转换-立即转换-点击（声明式 tapProxy 已上报，统计实际兑换订单数）
            // f59fdd 积分转换-积分交易-点击（兑换成功后手动补报，reftit=兑换积分数量，统计积分交易额）
            common.saAddEventArg({
              eventarg: 'f59fdd',
              iconname: '积分转换',
              iconurl: '',
              reftit: String(inputValue),
            })
            // 兑换成功提示：展示获得积分数，延迟刷新余额以避免 loading 覆盖 toast
            wx.showToast({
              title: `转换成功\n获得${outputValue}积分`,
              icon: 'none',
              duration: 2000,
            })
            this.setData({
              inputValue: '',
              outputValue: 0,
              canExchange: false,
            })
            setTimeout(() => {
              this.loadRule()
              this.loadSystemBonus()
            }, 2000)
          } else {
            wx.showToast({
              title: (res.d && res.d.msg) || '转换失败',
              icon: 'none',
            })
          }
        })
        .catch(() => {
          wx.hideLoading()
          wx.showToast({ title: '网络异常，请重试', icon: 'none' })
        })
    },

    // 跳转转换记录
    goRecord() {
      const app = getApp()
      common.goRoutePage(`${app.globalData.domain}a/custom/${app.globalData.mallId}/pointsExchangeRecord/index`)
    },
  })
)
