Component({
  properties: {
    pickerTitle: {
      type: String,
      value: '',
    },
    pickerList: {
      type: Array,
      value: [],
    },
    currentPicker: {
      type: Number,
      value: 0,
    },
    pickerValue: {
      type: Array,
      value: [],
    },
    showPicker: {
      type: Boolean,
      value: true,
    },
  },
  observers: {
    'currentPicker,pickerValue': function (idx, arr) {
      this.setData({
        list: this.data.pickerList,
      }, () => {
        this.setData({
          value: arr[idx],
        })
      })
    },
  },
  data: {
    list: [],
    showPicker: false,
    value: [0],
    isScroll: false,
  },
  methods: {
    showPicker () {
      this.setData({
        showPicker: true,
      })
    },
    hidePicker () {
      this.triggerEvent('pickerConfirm', {
        value: [0],
        title: '',
      })
    },
    confirmPicker () {
      if (this.data.isScroll) return
      this.triggerEvent('pickerConfirm', {
        value: this.data.value,
        title: this.data.pickerTitle,
        current: this.data.currentPicker,
      })
    },
    pickerChange (e) {
      // console.log('pickerChangee', this, e.detail.value)
      this.setData({
        value: e.detail.value,
        current: this.data.currentPicker,
      })
    },
    // 滚动开始
    bindpickstart: function (e){
      console.log(`开始滚动==${e}`)
      this.setData({
        isScroll: true,
      })
    },
    // 滚动结束
    bindpickend: function (e){
      console.log(`结束滚动==${JSON.stringify(e)}`)
      this.setData({
        isScroll: false,
      })
    },
    preventTouchMove () {
      return
    },
  },
})
