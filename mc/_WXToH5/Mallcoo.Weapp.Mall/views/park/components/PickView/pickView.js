// views/park/components/PickView/pickView.js
Component({
  properties: {
    title: {
      type: String,
      value: '停车场选择',
    },
    isShow: {
      type: Boolean,
      value: false,
      observer: function(newVal) {
        this.changeShow(newVal)
      },
    },
    list: {
      type: Array,
      value: [],
      observer: function(newVal) {
        const idx = this.properties.selectedIndex || this.data.indexVal || 0
        this.setData({
          pickTempItem: newVal.length > 0 ? newVal[idx] || newVal[0] : {},
          list: newVal,
        })
      },
    },
    selectedIndex: {
      type: Number,
      value: 0,
      observer: function(newVal) {
        const idx = newVal || 0
        const list = this.data.list
        this.setData({
          indexVal: idx,
          pickTempItem: list.length > 0 ? list[idx] || list[0] : {},
        })
      },
    },
  },

  data: {
    isHide: true,
    isShowX: false,
    cfText: '确定',
    clText: '取消',
    list: [],
    pickTempItem: {},
    isScroll: false,
    isClick: false,
  },

  methods: {
    preventTouchMove: function() {},
    changeShow(sBool) {
      const that = this
      if (sBool) {
        that.setData({
          isHide: false,
          isShowX: sBool,
        })
        setTimeout(function() {
          that.setData({ isShowX: sBool })
        }, 200)
      } else {
        that.setData({
          isShowX: sBool,
        })
        setTimeout(function() {
          that.setData({ isHide: true })
        }, 250)
      }
    },
    start(e) {
      this.setData({ isScroll: true })
    },
    end(e) {
      if (this.data.isClick) {
        this.changeShow(false)
        const option = {
          pickItem: this.data.pickTempItem,
          indexVal: this.data.indexVal,
        }
        this.triggerEvent('confirmCB', option)
      }
      this.setData({ isScroll: false })
      this.data.isClick = false
    },
    bindChange(e) {
      const val = e.detail.value
      this.setData({
        pickTempItem: this.data.list[val[0]],
        indexVal: val[0],
      })
    },
    cancelfuc(e) {
      this.data.isClick = false
      this._resetToSelected()
      this.changeShow(false)
      this.triggerEvent('cancelCB')
    },
    confirmfuc(e) {
      this.data.isClick = true
      if (this.data.isScroll) {
        return
      }
      this.data.isClick = false
      this.changeShow(false)
      const option = {
        pickItem: this.data.pickTempItem,
        indexVal: this.data.indexVal,
      }
      this.triggerEvent('confirmCB', option)
    },
    hidePick(e) {
      this.data.isClick = false
      this._resetToSelected()
      this.changeShow(false)
      this.triggerEvent('cancelCB')
    },
    _resetToSelected() {
      const idx = this.properties.selectedIndex || 0
      const list = this.data.list
      this.setData({
        indexVal: idx,
        pickTempItem: list.length > 0 ? list[idx] || list[0] : {},
      })
    },
  },
})
