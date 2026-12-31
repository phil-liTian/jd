// views/12/index.js
import { dealWidthImage } from '../../extraUtils/extraUtils'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    src: {
      type: String,
      observer: 'srcChange',
    },
    mode: {
      type: String,
      value: 'aspectFill',
    },
    height: {
      type: String,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    showError: false,
    localSrc: 'https://res.mallcoo.net/img/noimage1.png',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    srcChange(value) {
      this.setData({
        localSrc: dealWidthImage(value),
      })
    },
    errorHandler() {
      this.setData({
        showError: true,
      })
    },
    bindload(e) {
      this.triggerEvent('load', e.detail)
    },
  },
})
