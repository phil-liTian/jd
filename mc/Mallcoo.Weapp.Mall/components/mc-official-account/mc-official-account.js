// components/mc-official-account/mc-official-account.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {

  },

  /**
   * 组件的初始数据
   */
  data: {
    isShow: true
  },

  /**
   * 组件的方法列表
   */
  methods: {
    closeOfficialAccount: function(){
      this.setData({
        isShow: false
      })
    }
  }
})
