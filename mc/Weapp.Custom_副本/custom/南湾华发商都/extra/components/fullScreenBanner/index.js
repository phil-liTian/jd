import commonBehavior from '../commonBehavior'
import getDataByTemplate2 from '../../extraUtils/getDataByTemplate2'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  data: {
    list: [],
    currentIndex: 0,
  },
  methods: {
    swiperChange (e) {
      this.setData({
        currentIndex: e.detail.current,
      })
    },
    getConfig (){
      getDataByTemplate2('hFHomeConfig', 'fullScreenBanner', ['photo']).then(res => {
        if(res.show) {
          this.setData({
            list: res.list || [],
          })
        }
      })
    },
  },
  ready () {
    this.getConfig()
  },
})
