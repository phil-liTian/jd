// views/12/index.js
import { setContentAnimate } from './animate'
Component({
  options: {
    addGlobalClass: true,
    multipleSlots: true, // 在组件定义时的选项中启用多slot支持
  },
  /**
   * 组件的属性列表
   */
  properties: {
    showSlot: {
      type: Boolean,
      value: false,
    },
    buttonType: {
      type: String,
    },
    /* 折叠按钮样式 */
    btnType: {
      type: String,
    },
    titleColor: {
      type: String,
    },
    item: {
      type: Object,
      value: {},
    },
    titleWeight: {
      type: String,
    },
    iconWidth: {
      type: String,
    },
    buttonBackground: {
      type: String,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    isOpen: false,
    isMounted: false,
  },
  ready() {
    this.data.isMounted = true
  },
  /**
   * 组件的方法列表
   */
  methods: {
    showContent() {
      setContentAnimate(this, !this.data.isOpen, this.data.isMounted)

      this.setData({
        isOpen: !this.data.isOpen,
      })
      if (this.data.isOpen) {
        this.triggerEvent('open', this.properties.item)
      }
    },
  },
})
