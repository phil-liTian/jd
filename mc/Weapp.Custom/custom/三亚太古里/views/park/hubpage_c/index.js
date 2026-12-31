const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const { getParkingAggConfig } = require('../../../extra/apis/common.js')

Page(
  master.build({
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      headerHeight: getApp().globalData.statusBarHeight + 44 + 45,
      list: [],
    },
    onLoad: function () {
      this.initList()
    },
    // 初始化列表：请求车场聚合页配置接口
    initList: function () {
      getParkingAggConfig()
        .then(res => {
          const data = (res && res.d && res.d.data) || []
          const list = this.formatList(data)
          this.setData({ list })
        })
        .catch(() => {
          this.setData({ list: [] })
        })
    },
    // 将接口返回的图片与跳转列表映射为卡片列表
    formatList: function (data) {
      return (data || []).map(item => ({
        id: item.ID,
        imgUrl: common.formatImgUrl(item.ImageUrl, 668, 260, 1, 80, '_raw'),
        link: item.Link,
      }))
    },
    // 卡片点击跳转
    gotoPage: function (e) {
      const url = e.currentTarget.dataset.url
      if (!url) {
        wx.showToast({
          title: '敬请期待',
          icon: 'none',
        })
        return
      }
      common.goRoutePage(url, 'navigateTo', false, true)
    },
  })
)