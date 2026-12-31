const common = require('../../utils/common.js')

module.exports = {
  fnBlackList (res, isBack = true) {
    if (isBack) {
      this.back()
    }
    const code = res?.d?.InterceptCode || res?.d?.interceptCode
    const serviceMobile = res?.d?.ServiceMobile || res?.d?.serviceMobile
    if (code === 20 || code === 30) {
      this.setData({
        ['blacklist.type']: 1,
        ['blacklist.isShow']: true,
      })
    } else if (code === 31) {
      this.setData({
        ['blacklist.type']: 2,
        ['blacklist.isShow']: true,
      })
    } else {
      // 拦截提示
      if (res.e) {
        common.showToast(res.e)
      }
    }
    if (serviceMobile !== '') {
      this.setData({
        ['blacklist.serviceMobile']: serviceMobile,
      })
    }
  },
  fnSms (e){
    this.closeblackpop()
    this.showloginpg(e)
  },
  closeblackpop () {
    this.setData({
      ['blacklist.isShow']: false,
    })
  },
  //拨打客服电话
  showphone () {
    this.setData({
      ['blacklist.isShowPhoneModal']: true,
    })
  },
  //关闭电话组件
  closePhoneModal (e) {
    this.setData({
      ['blacklist.isShowPhoneModal']: false,
    })
  },
}
