const master = require('../../../utils/app/master.js')
Page( master.build({
  data: {
      
  },
  onLoad: function () {
    this.setData({
      giftUrl:"https://m.mallcoo.cn/a/shopping/11155/chosen/List?cid=5277",//积分抵扣
      shopingUrl:"https://m.mallcoo.cn/a/shopping/11155/chosen/List?cid=5278",//折扣购卡
      bugDescUrl:"https://m.mallcoo.cn/a/content/11155/article/detail?id=9672",//购卡须知
      bugDisCountUrl:"https://m.mallcoo.cn/a/content/11155/article/detail?id=9673",//购卡优惠
      useDescUrl:"https://m.mallcoo.cn/a/content/11155/article/detail?id=9671",//使用说明
      useRangeUrl:"https://m.mallcoo.cn/a/content/11155/article/detail?id=9674",//使用范围
     })
  },
}))
