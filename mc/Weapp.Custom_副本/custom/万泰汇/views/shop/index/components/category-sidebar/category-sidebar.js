Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 当前选中的分类
    activeCategory: {
      type: Number,
      value: 0,
    },
    // 筛选按钮高度
    filterButtonHeight: {
      type: Number,
      value: 0,
    },
    // 筛选按钮顶部位置
    filterButtonTop: {
      type: Number,
      value: 0,
    },
    // 是否显示下拉菜单
    showDropdown: {
      type: Boolean,
      value: false,
    },
    // 分类列表数据
    categories: {
      type: Array,
      value: [],
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    // 下拉菜单动态样式
    dropdownStyle: '',
  },

  /**
   * 属性观察器
   */
  observers: {
    'filterButtonHeight, filterButtonTop, showDropdown': function (height, top, show) {
      if (show && height && top !== undefined) {
        this.calculateDropdownPosition(height, top)
      }
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    loop() {},
    /**
     * 计算下拉菜单位置
     */
    calculateDropdownPosition: function (buttonHeight, buttonTop) {
      const systemInfo = wx.getSystemInfoSync()
      const windowHeight = systemInfo.windowHeight
      const dropdownHeight = 400 // 预估下拉菜单高度（rpx）
      
      // 转换为 px
      const dropdownHeightPx = dropdownHeight * systemInfo.windowWidth / 750
      
      let topValue = buttonTop + buttonHeight + 10 // 默认显示在按钮下方
      
      // 判断是否需要显示在上方
      if (buttonTop + buttonHeight + dropdownHeightPx > windowHeight) {
        topValue = buttonTop - dropdownHeightPx - 10
      }
      
      const dropdownStyle = `position: fixed; top: ${topValue}px; right: 24rpx; z-index: 1000;`
      
      this.setData({
        dropdownStyle: dropdownStyle,
      })
    },

    /**
     * 遮罩层点击事件
     */
    onMaskTap () {
      // 触发自定义事件，通知父组件关闭下拉菜单
      this.triggerEvent('categorychange', {
        category: this.properties.activeCategory, // 保持当前选中状态
        closeMask: true, // 标识是点击遮罩层关闭
      })
    },

    /**
     * 分类点击事件
     */
    onCategoryTap (e) {
      const category = e.currentTarget.dataset.category
      
      // 触发自定义事件，通知父组件分类变化
      this.triggerEvent('categorychange', {
        category: category,
      })
    },
  },
})