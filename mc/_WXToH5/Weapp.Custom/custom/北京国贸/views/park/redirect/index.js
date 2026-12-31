import {getUserAndMallCard, getModulesByName} from '../../../extra/apis/common'
import {getMallCard} from '../../../extra/apis/user'
import master from '../../../utils/app/master'
import common from '../../../utils/common'
import parseTemplate from '../../../extra/extraUtils/parseTemplate'

Page(master.build({
  data: {
    plateNo: '',
  },
  async onLoad () {
    await Promise.all([getUserAndMallCard().then(res => {
      this.setData({
        phone: res.d?.Mobile,
      })
    }), getMallCard({ISRealBonus: true}).then(res => {
      this.setData({
        CardLevel: String(res.d?.CardLevel),
      })
    }), getModulesByName({
      configNo: 1,
    }).then(res => {
      const item = parseTemplate(res.d?.data?.find(n => n.name === '规则')?.elementList?.[0], ['rule', 'appId', 'path', 'level'])
      this.setData({
        ...item,
      })
    })])
    const {level,CardLevel} = this.data
    this.setData({
      showErrorModal: CardLevel !== level,
    })



  },
  _tapEvent (e) {
    this.setData({
      plateNo: e.detail.plateNo,
    })
  },
  handler () {
    const {plateNo, path,appId,phone} = this.data
    if(plateNo.length < 7){
      common.showToast('请输入正确的车牌')
      return
    }
    console.log(path.replace(/\{plateno\}/g, plateNo).replace(/\{phone\}/g, phone))
    wx.navigateToMiniProgram({
      appId,
      path: path.replace(/\{plateno\}/g, plateNo).replace(/\{phone\}/g, phone),

      fail (res){
        common.showToast(res)
      },
    })
  },
  confirmCallBack (){
    const pages = getCurrentPages()
    const {homePageUrl} = getApp().globalData
    if (pages.length > 1) {
      if (pages[getCurrentPages().length - 2].route === 'pages/index/index') {
        common.goRoutePage(homePageUrl, 'reLaunch')
      }else{
        wx.navigateBack()
      }
    }else{
      common.goRoutePage(homePageUrl, 'reLaunch')
    }
  },
}))
