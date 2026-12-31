import master from '../../../utils/app/master'
import common from '../../../utils/common'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
import {getPosTicketBonusV2} from '../../../extra/apis/customV3'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
import {applyRecordRevoke} from '../../../extra/apis/user.js'
Page(
  master.build({
    behaviors: [paginationBehaviors],
    data: {
      ...getPageUrl([{
        pre: 'user',
        next: 'applyRecordDetals?orderNo=',
        name: 'detail',
      }, {
        pre: 'user',
        next: 'selfintegral',
        name: 'selfintegral',
      }]),
      iconConfig: {
        url: '',
        icon: 'https://i1.mallcoo.cn/sp_mall/8a5060fe-f8a5-4c53-9221-708ba0e66d5c.png',
      },
      yearType: 0,
      yearTypeList: [],
      // 申请记录数据
      list: [],
      isAll: false,
      pageIndex: 1,
      pageSize: 10,
    },
    
    onLoad: function () {
      // 初始化年份选择器
      this.initYearSelector()
      
      // 加载申请记录数据
      this.loadApplyRecords(true)
    },
    
    // 初始化年份选择器
    initYearSelector: function () {
      const date = new Date()
      this.setData({
        yearTypeList: ['今年', date.getFullYear() - 1 ],
      })
    },

    // 年份类型切换
    changeYearType (e) {
      const {index} = e.currentTarget.dataset
      this.setData({
        yearType: index,
      })
      this.loadApplyRecords()
    },
    // 加载申请记录
    loadApplyRecords () {
      this.data.pageIndex = 1
      this.data.list = []
      this.data.isAll = false
      this.getList(true)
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
    // 处理消费数据，按日期分类（忽略排序）
    processConsumeData (list) {
      const groupedData = this.data.list
      // 按日期分组
      list.forEach(item => {
        // 使用CreateTime作为时间字段（getPosTicketBonusV2接口数据）
        const timeField = item.CreateTime
        if (!timeField) return
        
        const date = common.dateFormat(timeField, 'yyyy/MM/dd')
        if (!groupedData[date]) {
          groupedData[date] = {
            id: date,
            date: date,
            items: [],
          }
        }
        groupedData[date].items.push({
          ...item,
          Status: item.Status === -2 ? 0 : item.Status,
          refundAmount: item.ReturnHistoryList?.reduce((res, n) => res + Number(n.ReturnAmount || 0) , 0) || 0,
        })
      })
      
      // 返回按日期分组的数组（不排序）
      return Object.values(groupedData)
    },
    async getListApi (params) {
      try {
        const res = await getPosTicketBonusV2({
          ...params,
          dateType: this.data.yearType === 0 ? 2 : 1,
        })
        if (res.d.bizCode === 1) {
          const data = res.d.data || []
          // 使用processConsumeData处理数据
          const processedData = this.processConsumeData(data)
          this.setData({
            isAll: data.length < params.pageSize,
          })
          return processedData
        } else {
          console.error('获取申请记录失败:', res.msg)
          wx.showToast({
            title: res.msg || '获取数据失败',
            icon: 'none',
          })
          return []
        }
      } catch (error) {
        console.error('获取申请记录异常:', error)
        wx.showToast({
          title: '网络请求失败',
          icon: 'none',
        })
        return []
      }
    },
    onCancelApply (id) {
      applyRecordRevoke({id})
    },
    // 重新上传
    onReapply ({currentTarget: {dataset: {item}}}) {
      this.onCancelApply(item.ID)
      this.gotoPage({
        currentTarget: {
          dataset: {
            url: `${this.data.selfintegralUrl}?imageList=${encodeURIComponent(JSON.stringify(item.PosTicketPhotoList))}`,
            routetype: 'redirectTo',
          },
        },
      })
      this.loadApplyRecords()
    },
  })
)
