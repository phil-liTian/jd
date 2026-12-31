const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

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
      setTimeInterval: '',
      seckillTimeList: [], //时间段
      goodsList: [], //秒杀商品集合
      clickState: 0, //选择了 0,已结束；1，抢购中；2，即将开始；3，预告
      lastX: 0,
      mallTitle: "",
      isfixedsearch: false,//固定搜索头
      searchHeight: 0,
      cusTabbarList:[],//定制底部
      customCategory:[]//全部按钮
    },
    //搜索
    bindlinkto() {
      var url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/search';
      common.goRoutePage(url);
    },
    getSearchHeight() {
      let that = this;
      const query = wx.createSelectorQuery();
      query.select('#searchbox').boundingClientRect(function (res) {
        that.setData({
          searchHeight: res.height
        })
      }).exec();
    },
    //监听页面滚动
    onPageScroll(e) {
      var topheight = "top:" + getApp().globalData.statusBarHeight + "px";
      var barheight = getApp().globalData.statusBarHeight + 44;
      if (e.scrollTop >= this.data.searchHeight && !this.data.isfixedsearch) {
        this.setData({
          isfixedsearch: true,
          topheight: topheight,
        })
      } else if (e.scrollTop < this.data.searchHeight && this.data.isfixedsearch) {
        this.setData({
          isfixedsearch: false,
          topheight: '',
        })
      }
    },

    //点击分享操作
    shareThis: function () {
      this.setData({
        beginShare: true,
      })
    },

    closepal: function () {
      this.setData({
        beginShare: false,
      })
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      this.closepal()
      let shareUrl = this.shareUrl

      return {
        title: this.data.mallTitle,
        path: shareUrl,
        imageUrl: this.data.swiperlist[0].Photo,
      }
    },

    onLoad: function () {
      let self = this
      this.getSearchHeight()
      this.getMallCustomName()
      this.getswiperList()
      this.getdtoList()
      //this.getCategory()
      this.getdtoList()
      this.getPreGoodsList()
      this.setData({
        jifen: getApp().globalData.jifen,
      })
      //获取全部图标
      this.getCustomIcon("XTD_ShopCategory",function(CustomIconList){
        var customCategory=[]
        CustomIconList.forEach((item,index) => {
          customCategory.push({
             url:item.Url,
             Photo:item.Icon,
             Name:item.Name,
          })
        });
        self.setData({
          customCategory:customCategory
         })
        self.getCategory()
      },function(){
        self.getCategory()
      });
      //获取底部按钮图标
      this.getCustomIcon("XTD_ShopBottomTab",function(customIconList){
        if(customIconList&&customIconList.length>0){
          var rule='((mallcoo.cn\\/a\\/shopping\\/\\d*$)|(mallcoo.cn\\/a\\/shopping\\/\\d*\\/home))'
          customIconList.forEach((item,index) => {
              let catchRule = item.Url && new RegExp(rule, "i").exec(item.Url)
              item.isSelect=false
              if(catchRule){
                item.isSelect=true
              }
            });
          self.setData({
             cusTabbarList:customIconList
          })
        }else{
          self.setData({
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
        }
      },function(){
        self.setData({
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
      })
      //动态读scrollview高度
      var that = this
      wx.getSystemInfo({
        success: function (res) {
          wx.createSelectorQuery().select('#www').boundingClientRect(function (rect) {
            var is_1_height = Number(rect.height) // 节点的宽度
            that.setData({
              height: is_1_height,
            })
          }).exec()
        },
      })
    },
    swiperChange: function (e) {
      this.setData({
        currentSwiper: e.detail.current,
      })
    },
    //点击更多跳转到商户列表页面
    goshoplist: function () {
      var url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/shoplist?parentName=' + this.data.dtoData.showShopTitle
      common.goRoutePage(url)
      // wx.navigateTo({
      //   url: '/views/shopping/product/shoplist/list?parentName=' + this.data.dtoData.showShopTitle,
      // })
    },
    getdtoList: function () {
      let self = this
      var url = self.domain + 'api/shopping/shop/getshowshopList?_mid=' + getApp().globalData.mallId + '&ps=8'
      common.invokeAPI(url, {}, {
        successCallback: function (res) {
          if (res != null && res.d != null && res.d.ShowShopConfigModelList != null && res.d.ShowShopConfigModelList.length > 0) {
            var data = res.d
            var urlold = 'i1.mallcoo.cn/'
            for (var i = 0; i < data.ShowShopConfigModelList.length; i++) {
              var dataitem = data.ShowShopConfigModelList[i]
              dataitem.ShopName = common.isNullOrEmpty(dataitem.ShopName) ? '' : dataitem.ShopName
              var gourl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=""' + '&shopID=' + dataitem.ShopID
              if (common.isNullOrEmpty(dataitem.ShopLogo)) {
                dataitem.ShopLogo = 'https://i1.mallcoo.cn/sp_mall/6ai5i8fb-46a9-40e1-a98d-dd551299ef86.png'
              } else {
                var url = dataitem.ShopLogo
                if (url.indexOf(urlold) != -1) {
                  url = url.substring(url.indexOf(urlold) + urlold.length)
                }
                dataitem.ShopLogo = common.formatImgUrl(url, 200, 100, 0, 100, 'jpg', 1)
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
    getswiperList: function () {
      let self = this
      //var postData = { ftype: 1, _mid: getApp().globalData.mallId};
      var url = self.domain + 'api/shopping/Template/GetFocusPhoto?_mid=' + getApp().globalData.mallId + '&ftype=1'
      common.invokeAPI(url, {}, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var data = res.d.PhotoInfoList
            for (var i in data) {
              data[i].Photo = common.formatImgUrl(data[i].Photo, 710, 320, 0, 100)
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
    getCategory: function () {
      let self = this
      var postData = { _mid: getApp().globalData.mallId }
      common.invokeAPI(self.domain + 'api/shopping/Chosen/GetList?_mid=' + getApp().globalData.mallId, {}, {
        successCallback: function (res) {
          var allIcon=self.data.customCategory
          if (res != null && res.d != null) {
            var data = res.d.ChosenCategoryList
            for (var i in data) {
              data[i].Photo = common.formatImgUrl(data[i].Photo, 200, 100, 0, 100)

              if (data[i].IsSupportJumpOtherUrl) {
                data[i].url = data[i].SysfunctionResUrl
              } else {
                data[i].url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=' + data[i].CustomerCategoryID
                  + '&parentName=' + data[i].Name
              }
              if(data[i].CustomerCategoryID==-1&&allIcon&&allIcon.length>0){
                data.splice(i, 1);
                break;
              }
            }
            var productlist = res.d.ProductCategoryList
            for (var i in productlist) {
              productlist[i].url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/chosen/List?cid=' + productlist[i].ID //点击更多跳转
              for (var g in productlist[i].ProductChosenList) {
                if (productlist[i].DisplayType == 1) {
                  //矩阵展示
                  productlist[i].ProductChosenList[g].Photo = common.formatImgUrl(
                    productlist[i].ProductChosenList[g].Photo, 144 * 2, 145 * 2, 0, 100
                  )
                  if (!common.isNullOrEmpty(productlist[i].Photo_Decorate)) {
                    productlist[i].ProductChosenList[g].Photo_Decorate = common.formatImgUrl(
                      productlist[i].Photo_Decorate, 144 * 2, 145 * 2, 0, 100, '_raw'
                    )
                  }
                }
                if (productlist[i].DisplayType == 2) {
                  //平铺展示
                  productlist[i].ProductChosenList[g].Photo = common.formatImgUrl(productlist[i].ProductChosenList[g].Photo, 90 * 2, 90 * 2, 0, 100)
                  if (!common.isNullOrEmpty(productlist[i].Photo_Decorate)) {
                    productlist[i].ProductChosenList[g].Photo_Decorate = common.formatImgUrl(productlist[i].Photo_Decorate, 90 * 2, 90 * 2, 0, 100, '_raw')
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
            data.push(...allIcon)
            self.setData({
              categoryList: data,
              productCategoryList: productlist,
            })
            var categoryWidth = self.data.categoryList.length > 8 ? Math.ceil(self.data.categoryList.length / 2) : 4

            self.setData({
              categoryWidth: categoryWidth,
            })
          }
        },
      }
      )
    },

    //获取商场自定义商城名称
    getMallCustomName: function () {
      let self = this
      //var postData = { id: self.data.id, _mid: getApp().globalData.mallId };
      common.invokeAPI(self.domain + 'api/shopping/Config/GetMallCustomName?_mid=' + getApp().globalData.mallId, {}, {
        successCallback: function (res) {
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
        errorCallback: function (res) {
          self.setData({
            mallTitle: '到家电商',
          })
        },
      }
      )
    },

    getPeriodList: function () {
      let self = this
      let date = common.dateFormat(new Date(), 'yyyy-MM-dd')
      var postData = { activityDate: date }
      common.invokeAPI(self.domain + 'api/shopping/seckill/GetPeriodList?mid=' + getApp().globalData.mallId + '&activityDate=' + date, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            self.getSeckillTimelist(res.d)
          }
        },
        errorCallback: function (res) { },
      }
      )
    },

    getSeckillTimelist: function (list) {
      clearInterval(this.data.setTimeInterval)
      this.setData({
        intervalStarted: false,
      })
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
          console.log('this.data.lastX', this.data.lastX);
          if (i >= 3) {
            this.setData({
              scrollLeft: 72 * (i - 1),
            })
          }
          break
        }
      }
      if (clickState == 1 || clickState == 2) {
        this.getServerTime()
      }
    },

    checkviolation: function (e) {
      this.setData({
        intervalStarted: false,
      })
      let clickState = this.data.clickState
      let period = 0;
      clearInterval(this.data.setTimeInterval)
      let seckillTimeList = this.data.seckillTimeList
      let index = e.currentTarget.dataset.index
      for (var i in seckillTimeList) {
        seckillTimeList[i].itemCur = ''
        if (index == i) {
          seckillTimeList[i].itemCur = 'cur'
          period = seckillTimeList[i].period;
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
      if (!(index >= seckillTimeList.length - 2)) {
        if (lastX > index) {
          scrollLeft = (index - 2) * 72
          console.log("向左滑动")
        } else {
          scrollLeft = (index + 2) * 72
          console.log("向右滑动")
        }
        needScroll = true
      }

      if (needScroll) {
        this.setData({
          seckillTimeList: seckillTimeList,
          clickState: clickState,
          period: period,
          scrollLeft: scrollLeft
        })
      } else {
        this.setData({
          seckillTimeList: seckillTimeList,
          clickState: clickState,
          period: period
        })
      }


      this.getAllPeriodList(seckillTimeList[index])
      if (clickState == 1 || clickState == 2) {
        this.getServerTime()
      }
    },

    //处理定时器
    handleInterval: function () {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      //todo 开启定时器
      this.timeInterval()
    },
    timeInterval: function () {
      var self = this
      let time = ''
      let seckillTimeList = this.data.seckillTimeList
      for (var i in seckillTimeList) {
        if (seckillTimeList[i].itemCur == 'cur') {
          if (this.data.clickState == 1) {
            time = seckillTimeList[i].endTime
          } else {
            time = seckillTimeList[i].startTime
          }
        }
      }
      //self.countdown(time)
      //let serverTime = this.data.serverTime;
      var setTimeInterval = setInterval(function () {
        self.countdown(time)
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },

    //倒计时处理
    countdown: function (time) {
      //obj:dom对象 end:过期时间

      let self = this
      var end = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
      //var now = +new Date()
      var now = self.data.serverTime;

      if (now < end) {
        var leftTime = parseInt((end - now) / 1000)
        var s = leftTime % 60 //秒
        var m = parseInt((leftTime / 60) % 60) //分
        var h = parseInt(leftTime / 3600) //小时
        if (h < 10) {
          h = '0' + h
        }
        if (s < 10) {
          s = '0' + s
        }
        if (m < 10) {
          m = '0' + m
        }
        now += 1000;
        self.setData({
          surTime: {
            hour: h,
            min: m,
            sec: s,
          },
          serverTime: now
        })
      } else {
        clearInterval(self.data.setTimeInterval)
        this.setData({
          intervalStarted: false,
          surTime: {
            hour: '00',
            min: '00',
            sec: '00',
          },
        })
        this.getPreGoodsList()
      }
    },
    //获取服务器时间
    getServerTime: function () {
      let self = this
      let url = self.domain + 'api/shopping/seckill/getservertime';
      common.invokeAPI(url, {}, {
        successCallback: function (res) {
          if (res.d != null) {
            let time = res.d
            let serverTime = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
            self.setData({
              serverTime: serverTime
            })
            self.handleInterval()
          }

        },
        errorCallback: function (res) {

        },
      }
      )
    },

    //获取是否有预告
    getPreGoodsList: function () {
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      let self = this
      let url = self.domain + 'api/shopping/seckill/index?mid=' + getApp().globalData.mallId + '&beginDate=' +
        common.dateFormat(common.getDay(1, '-'), 'yyyy-MM-dd') + '&endDate=' + common.dateFormat(common.getDay(300, '-'), 'yyyy-MM-dd')
      common.invokeAPI(url, {}, {
        successCallback: function (res) {
          let isSeckillDisplay = true;
          if (res != null && res.d2 != null) {
            isSeckillDisplay = res.d2.IsDisplayIndex;
            self.setData({
              isSeckillDisplay: isSeckillDisplay
            })
          }
          if (res != null && res.d != null) {
            let isHavePre = true
            if (res.d.length == 0) {
              isHavePre = false
            }
            self.setData({
              isHavePre: isHavePre
            })
            if (isSeckillDisplay) {
              self.getPeriodList()
            }
          }
          wx.hideLoading()
        },
        errorCallback: function (res) {
          wx.hideLoading()
        },
      }
      )
    },

    getAllPeriodList: function (data) {
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      let self = this
      console.log(data.endTime)
      console.log(common.dateFormat(data.startTime, 'yyyy-MM-dd'))
      console.log(common.dateFormat(data.endTime, 'yyyy-MM-dd'))
      let url = self.domain + 'api/shopping/seckill/index?mid=' + getApp().globalData.mallId + '&beginDate=' +
        common.dateFormat(data.startTime, 'yyyy-MM-dd') + '&endDate=' + common.dateFormat(data.endTime, 'yyyy-MM-dd')
      var postData = {
        mid: getApp().globalData.mallId,
        beginDate: common.dateFormat(data.startTime, 'yyyy-MM-dd'),
        endDate: common.dateFormat(data.endTime, 'yyyy-MM-dd'),
      }
      if (this.data.clickState != 3) {
        postData.period = data.period
        url = url + '&period=' + data.period
        this.setData({
          period: data.period
        })
      }
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            let goodsList = []
            for (var i in res.d) {
              var urlold = 'i1.mallcoo.cn/'
              var url = res.d[i].PhotoDefault
              if (url && url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }
              res.d[i].PhotoDefault = common.formatImgUrl(url, 180, 180, 4, 80, 'jpg')
              var goUrl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + res.d[i].ProductID + '&seckillID=' +
                res.d[i].SeckillID + '&propertyValueIds=' + res.d[i].PropertyValueIds
              res.d[i].goUrl = goUrl
              goodsList.push(res.d[i])
            }
            self.setData({
              goodsList: goodsList,
            })
          }
          if (res != null && res.d2 != null) {
            let isSeckillDisplay = res.d2.IsDisplayIndex;
            self.setData({
              isSeckillDisplay: isSeckillDisplay
            })
          }
          wx.hideLoading()
        },
        errorCallback: function (res) {
          wx.hideLoading()
        },
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      if (this.data.seckillTimeList != null && this.data.seckillTimeList.length > 0) {
        if (this.data.clickState == 1 || this.data.clickState == 2) {
          this.getServerTime()
        }
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    checkMore: function (e) {
      let url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/seckill/aggregation?clickState=' + this.data.clickState + '&period=' + this.data.period;
      common.goRoutePage(url)
      // wx.navigateTo({
      //   url: '../strike/grouplist/index?clickState=' + self.data.clickState + "&period=" + self.data.period,
      // })
    },

    eventhandle: function (e) {
      var b = e.detail.scrollLeft / (e.detail.scrollWidth - wx.getSystemInfoSync().windowWidth)
      var categoryLineMove = b * 32
      this.setData({
        categoryLineMove: categoryLineMove,
      })
    },
    // 跳转
    redirectTo: function (e) {
      let url = e.currentTarget.dataset.url
      //一级页redirectTo
      if (url == this.data.tabbarList[1].src) {
        common.goRoutePage(url, 'redirectTo')
      } else {
        common.goRoutePage(url)
      }
    },
    //获取底部按钮
    getCustomIcon: function (Code, successCallback,errorCallback) {
      var postData = {
        MallID: getApp().globalData.mallId,
        Code: Code
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/GetIconList', postData, {
        successCallback: function (res) {
          console.log(res)
          var list = res.d || []
          list.forEach(item => {
            if (item.Icon) {
              item.Icon = common.formatImgUrl(item.Icon, 44 * 2, 44 * 2, 0, 100);
            }
          });
          if (typeof successCallback == "function") {
            successCallback(res.d || [])
          }
        },
        errorCallback: function (res) {
          if (typeof errorCallback == "function") {
            errorCallback()
          }
        },
      })
    },
    //定制底部跳转
    cusRedirectTo:function(e)
    {
      let url = e.currentTarget.dataset.url
      var rule='mallcoo.cn\\/a\\/shopping\\/\\d*\\/product\\/categorylist'
      let catchRule = url && new RegExp(rule, "i").exec(url)
      if(catchRule){//如果是跳分类
          common.goRoutePage(url,'redirectTo'); 
      }else{
        common.goRoutePage(url)
      }
    }
  })
)