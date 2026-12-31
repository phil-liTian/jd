import {installTemplate} from '../../extra/page/initPageData'

module.exports = Behavior({
  methods: {
    initPage () {
      installTemplate({
        key: '颐堤港-小程序-自定义页面-精选店铺',
        value: 'selectedShopList',
        convert: function (data) {
          return data
        },
      })
      installTemplate({
        key: '颐堤港-小程序-自定义页面-人气臻品',
        value: 'starProductsList',
        convert: function (data) {
          return data
        },
      })
      installTemplate({
        key: '颐堤港-小程序-自定义页面-当季上新',
        value: 'newSeasonList',
        convert: function (data) {
          return data
        },
      })
      installTemplate({
        key: '颐堤港-小程序-自定义页面-新店速递',
        value: 'newArrivalList',
        convert: function (data) {
          return data
        },
      })
      installTemplate({
        key: '太古集团-小程序-AiAgent-悬浮球',
        value: 'aiAgentFloating',
        convert: function (data) {
          data.showBall = false
          return data
        },
      })

      
    },
  },
})
