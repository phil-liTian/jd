import { getHomePageList } from '../../../extra/apis/home'
import commonBehavior from '../../../extra/components/commonBehavior'
import { getRect, throttle } from '../../../extra/extraUtils/extraUtils'
import getDataByTemplate  from '../../../extra/extraUtils/getDataByTemplate2'
import {setOnlyImages} from '../../../extra/extraUtils/setImageTemplate'
module.exports = Behavior({
  commonBehavior: [commonBehavior],
  data: {
    homeConfig: {},
    isDataGet: false,
    windowWidth: wx.getSystemInfoSync().windowWidth,
    windowHeight: wx.getSystemInfoSync().windowHeight,
    pageData: {
      giftList: [],
    },
    showLoadingCustom: true,
    isFirst: true,
    showPage: false,
    positionInfo: [],
  },
  methods: {
    hideLoading () {
      this.setData({
        showPage: true,
      })
    },
    onPageScroll: throttle(
      function () {
        const { windowHeight, originRotationList, navigationBarHeight } = this.data
        const componentList = [
          '#firstSwiper',
          '#topicActivity',
          '#jifenExchange',
          '#enjoyGoods',
          '#tasteBud',
          '#xcActivity',
          '#artHub',
          '#discover',
          '#firstSwiper2',
        ]
        componentList.map((n, i) => {
          if (!n) {
            return
          }
          const components = this.selectComponent(n)
          if (!components) {
            return
          }
          getRect(components, '.swiper-item').then(res => {
            if (!res) {
              return
            }
            const { bottom, height, top } = res
            this.setData({
              [`pageData.rotationList[${i}]`]: bottom > height / 2 + navigationBarHeight && top < windowHeight - height / 2 && originRotationList[i],
            })
          })
        })
      },
      200,
      true
    ),
    swiperLoaded () {
      this.setData({
        showLoadingCustom: false,
      })
    },
    setMenuIconAnimate () {
      this.animate('.tool-icon')
    },
    getHomePageList () {
      this.data.isFirst &&
        this.setData({
          isShowLoading: true,
        })
      getHomePageList({}, { noShowLoading: true })
        .then(res => {
          if (res.d) {
            const pageData = res.d
            /* \n被转义了 */
            pageData.topicActivity = {
              ...pageData.topicActivity,
              name: pageData.topicActivity?.name?.replace(/\\n/, '\n'),
            }
            pageData?.topicActivityList?.forEach(n => {
              n.name = n?.name?.replace(/\\n/, '\n')
            })
            pageData.huiList?.forEach(n => {
              n.name = n?.name?.replace(/\\n/, '\n')
            })
            this.data.originRotationList = [...pageData.rotationList]
            this.data.isFirst = false
            this.setData({
              pageData,
              isDataGet: true,
            })
          }
          setTimeout(() => {
            this.setData({
              noShowLoading: true,
            })
          }, 1000)
        })
        .catch(() => {
          setTimeout(() => {
            this.setData({
              noShowLoading: true,
            })
          }, 1000)
        })
    },
    customOnShow () {
      this.setData({
        isShowLoading: true,
      })
      this.setUrl()
      this.getHomePageList()
      const imagesKey = ['secondImg', 'thirdImg', 'fourthImg', 'fifthImg', {
        noShowLoading: true,
      }]
      getDataByTemplate('IFSHomeConfig', 'bgConfig', imagesKey, {
        noShowLoading: true,
      }).then(res => {
        this.setData({
          homeConfig: {
            activeInfo: {},
            ...setOnlyImages(res.list[0], imagesKey),
          },
        })
      })
    },
    setUrl () {
      const { domain, mallId } = getApp().globalData
      this.setData({
        url: {
          jifenExchangeUrl: `${domain}a/gift/${mallId}`,
          promotionDetail: `${domain}a/hui/${mallId}/promotion/detail?id=`,
        },
      })
    },
    loop () {
      return
    },
  },
})
