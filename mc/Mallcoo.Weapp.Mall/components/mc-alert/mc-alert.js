Component({
  /**
   * 组件的属性列表
   */
  externalClasses: ['sclass'],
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
    isShowToast: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        if (newVal) {
          this._showToast();
        } else {
          this._hideToast();
        }
      }
    },
    toastContent: {
      type: String,
      value: '',
      observer: function (newVal, oldVal) {
        if (newVal) {
          this.setData({
           _toastContent:newVal
         })
        }
      }
    },
    //黑白主题
    IsGrayTheme: {
      type: String,
      value: ''
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _isShowToast: false,
    _toastContent:''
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
    },
    _showToast() {
      this.setData({
        _isShowToast:true
      })
    },
    _hideToast() {
      this.setData({
        _isShowToast: false
      })
    }
  }
})