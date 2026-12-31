import master from '../../../utils/app/master'
import {getPageUrl, goBack} from '../../../extra/extraUtils/extraUtils'
import {getReservationDetail} from '../../../extra/apis/vicReservation'

Page(master.build({
  data: {
    // 预约详情数据
    reservationDetail: null,
    // 加载状态
    loading: true,
    // 错误状态
    error: null,
    // 格式化后的显示数据
    displayData: {
      time: '',
      peopleCount: '',
      teaName: '',
      teaImage: '',
      pointsConsumed: 0,
      hasAfternoonTea: false,
    },
    ...getPageUrl([
      {pre: 'custom', next: 'tgl/vicOrderDetail', name: 'vicOrderDetail'},
    ]),
  },
  goBack,
  async onLoad (options) {
    // 获取预约ID参数
    const reservationId = options.id
    
    if (!reservationId) {
      this.setData({
        error: '缺少预约ID参数',
        loading: false,
      })
      wx.showToast({
        title: '参数错误',
        icon: 'none',
      })
      return
    }

    // 加载预约详情
    await this.loadReservationDetail(reservationId)
  },

  /**
   * 加载预约详情
   */
  async loadReservationDetail (reservationId) {
    try {
      this.setData({
        loading: true,
        error: null,
      })

      const result = await getReservationDetail({
        reservationId: parseInt(reservationId),
      })

      if (result && result.d.bizCode === 1) {
        const detail = result.d.data
        
        // 格式化显示数据
        const displayData = this.formatDisplayData(detail)
        
        this.setData({
          reservationDetail: detail,
          displayData: displayData,
          loading: false,
        })
      } else {
        throw new Error(result?.d?.msg || '获取预约详情失败')
      }
    } catch (error) {
      console.error('加载预约详情失败:', error)
      this.setData({
        error: error.message || '获取预约详情失败',
        loading: false,
      })
      wx.showToast({
        title: '获取预约详情失败',
        icon: 'none',
      })
    }
  },

  /**
   * 格式化显示数据
   */
  formatDisplayData (detail) {
    // 格式化日期时间显示
    
    let timeDisplay = ''
    timeDisplay = `${detail.reservationDate} ${detail.reservationDatePre?.replace('星期', '周')} ${detail.reservationSession}`

    // 格式化人数显示
    const peopleCountDisplay = `${detail.personCount || 1} 人`

    // 下午茶信息
    const hasAfternoonTea = detail.hasAfternoonTea || false
    const afternoonTeaPackage = detail.afternoonTeaPackage || {}
    
    return {
      time: timeDisplay,
      peopleCount: peopleCountDisplay,
      teaName: afternoonTeaPackage.packageName || '',
      teaImage: afternoonTeaPackage.packageImage || '',
      pointsConsumed: detail.consumedPoints || 0,
      hasAfternoonTea: hasAfternoonTea,
      reservationNo: detail.reservationNo || '',
      status: detail.status || 1,
      statusDesc: detail.statusDesc || '待使用',
    }
  },

  onShow () {
    // 页面显示时的处理
    console.log('预约结果页显示')
  },

  /**
   * 确认按钮点击事件
   */
  onConfirm () {
    wx.navigateBack({
      delta: 1,
    })
  },

  /**
   * 查看订单详情按钮点击事件
   */
  onViewOrderDetail () {
    const { reservationDetail } = this.data
    
    if (!reservationDetail) {
      wx.showToast({
        title: '预约信息不存在',
        icon: 'none',
      })
      return
    }

    // 跳转到订单详情页，传递预约ID
    wx.navigateTo({
      url: `${this.data.vicOrderDetailUrl}?id=${reservationDetail.reservationId || ''}`,
    })
  },

  /**
   * 重新加载数据
   */
  onRetry () {
    const pages = getCurrentPages()
    const currentPage = pages[pages.length - 1]
    const options = currentPage.options
    
    if (options.id) {
      this.loadReservationDetail(options.id)
    }
  },

  /**
   * 分享功能
   */
  onShareAppMessage () {
    return {
      title: '预约成功！',
      path: '/custom/三里屯太古里/views/vicReservation/result/index',
      imageUrl: '',
    }
  },

  /**
   * 分享到朋友圈
   */
  onShareTimeline () {
    return {
      title: '预约成功！',
      query: '',
      imageUrl: '',
    }
  },
}))