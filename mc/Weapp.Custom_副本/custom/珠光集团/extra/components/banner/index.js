import behavior from '../commonBehavior.js'
const common = require('../../../utils/common.js')

/**
 * 珠光集团 banner 组件
 *
 * 通过接口拉取配置（moduleId: module1），渲染轮播图并支持点击跳转。
 * 接口字段 -> 组件数据：
 *   property.module1ele0.value  -> imageUrl（需 formatImgUrl 拼接）
 *   linkConfig.url              -> linkUrl
 *   weight                      -> 排序（升序）
 */
Component({
  behaviors: [behavior],

  data: {
    bannerList: [],
    currentIndex: 0,
  },

  pageLifetimes: {
    show () {
      // pageLifetimes.show 早于 page.onShow（含 preShow），用 setTimeout(0) 推迟到
      // 同步代码全部执行完后再读 mallId，确保 preShow 里的 mallId 恢复已生效
      setTimeout(() => {
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', getApp().globalData.mallId)
        if (String(getApp().globalData.mallId) === '13367') {
          this.loadBannerConfig()
        } else {
          this.setData({ bannerList: [], currentIndex: 0 })
        }
      }, 0)
    },
  },

  methods: {
    loadBannerConfig () {
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, {
        MallID: getApp().globalData.mallId,
        templateName: '珠光集团-banner',
      }, {
        successCallback: (res) => {
          if (res.m !== 1 || common.isNullOrEmpty(res.d?.data)) return

          const moduleData = res.d.data.find(item => item.moduleId === 'module1' && item.show)
          if (!moduleData?.elementList?.length) return

          const bannerList = moduleData.elementList
            .slice()
            .sort((a, b) => a.weight - b.weight)
            .map(item => ({
              imageUrl: common.formatImgUrl(item.property?.module1ele0?.value || ''),
              linkUrl: item.linkConfig?.url || '',
            }))
            .filter(item => item.imageUrl)

          this.setData({ bannerList })
        },
        errorCallback: (err) => {
          console.warn('[banner] loadBannerConfig 接口失败', err)
        },
      })
    },

    onSwiperChange (e) {
      this.setData({ currentIndex: e.detail.current })
    },

    onBannerTap (e) {
      const { url } = e.currentTarget.dataset
      if (!url) return
      common.goRoutePage(url, 'navigateTo')
    },
  },
})