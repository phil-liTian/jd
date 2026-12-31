const master = require('../../../utils/app/master.js')
const app = getApp()
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const { map } = require('../../../utils/route/shop.js')
let { domain, statusBarHeight, windowHeight } = app.globalData
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      tabList: [],
      msOriginList: [],
      tuanList: [],
      msCurrentTime: '',
      jifen: getApp().globalData.jifen,
    },

    getList: function () {
      var postData = {
        MallId: getApp().globalData.mallId,
        PageIndex: 0,
        Count: 300,
        DataSource: 10,
        TuanType: 3,
        QueryCategory: true,
      }
      let that = this

      wx.showLoading({
        mask: true,
        title: '加载中...',
      })

      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/List', postData, {
        successCallback: function (res) {
          if (res && res.m == 1) {
            let { Tuans: tuans, ServerTime: msCurrentTime } = res.d
            if (!tuans.length) {
              wx.hideLoading()
              return
            }
            let msOriginList = []
            tuans.forEach((item, index) => {
              if (item.EndTime > msCurrentTime) {
                item.url = `${domain}a/tuan/${getApp().globalData.mallId}/tuan/detail?tid=${item.Id}`
                item.selfOrder = index //添加记录顺序字段
                item.BeginTime = item.BeginTime * 1000 //接口返回的是秒
                item.beginTimeFull = common.dateFormat(new Date(item.BeginTime), 'yyyy/MM/dd HH:mm:ss')
                item.beginTimeSlot = common.dateFormat(new Date(item.BeginTime), 'HH:mm')
                item.beginTimeSeek = common.dateFormat(new Date(item.BeginTime), 'yyyy/MM/dd') + ' ' + item.beginTimeSlot
                item.imageUrl = item.SmallImage
                  ? common.formatImgUrl(item.SmallImage, 200, 200, 3, 100, '_raw')
                  : common.formatImgUrl(item.BigImage, 200, 200, 1, 100, '_raw')
                item.showPriceOnly = true
                if (item.IsCompatFullScore) {
                  item.showPriceOnly = false
                  if (!item.IsAllowDynamicDeduct && item.IsAllowScoreDeduct) {
                    item.payScore = item.TuanPayScore
                    item.payAmount = item.TuanPayAmount
                  } else {
                    item.showPriceOnly = true
                  }
                  if (item.payAmount > 0) {
                    item.payment = item.payAmount + '元'
                    if (item.payScore > 0) {
                      item.payment += '+' + item.payScore + that.data.jifen
                      item.isMixedPay = true
                    }
                  } else {
                    if (item.payScore > 0) {
                      item.payment = item.payScore + that.data.jifen
                    }
                  }
                }
                msOriginList.push(item)
              }
            })
            //按开始时间升序12:00->13:00 排序(tab项)
            msOriginList.sort(function (a, b) {
              return a.BeginTime - b.BeginTime
            })
            console.log(msOriginList)
            that.setData({
              msOriginList,
              msCurrentTime
            })
            that.initList()
          }
          wx.hideLoading()
        },
        errorCallback: function (res) {
          wx.hideLoading()
          self.setData({
            loading: false,
          })
        },
      })
    },

    initList: function () {
      let list = this.data.msOriginList
      let tabList = this.data.tabList
      let date = common.dateFormat(new Date(), 'yyyy/MM/dd')
      let today = new Date(`${date} 23:59:59`).getTime()
      let tomorrow = today + 24 * 60 * 60 * 1000
      let afterSevenDay = today + 7 * 24 * 60 * 60 * 1000
      let now = Date.now()
      let isHaveBegining = false
      list.forEach(ele => {
        if (now > ele.BeginTime) {
          let data = {
            title: '正在秒杀',
            select: true,
            dataTime: 0,
          }
          isHaveBegining = true
          tabList.push(data)
        }
        if (now < ele.BeginTime) {
          let data = {}
          //今天
          if (ele.BeginTime < today) {
            data.title = ele.beginTimeSlot + '开抢'
          }
          if (ele.BeginTime >= today && ele.BeginTime < tomorrow) {
            //明天
            data.title = '明日 ' + ele.beginTimeSlot + '开抢'
            data.stye = 'wide'
          }
          console.log(ele.BeginTime)
          //明日之后
          if (ele.BeginTime >= tomorrow && ele.BeginTime < afterSevenDay) {
            data.title = common.dateFormat(ele.beginTimeFull, 'MM月dd日') + ' ' + ele.beginTimeSlot + '开抢'
            data.stye = 'wide'
          }
          data.isMore = false
          data.beginTime = ele.BeginTime
          if (ele.BeginTime >= afterSevenDay) {
            data.title = '更多'
            data.beginTime = afterSevenDay
            data.isMore = true
          }
          data.select = false
          data.dataTime = ele.beginTimeSeek
          tabList.push(data)
        }
      })
      let map = new Map()
      let newArr = tabList.filter(item => !map.has(item.title) && map.set(item.title))

      let num = isHaveBegining ? 4 : 3
      let data = {}
      if (newArr.length > num) {
        //7天内tab的数据超过3个时后面的放入更多
        newArr.forEach((ele, index) => {
          if (index == num) {
            data = ele
            data.title = '更多'
            data.stye = ''
            data.isMore = true
          }
        })
      }
      newArr.length = newArr.length > num ? num : newArr.length
      if (data.dataTime) {
        newArr.push(data)
      }
      newArr[0].select = true
      console.log(newArr)
      this.setData({
        tabList: newArr,
      })
      this.initTuanList(0)
    },
    tabTap: function (e) {
      this.initTuanList(e.currentTarget.dataset.index)
    },
    initTuanList: function (index) {
      let tabList = this.data.tabList
      let msOriginList = this.data.msOriginList
      let tuanList = []
      let isMore = tabList[index].isMore
      let beginTimeSeek = isMore ? tabList[index].beginTime : tabList[index].dataTime
      tabList.forEach((ele, idx) => {
        ele.select = index == idx
      })
      msOriginList.forEach(ele => {
        if (isMore && ele.BeginTime >= beginTimeSeek) {
          tuanList.push(ele)
          return
        }
        if (ele.beginTimeSeek == beginTimeSeek) {
          tuanList.push(ele)
        }
        if (beginTimeSeek == 0 && Date.now() > ele.BeginTime) {
          tuanList.push(ele)
        }
      })
      this.setData({
        tuanList,
        tabList,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */

    onLoad: function (options) {
      this.getList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function (options) { },

    /**
  * 用户点击右上角分享
  */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl;
      return {
        path: shareUrl
      }
    },
    onShareTimeline: function () {
      return {
        title: '限时秒杀',
      }
    },
  }),
)
