const master = require('../../../../utils/app/master.js')

Page(
  master.build({
    data: {
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
      bottomHeight:0,
      orderNo:'',
      id:''
    },
    onLoad (option){
      const {orderNo,id} = option
      this.setData({
        orderNo,id
      })
      this.safeAreaHandle()
    },
  
    async safeAreaHandle () {
      let { screenHeight, pixelRatio, safeArea: { bottom } } = await wx.getWindowInfo()
      this.setData({
        bottomHeight: (screenHeight - bottom) * pixelRatio,
      })
    },
    info (){
      wx.navigateTo({
        url: '/views/home/lostAndFound/registrationDetail/index?id='+ this.data.id,
      })
    },
    goBack (){
      wx.navigateTo({
        url: '/views/home/lostAndFound/lostRegister/index',
      })
    },
  })
)