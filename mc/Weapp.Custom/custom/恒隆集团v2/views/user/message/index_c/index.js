const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
let timer = null
let timerScroll = null
import {getMainMall, getMallList, getCurrentMall} from '../../../../extra/extraUtils/getMall'
import {getUnReadMessageCount, getMessageList} from '../../../../extra/apis/message'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      currentMallIndex: 0,
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      MAX_DIS: 20,
      over: false,
      lastItemID: '',
      lastItemTime: null,
      pageSize: 15,
      noData: false,
      loadmsg: '',
      isShowComfirm: false,
      curBCIndex: 0,
      isOpen: false,

      loading: false, // 上拉加载更多的loading
      refreshLoading: false, // 下拉刷新页面的loading
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      msgList: [],
      currentTouche: {
        x: 0,
        y: 0,
      },
      timing: true,
      readList: [],
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.setMallList()
    },
    async setMallList () {
      const [list, mainMall, currentMall] = await Promise.all([getMallList(), getMainMall(), getCurrentMall()])
      const unincludesMalls = [mainMall.MallId,currentMall.MallId]
      const newList = [...(mainMall.MallId === currentMall.MallId ? [ {
        ...currentMall,
        type: 'current',
      }] : [{
        ...mainMall,
        type: 'main',
      },{
        ...currentMall,
        type: 'current',
      }]), ...(list.filter(n => !unincludesMalls.includes(n.MallId)) || [])]

      this.data.mallId =  currentMall.MallId
      this.getList()

      const mallList = await this.getShowMallList(newList?.map(n => ({
        label: n.MallName,
        value: n.MallId,
        type: n.type,
      })))
      this.setData({
        mallId: currentMall.MallId,
        mallList,
      },() => {
        this.getListUnReadMsg()

      })
    },
    async getShowMallList (list) {
      const result = []
      wx.showLoading()
      try{
        for (let i = 0;  i< list.length; i ++) {
          const n = list[i]
          if(n.type) {
            result.push(n)
            continue
          }
          const res = await getMessageList({
            mallId: n.value,
            lastId:0,
            pageSize: 1,
          }, {isShowLoading: false})
          if(res.d?.length) {
            result.push(n)
          }
        }
      }catch (e) {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', e)
      }
      wx.hideLoading()
      return result
    },
    scrollHandler () {
      this.getListUnReadMsg()
    },
    getUnReadMsg (i, isChange) {
      if(i === -1) {
        return
      }
      const { mallList} = this.data
      const item = mallList[i]
      if((item?.loaded || item?.loading) && !isChange) {
        return
      }
      item.loading = true
      getUnReadMessageCount({
        mallId: mallList[i].value,
      }, {
        isShowLoading: false,
      }).then(res => {
        if(!res.d) {
          return
        }
        item.loading = false
        item.loaded = true
        this.setData({
          [`mallList[${i}].unReadCount`]: res.d?.count,
        })
      }).catch(() => {
        item.loading = false
      })
    },
    getListUnReadMsg () {
      const {mallList} = this.data
      const {windowWidth} = wx.getSystemInfoSync() // 获取窗口高度
      mallList.forEach((n,i) => {
        const query = this.createSelectorQuery() // 创建选择器查询实例
        query.select(`.tabItem${i}`).boundingClientRect() // 选择目标元素并获取其位置信息
        query.exec((res) => {
          const {right, left} = res[0] || {} // 获取目标元素的位置信息
          if ((right > 0 && right < windowWidth) || (left > 0 && left < windowWidth)) {
            // 元素在视图中的处理逻辑
            this.getUnReadMsg(i)
          }
        })
      })
    },
    initList: function () {
      this.setData({
        refreshLoading: true,
      })
      this.onPullDownRefresh()
    },

    onPullDownRefresh: function () {
      // eslint-disable-next-line @typescript-eslint/no-this-alias
      var that = this
      this.setData({
        loading: false, // 加载中
        over: false,
        lastItemID: '',
        lastItemTime: null,
        noData: false,
        loadmsg: '',
        msgList: [],
      })
      this.getList({callback:function (){
        wx.stopPullDownRefresh()
        that.setData({
          // list: [],
          refreshLoading: false,
        })
      }})
    },
    onscroll (e) {
      const { detail } = e
      this.setReadMsg(detail)
    },
    loadmore () {
      this.getList()
    },
    getList: function (callback) {
      // first:是否初次加载
      // eslint-disable-next-line @typescript-eslint/no-this-alias
      let self = this
      self.pullDownComponent.loadingStatus(1)
      if (this.data.over) {
        return
      }
      var postData = {
        mallId: this.data.mallId || getApp().globalData.mallId,
        lastId: this.data.lastItemID,
        pageSize: this.data.pageSize,
      }

      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      // 加载中
      this.setData({
        loading: true,
      })
      common.invokeAPI(`${api.ApiRoutUrl_Msg2}notifyMessage/getMessageList`, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          let result = res.d
          if (callback){
            callback.callback()
          }
          if (res.m === 1) {
            if (result.length > 0) {
              let msgList = self.data.msgList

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
                item.currentX = 0 // 当前x的值
                item.top = 0
                item.height = ''
                item.isoverheight = false
                item._isUnRead = item.isUnRead
                item.originContent = item.content
                item.originSummary = item.summary
                item.content = self.transTxtHandle(item.content)
                item.summary = self.transTxtHandle(item.summary)
              })
              for (var i = 0; i < arr.length; i++) {
                let pageTime = arr[i].sendTime
                pageTime = pageTime.replace(/-/g, ':').replace(' ', ':')
                pageTime = pageTime.split(':')

                if (arr[i].sendTime.indexOf('.') !== -1) {
                  arr[i].sendTime = arr[i].sendTime.substring(
                    0,
                    arr[i].sendTime.indexOf('.')
                  )
                }
                let d = new Date(arr[i].sendTime.replace(/-/g, '/'))

                arr[i].time = common.dateFormat(d, 'yyyy年MM月dd日')
                if (!common.isNullOrEmpty(arr[i].Redirect)) {
                  let reg = new RegExp(
                    `a/user/${getApp().globalData.mallId}/notice/detail`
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
                if (i === 0) {
                  msgList[i].showDate = true
                } else {
                  if (msgList[i].month !== msgList[i - 1].month) {
                    msgList[i].showDate = true
                  }
                }
              }
              self.setData({
                msgList: msgList,
              })
              self.pullDownComponent.loadingStatus(2, result.length === self.data.pageSize)
            } else {
              // 无数据且不存在上次最后一条数据,说明第一页就没数据,提示语为暂无
              if (self.data.lastItemID === '') {
                self.setData({
                  noData: true,
                })
              }
              self.pullDownComponent.loadingStatus(0, self.data.lastItemID === '')
            }
            const {msgList, pageSize} = self.data
            self.setData({
              loading: false,
              noData: msgList.length === 0,
              over: result.length < pageSize,
            })
            wx.hideLoading()
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          self.pullDownComponent.loadingStatus(-1)
          wx.hideLoading()
          if (callback) {
            callback.callback()
          }
        },
      })
    },
    transTxtHandle (newshowtext, type) {
      if(!newshowtext) return ''
      let newString = newshowtext.replace(/\n/g, '_@').replace(/\r/g, '_#')
      newString = newString.replace(/_#_@/g, '<br/>') // IE7-8
      newString = newString.replace(/_@/g, '<br/>') // IE9、FF、chrome
      if(type !== 'detail') {
        newString = newString.replace(/\s/g, '&nbsp;') // 空格处理
      }
      newString = newString.replace(/\\\//g, '/')
      return `<p style="margin: 0;${type !== 'detail' ? 'text-overflow: ellipsis;overflow: hidden; display: -webkit-box;-webkit-line-clamp: 3;-webkit-box-orient: vertical;' : ''}">${newString}</p>`
    },
    isToday: function (date) {
      return new Date().getTime() - date.getTime() < 86400000
    },
    isYestday: function (date) {
      var now = new Date() // 当前时间
      var today = new Date(
        now.getFullYear(),
        now.getMonth(),
        now.getDate()
      ).getTime() // 今天凌晨
      var yestday = new Date(today - 24 * 3600 * 1000).getTime()
      return date.getTime() < today && yestday <= date.getTime()
    },
    async showDetail (e) {
      const {index} = e.currentTarget.dataset
      const {mallId, mallList, msgList} = this.data
      const item =  msgList[index]

      this.setData({
        showDetail: true,
        detailIndex: index,
        detailItem: {
          ...item,
          content: this.transTxtHandle(item.originContent, 'detail'),
          summary: this.transTxtHandle(item.originSummary, 'detail'),
        },
      })
      if(item.isUnRead || item._isUnRead) {
        await this.readMessages([item.messageId])
        this.getUnReadMsg(mallList.findIndex(n => n.value === mallId), true)
      }
      this.setData({
        [`msgList[${index}]._isUnRead`]: false,
        [`msgList[${index}].isUnRead`]: false,
      })
    },
    async goMessage (e) {
      const {index} = e.currentTarget.dataset
      const { url, messageId ,isUnRead} = this.data.msgList[index]
      if(isUnRead) {
        this.readMessages([messageId])

      }
      this.setData({
        [`msgList[${index}]._isUnRead`]: false,
        [`msgList[${index}].isUnRead`]: false,
      })
      const mainMall = await getMainMall()
      if(mainMall.MallId !== this.data.mallId ) {
        try{
          await this.selectComponent('#toMainMallModal').showHandler()
        }catch (e) {
          return e
        }
      }

      if(common.isLogin()) {
        common.goRoutePage(decodeURIComponent(url))
      }else {
        common.goAuthPage(decodeURIComponent(url))
      }
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      if (!this.data.loading) {
        this.getList()
      }
    },

    handleMovableChange (e) {
      let i = e.currentTarget.dataset.index
      if(this.data.msgList.length > 0) {
        this.setData({
          [`msgList[${i}].currentX`]: e.detail.x,
        })
      }
    },
    initBlockPositionStatus (i) {
      if(this.data.msgList.length > 0) {
        this.setData({
          [`msgList[${i}].istrig`]: false,
          [`msgList[${i}].currentX`]: 0,
          [`msgList[${i}].x`]: 0,
        })
      }
    },
    resetOtherBlockStatus (i) {
      this.data.msgList.forEach((item, index) => {
        if (i !== index) {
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
      let { clientX } = e.changedTouches[0]
      let { index } = e.currentTarget.dataset
      if (clientX >= this.data.currentTouche.x) {  // 右滑
        this.setData({
          [`msgList[${index}].x`]: 0,
        })
      } else {   // 左滑
        if (this.data.currentTouche.x - clientX >= this.data.MAX_DIS) {
          this.setData({
            [`msgList[${index}].x`]: '-168rpx',
          })
        } else {
          this.setData({
            [`msgList[${index}].x`]: 0,
          })
        }
      }
    },
    handleTouchstart: function (e) {
      let { clientX, clientY } = e.changedTouches[0]
      let { index } = e.currentTarget.dataset
      let msgList = this.data.msgList.map((m,i) => {
        if(index !== i) {
          m.x = 0
          m.currentX = 0
        }
        return m
      })
      this.setData({
        msgList: msgList,
      })    
      this.setData({
        currentTouche: {
          x: clientX,
          y: clientY,
        },
      })
    },

    setReadMsg () {
      clearTimeout(timerScroll)
      timerScroll = setTimeout(() => {
        const botH = getApp().globalData.windowHeight - 64
        // eslint-disable-next-line @typescript-eslint/no-this-alias
        const self = this
        self.data.msgList.forEach((f, i) => {
          wx.createSelectorQuery().in(this).select(`#msg_item_${i}`).boundingClientRect((rect) => {
            const isUnRead = `msgList[${i}]._isUnRead`
            self.setData({
              [isUnRead]: !f.isUnRead ? false : rect.top > botH,
            })
          }).exec()
        })
        self.readMsgs()
      }, 300)
    },
    readMsgs () {
      // eslint-disable-next-line @typescript-eslint/no-this-alias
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
          readList: messageIdList,
        })
        if(!list.length) return
        self.readMessages(list)
      }, 1000)
    },
    readMessages (list) {
      const {mallId} = this.data
      return new Promise((resolve, reject) => {
        common.invokeAPI(
          `${api.ApiRoutUrl_Msg2}notifyMessage/readMessages`,
          {
            mallId: mallId || getApp().globalData.mallId,
            messageIdList: list,
          },
          {
            successCallback:  (res) => {
              console.log(res)
              resolve(res)
            },
            errorCallback: reject,
          }
        )
      })
    },
    changeMall (e) {
      this.setData({
        mallId: e.detail,
      })
      this.data.over = false
      this.data.msgList = []
      this.data.lastItemID = ''
      this.getList()
    },
    headBackEvent () {
      this.setData({
        showDetail: false,
      })
    },
  })
)
