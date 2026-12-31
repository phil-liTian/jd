const indoorPlugin = requirePlugin('indoormap')

Page({
  data: {
  },
  onLoad () {
    const {appId} = getApp().globalData
    const res = wx.getSystemInfoSync()
    let statusBarHeight = res.statusBarHeight
    let titleBarHeight = wx.getMenuButtonBoundingClientRect().bottom + wx.getMenuButtonBoundingClientRect().top - (res.statusBarHeight * 2)
    indoorPlugin.init({
      key: 'P2XBZ-46YWZ-FINXW-74LGT-WMMUJ-YQBGX',
      appid: appId,
      referer: '华熙LIVE五棵松',
      title: '华熙LIVE五棵松',
      isShowVisualLayer: true,
      navigationStyle: 'custom',
      customNavigationSetting: {
        statusBarHeight,
        titleBarHeight,
      },
      visualLayers: [
        {
          layerId: 'd649881ed167',
          floorName: '',
          buildingId: '',
          exposure: 1,
          enableUnlit: false,
        },
      ],
    })
    const buildingId = '1100001727999'
    const buildingName = '华熙LIVE五棵松'
    const destPoint = JSON.stringify({
      longitude: 116.280883,
      latitude: 39.911052,
      name: '华熙LIVE五棵松',
    })
    wx.redirectTo({
      url: `plugin://indoormap/routeplan?buildingId=${buildingId}&buildingName=${buildingName}&destPoint=${destPoint}`,
    })
  },
})
