const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
const { getMallExtentionConfig, getCategoryList, getArticleList, getUserAndMallCard } = require('../../../extra/apis/common')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userInfo: {},
      categoryList: [],
      list: [],
      active: 0,
    },
    onLoad() {
      this.setData({
        mallId: getApp().globalData.mallId,
      })
      getMallExtentionConfig({
        ConfigKey: 'BJYYLTGRights',
      }).then(res => {
        if (res.d) {
          this.getCategoryList(res.d.ConfigValue)
        }
      })
      this.getUserAndMallCard()
    },
    getUserAndMallCard() {
      getUserAndMallCard().then(res => {
        if (res.d) {
          this.setData({
            userInfo: res.d,
          })
        }
      })
    },
    getCategoryList(pid) {
      getCategoryList({
        PID: pid,
      }).then(res => {
        if (res.d) {
          this.setData({
            categoryList: res.d.l,
          })
          this.getList(res.d.l[0])
        }
      })
    },
    itemTap(e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        active: index,
      })
      this.getList(this.data.categoryList[index])
    },
    getList(m) {
      const item = m
      getArticleList({
        PS: 100,
        CID: item.pid,
        SCID: item.ID,
      }).then(res => {
        if (res.d) {
          this.setData({
            list: res.d.l?.map(n => ({
              ...n,
              ps: common.formatImgUrl(n.ps, null, null, null, null, '_raw'),
            })),
          })
        }
      })
    },
  }),
)
