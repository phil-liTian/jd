// components/mc-popgift/mc-poparch.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    showPopArch: { //显示弹窗
      type: Boolean,
      value: false,
      observer: function (newVal) {
        this.setData({
          hiddenMask: newVal,
          hiddenPop: newVal,
        })
      }
    },
    showLoading: { //显示弹窗
      type: Boolean,
      value: false,
      observer:function(newVal){
          this.loading(newVal);
      }
    },
    type:{
      type:Number,
      value:-1,
      observer:function(newVal){
        this.setType(newVal);
      }
    },
    errMsg:{
      type: String,
      vaule:'',
      observer:function(newVal){
        this.setData({
          _errMsg: newVal
        });
      }
    },
    hiddenMask: {
      type: Boolean,
      value: false
    },
    hiddenPop: {
      type: Boolean,
      value: false
    },
    data:{
      type: JSON,
      value:{},
      observer:function(newVal){
        this.setData({
          _dataInfo: newVal
        })
      }
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    hiddenMask: false,
    hiddenPop: false,
    _isLoading: false,
    _type: -1,//默认为-1，1为成功，0为失败,2为失败（电子印章sdk检测有误）
    _sec: 3,
    _secDef: 3,
    _errMsg:'',
    _dataInfo:{
      _pic: '',
      _vCode:'',
      _title:''
    },
    timer_i: null,//定时器
  },

  /**
   * 组件的方法列表
   */
  methods: {
    loading(val){
      this.setData({
        _isLoading: val
      })
    },
    setType(val){
      if(this.data.timer_i){
        clearInterval(this.data.timer_i);
      }
      this.setData({
        _type: val
      })
      
      if(val == 1 || val == 0 || val == 2){
        let i = this.data._secDef - 1;
        this.setData({
          _sec: this.data._secDef
        });
        this.data.timer_i = setInterval(() => {
          if (i == 0) {
            clearInterval(this.data.timer_i);
            this.setData({
              _type: -1,
              _sec: this.data._secDef
            });
            this.triggerEvent('cbResult', { val: val});
            return;
          }
          this.setData({
            _sec: i
          })
          i -= 1;
        }, 1000)
      }
    },
    failtap(e){
      if (this.data.timer_i) {
        clearInterval(this.data.timer_i);
      }
      this.setData({
        _type: -1,
        _sec: this.data._secDef
      });
      this.triggerEvent('cbResult', { val: 0 });
    },
    closePopArch: function () {
      var self = this;
      self.setData({
        hiddenMask: false,
        hiddenPop: false
      })
      self.triggerEvent('btnClose');
    }, //阻止滚动的空函数
    preventTouchMove() { },
  }
})