// views/mallcoopay/components/price/price.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    unit: {
      type: String,
      value: '￥',
    },
    unitSize: {
      type: [Number, String],
      value: 12,
    },
    numSize: {
      type: [Number, String],
      value: 12
    },
    dotSize: {
      type: [Number, String],
      value: 12
    },
    number: {
      type: [Number, String],
      value: '',
      observer: function (newVal, oldVal) {
        this.splitNumber(newVal)
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _num: '',
    _dot: '',
  },

  /**
   * 组件的方法列表
   */
  methods: {
    splitNumber(s) {
      if (s !== '' && s !== null) {
        let n = (s + '').split('.')
        if (n.length === 2) {
          this.setData({
            _num: n[0],
            _dot: '.' + n[1]
          })
        } else {
          this.setData({
            _num: n[0]
          })
        }
      }
    }
  }
})
