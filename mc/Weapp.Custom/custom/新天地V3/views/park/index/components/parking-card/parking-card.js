const common = require('../../../../../utils/common.js')

Component({
  data: {
    parkList: [],
    loading: false,
    isFirstIn: true,
    APIDomain: `${getApp().globalData.domain}api/customv3/`,
    pageStyle: '',
  },

  lifetimes: {
    attached () {
      this.data.isFirstIn = true
      this.loadList()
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

  pageLifetimes: {
    show () {
      if (this.data.isFirstIn) {
        this.data.isFirstIn = true
        return
      }
      this.loadList()
    },
  },

  methods: {
    loadList () {
      if (this.data.loading) return
      this.setData({ loading: true })

      const postData = {
        Mallid: getApp().globalData.mallId,
      }

      common.invokeAPI(
        `${this.data.APIDomain}XTD/Park/GetParkExtendList`,
        postData,
        {
          successCallback: res => {
            const result = (res.d.data || []).map(item => ({
              ...item,
              TotalCount: this.getNum(item.TotalCount),
              RemainCount: this.getNum(item.RemainCount),
              ...this.getRoomStatus(item.RemainCount),

            }))
            this.setData({ parkList: result, loading: false })
          },
          errorCallback: res => {
            this.setData({ loading: false })
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        }
      )
    },

    onNaviTap (e) {
      const item = e.currentTarget.dataset.item
      wx.openLocation({
        latitude: item.Latitude,
        longitude: item.Longitude,
        name: item.ParkName,
        scale: 18,
      })
    },

    /**
     * 根据剩余数量获取状态文本与类型
     * @param {number} remain - 剩余数值
     * @returns {Object} { StatusText, StatusType }
     */
    getRoomStatus (remain) {
      if (remain >= 100) {
        return { StatusText: '空闲', StatusType: 'free' }
      } else if (remain >= 10) {
        return { StatusText: '拥挤', StatusType: 'busy' }
      } else if (remain <= 2) {
        return { StatusText: '满', StatusType: 'full' }
      }
      return { StatusText: '', StatusType: '' }
    },

    getNum (value) {
      return value !== null ? value : 0
    },

    onScrollToLower () {},
  },
})
