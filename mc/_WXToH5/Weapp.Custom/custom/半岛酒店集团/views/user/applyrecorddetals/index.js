import master from '../../../utils/app/master'
import { getPosTicketBonusDetails } from '../../../extra/apis/customV3'
import {applyRecordRevoke} from '../../../extra/apis/user.js'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
Page(master.build({
  data: {
    ...getPageUrl([ {
      pre: 'user',
      next: 'selfintegral',
      name: 'selfintegral',
    }]),
    detailData: {},
    loading: true,
    error: null,
  },
  
  onLoad () {
    // 页面加载时的逻辑
    this.loadDetailData()
  },
  
  onReady: function () {
    // 页面准备就绪
  },
  
  onShow: function () {
    // 页面显示
  },
  
  onHide: function () {
    // 页面隐藏
  },
  
  onUnload: function () {
    // 页面卸载
  },

  /**
   * 加载详情数据
   */
  async loadDetailData () {
    try {
      this.setData({ loading: true, error: null })
      
      const response = await getPosTicketBonusDetails({ consumeId: this.options.orderNo })
      
      if (response && response.d && response.d.bizCode === 1) {
        const data = response.d.data
        // 处理和格式化数据
        const refundAmount = data.ReturnHistoryList?.reduce((res, n) => res + Number(n.ReturnAmount || 0) , 0) || 0
        const detailData = {
          ...data,
          statusText: this.getStatusText(data.Status, refundAmount),
          refundAmount,
        }
        
        this.setData({
          detailData,
          loading: false,
        })
      } else {
        throw new Error(response?.d?.msg || '获取申请记录详情失败')
      }
    } catch (error) {
      console.error('加载申请记录详情失败:', error)
      this.setData({
        error: error.message || '网络请求失败，请稍后重试',
        loading: false,
      })
    }
  },

  /**
   * 获取状态文本
   */
  getStatusText (status, refundAmount) {
 
    if(status === -2 || status === 0){
      return '待审核'
    }
    if(status === -1){
      return '审核未通过'
    }
    return refundAmount ? '已扣减' : '已累计'

  },

  
  onCancelApply (id) {
    applyRecordRevoke({id})
  },
  // 重新上传
  onReapply () {
    const item = this.data.detailData
    // this.onCancelApply(item.ID)
    this.gotoPage({
      currentTarget: {
        dataset: {
          routetype: 'redirectTo',
          url: `${this.data.selfintegralUrl}?imageList=${encodeURIComponent(JSON.stringify(item.PosTicketPhotoList))}`,
        },
      },
    })
  },
}))