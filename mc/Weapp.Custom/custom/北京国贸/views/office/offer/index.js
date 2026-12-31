/**
 * @describe: 北京国贸写字楼优惠活动页
 * @user: Holmes
 */
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page(
  master.build({
    data: {
      categoryId: 0,
      navHeight: 64,
      bannerList: [],
      bannerSwiperStyle: '',
      bannerItemStyle: '',
    },

    onLoad (options) {
      const { statusBarHeight } = getApp().globalData
      const { categoryId } = options
      this.setData({
        categoryId: Number(categoryId) || 0,
        navHeight: statusBarHeight + 44,
      })
      this.loadBannerConfig()
    },

    /**
     * 从配置中心获取优惠Banner（key: office_privilege → offerBannerList）
     */
    loadBannerConfig () {
      const { domain, mallId } = getApp().globalData
      common.invokeAPI(`${domain}api/customv3/CustomPage/getConfig`, {
        MallID: mallId,
        key: 'office_privilege',
      }, {
        successCallback: ({ d }) => {
          if (!d?.data?.configValuesJson) return
          try {
            const cfg = JSON.parse(d.data.configValuesJson)
            let list = Array.isArray(cfg.offerBannerList) ? cfg.offerBannerList : []
            list = list.filter(item => item?.image).map(item => {
              const rawLink = item.link
              let url = ''
              if (rawLink) {
                url = typeof rawLink === 'string' ? rawLink : (rawLink.Url || '')
              }
              item.link = url
              return item
            })
            const bannerWidth = cfg.offerBannerWidth || '686'
            const bannerHeight = cfg.offerBannerHeight || '200'
            const padding = (750 - parseInt(bannerWidth)) / 2
            const itemStyles = [
              `padding-left:${padding}rpx`,
              `padding-right:${padding}rpx`,
            ]
            const swiperStyles = [`height:${bannerHeight}rpx`]
            this.setData({
              bannerList: list,
              bannerSwiperStyle: swiperStyles.join(';'),
              bannerItemStyle: itemStyles.join(';'),
            })
          } catch (e) {
            console.warn('[offer] banner配置解析失败', e)
          }
        },
        errorCallback: () => {},
      }, 1)
    },

    onBannerTap (e) {
      const link = e.currentTarget.dataset.link
      if (link) common.goRoutePage(link)
    },
  })
)
