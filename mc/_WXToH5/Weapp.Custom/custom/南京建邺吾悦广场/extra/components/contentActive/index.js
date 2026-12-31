import common from '../common'
import { getShopActive } from '../../apis/shop/index'
import { queryCMemberInfo } from '../../extraUtils/extraUtils'
import { getGiftInfoList } from '../../apis/gift/index'

function dateMatch(time) {
  const timeMatch = time.replace(/[/-]/g, '.').match(/\d{4}.\d{2}.\d{2}/)
  return timeMatch && timeMatch[0]
}

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    shopId: {
      type: String,
      observer: 'init',
      value: '',
    },
  },
  data: {
    tabs: [
      {
        key: 'tuan',
        label: '团购',
      },
      {
        key: 'gift',
        label: '积分换礼',
      },
      // {
      //   key: 'recommend',
      //   label: '推荐活动',
      // },
      // {
      //   key: 'discount',
      //   label: '专属优惠',
      // },
    ],
    tabIndex: 0,
  },

  ready() {},
  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    ...common.methods,
    init() {
      this.getData()
      this.getGiftList()
    },
    tabChange(e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        tabIndex: index,
      })
      this.getData()
    },
    async goTuanDetail(e) {
      // 吾悦拼团
      if (this.data.activeTab) {
        if (!this.data.userToken) {
          // 第一次跳转请求userToken
          const userToken = await queryCMemberInfo()
          this.setData({
            userToken,
          })
        }
        let url = e.currentTarget.dataset.url
        url = `${url}${url.indexOf('?') !== -1 ? '&' : '?'}userMallToken=${this.data.userToken}`
        e.currentTarget.dataset.url = url
      }
      this.tapProxy(e)
    },
    countDownEnd(e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        [`list[${index}].tuanStatus`]: '已结束',
        [`list[${index}].countdown`]: 0,
      })
    },
    getShopActive() {
      getShopActive({
        ID: this.properties.shopId,
      }).then(res => {
        if (res.d) {
          const { domain, mallId } = getApp().globalData
          this.setData({
            /* 优惠 */
            pModelList:
              res.d.PModelList?.map(n => ({
                ...n,
                time: dateMatch(n.EndTime),
                url: `${domain}a/hui/${mallId}/promotion/detail?id=${n.ID}`,
              })) || [],
            /* 团购 */
            gModelList:
              res.d.GModelList?.map(tuan => {
                const now = Date.parse(new Date())
                const start = +new Date(tuan.BeginTime * 1000) //团购开始时间
                const end = +new Date(tuan.EndTime * 1000) //团购结束时间
                switch (tuan.Type) {
                  case 3:
                    if (now < tuan.start) {
                      tuan.tuanStatus = `仅售${tuan.Stock}件`
                    } else if (now < tuan.end) {
                      tuan.tuanStatus = '抢购中'
                    } else {
                      tuan.tuanStatus = '已结束'
                    }
                    break
                  case 2:
                    if (!tuan.IsHidePresetBuy && tuan.TotalSaled > 0) {
                      tuan.tuanStatus = tuan.TotalSaled + (!tuan.IsHidePresetBuy && tuan.TotalSaled > 0 ? '人已参与' : '')
                    } else {
                      tuan.tuanStatus = ''
                    }
                    break
                  default:
                    if (!tuan.IsHidePresetBuy && tuan.TotalSaled > 0) {
                      tuan.tuanStatus = `${tuan.TotalSaled}人已抢`
                    } else {
                      tuan.tuanStatus = `${tuan.TotalSaled}人已抢`
                    }
                }
                tuan.countdown = end - now // 距离结束时间
                tuan.countdownStart = start - now // 距离结束时间
                return {
                  ...tuan,
                  url: `${domain}a/tuan/${mallId}/tuan/detail?id=${tuan.ID}`,
                }
              }) || [],
            /* 活动 */
            aModelList:
              res.d.AModelList?.map(n => ({
                ...n,
                startTime: dateMatch(n.StartTime),
                endTime: dateMatch(n.EndTime),
                url: `${domain}a/hui/${mallId}/Activity/detailV2?id=${n.ID}`,
              })) || [],
          })
        }
      })
    },
    getData() {
      const { tabIndex, tabs } = this.data
      const key = tabs[tabIndex]?.key
      if (key === 'tuan') {
        this.getShopActive()
      }
      if (key === 'gift') {
        this.getGiftList()
      }
    },
    getGiftList() {
      getGiftInfoList({
        ShopId: this.properties.shopId,
        pi: 1,
        ps: 999,
      }).then(res => {
        const { domain, mallId } = getApp().globalData
        this.setData({
          loading: false,
          total: res.c,
          giftList: res.d.map(n => ({
            ...n,
            url: `${domain}a/gift/${mallId}/detail?gid=${n.id}`,
          })),
        })
      })
    },
  },
})
