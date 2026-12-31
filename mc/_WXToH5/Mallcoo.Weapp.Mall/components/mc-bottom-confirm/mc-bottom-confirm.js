// components/mc-bind-phone/mc-bind-phone.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow:{
      type: Boolean,
      default: false,
      observer: function (val) {
        console.log('监听');
        this.setData({
          status:val
        })
      },
    },
    conTitle:{
      type:String,
      value:null,
      observer:function(val){
        this.setData({
          title:val
        })
      }
    },
    conContext:{
      type:String,
      value:null,
      observer:function(val){
        this.setData({
          context:val
        })
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    status:false,
    title:null,
    context:'需要绑定您的手机号后才能继续'
  },

  /**
   * 组件的方法列表
   */
  methods: {
    close () {
      this.setData({
        status:false
      })
      this.triggerEvent("close");
    },
    btnOK:function(){
      this.triggerEvent('btnOK')
    }
  }
})
