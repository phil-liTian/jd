import { getHelpCenterConfig } from '../../../extra/apis/config'
import { getArticleList, getArticleCategoryList } from '../../../extra/apis/article'

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
const { withSearchIndex, searchFilter } = require('./searchMatch')


Page(master.build({
  data: {
    // 搜索图标
    searchIcon: 'https://i1.mallcoo.cn/sp_mall/8cc267ba-30cb-4028-9f86-8becbeb19d1a.png',
    // 当前banner索引
    bannerCurrent: 0,
    // 页面配置
    pageConfig: null,
    // 子分类列表
    categoryList: [],
    // 当前选中的分类
    currentCategoryId: null,
    // 问题列表
    questionList: [],
    // 分页参数
    page: 1,
    pageSize: 10,
    hasMore: true,
    loading: false,
    // 搜索弹窗显示状态
    showSearchModal: false,
    // 搜索关键词
    searchKeyword: '',
    // 搜索结果列表（对当前分类问题列表按 title 前端过滤）
    searchResultList: [],
  },

  onLoad () {
    this.loadPageConfig()
  },

  onPullDownRefresh () {
    this.setData({
      page: 1,
      questionList: [],
      hasMore: true,
    })
    this.loadPageConfig().finally(() => {
      wx.stopPullDownRefresh()
    })
  },

  onReachBottom () {
    const { hasMore, loading } = this.data
    if (hasMore && !loading) {
      this.loadAllQuestions()
    }
  },

  // 加载页面配置
  async loadPageConfig () {
    const config = await getHelpCenterConfig()
    console.log('[help] 配置中心返回:', config)
    // 判断是否显示：非明确隐藏即显示
    const isVisible = v => v !== false && v !== 0 && v !== '0' && v !== 'false'
    const pageConfig = {
      banner: (config.banner || []).filter(item => item.image),
      selfService: (config.selfService || []).filter(item => item.name && isVisible(item.show)),
      articleCategoryId: config.articleCategoryId,
      contactBar: (config.contactBar || config.fixedMenu || []).filter(item => item.name && isVisible(item.show)),
    }
    console.log('[help] selfService原始长度:', (config.selfService || []).length, '过滤后:', pageConfig.selfService.length)
    console.log('[help] 每个selfService项:', (config.selfService || []).map(item => ({ name: item.name, icon: item.icon, show: item.show, isVisible: isVisible(item.show) })))
    console.log('[help] 过滤后 pageConfig:', JSON.stringify(pageConfig))
    this.setData({ pageConfig }, async () => {
      if (pageConfig.articleCategoryId) {
        // 先加载子分类
        await this.loadCategoryList(pageConfig.articleCategoryId)
      } else {
        console.log('[help] 无分类ID,不加载问题列表')
      }
    })
    return config
  },

  // 加载子分类列表
  async loadCategoryList (parentId) {
    try {
      const res = await getArticleCategoryList({
        mallid: getApp().globalData.mallId,
        pid: parentId,
        pi: 1,
        ps: 20,
        _type: 3,
      })
      const rawList = res?.d?.l || []
      console.log('[help] 子分类返回:', rawList)
      // 过滤掉banner分类，只保留实际问题分类
      const categoryList = rawList
        .filter(item => !item.t.includes('banner'))
        .map(item => ({
          id: item.ID,
          name: item.t,
          icon: item.p,
        }))
      console.log('[help] 过滤后的子分类:', categoryList)
      // 保存父分类ID
      this.parentCategoryId = parentId
      this.setData({ 
        categoryList, 
        currentCategoryId: categoryList.length > 0 ? categoryList[0].id : null, 
      }, () => {
        if (categoryList.length > 0) {
          this.loadAllQuestions()
        }
      })
    } catch (error) {
      console.error('[help] 加载子分类失败:', error)
      this.setData({ categoryList: [] })
    }
  },

  // banner切换
  onBannerChange (e) {
    this.setData({ bannerCurrent: e.detail.current })
  },

  // 切换分类
  onCategoryChange (e) {
    const { categoryId } = e.currentTarget.dataset
    const { currentCategoryId } = this.data
    if (currentCategoryId === categoryId) return
    this.setData({
      currentCategoryId: categoryId,
    })
    // 从缓存中取对应分类的问题列表
    this.applyCategoryQuestions(categoryId)
  },

  // 根据分类ID从全量缓存中取出对应问题并渲染
  applyCategoryQuestions (categoryId) {
    const list = (this.questionsByCategory && this.questionsByCategory[categoryId]) || []
    this.setData({
      questionList: list,
      hasMore: false,
    })
  },

  // 打开搜索弹窗
  onOpenSearch () {
    this.setData({
      showSearchModal: true,
      searchKeyword: '',
      // 输入后才展示结果，默认为空
      searchResultList: [],
    })
  },

  // 关闭搜索弹窗
  onCloseSearch () {
    this.setData({ showSearchModal: false })
  },

  // 搜索输入：跨所有分类做智能过滤(多关键词/中文/拼音/首字母/逐字)
  onSearchInput (e) {
    const keyword = e.detail.value || ''
    const all = this.allQuestions || []
    const searchResultList = searchFilter(all, keyword)
    this.setData({ searchKeyword: keyword, searchResultList })
  },

  // 点击搜索（确认键）
  onSearch () {
    const { searchKeyword } = this.data
    const all = this.allQuestions || []
    const searchResultList = searchFilter(all, searchKeyword)
    this.setData({ searchResultList })
  },

  // 加载全部问题（一次拉取，按 scid 分组缓存到各二级分类）
  async loadAllQuestions () {
    const { loading } = this.data
    if (loading) return
    if (!this.parentCategoryId) return

    this.setData({ loading: true })

    try {
      const params = {
        cid: this.parentCategoryId, // 配置的父分类ID
        pi: 1,
        ps: 999,
        showArt: 1,
      }
      const res = await getArticleList(params)
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
      const rawList = res?.d?.l || []
      console.log('[help] 文章全量列表长度:', rawList.length)
      // 归一化文章数据为统一字段（并预生成搜索索引：中文/拼音/首字母）
      const allQuestions = rawList.map(item => withSearchIndex({
        id: item.ID,
        title: item.t,
        scid: item.scid,
      }))
      // 按 scid 分组缓存到各二级分类
      const questionsByCategory = {}
      allQuestions.forEach(item => {
        if (item.scid === null || item.scid === undefined) return
        if (!questionsByCategory[item.scid]) questionsByCategory[item.scid] = []
        questionsByCategory[item.scid].push(item)
      })
      this.allQuestions = allQuestions
      this.questionsByCategory = questionsByCategory
      // 渲染当前选中分类
      this.applyCategoryQuestions(this.data.currentCategoryId)
    } catch (error) {
      wx.showToast({
        title: '加载失败',
        icon: 'none',
      })
    } finally {
      this.setData({ loading: false })
    }
  },

  // 点击问题跳转文章详情
  onQuestionTap (e) {
    const { id } = e.currentTarget.dataset
    // 优先从全量数据查找，兼容搜索结果（可能不在当前分类）
    const source = this.allQuestions || this.data.questionList
    const item = source.find(q => q.id === id)
    if (!item) return
    const domain = getApp().globalData.domain
    const mallId = getApp().globalData.mallId
    const url = `${domain}a/content/${mallId}/article/detail?id=${id}&t=${item.title || ''}`
    common.goRoutePage(url)
  },

  // 跳转链接
  onNavigate (e) {
    const { link } = e.currentTarget.dataset
    const url = link?.Url
    if (!url) return

    // 支持 #phone 格式拨打电话，如 #phone=13800138000
    if (url.includes('#phone')) {
      const phone = this._extractPhoneFromUrl(url)
      if (phone) {
        wx.makePhoneCall({ phoneNumber: phone })
        return
      }
    }

    common.goRoutePage(url)
  },

  // 从 url 中提取 phone 参数
  _extractPhoneFromUrl (url) {
    const hashIndex = url.indexOf('#')
    if (hashIndex === -1) return ''
    const hash = url.substring(hashIndex + 1)
    // 支持 #phone=xxx 和 #phone&xxx 两种格式
    const phoneMatch = hash.match(/phone[=&]([^&#\s]+)/)
    if (phoneMatch) return phoneMatch[1]
    // 也支持 #phone 后面直接跟号码的情况
    const directMatch = hash.match(/phone(.+)/)
    if (directMatch) {
      const val = directMatch[1].replace(/^[=&]/, '')
      if (val) return val
    }
    return ''
  },

 
}))
