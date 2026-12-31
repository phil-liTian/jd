/*
 * @Descripttion:
 * @Author: yangbinbin
 * @Date: 2024-01-22 15:00:01
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-03-28 15:14:54
 */
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      mallId: getApp().globalData.mallId,
      domain: getApp().globalData.domain,
      messageList: [],
      pageIndex: 0,
      pageSize: 100,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.getList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {},
    getList() {
      if (this.data.loading) return
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      this.data.loading = true
      let data = {
        mallId: this.data.mallId,
        cursor: this.data.pageIndex ? this.data.pageIndex : null,
        limit: this.data.pageSize,
      }
      common.invokeAPI(`${this.data.domain}api/assistant2/messageBox/getList`, data, {
        successCallback: res => {
          if (res.m == 1 && res.d) {
            let data = res.d.data,
              arr = []
            if (Array.isArray(data.data)) {
              arr = this.handData(data.data)
            }
            this.setData({
              pageIndex: data.nextCursor,
              messageList: [...this.data.messageList, ...arr],
              isAll: data.data.length < this.data.pageSize,
            })
          }
          wx.hideLoading()
          this.data.loading = false
        },
        errorCallback: error => {
          console.log(error)
          wx.hideLoading()
          this.data.loading = false
        },
      })
    },
    handData(arr = []) {
      const today = new Date().setHours(0, 0, 0, 0)
      const yesterday = new Date(today - 86400000).setHours(0, 0, 0, 0) // 86400000 milliseconds = 1 day

      const groupedMap = arr.reduce((acc, obj) => {
        const produceTime = new Date(obj.produceTime)
        const oldTime = new Date(obj.produceTime)
        const key = produceTime.setHours(0, 0, 0, 0)
        let textValue = ''

        const hour = ('0' + oldTime.getHours()).slice(-2)
        const minute = ('0' + oldTime.getMinutes()).slice(-2)
        const day = ('0' + oldTime.getDate()).slice(-2)
        const month = ('0' + (oldTime.getMonth() + 1)).slice(-2)

        if (key === today) {
          textValue = '今天'
          obj.time = hour + ':' + minute
        } else if (key === yesterday) {
          textValue = '昨天'
          obj.time = hour + ':' + minute
        } else {
          textValue = (produceTime.getMonth() + 1).toString() + '月'
          obj.time = month + '-' + day + ' ' + hour + ':' + minute
        }
        obj.text = textValue

        const textKey = obj.text
        if (!acc.has(textKey)) {
          acc.set(textKey, [])
        }
        acc.get(textKey).push(obj)
        return acc
      }, new Map())

      const result = Array.from(groupedMap.values()).map(group => group)

      return result
    },
    receivePrize(e) {
      let data = {
        mallId: this.data.mallId,
        missionId: e.currentTarget.dataset.id,
      }
      common.invokeAPI(`${this.data.domain}api/medal/mission/receivePrize`, data, {
        successCallback: res => {
          console.log(res)
          if (res.m == 1 && res.d) {
            wx.showToast({
              title: '领取成功',
            })
          } else {
            wx.showToast({
              title: res.e,
              icon: 'none',
            })
          }
        },
        errorCallback: error => {
          wx.showToast({
            title: error.e,
            icon: 'error',
          })
        },
      })
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() {
      if (this.data.isAll) return
      this.getList()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {},
  })
)
