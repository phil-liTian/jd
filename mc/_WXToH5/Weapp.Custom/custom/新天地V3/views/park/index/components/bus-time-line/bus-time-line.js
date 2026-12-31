Component({
  data: {
    routeList: [],
    pageStyle: '',
    // mock 数据，后续对接实际接口
    _mockData: [
      {
        routeId: 'A',
        routeName: '社区巴士 A 线（环线）',
        firstTime: '07：00',
        lastTime: '22:55',
        distance: '8公里',
        stops: [
          {
            stopId: 'a1',
            stopName: '新天地企业天地5号楼（起点）',
            nextTime: '7:30',
          },
          { stopId: 'a2', stopName: '老西门', nextTime: '7:40' },
          { stopId: 'a3', stopName: '黄陂南路', nextTime: '7:50' },
          { stopId: 'a4', stopName: '淮海路', nextTime: '8:00' },
          { stopId: 'a5', stopName: '瑞安大厦', nextTime: '8:15' },
          {
            stopId: 'a6',
            stopName: '新天地企业天地5号楼（终点）',
            nextTime: '8:30',
          },
        ],
      },
    ],
  },

  lifetimes: {
    attached () {
      this.loadRoutes()
    },
    ready () {
      try {
        const res = wx.getSystemInfoSync()
        const windowHeight = res.windowHeight
        const statusBarHeight = res.statusBarHeight
        const height = windowHeight - statusBarHeight - 44
        this.setData({
          pageStyle: `height: calc(${height}px - 88rpx - 120rpx - var(--safe-bottom))`,
        })
      } catch (e) {}
    },
  },

  methods: {
    loadRoutes () {
      // TODO: 后续对接实际接口，替换 mock 数据
      // wx.request({ url: '...', success: (res) => { this.setData({ routeList: res.data }) } })
      this.setData({ routeList: this.data._mockData })
    },
  },
})
