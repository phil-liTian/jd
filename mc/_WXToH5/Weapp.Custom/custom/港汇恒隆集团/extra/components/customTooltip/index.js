Component({
  properties: {
    isShow: {
      type: Boolean,
      value: false,
      observer: function (newVal) {
        if (newVal) {
          this.setData({
            isShow:newVal,
          })
        }
      },
    },
  },
  data: {
    isShow: true,
  },
  methods: {
    // 关闭提示框
    closetip (){
      this.setData({
        isShow:false,
      })
      this.triggerEvent('closeclick',this.data.isShow)
    },
  },
})
