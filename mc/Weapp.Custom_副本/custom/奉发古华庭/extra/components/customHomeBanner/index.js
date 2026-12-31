import commonBehavior from '../commonBehavior.js'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'

Component({
  behaviors: [commonBehavior],
  
  properties: {
   
  },

  data: {
    currentIndex: 0,
    list: [],
  },
  ready () { 
    this.getData()
  },
  lifetimes: {
    show () {  this.getData()},
  },

  methods: {
    getData () { 
      getDataByTemplate('FfghtHomeConfig', 'bannerConfig', ['image']).then(res => { 
        if (res.show) { 
          this.setData({
            list: res.list,
          })
        }
      })
    },
    swiperChange (e) {
      const { current } = e.detail
      this.setData({
        currentIndex: current,
      })
    },
  },
})

