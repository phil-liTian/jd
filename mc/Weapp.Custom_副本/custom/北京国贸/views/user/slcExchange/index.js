const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import { gmUserStatus, gmExchangeRule, gmExchange } from '../../../extra/apis/slc'

// 规则接口失败时的兜底文案（比例/额度文案由接口 exchangeRules 下发）
const DEFAULT_RULES = '<p>积分一经兑换，不可更改或取消；</p><p>积分的使用规则、隐私条款请详见关联首页（在国贸商城小程序现有隐私条款上增加香格里拉会隐私条款）。</p>'

Page(
  master.build({
    data: {
      bonus: 0,
      mallBonus: 0,
      annualRemaining: 0,
      // originPoints：每 N 国贸积分
      unit: 1,
      // destPoints：兑换 M 个香格里拉积分
      slcUnit: 1,
      // minPointsPre：单次起兑
      minPoints: 100,
      maxValue: 0,
      value: 0,
      slcPoints: 0,
      rules: DEFAULT_RULES,
      ruleUrl: 'https://m.mallcoo.cn/a/content/12767/article/detail?id=40195',
      errorMsg: '',
      checkIcon: 'https://i1.mallcoo.cn/sp_mall/86fdveb2-0314-4732-9cfa-67027fb8c7fa.png',
      agree: false,
      canExchange: false,
      submitting: false,
      // 未完成联名绑定：确认按钮变为「去完成联名绑定」
      needBind: false,
    },

    onLoad () {
      this.hasShown = false
      this.init()
    },

    onShow () {
      // 从 slcPlan 完成绑定返回时刷新联名状态（首次 onShow 跳过，避免覆盖正常输入态）
      if (this.hasShown && this.data.needBind) {
        this.init()
      }
      this.hasShown = true
    },

    // auth 钩子（afterLoad）在已登录时每次 onLoad 后必回调本方法；onLoad 已加载过则跳过，避免 UserStatus 等接口重复调用
    autologinCallback () {
      if (this.hasInited) {
        return
      }
      this.init()
    },

    async init () {
      if (!common.isLogin()) {
        return
      }
      this.hasInited = true
      const [status, rule] = await Promise.all([
        this.getStatus(),
        this.getRule(),
      ])
      this.applyRule(status, rule)
      this.getMallBonus()
    },

    // 获取用户中心积分余额（国贸商城实际积分）
    getMallBonus () {
      const { domain, mallId } = getApp().globalData
      common.invokeAPI(`${domain}api/user/user/GetUserAndMallCard`, { MallId: mallId }, {
        successCallback: (res) => {
          const bonus = Number(res?.d?.Bonus ?? 0)
          this.setData({ mallBonus: bonus })
        },
        errorCallback: () => {},
      })
    },

    // 下拉刷新积分：重新拉取联名状态与兑换规则；
    // 兑换进行中不刷新（避免重置正在展示的兑换数值），拉取失败保持原数据
    onPullDownRefresh () {
      if (!common.isLogin() || this.exchanging) {
        wx.stopPullDownRefresh()
        return
      }
      Promise.all([
        this.getStatus(),
        this.getRule(),
      ])
        .then(([status, rule]) => {
          if (status && rule) {
            this.applyRule(status, rule)
          }
        })
        .finally(() => {
          this.getMallBonus()
          wx.stopPullDownRefresh()
        })
    },

    // 查询联名绑定状态；查询失败返回 null
    getStatus () {
      return gmUserStatus()
        .then(res => {
          const data = res?.d?.data
          return res?.d?.bizCode === 1 && data ? data : null
        })
        .catch(() => null)
    },

    // 查询兑换规则及年度额度；商场未配置规则时返回 null
    // 401 授权过期时返回 { bizCode: 401 } 以便上层引导重新绑定
    getRule () {
      return gmExchangeRule()
        .then(res => {
          const data = res?.d?.data
          if (res?.d?.bizCode === 1 && data) {
            return data
          }
          if (res?.d?.bizCode === 401) {
            return { bizCode: 401, msg: res?.d?.msg }
          }
          return null
        })
        .catch(() => null)
    },

    applyRule (status, rule) {
      // 联名状态查询失败
      if (!status) {
        this.setData({
          needBind: false,
          maxValue: 0,
          value: 0,
          slcPoints: 0,
          canExchange: false,
          errorMsg: '联名状态查询失败，请稍后重试',
        })
        return
      }
      // 未完成联名绑定：引导先去绑定
      if (status.needAuthorizeBind) {
        this.setData({
          needBind: true,
          maxValue: 0,
          value: 0,
          slcPoints: 0,
          canExchange: false,
          errorMsg: '请先完成国贸×香格里拉联名绑定后再来兑换',
        })
        return
      }
      // 兑换规则获取失败
      if (!rule) {
        this.setData({
          needBind: false,
          maxValue: 0,
          value: 0,
          slcPoints: 0,
          canExchange: false,
          errorMsg: '兑换规则获取失败，请稍后重试',
        })
        return
      }
      // 授权过期：引导重新绑定
      if (rule.bizCode === 401) {
        this.setData({
          needBind: true,
          maxValue: 0,
          value: 0,
          slcPoints: 0,
          canExchange: false,
          errorMsg: rule.msg || '请重新授权',
        })
        return
      }

      const unit = Number(rule.originPoints || 1)
      const slcUnit = Number(rule.destPoints || 1)
      const minPoints = Number(rule.minPointsPre || unit)
      const annualRemaining = Number(rule.annualRemainingPoints || 0)
      // transferable：可兑换积分（剩余积分），number 或 null（未绑定为空，按 0 处理）
      const bonus = Number(rule.transferable ?? 0)
      const exchangeRules = rule.exchangeRules || ''
      // 可兑上限：可兑换积分、年度剩余额度取最小
      const maxValue = Math.max(0, Math.min(bonus, annualRemaining))

      this.setData({
        needBind: false,
        unit,
        slcUnit,
        minPoints,
        bonus,
        annualRemaining,
        rules: exchangeRules || DEFAULT_RULES,
        ruleUrl: rule.ruleUrl || 'https://m.mallcoo.cn/a/content/12767/article/detail?id=40195',
        maxValue,
        canExchange: maxValue >= minPoints,
      })
      this.applyDefaultValue()
    },

    // 起兑积分不足时不允许兑换，达到起兑积分时默认填入起兑值；
    // 起兑值非 unit 倍数时向上取整到最小可兑倍数（如 minPoints=1、unit=20 → 默认 20），
    // 取整后越过 maxValue 则视为不可兑
    applyDefaultValue () {
      const { minPoints, maxValue, unit } = this.data
      const minAligned = Math.ceil(minPoints / unit) * unit
      const canExchange = maxValue >= minAligned
      const normalized = canExchange ? Math.min(minAligned, maxValue) : 0
      this.setData({
        value: normalized,
        slcPoints: this.calcSlcPoints(normalized),
        canExchange,
        errorMsg: canExchange
          ? ''
          : '很抱歉，目前您的国贸商城积分无法达到兑换需求。',
      })
    },

    calcSlcPoints (value) {
      const { unit, slcUnit } = this.data
      if (!unit || !value) {
        return 0
      }
      return Math.floor(value / unit) * slcUnit
    },

    handleMinus () {
      const { value, unit, minPoints } = this.data
      const minAligned = Math.ceil(minPoints / unit) * unit
      if (value <= minAligned) {
        return
      }
      this.updateValue(value - unit)
    },

    handlePlus () {
      const { value, unit, maxValue } = this.data
      const maxAligned = Math.floor(maxValue / unit) * unit
      if (value >= maxAligned) {
        return
      }
      this.updateValue(value + unit)
    },

    handleInput (e) {
      const input = e.detail.value
      this.setData({
        value: input === '' ? '' : Number(input),
      })
    },

    handleBlur (e) {
      const input = Number(e.detail.value || 0)
      this.updateValue(input)
    },

    // 手动录入或步进器变更后，统一校正：向下取整到 unit 整数倍，不足起兑量则回退到起兑量，超出上限则截到上限
    updateValue (input) {
      const { unit, minPoints, maxValue } = this.data
      const minAligned = Math.ceil(minPoints / unit) * unit
      const maxAligned = Math.floor(maxValue / unit) * unit
      let errorMsg = ''
      let value

      if (!input) {
        // 清空后失焦：回退到默认起兑值
        value = minAligned
      } else {
        value = Math.floor(input / unit) * unit
        if (value < minAligned) {
          value = minAligned
          errorMsg = `最少兑换${minPoints}国贸商城积分`
        } else if (value > maxAligned) {
          value = maxAligned
          errorMsg = `最多可兑换${maxValue}国贸商城积分`
        }
      }

      this.setData({
        value,
        slcPoints: this.calcSlcPoints(value),
        errorMsg,
      })
    },

    toggleAgree () {
      this.setData({ agree: !this.data.agree })
    },

    openAgreement () {
      if (!this.data.ruleUrl) {
        return
      }
      common.goRoutePage(this.data.ruleUrl, 'navigateTo', false, false)
    },

    handleExchange () {
      // 实例同步锁：不依赖 setData 时序，快速连点/跳转窗口内直接拦截
      if (this.exchanging) {
        return
      }
      const { needBind, agree, errorMsg, value, minPoints, maxValue, canExchange } = this.data
      // 未绑定：去联名计划页完成绑定（计划页内含授权与协议完整流程）；
      // 加 800ms 跳转防抖，避免快速连点重复入栈
      if (needBind) {
        this.exchanging = true
        setTimeout(() => {
          this.exchanging = false
        }, 800)
        const { domain, mallId } = getApp().globalData
        common.goRoutePage(`${domain}a/custom/${mallId}/slcPlan`, 'redirectTo', false, true)
        return
      }
      if (!agree) {
        common.showToast('请先阅读并同意条款与细则')
        return
      }
      if (!canExchange) {
        common.showToast(this.data.errorMsg || '很抱歉，目前您的国贸商城积分无法达到兑换需求。')
        return
      }
      if (errorMsg) {
        common.showToast(errorMsg)
        return
      }
      if (!value || value < minPoints) {
        common.showToast(`最少兑换${minPoints}国贸商城积分`)
        return
      }
      if (value > maxValue) {
        common.showToast(`最多可兑换${maxValue}国贸商城积分`)
        return
      }
      this.exchanging = true
      this.setData({ submitting: true })
      this.doExchange(value)
    },

    // 兑换：单次调用完成扣分与加分，单号由后端生成；香格里拉加积分失败时国贸积分自动返还
    async doExchange (bonus) {
      try {
        const res = await gmExchange({ bonus })
        if (res?.d?.bizCode === 1) {
          this.exchangeSuccess()
          return
        }
        this.exchangeFailed(res?.d?.msg || '兑换失败，请稍后重试', res?.d?.bizCode)
      } catch (error) {
        this.exchangeFailed('网络异常，请稍后重试')
      }
    },

    exchangeSuccess () {
      this.exchanging = false
      this.setData({ submitting: false })
      common.showToast('兑换成功', false, 2500)
      setTimeout(() => {
        this.refreshRule()
        this.getMallBonus()
      }, 1200)
    },

    exchangeFailed (message, bizCode) {
      this.exchanging = false
      this.setData({ submitting: false })
      common.showToast(message, false, 2500)
      // 香格里拉加积分失败且国贸积分已返还（bizCode 5001）：积分无变化，无需刷新；
      // 其余失败（积分不足、额度不足等）重拉规则与额度
      if (bizCode === 5001) {
        return
      }
      setTimeout(() => {
        this.refreshRule()
      }, 1200)
    },

    // 兑换后仅重拉兑换规则与积分额度（可兑换积分/年度剩余）；
    // 兑换不影响绑定关系，绑定态沿用当前已知状态，无需重查 UserStatus
    refreshRule () {
      this.getRule()
        .then(rule => {
          if (!rule) {
            return
          }
          this.applyRule({ needAuthorizeBind: false }, rule)
        })
    },
  })
)
