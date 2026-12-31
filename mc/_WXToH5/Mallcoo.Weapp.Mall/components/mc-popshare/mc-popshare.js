// components/mc-popshare.js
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
          _bottom: (!newVal ? "-100%" : "0px")
        })
      }
    },
    isfriend: {
      type: Boolean,
      value: true,

      observer: function (newVal1) {
        this.setData({
          _isfriend: newVal1,
        })
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _bottom: "-100%",
    _isfriend:true,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //关闭弹框
    closepal() {
      this.setData({
        _isShow: false,
        _bottom: "-100%",
      });
      this.triggerEvent("closeCB");
    },
    shareFriends() {
      this.triggerEvent("sharePoster");
    },
    stopPageScroll(){
      return
    }
  }
})
