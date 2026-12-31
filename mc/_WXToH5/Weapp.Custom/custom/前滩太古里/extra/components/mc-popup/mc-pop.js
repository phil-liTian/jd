Component({
  /**
   * 组件的属性列表
   */
  properties: {
    showPopup: {
      type: Boolean,
      value: false,
    },
    style: {
      type: String,
      value: '',
    },
  },
  externalClasses: ['popup-class', 'mask-class'],
  /**
   * 组件的初始数据
   */
  data: {
    flag: true,
    bgOpacity: 0,
    wrapAnimate: 'wrapAnimate',
    popupAnimate: 'popupAnimate',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    hidePopup() {
      this.triggerEvent('hide')
    },
  },
})
