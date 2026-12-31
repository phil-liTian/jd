import commonBehaviors from '../../../../extra/components/commonBehavior'
import { getPageObj } from '../../../../extra/extraUtils/extraUtils'
Component({
  behaviors: [commonBehaviors],
  properties: {
    show: {
      type: Boolean,
    },
    image: {
      type: String,
    },
  },
  data: {
  },
  methods: {
    close () {
      this.triggerEvent('close')
    },  
    generateSharingCard () {
      wx.showLoading({
        mask: true,
      })
      setTimeout(async () => {
        try{
          const canvas = this.selectComponent('#wxml2canvas')
          await canvas.draw(getPageObj(-1), this)
          const filePath = await canvas.toTempFilePath()
          this.triggerEvent('setShareData', filePath) 
        }catch(e) {
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
        }
        wx.hideLoading()
      },1000)
      
    },
    saveImage () {
      this.triggerEvent('saveImage')
    },
    shareImage () {
      this.triggerEvent('shareImage')
    },
  },
})