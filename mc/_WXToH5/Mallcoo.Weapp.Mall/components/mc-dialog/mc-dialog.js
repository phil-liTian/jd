// views/storedCard/component/mc_alertDialog/mc_alertDialog.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function(newVal, oldVal) {
        this.setData({
          _isShow: newVal,
        })
      },
    },
    content: {
      type: Object,
      value: '',
      observer: function(newVal, oldVal) {
        this.setData({
          _contentObj: { ...this.data._contentObj, ...newVal },
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _contentObj: {
      tit: '',
      subtit: '',
      cancleBtn: '取消', //为空时候不显示
      confirmBtn: '确认',
      isShowBottomBtn: true, //显示底部按钮
      isShowClose: true, //是否展示X 关闭
      backgroundcolor: '#fff',
      background: '',
      height: '764',
    },
    _isShow: false,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    preventTouchMove() {
      //空函数，阻止页面滚动
    },
    HandleClose() {
      this.setData({
        _isShow: false,
      })
      this.triggerEvent('HandleCanle')
    },
    handleConfirm() {
      // this.setData({
      //   _isShow: false
      // })
      this.triggerEvent('HandleConfirm')
    },
  },
})
