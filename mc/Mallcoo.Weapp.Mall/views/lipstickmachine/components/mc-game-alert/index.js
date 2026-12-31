Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        if (newVal) {
          this._showDialog();
        } else {
          this._hideDialog();
        }
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: true,
  },
  /**
   * 组件的方法列表
   */
  methods: {
    preventTouchMove() {
      //空函数，阻止页面滚动
    },
    //隐藏弹窗
    _hideDialog() {
      this.setData({
        _isShow: false
      })
    },
    //显示弹窗
    _showDialog() {
      this.setData({
        _isShow: true
      })
    }
  }
})