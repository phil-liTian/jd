// views/park/components/ORModal/ORModal.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function(newVal, oldVal) {
        this.changeShow(newVal);
      }
    },
    minu: {
      type: Number,
      value: 15,
      observer: function (newVal, oldVal) {
        this.setData({
          _minu: newVal
        });
      }
    },
    move: {
      type: Boolean,
      value: false,
      observer: function (newVal, oldVal) {
        this.setData({
          _move: newVal
        });
        if(newVal){
          this.moveStart();
        }
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _minu: 15,
    _move: false,
    _msg: '正在获取支付结果',
    _tip:'提示：关闭页面后可在缴费中查看结果'
  },
  lifetimes: {
    created() {
     
    }
  },
  /**
   * 组件的方法列表
   */
  methods: {
    changeShow(val) {
      this.setData({
        _isShow: val
      })
    },
    moveStart(){
      const curHandle = this;
      setTimeout(() => {
        curHandle.setData({
          _msg: '正在获取支付结果',
          _tip: '提示：请在缴费后' + curHandle.data._minu + '分钟内离场'
        });
      }, 3000);
      setTimeout(() => {
        curHandle.setData({
          _msg: '正在完成缴费',
          _tip: '提示：请在缴费后' + curHandle.data._minu + '分钟内离场'
        });
      }, 5000);
      setTimeout(() => {
        curHandle.setData({
          _msg: '正在通知停车场结果',
          _tip: '提示：请在缴费后' + curHandle.data._minu + '分钟内离场'
        });
      }, 8000);
    }
  }
})