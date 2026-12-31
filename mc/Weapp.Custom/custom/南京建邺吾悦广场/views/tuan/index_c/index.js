const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import { getTuanList } from '../../../extra/apis/tuan/index'
import { queryCMemberInfo } from '../../../extra/extraUtils/extraUtils'
const headBarHeight = getApp().globalData.statusBarHeight + 44
const scrollHeight = getApp().globalData.windowHeight
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      scrollHeight: scrollHeight,
      headBarHeight: headBarHeight,
      jifen: getApp().globalData.jifen,
      tabs: [
        {
          title: '限时团购',
          value: 0,
        },
        {
          title: '精选拼团',
          value: 1,
        },
      ],
      tuans: [
        {
          Count: 8,
          PageIndex: 0,
          loadMore: true,
          list: [],
        },
        {
          Count: 8,
          PageIndex: 1,
          loadMore: true,
          list: [],
        },
      ],
      activeTab: 0,
      userToken: null,
      triggered: false,
      bottomNavigationConfig: null,
      menuList: [
        {
          name: '拼团商城',
          icon: 'pintuan',
          active: true,
        },
        {
          name: '我的订单',
          icon: 'order',
          type: 'redirectTo',
          url: `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/order/index`,
        },
        {
          name: '我的券包',
          icon: 'coupons',
          type: 'redirectTo',
          url: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/index`,
        },
      ],
    },
    onLoad: function() {
      this.getTuanList()
    },
    onTabCLick() {},
    onChange(e) {
      const index = e.detail.index
      this.setData({
        activeTab: index,
      })
      // 存在数据则不请求
      if (this.data.tuans[index]?.list?.length) {
        return
      }
      this.getTuanList()
    },
    // 获取优惠券相关数据
    async getTuanList(refresh = true) {
      wx.showLoading({
        title: '内容加载',
        mask: true,
      })
      const data = {
        MallId: getApp().globalData.mallId,
        CategoryId: this.data.tabs[this.data.activeTab].value,
        Count: this.data.tuans[this.data.activeTab].Count,
        DataSource: 10,
        // QueryCategory: false,
        // QueryListType: false,
        PageIndex: refresh ? (this.data.activeTab ? 1 : 0) : this.data.tuans[this.data.activeTab].PageIndex + 1, // 加载更多 PageIndex + 1
      }
      const res = await getTuanList(this.data.activeTab, data).finally(() => {
        this.setData({
          triggered: false,
        })
        wx.hideLoading()
      })
      let tuans
      if (this.data.activeTab) {
        tuans = res?.d
      } else {
        tuans = res?.d?.Tuans
      }
      if (Array.isArray(tuans)) {
        if (!this.data.activeTab) {
          this.setTuanList(tuans)
        } else {
          tuans.map(tuan => {
            tuan.href = tuan.skipUrl
            tuan.tuanStatus = parseInt(tuan.groupCompleteCount) <= 0 ? '抢购中' : `已团${tuan.groupCompleteCount}`
            tuan.tuanPrice = `￥${tuan.groupPrice}`
            tuan.Id = tuan.id
          })
        }
        this.setData({
          [`tuans[${this.data.activeTab}].list`]: refresh ? tuans : this.data.tuans[this.data.activeTab].list.concat(tuans),
          [`tuans[${this.data.activeTab}].PageIndex`]: tuans.length ? data.PageIndex : data.PageIndex - 1,
          [`tuans[${this.data.activeTab}].loadMore`]: tuans.length === data.Count ? true : false,
        })
        return
      }
      this.setData({
        [`tuans[${this.data.activeTab}].loadMore`]: false,
      })
    },
    setTuanList(Tuans) {
      Tuans.map(tuan => {
        let start = +new Date(tuan.BeginTime * 1000) //团购开始时间
        let end = +new Date(tuan.EndTime * 1000) //团购结束时间
        let now = Date.parse(new Date())
        tuan.countdown = end - now // 距离结束时间
        tuan.countdownStart = start - now // 距离结束时间
        tuan.imageUrl = common.formatImgUrl(common.isNullOrEmpty(tuan.SmallImage) ? tuan.BigImage : tuan.SmallImage, 360, 360, 1, 100, '_raw')
        tuan.href = this.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/detail?tid=' + tuan.Id //跳转链接
        tuan.start = start
        tuan.end = end
        tuan.showPriceOnly = true
        tuan.name = tuan.Name
        if (now < tuan.start) {
          tuan.showStatus = '未开始'
        } else if (now < tuan.end) {
          tuan.showStatus = '抢购中'
        } else {
          tuan.showStatus = '已结束'
        }
        if (tuan.IsCompatFullScore) {
          tuan.showPriceOnly = false
          if (tuan.Type === 2) {
            if (!tuan.IsAllowScoreDeduct) {
              tuan.payAmount = tuan.GroupPrice
            } else {
              tuan.payScore = tuan.GroupPayScore
              tuan.payAmount = tuan.GroupPayAmount
              if (tuan.IsAllowDynamicDeduct) {
                tuan.payAmount = tuan.GroupPrice
                tuan.payScore = 0
              }
            }
          } else {
            if (!tuan.IsAllowDynamicDeduct && tuan.IsAllowScoreDeduct) {
              tuan.payScore = tuan.TuanPayScore
              tuan.payAmount = tuan.TuanPayAmount
            } else {
              tuan.showPriceOnly = true
            }
          }
          console.log(tuan.payScore, tuan.payAmount)
          if (tuan.payAmount > 0) {
            tuan.payment = '￥' + tuan.payAmount
            if (tuan.payScore > 0) {
              tuan.payment += '+' + tuan.payScore + this.data.jifen
            }
          } else {
            if (tuan.payScore > 0) {
              tuan.payment = tuan.payScore + this.data.jifen
            }
          }
        }
        // 原有版本上构造所需状态价格数据
        tuan.tuanPrice = tuan.showPriceOnly ? `￥${tuan.Type === 2 ? tuan.GroupPrice : tuan.Price}` : tuan.payment //构造价格数据展示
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
              tuan.tuanStatus = ''
            }
        }
      })
    },
    onReady: function() {},
    // 下拉刷新
    onRefresh() {
      if (this.data.triggered) return
      this.setData({
        [`tuans[${this.data.activeTab}].list`]: [],
      })
      this.getTuanList()
    },
    // 触底加载
    loadMore() {
      if (this.data.triggered) return
      if (this.data.tuans[this.data.activeTab].loadMore) {
        this.getTuanList(false)
      }
    },
    /**
     * @description 倒计时结束重置状态
     * @param {*} e
     */
    countDownEnd(e) {
      const { index, tindex } = e.currentTarget.dataset
      this.setData({
        [`tuans[${index}].list[${tindex}].tuanStatus`]: '已结束',
        [`tuans[${index}].list[${tindex}].countdown`]: 0,
      })
    },
    /**
     * @description 倒计时结束重置状态
     * @param {*} e
     */
    countDownStart(e) {
      const { index, tindex } = e.currentTarget.dataset
      this.setData({
        [`tuans[${index}].list[${tindex}].tuanStatus`]: '抢购中',
        [`tuans[${index}].list[${tindex}].countdownStart`]: 0,
      })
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
    onShareAppMessage() {
      return {}
    },
  }),
)
