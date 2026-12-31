import common from '../../../../../utils/common.js'
import api from '../../../../../utils/config/api.js'
Component({
  properties: {
    // 卡级主题: silver | gold | platinum | blackGold
    cardLevel: {
      type: String,
      value: 'gold',
    },
    // 积分兑换分类ID（透传给 gift-waterfall 组件自取数）
    categoryId: {
      type: String,
      value: '',
    },
    // 当前用户积分（透传给 gift-waterfall 判断可兑换）
    userBonus: {
      type: Number,
      value: 0,
    },
    // 头部 banner 背景图
    bannerImg: {
      type: String,
      value: '',
    },
  },

  data: {
    // 头部推荐位数据（来自 Recommend/GetRecommend）
    recommendData: '',
  },

  lifetimes: {
    attached () {
      this.getRecommend()
    },
  },

  methods: {

    // 点击「了解更多」
    onLearnMore () {
      const url = this.data.recommendData && this.data.recommendData.ResUrl
      if (url) {
        common.goRoutePage(url)
        return
      }
      this.triggerEvent('learnmore')
    },

    // 获取头部推荐位数据（同 gift 页 ModuleID=8 / SubModuleID=81）
    getRecommend () {
      const postData = {
        MallID: getApp().globalData.mallId,
        ModuleID: 8,
        RefID: '',
        SubModuleID: 81,
        AppId: getApp().globalData.appId,
      }
      common.invokeAPI(`${api.ApiRootUrl_Content}Recommend/GetRecommend`, postData, {
        successCallback: (res) => {
          if (!res || !res.d) return
          res.d.Photo = common.formatImgUrl(res.d.Photo, 750, 200, 1, 80, 'jpg')
          res.d.ResUrlModelList.forEach((item) => {
            item.Photo = common.formatImgUrl(item.Photo, 750, 200, 1, 80, 'jpg')
          })
          if (common.isNullOrEmpty(res.d.ResUrl)) {
            res.d.ResUrl = ''
          }
          this.setData({ recommendData: res.d })
        },
      })
    },

    // 点击兑换卡片（对接 gift-waterfall 组件的 itemtap 事件）
    onGoodsTap (e) {
      const { item } = e.detail || {}
      common.goRoutePage(item.href)
    },

    // 点击底部「更多」
    onMore () {
      this.triggerEvent('more')
    },
  },
})
