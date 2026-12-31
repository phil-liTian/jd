import master from '../../../utils/app/master'
import {getOrderList, cancelReserve} from '../../../extra/apis/parkReservation'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getBottomMenu } from '../index/options'
Page(master.build({
  behaviors: [paginationBehaviors],
  data: {
    bottomMenu: getBottomMenu(),
    // 标签数据
    tabs: [
      { id: '', name: '全部' },
      { id: 0, name: '待入场' },
      { id: 1, name: '已入场' },
      { id: 2, name: '未入场' },
      { id: 3, name: '已取消' },
    ],
    // 当前选中的标签索引
    currentTabIndex: 0,
  },
  async getListApi (params) {
    const {tabs,currentTabIndex, list} = this.data
    const res =  await getOrderList({
      PageSize: params.pageSize,
      PageIndex: params.pageIndex,
      Status: tabs[currentTabIndex].id,
      LastId: list[list.length - 1]?.Id || 0,
    })
    return res.d.data?.map(n => ({
      ...n,
      AppointmentTime: n.AppointmentTime?.replace('T', ' '),
    }))
  },
  
  // 标签切换事件处理函数
  onTabClick (e) {
    const index = e.currentTarget.dataset.index
    this.setData({
      currentTabIndex: index,
    })
    // 这里可以根据选中的标签索引加载不同的数据
    this.resetPage()
  },
  
  
  // 取消预订
  cancelOrder (e) {
    const orderId = e.currentTarget.dataset.id
    // 这里实现取消预订的逻辑
    wx.showModal({
      title: '提示',
      content: '确定要取消此预订吗？',
      success: async (res) => {
        if (res.confirm) {
          try {
            // 调用取消API
            const result = await cancelReserve({
              OrderId: orderId,
            })
            if (result.d.bizCode === 1) {
              wx.showToast({
                title: '取消成功',
                icon: 'success',
              })
              // 取消成功后刷新列表
              this.resetPage()
            }
          } catch (error) {
            console.error('取消预订失败:', error)
            
          }
        }
      },
    })
  },
  resetPage () {
    this.data.pageIndex = 1
    this.data.list = []
    this.getList()
  },
  onLoad () {
    this.getList()
  },
}))
