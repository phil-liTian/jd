// components/mc-poppay/mc-poppay.js

Component({
  options: {
    multipleSlots: true, // 在组件定义时的选项中启用多slot支持
  },
  externalClasses: ['panel-class', 'title-class','mask-class', 'safe-bottom-class'],
  /**
   * 组件的属性列表
   */
  properties: {
    showMask: {
      type: Boolean,
      value: true,
    },
    panelStyle: {
      type: String,
      value: '',
    },
    maskTapClose: {
      type: Boolean,
      value: false,
    },
    showSafeBottom: {
      type: Boolean,
      value: true,
    },
    maxHeight: {
      type: String,
      value: '70vh',
    },
    showClose: {
      type: Boolean,
      value: true,
    },
    isShow: {
      type: Boolean,
      value: false,
      observer (newVal) {
        this.setData({
          _bottom: !newVal ? '-200%;top:unset;' : this.getBottom(),
        })
        if (!newVal) {
          this.animate('.mask', [{ opacity: 1 }, { opacity: 0 }], 300, () => {
            this.setData({
              _isShow: false,
            })
            this.clearAnimation('.mask')
          })
          return
        }
        if (newVal) {
          this.setData({
            _isShow: true,
          })
          this.data.promise = new Promise((resolve, reject) => {
            this.data.promiseResolve = resolve
            this.data.promiseReject = reject
          })
          this.data.promise.catch((res) => { 
            console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
          })
        }
      },
    },
    title: {
      type: String,
      value: '提示标题',
    },
    bottom: {
      type: String,
      Value: '0',
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _bottom: '-200%;top:unset;',
    ispopshow: true,
    showMask: true,
  },
  /**
   * 组件的方法列表
   */
  methods: {
    stopPageScroll () {},
    tapMask () {
      if (this.properties.maskTapClose) {
        this.cancelHandler()
      }
    },
    getBottom () {
      const { bottom } = this.properties
      if (bottom === 'center') {
        return '0;right:0;top:0;left:0;margin: auto;'
      }
      return bottom || '0'
    },
    // 关闭弹框
    cancelHandler (...arg) {
      this.setData({
        _bottom: '-200%;top:unset;',
      })
      const { showMask } = this.data
      if (showMask) {
        this.animate('.mask', [{ opacity: 1 }, { opacity: 0 }], 300, () => {
          this.setData({
            _isShow: false,
          })
          this.clearAnimation('.mask')
        })
      } else { 
        this.setData({
          _isShow: false,
        })
      }
      this.data.promiseReject?.(...arg)
      this.data.promiseReject = null
      this.data.promiseResolve = null
      this.triggerEvent('close', false)
    },
    confirmHandler (...rest){
      this.data.promiseResolve?.(...rest)
      this.cancelHandler()
    },
    loadMore () {
      this.triggerEvent('loadMore')
    },
  },
})
