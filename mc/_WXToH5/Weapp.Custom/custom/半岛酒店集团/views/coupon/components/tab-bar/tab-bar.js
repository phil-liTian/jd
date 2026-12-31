// 引入API接口
import { getCategoryTypes }  from '../../../../extra/apis/coupon'
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 是否自动加载分类数据
    autoLoad: {
      type: Boolean,
      value: true,
    },
    indicatorColor: {
      type: String,
      value: '#876f4e',
    },
    textColor: {
      type: String,
      value: '#000000',
    },
    inactiveOpacity: {
      type: Number,
      value: 0.3,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    tabCount: 0,
    categoryTabs: [],
    loading: false,
    error: null,
    // 当前选中的主分类索引
    currentIndex: 0,
    // 当前选中的子分类索引
    currentSubIndex: 0,
  },

  /**
   * 组件生命周期
   */
  lifetimes: {
    attached () {
      if (this.properties.autoLoad) {
        this.loadCategoryTypes()
      }
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * 加载分类数据
     */
    async loadCategoryTypes () {
      this.setData({ loading: true, error: null })
      
      try {
        const res = await getCategoryTypes()
        if (res.d.bizCode === 1 && res.d.data) {
          const categoryTabs = res.d.data.map(category => ({
            categoryId: category.categoryId,
            categoryName: category.categoryName,
            items: category.items || [],
          }))
          
          this.setData({
            categoryTabs,
            tabCount: Math.min(categoryTabs.length, 6),
            loading: false,
          })
          
          // 触发初始选择事件
          if (categoryTabs.length > 0) {
            this.handleInitialSelection()
          }
        } else {
          throw new Error(res.msg || '获取分类数据失败')
        }
      } catch (error) {
        this.setData({ 
          error: error.message || '加载失败',
          loading: false, 
        })
      }
    },

    /**
     * 统一的分类变更事件
     */
    categorychange () {
      const { categoryTabs, currentIndex, currentSubIndex } = this.data
      const category = categoryTabs[currentIndex]
      
      if (!category) return
      
      const item = category.items[currentSubIndex]
      const categoryId = category.categoryId
      const itemId = item ? item.itemId : null
      
      this.triggerEvent('change', {
        categoryId,
        subCategoryId: itemId,
      })
    },

    /**
     * 处理初始选择
     */
    handleInitialSelection () {
      this.categorychange()
    },
    /**
     * 手动刷新分类数据
     */
    refresh () {
      this.loadCategoryTypes()
    },

    /**
     * 主分类切换
     */
    onTabTap (e) {
      const { index } = e.currentTarget.dataset
      const { categoryTabs } = this.data
      
      if (index !== this.data.currentIndex && categoryTabs[index]) {
        this.setData({
          currentIndex: index,
          currentSubIndex: index === 0 ? 0 : '',
        })
        
        this.categorychange()
      }
    },

    /**
     * 子分类切换
     */
    onSubTabTap (e) {
      const { index, subIndex } = e.currentTarget.dataset
      const { categoryTabs } = this.data
      
      if (index === this.data.currentIndex && categoryTabs[index]) {
        const item = categoryTabs[index].items[subIndex]
        
        if (item && subIndex !== this.data.currentSubIndex) {
          this.setData({ currentSubIndex: subIndex })
          
          this.categorychange()
        }
      }
    },

    /**
     * 获取当前选中的分类信息
     */
    getCurrentSelection () {
      const { categoryTabs, currentIndex, currentSubIndex } = this.data
      const category = categoryTabs[currentIndex]
      
      if (!category) return null
      
      const item = category.items[currentSubIndex]
      
      return {
        categoryId: category.categoryId,
        categoryName: category.categoryName,
        itemId: item ? item.itemId : null,
        itemName: item ? item.itemName : null,
        index: currentIndex,
        subIndex: currentSubIndex,
      }
    },
  },
})