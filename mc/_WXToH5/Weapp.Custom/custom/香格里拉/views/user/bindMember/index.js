import master from '../../../utils/app/master'
import common from '../../../utils/common'
import {getUserAndMallCard, getModulesByName} from '../../../extra/apis/common'
import parseTemplate from '../../../extra/extraUtils/parseTemplate'
import {slcUserUnbind, slcUserStatus, slcUserInfo, slcUserBind, slcUserActivite ,slcExchangeBind} from '../center_c/api'
import {userRegisterInitData} from '../obc/index_c/api'
import {enCrypto} from '../pointExchange/util'
import thirdAppConfig from '../../../extra/extraUtils/thirdAppConfig'



Page(master.build({
  properties: {},
  data: {
    showExchangeBindModal: false,
    userStatus: 0,
    ...(function (){
      const {domain,mallId} = getApp().globalData
      return {
        exchangeUrl: `${domain}a/custom/${mallId}/pointExchange`,
      }
    }()),
  },
  async autologinCallback () {
    this.setData({
      isLogin: common.isLogin(),
    })
    const {options: {code}, data: {isLogin}} = this
    console.log('%c ===>code', 'font-size:20px;color:#5c5c;', code)
    /* 从香格里拉小程序授权过来 */
    if(code && isLogin) {
      const res = await this.slcUserStatus()
      const {data} = res.d
      let changeRes = null
      /* 绑定 */
      /*  以绑定获取用户信息 */
      if(data === 1) {
        await userRegisterInitData({
          registerSLC: true,
        })
        try {
          changeRes = await slcUserBind({
            code,
          })
        }catch (error){
          console.log('%c ===>error', 'font-size:20px;color:#5c5c;', error )
        }
      }else if(data === 0) {
        /* 激活 */
        try {
          changeRes = await slcUserActivite({
            code,
          })
        }catch (error){
          console.log('%c ===>error', 'font-size:20px;color:#5c5c;', error )
        }
      }
      if(changeRes && changeRes?.d?.bizCode === 1) {
        this.setData({
          userStatus: 2,
        })
        /* 不是同一个用户 */
      }else if(changeRes && changeRes?.d?.bizCode === 2){
        this.setData({
          showExchangeBindModal: true,
        })

      }else if(changeRes && changeRes?.d?.bizCode !== 1){
        setTimeout(() => {
          common.showToast(changeRes?.d?.msg, false, 2500)
        }, 1500)
      }
      this.slcUserStatus()
    }else if(isLogin){
      this.slcUserStatus()
    }

    this.getUserAndMallCard()
  },
  async slcUserStatus () {
    const res = await  slcUserStatus()
    if(!res.d.bizCode) {
      return
    }
    if(res.d.data === 2) {
      this.getSlcUserInfo()
    }
    this.setData({
      userStatus: res.d.data,
    })
    return res
  },
  getSlcUserInfo () {
    slcUserInfo().then(res => {
      if(!res.d.bizCode) {
        return
      }
      const {gcNo,level, ...rest} = res.d.data
      const cardObj = {
        'GOLD': '黄金',
        'JADE': '翡翠',
        'DIAMOND': '钻石',
        'POLARIS': '帝星',
      }
      this.setData({
        slcUserInfo: {
          ...rest,
          CardTitle: cardObj[level],
          gcNo: gcNo.substring(0, gcNo.length - 4),
          originGcNo: gcNo,
        },
      })
    })
  },
  onLoad () {
    if(this.options.open === '1') {
      this.execBind()
    }
    this.getConfig()
  },
  changeHandler () {
    this.setData({
      agree: !this.data.agree,
    })
  },
  getConfig (){
    getModulesByName({
      templateName: '会员关联',
    }).then(res => {
      if(res.d.bizCode !== 1){
        return
      }
      const itemList = res.d.data.find(n => n.name === '介绍')?.elementList
      const protocolsList = res.d.data.find(n => n.name === '协议')?.elementList
      const infoItem = parseTemplate(itemList?.find(n => n.name === '香格里拉会'), ['photo'])
      const rightItem = parseTemplate(itemList?.find(n => n.name === '权益'), ['photo'])
      const protocols = parseTemplate(protocolsList[0], [])
      this.setData({
        infoItem,
        rightItem,
        protocols,
      })
    })
  },
  getUserAndMallCard () {
    if(this.data.isLogin) {
      getUserAndMallCard().then(res => {
        const {CardNo, ...rest}= res.d
        this.setData({
          userInfo: {
            ...rest,
            OriginCardNo: CardNo,
            CardNo: CardNo.substring(0, CardNo.length - 4),
          },
        })
      })
    }
  },
  unbind () {
    this.setData({
      showUnbindModal: true,
    })

  },
  cancelHandler () {
    this.setData({
      showUnbindModal: false,
      showExchangeBindModal: false,
    })
  },
  confirmHandler () {
    slcUserUnbind().then(res => {
      if(res.d.bizCode !== 1) {
        common.showToast('解绑失败，请稍后重试')
        return
      }
      common.showToast('解绑成功')
      this.setData({
        userStatus: 1,
        showSlcInfo: false,
      })
    })
  },
  confirmHandler2 () {
    wx.showLoading({
      mask: true,
    })
    slcExchangeBind().then(res => {
      wx.hideLoading()
      if(res.d.bizCode === 1) {
        setTimeout(() => {
          wx.hideLoading()
          common.showToast('绑定成功', false, 2500)
          this.getSlcUserInfo()
          this.cancelHandler()
        }, 1500)
      }
    }).catch( () => wx.hideLoading())
  },
  bindMember () {
    if(!this.data.agree) {
      common.showToast(`请先阅读并同意${this.data.protocols.name}`)
      return
    }
    if(!common.isLogin()) {
      const {domain, mallId} = getApp().globalData
      common.goAuthPage(`${domain}a/custom/${mallId}/bindMember?open=1`)
      return
    }
    this.execBind()
  },
  execBind (){
    this.goAuthShangriLa()
  },
  goAuthShangriLa () {
    // scope state path
    const {appId} =  getApp().globalData
    const path = `pages/third_party/authorize/index?client_id=fuzhou_shoppingmall&appId=${appId}&path=${encodeURIComponent('/views/user/bindMember/index')}&scope=${encodeURIComponent('["user.level#read","user.point#read","user.point#add","profile"]')}`
    wx.navigateToMiniProgram({
      ...thirdAppConfig(),
      path:path,
      fail: () => {
        this.setData({
          disabled: '',
        })
      },
      success: () => {
        this.setData({
          disabled: '',
        })
      },
    })
  },
  toOtherMini () {
    wx.navigateToMiniProgram({
      ...thirdAppConfig(),
      path: `pages/third_party/points_conversion/index?appId=${getApp().globalData.appId}&path=${encodeURIComponent('/views/user/center_c/center')}&partnerMemberId=${enCrypto(this.data.userInfo.OriginCardNo)}`,
    })
  },
}))
