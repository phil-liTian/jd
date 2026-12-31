// components/mc-delinput/mc-delinput.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    fontSize: {
      type: Number,
      value: 32,
      observer: function(val) {
        this.setData({
          _fontSize: val,
        })
      },
    },
    type: {
      type: String,
      value: 'text',
      observer: function(val) {
        this.setData({
          _type: val,
        })
      },
    },
    placeholder: {
      type: String,
      value: '',
      observer: function(val) {
        this.setData({
          _placeholder: val,
        })
      },
    },
    value: {
      type: String,
      value: '',
      observer: function(val) {
        this.isHiddenDel(val)
        this.setData({
          _value: val,
        })
      },
    },
    inputName: {
      type: String,
      value: '',
      observer: function(val) {
        this.setData({
          _inputName: val,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _type: '',
    _placeholder: '',
    _value: '',
    _inputName: '',
    _fontSize: '',
    hiddenDel: true,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    inputBlur() {
      this.setData({
				focus: false,
        hiddenDel: true,
      })
    },
    inputFocus() {
			this.setData({
				focus: true,
			})
      this.isHiddenDel(this.data._value)
    },
    inputFunc(e) {
      let val = e.detail.value
      this.isHiddenDel(val)
      this.triggerEvent('inputCallBack', {
        value: val,
        inputName: this.data._inputName,
      })
    },
    removeValue() {
      this.setData({
        _value: '',
      })
      this.isHiddenDel(this.data._value)
      this.triggerEvent('inputCallBack', {
        value: '',
        inputName: this.data._inputName,
      })
    },
    isHiddenDel(val) {
			if (!this.data.focus) return;
      let isHidden
      if (val !== '') {
        isHidden = false
      } else {
        isHidden = true
      }
      this.setData({
        hiddenDel: isHidden,
      })
    },
  },
})
