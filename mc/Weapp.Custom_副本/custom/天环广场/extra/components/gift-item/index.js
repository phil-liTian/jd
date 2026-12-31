Component({
  options: {
    addGlobalClass: true,
  },
  properties: {
    item: {
      type: Object,
      value: {},
    },
    index: {
      type: Number,
      value: 0,
    },
  },
  methods: {
    onTap() {
      const { item, index } = this.data
      this.triggerEvent('tap', { item, index, url: item.href })
    },
  },
})