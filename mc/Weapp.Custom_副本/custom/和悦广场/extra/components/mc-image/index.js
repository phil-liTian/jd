// views/12/index.js
import { dealWidthImage } from '../../extraUtils/extraUtils'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    showMenuByLongpress: {
      type: Boolean,
    },
    previewList: {
      type: Array,
    },
    /* 预览 */
    preview: {
      type: Boolean,
      value: false,
    },
    imageOptions: {
      type: Object,
      value: {},
    },
    folder: {
      type: String,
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
    borderRadius: {
      type: String,
      value: '',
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
  /**
   * 组件的方法列表
   */
  methods: {
    imgPreview () {
      const { localSrc } = this.data
      const { preview, previewList, folder, imageOptions } = this.properties
      if (!preview) {
        return
      }
      wx.previewImage({
        current: localSrc, // 当前显示图片的 http 链接
        urls: previewList?.map(n =>
          dealWidthImage(n, {
            ...imageOptions,
            folder: folder || imageOptions.folder,
          })
        ), // 需要预览的图片 http 链接列表
      })
    },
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
