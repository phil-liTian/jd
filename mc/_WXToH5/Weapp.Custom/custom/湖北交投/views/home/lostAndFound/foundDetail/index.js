const master = require('../../../../utils/app/master.js')
const { requestPostGetLostAndFound } = require('../../../../extra/http/request.js')
Page(
  master.build({
    data: {
      bottomHeight:0,
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
      currentInfo:{},
    },
    onLoad (option){
      const {id} = option
      this.getDetail(id)
      this.safeAreaHandle()
    },
    async safeAreaHandle () {
      let { screenHeight, pixelRatio, safeArea: { bottom } } = await wx.getWindowInfo()
      this.setData({
        bottomHeight: (screenHeight - bottom) * pixelRatio,
      })
    },
    // 拨电话
    callPhone (){
      const phone = this.data.currentInfo.customerServiceMobile
      if(phone){
        wx.makePhoneCall({
          phoneNumber: phone,
          success: () => {
            console.log('拨打电话成功')
          },
          fail: () => {
            wx.showToast({
              title:'拨打电话失败',
              icon:'error',
            })
          },
        })
      }else{
        wx.showToast({
          title:'暂无电话',
          icon:'none',
        })
      }
    },
    // 获取详情
    async getDetail (id){
      const res = await await requestPostGetLostAndFound(id)
      this.setData({
        currentInfo:res,
      })
    },
    // 预览
    previewImage (e) {
      const index = e.currentTarget.dataset.index
      const urls = this.data.currentInfo.photos
      wx.previewImage({
        current: urls[index],
        urls: urls,    
      })
    },
  })
)