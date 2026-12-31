const common = require('../../../utils/common.js')
import commonBehavior from '../commonBehavior'
import {getListType3} from '../../apis/hui.js'
Component({
  behaviors: [commonBehavior],
  data: {
    // 是否登录
    showNumber: 5, // 初始展示5个
    isLogin: false,
    couponList: [], // 修复拼写错误
    displayList: [], // 用于显示的列表
    isShowMore: false,
    hasMore: true, // 是否还有更多数据
    pageSize: 5, // 每页显示数量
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
      const { couponList, pageSize, isShowMore } = this.data
      
      if (!isShowMore) {
        // 展开更多：显示全部数据
        this.setData({
          displayList: couponList,
          isShowMore: true,
          hasMore: true, // 总数大于5就一直显示按钮
        })
      } else {
        // 收起：回到初始状态
        this.setData({
          displayList: couponList.slice(0, pageSize),
          isShowMore: false,
          hasMore: couponList.length > pageSize, // 总数大于5就显示按钮
        })
      }
    },
    getCounponList () {
      getListType3({
        pageIndex: 1,
        Type: 2,
        dataType: 0,
        CategoryID: -1,
        pageSize: 30, // 默认获取30个
        orderField: 6,
      }).then(res => {
        const list = res.d.PromotionModelList?.map(n=>({
          ...n,
          startTime: common.dateFormat(n.StartTime, 'yyyy.MM.dd'),
          endTime: common.dateFormat(n.EndTime, 'yyyy.MM.dd'),
          url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${n.ID}`,
        })) || []
        
        // 初始显示前5个
        const displayList = list.slice(0, this.data.pageSize)
        const hasMore = list.length > this.data.pageSize
        
        this.setData({
          couponList: list,
          displayList: displayList,
          hasMore: hasMore,
          isShowMore: false,
        })
      })
    },
  },
})
