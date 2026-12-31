// components/mc-livingsymbol/mc-livingsymbol.js
const common = require('../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function (newVal) {
        this.setData({
          _isShow: newVal,
        })
      }
    },
    roomid: {
      type: String,
      value: null,
      observer: function (value) {
        this.setData({
          livingRoomUrl:getApp().globalData.domain + 'a/liteapp/' + getApp().globalData.mallId +  '/live?roomId=' + value
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    roomid:0,
    livingRoomUrl:''
  },
  
  /**
   * 组件的方法列表
   */
  methods: {
    golivingRoom:function(){
      common.goRoutePage(this.data.livingRoomUrl);
    },
  }
})
