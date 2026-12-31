import commonBehavior from '../commonBehavior'
import { getList } from '../../apis/active/index'

Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    componentData: {
      type: Object,
      value: {},
    },
  },
  data: {},
  ready() {
    const { domain, mallId } = getApp().globalData
    this.setData({
      moreUrl: `${domain}a/hui/${mallId}/promotion/index?t=1`,
    })

    this.getList()
  },

  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    getMonthDay(str) {
      const date = str?.split(' ')[0]
      const dateArr = date?.split('/')
      return `${dateArr[1]}/${dateArr[2]}`
    },
    getList() {
      getList({
        Type: 1,
        shopID: null,
        CategoryID: -1,
        pageIndex: 1,
        pageSize: 3,
        orderField: 6,
        timeType: 0,
        isNeedSign: null,
        dataType: 0,
      }).then(res => {
        if (!res.d) {
          return
        }
        const { PromotionModelList } = res.d
        const { domain, mallId } = getApp().globalData
        PromotionModelList?.forEach(n => {
          n.StartTime = this.getMonthDay(n.StartTime)
          n.EndTime = this.getMonthDay(n.EndTime)
          n.url = `${domain}a/hui/${mallId}/activity/detailV2?id=${n.ID}&t=${n.Name}`
        })
        const firstItem = PromotionModelList?.splice(0, 1) || []
        this.setData({
          firstItem: firstItem && firstItem[0],
          PromotionModelList: PromotionModelList || [],
        })
      })
    },
  },
})
