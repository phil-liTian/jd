// views/activity/record/result.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      recordList: [],
      totalCount: 0,
      page: {
        pageIndex: 1,
        pageSize: 10,
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this._getReord()
    },
    closeHandler () {
      this.setData({
        show: false,
      })
    },
    showAgreeModal (e) {
      const {userTypeName,agreementManager} = e.currentTarget.dataset.item
      this.setData({
        show: true,
        agreementManager: agreementManager,
        agreeTitle: '月租车协议',
      })
    },
    onReachBottom () {
      const totalCount = this.data.totalCount
      const recordList = this.data.recordList
      if (recordList.length >= totalCount) {
        return
      } else {
        this.data.page.pageIndex++
        this._getReord()
      }
    },

    _getReord () {
      const params = {
        page: {
          pageIndex: this.data.page.pageIndex,
          pageSize: this.data.page.pageSize,
        },
        // userId:common.getUid(),
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/customv3/YiDiGang/getApplyRecord`, params, {
        successCallback: res => {
          console.log('申请记录', res)
          const list = res.d.data.data
          const recordList = [...this.data.recordList, ...list]
          const totalCount = res.d.data.totalCount
          if (list) {
            for (const item of recordList) {
              console.log('item.createTime', item.createTime)
              console.log('type.createTime', typeof item.createTime)
              if (item.createTime.includes('-')) {
                item.createTime = common.dateFormat(item.createTime.replace(/\-/g, '/'), 'yyyy.MM.dd HH:mm:ss')
              } else {
                item.createTime = common.dateFormat(item.createTime.replace(/\./g, '/'), 'yyyy.MM.dd HH:mm:ss')
              }
            }
            this.setData({
              totalCount,
              recordList,
            })
          }
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      // clearInterval(this.data.setTimeInterval);
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      // clearInterval(this.data.setTimeInterval);
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},
  })
)
