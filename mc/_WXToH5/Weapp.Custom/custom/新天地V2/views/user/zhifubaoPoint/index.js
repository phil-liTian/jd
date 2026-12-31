const master = require('../../../utils/app/master.js')
Page(master.build({
  data:{
    mallId:getApp().globalData.mallId,
    bgUrl:'',
  },
  onLoad: function () {
    const mallId = getApp().globalData.mallId
    console.log('%c ===>', 'font-size:20px;color:#5c5c;', mallId)
    if (mallId === 10775) {
      this.setData({
        bgUrl:'https://i1.mallcoo.cn/sp_mall/7e8c8f67-ca03-4559-8659-87ecaef3985f.jpg',
      })
    }else if(mallId === 10778) {
      this.setData({
        bgUrl:'https://i1.mallcoo.cn/sp_mall/7ax5u650-62f2-4a13-8304-14400f662275.png',
      })
    } else if(mallId === 12152) {
      this.setData({
        bgUrl:'https://i1.mallcoo.cn/sp_mall/7deff9ff-5970-4eaa-8950-fffc357cfa93.png',
      })
    }else {
      this.setData({
        bgUrl:'https://i1.mallcoo.cn/sp_mall/7a63n6d9-c95b-4c54-8fcd-9ce7e7389170.jpg',
      })
    }
  },
}))
