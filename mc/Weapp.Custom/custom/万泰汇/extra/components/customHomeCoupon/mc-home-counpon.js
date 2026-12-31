const common = require('../../../utils/common.js')
import commonBehavior from '../commonBehavior'
import {getListType3} from '../../apis/hui.js'
Component({
  behaviors: [commonBehavior],
  data: {
    // 是否登录
    showNumber: 4,
    isLogin: false,
    counponList: [],
    isShowMore: false,
    promotionUrl: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=2&orderF=5&IsNew=true`,
  },
  lifetimes: {
    ready () {
      const isLogin = common.isLogin()
      this.setData({
        isLogin,
      })
      this.getCounponList()
    },
  },
  methods: {
    showMore () {
      this.setData({
        isShowMore: !this.data.isShowMore,
      })
      this.getCounponList(100)
    },
    
    getCounponList (pS) {
      const pageSize = pS || this.data.showNumber
      if(this.data.prePageSize === 100) {
        return
      }
      this.data.prePageSize = pageSize
      getListType3({
        pageIndex: 1,
        Type: 2,
        dataType: 0,
        CategoryID: -1,
        pageSize,
        orderField: 6,
      }).then(res => {
        const list = res.d.PromotionModelList?.map(n=>({
          ...n,
          startTime: common.dateFormat(n.StartTime, 'yyyy.MM.dd'),
          endTime: common.dateFormat(n.EndTime, 'yyyy.MM.dd'),
          url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${n.ID}`,
        }))
        this.setData({
          counponList: list,
        })
      })
    },
  },
})
