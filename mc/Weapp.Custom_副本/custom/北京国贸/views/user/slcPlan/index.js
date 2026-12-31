const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import { gmUserStatus, gmAuthorizeBind, gmMemberInfo, gmUnBind } from '../../../extra/apis/slc'
import slcConfig, { getEnvVersion } from '../../../extra/extraUtils/slcConfig'

const LEVEL_MAP = {
  GOLD: '黄金',
  JADE: '翡翠',
  DIAMOND: '钻石',
  POLARIS: '帝星',
}

const DEFAULT_BENEFITS = [
  {
    icon: 'https://i1.mallcoo.cn/sp_mall/86gc6e06-97fb-4f0a-bd71-f01571c6d68d.png',
    title: '积分双向兑换',
    desc: ['会员可通过兑换平台，灵活兑换积分'],
  },
]

const BOUND_BENEFITS = [
  {
    icon: 'https://i1.mallcoo.cn/sp_mall/84g16aa0-5aea-4e17-b28b-f8f24359fdbe.png',
    title: '积分双向兑换',
    desc: [
      '会员可通过兑换平台，灵活兑换积分，并享受对应卡级专属权益。',
      '您可将香格里拉会积分兑换为国贸商城积分，在国贸商城享受专属礼遇包和尊享券包礼。',
      '您也可以将国贸商城积分兑换为香格里拉会积分，兑换香格里拉会一系列尊享的礼遇，包括住宿、餐饮及水疗奖励礼券等，更可灵活使用"现金+积分"，畅享更多精彩体验。',
    ],
  },
]

const REVERSE_EXCHANGE_URL_STUAT =
  'pages/reservation/webview_with_share/index?src=https%3A%2F%2Fstuat-www.shangri-la.com%2Fcn%2Fcorporate%2Fshangrilacircle%2Fpartners%2Fdetail%2Fconvert%2Fpoints%2F%3FpartnerCode%3DCWM'
const REVERSE_EXCHANGE_URL_PROD =
  'pages/reservation/webview_with_share/index?src=https%3A%2F%2Fwww.shangri-la.com%2Fcn%2Fcorporate%2Fshangrilacircle%2Fpartners%2Fdetail%2Fconvert%2Fpoints%2F%3FpartnerCode%3DCWM'

// 会籍号码脱敏：掩去后四位（如 69033001****）
function maskGcNo (gcNo) {
  const no = String(gcNo || '')
  return no.length > 4 ? `${no.substring(0, no.length - 4)}****` : no
}

