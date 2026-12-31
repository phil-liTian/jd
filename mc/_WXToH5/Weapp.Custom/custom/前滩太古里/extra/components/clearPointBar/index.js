import { getMallExtentionConfig } from '../../apis/common'
import { getUserExpiredBonus } from '../../apis/user/index'
Component({
  /**
   * 组件的属性列表
   */
  properties: {},
  options: {
    addGlobalClass: true,
  },

  /**
   * 组件的初始数据
   */
  data: {},
  ready () {
    Promise.all([this.getConfig(), this.getUserExpiredBonus()]).then(([configRes, pointRes]) => {
      const { ConfigValue } = configRes.d
      const { ExpiredBounsTips } = pointRes.d
      const { jifen } = getApp().globalData
      const pointReg = `\\d+${jifen}`
      let point = ExpiredBounsTips?.match(new RegExp(pointReg))?.[0]?.match(/\d+/)?.[0]
      const timeReg = /\d+年\d+月\d+日/
      let time = ExpiredBounsTips?.match(timeReg)?.[0]
      if (!point || !time) {
        point = 0
        time = ''
      }
      const text = point === 0 ? '' : ConfigValue?.replace('$point$', point)?.replace('$date$', time)
      this.setData({
        text,
      })
      if (!text) {
        return
      }
      this.triggerEvent('setExpiredBounsTips', text)
    })
  },
  /**
   * 组件的方法列表
   */
  methods: {
    getConfig () {
      return getMallExtentionConfig({
        ConfigKey: 'clearPointText',
      })
    },
    getUserExpiredBonus () {
      return getUserExpiredBonus()
    },
  },
})
