// components/mc-resulttip/mc-resulttip.js
Component({
  externalClasses: ['mc-onebtn'],
  options: {
    multipleSlots: true // 在组件定义时的选项中启用多slot支持
  },
  /**
   * 组件的属性列表
   */
  properties: {
    isCustomSlot: {  //是否为用户自定义slot按钮
      type: Boolean,
      value: false
    },
    btnCount: {  //展示的按钮个数
      type: Number,
      value: 2
    },
     //icon类型, 成功：success ,失败: warn
    iconType: {  
      type:String,
      value:'success'
    },
    iconColor: { //icon颜色, 成功：#45bb44, 失败：#fd6a5f
      type: String,
      value: '#fafafa'
    },
    iconSize: {  //icon大小
      type: Number,
      value: 64
    },
    statusText: { //一级提示文案
      type: String,
      value: ''
    },
    describeText: { //二级提示文案
      type: String,
      value: ''
    },
    defaultBtnText: { //按钮文案1
      type: String,
      value: ''
    },
    primaryBtnText: { //按钮文案2
      type: String,
      value: ''
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    windowHeight:'',
    navigationBarHeight:(getApp().globalData.statusBarHeight + 44)
  },
  ready() {
    let _this = this;
    wx.getSystemInfo({
      success: function (res) {
        _this.setData({
          windowHeight: res.windowHeight - _this.data.navigationBarHeight
        })
      },
    })
  },
  /**
   * 组件的方法列表
   */
  methods: {
    defaultBtnClick: function(){
      this.triggerEvent('defaultevent');
    },
    primaryBtnClick: function(){
      this.triggerEvent('primaryevent');
    },
  }
})
