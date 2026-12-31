// views/park/components/invoice/invoice.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function (newVal) {
        this._setShow(newVal);
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    _setShow(val) {
      this.setData({
        _isShow: val
      });
    },
    btnTap(e) {
      this.triggerEvent("btnCallBack");
      //this._setShow(false);
    },
  }
})
