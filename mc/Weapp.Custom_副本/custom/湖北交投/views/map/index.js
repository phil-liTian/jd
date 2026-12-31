
const master = require('../../utils/app/master.js')
Page(
  master.build({
    onLoad (query) {
      const { lat, lng, title, addr } = query
      this.addr = addr
      this.initFlag = true
      wx.openLocation({
        latitude: Number(lat),
        longitude: Number(lng),
        name: title,
        address: addr,
        scale: 18,
        success: () => {
          this.initFlag = false
        },
      })
    },

    onShow () {
      setTimeout(() => {
        if ( !this.initFlag ) {
          wx.navigateBack()
        }  
      }, 1);
      
    },
  })
)