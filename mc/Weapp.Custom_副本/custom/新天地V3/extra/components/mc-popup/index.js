import commonBehavior from '../commonBehavior'
// components/mc-poppay/mc-poppay.js

Component({
  behaviors: [commonBehavior],
  options: {
    multipleSlots: true, // 在组件定义时的选项中启用多slot支持
  },
  externalClasses: ['panel-class', 'title-class'],
  /**
   * 组件的属性列表
   */
  properties: {
    showTitle: {
      type: Boolean,
      value: true,
    },
    maskTapClose: {
      type: Boolean,
      value: false,
    },
    maxHeight: {
      type: Boolean,
      value: true,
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
          // this.animate('.mask', [{ opacity: 0 }, { opacity: 1 }], 300)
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
        this.closepal()
      }
    },
    getBottom () {
      const { bottom } = this.properties
      if (bottom === 'center') {
        return '0;right:0;top:0;left:0;margin: auto;'
      }
      return bottom || '0'
    },
    //关闭弹框
    closepal () {
      this.setData({
        _bottom: '-200%;top:unset;',
      })
      this.animate('.mask', [{ opacity: 1 }, { opacity: 0 }], 300, () => {
        this.setData({
          _isShow: false,
        })
        this.clearAnimation('.mask')
      })
      this.triggerEvent('closePopup', false)
    },
  },
})
