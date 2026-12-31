const common = require('../../../utils/common')

Component({
  externalClasses: ['modal-btn-confirm-custom', 'modal-dialog-class', 'modal-btn-cancel-class', 'modal-title-class', 'modal-btn-confirm-class'],
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function (newVal) {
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
      observer: function (newVal, oldVal) {
        this.setData({
          _isCTBold: newVal,
        })
      },
    },
    // 是否显示标题
    isShowTitle: {
      type: Boolean,
      value: true,
    },
    modalType: {
      type: String,
      value: 'normal', // normal , customCon , customTC, customQuan
      observer: function (newVal) {
        let val = 'normal'
        if (
          newVal == 'normal' ||
          newVal == 'customCon' ||
          newVal == 'customTC' ||
          newVal == 'customQuan' ||
          newVal == 'customQuan1' ||
          newVal == 'customToast'
        ) {
          val = newVal
        }
        this._setModalType(val)
      },
    },
    title: {
      type: String,
      value: '提示标题',
    },
    content: {
      type: String,
      value: '提示内容',
    },
    btnType: {
      // 按钮个数，最多2个。1个按钮传1.
      type: [Number, String],
      value: 2,
      observer: function (newVal) {
        this._setHasCancel(newVal > 1 ? true : false)
      },
    },
    // 是否点击蒙屏取消
    isShowMaskCancel: {
      type: Boolean,
      value: true,
    },
    cancelText: {
      type: String,
      value: '取消',
    },
    confirmText: {
      type: String,
      value: '确定',
    },
    hasBtn: {
      type: Boolean,
      value: true,
      observer: function (newVal) {
        this.setData({
          _hasBtn: newVal,
        })
      },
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
    preventTouchMove () {
      // 空函数，阻止页面滚动
    },
    _showTitle () {
      this.setData({
        _isShowTit: true,
      })
    },
    _hideTitle () {
      this.setData({
        _isShowTit: false,
      })
    },
    _showDialog () {
      this.data.promise = new Promise((resolve,reject) => {
        this.data.promiseResolve = resolve
        this.data.promiseReject = reject
      })
      this.data?.promise?.catch?.(res => { 
        console.log(res)
      }) 
      this.setData({
        _isShow: true,
      })
    },
    _hideDialog () {
      this.setData({
        _isShow: false,
        isShow: false,
      })
    },
    _setModalType (val) {
      this.setData({
        _modalType: val,
      })
    },
    _setHasCancel (val) {
      this.setData({
        _hasCancel: val,
      })
    },
    btnCancel (...arg) {
      this.triggerEvent('cancelCallBack')
      this.setData({
        isShow: false,
        _isShow: false,
      })
      this.data.promiseReject?.(...arg)
      this.data.promiseReject = null
      this.data.promiseResolve = null
    },
    btnConfirm (...rest) {
      this.data.promiseResolve?.(...rest)
      this.data.promiseReject = null
      this.data.promiseResolve = null
      this.triggerEvent('confirmCallBack')
      this.setData({
        isShow: false,
      })
    },
    maskCancel () {
      if (this.data.isShowMaskCancel) {
        this.btnCancel()
      }
    },
  },
})
