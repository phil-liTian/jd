const common = require("../../utils/common");

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // API 动态标题可单独使用默认字体，不影响按钮字体。
    titleDefaultFont: {
      type: Boolean,
      value: false,
    },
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
    isCTBold: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        this.setData({
          _isCTBold: newVal
        })
      }
    },
    //是否显示标题
    isShowTitle: {
      type: Boolean,
      value: true
    },
    modalType: {
      type: String,
      value: 'normal', //normal , customCon , customTC, customQuan
      observer: function (newVal) {
        let val = "normal";
        if (newVal == "normal" || newVal == "customCon" || newVal == "customTC" || newVal == "customQuan" || newVal == "customQuan1" || newVal == "customToast" || newVal == "storedCard" || newVal == 'interModal') {
          val = newVal;
        }
        this._setModalType(val);
      }
    },
    title: {
      type: String,
      value: "提示标题"
    },
    content: {
      type: String,
      value: "提示内容"
    },
    promptIcon: {
      type: String,
      value: "https://i1.mallcoo.cn/sp_mall/81e5f83d-3cd0-4b45-97c5-1cdf8aa407a1.png"
    },
    btnType: { //按钮个数，最多2个。1个按钮传1.
      type: [Number, String],
      value: 2,
      observer: function (newVal) {
        this._setHasCancel((newVal > 1 ? true : false));
      }
    },
    //是否点击蒙屏取消
    isShowMaskCancel: {
      type: Boolean,
      value: true
    },
    cancelText: {
      type: String,
      value: "取消"
    },
    confirmText: {
      type: String,
      value: "确定"
    },
    hasBtn: {
      type: Boolean,
      value: true,
      observer: function (newVal, oldVal) {
        this.setData({
          _hasBtn: newVal
        })
      }
    },
    isShare: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        this.setData({
          _isShare: newVal
        })
      }
    },
    useRichText: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        this.setData({
          _useRichText: newVal
        })
      }
    },
    //黑白主题
    IsGrayTheme: {
      type: String,
      value: ''
    },
    confirmbtnDisable:{
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        this.setData({
          _confirmbtnDisable: newVal
        })
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _isShare: false,//固底是不是分享按钮
    _modalType: 'normal',
    _hasCancel: true,
    _isShowTit: true,
    _isCTBold: false,
    _hasBtn: true,
    _useRichText: false,
    _confirmbtnDisable:false
  },
  options: {
    multipleSlots: true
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
        _isShowTit: true
      })
    },
    _hideTitle() {
      this.setData({
        _isShowTit: false
      })
    },
    _showDialog() {
      this.setData({
        _isShow: true
      })

    },
    _hideDialog() {
      this.setData({
        _isShow: false,
        isShow: false
      })
    },
    _setModalType(val) {
      this.setData({
        _modalType: val
      })
    },
    _setHasCancel(val) {
      this.setData({
        _hasCancel: val
      });
    },
    btnclose() {
      this.triggerEvent("closeCallBack");
      this.setData({
        isShow: false
      });
    },
    btnCancel(e) {
      this.triggerEvent("cancelCallBack");
      this.setData({
        isShow: false
      });
    },
    btnConfirm(e) {
      if(this.data._confirmbtnDisable) return
      this.triggerEvent("confirmCallBack");
      this.setData({
        isShow: false
      });
    },
    maskCancel() {
      if (this.data.isShowMaskCancel) {
        this.triggerEvent("cancelCallBack");
        this.setData({
          isShow: false
        });
      }
    }
  }
})
