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
    imageOptions: {
      type: Object,
      value: {},
    },
    folder: {
      type: String,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    showError: false,
    localSrc: '',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    srcChange(value) {
      const { imageOptions, folder } = this.properties
      this.setData({
        localSrc: dealWidthImage(value, {
          ...(imageOptions || {}),
          folder: folder || imageOptions.folder,
        }),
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
