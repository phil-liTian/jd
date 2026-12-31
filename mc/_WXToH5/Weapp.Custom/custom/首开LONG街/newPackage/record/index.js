// views/activity/list/index.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pageModel: {
        pageIndex: 1,
        pageSize: 10,
      },
      hasNextPage:false,
      totalCount:0,
      recordList: [],

    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.getRecord()
    },

    onReachBottom: function () {
      console.log('11')
      const {hasNextPage} = this.data
      if (hasNextPage) {
        this.data.pageModel.pageIndex++
        this.getRecord()
      }
    },

    getRecord () {
      const params = {
        MallID: getApp().globalData.mallId,
        pageModel: this.data.pageModel,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/SKLongStreet/receiveList`, params, {
        successCallback: res => {
          const {d:{data}} = res
          const list = data.data
          const totalCount = data.totalCount
          const recordList = [...this.data.recordList,...list]
          for (const item of recordList) {
            if (item.type === 0) {
              item.name = `7天累计${item.ruleSteps}步`
            } else {
              item.name = `当日消费满${item.amount}元并累计${item.ruleSteps}步`
            }
          }
          this.setData({
            recordList, 
            totalCount,
          })
          if (this.data.recordList.length >= totalCount) {
            this.setData({
              hasNextPage:false,
            })
          } else {
            this.setData({
              hasNextPage:true,
            })
          }
       
        },
      })
    },

  }))