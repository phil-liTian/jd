Component({
  options: {
    multipleSlots: true, // 在组件定义时的选项中启用多slot支持
  },
  externalClasses: ['title-class','panel-class'],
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
      value: '',
    },
    options: {
      type: Array,
      value: [],
      observer (value) { 
        this.setData({
          localValue: value?.map(n => typeof n !== 'object' ? n : n.label),
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    value: 0,
  },
  /**
   * 组件的方法列表
   */
  methods: {
    confirmHandler () {
      this.triggerEvent('change', {
        value: this.data.value,
      })
      this.triggerEvent('closePopup', false)

    },
    startHandler () {
      this.setData({
        disabled: true,
      })
    },
    endHandler () {
      this.setData({
        disabled: false,
      })
    },
    bindChange ({ detail: { value } }) {
      this.setData({
        value: value[0],
      })
    },
    closePopup () {
      this.triggerEvent('closePopup', false)
    },
   
  },
})
