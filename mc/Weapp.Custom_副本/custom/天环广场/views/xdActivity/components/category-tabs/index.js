// 分类标签页组件
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 分类数据
    categories: {
      type: Array,
      value: [],
      observer (newVal) {
        this.setData({
          showList: [
            {
              id: '',
              name: '全部',
            },
            ...newVal,
          ],
        })
      },
    },

  
 
  },

  /**
   * 组件的初始数据
   */
  data: {
    activeTabIndex: 0,
  },


  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * 切换分类标签
     */
    switchCategory (e) {
      const { index, id } = e.currentTarget.dataset
      this.setData({
        activeTabIndex: index,

      })
      // 触发父组件事件
      this.triggerEvent('categorychange', {
        id,
      })
    },
    
    /**
     * 计算下划线指示器宽度
     */
  },


})