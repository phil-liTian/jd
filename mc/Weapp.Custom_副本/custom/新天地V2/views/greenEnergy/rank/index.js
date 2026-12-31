const master = require('../../../utils/app/master.js')
import { getContributeRankingList, getGreenIntegralRankingList, getGreenUserInfo } from '../../../extra/apis/greenEnergy/greenEnergy'
import pageBehaviors from '../../../extra/behaviors/pageBehaviors'
Page(
  master.build({
    behaviors: [pageBehaviors],
    data: {
      tabList: ['捐赠排行榜', '周排行榜', '总排行榜'],
      tabIndex: 0,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      processValue: '',
      processValuePercent: '',
      pageIndex: 1,
      pageSize: 10,
      list: [],
    },
    onLoad () {
      this.init()
      this.getGreenUserInfo()
    },
    async init () {
      this.data.pageIndex = 1
      return await this.getList(true)
    },
    calcProcess (userInfo) {
      const { tabIndex } = this.data
      const { DonateIntegralRanking, WeeklyIntegralRanking, IntegralRanking, JoinTotal } = userInfo
      const processValue = (tabIndex === 0
          ? (JoinTotal - DonateIntegralRanking) / JoinTotal
          : tabIndex === 1
          ? (JoinTotal - WeeklyIntegralRanking) / JoinTotal
          : (JoinTotal - IntegralRanking) / JoinTotal
      ) || 0.01
      this.setData({
        rankNum: tabIndex === 0 ? DonateIntegralRanking : tabIndex === 1 ? WeeklyIntegralRanking : IntegralRanking,
        processValue: processValue.toFixed(2),
        processValuePercent: `${(processValue * 100).toFixed(2)}%`,
      })
    },
    getGreenUserInfo () {
      getGreenUserInfo().then(res => {
        if (res.d.data) {
          this.calcProcess(res.d.data)
          this.setData({
            userInfo: res.d.data,
          })
        }
      })
    },
    async getList (clearList) {
      let { pageIndex, pageSize, list, tabIndex } = this.data
      const hander = tabIndex === 0 ? getContributeRankingList : getGreenIntegralRankingList
      return await hander({
        pageIndex,
        pageSize: pageIndex === 1 ? pageSize : 40,
        Type: tabIndex,
      }).then(res => {
        if (!res.d) {
          return
        }
        if (clearList) {
          list = []
        }
        const resList = res.d.data.data
        const dataList = list.concat(resList)
        this.setData({
          list: dataList,
          isAll: dataList?.length >= 50,
        })
      })
    },
    tabChange (e) {
      const { index } = e.currentTarget.dataset
      const { userInfo } = this.data
      this.setData({
        tabIndex: index,
        pageIndex: 1,
      })
      this.calcProcess(userInfo)
      this.getList(true)
    },
    getMore () {
      this.setData({
        pageIndex: this.data.pageIndex + 1,
      })
      this.getList()
    },
  })
)
