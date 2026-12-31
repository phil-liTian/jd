import master from '../../../utils/app/master.js'
import common from '../../../utils/common'
import paginationBehaviors from '../../../extra/behaviors/paginationBehaviors'
const api = require('../../../utils/config/api.js')
const OperationTypes = {
  100000000: '行为获赠',
  100000001: '退单积分',
  100000002: '基础积分',
  100000003: '促销积分',
  100000004: '积分换礼',
  100000005: '积分调整',
  100000006: '取消换礼',
  100000007: '积分过期',
  100000008: '宽限期积分',
  100000009: '宽限期积分过期',
  100000010: '待审批',
  100000011: '审批不通过',
  100000012: '退单不同意返还',
  100000013: '促销换礼(优惠分换礼)',
  100000014: '促销换礼',
}
Page(
  master.build({
    behaviors: [paginationBehaviors],
    data: {
      tabIndex: 1,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      obj: {},
      url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/hl/pointshop?t=1`,
      status: 0,
      PageIndex: 0,
      arr: [],
      isShow: false,
      yearArr: [],
      monthArr: [],
      filterData: {
        year: 0,
        yearTxt: '全部',
        month: 0,
        monthTxt: '全部',
        show: false,
      },
      recordUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/bonusRegistrationRecordDetail`,
      lastDate: '',
      AvailablePointsSummary: []
    },
    onLoad (options) {
      let id = Number(options?.id)
      this.setData({
        tabIndex:id?id:1,
      })
      this.getFilerData()
      this.getList(this.data.tabIndex)
      this.getTimeList()
    },
    onReachBottom () {
      this.getList('onReachBottom')
    },
    tabChange (e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        tabIndex: index,
        PageIndex: 0,
        arr: [],
      })
      this.getList()
      this.getTimeList()
    },
    getBonusList () {
      const self = this
      return new Promise((resolve, reject) => {
        const requestData = { MallID: getApp().globalData.mallId, PageIndex: 1, PageSize: 99, PosTicketBonusStatus: 0 }
        common.invokeAPI(`${api.ApiRootUrl_User}user/GetPosTicketBonusListAll`, requestData, {
          successCallback (res) {
            if(res.m === 1 && res.d?.length) {
              const arr = res.d.map(m => {
                m.statusValue = 1
                m.statusTxt = '正待审核'
                m.TransactionDate = m.CreateTime?common.dateFormat(m.CreateTime, 'yyyy年MM月dd日'):''
                m.TransactionAmount = null
                m.url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/bonusRegistrationRecordDetail?status=1&code=${m.ID}`
                return m
              })
              self.setData({
                arr,
              })
            }
            resolve()
          },
          errorCallback () {
            reject()
          },
        })
      })
    },
    async getList (type) {
      const that = this
      let data = {
        MallID: getApp().globalData.mallId,
        BeginDate: '',
        EndDate: '',
        OrderField: 'PointDate',
        OrderType: 'DESC',
        PageIndex: ++this.data.PageIndex,
        PageSize: 12,
        Status: '',
        UID: common.getCookie('_uid'),
      }
      wx.showLoading({
        title: '加载中',
      })
      // GetPointHistory GetTransactionHistory
      const url = that.data.tabIndex === 1 ? 'GetPointHistory' : 'GetTransactionHistory'
      if (that.data.tabIndex === 2) {
        data.OrderField = 'TransactionDate'
        data.QueryScope = 0
        if(!type) await that.getBonusList()
      }

      common.invokeAPI(`${getApp().globalData.domain}api/custom/hl/${url}`, data, {
        successCallback (res) {
          wx.hideLoading()
          if (res.d) {
            let lastDate = that.data.lastDate
            const arr = (res.d.PointRecords || res.d.TransactionRecords || []).map(m => {
              if (m.Status) {
                m.statusValue = {
                  100000000: 3,
                  100000001: 1,
                  100000002: 2,
                  100000003: 2,
                }[m.Status]
                m.statusTxt = {
                  '100000000': '审核成功',
                  '100000001': '正待审核',
                  '100000002': '审核失败',
                  '100000003': '审核失败',
                }[m.Status]
              }
              if (m.TransactionAmount) {
                m.TransactionAmount = m.TransactionAmount.toLocaleString()
              }
              if (m.OperationType) {
                m.OperationTypeText = OperationTypes[m.OperationType]
              }
              if (m.DirectionCode) {
                if (m.DirectionCode == 100000000) {
                  m.DirectionCodeText = `+${m.ChangePoint}积分`
                  m.DirectionCodeColor = ''
                  m.TenantNameText = m.TenantName
                }
                if (m.DirectionCode == 100000001) {
                  m.DirectionCodeText = `${m.ChangePoint}积分`
                  m.DirectionCodeColor = 'color_red'
                  m.TenantNameText = '消耗积分'
                }
              }
              if (m.PointDate) {
                m.ChangeTimeText = common.dateFormat(m.PointDate, 'yyyy年MM月dd日')
                m.topDate = common.dateFormat(m.PointDate, 'yyyy年MM月')
              }
              if (m.TransactionDate) {
                m.TransactionDate = common.dateFormat(m.TransactionDate, 'yyyy年MM月dd日')
              }
              m.url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/bonusRegistrationRecordDetail?status=2&code=${encodeURIComponent(m.TransactionCode)}`

              if (m.topDate !== lastDate) {
                m.isTopDate = true
              }
              lastDate = m.topDate
              return m
            })
            that.setData({
              arr: that.data.arr.concat(arr),
              isShow: true,
              lastDate,
            })
          }
        },
        errorCallback (err) {
          wx.hideLoading()
        },
      })
    },
    getTimeList() {
      if(this.data.tabIndex !== 1) return
      let that = this
      let data = {
        MallID: getApp().globalData.mallId,
        UID: common.getCookie('_uid')
      }
      
      common.invokeAPI(getApp().globalData.domain + 'api/custom/hl/GetPointAccountInfo', data, {
        successCallback(res)   {
          if(res.d){
            const data = JSON.parse(res.d)
            const { AvailablePointsSummary } = data
            if(AvailablePointsSummary?.length) {
              that.setData({
                AvailablePointsSummary
              })
            }
          }
        },
        errorCallback(err) {
          that.setData({
            AvailablePointsSummary: []
          })
        }
      })
    },
    getFilerData: function () {
      const curYear = new Date().getFullYear()
      const yearArr = [...new Array(20)].map((m, i) => Number(curYear) - i)
      const curMonth = new Date().getMonth()
      const monthArr = [...new Array(12)].map((m, i) => i + 1)
      this.setData({ yearArr, 'filterData.month': curMonth, monthArr })
    },
    yearChange: function (e) {
      const { value } = e.detail
      const yearTxt = this.data.yearArr[Number(value)]
      this.setData({ 'filterData.yearTxt': yearTxt })
    },
    monthChange: function (e) {
      const { value } = e.detail
      const monthTxt = this.data.monthArr[Number(value)]
      this.setData({ 'filterData.monthTxt': monthTxt })
    },
    closeFilters () {
      this.setData({
        'filterData.show': false,
      })
    },
    openFilters () {
      this.setData({
        'filterData.show': true,
      })
    },
    goDetail () {
      common.goRoutePage(`${getApp().globalData.domain}/a/custom/${getApp().globalData.mallId}/HL/bonusRegistrationRecordDetail`)
    },
  })
)
