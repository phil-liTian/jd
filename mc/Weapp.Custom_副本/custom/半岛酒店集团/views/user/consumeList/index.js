import master from '../../../utils/app/master'
import common from '../../../utils/common'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import { getConsume, getConsumeList, getConsumeByTradeId } from '../../../extra/apis/customV3'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
Page(master.build({
  behaviors: [paginationBehaviors],
  /**
   * 页面的初始数据
   */
  data: {

    ...getPageUrl([
      {
        pre: 'custom',
        next: 'consumeDetail',
        name: 'consumeDetail',
      },
    ]),
    // 总消费数据
    totalConsume: {
      AllConsume: 0,
      HistoryConsume: 0,
      TodayConsume: 0,
    },
    // 消费记录列表
    list: [],
    // 年份
    currentYear: new Date().getFullYear(),
    isLoaded: false,
    iconConfig: {
      url: '',
      icon: 'https://i1.mallcoo.cn/sp_mall/8a5060fe-f8a5-4c53-9221-708ba0e66d5c.png',
    },
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad () {
    this.getTotalConsume()
    this.getList(true)
    this.setData({
      t: this.options.t,
    })
  },

  /**
   * 获取消费汇总信息
   */
  async getTotalConsume () {
    try {
      const res = await getConsume({
        PayType: this.options.t === 'visa' ? 16 : null,
      })
      if (res.d.bizCode === 1) {
        this.setData({
          totalConsume: Math.round(res.d.data.AllConsume),
        })
      }
    } catch (error) {
      console.error('获取消费汇总失败:', error)
    }
  },
  getList (clearList) {
    this.setData({
      isLoading: true,
    })
    const {pageSize, pageIndex} = this.data
    this.getListApi({pageSize, pageIndex}, clearList).then(nextList => {
      this.setData({
        list: nextList,
      })
      this.setData({
        isLoading: false,
      })
    }).catch(() => {
      this.setData({
        isLoading: false,
      })
    })
  },

  /**
     * 页面上拉触底事件的处理函数
     */
  onReachBottom () {
    const {isAll} = this.data
    if (!isAll) {
      this.data.pageIndex += 1
      this.getList(false)
    }
  },
  /**
   * 重写分页行为中的getListApi方法
   */
  async getListApi (params) {
    try {
      const res = await getConsumeList({
        pageIndex: params.pageIndex,
        pageSize: params.pageSize,
        PayType: this.options.t === 'visa' ? 16 : null,
      })
      this.setData({
        isLoaded: true,
      })
      if (res.d.bizCode === 1) {
        const nextList = res.d.data.ConsumeHistoryList
        this.setData({
          isAll: nextList?.length < params.pageSize,
        })
        return this.processConsumeData(nextList || [])
      } 
      return []
    } catch (error) {
      this.setData({
        isLoaded: true,
      })
      console.error('获取消费列表失败:', error)
      return []
    }
  },

  /**
   * 处理消费数据，转换为页面显示格式
   */
  processConsumeData (consumeList, isLoadMore = false) {
    // 使用Map进行临时分组，但最终转换为数组结构
    const dateMap = new Map()
    
    // 如果是加载更多，先保留现有的数据
    if (isLoadMore && this.data.list && this.data.list.length > 0) {
      this.data.list.forEach(group => {
        dateMap.set(group.date, {
          id: group.date,
          date: group.date,
          items: [...group.items], // 复制现有项目
        })
      })
    }
    
    // 处理新数据
    consumeList.forEach(item => {
      item.TradeTime = item.TradeTime.replace(/-/g, '/')
      const date = common.dateFormat(item.TradeTime, 'yyyy/MM/dd')
      
      // 如果该日期不存在，创建新的日期组
      if (!dateMap.has(date)) {
        dateMap.set(date, {
          id: date,
          date: date,
          items: [],
        })
      }
      
      const consumeItem = {
        ...item,
        merchant: item.ShopName || '',
        amount: item.Amount || 0,
        time: common.dateFormat(item.TradeTime, 'yyyy.MM.dd'),
        remark: item.Other || '',
        originalTime: item.TradeTime,
        returnHistoryList: null,
        isLoadingReturnHistory: false,
      }
      
      dateMap.get(date).items.push(consumeItem)
    })
    
    // 将Map转换为数组并排序
    const resultArray = Array.from(dateMap.values())
    resultArray.sort((a, b) => new Date(b.date) - new Date(a.date))
    
    return resultArray
    // 对每个日期组内的消费记录按时间排序
    // Object.values(groupedData).forEach(dateGroup => {
    //   dateGroup.items.sort((a, b) => new Date(b.originalTime) - new Date(a.originalTime))
    // })
    
    // // 转换为数组并按日期排序
    // return Object.values(groupedData).sort((a, b) => new Date(b.date) - new Date(a.date))
  },

  /**
   * 下拉刷新
   */
  onPullDownRefresh () {
    this.getTotalConsume()
    this.data.pageIndex = 1
    this.getList(true)
    wx.stopPullDownRefresh()
  },

  /**
   * 异步加载退货历史详情
   * @param {Object} consumeItem - 消费项目
   * @param {Object} groupedData - 分组数据
   * @param {string} date - 日期
   */
  async loadReturnHistoryForItem (consumeItem, groupedData, date) {
    try {
      // 标记正在加载
      consumeItem.isLoadingReturnHistory = true
      
      const res = await getConsumeByTradeId({
        TradeID: consumeItem.TradeID,
      })
      if (res.d.bizCode === 1 && res.d.data && res.d.data.ReturnHistoryList) {
        // 更新消费项目的退货历史列表
        consumeItem.returnHistoryList = res.d.data.ReturnHistoryList
        consumeItem.returnHistoryListRemarks = res.d.data.ReturnHistoryList?.map(n => n.Remarks)?.filter(n => n)
        
        // 更新页面数据
        this.updateConsumeItemInList(consumeItem, date)
      }
    } catch (error) {
      console.error('获取退货历史详情失败:', error)
    } finally {
      // 标记加载完成
      consumeItem.isLoadingReturnHistory = false
    }
  },

  /**
   * 更新列表中的消费项目数据
   * @param {Object} updatedItem - 更新后的消费项目
   * @param {string} date - 日期
   */
  updateConsumeItemInList (updatedItem, date) {
    const list = this.data.list
    const dateGroupIndex = list.findIndex(group => group.date === date)
    
    if (dateGroupIndex !== -1) {
      const itemIndex = list[dateGroupIndex].items.findIndex(item =>
        item.TradeID === updatedItem.TradeID
      )
      
      if (itemIndex !== -1) {
        // 更新特定项目的数据
        const updatePath = `list[${dateGroupIndex}].items[${itemIndex}]`
        this.setData({
          [updatePath]: updatedItem,
        })
      }
    }
  },
}))
