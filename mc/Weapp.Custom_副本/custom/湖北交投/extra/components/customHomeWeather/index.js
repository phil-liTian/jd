import commonBehavior from '../commonBehavior.js'
import {weatherMap} from '../../options/weatherMap.js'
import {queryWeather} from '../../apis/hbjt.js'
import {getCachedLocation} from '../../extraUtils/getLocation'
import { frontBaseUrl } from '../../apis/apiConfig.js'
Component({
  behaviors: [commonBehavior],
  properties: {
    customConfig: {
      type: Object,
      value: {},
    },
    cityInfo: {
      type: Object,
      value: {},
      observer: 'queryWeather',
    },
  },
  data: {
    isDaytime: true,
  },
  async ready () {
    this.checkDaytime()
    let {latitude:lat, longitude: lng} = {}
    try{
      const {latitude, longitude}  =  await getCachedLocation()
      lat = latitude
      lng = longitude
    }catch(e) {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', e)
    }

    const { domain, mallId} = getApp().globalData
    this.setData({
      weatherUrl: `${domain}${frontBaseUrl}/weatherQuery?code=service&mallId=${mallId}&lat=${lat || ''}&lng=${lng || ''}`,
    })
  },
  methods: {
    checkDaytime () {
      const currentHour = new Date().getHours()
      const isDaytime = currentHour >= 6 && currentHour < 18
      this.setData({
        isDaytime,
      })
    },
    getItem (data, code, key) {
      for(let i = 0; i < data.length; i ++ ) {
        const length = data[i][key].length
        for(let j = 0; j < length; j ++) {
          if(+data[i][key][j].adcode === +code) {
            return data[i][key][j]
          }
        }
      }
      return {}
    },
    queryWeather () {
      if(!this.data.cityInfo) {
        return
      }
      const {adcode: code } = this.data.cityInfo
      
      queryWeather({
        adCodes: [code],
        queryType: 1,
      }).then(res => {
        if(res.d.bizCode !== 1){
          return
        }
        const data = res.d.data
        const item = this.getItem(data, code, 'realtime')
        this.setData({
          realTime: item,
          icon: weatherMap[item.infos.weather].url1,
        })
      })
      
      // queryWeather({
      //   adCodes: [code],
      //   queryType: 2,
      // }).then(res => {
      //   const data = res.d.data
      //   const item = this.getItem(data, code, 'forecast')
      //   const {infos, ...rest} = item
      //   const infosItem = infos[0] || {}
      //   this.setData({
      //     forecast:  {
      //       ...rest,
      //       ...infosItem,
      //     },
      //   })
      // })
    },
  },
})
