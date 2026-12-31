const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js');
const app = getApp()
let timer = null
let timer_scroll = null

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      MAX_DIS: 20,
      loading: false, //加载中
      over: false,
      lastItemID: '',
      lastItemTime: null,
      pageSize: 15,
      noData: false,
      loadmsg: '',
      isShowComfirm: false,
      curBCIndex: 0,
      isOpen: false,

      loading: false, //上拉加载更多的loading
      refreshLoading: false, //下拉刷新页面的loading
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      msgList: [],
      currentTouche: {
        x: 0,
        y: 0
      },
      timing: true,
      readList: []
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.pullDownComponent = this.selectComponent('#pulldown');
      this.getList();
    },

    initList: function () {
      this.setData({
        refreshLoading: true,
      })
      this.onPullDownRefresh();
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
    },

    onPullDownRefresh: function () {
      var that = this;
      this.setData({
        loading: false, //加载中
        over: false,
        lastItemID: '',
        lastItemTime: null,
        noData: false,
        loadmsg: '',
        msgList: [],
      })
      this.getList({callback:function(){
        wx.stopPullDownRefresh();
        that.setData({
          //list: [],
          refreshLoading: false,
        })
      }})
    },
    onscroll(e) {
      const { detail } = e
      this.setReadMsg(detail)
    },
    loadmore() {
      this.getList()
    },
    getList: function(callback) {
      //first:是否初次加载
      let self = this
      self.pullDownComponent.loadingStatus(1)
      let msgList = this.data.msgList
      if (this.data.over) {
        return
      }

      var postData = {
        mallId: getApp().globalData.mallId,
        lastId: this.data.lastItemID,
        pageSize: this.data.pageSize,
        // isPaging: true,
      }

      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      // 加载中
      this.setData({
        loading: true,
      })
      common.invokeAPI(api.ApiRoutUrl_Msg2 +  'notifyMessage/getMessageList', postData, {
        successCallback: function(res) {
          wx.hideLoading()
          let result = res.d
          if (callback){
            callback.callback();
          }
          if (res.m == 1) {
            if (result.length > 0) {
              self.setData({
                lastItemID: result[result.length-1].messageId,
              })
              let arr = result
              arr.forEach(item => {
                item.height = ''
                item.isshow = false
                item.istrig = true
                item.showDate = false
                item.x = 0 // x轴方向的偏移
                item.isOpen = false // 左滑是否已展开删除按钮
                item.currentX = 0 // 当前x的值
                item.top = 0
                item.height = ''
                item.isoverheight = false
                item._isUnRead = item.isUnRead
                item.content = self.transTxtHandle(item.content)
                item.contentPlain = self.toPlainSummary(item.content)
                item.summaryPlain = self.toPlainSummary(item.summary)
                item.summary = self.transTxtHandle(item.summary)
              })
              for (var i = 0; i < arr.length; i++) {
                let pageTime = arr[i].sendTime
                pageTime = pageTime.replace(/-/g, ':').replace(' ', ':')
                pageTime = pageTime.split(':')
                let date = new Date(pageTime[0], pageTime[1] - 1, pageTime[2])

                if (arr[i].sendTime.indexOf('.') != -1) {
                  arr[i].sendTime = arr[i].sendTime.substring(
                    0,
                    arr[i].sendTime.indexOf('.')
                  )
                }
                let d = new Date(arr[i].sendTime.replace(/-/g, '/'))
                if (self.isToday(date)) {
                  arr[i].month = '今天'
                  arr[i].time = self.formatAmPm(d)
                } else {
                  let month = date.getMonth() + 1
                  const now = new Date()
                  arr[i].month =
                    date.getFullYear() === now.getFullYear()
                      ? month + '月'
                      : date.getFullYear() + '年' + month + '月'
                  arr[i].time =
                    d.getFullYear() +
                    '年' +
                    (d.getMonth() + 1) +
                    '月' +
                    d.getDate() +
                    '日 ' +
                    self.formatAmPm(d)
                }
                if (!common.isNullOrEmpty(arr[i].Redirect)) {
                  let reg = new RegExp(
                    'a/user/' + getApp().globalData.mallId + '/notice/detail'
                  )
                  if (reg.test(arr[i].Redirect)) {
                    arr[i].showRedirectBt = false
                  } else {
                    arr[i].showRedirectBt = true
                  }
                } else {
                  arr[i].showRedirectBt = false
                }
                if (arr[i].coverImg) {
                  const _urlarr = arr[i].coverImg.split('.')
                  const _folder = _urlarr[_urlarr.length-1]
                  const _before = arr[i].coverImg.split(`.${_folder}`)[0]
                  arr[i].coverImg = `${_before}_400x0_3_0_80.${_folder}`
                }
                msgList.push(arr[i])
              }
              for (var i = 0; i < msgList.length; i++) {
                if (i == 0) {
                  msgList[i].showDate = true
                } else {
                  if (msgList[i].month != msgList[i - 1].month) {
                    msgList[i].showDate = true
                  }
                }
              }
              self.setData({
                msgList: msgList,
              })
              self.pullDownComponent.loadingStatus(2, result.length === self.data.pageSize)
              self.setItemTop()
            } else {
              if (!self.data.msgList.length) {
                self.setData({
                  noData: true,
                })
              }
              // if (_this.lastItemID != '')
              // 无数据且不存在上次最后一条数据,说明第一页就没数据,提示语为暂无
              if (self.data.lastItemID == '') {
                self.setData({
                  noData: true,
                })
              }
              self.pullDownComponent.loadingStatus(0, self.data.lastItemID == '')
            }
            // 当前页条数小于单页条数，说明加载完毕
            if (result.length < self.data.pageSize) {
              self.setData({
                over: true,
              })
            }
            // 加载结束
            self.setData({
              loading: false,
            })
            wx.hideLoading()
          }
        },
        errorCallback: function() {
          self.pullDownComponent.loadingStatus(-1)
          wx.hideLoading()
          if (callback) {
            callback.callback();
          }
        },
      })
    },
    transTxtHandle(newshowtext) {
      if(!newshowtext) return ''
      let newString = newshowtext.replace(/\n/g, '_@').replace(/\r/g, '_#')
      newString = newString.replace(/_#_@/g, '<br/>') // IE7-8
      newString = newString.replace(/_@/g, '<br/>') // IE9、FF、chrome
      newString = newString.replace(/\s/g, '&nbsp;') // 空格处理
      return newString
    },
    // 图文消息摘要转纯文本，供两行省略展示使用
    toPlainSummary(newshowtext) {
      if (!newshowtext) return ''
      return newshowtext
        .replace(/<br\s*\/?>/gi, '\n')
        .replace(/<\/(p|div|li)>/gi, '\n')
        .replace(/<[^>]+>/g, '')
        .replace(/&nbsp;/g, ' ')
        .replace(/&amp;/g, '&')
        .replace(/&lt;/g, '<')
        .replace(/&gt;/g, '>')
        .trim()
    },
    // 转成「早上/中午/晚上 h:mm」格式
    // 早上 5:00-11:59，中午 12:00-17:59，晚上 18:00-次日 4:59
    formatAmPm: function(date) {
      let hours = date.getHours()
      const minutes = date.getMinutes()
      const period = hours >= 5 && hours < 12 ? '早上' : hours >= 12 && hours < 18 ? '中午' : '晚上'
      hours = hours % 12
      if (hours === 0) {
        hours = 12
      }
      return period + hours + ':' + (minutes < 10 ? '0' + minutes : minutes)
    },
    isToday: function(date) {
      return new Date().getTime() - date.getTime() < 86400000
    },
    goMessage(e) {
      let msgId = e.currentTarget.dataset.id
      let url = decodeURIComponent(e.currentTarget.dataset.url)
      let msgType = e.currentTarget.dataset.messagetype
      if(msgType == 1) {
        wx.navigateTo({
          url: `/views/user/message/detail/index?id=${msgId}`,
        });
      }else {
        common.goRoutePage(url)
      }
    },
    //删除消息
    removeMsg: function(msgId, index) {
      var self = this
      common.invokeAPI(
        api.ApiRoutUrl_Msg2 +  'notifyMessage/removeMessage',
        {
          mallId: getApp().globalData.mallId,
          messageId: msgId,
        },
        {
          successCallback: function() {
            var msgList = self.data.msgList
            msgList.splice(index, 1)
            for (var i = 0; i < msgList.length; i ++) {
              if (i == 0) {
                msgList[i].showDate = true
              } else {
                if (msgList[i].month != msgList[i - 1].month) {
                  msgList[i].showDate = true
                }
              }
            }
            self.setData({
              msgList: msgList,
            })
          },
        }
      )
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      if (!this.data.loading) {
        this.getList()
      }
    },

    handleMovableChange(e) {
      let i = e.currentTarget.dataset.index
      if(this.data.msgList.length > 0) {
        this.setData({
          ['msgList[' + i + '].currentX']: e.detail.x,
        })
      }
    },
    initBlockPositionStatus(i) {
      if(this.data.msgList.length > 0) {
        this.setData({
          ['msgList[' + i + '].istrig']: false,
          ['msgList[' + i + '].currentX']: 0,
          ['msgList[' + i + '].x']: 0,
          ['msgList[' + i + '].isOpen']: false,
        })
      }
    },
    resetOtherBlockStatus(i) {
      this.data.msgList.forEach((item, index) => {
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
    handleTouchend(e) {
      const { clientX } = e.changedTouches[0]
      const { index } = e.currentTarget.dataset
      const item = this.data.msgList[index]
      if (!item || item.isshow) {
        return
      }
      // 左滑超过阈值展开删除按钮，否则收起；卡片本身不位移
      const isOpen =
        this.data.currentTouche.x - clientX >= this.data.MAX_DIS
      // 本次手势已按滑动处理，拦截紧随其后的 tap
      this.swipeHandled =
        Math.abs(this.data.currentTouche.x - clientX) >= this.data.MAX_DIS
      this.setData({
        [`msgList[${index}].isOpen`]: isOpen
      })
    },
    handleTouchstart: function(e) {
      let { clientX, clientY } = e.changedTouches[0];
      let { index } = e.currentTarget.dataset;
      let msgList = this.data.msgList.map((m,i) => {
        if(index !== i) {
          m.x = 0
          m.currentX = 0
          m.isOpen = false
        }
        return m
      })
      this.setData({
        msgList: msgList
      })    
      this.swipeHandled = false
      this.setData({
        currentTouche: {
          x: clientX,
          y: clientY
        }
      })
    },
    handleDeleteMsg: function(e) {
      let index = e.currentTarget.dataset.index
      let msgId = e.currentTarget.dataset.id
      this.removeMsg(msgId, index)
    },
    msgTap(e) {
      clearTimeout(timer)
      const index = e.currentTarget.dataset.index
      if (this.swipeHandled) {
        this.swipeHandled = false
        return
      }
      if (this.data.msgList[index] && this.data.msgList[index].isOpen) {
        this.setData({
          [`msgList[${index}].isOpen`]: false
        })
        return
      }
      const isshow = this.data.msgList[index].isoverheight?!this.data.msgList[index].isshow:false
      const prop = `msgList[${index}].isshow`
      this.setData({
        [prop]: isshow
      })
      if(this.data.msgList[index].height) {
        return
      }
      wx.createSelectorQuery().in(this).select('#msg_item_'+index).boundingClientRect((rect) => {
        const height = `msgList[${index}].height`
        this.setData({
          [height]: rect.height+'px'
        })
      }).exec()
    },
    setItemTop() {
      const self = this
      const bot_h = getApp().globalData.windowHeight - 64
      setTimeout(() => {
        self.data.msgList.forEach((f, i) => {
          wx.createSelectorQuery().in(this).select(f.messageType == 2 ? '#msg_measure_'+i : '#msg_item_'+i).boundingClientRect((rect) => {
            const height = `msgList[${i}].height`
            const isoverheight = `msgList[${i}].isoverheight`
            self.setData({
              [height]: rect.height+'px',
              // 纯文字消息按完整内容是否超过四行折叠；图文 / 纯图消息完整展示
              [isoverheight]: f.messageType == 2 && rect.height > 168,
            })
          }).exec()
        })
      }, 500)
      setTimeout(() => {
        self.data.msgList.forEach((f, i) => {
          wx.createSelectorQuery().in(this).select('#msg_item_'+i).boundingClientRect((rect) => {
            const top = `msgList[${i}].top`
            const isUnRead = `msgList[${i}]._isUnRead`
            self.setData({
              [top]: rect.top,
              [isUnRead]: !f.isUnRead ? false : rect.top > bot_h
            })
          }).exec()
        })
        self.readMsgs()
      }, 1000)
    },
    setReadMsg(scrollTop) {
      clearTimeout(timer_scroll)
      timer_scroll = setTimeout(() => {
        const bot_h = getApp().globalData.windowHeight - 64
        const self = this
        self.data.msgList.forEach((f, i) => {
          wx.createSelectorQuery().in(this).select('#msg_item_'+i).boundingClientRect((rect) => {
            const isUnRead = `msgList[${i}]._isUnRead`
            self.setData({
              [isUnRead]: !f.isUnRead ? false : rect.top > bot_h
            })
          }).exec()
        })
        self.readMsgs()
      }, 300)
    },
    readMsgs() {
      const self = this
      clearTimeout(timer)
      timer = setTimeout(() => {
        const messageIdList = self.data.msgList.filter(f => !f._isUnRead && f.isUnRead).map(m => m.messageId)
        if(messageIdList.length === self.data.readList.length) {
          clearTimeout(timer)
          return
        }
        const list = messageIdList.filter(f => !self.data.readList.includes(f))
        self.setData({
          readList: messageIdList
        })
        if(!list.length) return
        common.invokeAPI(
          api.ApiRoutUrl_Msg2 +  'notifyMessage/readMessages',
          {
            mallId: getApp().globalData.mallId,
            messageIdList: list
          },
          {
            successCallback: function() {
            },
          }
        )
      }, 1000)
      
    },
    goSettings() {
      wx.navigateTo({
        url: '/views/user/message/settings/index'
      })
    }
  })
)
