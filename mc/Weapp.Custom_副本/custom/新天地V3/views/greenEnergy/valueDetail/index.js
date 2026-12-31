const master = require('../../../utils/app/master.js')
import common from '../../../utils/common'
import { getGreenIntegralChangeRecord, getGreenUserInfo, getGreenIntegralChangeRecordDetail } from '../../../extra/apis/greenEnergy/greenEnergy'
import { integralTypeList } from '../index/config'
import pageBehaviors from '../../../extra/behaviors/pageBehaviors'
Page(
  master.build({
    behaviors: [pageBehaviors],
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      list: [],
      pageIndex: 1,
      pageSize: 10,
      showPopup: false,
    },
    onLoad() {
      this.init()
    },
    async init() {
      this.data.pageIndex = 1

      return await Promise.all([this.getList(true), this.getGreenUserInfo()])
    },
    async getGreenUserInfo() {
      return await getGreenUserInfo().then(res => {
        if (res.d.data) {
          this.setData({
            userInfo: {
              ...res.d.data,
            },
          })
        }
      })
    },
    async getList(clearList) {
      let { pageIndex, pageSize, list } = this.data

      return await getGreenIntegralChangeRecord({
        pageIndex,
        pageSize,
      }).then(res => {
        if (res.d?.data) {
          if (clearList) {
            list = []
          }
          const resList = res.d.data?.data?.map(n => ({
            ...n,
            //TypeName: integralTypeList[n.Type],
            time: common.dateFormat(n.CreateTime, 'yyyy.MM.dd HH:mm:ss'),
          }))
          this.setData({
            list: list.concat(resList),
            isAll: resList?.length < pageSize,
          })
        }
      })
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() {
      const { isAll } = this.data
      if (!isAll) {
        this.data.pageIndex += 1
        this.getList()
      }
    },
    closePopup() {
      this.setData({
        showPopup: false,
      })
    },
    showItem(e) {
      const { index } = e.currentTarget.dataset
      getGreenIntegralChangeRecordDetail({
        id: this.data.list[index].Id,
      }).then(res => {
        if (res.d.data) {
          const data = res.d.data
          this.setData({
            showItemInfo: {
              ...data,
              //TypeName: integralTypeList[data.Type],
            },
            showPopup: true,
          })
        }
      })
    },
  }),
)
