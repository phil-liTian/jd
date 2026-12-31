const common = require("../../../utils/common.js");
Component({
  /**
   * 组件的属性列表
   */
  options: {
    multipleSlots: true // 在组件定义时的选项中启用多slot支持
  },
  properties: {
    showPop: { //显示弹窗
      type: Boolean,
      value: false
    },
    PayAmount:{
      type:String,
      value:''
    },
    hiddenMask: { //是否隐藏蒙层
      type: Boolean,
      value: false
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    pwdVal: '',  //输入的密码
    payFocus: true, //文本框焦点
  },

  /**
   * 组件的方法列表
   */
  methods: {
    getFocus: function(){
      this.setData({ payFocus: true });
    },
    inputPwd (e) {
      this.setData({ pwdVal: e.detail.value });
      if (e.detail.value.length >= 6){
        this.hidePayLayer();
      }
    },
    goPwd () {
      const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/deposit/editpwd`
      common.goRoutePage(url)
    },
    hidePayLayer () {
      var val = this.data.pwdVal;
      this.setData({
        payFocus:false,
        pwdVal:''
      })
      console.log('val',val)
      this.triggerEvent('btnevent',val)
    },
    closepal () {
      this.triggerEvent('btnevent')
    },
    activeEvent: function() {
      this.triggerEvent('btnevent')
    },
    stopPageScroll() {
      return
    }
  }
})