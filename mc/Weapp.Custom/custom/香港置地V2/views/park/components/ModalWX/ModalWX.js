// components/ModalWX/ModalWX.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    authList: {
      type: Array,
      value: [],
      observer: function (newVal, oldVal) {
        this.setData({
          _authList: newVal || []
        })
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
      _authList:[]
  },

  /**
   * 组件的方法列表
   */
  methods: {

  }
})
