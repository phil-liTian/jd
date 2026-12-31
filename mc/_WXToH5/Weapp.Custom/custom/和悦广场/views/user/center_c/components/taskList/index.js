import commonBehavior from '../../../../../extra/components/commonBehavior'
import common from '../../../../../utils/common'
import {getMedalListByUserID} from '../../apis'
Component({
  behaviors: [commonBehavior],
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      observer: 'init',
    },
  },
  data: {
    tabIndex: 0,
    showMore: false,
  },
  methods: {
    showMoreHandler () {
      this.setData({
        showMore: true,
      })
    },
    init () {
      const isLogin = common.isLogin()
      this.setData({
        isLogin,
      })
      if(!isLogin) {
        return
      }
      this.getMedalListByUserID()
    },
    getMedalListByUserID () {
      getMedalListByUserID({
        pageSize: 4,
        pageIndex: 1,
      }).then(res => {
        if(!res.d) {
          return
        }
        const list = res.d?.slice(0,2) || []
        this.setData({
          list: list?.map(m => ({
            label: m.missionGroupName,
            ...m,
            showMissionList: m.missionList?.slice(0,3) || [],
          })),
        })
      })
    },
    changeTab (e) {
      this.setData({
        tabIndex: e.detail,
        showMore: false,
      })
    },
  },
})
