// pages/transfer-map/index.js
const plugin = requirePlugin('indoorsaas')
import common from '../../utils/common'
Page({
  data: {
  },
  onLoad () {
    this.init()
  },
  init () {
    const res = wx.getSystemInfoSync()
    let statusBarHeight = res.statusBarHeight
    let titleBarHeight = wx.getMenuButtonBoundingClientRect().bottom + wx.getMenuButtonBoundingClientRect().top - (res.statusBarHeight * 2)
    const { homePageUrl,appId} = getApp().globalData
    plugin.init({
      appId: appId, // 小程序appid
      mapKey: 'P2XBZ-46YWZ-FINXW-74LGT-WMMUJ-YQBGX', // 地图key
      openId: common.getCookie('_mnp_openid'),  // 外部传入用户openid
      appName: '华熙LIVE五棵松',
      appDesc: '华熙LIVE五棵松',
      appMode: 'app', // 小程序模式-app, 插件模式-plugin
      isSimu: false, // 小程序导航模式-是否模拟导航
      longitude: 116.280883,
      latitude: 39.911052,
      scale: 17.5,
      buildingId: '1100001727999',
      buildingName: '华熙LIVE五棵松',
      title: '华熙LIVE五棵松',
        customNavigationSetting: {
        statusBarHeight,
        titleBarHeight,
      },
      navigationStyle: 'custom',
      defaultFloor: 'F1', // 默认楼层
      currentFloor: '', // 当前楼层
      isRecordCarNum: true,
      // 各楼层显示范围
      floorExtentList: [],
      homePageUrl: homePageUrl,
      isShowEmptyParkingDefault: false, // 是否默认显示空车位
      enableEmptyParkingMarkers: false,
      colorPrimary: '#1ED1AA', // 主题色
      fontColor: '#2E3033', // 字体颜色
      lightColorPrimary: 'rgb(255,248,235)', // 浅主题色 //'#e7f4ec'
      isEnablePoi: true,
      isShowPoiCategory: true,
      isEnableSimu: true,
      topFunctionSetting: {
        isShowEmpty: false,
        isShowFavorites: true,
        isShowGuide: true,
        isShowFindcar: false,
        isShowReport: true,
        isShowHeatMap: false,
        isShowActivity: true,
      },
      isEnableTraffic: true,
      isEnableActivity: true,
      northeast: { latitude: 39.912778, longitude: 116.283163 },
      southwest: { latitude: 39.907824, longitude: 116.274444 },
      isShowVisualLayer: true,
      visualLayers: [
        {
          layerId: '0813f1340e19',
          floorName: '',
          buildingId: '',
          exposure: 0.5,
          enableUnlit: false,
        },
        {
          layerId: '695f238fd412',
          floorName: '',
          buildingId: '',
          exposure: 0.5,
          enableUnlit: false,
        },
        {
          layerId: 'd068104696ff',
          floorName: '',
          buildingId: '',
          exposure: 0.5,
          enableUnlit: false,
        },
        {
          layerId: 'b2f792978b25',
          floorName: '',
          buildingId: '',
          exposure: 0.5,
          enableUnlit: false,
        },
        {
          layerId: '86569279d1ae',
          floorName: '',
          buildingId: '',
          exposure: 0.5,
          enableUnlit: false,
        },
        {
          layerId: '8e834982eff3',
          floorName: '',
          buildingId: '',
          exposure: 0.5,
          enableUnlit: false,
        },
        {
          layerId: '2ea88dd3eea8',
          floorName: '',
          buildingId: '',
          exposure: 0.5,
          enableUnlit: false,
        },
        {
          layerId: '6b4b7ff89792',
          floorName: '',
          buildingId: '',
          exposure: 0.5,
          enableUnlit: false,
        },
      ],
      showIndoorMapMinScale: 17.01,
      showIndoorMapMaxScale: 22,
      showIndoorActivityMinScale: 17.01,
      showIndoorActivityMaxScale: 22,
      isEnableAutoMaxOverlooking: true,
    })
    plugin.setMockEmptyParking([])
    wx.redirectTo({
      url: `plugin://indoorsaas/map?from=app&searchKeyword=${this.options.name || ''}`,
    })
  },
})
