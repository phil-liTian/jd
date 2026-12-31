import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getBottomMenu } from './options'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import { getConfig } from '../../../extra/apis/parkReservation'
  
Page(master.build({
  data: {
    bottomMenu: getBottomMenu(),
    ...getPageUrl([{
      pre: 'custom',
      name: 'detail',
      next: 'parkReservation/detail',
    }]),
    config: null,
    isAuth: false,
    showAgreementPopup: false, // 控制协议弹窗显示
  },
  
  onLoad () {
    this.fetchConfig()
  },
  authHandler () {
    this.setData({
      isAuth: !this.data.isAuth,
    })
  },
  fetchConfig () {
    getConfig({}).then(res => {
      if (res.d.bizCode === 1) {
        this.setData({
          config: res.d.data,
          cardNames: res.d.data?.CardTypeNames?.join('、'),
        })
      } else {
        wx.showToast({
          title: res.msg || '获取配置失败',
          icon: 'none',
        })
      }
    }).catch(err => {
      console.error('获取配置失败:', err)
      wx.showToast({
        title: '获取配置失败，请稍后重试',
        icon: 'none',
      })
    })
  },
  goOrder () {
    if(!this.data.isAuth) {
      common.showToast('请先阅读《使用条款》')
      return
    }
    this.gotoPage({
      currentTarget: {
        dataset: {
          url: this.data.detailUrl,
        },
      },
    })
  },
  
  
  callCustomerService () {
    if (this.data.config && this.data.config.CustomerServicePhone) {
      const phones = this.data.config.CustomerServicePhone.split(',')
      if (phones.length === 1) {
        wx.makePhoneCall({
          phoneNumber: phones[0].trim(),
        })
      } else if (phones.length > 1) {
        wx.showActionSheet({
          itemList: phones.map(phone => phone.trim()),
          success: (res) => {
            if (res.tapIndex >= 0) {
              wx.makePhoneCall({
                phoneNumber: phones[res.tapIndex].trim(),
              })
            }
          },
        })
      }
    }
  },
  
  showAgreement () {
    if (this.data.config && this.data.config.UseAgreement) {
      // 显示全屏协议弹窗
      this.setData({
        showAgreementPopup: true,
        isAuth: true,
      })
    }
  },
  
  // 隐藏协议弹窗
  hideAgreement () {
    this.setData({
      showAgreementPopup: false,
    })
  },
}))
