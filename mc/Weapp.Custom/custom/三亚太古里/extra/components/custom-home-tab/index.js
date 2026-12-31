import common from '../../../utils/common.js'
import baseBehavior from '../../../utils/behavior/baseBehavior'
import { getTabConfig } from '../../apis/common.js'

Component({
  behaviors: [baseBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    config: {
      type: Object,
      value: {},
    },
    // 外部可直接传入数据，结构同接口返回；不传时组件内部请求接口
    list: {
      type: Array,
      value: [],
      observer (value) {
        if (value && value.length) {
          this.initTabList(value)
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    jifen: getApp().globalData.jifen,
    isLogin: false,
    tabList: [],
    activeTabIndex: 0,
    current: 0,
    currentList: [],
  },
  ready () {
    if (this.data.list && this.data.list.length) {
      this.initTabList(this.data.list)
    } else {
      this.getTabData()
    }
  },
  /**
   * 组件的方法列表
   */
  methods: {
    // 请求 Tab 配置接口
    getTabData () {
      getTabConfig()
        .then(res => {
          const data = (res && res.d && res.d.data) || []
          this.initTabList(this.formatTabList(data))
        })
        .catch(() => {
          this.setData({ tabList: [] })
        })
    },
    // 将接口返回的 Tab 树形结构映射为组件内部结构
    formatTabList (data) {
      return (data || []).map(tab => ({
        id: tab.ID,
        tabName: tab.TabName,
        sortWeight: tab.SortWeight,
        itemList: (tab.ItemList || []).map(item => ({
          id: item.ID,
          imageUrl: common.formatImgUrl(item.ImageUrl, 443, 552, 1, 80, '_raw'),
          title: item.Title,
          subTitle: item.SubTitle,
          link: item.Link,
          sortWeight: item.SortWeight,
        })),
      }))
    },
    // 初始化 tab 数据（tab 及 itemList 均按 sortWeight 升序）
    initTabList (tabList) {
      const list = (tabList || [])
        .filter(n => n)
        .map(tab =>
          Object.assign({}, tab, {
            itemList: (tab.itemList || []).slice().sort((a, b) => (a.sortWeight || 0) - (b.sortWeight || 0)),
          })
        )
        .sort((a, b) => (a.sortWeight || 0) - (b.sortWeight || 0))
      this.setData({
        tabList: list,
        activeTabIndex: 0,
        current: 0,
        currentList: (list[0] && list[0].itemList) || [],
      })
    },
    // 切换 tab
    onTabChange (e) {
      const index = Number(e.currentTarget.dataset.index)
      if (index === this.data.activeTabIndex) return
      const tab = this.data.tabList[index] || {}
      this.setData({
        activeTabIndex: index,
        current: 0,
        currentList: tab.itemList || [],
      })
    },
    // 列表左右滑动
    onSwiperChange (e) {
      if (e.detail.source === '') return
      this.setData({
        current: e.detail.current,
      })
    },
    gotoLogin () {
      let currentPage = getCurrentPages().length ? getCurrentPages()[getCurrentPages().length - 1] : ''
      common.goAuthPage(currentPage.pageUrl)
    },
    gotoPage (e) {
      const { url, index } = e.currentTarget.dataset
      // 点击非当前卡片时，先滑动到该卡片
      if (index !== undefined && Number(index) !== this.data.current) {
        this.setData({ current: Number(index) })
        return
      }
      if (!url) return
      common.goRoutePage(url, 'navigateTo', false, true)
    },
  },
})