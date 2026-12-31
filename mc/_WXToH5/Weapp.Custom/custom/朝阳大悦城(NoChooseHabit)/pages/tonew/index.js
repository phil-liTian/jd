Page({
  data:{
    path: '',
  },
  onLoad: function (options){
    let url =  `pages/index/index?q=https%3A%2F%2Fm-crm.joycity.mobi%2Fv%2Fhome%2Findex%2Findex%3Fmid%3D${options.mid}`
    this.setData({
      path: url,
    })
  },
  tonew (){
    wx.navigateToMiniProgram({
      appId: 'wxc1f0da607b34c3bd',
      path: this.data.path,
    })
    console.log(this.data.path)
  },
})
