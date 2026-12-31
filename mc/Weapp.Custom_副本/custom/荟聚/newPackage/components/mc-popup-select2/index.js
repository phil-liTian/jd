Component({
  options: {
    multipleSlots: true, // 在组件定义时的选项中启用多slot支持
  },
  /**
   * 组件的属性列表
   */
  properties: {
    showClose: {
      type: Boolean,
      value: true,
    },
    isShow: {
      type: Boolean,
      value: false,
    },
    title: {
      type: String,
      value: '提示标题',
    },
    unit: {
      type: String,
      value: '提示标题',
    },
    options: {
      type: Array,
      value: [],
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    value: -1,
  },
  /**
   * 组件的方法列表
   */
  methods: {
  
    endHandler () {
      this.setData({
        disabled: false,
      })
    },
    bindChange ({ currentTarget: { dataset: { value } } }) {
      this.setData({
        value: value,
      })
      this.triggerEvent('change', {value})
    },
  },
})
