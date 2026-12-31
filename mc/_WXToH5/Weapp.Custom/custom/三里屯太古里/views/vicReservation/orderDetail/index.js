import master from '../../../utils/app/master'
import { getReservationDetail, cancelVicReservation,getReservationConfig } from '../../../extra/apis/vicReservation'

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    // 预约详情数据
    reservationDetail: null,
    
    // 预约ID
    reservationId: null,
    
    // 预约码弹窗显示状态
    showReservationCodePopup: false,
  
    // 取消确认弹窗显示状态
    showCancelConfirmPopup: false,
    
    // 加载状态
    loading: true,
    
    // 错误状态
    error: null,
  },

  /**
   * 页面加载
   */
  onLoad (options) {
    this.getReservationConfig()
    const { id } = options
    if (id) {
      this.setData({ reservationId: id })
      this.getReservationDetail()
    } else {
      this.setData({
        loading: false,
        error: '缺少预约ID参数',
      })
    }
  },
  getReservationConfig () {
    getReservationConfig().then(res => {
      if(res.d.bizCode === 1) {
        this.setData({
          config: res.d.data ,
        })
      }
    })
  },
  /**
   * 获取预约详情
   */
  async getReservationDetail () {
    try {
      this.setData({ loading: true, error: null })
      
      const response = await getReservationDetail({
        MallID: this.getMallId(), // 添加必需的MallID参数
        reservationId: parseInt(this.data.reservationId),
      })

      if (response && response.d && response.d.bizCode === 1) {
        const detail = response.d.data
        
        // 处理预约详情数据
        const processedDetail = this.processReservationDetail(detail)
        
        this.setData({
          reservationDetail: processedDetail,
          loading: false,
        })
      } else {
        throw new Error(response?.d?.message || '获取预约详情失败')
      }
    } catch (error) {
      console.error('获取预约详情失败:', error)
      this.setData({
        loading: false,
        error: error.message || '获取预约详情失败，请重试',
      })
      
      wx.showToast({
        title: error.message || '获取预约详情失败',
        icon: 'none',
        duration: 2000,
      })
    }
  },

  /**
   * 获取商场ID
   */
  getMallId () {
    // 从全局配置或用户信息中获取MallID
    return getApp().globalData?.mallId || wx.getStorageSync('mallId') || 1
  },

  /**
   * 处理预约详情数据
   */
  processReservationDetail (detail) {
    const now = Date.now()
    const retrunTime = new Date( detail.cancelReturnTime.replace(/-/g, '/')).getTime()
    return {
      ...detail,
      canCancel: detail.status === 1,
      // 格式化下午茶信息
      hasAfternoonTeaDisplay: detail.hasAfternoonTea ? '已预约' : '未预约',
      // 格式化预约时间
      reservationTimeDisplay: detail.reservationTime,
      cancelReturnTime: detail.cancelReturnTime.split(' ')?.[1]?.replace(':00',''),
      canFreeReturn: retrunTime>now,
      
    }
  },

  /**
   * 格式化日期时间
   */
  formatDateTime (dateTimeStr) {
    try {
      const date = new Date(dateTimeStr)
      const year = date.getFullYear()
      const month = String(date.getMonth() + 1).padStart(2, '0')
      const day = String(date.getDate()).padStart(2, '0')
      const hours = String(date.getHours()).padStart(2, '0')
      const minutes = String(date.getMinutes()).padStart(2, '0')
      const seconds = String(date.getSeconds()).padStart(2, '0')
      
      return `${year}-${month}-${day} ${hours}:${minutes}:${seconds}`
    } catch (error) {
      console.error('时间格式化失败:', error)
      return dateTimeStr
    }
  },

  /**
   * 取消预约按钮点击
   */
  onCancelOrder () {
    if (!this.data.reservationDetail?.canCancel) {
      wx.showToast({
        title: '当前状态不能取消',
        icon: 'none',
        duration: 2000,
      })
      return
    }
    
    this.setData({
      showCancelConfirmPopup: true,
    })
  },

  /**
   * 取消订单请求
   */
  async cancelOrderRequest () {
    try {
      wx.showLoading({
        title: '取消中...',
        mask: true,
      })
      
      // 构建取消预约的API请求参数
      const cancelParams = {
        MallID: this.getMallId(),
        reservationId: parseInt(this.data.reservationId),
      }
      
      // 调用取消预约API
      const response = await cancelVicReservation(cancelParams)

      wx.hideLoading()

      if (response && response.d && response.d.bizCode === 1) {
        wx.showToast({
          title: '取消成功',
          icon: 'success',
          duration: 2000,
        })
        
        // 刷新预约详情
        setTimeout(() => {
          this.getReservationDetail()
        }, 1000)
      } else {
        throw new Error(response?.d?.message || '取消失败')
      }
    } catch (error) {
      wx.hideLoading()
      console.error('取消订单失败:', error)
      
      wx.showToast({
        title: error.message || '取消失败，请重试',
        icon: 'none',
        duration: 2000,
      })
    }
  },

  /**
   * 显示预约码弹窗
   */
  showReservationCode () {
    if (!this.data.reservationDetail) {
      wx.showToast({
        title: '预约信息加载中',
        icon: 'none',
        duration: 2000,
      })
      return
    }
    
    this.setData({
      showReservationCodePopup: true,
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
    console.log('用户选择保持预约')
  },

  /**
   * 确认取消预约
   */
  onConfirmCancelOrder () {
    this.hideCancelConfirm()
    this.cancelOrderRequest()
  },

  /**
   * 下拉刷新
   */
  onPullDownRefresh () {
    if (this.data.reservationId) {
      this.getReservationDetail().finally(() => {
        wx.stopPullDownRefresh()
      })
    } else {
      wx.stopPullDownRefresh()
    }
  },

  /**
   * 页面显示时刷新数据
   */
  onShow () {
    // 如果从其他页面返回，刷新数据
    if (this.data.reservationId && this.data.reservationDetail) {
      this.getReservationDetail()
    }
  },

  /**
   * 更新二维码（预约码弹窗回调）
   */
  onUpdateQRCode (e) {
    console.log('更新二维码:', e.detail)
    // 这里可以处理二维码更新逻辑
  },

}))