Page(
  master.build({
    data: {
      // 0 未绑定 2 已绑定当前用户
      userStatus: 0,
      slcUser: {
        name: '香格里拉会会员',
        levelName: '',
        points: 0,
        gcNo: '',
      },
      cover: 'https://i1.mallcoo.cn/sp_mall/8egc6ddf-2e33-4ef2-8e25-3a6feadaee2d.png',
      introText:
        '香格里拉会，一个礼赞旅行与生活方式的会籍计划，为会员呈献升级礼遇和优惠，包括会员专属的线上价格、固定积分兑换比率、无日期限制的积分兑换以及提供便捷的手机入住和退房手续，揭开精彩探索之旅的全新一页。',
      benefits: DEFAULT_BENEFITS,
      boundBenefits: BOUND_BENEFITS,
      slcLogo: 'https://i1.mallcoo.cn/sp_mall/85gf603a-f0bf-48d6-b44c-3d0a54b98817.png',
      gmLogo: 'https://i1.mallcoo.cn/sp_mall/81g66a6d-21d8-4586-9e87-8e80057ef0e7.png',
      checkIcon: 'https://i1.mallcoo.cn/sp_mall/86fdveb2-0314-4732-9cfa-67027fb8c7fa.png',
      decoLeft: 'https://i1.mallcoo.cn/sp_mall/83g26025-f413-4218-80e0-2d93c4d2f513.png',
      decoRight: 'https://i1.mallcoo.cn/sp_mall/85g2674d-96f7-40c9-a7b1-c16e3c5ffd05.png',
      agree: false,
      agreementName: '《常客合作计划条款及细则》',
      agreementUrl: 'https://m.mallcoo.cn/a/content/12767/article/detail?id=40194',
      privacyName: '《隐私协议》',
      privacyUrl: 'https://m.mallcoo.cn/a/content/12767/article/detail?id=40390',
      reverseExchangeUrl: '',
      binding: false,
      unbinding: false,
    },

    onLoad (options) {
      this.options = options || {}
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', JSON.stringify(options))
      this.setData({
        reverseExchangeUrl:
          getEnvVersion() === 'release'
            ? REVERSE_EXCHANGE_URL_PROD
            : REVERSE_EXCHANGE_URL_STUAT,
      })
      if (!common.isLogin()) {
        return
      }
      this.enterPage()
    },

    // auth 钩子（afterLoad）在已登录时每次 onLoad 后必回调本方法；onLoad 已加载过则跳过，避免 UserStatus 重复调用
    autologinCallback () {
      if (this.hasEntered) {
        return
      }
      this.enterPage()
    },

    onShareAppMessage () {
      const { mallId } = getApp().globalData
      return {
        path: common.getShareUrl(`${this.domain}a/custom/${mallId}/slcPlan`),
      }
    },

    // 入口：授权回跳带 code 走绑定，否则查联名状态
    // code 一次性：取出即清除（授权码用过即失效），绑定失败需重新走「点击开始」授权拿新 code
    enterPage () {
      this.hasEntered = true
      const code = this.options?.code
      if (code) {
        this.options.code = ''
        this.bindByCode(code)
        return
      }
      this.refreshStatus()
    },

    // 查询联名状态：needAuthorizeBind=false 即已绑定（无需会员信息佐证），直接进已绑定态；
    // 会员信息仅为补充展示，获取失败不影响绑定判定
    refreshStatus () {
      gmUserStatus()
        .then(res => {
          const data = res?.d?.data
          if (res?.d?.bizCode === 1 && data && data.needAuthorizeBind === false) {
            this.setData({ userStatus: 2 })
            this.loadMember()
            return
          }
          this.setData({ userStatus: 0 })
        })
        .catch(() => {
          this.setData({ userStatus: 0 })
        })
    },

    // 会员信息（剩余积分=香格里拉会积分余额）：仅补充已绑定态的等级/积分/会籍号展示，
    // 获取失败时保持已绑定态不回退
    loadMember () {
      gmMemberInfo()
        .then(res => {
          const data = res?.d?.data
          return res?.d?.bizCode === 1 && data ? data : null
        })
        .catch(() => null)
        .then(member => {
          if (!member) {
            return
          }
          this.applyMemberData(member)
        })
    },

    applyMemberData (member) {
      this.setData({
        userStatus: 2,
        benefits: this.data.boundBenefits,
        slcUser: {
          name: '香格里拉会会员',
          levelName: LEVEL_MAP[member.level] || member.level || '',
          points: Number(member.points ?? 0),
          gcNo: maskGcNo(member.gcid),
        },
      })
    },

    // 结果 toast：小程序中 loading 与 toast 共享同一原生实例，回跳冷启动时 app 级接口仍并发挂 loading，
    // 会直接盖住 toast 或在 hideLoading 时连坐关闭。先清 loading 再延迟错峰展示，避开接口高峰窗口
    showResultToast (message, duration) {
      wx.hideLoading()
      setTimeout(() => {
        wx.hideLoading()
        common.showToast(message, false, duration)
      }, 600)
    },

    // 香格里拉授权回跳：授权码换 Token 并完成科传/香格里拉两步绑定
    bindByCode (code) {
      if (this.data.binding) {
        return
      }
      this.setData({ binding: true })
      gmAuthorizeBind({ code })
        .then(res => {
          if (res?.d?.bizCode === 1 && res?.d?.data === true) {
            // 绑定成功即已绑定事实，直接进已绑定态；会员信息由 loadMember 异步补充
            this.setData({ binding: false, userStatus: 2, benefits: this.data.boundBenefits })
            this.showResultToast('绑定成功')
            this.loadMember()
            return
          }
          this.bindFailed(res?.d?.msg || '绑定失败，请稍后重试')
        })
        .catch(() => {
          this.bindFailed('网络异常，请稍后重试')
        })
    },

    // 绑定失败：code 作废、页面重置为未绑定初始态（等价于重新进入页面），
    // 用户重新走「点击开始」授权拿新 code
    bindFailed (message) {
      this.options.code = ''
      this.setData({
        binding: false,
        userStatus: 0,
      })
      this.showResultToast(message, 2500)
    },

    goPlanDetail () {
      const { domain, mallId } = getApp().globalData
      common.goRoutePage(`${domain}a/custom/${mallId}/slcPlanDetail`, 'navigateTo', false, true)
    },

    toggleAgree () {
      this.setData({
        agree: !this.data.agree,
      })
    },

    openAgreement () {
      if (!this.data.agreementUrl) {
        return
      }
      common.goRoutePage(this.data.agreementUrl, 'navigateTo', false, false)
    },

    openPrivacy () {
      if (!this.data.privacyUrl) {
        return
      }
      common.goRoutePage(this.data.privacyUrl, 'navigateTo', false, false)
    },

    handleStart () {
      if (this.data.binding) {
        return
      }
      if (!this.data.agree) {
        common.showToast(`请先阅读并同意${this.data.agreementName}`)
        return
      }
      if (!common.isLogin()) {
        const { domain, mallId } = getApp().globalData
        common.goAuthPage(`${domain}a/custom/${mallId}/slcPlan`)
        return
      }
      this.goSlcAuthorize()
    },

    goSlcAuthorize () {
      const { appId } = getApp().globalData
      const { clientId, authPath, scope } = slcConfig
      // 回跳直接传本页路径，香格里拉授权后拼 code 唤回本页，onLoad 取 code 换绑定；
      // 不能走 pages/index/index?q= 落地页：其 q 分支只路由解码后的 q 值，拼在其后的 code 会丢失
      const path = `${authPath}?client_id=${clientId}&appId=${appId}&path=${encodeURIComponent(
        'views/user/slcPlan/index'
      )}&scope=${encodeURIComponent(JSON.stringify(scope))}`
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', path)
      wx.navigateToMiniProgram({
        appId: slcConfig.appId,
        path,
        envVersion: getEnvVersion(),
        fail: () => {
          common.showToast('跳转香格里拉失败，请稍后重试')
        },
      })
    },

    handleExchangeSlc () {
      const { domain, mallId } = getApp().globalData
      common.goRoutePage(`${domain}a/custom/${mallId}/slcExchange`, 'navigateTo', false, true)
    },

    handleExchangeGm () {
      wx.navigateToMiniProgram({
        appId: slcConfig.appId,
        path: this.data.reverseExchangeUrl,
        envVersion: getEnvVersion(),
        fail: () => {
          common.showToast('跳转香格里拉失败，请稍后重试')
        },
      })
    },

    handleUnbind () {
      if (this.data.unbinding) {
        return
      }
      wx.showModal({
        title: '',
        content: '确定要解除会员关联吗？解除后需重新绑定才能使用积分兑换权益。',
        showCancel: true,
        cancelText: '取消',
        confirmText: '确定解除',
        confirmColor: '#85653E',
        success: res => {
          if (!res.confirm) {
            return
          }
          this.doUnbind()
        },
      })
    },

    doUnbind () {
      if (this.data.unbinding) {
        return
      }
      this.setData({ unbinding: true })
      const { mallId } = getApp().globalData
      gmUnBind({ mallId })
        .then(res => {
          if (res?.d?.bizCode === 1 && res?.d?.data === true) {
            this.setData({ unbinding: false, userStatus: 0, benefits: DEFAULT_BENEFITS })
            this.showResultToast('解除成功')
            return
          }
          this.setData({ unbinding: false })
          this.showResultToast(res?.d?.msg || '解绑失败，请稍后重试', 2500)
        })
        .catch(() => {
          this.setData({ unbinding: false })
          this.showResultToast('网络异常，请稍后重试', 2500)
        })
    },
  })
)
