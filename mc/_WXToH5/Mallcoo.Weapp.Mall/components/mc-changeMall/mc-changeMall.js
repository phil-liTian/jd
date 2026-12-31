// components/mc-changeMall/mc-changeMall.js
const common = require('../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShowModal: {
      type: Boolean,
      value: false,
    },
    changeMallData: {
      type: Object,
      value: {},
      observer: function (val) {
        this.setData({
          _changeMallData: val
        })
      }
    }

  },

  /**
   * 组件的初始数据
   */
  data: {
    _changeMallData: {},
    isShowModal: false,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //切换商场确认
    confirmCallBack: function () {
      let that = this;
      that.setData({
        isShowModal: false,
      })
      let mid = that.data._changeMallData.nearby.nearbyLocation.MallId
      getApp().setMallId(mid)
      common.setCookie('selectMallId', mid)
      that.triggerEvent("AcceptLoacationCallBack")
    },
    //切换商场取消
    cancelCallBack: function () {
      let that = this;
      that.setData({
        isShowModal: false,
      })
    },
    

  }
})
