// views/12/index.js
import { dealWidthImage } from '../../extraUtils/extraUtils'
import { addImageWaiter } from '../../extraUtils/imageIdleQueue'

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
      value: 'https://i1.mallcoo.cn/sp_mall/86e6mb24-d0a1-44b8-9c02-516336da54e1.png',
    },
    loadingSrc: {
      type: String,
      value: 'https://i1.mallcoo.cn/sp_mall/8fe6med7-4281-4f17-9c19-58691f135772.png',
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
    showPlaceholder: false,
  },

  lifetimes: {
    /* created 先于属性 observer，安全初始化实例变量 */
    created () {
      this._pendingSrc = ''
      this._inViewport = false
      this._attached = false
    },
    attached () {
      this._attached = true
      this._unregisterWaiter = null
      /* src 可能在 attached 前就已赋值（observer 先于 attached），
       * 此时 observer 尚未建立，在此补建 */
      if (this._pendingSrc && !this.data.noLazyLoad && !this._inViewport) {
        this.setupLazyObserver()
        this.registerIdleWaiter()
      }
    },
    detached () {
      this.teardownLazyObserver()
      if (this._unregisterWaiter) {
        this._unregisterWaiter()
        this._unregisterWaiter = null
      }
    },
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
      if (this._placeholderTimer) {
        clearTimeout(this._placeholderTimer)
        this._placeholderTimer = null
      }
      if (!value) return
      const processedSrc = this.dealWidthImage(value)
      this._pendingSrc = processedSrc

      /* noLazyLoad 或已进入视口范围 → 立即加载；
       * 否则只展示占位图，等 IntersectionObserver 进入视口再赋 localSrc */
      if (this.data.noLazyLoad || this._inViewport) {
        this.doLoad(processedSrc)
      } else {
        this.setData({
          loading: true,
          showPlaceholder: true,
          showError: false,
        })
        /* createIntersectionObserver 依赖 DOM，attached 之后才能调用 */
        if (this._attached) {
          this.setupLazyObserver()
          this.registerIdleWaiter()
        }
      }
    },

    /* 真正赋 localSrc 触发图片下载 */
    doLoad (src) {
      /* 从空闲队列移除（无论谁触发 doLoad，都说明已开始加载） */
      if (this._unregisterWaiter) {
        this._unregisterWaiter()
        this._unregisterWaiter = null
      }
      this.setData({
        loading: true,
        showPlaceholder: true,
        showError: false,
        localSrc: src,
      })
    },

    /* IntersectionObserver：图片接近视口（提前 300px）才触发加载 */
    setupLazyObserver () {
      if (this._lazyObserver) return
      this._lazyObserver = this.createIntersectionObserver()
      this._lazyObserver
        .relativeToViewport({ bottom: 300 })
        .observe('.mc-image-wrap', (res) => {
          if (!res.intersectionRatio) return
          this._inViewport = true
          this.teardownLazyObserver()
          /* 从空闲队列移除（Observer 先触发就不走空闲预加载） */
          if (this._unregisterWaiter) {
            this._unregisterWaiter()
            this._unregisterWaiter = null
          }
          if (this._pendingSrc && !this.data.localSrc) {
            this.doLoad(this._pendingSrc)
          }
        })
    },

    /* 注册到空闲预加载队列：滚动停止 800ms 后按距离视口远近逐个加载 */
    registerIdleWaiter () {
      if (this._unregisterWaiter) return
      this._unregisterWaiter = addImageWaiter(this, () => {
        return new Promise(resolve => {
          this.createSelectorQuery()
            .select('.mc-image-wrap')
            .boundingClientRect(rect => {
              if (!rect) return resolve(Infinity)
              const { windowHeight } = wx.getWindowInfo()
              /* 距视口底部的距离：负值=已在视口内，正值=在下方 */
              const dist = rect.top - windowHeight
              resolve(dist < 0 ? 0 : dist)
            })
            .exec()
        })
      })
    },

    teardownLazyObserver () {
      if (this._lazyObserver) {
        this._lazyObserver.disconnect()
        this._lazyObserver = null
      }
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
      if (this._placeholderTimer) {
        clearTimeout(this._placeholderTimer)
        this._placeholderTimer = null
      }
      this.setData({
        showError: true,
        loading: false,
        showPlaceholder: false,
      })
      this.triggerEvent('error', e.detail)
    },
    bindload (e) {
      this.triggerEvent('load', e.detail)
      this.setData({
        loading: false,
      })
      this._placeholderTimer = setTimeout(() => {
        this.setData({
          showPlaceholder: false,
        })
        this._placeholderTimer = null
      }, 300)
    },
  },
})
