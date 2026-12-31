import commonBehavior from "../commonBehavior.js"
import { frontBaseUrl } from "../../apis/apiConfig.js"
import { getCachedLocation } from "../../extraUtils/getLocation"
import {queryWeather} from '../../apis/hbjt.js'
import {weatherMap} from '../../options/weatherMap.js'
Component({
  behaviors: [commonBehavior],

  data: {
    ...(function() {
      const { statusBarHeight, domain, mallId } = getApp().globalData
      return {
        statusBarHeight,
        serviceUrl: `${domain}${frontBaseUrl}/routerPlanner/serviceList?code=service&mallId=${mallId}&lat=&lng=`,
      }
    })(),
  },
  properties: {
    cityInfo: {
      type: Object,
      value: {},
      observer: "queryWeather",
    },
  },
  ready() {
    getCachedLocation().then(res => {
      const { latitude: lat, longitude: lng } = res
      const { domain, mallId } = getApp().globalData
      this.setData({
        serviceUrl: `${domain}${frontBaseUrl}/routerPlanner/serviceList?code=service&mallId=${mallId}&lat=${lat ||
          ""}&lng=${lng || ""}`,
          weatherUrl: `${domain}${frontBaseUrl}/weatherQuery?code=service&mallId=${mallId}&lat=${lat || ''}&lng=${lng || ''}`,
      })
    })
    console.log()
  },
  methods: {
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
    },
  },
})
