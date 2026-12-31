import master from '../../../../utils/app/master'
import common from '../../../../utils/common'
import {getMallExtentionConfig} from '../../../../extra/apis/common'
Page(master.build({
  data: {
    showSelectPopup: false,
    showConfirmPopup: false,
  },
  selectHandler ({currentTarget: {dataset: {index}}}) {
    this.setData({
      currentIndex: index,
    })
  },
  onLoad () {
    const item =  wx.getStorageSync('ownerCertificationMallInfo')
    if(item) {
      this.gotoMiniProgram(item)
      return
    }
    this.getMallList()
  },
  getMallList () {
    getMallExtentionConfig({ConfigKey: 'ZHONGHAISelectMallConfig'}).then(res => {
      try {
        const value = JSON.parse(res.d.ConfigValue)
        this.setData({
          mallList: value,
          showSelectPopup: true,
        })
      } catch (e) {
        console.log(e)
      }
    })
  },
  showConfirmHandler () {
    const {currentIndex} = this.data
    if(!currentIndex && currentIndex !== 0){
      common.showToast('请选择商场')
      return
    }
    this.setData({
      showSelectPopup: false,
      showConfirmPopup: true,
    })
  },
  reSelectHandler () {
  
    this.setData({
      showSelectPopup: true,
      showConfirmPopup: false,
    })
  },
  confirmSelectHandler () {
    const {mallList,currentIndex} =  this.data
    const item = mallList[currentIndex]
    wx.setStorageSync('ownerCertificationMallInfo', item)
    this.gotoMiniProgram(item)
  },
  gotoMiniProgram (item) {
    const {domain, mallId} = getApp().globalData
    const url = `${domain}a/custom/${item.mallId}/ownerCertification/toGetGift?isToActivityPage=1`
    if(mallId === +item.mallId) {
      common.goRoutePage(url, 'reLaunch')
      return
    }
    wx.navigateToMiniProgram({
      path: `pages/index/index?q=${encodeURIComponent(url)}`,
      appId: item.appId,
    })
  },
}))
