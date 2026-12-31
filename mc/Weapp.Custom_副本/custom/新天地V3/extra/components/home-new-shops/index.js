import { getShopExtraFieldList } from '../../apis/shop'
import { getPageUrl } from '../../extraUtils/extraUtils'
import { goRoutePage } from '../../../utils/route/route.js'
import commonBehavior from '../commonBehavior'

// 标题图标
const TITLE_ICON = 'https://i1.mallcoo.cn/sp_mall/8ccckb6b-ddba-441d-964e-b13915c9349a.png'

// 拉取条数（新店推荐只需少量卡片）
const PAGE_SIZE = 10

// 店铺列表 H5 路径：a/home/{mallId}/shop/list → /views/shop/index/index
const buildShopListUrl = () => {
  const urls = getPageUrl([{ name: 'list', pre: 'home', next: 'shop/list' }])
  return urls.listUrl
}

Component({
  behaviors: [commonBehavior],
  properties: {
    // 业态类型
    tabType: { type: String, value: '' },
    // 是否登录
    isLogin: { type: Boolean, value: false },
  },
  data: {
    // 标题图标（组件内部维护）
    titleIcon: TITLE_ICON,
    // 新店列表（映射后字段：image/title/shopId/hasDiscount/openingTime）
    shopList: [],
    // 是否显示整个组件（无数据时隐藏）
    showMore: false,
  },
  lifetimes: {
    attached () {
      this._loadShops()
    },
  },
  methods: {
    _loadShops () {
      // 与 explore-food 共用 GetShopExtraFieldList，shopType=2，社交业态下 shopTypeNot=true 取美食集合
      const params = {
        pageIndex: 1,
        pageSize: PAGE_SIZE,
        sortType: 3,
      }
      getShopExtraFieldList(params)
        .then(list => {
          if (Array.isArray(list) && list.length > 0) {
            this.setData({ shopList: list, showMore: true })
          } else {
            this.setData({ shopList: [], showMore: false })
          }
        })
        .catch(err => {
          console.warn('[home-new-shops] 拉取新店失败', err)
          this.setData({ shopList: [], showMore: false })
        })
    },

    onMoreTap () {
      // 跳转店铺列表页：a/home/{mallId}/shop/list → /views/shop/index/index
      const url = buildShopListUrl()
      goRoutePage(url)
      // 兼容外部父级监听 moretap 事件
      this.triggerEvent('moretap')
    },
  },
})