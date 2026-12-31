const master = require('../../../../utils/app/master.js')
const {requestPostGetRegistration,requestPostCancelOrder } = require('../../../../extra/http/request')
Page(
  master.build({
    data: {
      bottomHeight:0,
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
      showModal: false,
      modalContent: '确定取消登记吗？',
      info:{},
      id:'',
    },
    onLoad (option){
      const {id} = option
      this.setData({
        id,
      })
      this.safeAreaHandle()
      this.getDetail(id)
      // usermall.getUserAndMallCard()
    },
    async safeAreaHandle () {
      let { screenHeight, pixelRatio, safeArea: { bottom } } = await wx.getWindowInfo()
      this.setData({
        bottomHeight: (screenHeight - bottom) * pixelRatio,
      })
    },
    // 取消登记
    cancelRegistration (){
      this.setData({ showModal: true})
    },

    onCancelModal () {
      this.setData({ showModal: false })
    },
    async onConfirmModal () {
      this.setData({ showModal: false })
      await requestPostCancelOrder({id:this.data.info.id})
      this.getDetail(this.data.id)
    },

    async getDetail (id){
      const res = await requestPostGetRegistration({id})
      const orderStatusMap = {
        '1': '正常',
        '2': '关闭',
        '-2':'管理员取消',
        '-1':'已取消',
      }
      res.orderStatusName = orderStatusMap[res.orderStatus]
      this.setData({
        info:res,
      })
    },
    // 预览
    previewImage (e) {
      const index = e.currentTarget.dataset.index
      const urls = this.data.info.photos
      wx.previewImage({
        current: urls[index],
        urls: urls,    
      })
    },
  })
)