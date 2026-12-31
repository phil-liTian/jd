// 自助累计消费照片容器组件
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 订单列表数据
    orderList: {
      type: Array,
      value: [],
    },
    // 当前订单索引
    currentIndex: {
      type: Number,
      value: 0,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    // 主题色
    themeColor: '#876f4e',
  },

  /**
   * 组件生命周期函数
   */
  lifetimes: {
    attached () {
      // 初始化主题
      this.initTheme()
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * 初始化主题
     */
    initTheme () {
      const systemInfo = wx.getSystemInfoSync()
      const isDarkMode = systemInfo.theme === 'dark'
      
      this.setData({
        themeColor: isDarkMode ? '#a68b5b' : '#876f4e',
      })
    },

    /**
     * 添加新订单
     */
    onAddPhoto () {
      const newOrder = {
        uploadList1: [], // 销售小票图片
        uploadList2: [], // 支付凭证图片
      }
      this.triggerEvent('addorder', { order: newOrder })
    },

    /**
     * 编辑订单
     */
    onEditOrder (e) {
      const { index } = e.currentTarget.dataset
      this.triggerEvent('editorder', { index })
    },

    /**
     * 删除订单
     */
    onDeleteOrder (e) {
      const { index } = e.currentTarget.dataset
      this.data.currentDeleteIndex = index
      this.setData({
        isShowDelete: true,
      })
    },
    onConfirmDelete () {
      this.triggerEvent('deleteorder', { index: this.data.currentDeleteIndex })
      this.onCancelDelete()
    },
    onCancelDelete () {
      this.setData({
        isShowDelete: false,
      })
    },
    /**
     * 获取订单的所有图片
     */
    getOrderImages (order) {
      const receiptImages = order.receiptImages || []
      const paymentImages = order.paymentImages || []
      return [...receiptImages, ...paymentImages]
    },

    /**
     * 获取订单图片数量
     */
    getOrderImageCount (order) {
      return this.getOrderImages(order).length
    },

    /**
     * 提交所有订单
     */
    onSubmit () {
      this.triggerEvent('submit')
    },
  },
})