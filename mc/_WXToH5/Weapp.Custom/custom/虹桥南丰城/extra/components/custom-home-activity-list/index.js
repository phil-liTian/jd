import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getFirstCategoryList, getProIndexList } from '../../../extra/apis/activity'

Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {},
  data: {
    firstCategoryList: [],
    list: [],
    showList: [],
    currentCategory: 0,
    pageSize: 6,
    pageIndex: [],
  },
  ready () {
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
    getFirstCategoryList () {
      getFirstCategoryList({
        Type: '1',
      }).then(res => {
        if (!res.d) {
          return
        }
        const firstCategoryList = res.d?.FirstCategoryList
        this.setData({
          firstCategoryList: firstCategoryList,
        })
        this.getActivityList('')
      })
    },
    getActivityList () {
      const {firstCategoryList, currentCategory, list, pageIndex,pageSize} = this.data
      const id = firstCategoryList[currentCategory].ID
      let params = {
        Type: '1',
        dataType: 0,
        orderField: 1,
        pageIndex: pageIndex[currentCategory] || 1,
        pageSize,
        CategoryID: id,
        SubCategoryID: '-1',
      }

      getProIndexList(params).then(res => {
        if (!res.d) {
          return
        }
        const resList = res.d?.PromotionModelList?.map(n => ({
          ...n,
          url: '',
          startTimeStr: common.dateFormat(n.StartTime, 'yyyy.MM.dd'),
          endTimeStr: common.dateFormat(n.EndTime, 'yyyy.MM.dd'),
        })) || []
        this.data.list[currentCategory] = (this.data.list[currentCategory] || []).concat(resList)
        this.setData({
          hasData: true,
          [`isAll${currentCategory}`]: resList.length < pageSize,
          showList: list[currentCategory],
        })
      })
    },
    changeCategory (e) {
      const { index } = e.currentTarget.dataset
      const {list,currentCategory} = this.data

      if(index === currentCategory) {
        return
      }
      this.setData({
        currentCategory: index,
      })
      if (list[index]?.length) {
        this.setData({
          showList: list[index],
        })
        return
      }
      this.getActivityList()
    },
    getMore () {
      const {currentCategory} = this.data
      if(!this.data[`isAll${currentCategory}`]) {
        this.data.pageIndex[currentCategory] = (this.data.pageIndex[currentCategory] || 1) + 1
        this.getActivityList()
      }
    },
    toDetail (e) {
      // if(!common.isLogin()) {
      //   this.setData({
      //     showConfirm: true,
      //   })
      //   return
      // }
      this.gotoPage(e)
    },
    cancelCallBack () {
      this.setData({
        showConfirm: false,
      })
    },
    confirmCallBack (){
      common.goAuthPage()
    },
  },
})
