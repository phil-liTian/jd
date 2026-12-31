import { getListMedal, getListByMedalIds } from '../../apis/user/index'
import common from '../../../utils/common'
Component({
  properties: {
    userLogged: {
      type: Boolean,
      value: false,
      observer: 'getData',
    },
  },
  data: {
    userInfo: {},
  },
  ready () {
    const { domain, mallId } = getApp().globalData
    this.setData({
      myMedalUrl: `${domain}a/custom/${mallId}/csifs/myMedal`,
      medalHome: `${domain}a/custom/${mallId}/csifs/medalHome`,
    })
  },
  methods: {
    getData () {
      // this.getMyListMedal()
    },
    getMyListMedal () {
      getListMedal({}, { noShowLoading: true }).then(res => {
        if (!res.d) {
          return
        }
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
        const { d: medalList } = res
        const medalIdList = medalList?.map(n => n.standardMedalId)
        // 标准已经点亮勋章
        getListByMedalIds(
          {
            medalIdList,
          },
          { noShowLoading: true}
        ).then(data => {
          if (!data.d) {
            return
          }
          const { d: stardarsMedal } = data
          if (medalList && stardarsMedal) {
            this.handleMedals(medalList, stardarsMedal)
          } else {
            this.setData({
              medalList: [],
            })
          }
        })
      })
    },
    handleMedals (allMedal, stardarsMedal) {
      let medalList = allMedal.map(n => {
        n.lightLogo = common.formatImgUrl(n.lightLogo, 80, 80, 0, 100, 'png', 1)
        n.darkLogo = common.formatImgUrl(n.darkLogo, 80, 80, 0, 100, 'png', 1)
        const m = stardarsMedal.find(m => n.standardMedalId === m.id && !n.show)
        if (!m) {
          return n
        }
        n.progressCount = m.missionList[0].progressCount
        n.targetCount = m.missionList[0].targetCount
        n.showProgress = m.missionList[0].showProgress
        n.missionStatus = m.missionList[0].missionStatus
        n.hasObtained = m.hasObtained // 是否已获得当前勋章
        n.show = true
        return n
      })
      // medalList = medalList.filter(({ show }) => show)
      medalList = medalList.filter(ele => ele.hasObtained || ele.missionStatus === 4 || ele.missionStatus === 5 || ele.missionStatus === 8).reverse()
      this.setData({
        medalList,
      })
    },
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      if (!url) {
        return
      }
      common.goRoutePage(url)
    },
  },
})
