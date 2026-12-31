const common = require("../../../utils/common.js");
import myBehavior from '../commonBehavior'
Component({
  behaviors: [myBehavior],
  properties: {
  
  },

  data: {
    url:'https://a-fosunalliance-com.mallcoo.co/alliance/ec/mallcoo/bfc',
    isShow:false
  },
  attached() {
    this._queryShow()
    
  },
  methods: {
    _queryShow () {
      const params = {
        MallID: getApp().globalData.mallId
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/BFC/isXingXuanMember`,params,{
        successCallback:(res) => {
          console.log('res',res)
          const isShow = res.d?.data
          this.setData({
            isShow
          })
        }
      })
    }
  }
})