// views/integral/index/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')


Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: '',
    hiddenCateBox: true, //是否隐藏分类弹窗框
    hiddenMask: true, //是否隐藏遮罩层
    categoryID: 0, // 初始业态
    cateData: [], // 分类数据
    pageIndex: 1,
    pageSize: 10,
    noStackPageIndex: 1, // 没库存页码
    noStackPageSize: 10, // 没库存页数
    noStockIndex: 1, // 没库存页码
    isStock:true, // 当前是否是查有库存商品
    loadText: '', //加载提醒文案
    loading: false, //加载状态   true表示加载中
    scrollTop: 0, //滚动条置顶,
    Cname: '', //d-san:升序
    bonusSort: '', // 积分排序 0:asc,1:desc
    canexchange: 0,//1时展示我可兑换 
    imgUrls: [],
    indicatorDots: true,//是否显示点
    items: [], //；列表数据
    giftAPIDomain: api.ApiRootUrl_Gift, //api域名
    giftWebDomain: `${getApp().globalData.domain}a/gift/`, //web域名
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    over: false, //是否加载完成  true表示加载全部
    isLogin: true, //表示是否登录
    perInforNum: '', //积分
    recordHref: '',//兑换记录的链接
    categoryImgCate: false,//分类是否有图
    isShowRain: false, //表示显示波浪
    dataNone: 'none',
    autoplay: true,//是否自动轮播
    isFixed: false,//筛选部分菜单是否吸顶
    top: 0,
    recommendData: '',
    isShowTouchMask: true,
    dateNow: 0, //服务器当前时间
    timeDiff: 0, //服务器当前时间与手机当前时间差
    intervalStarted: false, //定时器是否开启
    setTimeInterval: '',
    isShowCountdown: false,// 是否开启倒计时
    bsList:[{
      name:'全部',
      min:'',
      max:'',
      icon:'https://i1.mallcoo.cn/sp_mall/80a1ne49-3967-42fb-8fb9-92264705fbc6.png',
    },
    {
      name:'1000以下',
      min:0,
      max:999,
      icon:'https://i1.mallcoo.cn/sp_mall/87a4m4ce-6e10-4e27-bf4f-8e453dfd5420.png',
    },
    {
      name:'1000-2万',
      min:1000,
      max:20000,
      icon:'https://i1.mallcoo.cn/sp_mall/87a4m4ce-6e10-4e27-bf4f-8e453dfd5420.png',
    },
    {
      name:'2万以上',
      min:20000,
      max:'',
      icon:'https://i1.mallcoo.cn/sp_mall/88a5mb76-dab4-4d38-b619-73dc7fba4a31.png',
    }],
    currentBs:0,
    showPsd:true,
    showTagsArrow: false, // 分类标签是否超出一行（是否显示箭头）
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

    var that = this
    let optionCid = options.cid ? options.cid : ''
    this.data.categoryID = optionCid
    //顶部切换数据
    var defaultNavData = [
      {
        type: 'canexchange',
        index: '3',
        title: '仅看可兑换',
        iconName: 'Siconv2-allpos',
        eventName: 'getCanExchangeData',
        selected: false,
      },
      {
        type: 'sort',
        index: '0',
        title: '荟豆排序',
        iconName: 'Siconv2-sort',
        eventName: 'getSortData',
        selected: false,
      }, 
      {
        type: 'integral',
        index: '1',
        title: getApp().globalData.jifen,
        iconName: 'Siconv2-intgr-exchag2',
        eventName: 'getPointData',
        selected: false,
      }, 
      {
        type: 'cate',
        index: '4',
        title: '分类',
        iconName: 'Siconv2-allpos',
        eventName: 'getCateData',
        selected: true,
      },
    ]
    this.setData({
      navBarData: defaultNavData,
      recordHref: `${getApp().globalData.domain}a/myOrder/${getApp().globalData.mallId}/myOrder/index?curIdx=1`,
      jifen: getApp().globalData.jifen,
    }),
    //获取页面高度用于scroll分页加载
    wx.getSystemInfo({
      success: function (res) {
        that.setData({
          windowHeight: res.windowHeight - that.data.navigationBarHeight,
        })
      },
    })
    this.basicInit() //初始化获取数据(分类以及推荐位图)
    this.getBonusTips()
    //获取顶部的高度
    setTimeout(() => {
      // this.getTopHeight()
      // this.getScrollTopHeight()
      this.setData({
        isShowTouchMask: false,
      })
    }, 1500)
    this.getShareContent()
  },
  handleTouchMove: function () {
    return
  },
  // 获取积分信息
  getBonusTips: function (){
    var requestData = { MallID: getApp().globalData.mallId }
    let that = this
    common.invokeAPI(`${api.ApiRootUrl_User}Bonus/GetUserExpiredBonus`, requestData, {
      successCallback: function (res) {
        if (res != null && res != '' && res.d != null && res.d != '' && !common.isNullOrEmpty(res.d.ExpiredBounsTips)) {
          that.setData({
            expiredBounsTips: res.d.ExpiredBounsTips,
          })
        }
      },
    })
  },
  //获取吸顶元素距离顶部的高度
  getTopHeight () {
    let that = this
    const query = wx.createSelectorQuery(that)
    query.select('#d1').boundingClientRect(function (res) {
      that.data.top = res.top
    }).exec()
  },
  scrollTopEvent (e) {
    let { scrollTop } = e.detail

    if (scrollTop >= this.data.top - this.data.navigationBarHeight) {
      this.setData({
        isFixed: true,
      })
    } else {
      this.setData({
        isFixed: false,
      })
    }
  },
  /**
   * 绑定跳转事件
   */
  gotoOpenCardPage: function (e) {
    if (e.currentTarget.dataset.url) {
      common.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.routeType, false, false)
    }
  },

  /**
   * 加载更多
   */
  loadMore: function () {
    this.getData(false)
  },

  checkBouns (e){
    const {idx} = e.currentTarget.dataset
    this.setData({currentBs:idx})
    this.getData(true)
  },
  /**
   * 加载全部数据
   */
  getData: function (first) { //first:表示是否从第一页重新加载
    let _this = this
    if (_this.data.loading) { //加载中
      return
    }
    if (first) //如果重新加载则初始化pageIndex=1；items=[]
    {
      _this.setData({
        pageIndex: 1,
        noStackPageIndex: 1,
        isStock:true,
        items: [],
        over: false,
        dataNone: 'none',
      })
    }
    if (_this.data.over) { //加载完成
      return
    }
    let p = {}
    if(_this.data.isStock){
      //如果当前是查无库存，则切换到查有库存 noStackPageIndex
      p.pi = _this.data.pageIndex
      p.ps = _this.data.pageSize
    }else{
      p.pi = _this.data.noStackPageIndex
      p.ps = _this.data.noStackPageSize
    }
    let postData = {
      mid: getApp().globalData.mallId,
      ...p,
      // pi: _this.data.pageIndex,
      // ps: _this.data.pageSize,
      cid: _this.data.categoryID,
      bs: _this.data.bonusSort,
      ce: _this.data.canexchange,
      InStock:_this.data.isStock,  //是否有库存
      MaxBonus:this.data.bsList[this.data.currentBs].max,
      MinBonus:this.data.bsList[this.data.currentBs].min,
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
    common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/GetGiftInfoList`, postData, {
      successCallback: function (res) {
        wx.hideLoading()
        let result = res.d
        let list = _this.data.items
        _this.data.dataNone = 'none'
        let isStock = _this.data.isStock
        let switchToNoStock = false //是否需要从「有库存」自动切到「无库存」继续加载
        if (result == null || result.length == 0) { //没有数据的时候
          // if (_this.data.pageIndex == 1) {
          //   _this.data.loadText = ''
          //   _this.data.dataNone = 'display'
          // } else {
          //   _this.data.loadText = '以上为全部'
          // }
          // _this.data.over = true
          if(isStock){
            //如果当前是查有库存，则切换到查无库存 noStockIndex
            _this.setData({isStock:false,loading:false},()=>{
              console.log('切换到查无库存')
              _this.getData()
            })
            return
          }else{
            if (_this.data.items.length == 0) {
              _this.data.loadText = ''
              _this.data.dataNone = 'display'
            } else {
              _this.data.loadText = '以上为全部'
            }
            _this.data.over = true
          }
        } else {
          let dateNow = 0
          let timeDiff = 0
          let isShowCountdown = false
          for (let i = 0; i < result.length; i++) {
            isShowCountdown = result[i].IsShowCountdown
            let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4)
            if (result[i].iht && result[i].tn) {
              imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4)
            }
            // 优惠价以 DiscountPrice 对象是否存在为准；无优惠价回退到原价 b / PayMoney
            var discount = result[i].DiscountPrice
            var hasDiscount = discount !== null && discount !== undefined
            // 主价：有优惠价用优惠价，无则用原价
            var integral = hasDiscount ? discount.Bonus : result[i].b
            var payMoney = hasDiscount ? discount.Price : result[i].PayMoney
            var marketPrice = result[i].MarketPrice


            let startTime = new Date(result[i].ExchangeStartTime.replace(/-/g, '/')).getTime()
            let endTime = new Date(result[i].ExchangeEndTime.replace(/-/g, '/')).getTime()
            dateNow = new Date(result[i].CurrentTime.replace(/-/g, '/')).getTime()
            timeDiff = Date.now() - dateNow
            list.push({
              id: result[i].id,
              img: imgUrl,
              title: result[i].n,
              integralOrg: integral,
              integral: common.numSeparateFormat(integral),
              href: `${_this.data.giftWebDomain + getApp().globalData.mallId}/detail?gid=${result[i].id}`,
              stock: result[i].sc,
              payType: result[i].PayType,
              payMoneyOrg: payMoney,
              payMoney: common.numSeparateFormat(payMoney),
              IsVipPrice: result[i].IsVipPrice,
              hasDiscount: hasDiscount,
              // 原价（划线价）：全积分=b，混合=PayMoney+b
              originalBonus: common.numSeparateFormat(result[i].b),
              originalPayMoney: common.numSeparateFormat(result[i].PayMoney),
              marketPrice: marketPrice,
              IsAboutBegin: result[i].IsAboutBegin,
              LimitStockType: result[i].LimitStockType,
              LimitStockCount: result[i].LimitStockCount,
              Labels: result[i].Labels,
              startTime,
              endTime,
              IsNeedCard: result[i].IsNeedCard,
              MallCardTypeList: result[i].MallCardTypeList?.map(i=>({...i,NameNew:i.Name.replace('卡','')})) || [],
            })
            console.log( '============')

          }
          _this.setData({
            timeDiff,
            dateNow,
            isShowCountdown,
          })
          _this.data.loadText = ''
          if (result.length < p.ps) {
            if(isStock){
              //有库存商品已查完，切换到查无库存（未到下架时间的售罄商品仍需展示）
              isStock = false
              //标记需自动续查：有库存商品不足一屏时不会触发 scrolltolower，
              //必须主动继续加载，否则无库存商品永远展示不出来
              switchToNoStock = true
            }else{
              _this.data.loadText = '以上为全部'
              _this.data.over = true
            }
          }
        }
        _this.setData({
          [_this.data.isStock ? 'pageIndex' : 'noStackPageIndex']: p.pi + 1,
          // pageIndex: p.pi + 1,
          items: list,
          over: _this.data.over,
          loadText: _this.data.loadText,
          loading: false,
          dataNone: _this.data.dataNone,
          isStock:isStock,
        }, () => {
          if (switchToNoStock) {
            console.log('有库存已查完，自动续查无库存商品')
            _this.getData()
          }
        })
        if (_this.data.isShowCountdown) {
          _this.handleInterval()
        }
      },
      errorCallback: function (res) {
        wx.hideLoading()
        _this.setData({
          loading: false,
          loadText: '',
        })
        wx.showToast({
          title: typeof (res.e) === 'undefined' ? '访问异常,请重试' : res.e,
          icon: 'none',
          duration: 2000,
        })
      },
    }, 1)
  },
  hiddenMask: function () {
    this.setData({
      hiddenMask: true,
      hiddenCateBox: true,
    })
  },
  //处理定时器
  handleInterval: function () {
    if (this.data.items == null || this.data.items.length == 0) {
      return
    }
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

    var setTimeInterval = setInterval(function () {
      self.countDown()
    }, 1000)
    self.setData({
      setTimeInterval: setTimeInterval,
    })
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
    let items = this.data.items
    let dateNow = this.data.dateNow
    if (items.length == 0)
      return
    for (var i in items) {
      var gift = items[i]
      if (dateNow < gift.startTime) { //未开始
        var leftTime = parseInt((gift.startTime - dateNow) / 1000)
        var day = parseInt(leftTime / 3600 / 24)
        if (day == 0) { //开始倒计时
          gift.time = this.wen(leftTime)
        }
        gift.day = day
      } else if (dateNow < gift.endTime) { //进行中
        var endTime = parseInt((gift.endTime - dateNow) / 1000)
        var endday = parseInt(endTime / 3600 / 24)
        if (endday == 0) { //开始倒计时
          gift.time = this.wen(endTime)
        }
        gift.endday = endday
      }
      items[i] = gift
    }
    dateNow += 1000
    this.setData({
      items: items,
      dateNow: dateNow,
    })
  },
  /**
   * 全部商户
   */
  selectedCateMenu: function (e) {
    this.setData({
      hiddenCateBox: true,
      hiddenSortBox: true,
      categoryID: e.currentTarget.dataset.key,
    })
    let navBarSelectItem = this.data.navBarData.filter(function (x) {
      return x.selected === true
    })
    console.log(navBarSelectItem, 'navBarSelectItem')
    if (navBarSelectItem.length > 0) {
      let navBarItem = navBarSelectItem.find((item) => item.type == 'cate')
      navBarItem.selected = true
      let data = this.data.navBarData
      this.setData({
        navBarData: data,
      })
    }
    this.filterCatekey(this.data.categoryID)
  },

  /**
   * 获取分类数据
   */
  getCateData: function (event) {
    let self = this
    if (self.data.cateData.length > 0) {
      let navBarItem = self.data.navBarData.find((item) => item.type == 'cate')
      if (navBarItem.selected) { //判断“cate”的select的状态如果是选中的则变成不选中的
        navBarItem.selected = true
        self.setData({
          hiddenCateBox: false,
          hiddenMask: false,
          navBarData: self.data.navBarData,
        })
      } else //如果不是选中的则变成选中的
      {
        navBarItem.selected = true
        self.setData({
          hiddenCateBox: false,
          hiddenMask: false,
          navBarData: self.data.navBarData,
        })
      }
    }
  },
  /*积分排序 */
  getPointData: function () {
    let navBar_cate = this.data.navBarData.find((item) => item.type == 'cate')
    let navBar_integral = this.data.navBarData.find((item) => item.type == 'integral')
    // if (navBar_cate.selected && navBar_integral.selected) { //判断“cate”是否选中，如果选中，去除选中的状态以及弹框
    //   navBar_cate.selected = false;
    //   this.setData({
    //     hiddenCateBox: true,
    //     hiddenMask: true,
    //     navBarData: this.data.navBarData,
    //   })
    // } else {
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'integral') {
        item.selected = true
      } else if (item.type == 'sort') {
        item.selected = false
      }
    })
    let data = this.data.navBarData
    let cname = 'd-san'
    let bonusSort = '0'
    if (this.data.Cname == 'd-san') {
      cname = 's-san'
      bonusSort = '1'
    }
    this.setData({
      Cname: cname,
      bonusSort: bonusSort,
      navBarData: data,
      hiddenCateBox: true,
      hiddenMask: true,
    })
    this.getData(true)
    // }
  },
  /*默认排序*/
  getSortData: function () {
    let navBa_sort = this.data.navBarData.find((item) => item.type == 'sort')
    let navBarsortSelect = navBa_sort.selected
    console.log(JSON.parse(JSON.stringify(navBa_sort)),'navBarsortSelect',navBarsortSelect,navBa_sort.selected)
    this.data.navBarData.forEach(function (item, index) {
      // if (item.type == 'sort') {
      //   item.selected = true
      // } else if (item.type == 'integral') {
      //   item.selected = false
      // }
      if (item.type == 'sort') {
        item.selected = !navBarsortSelect
      }
    })
    let data = this.data.navBarData
    let cname = ''
    let bonusSort = ''
    if (!navBarsortSelect) {
      cname = 'd-san'
      bonusSort = '0'
    }
    this.setData({
      hiddenCateBox: true,
      hiddenMask: true,
      navBarData: data,
      // Cname: '',
      // bonusSort: '',
      Cname: cname,
      bonusSort: bonusSort,
    })
    //判断"sort"是否选中
    // if (!navBarsortSelect) {
    this.getData(true)
    // }
  },
  /**
   * 选择排序-子项
   */
  selectedSortMenu: function (e) {

  },
  /**
   * 点击遮罩层时,重置显示状态
   */
  resetBoxStatus: function () {
    this.setData({
      hiddenFloorBox: true,
      hiddenCateBox: true,
      hiddenSortBox: true,
      hiddenMask: true,
    })
    let navBarSelectItem = this.data.navBarData.filter(function (x) {
      return x.selected === true
    })
    if (navBarSelectItem.length > 0) {
      let navBarItem = navBarSelectItem.find((item) => item.type == 'cate')
      navBarItem.selected = false
      let data = this.data.navBarData
      this.setData({
        navBarData: data,
      })
    }
  },
  /**
   * 绑定选中的分类
   */
  filterCatekey: function (categoryID) {
    //更改分类的选择
    let cateDatas = this.data.cateData
    cateDatas.forEach(function (item) {
      item.selected = false
    })
    let cateItem = cateDatas.find((item) => item.Code == categoryID)
    if (cateItem) {
      cateItem.selected = true
      //更改分类选择之后的名称
      let navBarDatas = this.data.navBarData
      let navBarItem = navBarDatas.find((item) => item.type == 'cate')
      navBarItem.title = cateItem.Name
      this.setData({
        cateData: cateDatas,
        navBarData: navBarDatas,
        categoryID: categoryID,
        hiddenMask: true,
      })
    }
    //每次更改选中的分类都重新加载数据
    this.getData(true)
  },
  basicInit: function () {
    let _this = this
    let postData = {
      mid: getApp().globalData.mallId,
    }
    //获取分类
    common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/GetGiftCategoryList`, postData, {
      successCallback: function (res) {
        let cateDatas = _this.data.cateData
        let result = res.d
        for (let i = 0; i < result.length; i++) {
          cateDatas.push({
            Code: result[i].ID,
            Name: result[i].n,
            imgURL: res.isp ? result[i].p ? common.formatImgUrl(result[i].p, 80, 80, 4)  : '' : '',
            selected: i == 0 ? true : false,
          })
          if(i == 0 && res.isp) {
            cateDatas[i].imgURL = 'https://i1.mallcoo.cn/sp_mall/7dqch7d8-0b38-4b5d-b134-a7e77a394555.png'
          }
        }
        _this.setData({
          cateData: cateDatas,
          categoryImgCate: res.isp,
        })
        // 检测分类标签是否超出一行，决定是否显示箭头
        wx.nextTick(() => {
          const query = wx.createSelectorQuery().in(_this)
          query.select('.tags .left').fields({ scrollOffset: true, size: true }, function (res) {
            if (res && res.scrollWidth > res.width) {
              _this.setData({ showTagsArrow: true })
            } else {
              _this.setData({ showTagsArrow: false })
            }
          }).exec()
        })
        //加载数据
        if (_this.options.cid) {
          _this.filterCatekey(_this.options.cid)
        } else {
          _this.getData(true)
        }
      },
      errorCallback: function (res) { },
    }, 1)
  },
  goAuthPage: function () {
    let pageUrl = this.pageUrl
    common.goAuthPage(pageUrl)
  },
  //查询会员信息
  getMallCard: function () {
    let _this = this
    let postData = {
      MallID: getApp().globalData.mallId,
      ISRealBonus: true,
    }
    //获取分类
    common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/GetMallCard`, postData, {
      successCallback: function (res) {
        let bonus = res.d.Bonus
        _this.setData({
          perInforNum: bonus.toString().indexOf('.') > -1 ? bonus.toFixed(2) : bonus,
        })
      },
      errorCallback: function (res) {
        if (res.m == -1 || res.m == -909) // 超时
        {
          _this.setData({
            perInforNum: '0',
          })
        } else {
          _this.setData({
            perInforNum: '0',
          })
          if (res.m == 320) {
            let pageUrl = _this.pageUrl
            common.goAuthPage(pageUrl)
            //common.goAuthPage()
          }
        }
      },
    }, 1)
  },

  //获取可兑换
  getCanExchangeData: function () {
    if (!this.data.isLogin) {
      common.goAuthPage(this.pageUrl)
      return
    }
    let navBa_sort = this.data.navBarData.find((item) => item.type == 'canexchange')
    let navBarsortSelect = navBa_sort.selected
    var canexchange = 0
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'canexchange') {
        item.selected = !item.selected
        if (item.selected) {
          canexchange = 1
        }
      }

      // else {
      // 	item.selected = false;
      // }
    })
    //this.resetInitdata();
    this.setData({
      hiddenfilterBox: true, //是否隐藏分类弹窗框
      hiddenMask: true, //是否隐藏遮罩层
      pageIndex: 1,
      pageSize: 10,
      loadText: '', //加载提醒文案
      loading: false, //加载状态   true表示加载中
      over: false, //是否加载完成  true表示加载全部
      dataNone: 'none',
      items: [], //；列表数据
      st: '',
      Cname: '', //d-san:升序
      bonusSort: this.data.bonusSort, // 积分排序 0:asc,1:desc
      canexchange: canexchange,
      navBarData: this.data.navBarData,
    })
    this.getData(true)
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getScrollTopHeight()
    this.setData({
      isLogin: common.isLogin(),
      isShowRain: common.isLogin(),
    })
    if (this.data.isLogin) {
      this.getMallCard()
    }
    this.getRecommend()
    if (this.data.items != null && this.data.items.length > 0 && this.data.isShowCountdown) {
      let timeDiff = this.data.timeDiff
      let dateNow = Date.now() - timeDiff
      this.setData({
        dateNow: dateNow,
      })
      this.handleInterval()
    }
  },
  //获取scroll距离顶部距离
  getScrollTopHeight (){
    const query = wx.createSelectorQuery().in(this)
    query.select('#myScroll').boundingClientRect(rect => {
      if (rect) {
        console.log('scroll-view 距离顶部:', rect.top)
        const sys = wx.getSystemInfoSync()
        const safeArea = sys.safeArea || {}
        const safeBottom = sys.screenHeight - safeArea.bottom 
        
        this.setData({
          scrollTopDistance: rect.top + safeBottom,
        })
      }
    })
    query.exec()
  },
  //去注册登录
  gotoauthPage: function () {
    common.goAuthPage(this.pageUrl)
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

  getShareContent: function () {
    let _this = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    //获取推荐图
    common.invokeAPI(`${_this.data.giftAPIDomain}giftmanager/GetShareContent`, postData, {
      successCallback: function (res) {
        let result = res.d
        if (result.Photo) {
          result.Photo = common.formatImgUrl(result.Photo, 500, 400, 1)
        }
        _this.setData({
          shareData: result,
        })
      },
      errorCallback: function (res) { },
    })
  },
  getRecommend: function () {
    var self = this
    var postData = {
      MallID: getApp().globalData.mallId,
      ModuleID: 8,
      RefID: '',
      SubModuleID: 81,
    }
    common.invokeAPI(`${api.ApiRootUrl_Content}Recommend/GetRecommend`, postData,
      {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            res.d.Photo = common.formatImgUrl(res.d.Photo, 750, 200, 1, 100, '_raw')
            res.d.ResUrlModelList.forEach((item) => {
              var imgUrl = common.formatImgUrl(item.Photo, 750, 200, 1, 100, '_raw')
              console.log(imgUrl, 'imgUrl')
              item.Photo = imgUrl
            })

            if (common.isNullOrEmpty(res.d.ResUrl)) {
              res.d.ResUrl = ''
            }
            self.setData({
              recommendData: res.d,
            })
          }
        },
      }
    )
  },
  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    let shareUrl = this.shareUrl
    let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : `${getApp().globalData.jifen}换礼`
    let photo = this.data.shareData && this.data.shareData.Photo ? this.data.shareData.Photo : ''
    return {
      title: title,
      path: shareUrl,
      imageUrl: photo,
    }
  },
  onShareTimeline: function () {
    let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : `${getApp().globalData.jifen}换礼`
    return {
      title: title,
    }
  },
  changePsd (){
    const show = this.data.showPsd
    this.setData({
      showPsd: !this.data.showPsd,
    })
  },
}))