import { getMallExtentionConfig } from '../../extra/apis/common'
import { getHomePageList } from '../../extra/apis/home'
import commonBehavior from '../../extra/components/commonBehavior'
module.exports = Behavior({
  commonBehavior: [commonBehavior],
  data: {
    homeConfig: {},
    isDataGet: false,
    windowWidth: wx.getSystemInfoSync().windowWidth,
    pageData: {
      giftList: [],
    },
    showLoadingCustom: true,
    isFirst: true,
  },
  methods: {
    getHomePageList() {
      this.data.isFirst &&
        this.setData({
          isShowLoading: true,
        })
      getHomePageList({}, { isShowLoading: false })
        .then(res => {
          if (res.d) {
            const pageData = res.d
            /* \n被转义了 */
            pageData.topicActivity = {
              ...pageData.topicActivity,
              name: pageData.topicActivity?.name?.replace(/\\n/, '\n'),
            }
            pageData.huiList?.forEach(n => {
              n.name = n?.name?.replace(/\\n/, '\n')
            })
            this.data.isFirst = false
            this.setData({
              pageData,
              isDataGet: true,
            })
          }
          setTimeout(() => {
            this.setData({
              isShowLoading: false,
            })
          }, 1000)
        })
        .catch(() => {
          setTimeout(() => {
            this.setData({
              isShowLoading: false,
            })
          }, 1000)
        })
    },
    customOnShow() {
      this.setData({
        isShowLoading: true,
      })
      this.setUrl()
      this.getHomePageList()
      getMallExtentionConfig(
        {
          ConfigKey: 'IFSHomeConfig',
        },
        { isShowLoading: false },
      ).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          homeConfig: {
            activeInfo: {},
            ...JSON.parse(res.d.ConfigValue || '{}'),
          },
        })
      })
    },
    setUrl() {
      const { domain, mallId } = getApp().globalData
      this.setData({
        url: {
          promotionDetail: `${domain}a/hui/${mallId}/promotion/detail?id=`,
        },
      })
    },
    loop() {
      return
    },
  },
})
