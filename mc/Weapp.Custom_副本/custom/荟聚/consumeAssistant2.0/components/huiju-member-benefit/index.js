Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        if (newVal && newVal.ui && newVal.ui.mcObj) {
          this.setData({ ui: newVal.ui })
        }
      },
    },
    newMessageId: {
      type: String | Number,
      value: 0,
    },
  },
  data: {
    ui: {},
  },
})
