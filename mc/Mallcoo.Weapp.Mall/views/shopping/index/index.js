//const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      swiperlist: [],
      indicatorDots: false,
      autoplay: true,
      currentSwiper: 0,
      categoryList: [],
      productCategoryList: [],
      categoryWidth: '',
      categoryLineMove: '',
      tabbarList: [],
      beginShare: false,
      dtoData: {
        isShowShopList: false,
        showShopTitle: '品牌推荐',
        dtolist: [],
        shopCount: 0,
      }, //首页新增模块
      mallTitle: '',
      surTime: {}, //倒计时消息
      intervalStarted: false, //定时器是否开启
      customIntervalStarted: false, //普通秒杀定时器
      setTimeInterval: '',
      setTimeIntervalCustome: '',
      seckillTimeList: [], //时间段
      goodsList: [], //秒杀商品集合
      clickState: 0, //选择了 0,已结束；1，抢购中；2，即将开始；3，预告
      lastX: 0,
      customeLastX: 0,
      mallTitle: '',
      isfixedsearch: false, //固定搜索头
      searchHeight: 0,
      windowScrollHeight: getApp().globalData.windowHeight - 56,
    },
    //搜索
    bindlinkto() {
      var url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/search'
      common.goRoutePage(url)
    },
    getSearchHeight() {
      let that = this
      const query = wx.createSelectorQuery()
      query
        .select('#searchbox')
        .boundingClientRect(function(res) {
          that.setData({
            searchHeight: res.height,
          })
        })
        .exec()
    },
    //监听页面滚动
    pageScroll(e) {
      var topheight = 'top:' + getApp().globalData.statusBarHeight + 'px'
      var barheight = getApp().globalData.statusBarHeight + 44
      if (e.detail >= this.data.searchHeight && !this.data.isfixedsearch) {
        this.setData({
          isfixedsearch: true,
          topheight: topheight,
        })
      } else if (e.detail < this.data.searchHeight && this.data.isfixedsearch) {
        this.setData({
          isfixedsearch: false,
          topheight: '',
        })
      }
    },

    //点击分享操作
    shareThis: function() {
      this.setData({
        beginShare: true,
      })
    },

    closepal: function() {
      this.setData({
        beginShare: false,
      })
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      this.closepal()
      let shareUrl = this.shareUrl

      return {
        title: this.data.mallTitle,
        path: shareUrl,
        imageUrl: this.data.swiperlist[0].sharePhoto,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.mallTitle,
      }
    },

    onLoad: function() {
      //动态读scrollview高度
      var that = this
      that.pullDownComponent = this.selectComponent('#pulldown')
      that.loadfuc()
      wx.getSystemInfo({
        success: function(res) {
          wx.createSelectorQuery()
            .select('#www')
            .boundingClientRect(function(rect) {
              var is_1_height = Number(rect.height) // 节点的宽度
              that.setData({
                height: is_1_height,
              })
            })
            .exec()
        },
      })
      wx.createSelectorQuery()
        .in(that)
        .select('#ori_shopping_bot')
        .boundingClientRect(rect => {
          if (rect?.height) {
            that.setData({
              windowScrollHeight: getApp().globalData.windowHeight - rect.height,
            })
          }
        })
        .exec()
    },
    handleRefresh() {
      this.loadfuc()
    },
    loadfuc() {
      let self = this
      this.getSearchHeight()
      this.getMallCustomName()
      this.getswiperList()
      this.getdtoList()
      this.getCategory()
      this.getdtoList()
      this.getPreGoodsList()
      this.getPinTuanList()
      this.getCustomeSkillList()
      this.setData({
        jifen: getApp().globalData.jifen,
        tabbarList: [
          {
            name: '首页',
            icon: 'icon3-tabbar-1',
            icon_selected: 'icon3-tabbar-11',
            src: self.domain + 'a/shopping/' + getApp().globalData.mallId + '/Home/Index',
          },
          {
            name: '分类',
            icon: 'icon3-tabbar-2',
            icon_selected: 'icon3-tabbar-22',
            src: self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/CategoryList',
          },
          {
            name: '购物车',
            icon: 'icon3-tabbar-3',
            icon_selected: 'icon3-tabbar-33',
            src: self.domain + 'a/shopping/' + getApp().globalData.mallId + '/user/shoppingcart',
          },
          {
            name: '我的订单',
            icon: 'icon3-tabbar-4',
            icon_selected: 'icon3-tabbar-44',
            src: self.domain + 'a/shopping/' + getApp().globalData.mallId + '/order/list',
          },
          {
            name: '个人中心',
            icon: 'icon3-tabbar-5',
            icon_selected: 'icon3-tabbar-55',
            src: self.domain + 'a/user/' + getApp().globalData.mallId + '/center',
          },
        ],
      })
      self.pullDownComponent.loadingStatus(2, false)

      self.getServerTime()
    },
    swiperChange: function(e) {
      this.setData({
        currentSwiper: e.detail.current,
      })
    },
    //点击更多跳转到商户列表页面
    goshoplist: function() {
      var url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/shoplist?parentName=' + this.data.dtoData.showShopTitle
      common.goRoutePage(url)
      // wx.navigateTo({
      //   url: '/views/shopping/product/shoplist/list?parentName=' + this.data.dtoData.showShopTitle,
      // })
    },
    getdtoList: function() {
      let self = this
      var url = api.ApiRootUrl_Shopping + 'shop/getshowshopList?_mid=' + getApp().globalData.mallId + '&ps=8'
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.d != null && res.d.ShowShopConfigModelList != null && res.d.ShowShopConfigModelList.length > 0) {
              var data = res.d
              var urlold = 'i1.mallcoo.cn/'
              for (var i = 0; i < data.ShowShopConfigModelList.length; i++) {
                var dataitem = data.ShowShopConfigModelList[i]
                dataitem.ShopName = common.isNullOrEmpty(dataitem.ShopName) ? '' : dataitem.ShopName
                var gourl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=""' + '&shopID=' + dataitem.ShopID
                if (common.isNullOrEmpty(dataitem.ShopLogo)) {
                  dataitem.ShopLogo = 'https://i1.mallcoo.cn/sp_mall/7dhaba30-8b21-485b-89d9-9cbd27817eba.png'
                } else {
                  var url = dataitem.ShopLogo
                  if (url.indexOf(urlold) != -1) {
                    url = url.substring(url.indexOf(urlold) + urlold.length)
                  }
                  dataitem.ShopLogo = common.formatImgUrl(url, 200, 100, 0, 80, 'jpg', 1)
                }
                if (dataitem.LinkType == 1) {
                  gourl = `${self.domain}a/custom/${getApp().globalData.mallId}/foodorder/index?id=${dataitem.ShopID}`
                }
                dataitem.gourl = gourl
              }
              var title = '品牌推荐'
              if (!common.isNullOrEmpty(res.d.ShowShopTitle)) {
                title = res.d.ShowShopTitle
              }
              self.setData({
                dtoData: {
                  isShowShopList: data.IsShowShopList,
                  showShopTitle: title,
                  dtolist: data.ShowShopConfigModelList,
                  shopCount: res.d.ShowShopCount,
                },
              })
            }
          },
        }
      )
    },
    //滚动屏数据
    getswiperList: function() {
      let self = this
      //var postData = { ftype: 1, _mid: getApp().globalData.mallId};
      var url = api.ApiRootUrl_Shopping + 'Template/GetFocusPhoto?_mid=' + getApp().globalData.mallId + '&ftype=1'
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              var data = res.d.PhotoInfoList
              for (var i in data) {
                data[i].sharePhoto = common.formatImgUrl(data[i].Photo, 300, 240, 1, 80, 'jpg')
                data[i].Photo = common.formatImgUrl(data[i].Photo, 710, 320, 0, 80, 'jpg')
                var url = data[i].Url
                if (data[i].TargetPageType == 1) {
                  //商品列表
                  url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=' + data[i].CategoryID + '&parentName=' + data[i].Name
                } else if (data[i].TargetPageType == 2) {
                  //商品详情
                  url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data[i].ActivityID
                }
                data[i].Url = url
              }
              self.setData({
                swiperlist: data,
              })
            }
          },
        }
      )
    },
    // 首页分类
    getCategory: function() {
      let self = this
      var postData = { _mid: getApp().globalData.mallId }
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'Chosen/GetList?_mid=' + getApp().globalData.mallId,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              var data = res.d.ChosenCategoryList
              let goodsIds = []
              for (var i in data) {
                data[i].Photo = common.formatImgUrl(data[i].Photo, 200, 100, 0, 80, 'jpg')

                if (data[i].IsSupportJumpOtherUrl) {
                  data[i].url = data[i].SysfunctionResUrl
                } else {
                  data[i].url =
                    self.domain +
                    'a/shopping/' +
                    getApp().globalData.mallId +
                    '/product/list?cateID=' +
                    data[i].CustomerCategoryID +
                    '&parentName=' +
                    data[i].Name
                }
              }
              var productlist = res.d.ProductCategoryList
              for (var i in productlist) {
                productlist[i].url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/chosen/List?cid=' + productlist[i].ID //点击更多跳转
                for (var g in productlist[i].ProductChosenList) {
                  goodsIds.push(productlist[i].ProductChosenList[g].ItemID)
                  productlist[i].ProductChosenList[g].ProductId = productlist[i].ProductChosenList[g].ItemID
                  if (productlist[i].DisplayType == 1) {
                    //矩阵展示
                    productlist[i].ProductChosenList[g].Photo = common.formatImgUrl(productlist[i].ProductChosenList[g].Photo, 144 * 2, 145 * 2, 0, 80, 'jpg')
                    if (!common.isNullOrEmpty(productlist[i].Photo_Decorate)) {
                      productlist[i].ProductChosenList[g].Photo_Decorate = common.formatImgUrl(productlist[i].Photo_Decorate, 144 * 2, 145 * 2, 0, 80, 'jpg')
                    }
                  }
                  if (productlist[i].DisplayType == 2) {
                    //平铺展示
                    productlist[i].ProductChosenList[g].Photo = common.formatImgUrl(productlist[i].ProductChosenList[g].Photo, 90 * 2, 90 * 2, 0, 80, 'jpg')
                    if (!common.isNullOrEmpty(productlist[i].Photo_Decorate)) {
                      productlist[i].ProductChosenList[g].Photo_Decorate = common.formatImgUrl(productlist[i].Photo_Decorate, 90 * 2, 90 * 2, 0, 80, 'jpg')
                    }
                  }
                  var gourl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + productlist[i].ProductChosenList[g].ItemID
                  if (!common.isNullOrEmpty(productlist[i].ProductChosenList[g].SysfunctionResUrl)) {
                    gourl = productlist[i].ProductChosenList[g].SysfunctionResUrl
                  }
                  productlist[i].ProductChosenList[g].url = gourl
                  if (common.isNullOrEmpty(productlist[i].ProductChosenList[g].MarketPrice) || productlist[i].ProductChosenList[g].MarketPrice <= 0) {
                    productlist[i].ProductChosenList[g].MarketPrice = 0
                  }
                }
                //	ProductChosenList
              }
              common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: 'home' }, productlist).then(res => {
                self.setData({
                  categoryList: data,
                  productCategoryList: productlist,
                })
                var categoryWidth = self.data.categoryList.length > 8 ? Math.ceil(self.data.categoryList.length / 2) : 4

                self.setData({
                  categoryWidth: categoryWidth,
                })
              })
            }
          },
        }
      )
    },

    //获取商场自定义商城名称
    getMallCustomName: function() {
      let self = this
      //var postData = { id: self.data.id, _mid: getApp().globalData.mallId };
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'Config/GetMallCustomName?_mid=' + getApp().globalData.mallId,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              let title = res.d
              if (common.isNullOrEmpty(title)) {
                self.setData({
                  mallTitle: '到家电商',
                })
              } else {
                self.setData({
                  mallTitle: title,
                })
              }
            } else {
              self.setData({
                mallTitle: '到家电商',
              })
            }
          },
          errorCallback: function(res) {
            self.setData({
              mallTitle: '到家电商',
            })
          },
        }
      )
    },

    getPeriodList: function() {
      let self = this
      let date = common.dateFormat(new Date(), 'yyyy-MM-dd')
      var postData = { activityDate: date }
      common.invokeAPI(api.ApiRootUrl_Shopping + 'seckill/GetPeriodList?mid=' + getApp().globalData.mallId + '&activityDate=' + date, postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            self.getSeckillTimelist(res.d)
          }
        },
        errorCallback: function(res) {},
      })
    },

    getSeckillTimelist: function(list) {
      clearInterval(this.data.setTimeInterval)
      // this.setData({
      //   intervalStarted: false,
      // })
      let seckillTimeList = []
      let today = common.dateFormat(new Date(), 'yyyy-MM-dd')
      let isHaveBuying = false
      let isHaveBeginSoon = false
      let clickState = 0
      for (var i in list) {
        let d = common.getTimePeriod(list[i])
        let data = {}
        data.stateClass = 'time'
        data.startTime = today + ' ' + d.start
        data.endTime = today + ' ' + d.end
        data.showTime = common.dateFormat(data.startTime, 'HH:mm')
        data.period = d.period
        let startT = +new Date(common.dateFormat(data.startTime, 'yyyy/MM/dd HH:mm:ss'))
        let endT = +new Date(common.dateFormat(data.endTime, 'yyyy/MM/dd HH:mm:ss'))
        let now = +new Date()
        if (now >= startT && now <= endT) {
          data.itemCur = 'cur'
          clickState = 1
          data.state = '抢购中'
          isHaveBuying = true
        } else {
          data.itemCur = ''
          if (now > endT) {
            data.state = '已结束'
          }
          if (now < startT) {
            data.state = '即将开始'
            isHaveBeginSoon = true
          }
        }
        seckillTimeList.push(data)
      }
      if (!isHaveBuying) {
        for (var i in seckillTimeList) {
          if (seckillTimeList[i].state == '即将开始') {
            seckillTimeList[i].itemCur = 'cur'
            clickState = 2
            break
          }
        }
      }
      let isHavePre = this.data.isHavePre
      if (isHavePre) {
        let data = {
          itemCur: '',
          stateClass: 'iconfont iconmiaosha',
          startTime: common.getDay(1, '-'),
          endTime: common.getDay(300, '-'),
          state: '秒杀预告',
        }
        if (!isHaveBeginSoon && !isHaveBuying) {
          data.itemCur = 'cur'
          clickState = 3
        }
        seckillTimeList.push(data)
      } else {
        if (!isHaveBeginSoon && !isHaveBuying) {
          //没有抢购中、即将开始、秒杀预告时默认选中最后一个已结束
          for (var i in seckillTimeList) {
            if (i == seckillTimeList.length - 1) {
              seckillTimeList[i].itemCur = 'cur'
              clickState = 0
            }
          }
        }
      }
      this.setData({
        seckillTimeList: seckillTimeList,
        clickState: clickState,
      })
      //console.log(JSON.stringify(seckillTimeList))
      for (var i in seckillTimeList) {
        if (seckillTimeList[i].itemCur == 'cur') {
          this.getAllPeriodList(seckillTimeList[i])
          this.data.lastX = i
          console.log('this.data.lastX', this.data.lastX)
          if (i >= 3) {
            this.setData({
              scrollLeft: 72 * (i - 1),
            })
          }
          break
        }
      }
      if (clickState == 1 || clickState == 2) {
        this.setData({
          intervalStarted: false,
        })
        this.handleInterval()
      }
    },
    scrollTopEvent(e) {
      let self = this

      let { scrollLeft } = e.detail
      console.log('scrollLeft', scrollLeft, self.data.customeScrollWidth)
      if (scrollLeft > self.data.customeScrollWidth * 2) {
        // if (scrollLeft >= self.data.customeScrollWidth * 3 && self.data.showCustomeMoreBtn) {
        //   self.checkMore({ currentTarget: { dataset: { type: 2 } } })
        // }
        self.setData({
          showCustomeMoreBtn: self.data.customSkillItemList.length > 6 ? true : false,
        })
      } else {
        self.setData({
          showCustomeMoreBtn: false,
        })
      }
    },
    customcheckviolation(e) {
      let self = this
      clearInterval(this.data.setTimeIntervalCustome)
      let seckillTimeList = this.data.customSkillItemList
      let index = e.currentTarget.dataset.index
      if (index == 6) return
      seckillTimeList.forEach((item, idx) => {
        if (index == idx) {
          item.itemCur = 'cur'
        } else {
          item.itemCur = ''
        }
      })
      let LastX = this.data.customeLastX
      var scrollLeft = 0
      var needScroll = false
      //点击时在最后一排时 index>leng - 2 ，不用滑动
      if (seckillTimeList.length > 3) {
        if ((index >= 2) & (LastX < index)) {
          scrollLeft = (index - 1) * 144
          console.log('向左滑动')
        } else {
          scrollLeft = (index - 1) * 80
          console.log('向右滑动')
        }
        needScroll = true
      }

      if (needScroll) {
        this.setData({
          customeScrollLeft: scrollLeft,
        })
      }
      this.setData({
        customSkillItemList: seckillTimeList,
        customeLastX: index,
      })

      self.getSkillItem()
    },
    checkviolation: function(e) {
      // this.setData({
      //   intervalStarted: false,
      // })
      let clickState = this.data.clickState
      let period = 0
      clearInterval(this.data.setTimeInterval)
      let seckillTimeList = this.data.seckillTimeList
      let index = e.currentTarget.dataset.index
      for (var i in seckillTimeList) {
        seckillTimeList[i].itemCur = ''
        if (index == i) {
          seckillTimeList[i].itemCur = 'cur'
          period = seckillTimeList[i].period
          if (seckillTimeList[i].state == '已结束') {
            clickState = 0
          } else if (seckillTimeList[i].state == '抢购中') {
            clickState = 1
          } else if (seckillTimeList[i].state == '即将开始') {
            clickState = 2
          } else if (seckillTimeList[i].state == '秒杀预告') {
            clickState = 3
          }
        }
      }
      let lastX = this.data.lastX
      var scrollLeft = 0
      var needScroll = false
      //点击时在最后一排时 index>leng - 2 ，不用滑动
      if (seckillTimeList.length > 3) {
        if ((index >= 2) & (LastX < index)) {
          scrollLeft = (index - 1) * 144
          console.log('向左滑动')
        } else {
          scrollLeft = (index - 1) * 72
          console.log('向右滑动')
        }
        needScroll = true
      }

      if (needScroll) {
        this.setData({
          seckillTimeList: seckillTimeList,
          clickState: clickState,
          period: period,
          scrollLeft: scrollLeft,
        })
      } else {
        this.setData({
          seckillTimeList: seckillTimeList,
          clickState: clickState,
          period: period,
        })
      }
      this.getAllPeriodList(seckillTimeList[index])
      if (clickState == 1 || clickState == 2) {
        this.setData({
          intervalStarted: false,
        })
        this.handleInterval()
      }
    },

    //处理定时器
    handleInterval: function() {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
        skillCountDownEnd: false,
      })
      //todo 开启定时器
      this.timeInterval()
    },
    customeHandleInterval: function() {
      if (this.data.customIntervalStarted) {
        return
      }
      this.setData({
        customIntervalStarted: true,
        customeSkillCountDownEnd: false,
      })
      //todo 开启定时器
      this.customeTimeInterval()
    },
    customeTimeInterval: function() {
      var self = this
      let customeSkillTime = self.data.customeSkillData.ActivityTime
      if (!common.isNullOrEmpty(customeSkillTime)) {
        clearInterval(self.data.setTimeIntervalCustome)
        var setTimeIntervalCustome = setInterval(function() {
          self.countdown1(customeSkillTime)
        }, 1000)
        self.setData({
          setTimeIntervalCustome: setTimeIntervalCustome,
        })
      }
    },
    timeInterval: function() {
      var self = this
      let skillTime = ''
      //let customeSkillTime = self.data.customeSkillData.ActivityTime;
      let seckillTimeList = this.data.seckillTimeList
      for (var i in seckillTimeList) {
        if (seckillTimeList[i].itemCur == 'cur') {
          if (this.data.clickState == 1) {
            skillTime = seckillTimeList[i].endTime
          } else {
            skillTime = seckillTimeList[i].startTime
          }
        }
      }
      if (!common.isNullOrEmpty(skillTime)) {
        clearInterval(self.data.setTimeInterval)
        var setTimeInterval = setInterval(function() {
          self.countdown(skillTime)
        }, 1000)
        self.setData({
          setTimeInterval: setTimeInterval,
        })
      }
    },

    //倒计时处理
    countdown: function(time) {
      //obj:dom对象 end:过期时间
      let self = this
      var end = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
      //var customeEnd = +new Date(common.dateFormat(customTime, 'yyyy/MM/dd HH:mm:ss'))
      var now = self.data.dateNowSkill
      if (now < end) {
        var leftTime = parseInt(end - now)
        var ms = Math.floor((leftTime % 1000) / 100)
        var s = Math.floor((leftTime / 1000) % 60)
        var m = Math.floor((leftTime / 1000 / 60) % 60)
        var h = Math.floor((leftTime / 1000 / 60 / 60) % 24)
        var d = Math.floor(leftTime / 1000 / 60 / 60 / 24)
        if (h < 10) {
          h = '0' + h
        }
        if (s < 10) {
          s = '0' + s
        }
        if (m < 10) {
          m = '0' + m
        }
        now += 1000
        self.setData({
          dateNowSkill: now,
        })
        self.setData({
          surTime: {
            hour: h,
            min: m,
            sec: s,
            days: d,
          },
        })
      } else {
        clearInterval(self.data.setTimeInterval)
        self.setData({
          surTime: {
            hour: '00',
            min: '00',
            sec: '00',
            days: 0,
          },
          skillCountDownEnd: true,
        })
        this.getPreGoodsList()

        if (self.data.skillCountDownEnd) {
          self.setData({
            intervalStarted: false,
          })
        }
      }
    },
    //倒计时处理
    countdown1: function(time) {
      //obj:dom对象 end:过期时间
      let self = this
      var end = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
      //var customeEnd = +new Date(common.dateFormat(customTime, 'yyyy/MM/dd HH:mm:ss'))
      var now = self.data.dateNowCustomeSkill
      if (now < end) {
        var leftTime = parseInt(end - now)
        var ms = Math.floor((leftTime % 1000) / 100)
        var s = Math.floor((leftTime / 1000) % 60)
        var m = Math.floor((leftTime / 1000 / 60) % 60)
        var h = Math.floor((leftTime / 1000 / 60 / 60) % 24)
        var d = Math.floor(leftTime / 1000 / 60 / 60 / 24)
        if (h < 10) {
          h = '0' + h
        }
        if (s < 10) {
          s = '0' + s
        }
        if (m < 10) {
          m = '0' + m
        }
        now += 1000
        self.setData({
          dateNowCustomeSkill: now,
        })
        self.setData({
          customesurTime: {
            hour: h,
            min: m,
            sec: s,
            days: d,
          },
        })
      } else {
        clearInterval(self.data.setTimeIntervalCustome)
        self.setData({
          customesurTime: {
            hour: '00',
            min: '00',
            sec: '00',
            days: 0,
          },
          customeSkillCountDownEnd: true,
        })
        this.getSkillItem()

        if (self.data.customeSkillCountDownEnd) {
          self.setData({
            customIntervalStarted: false,
          })
        }
      }
    },

    //获取服务器时间
    getServerTime: function() {
      let self = this
      let url = api.ApiRootUrl_Shopping + 'seckill/getservertime'
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.d != null) {
              let time = res.d
              let dateNow = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
              let timeDiff = Date.now() - dateNow
              //console.log(JSON.stringify(result));
              self.setData({
                timeDiff: timeDiff,
                dateNowSkill: dateNow,
                dateNowCustomeSkill: dateNow,
                dateNow: dateNow,
              })
              //self.handleInterval()
            }
          },
          errorCallback: function(res) {},
        }
      )
    },
    //获取拼团列表
    getPinTuanList: function() {
      let self = this
      let url = api.ApiRootUrl_Shopping + '/Group/Index?_mid=' + getApp().globalData.mallId + '&maxSize=6'
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            let data = res.d
            if (data != null) {
              if (data.GroupItems != null && data.GroupItems.length > 0) {
                var urlold = 'i1.mallcoo.cn/'
                data.Title = common.isNullOrEmpty(data.Title) ? '超值拼团' : data.Title
                data.SubTitle = common.isNullOrEmpty(data.SubTitle) ? '省钱省时限时拼' : data.SubTitle
                for (let i in data.GroupItems) {
                  let item = data.GroupItems[i]
                  var goUrl =
                    self.domain +
                    'a/shopping/' +
                    getApp().globalData.mallId +
                    '/product/detail?id=' +
                    item.ProductID +
                    '&GAID=' +
                    item.GAID +
                    '&propertyValueIds=' +
                    item.PropertyValueIds
                  var url = item.PhotoDefault
                  if (url.indexOf(urlold) != -1) {
                    url = url.substring(url.indexOf(urlold) + urlold.length)
                  }
                  item.goUrl = goUrl
                  item.PhotoDefault = common.formatImgUrl(url, 218, 218, 0, 80, 'jpg', 1)
                  item.JoinCountStr = item.JoinCount
                  if (item.JoinCount > 9999 && item.JoinCount < 100000) {
                    item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
                  } else if (item.JoinCount > 99999 && item.JoinCount < 1000000) {
                    item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
                  } else if (item.JoinCount > 999999 && item.JoinCount < 10000000) {
                    item.JoinCountStr = parseInt(item.JoinCount / 10000) + 'W+'
                  }
                }

                self.setData({
                  pinTuanData: data,
                })
              }
            }
          },
          errorCallback: function(res) {},
        }
      )
    },
    getCustomeSkillList() {
      let self = this
      let url = `${api.ApiRootUrl_Shopping}Seckill/GetIndex?mid=${getApp().globalData.mallId}&ps=7`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (!!res && !!res.d && res.d.IsDisplayIndex && !!res.d.Activities && res.d.Activities.length > 0) {
              let acArr = res.d.Activities
              acArr.forEach((item, index) => {
                if (index == 0) {
                  item.itemCur = 'cur'
                } else {
                  item.itemCur = ''
                }
              })
              if (acArr.length > 6) {
                acArr.splice(6, 1, { Name: '查看更多' })
              }

              self.setData({
                customSkillItemList: acArr,
              })

              self.getSkillItem()
            }
          },
        }
      )
    },
    getSkillItem() {
      let self = this
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      let sekillId = self.data.customSkillItemList.find(items => items.itemCur == 'cur').Id
      let url = `${api.ApiRootUrl_Shopping}Seckill/GetActiviy?mid=${getApp().globalData.mallId}&seckillId=${sekillId}&pi=1&ps=3`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            wx.hideLoading()
            if (!!res && !!res.d && !!res.d.Products && res.d.Products.length > 0) {
              let result = res.d
              let product = res.d.Products
              product.forEach(item => {
                var urlold = 'i1.mallcoo.cn/'
                var url = item.PhotoDefault
                if (url && url.indexOf(urlold) != -1) {
                  url = url.substring(url.indexOf(urlold) + urlold.length)
                }
                item.PhotoDefault = common.formatImgUrl(url, 180, 180, 4, 80, 'jpg')
                var goUrl =
                  self.domain +
                  'a/shopping/' +
                  getApp().globalData.mallId +
                  '/product/detail?id=' +
                  item.ProductID +
                  '&seckillID=' +
                  item.SeckillID +
                  '&propertyValueIds=' +
                  item.PropertyValueIds
                item.goUrl = goUrl
              })
              self.setData({
                customeSkillData: res.d,
                customeSkillGoodsList: product,
              })
              if (res.d.TimeType != 4) {
                self.setData({
                  customIntervalStarted: false,
                })
                self.customeHandleInterval() //  handleInterval()
              }
            }
            wx.createSelectorQuery()
              .in(self)
              .select('#itemScroll')
              .boundingClientRect(rect => {
                if (!common.isNullOrEmpty(rect)) {
                  self.setData({
                    customeScrollWidth: rect.width,
                  })
                }
              })
              .exec()
          },
        }
      )
    },
    //获取是否有预告
    getPreGoodsList: function() {
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      let self = this

      let url =
        api.ApiRootUrl_Shopping +
        'seckill/index?mid=' +
        getApp().globalData.mallId +
        '&beginDate=' +
        common.dateFormat(common.getDay(1, '-'), 'yyyy-MM-dd') +
        '&endDate=' +
        common.dateFormat(common.getDay(300, '-'), 'yyyy-MM-dd')

      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            let isSeckillDisplay = true
            if (res != null && res.d2 != null) {
              isSeckillDisplay = res.d2.IsDisplayIndex
              self.setData({
                isSeckillDisplay: isSeckillDisplay,
              })
            }
            if (res != null && res.d != null) {
              let isHavePre = true
              if (res.d.length == 0) {
                isHavePre = false
              }
              self.setData({
                isHavePre: isHavePre,
              })
              if (isSeckillDisplay) {
                self.getPeriodList()
              }
            }
            wx.hideLoading()
          },
          errorCallback: function(res) {
            wx.hideLoading()
          },
        }
      )
    },

    getAllPeriodList: function(data) {
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      let self = this
      console.log(data.endTime)
      console.log(common.dateFormat(data.startTime, 'yyyy-MM-dd'))
      console.log(common.dateFormat(data.endTime, 'yyyy-MM-dd'))
      let url =
        api.ApiRootUrl_Shopping +
        'seckill/index?mid=' +
        getApp().globalData.mallId +
        '&beginDate=' +
        common.dateFormat(data.startTime, 'yyyy-MM-dd') +
        '&endDate=' +
        common.dateFormat(data.endTime, 'yyyy-MM-dd')
      var postData = {
        mid: getApp().globalData.mallId,
        beginDate: common.dateFormat(data.startTime, 'yyyy-MM-dd'),
        endDate: common.dateFormat(data.endTime, 'yyyy-MM-dd'),
      }
      if (this.data.clickState != 3) {
        postData.period = data.period
        url = url + '&period=' + data.period
        this.setData({
          period: data.period,
        })
      }
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            let goodsList = []
            for (var i in res.d) {
              var urlold = 'i1.mallcoo.cn/'
              var url = res.d[i].PhotoDefault
              if (url && url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }
              res.d[i].PhotoDefault = common.formatImgUrl(url, 180, 180, 4, 80, 'jpg')
              var goUrl =
                self.domain +
                'a/shopping/' +
                getApp().globalData.mallId +
                '/product/detail?id=' +
                res.d[i].ProductID +
                '&seckillID=' +
                res.d[i].SeckillID +
                '&propertyValueIds=' +
                res.d[i].PropertyValueIds
              res.d[i].goUrl = goUrl
              goodsList.push(res.d[i])
            }
            self.setData({
              goodsList: goodsList,
            })
          }
          if (res != null && res.d2 != null) {
            let isSeckillDisplay = res.d2.IsDisplayIndex
            self.setData({
              isSeckillDisplay: isSeckillDisplay,
            })
          }
          wx.hideLoading()
        },
        errorCallback: function(res) {
          wx.hideLoading()
        },
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      if (
        (this.data.seckillTimeList != null && this.data.seckillTimeList.length > 0) ||
        (!!this.data.customeSkillGoodsList && this.data.customeSkillGoodsList.length > 0)
      ) {
        if (this.data.clickState == 1 || this.data.clickState == 2 || this.data.customeSkillData.TimeType != 4) {
          let timeDiff = this.data.timeDiff
          let dateNow = Date.now() - timeDiff
          this.setData({
            dateNow: dateNow,
            dateNowSkill: dateNow,
            dateNowCustomeSkill: dateNow,
            intervalStarted: false,
            customIntervalStarted: false,
          })
          this.handleInterval()
          this.customeHandleInterval()
        }
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.setData({
        intervalStarted: false,
        customIntervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
      clearInterval(this.data.setTimeIntervalCustome)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        intervalStarted: false,
        customIntervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
      clearInterval(this.data.setTimeIntervalCustome)
    },

    checkMore: function(e) {
      let self = this
      let type = e.currentTarget.dataset.type
      let skillTypeCount = [] //
      if (self.data.isSeckillDisplay && self.data.goodsList.length > 0) {
        skillTypeCount.push({
          tit: '限时秒杀',
          type: 1,
          selected: type == 1 ? true : false,
        })
      }
      if (self.data.customeSkillGoodsList) {
        skillTypeCount.push({
          tit: '普通秒杀',
          type: 2,
          selected: type == 2 ? true : false,
        })
      }

      let url =
        this.domain +
        'a/shopping/' +
        getApp().globalData.mallId +
        '/seckill/aggregation?clickState=' +
        this.data.clickState +
        '&period=' +
        this.data.period +
        '&skillType=' +
        type +
        '&skillTypeArray=' +
        JSON.stringify(skillTypeCount)
      if (type == 3) {
        let id = self.data.customSkillItemList.find(item => item.itemCur == 'cur').Id
        url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/seckill/activity?id=' + id + '&skillType=2'
      }
      common.goRoutePage(url)
      // wx.navigateTo({
      //   url: '../strike/grouplist/index?clickState=' + self.data.clickState + "&period=" + self.data.period,
      // })
    },
    getMorePinTuan: function() {
      let url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/pintuan/aggregation?title=' + this.data.pinTuanData.Title
      common.goRoutePage(url)
    },

    eventhandle: function(e) {
      var b = e.detail.scrollLeft / (e.detail.scrollWidth - wx.getSystemInfoSync().windowWidth)
      var categoryLineMove = b * 32
      this.setData({
        categoryLineMove: categoryLineMove,
      })
    },
    // 跳转
    redirectTo: function(e) {
      let url = e.currentTarget.dataset.url
      //一级页redirectTo
      if (url == this.data.tabbarList[1].src) {
        common.goRoutePage(url, 'redirectTo')
      } else {
        common.goRoutePage(url)
      }
    },
  })
)
