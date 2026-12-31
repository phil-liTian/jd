import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getList } from '../../apis/article.js'
import { getProductList, getPointsCash } from '../../apis/shopping.js'
import { getPageUrl } from '../../extraUtils/extraUtils'

Component({
  behaviors: [commonBehavior],
  properties: {
    customConfig: {
      type: Object,
      value: {},
      observer () {
        this.renderTab()
      },
    },
  },
  data: {
    ...getPageUrl([{
      pre: 'content', next: 'article/detail?id=', name: 'articleDetail',
    }]),
    tabList: [
      { name: '商城好物', tabKey: 'goods' },
      { name: '特色服务区', tabKey: 'article' },
    ],
    activeTab: 'goods',
    articleId: '',
    articleList: [],
    pageIndex: 1,
    pageSize: 10,
    goodsPageIndex: 0,
    goodsPageSize: 10,
    isArticleTab: false,
    loading: false,
    isAll: false,
    articleLoadedId: '',
    goodsLoaded: false,
  },
  methods: {
    renderTab () {
      const { customConfig, activeTab } = this.data
      console.log('[customHomeGoods][renderTab] activeTab:', activeTab, 'customConfig:', customConfig ? '有' : '无', 'articleLoadedId:', this.data.articleLoadedId, 'articleId:', this.data.articleId, 'goodsLoaded:', this.data.goodsLoaded)
      if (!customConfig) return
      const { homeGoodsTab, homeGoodsList } = customConfig
      if (homeGoodsTab && homeGoodsTab.length) {
        const articleId = homeGoodsTab[0]?.customHomeGoodsele0 || ''
        console.log('[customHomeGoods][renderTab] homeGoodsTab[0]:', JSON.stringify(homeGoodsTab[0]), 'articleId:', articleId)
        if (articleId && articleId !== this.data.articleId) {
          this.setData({ articleId })
        }
      }
      // 缓存商品数据（如有配置）
      if (homeGoodsList) {
        this.goodsSource = homeGoodsList
      }
      if (activeTab === 'article') {
        // 已加载过且 articleId 未变，直接展示不重新拉取
        if (this.data.articleLoadedId && this.data.articleLoadedId === this.data.articleId) {
          console.log('[customHomeGoods][renderTab] 文章已加载过，直接展示')
          this.setData({ isArticleTab: true })
          return
        }
        console.log('[customHomeGoods][renderTab] 首次加载文章，重置分页')
        this.setData({
          isArticleTab: true,
          pageIndex: 1,
          isAll: false,
          articleList: [],
        }, () => {
          this.getArticleList()
        })
        return
      }
      // 商品tab - 首次加载或 articleId 变化时重置分页
      if (this.data.goodsLoaded) {
        console.log('[customHomeGoods][renderTab] 商品已加载过，直接展示')
        this.setData({ isArticleTab: false })
        return
      }
      this.goodsSource = homeGoodsList || null
      this.setData({
        isArticleTab: false,
        goodsPageIndex: 0,
        isAll: false,
      }, () => {
        this.getGoodsList()
      })
    },
    renderGoods () {
      const goodsSource = this.goodsSource || []
      const jifenLabel = this.data.jifen || '积分'
      const leftList = []
      const rightList = []
      goodsSource.forEach((item, index) => {
        const goods = {
          id: index,
          goodsName: item.name || '',
          image: item.image || '',
          price: item.price,
          bonus: item.bonus || 0,
          activityPoints: item.activityPoints || 0,
          activityPrice: item.activityPrice || 0,
          jifenLabel,
          url: item.url || '',
          btnText: item.btnText || '立即购买',
        }
        if (index % 2 === 0) {
          leftList.push(goods)
        } else {
          rightList.push(goods)
        }
      })
      this.setData({ leftList, rightList })
    },
    getGoodsList () {
      const { goodsPageIndex, goodsPageSize, loading, isAll } = this.data
      if (loading || isAll) return
      const pageIndex = goodsPageIndex + 1
      const { domain, mallId } = getApp().globalData
      this.setData({ loading: true })
      const postData = {
        _mid: mallId,
        categoryId: 0,
        pi: pageIndex,
        ps: goodsPageSize,
        categoryType: '1',
        parentCategoryID: 0,
        miniIndex: true,
      }
      getProductList(postData).then(res => {
        const data = res?.d?.ProducList || res?.d?.ProductList || []
        if (!data.length) {
          this.setData({ isAll: true, loading: false })
          if (goodsPageIndex === 0) {
            this.renderGoods()
          }
          return
        }
        const mapped = data.map(item => {
          const photoSrc = item.PhotoDefault ? item.PhotoDefault.replace(/\/\/i1\.mallcoo\.cn/g, '') : ''
          let url = ''
          if (item.ShopID > 0) {
            url = `${domain}a/shopping/${mallId}/product/detail?id=${item.ID}`
          }
          if (item.SysfunctionResUrl) {
            url = item.SysfunctionResUrl
          }
          return {
            id: item.ID,
            name: item.Name || '',
            image: common.formatImgUrl(photoSrc, 330, 330, 3, 100, '_raw'),
            price: typeof item.Price === 'number' ? item.Price : '',
            bonus: item.Bonus || 0,
            url,
            btnText: '立即购买',
          }
        })
        // 调用 GetPointsCash 获取真实积分/活动价
        getPointsCash({
          mallId,
          IsCart: false,
          ProductIDList: data.map(i => i.ID),
        }).then(cashRes => {
          const cashList = cashRes?.d || []
          const cashMap = {}
          cashList.forEach(c => {
            cashMap[c.ProductID] = c
          })
          mapped.forEach(item => {
            const cash = cashMap[item.id]
            if (cash) {
              item.activityPoints = cash.Points || 0
              item.activityPrice = cash.Price || 0
            }
          })
          this.goodsSource = (this.goodsSource || []).concat(mapped)
          this.setData({ goodsPageIndex: pageIndex, loading: false, goodsLoaded: true })
          this.renderGoods()
        }).catch(() => {
          this.goodsSource = (this.goodsSource || []).concat(mapped)
          this.setData({ goodsPageIndex: pageIndex, loading: false, goodsLoaded: true })
          this.renderGoods()
        })
      }).catch(() => {
        this.setData({ loading: false })
      })
    },
    getArticleList () {
      const { articleId, pageIndex, pageSize } = this.data
      console.log('[customHomeGoods][getArticleList] start, articleId:', articleId, 'pageIndex:', pageIndex, 'pageSize:', pageSize)
      if (!articleId) {
        console.log('[customHomeGoods][getArticleList] articleId 为空，return')
        return
      }
      this.setData({ loading: true })
      const idArr = articleId.split('|')
      const postData = {
        cid: idArr[0],
        scid: idArr[1] || 0,
        pi: pageIndex,
        ps: pageSize,
        showArt: '',
      }
      console.log('[customHomeGoods][getArticleList] 请求数据:', postData)
      getList(postData).then(res => {
        console.log('[customHomeGoods][getArticleList] 接口返回:', JSON.stringify(res).slice(0, 500))
        const list = res.d.l || []
        console.log('[customHomeGoods][getArticleList] 文章列表数量:', list.length, '第一条:', list[0] ? JSON.stringify(list[0]).slice(0, 300) : '无数据')
        // 用 this.data.articleList 而非闭包捕获的旧值，避免竞态覆盖
        this.setData({
          articleList: this.data.articleList.concat(list),
          isAll: list.length !== pageSize,
          loading: false,
          articleLoadedId: articleId,
        }, () => {
          console.log('[customHomeGoods][getArticleList] setData完成, articleList:', this.data.articleList.length, 'isAll:', this.data.isAll)
        })
      }).catch(err => {
        console.error('[customHomeGoods][getArticleList] 接口报错:', JSON.stringify(err))
        this.setData({ loading: false })
      })
    },
    getMore () {
      const { isAll, isArticleTab, loading } = this.data
      if (loading || isAll) return
      if (isArticleTab) {
        this.data.pageIndex++
        this.getArticleList()
      } else {
        this.getGoodsList()
      }
    },
    onTabTap (e) {
      const { tab } = e.currentTarget.dataset
      if (tab === this.data.activeTab) return
      this.setData({ activeTab: tab }, () => this.renderTab())
    },
  },
})
