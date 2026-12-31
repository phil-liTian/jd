import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getFirstCategoryList, getProIndexList } from '../../../extra/apis/activity'
const defaultCategory = [{ Name: 'Today' }]

Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {},
  data: {
    firstCategoryList: defaultCategory,
    list: [],
    showList: [],
    currentCategory: 0,
  },
  ready() {
    const { domain, mallId } = getApp().globalData
    this.setData({
      itemUrl: `${domain}a/hui/${mallId}/activity/detailV2?id=`,
      listUrl: `${domain}a/hui/${mallId}/promotion/index?t=1&orderF=5&IsNew=true`,
    })
    this.getFirstCategoryList()
  },

  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    getFirstCategoryList() {
      getFirstCategoryList({
        Type: '1',
      }).then(res => {
        if (!res.d) {
          return
        }
        const firstCategoryList = res.d?.FirstCategoryList || defaultCategory
        this.setData({
          firstCategoryList: defaultCategory.concat(firstCategoryList),
        })
        this.getActivityList('')
      })
    },
    getActivityList(id) {
      const { currentCategory, list } = this.data
      if (list[currentCategory]?.length) {
        this.setData({
          showList: list[currentCategory],
        })
        return
      }
      let params = {
        Type: '1',
        dataType: 0,
        orderField: 1,
        pageIndex: 1,
        pageSize: 3,
        CategoryID: id,
        SubCategoryID: '-1',
      }
      if (!id) {
        const today = common.dateFormat(new Date(), 'yyyy-MM-dd')
        params.EndDate = `${today} 23:59:59`
        params.StartDate = `${today} 00:00:00`
      }
      getProIndexList(params).then(res => {
        if (!res.d) {
          return
        }
        this.data.list[currentCategory] =
          res.d?.PromotionModelList?.map(n => ({
            ...n,
            url: ``,
            startTimeStr: common.dateFormat(n.StartTime, 'yyyy.MM'),
          })) || []
        this.setData({
          showList: list[currentCategory],
        })
      })
    },
    changeCategory(e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        currentCategory: index,
      })
      this.getActivityList(this.data.firstCategoryList[index]?.ID, index)
    },
  },
})
