Component({
  properties: {
    isShow: {
      type: Boolean,
    },
    text: {
      type: String,
    },
  },
  data: {},
  methods: {
    closePanel() {
      this.triggerEvent('closePanel')
    },
  },
})
