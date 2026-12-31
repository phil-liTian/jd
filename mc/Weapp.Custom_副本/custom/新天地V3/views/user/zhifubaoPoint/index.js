const master = require('../../../utils/app/master.js')
Page(master.build({
  data:{
    mallId:getApp().globalData.mallId,
    qrcodeUrl:'https://i1.mallcoo.cn/sp_mall/82b2nc0e-80f1-4a45-a048-dd96dce63e9a.png'
  },
  onLoad: function () {},
}))
