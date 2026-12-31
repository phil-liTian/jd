Component({
  data: {
    boatList: [],
    page: 1,
    pageSize: 10,
    hasMore: true,
    loading: false,
    pageStyle: '',
    _mockData: [
      {
        routeId: 'b1',
        routeName: '蟠龙新天地游船',
        subTitle: '单次乘船使用',
        coverImage:
          'http://iph.href.lu/712x250?text=712x250&fg=666666&bg=cccccc',
        buyUrl: '',
      },
      {
        routeId: 'b2',
        routeName: '皮划艇租用',
        subTitle: '单次乘船使用',
        coverImage:
          'http://iph.href.lu/712x250?text=712x250&fg=666666&bg=cccccc',
        buyUrl: '',
      },
    ],
  },
  lifetimes: {
    attached () {
      this.loadList(true)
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
    loadList (reset) {
      if (this.data.loading) return
      if (!reset && !this.data.hasMore) return
      const page = reset ? 1 : this.data.page
      this.setData({ loading: true })
      // TODO: 后续对接实际接口
      setTimeout(() => {
        const mock = this.data._mockData
        const slice = mock.slice(
          (page - 1) * this.data.pageSize,
          page * this.data.pageSize
        )
        const boatList = reset ? slice : this.data.boatList.concat(slice)
        this.setData({
          boatList,
          page: page + 1,
          hasMore: slice.length >= this.data.pageSize,
          loading: false,
        })
      }, 300)
    },
    onScrollToLower () {
      this.loadList(false)
    },
    onBuyTap (e) {
      const item = e.currentTarget.dataset.item
      // TODO: 后续对接购票跳转链接
      console.log('前往购票', item)
    },
  },
})
