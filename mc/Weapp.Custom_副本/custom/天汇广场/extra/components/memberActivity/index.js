import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getProIndexList } from '../../../extra/apis/activity'

Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {},
  data: {
    showList: [],
  },
  ready () {
    const { domain, mallId } = getApp().globalData
    this.setData({
      itemUrl: `${domain}a/hui/${mallId}/activity/detailV2?id=`,
      listUrl: `${domain}a/hui/${mallId}/promotion/index?t=1&orderF=5&IsNew=true`,
    })
    this.getActivityList()
  },

  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
 
    getActivityList () {
      
      let params = {
        Type: '1',
        dataType: 0,
        orderField: 1,
        pageIndex: 1,
        pageSize: 3,
        SubCategoryID: '-1',
      }
     
      getProIndexList(params).then(res => {
        if (!res.d) {
          return
        }
        this.setData({
          showList: res.d?.PromotionModelList?.map(n => ({
            ...n,
            url: '',
            startTimeStr: common.dateFormat(n.StartTime, 'yyyy.MM'),
          })),
        })
      })
    },
    
  },
})
