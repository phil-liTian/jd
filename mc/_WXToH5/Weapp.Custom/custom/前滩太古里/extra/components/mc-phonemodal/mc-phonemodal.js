// views/park/components/PhoneModal/PhoneModal.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow :{
      type: Boolean,
      value: false,
      observer : function(newVal){
        this._oprate(newVal);
      }
    },
    phone:{
      type: String,
      value: '',
      observer: function(newVal){
        let newPone =[];
        if(newVal != ''){
          newPone = newVal.split(',');
        }
        this.setData({
          phoneList: newPone
        })
      }
    },
    isIphoneX:{
      type: Boolean,
      vale: false
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    isShowPhone: false,
    phoneList: [],
    isShowPanel: false
  },

  /**
   * 组件的方法列表
   */
  methods: {
    preventMove(){},
    _oprate(_isShow){ 
      this.setData({
        isShowPhone: _isShow,
        isShowPanel: _isShow
      });
    },
    closePhoneBox(e){
      this.setData({
        isShowPanel: false
      })
      setTimeout(()=>{
        this.triggerEvent("close");
      }, 250)
    },
    makePhoneCall(e) {
      wx.makePhoneCall({
        phoneNumber: e.currentTarget.dataset.num,
        success: function (res) { },
        fail: function (res) { },
        complete: function (res) { },
      });
    }
  }
})
