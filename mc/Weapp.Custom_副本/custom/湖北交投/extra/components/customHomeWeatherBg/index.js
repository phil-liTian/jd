import commonBehavior from '../commonBehavior.js'
import { queryWeather } from '../../apis/hbjt.js'
import { weatherMap } from '../../options/weatherMap.js'

Component({
  behaviors: [commonBehavior],
  properties: {
    cityInfo: {
      type: Object,
      value: {},
      observer: 'queryWeather',
    },
  },
  data: {
    ...(function () {
      const { statusBarHeight } = getApp().globalData
      // 复用 customHomeNav 的导航栏高度计算：状态栏 + 胶囊间距 + 胶囊高度
      let navMarginTop = 7
      let navHeight = 32
      try {
        const menuBtn = wx.getMenuButtonBoundingClientRect()
        if (menuBtn && menuBtn.top) {
          navMarginTop = menuBtn.top - statusBarHeight
          navHeight = menuBtn.height
        }
      } catch (e) {}
      return {
        // nav 的 px 部分高度（padding-bottom 34rpx 在样式中用 calc 叠加）
        navOffsetPx: statusBarHeight + navMarginTop + navHeight + 17,
      }
    })(),
    // 天气文案
    weatherText: '',
    temperature: '',
    weatherIcon: '',
  },
  methods: {
    getItem (data, code, key) {
      for (let i = 0; i < data.length; i++) {
        const length = data[i][key].length
        for (let j = 0; j < length; j++) {
          if (+data[i][key][j].adcode === +code) {
            return data[i][key][j]
          }
        }
      }
      return {}
    },
    // 天气联动（与 customHomeWeather 同模式）
    queryWeather () {
      const { cityInfo } = this.data
      if (!cityInfo || !cityInfo.adcode) {
        return
      }
      const { adcode: code } = cityInfo
      queryWeather({
        adCodes: [code],
        queryType: 1,
      }).then(res => {
        if (res.d.bizCode !== 1) {
          return
        }
        const item = this.getItem(res.d.data, code, 'realtime')
        const weather = item.infos && item.infos.weather
        if (!weather) {
          return
        }
        this.setData({
          weatherText: weather,
          temperature: item.infos.temperature,
          weatherIcon: (weatherMap[weather] && weatherMap[weather].url1) || this.data.weatherIcon,
        })
      })
    },
  },
})
