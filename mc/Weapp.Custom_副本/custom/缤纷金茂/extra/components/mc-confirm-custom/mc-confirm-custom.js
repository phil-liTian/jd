Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function(newVal, oldVal) {
        if (newVal) {
          this._showDialog()
        } else {
          this._hideDialog()
        }
      },
    },
    isCTBold: {
      type: Boolean,
      value: false,
      observer: function(newVal, oldVal) {
        this.setData({
          _isCTBold: newVal,
        })
      },
    },
    //是否显示标题
    isShowTitle: {
      type: Boolean,
      value: true,
      observer: function(newVal) {
        if(newVal){
          this._showTitle();
        }else{
          this._hideTitle();
        }
      },
    },
    modalType: {
      type: String,
      value: 'normal', //normal , customCon , customTC, customQuan
      observer: function(newVal) {
        let val = 'normal'
        if (newVal == 'normal' || newVal == 'customCon' || newVal == 'customTC' || newVal == 'customQuan') {
          val = newVal
        }
        this._setModalType(val)
      },
    },
    title: {
      type: String,
      value: '提示标题',
      observer: function(newVal) {
        this._setHasCancel(newVal > 1 ? true : false)
      },
    },
    content: {
      type: String,
      value: '提示内容',
    },
    btnType: {
      //按钮个数，最多2个。1个按钮传1.
      type: Number,
      value: 2,
      observer: function(newVal) {
        if (newVal.length <= 0) {
          this._hideTitle()
        }
      },
    },
    cancelText: {
      type: String,
      value: '取消',
    },
    cancelBtnStyle: {
      type: String,
      value: '',
    },
    confirmText: {
      type: String,
      value: '确定',
    },
    confirmBtnStyle: {
      type: String,
      value: '',
    },
    confirmBtnOpenType: {
      type: String,
      value: '',
    },
    hasBtn: {
      type: Boolean,
      value: true,
      observer: function(newVal, oldVal) {
        this.setData({
          _hasBtn: newVal,
        })
      },
    },
    modalDialogStyle: {
      type: String,
      value: '',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _modalType: 'normal',
    _hasCancel: true,
    _isShowTit: true,
    _isCTBold: false,
    _hasBtn: true,
  },
  options: {
    multipleSlots: true,
  },
  /**
   * 组件的方法列表
   */
  methods: {
    preventTouchMove() {
      //空函数，阻止页面滚动
    },
    _showTitle() {
      this.setData({
        _isShowTit: true,
      })
    },
    _hideTitle() {
      this.setData({
        _isShowTit: false,
      })
    },
    _showDialog() {
      this.setData({
        _isShow: true,
      })
    },
    _hideDialog() {
      this.setData({
        _isShow: false,
      })
    },
    _setModalType(val) {
      this.setData({
        _modalType: val,
      })
    },
    _setHasCancel(val) {
      this.setData({
        _hasCancel: val,
      })
    },
    btnCancel(e) {
      this.triggerEvent('cancelCallBack')
      this.setData({
        isShow: false,
      })
    },
    btnConfirm(e) {
      this.triggerEvent('confirmCallBack')
      this.setData({
        isShow: false,
      })
    },
  },
})
