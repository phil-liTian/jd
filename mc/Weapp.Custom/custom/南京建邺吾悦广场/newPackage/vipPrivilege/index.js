const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import { getGroupRightCard } from '../../extra/apis/vip'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      scrollHeight: getApp().globalData.windowHeight,
      icons: [],
      pxMargin: '280rpx',
      current: 0,
      cardId: null,
      signtitle: '会员特权',
    },
    onLoad: function(option) {
      if (option.cardId) {
        this.setData({
          cardId: option.cardId,
        })
        this.getGroupRightCard(option.cardId, option.iconName)
      }
    },
    onReady: async function() {
      const res = await wx.getSystemInfo()
      if (res?.windowHeight && res.windowHeight !== this.data.scrollHeight) {
        this.setData({
          scrollHeight: res?.windowHeight,
        })
      }
    },
    swiperChange(e) {
      this.setData({
        current: e.detail.current,
      })
    },
    async getGroupRightCard(CardId, iconName) {
      var postData = {
        MallId: getApp().globalData.mallId,
        CardId: CardId,
      }
      wx.showLoading({
        title: '内容加载',
      })
      const res = await getGroupRightCard(postData).finally(() => {
        wx.hideLoading()
      })
      if (res && Array.isArray(res.d) && res.d.length) {
        let iconIndex = 0
        res.d.map((icon, index) => {
          if (icon.name === iconName) {
            iconIndex = index
          }
          icon.memberRightIcon = common.formatImgUrl(icon.memberRightIcon, 80, 80, 1, 80, '_raw')
          icon.greyDiagram = common.formatImgUrl(icon.greyDiagram, 80, 80, 1, 80, '_raw')
          if (Array.isArray(icon.cardSettings)) {
            icon.cardSettings.forEach(card => {
              card.cardImg = common.formatImgUrl(card.cardImg)
            })
          }
          return icon
        })
        this.setData({
          groupRightCard: res.d,
          current: iconIndex,
        })
      }
    },
  }),
)
