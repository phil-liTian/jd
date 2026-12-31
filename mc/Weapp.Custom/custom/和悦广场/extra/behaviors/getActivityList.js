import {  getActivityList } from '../apis/activity'
import common from '../../utils/common'
export default Behavior({
  methods: {
    /* 获取活动列表 */
    getActivityList (clearList, ShopId) {
      const {
        primaryCategorySelected,
        subCategorySelected: index,
        subCategoryList,
        pageSize,
        pageIndex,
        activityList,
        lastPageIndex,
        isLoadedAll,
        activityLastList,
      } = this.data
      getActivityList({
        Type: primaryCategorySelected ? `${primaryCategorySelected}` : 1,
        dataType: !isLoadedAll ? 0 : 1,
        orderField: 1,
        pageIndex: !isLoadedAll ? pageIndex : lastPageIndex,
        pageSize: pageSize,
        CategoryID: subCategoryList?.[index]?.ID || '-1',
        shopId: ShopId,
      })
        .then(res => {

          if (res.d) {
            const resList =
              res.d?.PromotionModelList?.map(n => ({
                ...n,
                EndTimeDate: common.dateFormat(n.EndTime, 'yyyy.MM.dd'),
                StartTimeDate: common.dateFormat(n.StartTime, 'yyyy.MM.dd'),
              })) || []

            if (!isLoadedAll) {
              const list = clearList ? [].concat(resList) : activityList.concat(resList)
              this.setData({
                primaryCategorySelected: this.data.primaryCategorySelected,
                activityList: list,
                isLoadedAll: resList?.length < pageSize,
                activityLastList: [],
              })
              if (list.length < pageSize) {
                this.getActivityList(false)
              }
            } else {
              this.setData({
                primaryCategorySelected: this.data.primaryCategorySelected,
                activityLastList: activityLastList.concat(resList),
                isLoadedLastAll: resList?.length < pageSize,
              })
            }
          }
          this.setGetDataProcess(false)
          wx.stopPullDownRefresh()
        })
        .catch(() => {
          this.setGetDataProcess()
          this.setData({
            primaryCategorySelected: this.data.primaryCategorySelected,
          })
          wx.stopPullDownRefresh()
        })
    },
  },
})
