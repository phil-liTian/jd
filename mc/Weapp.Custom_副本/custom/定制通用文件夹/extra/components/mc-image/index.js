// views/12/index.js
import { dealWidthImage } from '../../extraUtils/extraUtils'

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    noLazyLoad: {
      type: Boolean,
    },
    previewList: {
      type: [Array, String],
    },
    imageOptions: {
      type: [Object, undefined],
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
    borderRadius: {
      type: String,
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
      let { previewList, imageOptions } = this.properties
     
      if(typeof previewList === 'string') {
        previewList = [previewList]
      }
      if(!imageOptions) {
        imageOptions = {}
      }
      if (!previewList?.length) {
        return
      }
      wx.previewImage({
        current: localSrc, // 当前显示图片的 http 链接
        urls: previewList?.map(n => this.dealWidthImage( n.filePath || n)), // 需要预览的图片 http 链接列表
      })
    },
    srcChange (value) {
      this.setData({
        loading: true,
        localSrc: this.dealWidthImage( value),
      })
    },
    dealWidthImage (value) {
      let { folder, imageOptions } = this.properties
      if(!imageOptions) {
        imageOptions = {}
      }
      if(/^http/.test(value)) {
        // http:// 强制升级为 https://
        return value.replace(/^http:\/\//, 'https://')
      }
      return dealWidthImage(value, {
        ...imageOptions,
        quality: imageOptions?.quality || 100,
        folder: folder || imageOptions?.folder,
      })
    },
    errorHandler (e) {
      this.setData({
        showError: true,
        loading: false,
      })
      this.triggerEvent('error', e.detail)
    },
    bindload (e) {
      this.triggerEvent('load', e.detail)
      this.setData({
        loading: false,
      })
    },
  },
})
