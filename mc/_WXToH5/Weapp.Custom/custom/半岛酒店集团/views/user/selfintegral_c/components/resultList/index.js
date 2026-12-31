// 提交结果列表组件
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 订单列表数据（兼容原有orderList结构）
    orderList: {
      type: Array,
      value: [],
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    successIcon: 'https://i1.mallcoo.cn/sp_mall/8a51u67f-ef8e-402f-8a48-d195c13d4061.png',
    statusBg: 'https://i1.mallcoo.cn/sp_mall/895fu05e-1736-4686-b297-4845ac1979d8.jpg',
  },

  /**
   * 组件生命周期函数
   */
  lifetimes: {
  },

  /**
   * 数据监听器
   */
  observers: {
    'orderList': function (orderList) {
      this.convertOrderListToResultList(orderList)
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * 重试上传
     */
    onRetryUpload (e) {
      const { index } = e.currentTarget.dataset
      this.triggerEvent('retryupload', { index })
    },

    /**
     * 添加更多
     */
    onAddMore () {
      this.triggerEvent('addmore')
    },

    /**
     * 查看申请记录
     */
    onViewRecords () {
      this.triggerEvent('viewrecords')
    },

    /**
     * 将orderList转换为resultList格式
     */
    convertOrderListToResultList (orderList) {
      if (!orderList || !Array.isArray(orderList)) {
        this.setData({
          resultList: [],
          failedCount: 0,
        })
        return
      }
      const failedCount = orderList.filter(item => item.uploadStatus === 'failed').length
      this.setData({
        failedCount,
      })
    },
  },
})