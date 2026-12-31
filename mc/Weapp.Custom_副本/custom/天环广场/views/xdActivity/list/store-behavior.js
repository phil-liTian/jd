import { getShopList } from '../../../extra/apis/home'

export const storeBehavior = Behavior({
  data: {
    // 店铺列表数据
    storeList: [],
    // 分页数据
    pageIndex: 1,
    pageSize: 10,
    hasMore: true,
    isLoading: false,
    totalCount: 0,
    // 当前正在加载的分类索引（用于currentCategoryId为空时的顺序加载）
    currentCategoryIndex: 0,
  },

  methods: {
    /**
     * 加载店铺列表
     * @param {boolean} isRefresh - 是否刷新数据
     */
    async loadStoreList (isRefresh = false) {
      if (isRefresh) {
        this.data.hasMore = false
      }
      if (this.data.isLoading || (!isRefresh && !this.data.hasMore)) {
        return
      }
      this.data.isLoading = true

      try {
        // 如果currentCategoryId为空，按categories顺序加载
        if (!this.data.currentCategoryId && this.data.categories && this.data.categories.length > 0) {
          await this.loadStoresByCategories(isRefresh)
        } else {
          // 正常按分类ID加载
          await this.loadStoresByCategoryId(isRefresh)
        }
      } catch (error) {
        console.error('获取店铺列表异常:', error)
      } finally {
        this.setData({ isLoading: false })
      }
    },

    /**
     * 按分类ID加载店铺
     * @param {boolean} isRefresh - 是否刷新数据
     */
    async loadStoresByCategoryId (isRefresh = false) {
      const pageIndex = isRefresh ? 1 : this.data.pageIndex
      const params = {
        pageIndex,
        pageSize: this.data.pageSize,
        CategoryID: this.data.currentCategoryId || undefined,
        Key: this.data.searchKeyword || undefined,
      }
      const res = await getShopList(params)
      
      if (res.d && res.m === 1) {
        const { ShopList = [], TotalCount = 0 } = res.d || {}
        
        const newStoreList = isRefresh ? ShopList : [...this.data.storeList, ...ShopList]
        const hasMore = ShopList.length >= this.data.pageSize
        const nextPageIndex = isRefresh ? 2 : pageIndex + 1
        this.setData({
          storeList: newStoreList,
          hasMore,
          pageIndex: nextPageIndex,
          totalCount: TotalCount,
        })
      } else {
        console.error('获取店铺列表失败:', res.msg)
      }
    },

    /**
     * 按categories顺序加载店铺
     * @param {boolean} isRefresh - 是否刷新数据
     */
    async loadStoresByCategories (isRefresh = false) {
      if (isRefresh) {
        this.setData({
          currentCategoryIndex: 0,
          storeList: [],
          pageIndex: 1,
          hasMore: true,
        })
      }

      const { categories, searchKeyword, pageSize } = this.data
      const { currentCategoryIndex } = this.data
      
      let currentIndex = currentCategoryIndex
      let hasMoreCategories = currentIndex < categories.length
      let hasMoreInCurrentCategory = true
      let currentPageIndex = this.data.pageIndex
      let loadedInThisCall = 0
      
      // 继续加载直到达到pageSize或没有更多数据
      while (loadedInThisCall < pageSize && hasMoreCategories) {
        const currentCategory = categories[currentIndex]
        const params = {
          pageIndex: currentPageIndex,
          pageSize: pageSize, // 使用固定的pageSize，多加载没关系
          CategoryID: currentCategory.id,
          Key: searchKeyword || undefined,
        }

        try {
          const res = await getShopList(params)
          
          if (res.d && res.m === 1) {
            const { ShopList = [] } = res.d || {}
            
            if (ShopList.length > 0) {
              // 添加分类信息到店铺数据
              const storesWithCategory = ShopList.map(store => ({
                ...store,
                categoryName: currentCategory.name,
                categoryId: currentCategory.id,
              }))
              
              this.setData({
                storeList: [...this.data.storeList, ...storesWithCategory],
              })
              
              loadedInThisCall += ShopList.length
              
              // 检查当前分类是否还有更多数据
              if (ShopList.length < params.pageSize) {
                hasMoreInCurrentCategory = false
                currentIndex++
                currentPageIndex = 1
              } else {
                currentPageIndex++
              }
            } else {
              // 当前分类没有数据，切换到下一个分类
              hasMoreInCurrentCategory = false
              currentIndex++
              currentPageIndex = 1
            }
            
            hasMoreCategories = currentIndex < categories.length
          } else {
            currentIndex++
            currentPageIndex = 1
            hasMoreCategories = currentIndex < categories.length
          }
        } catch (error) {
          currentIndex++
          currentPageIndex = 1
          hasMoreCategories = currentIndex < categories.length
        }
      }

      // 更新状态
      const hasMore = hasMoreCategories || hasMoreInCurrentCategory
      this.setData({
        currentCategoryIndex: currentIndex,
        pageIndex: currentPageIndex,
        hasMore,
        totalCount: this.data.storeList.length,
      })
    },

    /**
     * 刷新店铺列表
     */
    refreshStoreList () {
      return this.loadStoreList(true)
    },

    /**
     * 加载更多店铺
     */
    loadMoreStores () {
      return this.loadStoreList(false)
    },

    /**
     * 重置店铺列表状态
     */
    resetStoreList () {
      this.setData({
        storeList: [],
        pageIndex: 1,
        hasMore: true,
        currentCategoryIndex: 0,
        totalCount: 0,
      })
    },
  },
})