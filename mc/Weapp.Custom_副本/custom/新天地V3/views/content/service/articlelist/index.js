const common = require("../../../../utils/common.js")

Page({
  data: {
    activeTab: 0,
    showPopup: false,
    currentCard: null,
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    headBackgroundValue: "",
    scrollHeight: 0,
    tabs: [],
    cardGroups: [],
    configData: {},
    tabScrollIntoView: "",
    listScrollIntoView: "",
    // tab 是否吸顶
    isTabSticky: false,
    // tab 原始位置距滚动区顶部的距离（px）
    tabAnchorTop: 0,
  },

  // rpx 转 px 比例（屏幕宽度 / 750）
  getWindowRatio() {
    const { windowWidth } = wx.getWindowInfo
      ? wx.getWindowInfo()
      : wx.getSystemInfoSync()
    return windowWidth / 750
  },

  onLoad(options) {
    const logoUrl =
      "https://i1.mallcoo.cn/sp_mall/80b2o177-c740-4b6b-b69b-3029aa5c7d52.png"
    const statusBarHeight = getApp().globalData.statusBarHeight || 0
    const navbarHeight = statusBarHeight + 44
    const logoHeightPx = 72 * this.getWindowRatio() // 72rpx 转 px
    const posY =
      statusBarHeight + (navbarHeight - statusBarHeight - logoHeightPx) / 2
    const { safeArea } = wx.getWindowInfo
      ? wx.getWindowInfo()
      : wx.getSystemInfoSync()
    const ratio = this.getWindowRatio()
    // 底部导航栏内容区高度（不含 safe area）：20+36+6+36+20 = 118rpx
    const bottomBarContentHeight = Math.round(118 * ratio)
    // scroll-view 可用高度 = safeArea.bottom（内容底边）- 导航栏 - 底部导航栏内容区
    const scrollHeight = safeArea.bottom - navbarHeight - bottomBarContentHeight
    this.setData({
      navigationBarHeight: navbarHeight,
      scrollHeight,
      headBackgroundValue: `#ffff url(${logoUrl}) no-repeat center ${posY}px/248rpx 72rpx`,
    })
    this.getServiceListData(options.id)
  },

  getServiceListData(id) {
    const page = this
    const mallId = getApp().globalData.mallId
    common.invokeAPI(
      `${getApp().globalData.domain}api/customv3/XTD/ContentConfig/Get`,
      { MallID: mallId, id: id },
      {
        successCallback: function(res) {
          if (res.m === 1 && res.d.bizCode === 1 && res?.d?.data) {
            const configData = res.d.data
            page.setData({ configData })
            const modules = configData.Modules || []
            const subCategoryIDs = modules.map(function(item) {
              return item.Id
            })
            if (subCategoryIDs.length === 0) return
            page.getArticleGroupBySubCategory(mallId, modules, subCategoryIDs)
          } else {
            common.showToast({ title: res?.d?.msg, icon: "none" })
          }
        },
      },
    )
  },

  // 根据 SubCategoryIDs 获取文章分组并合并数据
  getArticleGroupBySubCategory(mallId, modules, subCategoryIDs) {
    const page = this
    common.invokeAPI(
      `${
        getApp().globalData.domain
      }api/content/Article/GetArticleGroupBySubCategory`,
      { MallID: mallId, SubCategoryIDs: subCategoryIDs },
      {
        successCallback: function(articleRes) {
          if (articleRes.m === 1) {
            const articleGroups = articleRes.d || []
            // 根据 scid 与 module.Id 匹配合并数据
            const cardGroups = modules.map(function(module) {
              const matched = articleGroups.find(function(group) {
                return group.scid === module.Id
              })
              return {
                Id: module.Id,
                Name: module.Name,
                Image: module.Image,
                scn: matched ? matched.scn : module.Name,
                // com：列数，1 单列表（一行一个），2 双列表（一行两个）
                com: matched ? matched.com : 1,
                articles: matched ? matched.al : [],
              }
            })
            page.setData(
              {
                tabs: modules.map(function(m) {
                  return { id: m.Id, name: m.Name }
                }),
                cardGroups: cardGroups,
                activeTab: modules[0] ? modules[0].Id : 0,
              },
              function() {
                // 渲染完成后计算 tab 锚点距滚动区顶部的距离
                page.calcTabAnchorTop()
              },
            )
          }
        },
      },
    )
  },

  onShow() {
    // 页面显示
  },

  // 切换左侧分类
  onTabTap(e) {
    const id = parseInt(e.currentTarget.dataset.id, 10)
    this.setData({
      activeTab: id,
      // 列表滚动到对应分组锚点（锚点上移 82rpx，抵消吸顶栏遮盖）
      listScrollIntoView: `anchor-${id}`,
      // tab 自身滚动到可见
      tabScrollIntoView: `tab-${id}`,
    })
  },

  // 点击文章卡片，跳转文章详情
  onCardTap(e) {
    const id = e.currentTarget.dataset.id
    if (!id) return
    const domain = getApp().globalData.domain
    const mallId = getApp().globalData.mallId
    const url = `${domain}a/content/${mallId}/article/detail?id=${id}`
    common.goRoutePage(url)
  },

  // 计算 tab 原始位置距滚动区顶部的距离
  calcTabAnchorTop() {
    const page = this
    const query = wx.createSelectorQuery().in(this)
    query.select("#scroll-list").boundingClientRect()
    query.select("#tab-anchor").boundingClientRect()
    query.exec(function(rects) {
      const scrollRect = rects[0]
      const tabRect = rects[1]
      if (scrollRect && tabRect) {
        // tab 锚点距滚动区顶部的偏移量（当前 scrollTop 为 0 时）
        page.setData({ tabAnchorTop: tabRect.top - scrollRect.top })
      }
    })
  },

  // 列表滚动，判断是否吸顶
  onListScroll(e) {
    const scrollTop = e.detail.scrollTop
    const isTabSticky = scrollTop >= this.data.tabAnchorTop
    if (isTabSticky !== this.data.isTabSticky) {
      this.setData({ isTabSticky: isTabSticky })
    }
  },

  // 关闭弹框
  onClosePopup() {},

  // 阻止事件冒泡
  noop() {
    return false
  },
})
