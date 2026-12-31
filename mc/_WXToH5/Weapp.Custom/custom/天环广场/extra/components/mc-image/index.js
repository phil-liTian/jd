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
      value: '_row',
    },
    src: {
      type: null,
      observer: 'srcChange',
      optionalTypes: [String],
      value: '',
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
      value: 'https://res.mallcoo.net/img/noimage1.png',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    showError: false,
    localSrc: 'https://res.mallcoo.net/img/noimage1.png',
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
