Component({
  properties: {
  },
  
  data: {
    visible: false,
    message: '',
    duration: 2000,
    timer: null,
  },
  
  methods: {
    show: function (options = {}) {
      if (this.data.timer) {
        clearTimeout(this.data.timer)
      }
      
      const message = options.message || ''
      const duration = options.duration || 2000
      
      this.setData({
        visible: true,
        message: message,
        duration: duration,
      })
      
      const timer = setTimeout(() => {
        this.hide()
      }, duration)
      
      this.setData({ timer })
    },
    
    hide: function () {
      this.setData({
        visible: false,
      })
      
      if (this.data.timer) {
        clearTimeout(this.data.timer)
        this.setData({ timer: null })
      }
    },
  },
})