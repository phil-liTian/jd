const common = require('../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow:{
      type:Boolean,
      value:false,
    },
    detailInfo:{
      type:Object,
      value:{},
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    
  },
  /**
   * 组件的方法列表
   */
  methods: {
    goLottery () {
      const url = this.data.detailInfo.gameModel.gameUrl

      common.goRoutePage(url)
      this.triggerEvent('hideModal')
    },
    hideModal () {
      this.triggerEvent('hideModal')
    },
  
  },
})
