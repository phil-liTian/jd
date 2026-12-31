
const common = require('../../../utils/common.js')

Component({
  data:{
    showAnimal:false,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
  },
  lifetimes:{
    attached () {
      this.computedAnimal()
    },
  },
  methods:{
    computedAnimal (){
      const uid = common.getCookie('_uid')
      if (!uid) return
      const today = Date.now()
      const fiveDay = 1000 * 60 * 60 * 24 * 5
      const storageKey = `lastTime_${uid}`
      const time = wx.getStorageSync(storageKey)
      if(!time || (today - time) > fiveDay){
        this.setData({ showAnimal: true })
        wx.setStorageSync(storageKey, today)
      }
    },
    //跳过动画
    timeDown (){
      this.setData({
        showAnimal:false,
      })
    },
    videoEnd (){
      this.setData({
        showAnimal:false,
      })
    },
  },
})