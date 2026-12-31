import common from '../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    actRule:{
      type:String,
      value:''
    },
    actId:{
      type:String,
      value:''
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    showRule:false,
    showShare:false
  },
  ready() {},
  
  /**
   * 组件的方法列表
   */
  methods: {
    gotoCoupon () {
      const url = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`
      common.goRoutePage(url)
    },
    closeModal () {
        this.setData({
            showRule:false,
            showShare:false
        })
    },
    shareClick () {
        this.setData({
            showShare:true
        })
    },
    ruleClick () {
        this.setData({
            showRule:true
        })
    },
  },
})
