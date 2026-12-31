// components/ mc-areacode-picker/ mc-areacode-picker.js
let hasCurrentID = false
let hasAreaCode = false

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 当前选择的code的ID
    currentID: {
      type: Number,
      value: '',
      observer: function(val) {
        hasCurrentID = true
        this.setData({
          _currentID: val,
        })
        this._refreshStatus()
      },
    },
    // 区号数据
    areaCode: {
      type: Array,
      value: '',
      observer: function(val) {
        hasAreaCode = true
        this.setData({
          _areaCode: val,
        })
        this._refreshStatus()
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isHidden: true,
    _currentID: '',
    _areaCode: [],
    value: [],
    _isTapConfirm: false,
    _isEnd: false,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //禁止滚动
    _stopPageScroll() {
      return
    },

    //确认
    _confirmTap() {
      this.data._isTapConfirm = true
      if (this.data._isEnd) return
      this._confirm()
    },

    _confirm() {
      this.data._isEnd = false
      this.data._isTapConfirm = false
      this.setData({
        _isHidden: true,
      })
      hasCurrentID = false
      hasAreaCode = false
      this.triggerEvent('confirmPicker', {
        codeData: this.data._areaCode[this.data.value[0]],
      })
    },

    //刷新
    _refreshStatus() {
      if (hasCurrentID && hasAreaCode) {
        this.data._areaCode.forEach((item, index) => {
          if (item.ID == this.data._currentID) {
            console.log(this.data._currentID)
            this.setData({
              value: [index],
            })
          }
        })
      }
    },

    //取消
    _cancelTap() {
      this.setData({
        _isHidden: true,
      })
      hasCurrentID = false
      hasAreaCode = false
      this.triggerEvent('cancelPicker')
    },

    //显示
    showAreaCodePop() {
      this.setData({
        _isHidden: false,
      })
    },

    //切换
    _bindChange(e) {
      this.setData({
        value: e.detail.value,
      })
    },

    // 开始
    _bindStart() {
      this.data._isEnd = true
    },

    // 结束
    _bindEnd() {
      this.data._isEnd = false
      if (this.data._isTapConfirm) {
        this._confirm()
      }
    },
  },
})
