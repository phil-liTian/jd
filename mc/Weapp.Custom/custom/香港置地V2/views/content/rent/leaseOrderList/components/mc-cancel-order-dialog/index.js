Component({
  data: {
    visible: false
  },
  lifetimes: {
    detached() {
      this._dialogOptions = null
    }
  },
  methods: {
    // 只替代原生确认框的展示，返回相同的确认结果给原回调。
    show(options) {
      if (this.data.visible) return
      this._dialogOptions = options
      this.setData({ visible: true })
    },
    cancel() {
      this.close(false)
    },
    confirm() {
      this.close(true)
    },
    close(confirmed) {
      if (!this.data.visible) return
      const options = this._dialogOptions
      this._dialogOptions = null
      this.setData({ visible: false })
      if (options && options.success) {
        options.success({ confirm: confirmed, cancel: !confirmed })
      }
    }
  }
})
