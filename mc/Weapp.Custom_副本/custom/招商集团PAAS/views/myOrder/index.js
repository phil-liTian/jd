const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js') 
const api = require('../../utils/config/api.js')
Page(
  master.build({
    data:{
      currentIdx:0,
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
      titleBar:[{
        name:'团购订单',
        params:{},
        url:'',
      },
      {
        name:'荟豆订单',
        params:{},
        url:'',
      },
      {
        name:'活动订单',
        params:{},
        url:'',
      },
      {
        name:'停车订单',
        params:{},
        url:'',
      }],
      pageIndex:1,
      pageSize:10,
    },
    onReady (){
      this.getDomTop()
    },
    onLoad (opts){
      const {curIdx} = opts
      console.log(opts, 'opts')
      this.setData({
        currentIdx:curIdx || 0,
      })
    },
    changeTitle (e){
      const {idx} = e.currentTarget.dataset
      this.setData({
        currentIdx:idx,
      })
    },
    getDomTop (){
      // 获取元素到页面顶部的距离（boundingClientRect）
      wx.createSelectorQuery().select('#scrollViewId').boundingClientRect((rect) => {
        this.setData({domTop:rect.top,domTopStr:`calc( 100vh - ${rect.top}px - 38rpx - 24rpx)`,parkTop:`calc( 100vh - ${rect.top}px - 38rpx - 24rpx - 24rpx)`})
      }).exec()
    },
    //获取列表
    getData (){

    },
  })
)