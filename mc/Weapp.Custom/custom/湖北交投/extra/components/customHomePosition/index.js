import commonBehavior from '../commonBehavior.js'
import {getCachedLocation} from '../../extraUtils/getLocation'
import {location } from '../../apis/hbjt.js'
const defaultCityInfo = {
  province: '湖北省',
  city: '武汉市',
  adcode: 420100,
}
Component({
  behaviors: [commonBehavior],
  data: {
    ...(function () {
      const {top,height} = wx.getMenuButtonBoundingClientRect()
      return {
        floatTop: `calc(${top + height /2}px - 21rpx)`,
      }
    })(),
  },
  ready () {
    this.getLocation()
  },

  methods: {
    setCity (cityInfo ) {
      this.setData({
        cityInfo: cityInfo || defaultCityInfo,
      })
      this.triggerEvent('cityInfo', cityInfo || defaultCityInfo)
    },
    getLocation () {
      getCachedLocation().then(res => {
        const {latitude:lat, longitude: lng } = res
        location({lat,lng}).then(res => {
          if(res.d.bizCode !== 1){
            this.setCity()
            return
          }
          const {data} =  res.d
          this.setCity(data.province !== '湖北省' ? null : {
            ...data,lat, lng,
          })
        }).catch(() => {
          this.setCity()
        })
      }).catch(() => {
        this.setCity()
      })
    
    },
  },
})
