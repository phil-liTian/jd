import behavior from '../commonBehavior.js'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
Component({
  behaviors: [behavior],
  
  properties: {
  },

  data: {
    currentIndex: 0,
    bannerList: [],
  },
  ready () {
    getDataByTemplate('ycxhlHomeConfig', 'bannerConfig', ['image', 'height']).then(res => {
      this.setData({
        preHeight: + res.list[0].height,
        bannerList: res.list?.map(n => ({
          ...n,
          height: +n.height,
        })),
      })
    })
  },

  methods: {
    changeHandler (e) {
      const { current } = e.detail
      const { bannerList} = this.data
      this.setData({
        currentIndex: current,
        preHeight: bannerList[current].height,
      })
    },
  },
})
