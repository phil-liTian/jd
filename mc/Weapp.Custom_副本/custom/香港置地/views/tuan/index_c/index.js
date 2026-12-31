const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    tabData: [{
      title: '活动',
      select: false,
      url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=1`,
    }, {
      title: '购买',
      select: true,
      url: `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/index`,
    }, {
      title: '领券',
      select: false,
      url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=2`,
    }],
    // 状态列表
    statedata: [{
      id: 0,
      name: '全部',
    }, {
      id: 1,
      name: '即将上线',
    }, {
      id: 2,
      name: '进行中',
    }, {
      id: 3,
      name: '往期购买',
    }],
    homeUrl: getApp().globalData.homePageUrl,// 首页地址
    shopUrl: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/list`,// 商户地址
    activityUrl: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=1`,// 活动地址
    giftUrl: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/list`,// 积分兑礼地址
    mineUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`,// 我的地址
    curstate: 0,
    count: 5, // 团购查询数量
    SearchType:0,// 状态
    categoryID: 0, // 分类编号
    lasttuanID: 0, // 最后一个团购编号
    loading: false, // 加载状态
    tuanListType: 0, // 0精选模式  1小图模式
    _loadTuan: true, // 是否加载团购，如果团购列表已到达尾部，不需要再加载
    _showSoldout: false, // 显示已售馨
    dateNow: 0, // 服务器当前时间
    timeDiff: 0, // 服务器当前时间与手机当前时间差
    intervalStarted: false, // 定时器是否开启
    setTimeInterval: '',
    list: [],
    indexNum: 0,
    idx: 0,
    scrollLeft: 0,
    currentCategoryImage: '',
    currentCategoryImageName: '',
    recommendDisplay: 'none',
    resUrl: '',
    wechatAdID: '',
    WechatAdType: '',
    categories: [{
      Id: 0,
      Name: '全部',
      Weight: 0,
    }],
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
    loadmsg: '加载中',
    dataNone: 'none',
    tuanUrl: '',
    orderUrl: '',
    quanUrl: '',
    shareData: {},
  },

  getList: function (first) { // first:是否初次加载
    let self = this
    let loading = this.data.loading
    if (!this.data._loadTuan || loading) {
      return
    }
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })
    // 查询推荐位（占位）
    this.getRecommend()

    var postData = {
      MallId: getApp().globalData.mallId,
      CategoryId: this.data.categoryID,
      PageIndex: this.data.lasttuanID,
      PageSize: 10,
      SearchType: this.data.SearchType,
      ShowType:1,
    }
    if (first) { // 初次加载
      postData.QueryCategory = true
      postData.QueryListType = true
    }
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })
    // 加载中
    this.setData({
      loading: true,
    })
    common.invokeAPI(`${api.ApiRootUrl_Tuan}Customization/GetTuanList`, postData, {
      successCallback: function (res) {
        let result = res.d
        let TuanListModelItems = result.TuanListModelItems
        let showSoldout = result.ShowSoldout
        let tuanListType
        let lasttuanID = self.data.lasttuanID
        let dateNow = +new Date(result.ServerTime * 1000)
        let timeDiff = Date.now() - dateNow
        self.setData({
          timeDiff: timeDiff,
          dateNow: dateNow,
        })
        console.log('dateNow', dateNow)
        if (result.TuanListType != null) {
          tuanListType = result.TuanListType
        }

        if (TuanListModelItems == null || TuanListModelItems.length == 0) {
          let loadmsg
          let dataNone = 'none'
          if (first) {
            loadmsg = ''
            dataNone = 'display'
          } else {
            loadmsg = '以上为全部'
          }
          self.setData({
            _loadTuan: false,
            loadmsg: loadmsg,
            dataNone: dataNone,
          })
        } else {
          lasttuanID += 1
          if (TuanListModelItems.length < self.data.count) {
            self.setData({
              _loadTuan: false,
              loadmsg: '以上为全部',
            })
          }

          var list = self.data.list
          for (let i = 0; i < TuanListModelItems.length; i++) {
            let bigImg
            let smallImg
            let start = +new Date(TuanListModelItems[i].StarTimeStamp * 1000) // 团购开始时间
            let end = +new Date(TuanListModelItems[i].EndTimeStamp * 1000) // 团购结束时间

            let type = TuanListModelItems[i].Type // 团购类型
            // 小图模式
            if (!common.isNullOrEmpty(TuanListModelItems[i].SmallImage)) {
              smallImg = common.formatImgUrl(TuanListModelItems[i].SmallImage, 190, 253, 1, 100, '_raw')
            } else {
              smallImg = common.formatImgUrl(TuanListModelItems[i].BigImage, 190, 253, 1, 100, '_raw')
            }
            TuanListModelItems[i].smallImg = smallImg
            TuanListModelItems[i].href = `${self.domain}a/tuan/${getApp().globalData.mallId}/tuan/detail?tid=${TuanListModelItems[i].Id}` // 跳转链接
            TuanListModelItems[i].start = start
            TuanListModelItems[i].end = end

            let dateNow = self.data.dateNow
            let timediff1 = 7*24*60*60*1000
            let timediff2 = end-dateNow
            if(end>dateNow && timediff2<=timediff1){
              TuanListModelItems[i].almostend =true
            }else{
              TuanListModelItems[i].almostend =false
            }
            TuanListModelItems[i].actitimes = `${common.dateFormat(TuanListModelItems[i].StartTime, 'yyyy.MM.dd')} 至 ${common.dateFormat(TuanListModelItems[i].EndTime, 'yyyy.MM.dd')}`
            // 拼团头像
            if (type == 2 && TuanListModelItems[i]?.GroupMasterInfos?.length > 0) {
              for (var n in TuanListModelItems[i].GroupMasterInfos) {
                if (common.isNullOrEmpty(TuanListModelItems[i].GroupMasterInfos)) {
                  TuanListModelItems[i].GroupMasterInfos[n] = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                } else {
                  if (TuanListModelItems[i].GroupMasterInfos[n].indexOf('http') == -1) {
                    TuanListModelItems[i].GroupMasterInfos[n] = common.formatImgUrl(TuanListModelItems[i].GroupMasterInfos[n], 40, 40, 1, 80)
                  }
                }
              }
            }
            TuanListModelItems[i].showPriceOnly = true
            if (TuanListModelItems[i].IsAllowScoreDeduct) {
              let json = {}
              json.Text = `支持${self.data.jifen}抵扣`
              json.Order = 0
              json.Color = null
              TuanListModelItems[i].Remarks.push(json)
            }
            if (TuanListModelItems[i].IsCompatFullScore) {
              TuanListModelItems[i].showPriceOnly = false
              if (TuanListModelItems[i].Type == 2) {
                if (!TuanListModelItems[i].IsAllowScoreDeduct) {
                  TuanListModelItems[i].payAmount = TuanListModelItems[i].GroupPrice
                } else {
                  TuanListModelItems[i].payScore = TuanListModelItems[i].GroupPayScore
                  TuanListModelItems[i].payAmount = TuanListModelItems[i].GroupPayAmount
                  if (TuanListModelItems[i].IsAllowDynamicDeduct) {
                    TuanListModelItems[i].payAmount = TuanListModelItems[i].GroupPrice
                    TuanListModelItems[i].payScore = 0
                  }
                }
              } else {
                if (!TuanListModelItems[i].IsAllowDynamicDeduct && TuanListModelItems[i].IsAllowScoreDeduct) {
                  TuanListModelItems[i].payScore = TuanListModelItems[i].TuanPayScore
                  TuanListModelItems[i].payAmount = TuanListModelItems[i].TuanPayAmount
                } else {
                  TuanListModelItems[i].showPriceOnly = true
                }
              }
              if (TuanListModelItems[i].payAmount > 0) {
                TuanListModelItems[i].payment = `￥${TuanListModelItems[i].payAmount}`
                if (TuanListModelItems[i].payScore > 0) {
                  TuanListModelItems[i].payment += `+${TuanListModelItems[i].payScore}${self.data.jifen}`
                }
              } else {
                if (TuanListModelItems[i].payScore > 0) {
                  TuanListModelItems[i].payment = TuanListModelItems[i].payScore + self.data.jifen
                }
              }
            }
            list.push(TuanListModelItems[i])
          }
          console.log('list', list)
          self.setData({
            _showSoldout: showSoldout,
            tuanListType: tuanListType,
            lasttuanID: lasttuanID,
            list: list,
          })

        }
        self.handleInterval()
        self.setData({
          loading: false,
        })
        wx.hideLoading()
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
        wx.hideLoading()
        self.setData({
          loading: false,
        })
      },
    })
  },
  // 获取团购分类
  getcategories () {
    let postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_Tuan}Tuan/GetTuanCategoryList`, postData, {
      successCallback: (res) => {
        let result = res.d
        if (this.data.categories.length == 1 && result.Categories != null && result.Categories.length > 0) {
          let cateforyId = this.data.categoryID
          var categories = this.data.categories
          let indexNum = 0
          for (let i = 0; i < result.Categories.length; i++) {
            categories.push(result.Categories[i])
            if (cateforyId == result.Categories[i].Id) {
              indexNum = i + 1
            }
          }
          this.setData({
            categories: categories,
            indexNum: indexNum,
          })
          this.tabChange()
        }
      },
    })
  },
  getRecommend: function () {
    this.setData({
      recommendDisplay: 'none',
      resUrl: '',
    })
    let self = this
    let categoryID = this.data.categoryID
    if (categoryID == null || categoryID == 0)
      return
    var postData = {
      RefID: categoryID,
      MallID: getApp().globalData.mallId,
      ModuleID: 3,
      SubModuleID: 31,
      photoHeight: 460,
      photoWidth: 750,
    }
    common.invokeAPI(`${api.ApiRootUrl_Content}Recommend/GetRecommend`, postData, {
      successCallback: function (res) {
        console.log(`successCallback = ${JSON.stringify(res)}`)
        if (res.d != null && res.d.Photo != null) {
          let currentCategoryImage = common.formatImgUrl(res.d.Photo, 750, 160, 4, 100, '_raw')
          self.setData({
            currentCategoryImage: currentCategoryImage,
            currentCategoryImageName: res.d.Title,
            recommendDisplay: 'display',
            wechatAdID: res.d.WechatAdID,
            WechatAdType: res.d.WechatAdType,
          })
          if (res.d.ResUrl != null) {
            self.setData({
              resUrl: res.d.ResUrl,
            })
          }
        }
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },
  // 处理定时器
  handleInterval: function () {
    if (this.data.list == null || this.data.list.length == 0) {
      return
    }
    if (this.data.intervalStarted) {
      return
    }
    this.setData({
      intervalStarted: true,
    })
    // todo 开启定时器
    this.timeInterval()
  },

  wen: function (leftTime) {
    let s = leftTime % 60
    let m = parseInt(leftTime / 60 % 60)
    let h = parseInt(leftTime / 3600 % 24)

    let ss = s < 10 ? (`0${s}`) : s
    let mm = m < 10 ? (`0${m}`) : m
    let hh = h < 10 ? (`0${h}`) : h

    let time = {
      hour: hh,
      minute: mm,
      second: ss,
    }

    return time
  },

  countDown: function () {
    console.log('countDown')
    let list = this.data.list
    let dateNow = this.data.dateNow
    if (list.length == 0)
      return
    for (var i in list) {
      var tuan = list[i]
      if (dateNow < tuan.start) { // 团购未开始
        var leftTime = parseInt((tuan.start - dateNow) / 1000)
        var day = parseInt(leftTime / 3600 / 24)
        console.log(`day = ${day}`)
        if (day == 0) { // 团购开始倒计时
          tuan.time = this.wen(leftTime)
        }
        tuan.day = day
      } else if (dateNow < tuan.end) { // 团购进行中
        var endTime = parseInt((tuan.end - dateNow) / 1000)
        var endday = parseInt(endTime / 3600 / 24)
        if (endday == 0) { // 团购开始倒计时
          tuan.time = this.wen(endTime)
        }
        tuan.endday = endday
      }
      list[i] = tuan
    }
    dateNow += 1000
    this.setData({
      list: list,
      dateNow: dateNow,
    })
  },

  timeInterval: function () {
    var self = this

    var setTimeInterval = setInterval(function () {
      self.countDown()
    }, 1000)
    self.setData({
      setTimeInterval: setTimeInterval,
    })
  },

  // 导航栏点击事件
  tabChange: function (e) {
    var self = this
    var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.data.indexNum
    let categorie = this.data.categories[navigitionIndex].Id
    this.setData({
      indexNum: navigitionIndex,
      categoryID: categorie,
      lasttuanID: 0,
      _loadTuan: true,
      dataNone: 'none',
      loadmsg: '',
      list: [], // 清空列表
    })
    if (e != undefined) {
      this.getList(true)
    }
    if (navigitionIndex >= 5) {
      this.setData({
        scrollLeft: 200,
      })
    } else {
      this.setData({
        scrollLeft: 0,
      })
    }
  },
  // 选项卡
  checkviolation: function (e) {
    var that = this
    var index = e.currentTarget.dataset.index
    let categorie = this.data.categories[index].Id
    that.setData({
      indexNum: index,
      categoryID: categorie,
      lasttuanID: 0,
      _loadTuan: true,
      dataNone: 'none',
      loadmsg: '',
      list: [], // 清空列表
    })
    this.getList(true)
    if (index >= 5) {
      this.setData({
        scrollLeft: 200,
      })
    } else {
      this.setData({
        scrollLeft: 0,
      })
    }
  },

  // 切换活动状态
  changestate (e) {
    var index = e.currentTarget.dataset.index
    let id = e.currentTarget.dataset.id
    this.setData({
      curstate:index,
      lasttuanID: 0,
      SearchType:id,
      _loadTuan: true,
      dataNone: 'none',
      loadmsg: '',
      list: [], // 清空列表
    })
    this.getList(true)
  },

  /**
   * 生命周期函数--监听页面加载
   */

  onLoad: function (options) {
    let categorie = options.cid
    categorie && this.setData({
      categoryID: categorie,
    })
    this.setData({
      tuanUrl: `${this.domain}a/tuan/${getApp().globalData.mallId}/tuan/index`,
      orderUrl: `${this.domain}a/tuan/${getApp().globalData.mallId}/order/index`,
      quanUrl: `${this.domain}a/coupon/${getApp().globalData.mallId}`,
      jifen: getApp().globalData.jifen,
    })
    this.getShareData()
  },

  loadMore: function () {
    console.log('loadMore')
    this.getList(false)
  },

  // 获取分享数据
  getShareData: function () {
    let self = this
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_Tuan}Tuan/TuanHomeShare`, postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var data = res.d
          if (data.Picture) {
            data.Picture = common.formatImgUrl(data.Picture, 300, 240, 1, 100, '_raw')
          } else {
            data.Picture = ''
          }

          self.setData({
            shareData: data,
          })
        }
      },
      errorCallback: function () {

      },
    })

  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    console.log('onReady')
    this.getList(true)
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function (options) {
    console.log('onShow')
    this.getcategories()
    if (this.data.list != null && this.data.list.length > 0) {
      let timeDiff = this.data.timeDiff
      let dateNow = Date.now() - timeDiff
      console.log('dateNow', dateNow)
      this.setData({
        dateNow: dateNow,
      })
      this.handleInterval()
    }
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    console.log('onHide')
    this.setData({
      intervalStarted: false,
    })
    clearInterval(this.data.setTimeInterval)
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    console.log('onUnload')
    this.setData({
      intervalStarted: false,
    })
    clearInterval(this.data.setTimeInterval)
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  gotoOrder: function () {
    let url = this.data.orderUrl
    common.goRoutePage(url, 'redirectTo')
  },

  /**
  * 用户点击右上角分享
  */
  onShareAppMessage: function () {
    let shareUrl = this.shareUrl
    console.log(shareUrl)
    let title = this.data.shareData.Title
    if (!title || common.isNullOrEmpty(title)) {
      title = '团购'
    }
    return {
      title: title,
      path: shareUrl,
      imageUrl: this.data.shareData.Picture,
    }
  },
  onShareTimeline: function () {
    let title = this.data.shareData.Title
    if (!title || common.isNullOrEmpty(title)) {
      title = '团购'
    }
    return {
      title: title,
    }
  },

}))