import commonBehavior from '../commonBehavior'
import getDataByTemplate from '../../extraUtils/getDataByTemplate2'
import {setImages} from '../../extraUtils/setImageTemplate'
Component({
  behaviors: [commonBehavior],
  properties: {
    data: {
      type: Object,
    },
  },
  data: {
    ...(function () {
      const {top,height} = wx.getMenuButtonBoundingClientRect()
      return {
        floatTop: `calc(${top + height /2}px - 32rpx)`,
      }

    }()),
  },
  ready () {
    this.getData()
  },
  methods: {
    getData (){
      getDataByTemplate('homeConfig', 'homeLogo', ['logo']).then((res) => {
        if(res.show) {
          this.setData({
            ...setImages(res?.list?.[0], ['logo']),
          })
        }
      })
    },
  },
})
