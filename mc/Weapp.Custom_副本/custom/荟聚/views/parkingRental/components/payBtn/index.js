Component({
  options: {
    addGlobalClass: true,
  },
  properties: {
    systemDate: {
      type: String,
      observer: 'setCountDown',
    },
    startDate: {
      type: String,
      observer: 'setCountDown',
    },
  },
  data: {

  },
  methods: {
    setCountDown () {
      const {systemDate, startDate} = this.data
      const start = new Date(startDate.replace(/-/g, '/')).getTime()
      const system = new Date(systemDate.replace(/-/g, '/')).getTime()
      const end = start + 15 * 1000 * 60
      if(end > system) {
        this.formatCountDown(system, end)
      }
    },
    formatCountDown (system, end) {
      const diff = Math.floor((end - system ) /1000)
      const mins = Math.floor(diff / 60)
      const secs = diff % 60
      this.setData({
        mins,
        secs: secs < 10 ? `0${secs}` : secs,
      })
      this.timer && clearTimeout(this.timer)
      if(system + 1000 < end) {
        this.timer = setTimeout(() => {
          this.formatCountDown(system + 1000, end)
        }, 1000)
      }
    },
  },
})
