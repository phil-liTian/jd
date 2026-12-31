import master  from '../../../../utils/app/master'
import common  from '../../../../utils/common'
import commonBehavior from '../../../../extra/components/commonBehavior'
import paginationBehaviors from '../../../../extra/behaviors/paginationBehaviors'
import {getIntegral, getUserShopIntegralStatistics, getUserYearIntegralStatistics,getUserMonthIntegralStatistics,getBonusHistoryList,getIntegralRecord, getUserMonthMallIntegralStatistics, getUserShopMallIntegralStatistics, getUserYearMallIntegralStatistics} from '../../center_c/apis'
import {thousandSeparator} from '../../../../extra/extraUtils/extraUtils'
import {getUserAndMallCard} from '../../../../extra/apis/user'

Page(
  master.build({
    behaviors: [commonBehavior, paginationBehaviors],
    data: {
      type: 0,
      tabIndex: 0,
      tabList: [
        {label: '商户累计和气值'}, {label: '累计和气值明细'},
      ],
      tabList2: [
        {label: '商户累计财气值'}, {label: '累计财气值明细'},
      ],
      list: [],
    },
    onLoad () {
      const {type} = this.options
      this.setData({
        type: +type,
        typeIcon: +type !== 0 ? 'https://i1.mallcoo.cn/sp_mall/79f91f3f-8d3b-40f9-9c0f-2139924bbf26.png' : 'https://i1.mallcoo.cn/sp_mall/73fb1d36-8e74-40d2-8b88-e66bc20dfc95.png',
      })
      this.getList(true)

      if(+type === 0) {
        this.getIntegral()
      }else {
        this.getUserInfo()
      }
    },
    getUserInfo () {
      getUserAndMallCard().then(res => {
        if(!res.d) {
          return
        }
        this.setData({
          userInfo: {
            ...res.d,
            Bonus: thousandSeparator(res.d.Bonus || 0),
          },
        })
      })
    },
    getIntegral () {
      getIntegral().then(res => {
        if(!res?.d?.bizCode) {
          return
        }
        this.setData({
          hqBonus: thousandSeparator(res.d.data || 0),
        })
      })
    },
    async getListApi (params) {
      const {tabIndex, type} = this.data
      if(tabIndex === 0) {
        const api = type === 0 ? getUserShopIntegralStatistics : getUserShopMallIntegralStatistics
        const res = await api(params)
        return res?.d?.data?.map(n => ({
          ...n,
          Integral: thousandSeparator(n.Integral),
        })) || []
      }
      if(tabIndex === 1) {
        const api = type === 0 ? getUserYearIntegralStatistics: getUserYearMallIntegralStatistics
        const res = await api(params)
        return res?.d?.data?.map(n => ({
          ...n,
          Integral: thousandSeparator(n.Integral),
        })) || []
      }
    },
    getChildren (e) {
      const { index } = e.currentTarget.dataset
      const {type,list } = this.data
      const yearItem = list[index]

      this.setData({
        [`list[${index}].extend`]: !yearItem.extend,
      })
      if(yearItem.hasChildren) {
        return
      }
      this.data.list[index].hasChildren = true
      const api = type === 0 ? getUserMonthIntegralStatistics : getUserMonthMallIntegralStatistics
      api({
        Year: yearItem.Year,
      }).then(res => {
        if(!res.d.data) {
          return
        }
        this.setData({
          [`list[${index}].children`] : res.d.data?.map(n => ({
            ...n,
            Integral: thousandSeparator(n.Integral),
          })) || [],
        })
      })
    },
    getDetailList (e) {
      const {type,list} = this.data
      const { index, i } = e.currentTarget.dataset
      const item = list[index]
      const m = item?.children[i]
      this.setData({
        [`list[${index}].children[${i}].extend`]: !m?.extend,
      })
      const api = type === 0? getIntegralRecord : getBonusHistoryList
      const now = new Date()
      const isCurrentMonth =  new Date(`${item.Year}/${m.Month}/31 00:00:00`) > now
      api({
        [type === 0? 'StartTime' : 'BonusStartTime']: common.dateFormat(`${item.Year}/${m.Month}/01 00:00:00`, 'yyyy-MM-dd HH:mm:ss'),
        /* 查询结束时间：和气值下个月0点，财气值当月最后一天23:59:59 */
        [type === 0 ? 'EndTime' : 'BonusEndTime']:  common.dateFormat(new Date(new Date(`${item.Year}/${m.Month}/${isCurrentMonth ? now.getDate() -1 : 31} 23:59:59`).getTime() + (type === 0 ? 1000: 0)), 'yyyy-MM-dd HH:mm:ss'),
        pageSize: 9999,
        pageIndex: 1,
      }).then(res => {

        if(!res.m) {
          return
        }
        const detailList = res.d.GetBonusHistoryList || res.d.data?.data || []
        this.setData({
          [`list[${index}].children[${i}].children`]: detailList?.map(n => ({
            eventTime: n.eventTime || n.EventTime || n.BonusTime || '',
            shopName: n.shopName || n.ShopName || n.Remark2 || n.Desc || '' ,
            integral: thousandSeparator(n.Integral || n.Bonus || n.integral),
          })) || [],
        })
      })
    },
    changeTab (e) {
      this.setData({
        tabIndex: e.detail,
      })
      this.data.pageIndex = 1
      this.getList(true)
    },
  })
)
