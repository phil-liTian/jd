// views/activity/list/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')


Page(master.build({

  /**
     * 页面的初始数据
     */
  data: {
    pageIndex: 1,
    pageSize: 10,
    loadText: '', //加载提醒文案
    loading: false, //加载状态   true表示加载中
    over: false, //是否加载完成  true表示加载全部
    list: [],
    greenValue: '',
    bgUrl: '',
  },
  /**
     * 生命周期函数--监听页面加载
     */
  onLoad: function (options) {
    this.getData()
    this.getUserGreenValue()
    this.getBgImg()
  },
  getBgImg () {
    let that = this
    let postData = {
      mallid: getApp().globalData.mallId,
      configNo: 'gf_bg_img',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          let elementList = res.d.data.find(f => f.moduleId == 'module1').elementList
          that.setData({
            bgUrl: common.formatImgUrl(elementList[0].property.recordBg.value, 750, 560, 1, 100, '_raw'),
          })
        }

      },
      errorCallback: function (res) { },
    })
  },
  getUserGreenValue () {
    let that = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/getUserGreenValue`, postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          that.setData({
            greenValue: res.d.data.value,
          })
        }
      },
      errorCallback: function (res) { },
    })
  },
  loadMore: function () {
    this.getData(false)
  },

  getData () {
    let that = this
    let postData = {
      mallid: getApp().globalData.mallId,
      pageModel: {
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
      },
    }
    if (this.data.over) {
      //加载完成
      return
    }
    // 加载中
    this.setData({
      loading: true,
      loadText: '正在加载中...',
    })
    wx.showLoading({
      title: '加载中',
      mask: true,
    })
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/YiDiGang/myGreenValue`, postData, {
      successCallback: function (res) {
        wx.hideLoading()
        let list = that.data.list
        if (res.d.bizCode == 1) {
          let data = res.d.data.data
          if (data == null || data.length == 0) {
            that.data.loadText = that.data.pageIndex == 1 ? '暂无数据' : '以上为全部'
            that.data.over = true
          } else {
            data.forEach(element => {
              switch (element.taskType) {
              case 1:
                element.title = '写字楼认证'
                break
              case 2:
                element.title = '分享助力'
                break
              case 3:
                element.title = '绿色步数'
                break
              case 4:
                element.title = '绿色消费'
                break
              case 5:
                element.title = '打卡任务'
                break
              case 6:
                element.title = '活动报名'
                break
              case 7:
                element.title = '兑换礼品回滚'
                break
              case 8:
                element.title = '每日任务完成奖励'
                break
              case -1:
                element.title = '积分兑换'
                break
              case -2:
                element.title = '礼品兑换'
                break
              case -3:
                element.title = '退货退积分'
                break
              case -4:
                element.title = '退活动订单'
                break
              case 100:
                element.title = '浏览任务'
                break
              default:
                element.title = '完成任务'
              }
            })
            list = list.concat(data)
          }
          that.data.loadText = ''
          if (data.length < that.data.pageSize) {
            that.data.loadText = '以上为全部'
            that.data.over = true
          }
          that.setData({
            pageIndex: that.data.pageIndex + 1,
            over: that.data.over,
            loadText: that.data.loadText,
            loading: false,
            list,
          })
        }
      },
      errorCallback: function (res) {
        wx.hideLoading()
      },
    })
  },


  /**
     * 生命周期函数--监听页面初次渲染完成
     */
  onReady: function () {

  },

  /**
     * 生命周期函数--监听页面显示
     */
  onShow: function () {

  },

  /**
     * 生命周期函数--监听页面隐藏
     */
  onHide: function () {

  },

  /**
     * 生命周期函数--监听页面卸载
     */
  onUnload: function () {

  },

}))