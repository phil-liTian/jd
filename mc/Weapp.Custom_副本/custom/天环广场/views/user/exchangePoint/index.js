import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getExchangeConfig ,bindMember,getTicket, unBindMember, exchangeThePoint} from './apis'
import {getUserAndMallCard2 as getUserAndMallCard} from '../../../extra/apis/common'
import {getPageUrl, goBack} from '../../../extra/extraUtils/extraUtils'
import options from './options'
Page(master.build({
  data: {
    ...options,
    showProtocol: false,
    showBindPanel: false,
    showProtocolContent: false,
    showRule: false,
    showUnbind: false,
    showSuccess: false,
    protocol1: false,
    protocol2: false,
    isBind: false,
    rule: '',
    inputValue: '',
    ...getPageUrl([{
      pre: 'custom', next: 'exchangePoint/record', name: 'recordList',
    },{
      pre: 'custom', next: 'exchangePoint/index', name: 'index',
    }]),
    subscribeMessageConfig: [
      {
        msgkey: 'ThePointsExchange',
        template: null,
      },
    ],
  },
  goBack () {
    goBack()
  },
  onNumberClick (e) {
    const value = e.currentTarget.dataset.value
    let newInputValue = this.data.inputValue + value
    
    // 限制最多输入10位数字
    // if (newInputValue.length > 10) {
    //   newInputValue = newInputValue.slice(0, 10)
    // }
    
    this.setData({
      inputValue: newInputValue,
    })
    this.checkInputValue()
  },
  onDeleteClick () {
    let newInputValue = this.data.inputValue.slice(0, -1)
    this.setData({
      inputValue: newInputValue,
      
    })
    this.checkInputValue()
  },
  checkInputValue () {
    const {inputValue, configs: {MaxBonus ,Bonus: bonus1, HKDollar}, userInfo: {Bonus}} = this.data
    let errorMsg = ''
    if(inputValue > Bonus) {
      errorMsg = '积分不足'
    }
    if(inputValue > MaxBonus) {
      errorMsg = '超过可兑换积分'
    }
   

    this.setData({
      errorMsg,
      canGetHKDollar: parseFloat((inputValue / bonus1 * HKDollar).toFixed(2)),
    })

  },
  changeStatus ({currentTarget: {dataset: {type}}}){
    this.setData({
      [type]: !this.data[type],
    })
    if(type === 'showRule') {
      this.selectComponent('#rulePopup').data?.promiseResolve()
    }
  },
  async onLoad (options) {
    if(options.auth_code){
      await this.bindMember()
    }
    this.getUserAndMallCard()
    this.getConfigs()
    
  },
  showRule () {
    if(!wx.getStorageSync('exchangePointRuleShow')) {
      this.setData({
        showProtocol: true,
      })
      wx.setStorageSync('exchangePointRuleShow', 1)
    }
  },
  getConfigs () {
    return getExchangeConfig().then(res => {
      if(res.d.bizCode === 0) {
        this.setData({
          showError: true,
          errorMsg: res.d.msg,
        })
      }
      if(res.d.bizCode !== 1) {
        return
      }
      this.showRule()
      this.setData({
        configs: res.d.data,
        isBind: res.d.data.IsBind,
        
      })
    })
  },
  getUserAndMallCard () {
    if(!common.isLogin()) {
      this.goAuth()
      return
    }
    getUserAndMallCard().then(res => {
      if (!res.d?.CardNo) {
        this.gotoObc()
        return
      } else {
        this.setData({
          userInfo: res.d,
        })
      }
    })
  },
  goAuth () {
    common.goAuthPage(this.pageUrl)
  },
  gotoObc () {
    const {domain, mallId} = getApp().globalData
    const url = `${domain}a/user/${mallId}/obc?redirectUrl=${encodeURIComponent(this.pageUrl)}`
    common.goRoutePage(url, 'reLaunch')
  },
  getToken () {
    getTicket().then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      const {PartnerId,AdditionalInfo, SignToken} = res.d.data
      const {domain, mallId} = getApp().globalData
      const redirectUrl = `${domain}a/custom/${mallId}/exchangePoint/index`
      const url = `${domain}v/custom/${mallId}/xhj/getPointCode?partnerId=${PartnerId}&additionalInfo=${AdditionalInfo}&mallcoo_redirect_uri=${encodeURIComponent(redirectUrl)}&sign_token=${SignToken}`
      common.goRoutePage(url)
    })
  },
  unbindMember () {
    unBindMember().then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      this.setData({
        isBind: false,
        showUnbind: false,
      })
    })
  },
  bindMember () {
    const {auth_code: AuthCode} = this.options
    const {domain,mallId} = getApp().globalData
    const redirectUrl = `${domain}a/custom/${mallId}/exchangePoint/index`
    return bindMember({
      RedirectUri: encodeURIComponent(`${domain}v/custom/${mallId}/xhj/getPointCode?mallcoo_redirect_uri=${encodeURIComponent(redirectUrl)}`),
      AuthCode,
    }).then(res => {
      if(res.d.bizCode === 1){
        wx.showToast({
          icon: 'success',
          mask: true,
          title: '绑定成功',
        })
      }
    })
  },
  async echangeHandler () {
    const {inputValue, configs: {Bonus, MinBonus, ThePoint}} = this.data
    if(inputValue % Bonus) {
      this.setData({
        errorMsg: `请输入 ${Bonus} 的整数倍`,
      })
      return
    }
    if(inputValue < MinBonus) {
      this.setData({
        errorMsg: `至少兑换${MinBonus}`,
      })
      return
    }
    this.setData({showRule: true})
    if(!wx.getStorageSync('isShowExchangeRule')) {
      await this.selectComponent('#rulePopup').data.promise
    }else{
      wx.setStorageSync('isShowExchangeRule', 1)
    }
    
    const point = parseFloat((inputValue / Bonus * ThePoint).toFixed(2))
    exchangeThePoint({
      Bonus: inputValue,
      ThePoint: point,
    }).then(res => {
      if(res.d.bizCode === 1){
        this.setData({
          showSuccess: true,
          ThePoint: point,
          inputValue: '',
        })
        this.getUserAndMallCard()
        this.getConfigs()
      }else {
        this.selectComponent('#toast').showToast(res.d.msg?.replace(/\\n/g, '\n'))
      }
    })
  },
  gotoThird () {
    wx.navigateToMiniProgram({
      appId: 'wx3862cd8d542edbf3',
      path: 'packages/claim_points/home?no=139&code=QRCode',
      extraData: {
      },
    })
  },
  async onShareAppMessage () {
    await this.getConfigs()
    const {configs: {ShareContent}, indexUrl} = this.data
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', {
      title: ShareContent.Title,
      imageUrl: common.formatImgUrl(ShareContent.Image),
      path: common.getShareUrl(indexUrl),
    })
    return {
      title: ShareContent.Title,
      imageUrl: common.formatImgUrl(ShareContent.Image),
      path: common.getShareUrl(indexUrl),
    }
  },
}))
