const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import paginationBehaviors from '../../extra/behaviors/paginationBehaviors'
import { getPromotionList } from '../../extra/apis/promotion/index'
import { getGiftInfoList } from '../../extra/apis/gift/index'
import { getShopList } from '../../extra/apis/shop/index'
function initData() {
  const { domain, mallId, windowHeight: scrollHeight, statusBarHeight } = getApp().globalData

  return {
    giftUrl: `${domain}a/gift/${mallId}/detail?gid=`,
    shopUrl: `${domain}a/home/${mallId}/shop/detail?id=`,
    activityUrl: `${domain}a/hui/${mallId}/activity/detailV2?id=`,
    scrollHeight,
    navigationBarHeight: `calc(${statusBarHeight}px + 102rpx)`,
  }
}
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    behaviors: [paginationBehaviors],
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      ...initData(),
      activeTab: 0,
      tabs: [
        { title: '商户', key: 'shop' },
        { title: '积分换礼', key: 'gift' },
        { title: '活动', key: 'activity' },
      ],
      /*  下拉刷新状态 */
      triggered: false,
    },
    cancelHandler() {
      this.searchChange({
        detail: {
          value: '',
        },
      })
    },
    onLoad() {
      this.getList(true)
    },
    onChange(e) {
      const index = e.detail.index
      this.data.pageIndex = 1
      this.setData({
        activeTab: index,
      })
      this.getList(true)
    },
    searchChange(e) {
      this.setData({
        searchValue: e.detail.value,
      })
      this.data.pageIndex = 1
      this.getList(true)
    },
    async getListApi({ pageIndex, pageSize }) {
      const { giftUrl, shopUrl, activityUrl, searchValue, activeTab, tabs } = this.data
      const key = tabs[activeTab]?.key
      if (key === 'gift') {
        const res = await getGiftInfoList({
          pi: pageIndex,
          ps: pageSize,
          KeyWord: searchValue,
        })
        this.setData({
          triggered: false,
        })
        return (
          res.d?.map(n => ({
            ...n,
            url: `${giftUrl}${n.id}`,
          })) || []
        )
      }
      if (key === 'shop') {
        const res = await getShopList({
          Key: searchValue,
          pageIndex,
          pageSize,
        })
        this.setData({
          triggered: false,
        })
        return (
          res.d?.ShopList?.map(n => ({
            ...n,
            url: `${shopUrl}${n.ID}`,
          })) || []
        )
      }
      if (key === 'activity') {
        const res = await getPromotionList({
          KeyWord: searchValue,
          dataType: 0,
          pageIndex,
          pageSize,
          Type: 1,
          CategoryID: -2,
          OrderField: 1,
          SubCategoryID: -1,
          timeType: 0,
          isNeedSign: null,
        })
        this.setData({
          triggered: false,
        })
        return (
          res.d?.PromotionModelList?.map(n => ({
            ...n,
            url: `${activityUrl}${n.ID}`,
            beginTime: common.dateFormat(n.StartTime, 'yyyy.MM.dd'),
            endTime: common.dateFormat(n.EndTime, 'yyyy.MM.dd'),
          })) || []
        )
      }
    },
    onReady: function() {},
  }),
)
