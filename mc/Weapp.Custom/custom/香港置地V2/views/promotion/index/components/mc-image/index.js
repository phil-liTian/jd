Component({
  properties: {
    src: {
      type: String,
      value: '',
    },
    mode: {
      type: String,
      value: 'aspectFit',
    },
  },
  methods: {
    onLoad: function (e) {
      this.triggerEvent('load', { ...e.detail, src: this.data.src })
    },
    onError: function (e) {
      this.triggerEvent('error', { ...e.detail, src: this.data.src })
    },
  },
})
