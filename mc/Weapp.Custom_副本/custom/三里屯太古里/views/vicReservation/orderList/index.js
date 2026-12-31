import master from '../../../utils/app/master'
import { getReservationRecord, cancelVicReservation  } from '../../../extra/apis/vicReservation'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'

Page(master.build({
  behaviors: [paginationBehaviors],
  data: {
    ...getPageUrl([
      {pre: 'custom', next: 'tgl/vicOrderDetail', name: 'vicOrderDetail'},
    ]),
    currentFilter: '', // 当前筛选状态
    filterOptions: [
      { type: '', label: '全部' },
      { type: 1, label: '待使用' },
      { type: 3, label: '已使用' },
      { type: 4, label: '已取消' },
      { type: 5, label: '已过期' },
    ],
    // 预约码弹窗显示状态
    showReservationCodePopup: false,
    // 预约码数据
    reservationCodeData: {
     
    },
    // 取消确认弹窗显示状态
    showCancelConfirmPopup: false,
    // 取消确认数据
    cancelConfirmData: {
 
    },
  },

  onLoad () {
    this.getList()
  },
  initList () {
    this.data.pageIndex = 1
    // 重新加载数据以应用筛选
    this.getList(true)
  },
  async getListApi (params) {
    // 调用API获取订单列表
    const response = await getReservationRecord({
      ...params,
      status: this.data.currentFilter,
      
    })
    return this.processApiOrderList(response.d.data)
  },
  /**
   * 处理API返回的订单列表数据
   */
  processApiOrderList (apiOrderList) {
    if (!Array.isArray(apiOrderList)) {
      return []
    }
    const now = Date.now()
   
    return apiOrderList.map(order => {
      // 格式化时间显示
      const formatTime = (order) => {
        return `${order.reservationDate} ${order.reservationSession}`
      }
      const retrunTime = new Date( order?.cancelReturnTime?.replace(/-/g, '/')).getTime()

      // 处理订单数据
      const processedOrder = {
        ...order,
        reservationDatePre: order.reservationDatePre?.replace('星期','周'),
        time: formatTime(order),
        cancelReturnTime: order?.cancelReturnTime?.split(' ')?.[1]?.replace(':00',''),
        cancelReturnTimeOrigin: order?.cancelReturnTime,
        canFreeReturn: retrunTime > now,
      }
      return processedOrder
    })
  },

  /**
   * 筛选条件变化
   */
  onFilterChange (e) {
    const filterType = e.currentTarget.dataset.type
    this.setData({
      currentFilter: filterType,
    })
    this.initList()
    
  },

  /**
   * 取消预约
   */
  onCancelOrder (e) {
    const item = e.currentTarget.dataset.item

    this.setData({
      cancelConfirmData: item,
      showCancelConfirmPopup: true,
    })
  },

  /**
   * 取消订单请求
   */
  async cancelOrderRequest () {
    try {
      const {cancelConfirmData} = this.data
      // 构建取消预约的API请求参数
      const cancelParams = {
        reservationId: cancelConfirmData.reservationId,
        cancelReason: '用户主动取消',
      }
      // 调用取消预约API
      const response = await cancelVicReservation(cancelParams)
      

      if (response && response.d && response.d.bizCode === 1) {
        wx.showToast({
          title: '取消成功',
          icon: 'success',
          duration: 2000,
        })
        
        // 刷新订单列表
        setTimeout(() => {
          this.initList()
        }, 1000)
      } else {
        throw new Error(response.message || '取消失败')
      }
    } catch (error) {
      console.error('取消订单失败:', error)
      
      
      wx.showToast({
        title: error.message || '取消失败，请重试',
        icon: 'none',
        duration: 2000,
      })
    }
  },

  /**
   * 显示预约码
   */
  onShowReservationCode (e) {
    const item = e.currentTarget.dataset.item
    this.setData({
      showReservationCodePopup: true,
      currentItem: item,
    })
  },

  /**
   * 隐藏预约码弹窗
   */
  hideReservationCode () {
    this.setData({
      showReservationCodePopup: false,
    })
  },
  /**
   * 隐藏取消确认弹窗
   */
  hideCancelConfirm () {
    this.setData({
      showCancelConfirmPopup: false,
    })
  },

  /**
   * 保持预约
   */
  onKeepReservation () {
    this.hideCancelConfirm()
    // 可以添加保持预约的相关逻辑
    console.log('用户选择保持预约')
  },

  /**
   * 确认取消预约
   */
  onConfirmCancelOrder (e) {
    const { reservationData } = e.detail
    const orderId = reservationData.orderId
    
    this.hideCancelConfirm()
    this.cancelOrderRequest(orderId)
  },

}))