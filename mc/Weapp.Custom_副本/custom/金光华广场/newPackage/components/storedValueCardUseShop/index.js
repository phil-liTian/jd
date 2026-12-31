Component({
  properties: {
    list: {
      type: Array,
    },
  },
  data: {
    show: true,
  },
  methods: {
    showMore () {
      this.setData({
        show: !this.data.show,
      })
    },
  },
})
