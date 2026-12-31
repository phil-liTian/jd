Page({
  data:{
    path: '',
  },
  onLoad: function (options){
    this.setData({
      path: `pages/index/index?q=https%3A%2F%2Fm-bms.cmsk1979.com%2Fv%2Fhome%2Findex%2Findex%3Fmid%3D${options.mid}`,
    })
  },
  tonew (){
    wx.navigateToMiniProgram({
      appId: 'wx0ecc3f8bfd59a0d5',
      path: this.data.path,
    })
    console.log(this.data.path)
  },
})
