import commonBehaviors from '../../../../extra/components/commonBehavior'
import styleBehavior from '../../behavirs/style'
import { getPageObj } from '../../../../extra/extraUtils/extraUtils'
Component({
  behaviors: [commonBehaviors, styleBehavior],
  properties: {
    show: {
      type: Boolean, 
      observer (value) {
        if(value) {
          wx.nextTick(()=> {
            setTimeout(()=> {
              this.generateSharingCard()
            }, 200)
          })
        }
       
      },
    },
    item: {
      type: Object,
    },
  },
  data: {
  },
  ready (){
    this.getThemeConfig(1)
    this.getUserEnergyInfo()
    this.setData({
      mallId: getApp().globalData.mallId,
    })
  },
  methods: {
    close () {
      this.triggerEvent('close')
    },
    saveImage () {
      this.triggerEvent('saveImage')
    },
    shareImage () {
      this.triggerEvent('shareImage')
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
      },1000)
      
    },
  },
})