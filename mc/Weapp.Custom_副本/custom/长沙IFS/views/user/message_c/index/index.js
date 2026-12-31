const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      MAX_DIS: -20,
      mesitems: [],
      loading: false, // 加载中
      over: false,
      lastItemID: '',
      lastItemTime: null,
      pageSize: 15,
      noData: false,
      loadmsg: '',
      isShowComfirm: false,
      curBCIndex: 0,
      isOpen: false,
      selectMonth: '',
      loading: false, // 上拉加载更多的loading
      refreshLoading: false, // 下拉刷新页面的loading
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.getList()
    },

    initList: function () {
      this.setData({
        refreshLoading: true,
      })
      this.onPullDownRefresh()
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    onPullDownRefresh: function () {
      var that = this
      this.setData({
        loading: false, // 加载中
        over: false,
        lastItemID: '',
        lastItemTime: null,
        noData: false,
        loadmsg: '',
        mesitems: [],
      })
      console.log('onPullDownRefresh')
      this.getList({
        callback: function () {
          wx.stopPullDownRefresh()
          that.setData({
            // list: [],
            refreshLoading: false,
          })
        },
      })
    },

    getList: function (callback) {
      // first:是否初次加载
      let self = this
      let mesitems = this.data.mesitems
      if (this.data.over) {
        return
      }

      var postData = {
        mallid: getApp().globalData.mallId,
        LastId: this.data.lastItemID,
        LastTime: this.data.lastItemTime,
        pagesize: this.data.pageSize,
        ispaging: true,
      }

      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      // 加载中
      this.setData({
        loading: true,
      })
      common.invokeAPI(`${api.ApiRootUrl_Home}Message/GetList`, postData, {
        successCallback: function (res) {
          let result = res.d
          if (callback) {
            callback.callback()
          }
          if (result == null) {
            wx.hideLoading()
            return
          }
          if (result.TotalCount <= 0) {
            self.setData({
              noData: true,
            })
            wx.hideLoading()
            return false
          }
          // 存储最后一条ID
          if (result.LastMsg != null) {
            self.setData({
              lastItemID: result.LastMsg.Id,
              lastItemTime: result.LastMsg.PageTime,
            })
          }
          if (res.m == 1) {
            if (result.MsgList.length > 0) {
              let arr = result.MsgList
              arr.forEach(item => {
                item.height = ''
                item.isshow = false
                item.istrig = false
                item.showDate = false
                item.x = 0 // x轴方向的偏移
                item.currentX = 0 // 当前x的值
                item.show = true
              })
              for (var i in arr) {
                let pageTime = arr[i].PageTime
                pageTime = pageTime.replace(/-/g, ':').replace(' ', ':')
                pageTime = pageTime.split(':')
                let date = new Date(pageTime[0], pageTime[1] - 1, pageTime[2])
                // let date = new Date(common.dateFormat(arr[i].PageTime, 'MM/dd/yyyy'));

                if (arr[i].PageTime.indexOf('.') != -1) {
                  arr[i].PageTime = arr[i].PageTime.substring(0, arr[i].PageTime.indexOf('.'))
                  // console.log(arr[i].PageTime)
                }
                let d = new Date(arr[i].PageTime.replace(/-/g, '/'))
                let t = `${d.getFullYear()}/${d.getMonth() + 1}/${d.getDate()} ${d.getHours()}:${d.getMinutes()}:${d.getSeconds()}`

                if (self.isToday(date)) {
                  arr[i].month = '今天'
                  // arr[i].time = arr[i].SendTime;
                  arr[i].time = common.dateFormat(t, 'HH:mm')
                } else if (self.isYestday(date)) {
                  arr[i].month = '昨天'
                  // arr[i].time = arr[i].SendTime;
                  arr[i].time = common.dateFormat(t, 'HH:mm')
                } else {
                  let month = date.getMonth() + 1
                  let year = date.getFullYear()
                  arr[i].year = `${year}年`
                  arr[i].month = `${month}月`
                  arr[i].time = common.dateFormat(t, 'MM-dd HH:mm')
                }
                if (!common.isNullOrEmpty(arr[i].Redirect)) {
                  let reg = new RegExp(`a/user/${getApp().globalData.mallId}/notice/detail`)
                  if (reg.test(arr[i].Redirect)) {
                    arr[i].showRedirectBt = false
                  } else {
                    arr[i].showRedirectBt = true
                  }
                } else {
                  arr[i].showRedirectBt = false
                }
                mesitems.push(arr[i])
              }
              // console.log(JSON.stringify(result.MsgList))
              for (var i in mesitems) {
                if (i == 0) {
                  mesitems[i].showDate = true
                  mesitems[i].toggle = true
                } else {
                  if (mesitems[i].month != mesitems[i - 1].month) {
                    mesitems[i].showDate = true
                    mesitems[i].toggle = true
                  }
                }
              }
              self.setData({
                mesitems: mesitems,
              })
            } else if (self.data.lastItemID == '') {
              // if (_this.lastItemID != '')
              // 无数据且不存在上次最后一条数据,说明第一页就没数据,提示语为暂无
              self.setData({
                noData: true,
              })
            }
            // 当前页条数小于单页条数，说明加载完毕
            if (result.MsgList.length < self.data.pageSize) {
              self.setData({
                over: true,
              })
              // 有数据且加载完毕时
              if (self.data.noData == false) {
                self.setData({
                  loadmsg: '以上为全部',
                })
              }
            }
            // 加载结束
            self.setData({
              loading: false,
            })
            wx.hideLoading()
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          wx.hideLoading()
          if (callback) {
            callback.callback()
          }
        },
      })
    },

    isToday: function (date) {
      return new Date().getTime() - date.getTime() < 86400000
    },
    isYestday: function (date) {
      var now = new Date() // 当前时间
      var today = new Date(now.getFullYear(), now.getMonth(), now.getDate()).getTime() // 今天凌晨
      var yestday = new Date(today - 24 * 3600 * 1000).getTime()
      return date.getTime() < today && yestday <= date.getTime()
    },

    // 清除个人中心首页未读状态红点
    clearUnReadMsg: function () {
      common.invokeAPI(`${api.ApiRootUrl_Home}App/ClearUnReadMsg`, { mallid: getApp().globalData.mallId }, {})
    },
    // 标记消息已读
    readMessage: function (e) {
      let mesitems = this.data.mesitems
      let isUnRead = true
      let msgId = e.currentTarget.dataset.id
      for (var i in mesitems) {
        if (msgId == mesitems[i].Id) {
          isUnRead = mesitems[i].IsUnRead
        }
      }
      let url = e.currentTarget.dataset.url
      if (!isUnRead) {
        if (url) {
          common.goRoutePage(url)
        }
        return
      }
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_Home}App/ReadMessage`,
        {
          // header: common.getAuthToken(),
          mallid: getApp().globalData.mallId,
          messageid: msgId,
        },
        {
          successCallback: function () {
            if (url) {
              for (var i in mesitems) {
                if (msgId == mesitems[i].Id) {
                  mesitems[i].IsUnRead = false
                }
              }
              self.setData({
                mesitems: mesitems,
              })
              common.goRoutePage(url)
            }
          },
        }
      )
    },
    // 删除消息
    removeMsg: function (msgId, index) {
      var self = this
      common.invokeAPI(
        `${api.ApiRootUrl_Home}App/RemoveMsg`,
        {
          // header: common.getAuthToken(),
          mallid: getApp().globalData.mallId,
          messageid: msgId,
        },
        {
          successCallback: function () {
            var mesitems = self.data.mesitems
            mesitems.splice(index, 1)
            for (var i in mesitems) {
              if (i == 0) {
                mesitems[i].showDate = true
              } else {
                if (mesitems[i].month != mesitems[i - 1].month) {
                  mesitems[i].showDate = true
                }
              }
            }
            self.setData({
              mesitems: mesitems,
            })
            if (mesitems.length == 0) {
              self.setData({
                noData: true,
              })
            }
          },
        }
      )
    },

    readMsgs: function () {
      let mesitems = this.data.mesitems
      let msgIds = []
      for (var i in mesitems) {
        msgIds.push(mesitems[i].Id)
      }
      this.setData({
        isShowComfirm: true,
        remove: false,
        msgIds: msgIds,
        customdata: '将所有消息置为已读？',
      })
    },
    toggleMsgs: function (e) {
      let month = e.currentTarget.dataset.month
      let toggle = e.currentTarget.dataset.toggle
      let mesitems = this.data.mesitems
      let index = mesitems.findIndex(item => item.showDate && item.month == month)
      this.setData({
        [`mesitems[${index}].toggle`]: !toggle,
      })
      mesitems.forEach((item, index) => {
        if (item.month == month) {
          this.setData({
            [`mesitems[${index}].show`]: !toggle,
          })
        }
      })
    },
    confirm: function () {
      this.setData({
        isShowComfirm: false,
      })
      let remove = this.data.remove
      let msgIds = this.data.msgIds
      let self = this
      if (remove) {
        common.invokeAPI(
          `${api.ApiRootUrl_Home}App/RemoveMsgs`,
          { mallid: getApp().globalData.mallId, MsgIds: msgIds },
          {
            successCallback: function (res) {
              self.setData({
                loading: false, // 加载中
                over: false,
                lastItemID: '',
                lastItemTime: null,
                noData: false,
                loadmsg: '',
                mesitems: [],
              })
              self.getList()
            },
            errorCallback: function (res) {
              common.showToast(`${res.e},请重新再试`)
              self.setData({
                loading: false, // 加载中
                over: false,
                lastItemID: '',
                lastItemTime: null,
                noData: false,
                loadmsg: '',
                mesitems: [],
              })
              self.getList()
            },
          }
        )
      } else {
        common.invokeAPI(
          `${api.ApiRootUrl_Home}App/ReadMsgs`,
          { mallid: getApp().globalData.mallId, MsgIds: msgIds },
          {
            successCallback: function () {
              var mesitems = self.data.mesitems
              for (var i in mesitems) {
                mesitems[i].IsUnRead = false
              }
              self.setData({
                mesitems: mesitems,
              })
            },
          }
        )
      }
    },
    cancel: function () {
      this.setData({
        isShowComfirm: false,
      })
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      console.log('loadMore')
      if (!this.data.loading) {
        this.getList()
      }
    },

    handleMovableChange (e) {
      let i = e.currentTarget.dataset.index
      if (this.data.mesitems.length > 0) {
        this.setData({
          [`mesitems[${i}].currentX`]: e.detail.x,
        })
      }
    },
    initBlockPositionStatus (i) {
      if (this.data.mesitems.length > 0) {
        this.setData({
          [`mesitems[${i}].istrig`]: false,
          [`mesitems[${i}].currentX`]: 0,
          [`mesitems[${i}].x`]: 0,
        })
      }
    },
    resetOtherBlockStatus (i) {
      this.data.mesitems.forEach((item, index) => {
        if (i != index) {
          if (item.isshow) {
            item.isshow = false
          }
          if (item.istrig) {
            this.initBlockPositionStatus(index)
          }
        }
      })
    },
    handleTouchend (e) {
      let i = e.currentTarget.dataset.index
      this.resetOtherBlockStatus(i)

      if (this.data.mesitems[i].currentX >= 0) {
        this.initBlockPositionStatus(i)
        return
      }

      if (this.data.mesitems[i].currentX < this.data.MAX_DIS) {
        if (this.data.mesitems.length > 0) {
          this.setData({
            [`mesitems[${i}].istrig`]: true,
            [`mesitems[${i}].x`]: '-168rpx',
          })
        }
      } else {
        this.initBlockPositionStatus(i)
      }
    },
    handleDeleteMsg: function (e) {
      let index = e.currentTarget.dataset.index
      let msgId = e.currentTarget.dataset.id
      this.removeMsg(msgId, index)
    },
    /* 展开收起 */
    mtoggle: function (e) {
      let i = e.currentTarget.dataset.index
      let msgId = e.currentTarget.dataset.id
      let mesitems = this.data.mesitems
      let isUnRead = true
      for (var n in mesitems) {
        if (msgId == mesitems[n].Id) {
          isUnRead = mesitems[n].IsUnRead
        }
      }

      if (!isUnRead) {
        let self = this
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', common.getAuthToken())
        common.invokeAPI(
          `${api.ApiRootUrl_Home}App/ReadMessage`,
          {
            // header: common.getAuthToken(),
            mallid: getApp().globalData.mallId,
            messageid: msgId,
          },
          {
            successCallback: function () {
              for (var i in mesitems) {
                if (msgId == mesitems[i].Id) {
                  mesitems[i].IsUnRead = false
                }
              }
              self.setData({
                mesitems: mesitems,
              })
            },
          }
        )
      }
      const curHandle = this
      if (this.data.mesitems[i].isshow) {
        this.setData({
          [`mesitems[${i}].isshow`]: !this.data.mesitems[i].isshow,
        })
        return
      }
      // this.resetOtherBlockStatus(i)
      if (this.data.mesitems[i].istrig) {
        this.initBlockPositionStatus(i)
        return
      }

      curHandle.setData(
        {
          [`mesitems[${this.data.curBCIndex}].isshow`]: false,
        },
        function () {
          curHandle.data.curBCIndex = i
          setTimeout(function () {
            curHandle.setData({
              [`mesitems[${i}].isshow`]: true,
            })
          }, 200)
        }
      )
    },
  })
)
