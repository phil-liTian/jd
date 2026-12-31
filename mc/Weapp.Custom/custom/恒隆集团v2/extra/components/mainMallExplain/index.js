Component({
  properties: {},
  data: {
    show: false,
  },
  methods: {
    closeHandler () {
      this.setData({
        show: false,
      })
    },
    showHandler () {
      this.setData({
        show: true,
      })
    },
  },
})
