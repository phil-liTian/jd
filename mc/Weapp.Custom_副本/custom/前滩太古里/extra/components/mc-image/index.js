// views/12/index.js
import { dealWidthImage } from '../../extraUtils/extraUtils'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    imageOptions: {
      type: Object,
      value: {},
    },
    folder: {
      type: String,
    },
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
    defaultSrc: {
      type: String,
    },
    borderRadius: {
      type: String,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    showError: false,
    localSrc: '',
    loading: false,
  },
  ready () {},
  /**
   * 组件的方法列表
   */
  methods: {
    srcChange (value) {
      const { folder, imageOptions } = this.properties
      this.setData({
        loading: true,
        localSrc: dealWidthImage(value, {
          ...imageOptions,
          folder: folder || imageOptions.folder,
        }),
      })
    },
    errorHandler () {
      this.setData({
        showError: true,
        loading: false,
      })
    },
    bindload (e) {
      this.triggerEvent('load', e.detail)
      this.setData({
        loading: false,
      })
    },
  },
})
