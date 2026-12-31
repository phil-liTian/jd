import common from '../../../utils/common.js'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    dfPlate: {
      type: String,
      value: "",
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    status: 1, //1是第一步， 2是第二步， 3是全部完成整个组件消失
    topHeight: getApp().globalData.statusBarHeight
  },
  lifetimes: {
    attached() {
      
    },
    created() {
      console.log(getApp().globalData.statusBarHeight)
    },
    ready(){

    }
  },
  /**
   * 组件的方法列表
   */
  methods: {
    next(e) {
      var status = e.currentTarget.dataset.status;
      if(status == 1){
        this.setData({
          status: 2
        })
      }else if(status == 2){
        this.setData({
          status: 3
        })
        this.triggerEvent('end')
        common.setCookie('_guide', true)
      }else if(status == 0){
        this.setData({
          status: 1
        })
      }else{
        return
      }
    },
    stopPageScroll(){
      return
    }
  }
})