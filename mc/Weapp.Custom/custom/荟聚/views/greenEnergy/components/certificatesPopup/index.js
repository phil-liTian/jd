import commonBehaviors from '../../../../extra/components/commonBehavior'
import { getPageObj } from '../../../../extra/extraUtils/extraUtils'
import styleBehavior from '../../behavirs/style'
Component({
  behaviors: [commonBehaviors, styleBehavior],
  properties: {
    show: {
      type: Boolean,
      observer (value) {
        if(value) {
          this.generateSharingCard()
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
      }, 500)
      
    },
    saveImage () {
      this.triggerEvent('saveImage')
    },
    shareImage () {
      this.triggerEvent('shareImage')
    },

  },
})
