import common from '../../../../utils/common.js'

Component({
  options: {
    addGlobalClass: true,
  },
  /**
   * 组件的属性列表
   */
  properties: {
    name: {
      type: String,
      value: '',
    },
    placeholder: {
      type: String,
      value: '',
    },
    value: {
      type: [Number, String],
      value: '',
      observer: function (newVal, oldVal) {
        const { placeholder } = this.data
        if (newVal != oldVal) {
          this.setData({
            inputVal: newVal ? `${newVal}` : placeholder === '' ? '0' : '',
          })
        }
      }
    },
    scrolltop: {
      type: [Number, String],
      value: 0,
    },
    scrollheight: {
      type: [Number, String],
      value: getApp().globalData.windowHeight
    },
    maxnum: {
      type: [Number, String],
      value: 9999999.99
    },
    disabled: {
      type: Boolean,
      value: false,
    },
    readonly: {
      type: Boolean,
      value: false,
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    showKeyBoard: false,
    confirmName: '确定',
    keyData: [1, 2, 3, 4, 5, 6, 7, 8, 9, '.', 0, 'del'],
    inputVal: '',
    showCursor: false,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    setVal(val) {
      // 强制刷新值
      this.setData({
        inputVal: `${val}`
      })
    },
    show() {
      const { value } = this.data
      this.setData({
        showKeyBoard: true,
        inputVal: `${value || 0}`
      })
    },
    closeKeyBoard() {
      const { showKeyBoard } = this.data
      if (!showKeyBoard) return
      this.setData({
        showKeyBoard: false,
        showCursor: false,
      })
    },
    handleFocus() {
      const { readonly, name, showKeyBoard } = this.data
      if (readonly || showKeyBoard) return
      this.setData({
        showCursor: true,
      })
      this.show()
      this.triggerEvent('focus', { name })
      this.calcKeyboardPosition(true)
    },
    handleInput(e) {
      const { inputVal, disabled, name, maxnum } = this.data
      let v = e.currentTarget.dataset.value
      let result = ''

      if (disabled) return
      if (
        (inputVal.indexOf('.') !== -1 && inputVal.split('.')[1].length == 2) ||
        (inputVal.indexOf('.') !== -1 && v === '.') ||
        Number(inputVal.concat(v)) > maxnum
      )
        return

      if (inputVal === '' && v === '.') v = '0.'
      if (inputVal === '0' && v !== '.') {
        result = v + ''
      } else {
        result = inputVal.concat(v)
      }
      this.setData({
        inputVal: result,
      })
      this.triggerEvent('input', { name, value: result })
    },
    handleDel() {
      const { inputVal, disabled, name } = this.data
      const index = inputVal.indexOf('.')
      let v = ''

      if (disabled || inputVal === '0') return
      if (index != -1) {
        v = inputVal.slice(0, index)
      } else {
        v = inputVal.slice(0, inputVal.length - 1)
      }
      if (v === '') v = '0'
      this.setData({
        inputVal: v,
      })
      this.triggerEvent('input', { name, value: v })
    },
    handleConfirm() {
      this.handleBlur()
      this.calcKeyboardPosition(false)
    },
    handleBlur(){
      const { name, inputVal, placeholder, showKeyBoard } = this.data
      const v = Number(inputVal)
      if (!showKeyBoard) return

      if (v === 0) {
        this.setData({
          inputVal: placeholder === '' ? `${v}` : ''
        })
      } else {
        this.setData({
          inputVal: `${v}`
        })
      }
      this.closeKeyBoard()
      this.triggerEvent('confirm', { name, value: v })
    },
    calcKeyboardPosition(isShow) {
      if (isShow) {
        const { scrollheight, scrolltop } = this.data
        wx.createSelectorQuery().in(this).select('#keyboardbox').boundingClientRect((res) => {
          const res1 = res
          wx.createSelectorQuery().in(this).select('#inputbox').boundingClientRect((res) => {
            const res2 = res
            const distance = scrollheight - res2.top - res2.height
            let bottom = 0
            if (distance <= res1.height) {
              bottom = res1.height - distance + res2.height
            }
            this.triggerEvent('keyboardshow', {
              keyboardStyle: `padding-bottom: ${bottom}px;`,
              scrollTop: scrolltop + bottom
            })
          }).exec()
        }).exec()
      } else {
        this.triggerEvent('keyboardhide', {
          keyboardStyle: '',
        })
      }
    },
    stopPageScroll() {
      return
    },
  }
})
