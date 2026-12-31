// components/LXModalPark/LXModalPark.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function(newVal) {
        this._setShow(newVal);
      }
    },
    title: {
      type: String,
      value: '',
      observer: function (newVal) {
        this._setTitle(newVal);
      }
    },
    nowNum: {
      type: Number,
      value: 1,
      observer: function(newVal) {
        this._setPer();
      }
    },
    totalNum: {
      type: Number,
      value: 1,
      observer: function(newVal) {
        this._setPer();
      }
    },
    modalType: {
      type: Number,
      value: 1,
      observer: function(newVal){
        // this._setType(newVal);
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _modalType: 1,
    _perWidth: 0,
    _title: ''
  },

  /**
   * 组件的方法列表
   */
  methods: {
    preventTouchMove() {
      //空函数，阻止页面滚动
    },
    _setType(val){
      this.setData({
        _modalType: val
      })
    },
    _setTitle(val) {
      this.setData({
        _title: val
      });
    },
    _setShow(val) {
      this.setData({
        _isShow: val
      });
    },
    _hideDialog() {
      this.setData({
        _isShow: false
      })
    },
    btnCancel(e) {
      this.triggerEvent("cancelCallBack");
      this._hideDialog();
    },
    btnConfirm(e) {
      this.triggerEvent("confirmCallBack");
      this._hideDialog();
    },
    _setPer() {
      let pro = this.properties;
      let curCount = pro.nowNum,
        Count = pro.totalNum;
      let per = 0;
      if (Count != 0) {
        per = curCount * 100 / Count;
      }
      if (per > 100){
        per = 100;
      }
      this.setData({
        _perWidth: per
      });
    }
  }
})