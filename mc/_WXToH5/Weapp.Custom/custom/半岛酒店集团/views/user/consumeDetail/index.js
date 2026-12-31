import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getConsumeByTradeId } from '../../../extra/apis/customV3'
import {getPayTypeName} from './PayType'

Page(master.build({
  data: {
    consumeDetail: {},
    loading: true,
    error: null,
  },
  

  onLoad (options) {
    // 获取消费详情ID或交易ID
    const { id, tradeId } = options
    if (id || tradeId) {
      this.loadConsumeDetail(id || tradeId)
    } else {
      this.setData({
        error: '缺少消费详情ID参数',
        loading: false,
      })
    }
  },

  /**
   * 加载消费详情数据
   */
  async loadConsumeDetail (tradeId) {
    try {
      this.setData({ loading: true, error: null })
      
      const response = await getConsumeByTradeId({ TradeID: tradeId })
      
      if (response && response.d && response.d.bizCode === 1) {
        const data = response.d.data
        const refundAmount = data.ReturnHistoryList?.reduce((res, n) => res + Number(n.ReturnAmount || 0) , 0) || 0
        // 处理和格式化数据
        const consumeDetail = {
          ...data,
          merchantName: data.ShopName || '',
          amount: data.Amount,
          refundAmount: parseFloat(refundAmount.toFixed(2)) || 0,
          consumeTime: common.dateFormat(data.TradeTime.replace(/-/g, '/'), 'yyyy.MM.dd HH:mm:ss'),
          paymentMethod: data.ConsumePayList?.map(n => getPayTypeName(n.PayType)).join(',') ,
          uploadTime: common.dateFormat(data.CreateTime.replace(/-/g, '/'), 'yyyy.MM.dd HH:mm:ss'),
          auditStatus: this.getAuditStatusText(this.options.AuditStatus),
          remark: data.Other || '',
          receiptImages: this.getReceiptImages(data),
          returnHistoryList: this.formatReturnHistoryList(data.ReturnHistoryList || []),
        }
        
        this.setData({
          consumeDetail,
          loading: false,
        })
      } else {
        throw new Error(response?.d?.msg || '获取消费详情失败')
      }
    } catch (error) {
      console.error('加载消费详情失败:', error)
      this.setData({
        error: error.message || '网络请求失败，请稍后重试',
        loading: false,
      })
    }
  },



  
  /**
   * 获取审核状态文本
   */
  getAuditStatusText (auditStatus) {
    const statusMap = {
      0: '待审核',
      1: '已通过',
      2: '已拒绝',
      3: '已扣减',
    }
    
    return statusMap[auditStatus] || '未知状态'
  },

  /**
   * 获取收据图片
   */
  getReceiptImages (data) {
    if (data.ReceiptImages && Array.isArray(data.ReceiptImages)) {
      return data.ReceiptImages
    }
    
    // 默认图片（可以根据实际需求调整）
    return []
  },

  /**
   * 格式化退款历史列表
   */
  formatReturnHistoryList (returnList) {
    if (!Array.isArray(returnList) || returnList.length === 0) {
      return []
    }
    
    return returnList.map(item => ({
      ...item,
      formattedReturnTime: common.dateFormat(item.ReturnTime.replace(/-/g, '/'), 'yyyy.MM.dd HH:mm:ss'),
      formattedReturnAmount: common.numSeparateFormat(item.ReturnAmount || 0),
      formattedComsumeBonus: common.numSeparateFormat(item.ComsumeBonus || '0'),
      formattedRealBonus: common.numSeparateFormat(item.RealBonus || '0'),
      formattedBonusAmountDifference: common.numSeparateFormat(item.BonusAmountDifference || '0'),
    }))
  },

  /**
   * 重试加载
   */
  onRetry () {
    const pages = getCurrentPages()
    const currentPage = pages[pages.length - 1]
    const options = currentPage.options
    
    const { id, tradeId } = options
    if (id || tradeId) {
      this.loadConsumeDetail(id || tradeId)
    }
  },
}))