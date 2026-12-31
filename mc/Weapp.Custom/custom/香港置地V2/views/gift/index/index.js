const giftPageRefresh = require('../utils/pageRefresh')
const { formatNonZeroMoney } = require('../../../extra/extraUtils/money')
// views/integral/index/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
const { getGiftIdentityStatus, getExcludedGiftLabels } = require('../utils/identity')


Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: '',
    giftListRefreshing: false,
    giftFiltersExpanded: false,
    giftFilterHeight: null,
    giftFilterDraft: { sort: 'default', category: '0', payment: 0, member: 0, range: 0 },
    giftFilterApplied: { payment: 0, member: 0, range: 0 },
    giftSortOptions: [
      { value: 'default', label: '默认排序' },
      { value: 'available', label: '我可兑换' },
      { value: 'desc', label: '积分从高到低' },
      { value: 'asc', label: '积分从低到高' }
    ],
    giftPaymentOptions: ['全部', '积分', '积分+现金'],
    giftMemberOptions: [{ ID: 0, Name: '全部' }],
    giftMemberLoading: false,
    giftMemberLoaded: false,
    giftMemberLoadFailed: false,
    giftRangeOptions: ['全部积分', '1-100', '101-1000', '1001-3000', '20000以上'],
    hiddenCateBox: true, //是否隐藏分类弹窗框
    hiddenMask: true, //是否隐藏遮罩层
    categoryID: 0, // 初始业态
    cateData: [], // 分类数据
    pageIndex: 1,
    pageSize: 10,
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
    giftWebDomain: getApp().globalData.domain + "a/gift/", //web域名
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    over: false, //是否加载完成  true表示加载全部
    isLogin: true, //表示是否登录
    perInforNum: "", //积分
    recordHref: "",//兑换记录的链接
    categoryImgCate: false,//分类是否有图
    isShowRain: false, //表示显示波浪
    dataNone: "none",
    autoplay: true,//是否自动轮播
    isFixed: false,//筛选部分菜单是否吸顶
    top: 0,
    recommendData: "",
    isShowTouchMask: true,
    dateNow: 0, //服务器当前时间
    timeDiff: 0, //服务器当前时间与手机当前时间差
    intervalStarted: false, //定时器是否开启
    setTimeInterval: "",
    isShowCountdown: false,// 是否开启倒计时
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

    this._giftListRequestId = 0
    this._giftListVisible = true
    var that = this;
    let optionCid = options.cid ? options.cid : "";
    this.data.categoryID = optionCid;
    //顶部切换数据
    var defaultNavData = [{
      type: 'sort',
      index: '0',
      title: '默认',
      iconName: 'Siconv2-sort',
      eventName: 'getSortData',
      selected: true
    }, {
      type: 'integral',
      index: '1',
      title: getApp().globalData.jifen,
      iconName: 'Siconv2-intgr-exchag2',
      eventName: 'getPointData',
      selected: false
    }, {
      type: 'canexchange',
      index: '3',
      title: '我可兑换',
      iconName: 'Siconv2-allpos',
      eventName: 'getCanExchangeData',
      selected: false
    }, {
      type: 'cate',
      index: '4',
      title: '分类',
      iconName: 'Siconv2-allpos',
      eventName: 'getCateData',
      selected: false
    },
    ];
    this.setData({
      navBarData: defaultNavData,
      recordHref: this.data.giftWebDomain + getApp().globalData.mallId + "/record",
      jifen: getApp().globalData.jifen,
    }),
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function (res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight
          })
        },
      })
    this.basicInit(); //初始化获取数据(分类以及推荐位图)
    this.loadGiftMemberOptions()
    //获取顶部的高度
    setTimeout(() => {
      this.getTopHeight();
      this.setData({
        isShowTouchMask: false
      })
    }, 1500)
    this.getShareContent();
  },
  // 先编辑草稿，确认后提交服务端筛选参数。
  toggleGiftFilters () {
    if (this.data.giftFiltersExpanded) {
      this.closeGiftFilters()
      return
    }
    const sort = this.data.canexchange ? 'available' : this.data.bonusSort === '1' ? 'desc' : this.data.bonusSort === '0' ? 'asc' : 'default'
    this.setData({
      giftFilterDraft: Object.assign({}, this.data.giftFilterApplied, {
        sort,
        category: String(this.data.categoryID || 0)
      }),
      giftFiltersExpanded: true,
      giftFilterHeight: null
    }, () => this.resizeGiftFilterPanel())
    if (!this.data.giftMemberLoaded) this.loadGiftMemberOptions()
  },
  resizeGiftFilterPanel () {
    if (!this.data.giftFiltersExpanded) return
    wx.createSelectorQuery().in(this).select('.gift-filter-panel').boundingClientRect()
      .select('.gift-filter-content').boundingClientRect()
      .select('.gift-filter-actions').boundingClientRect().exec(rects => {
        if (!rects[0] || !rects[1] || !rects[2] || !this.data.giftFiltersExpanded) return
        const info = wx.getSystemInfoSync()
        const safeBottom = info.safeArea ? Math.max(0, info.screenHeight - info.safeArea.bottom) : 0
        // 按钮区位于滚动区外：先预留其实际高度及屏幕底部安全距离。
        const availableHeight = Math.max(0, info.windowHeight - rects[0].top - rects[2].height - safeBottom - 12 * info.windowWidth / 393)
        this.setData({ giftFilterHeight: Math.min(rects[1].height, availableHeight) })
      })
  },
  // 复用通用卡级配置接口，取当前商场完整配置，不从礼品分页汇总卡种。
  loadGiftMemberOptions () {
    if (this.data.giftMemberLoading || this.data.giftMemberLoaded) return
    this.setData({ giftMemberLoading: true, giftMemberLoadFailed: false })
    const fail = () => {
      this.setData({ giftMemberLoading: false, giftMemberLoadFailed: true }, () => this.resizeGiftFilterPanel())
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/common/GetMemberCardConfig', {
      MallID: getApp().globalData.mallId
    }, {
      successCallback: res => {
        if (res.m !== 1 || !Array.isArray(res.d)) {
          fail()
          return
        }
        const options = [{ ID: 0, Name: '全部' }]
        res.d.forEach(card => {
          if (!card || !/^[1-9]\d*$/.test(String(card.ID)) || !card.Title) return
          if (options.some(item => String(item.ID) === String(card.ID))) return
          options.push({ ID: card.ID, Name: card.Title })
        })
        this.setData({
          giftMemberOptions: options,
          giftMemberLoading: false,
          giftMemberLoaded: true,
          giftMemberLoadFailed: false
        }, () => this.resizeGiftFilterPanel())
      },
      errorCallback: fail
    })
  },
  closeGiftFilters () {
    this.setData({ giftFiltersExpanded: false })
  },
  selectGiftFilter (event) {
    const { field, value } = event.currentTarget.dataset
    if (['sort', 'category', 'payment', 'member', 'range'].indexOf(field) < 0) return
    if (field === 'sort' && value === 'available' && !this.data.isLogin) {
      common.goAuthPage(this.pageUrl)
      return
    }
    this.setData({ ['giftFilterDraft.' + field]: value })
  },
  resetGiftFilterDraft () {
    this.setData({ giftFilterDraft: { sort: 'default', category: '0', payment: 0, member: 0, range: 0 } })
  },
  applyGiftFilters () {
    // 避免旧请求返回后混入新筛选结果。
    if (this.data.loading) return
    const draft = this.data.giftFilterDraft
    if (draft.sort === 'available' && !this.data.isLogin) {
      common.goAuthPage(this.pageUrl)
      return
    }
    if (Number(draft.member) !== 0 && !this.data.giftMemberOptions.some(item => String(item.ID) === String(draft.member))) {
      common.showToast('请重新选择会员身份')
      return
    }
    const bonusSort = draft.sort === 'asc' ? '0' : draft.sort === 'desc' ? '1' : ''
    const canexchange = draft.sort === 'available' ? 1 : 0
    const categoryID = draft.category || '0'
    const applied = this.data.giftFilterApplied
    const changed = bonusSort !== this.data.bonusSort || canexchange !== this.data.canexchange || String(categoryID) !== String(this.data.categoryID || 0) ||
      ['payment', 'member', 'range'].some(field => String(draft[field]) !== String(applied[field]))
    const category = this.data.cateData.find(item => String(item.Code) === String(categoryID))
    this.setData({
      bonusSort,
      canexchange,
      categoryID,
      Cname: bonusSort === '0' ? 'd-san' : bonusSort === '1' ? 's-san' : '',
      giftFiltersExpanded: false,
      hiddenMask: true,
      hiddenCateBox: true,
      // 分页请求复用已确认的筛选，不读取尚未确认的草稿。
      giftFilterApplied: { payment: draft.payment, member: draft.member, range: draft.range },
      cateData: this.data.cateData.map(item => Object.assign({}, item, { selected: String(item.Code) === String(categoryID) })),
      navBarData: this.data.navBarData.map(item => Object.assign({}, item, {
        selected: item.type === 'sort' ? draft.sort === 'default' : item.type === 'integral' ? bonusSort !== '' : item.type === 'canexchange' ? !!canexchange : false,
        title: item.type === 'cate' ? category && category.Name || '分类' : item.title
      }))
    })
    if (changed) this.getData(true)
  },
  resetGiftFilters () {
    if (this.data.loading) return
    this.resetGiftFilterDraft()
    const wasDefault = !this.data.bonusSort && !this.data.canexchange && !Number(this.data.categoryID) &&
      ['payment', 'member', 'range'].every(field => !Number(this.data.giftFilterApplied[field]))
    this.applyGiftFilters()
    if (wasDefault) this.getData(true)
  },
  getGiftFilterParams () {
    const { payment, member, range } = this.data.giftFilterApplied
    const params = {}
    // 全部必须省略字段，不能传空字符串；pt=0 不能被 truthy 判断漏掉。
    if (Number(payment) === 1) params.pt = 0
    if (Number(payment) === 2) params.pt = 1
    const cardType = this.data.giftMemberOptions.find(item => String(item.ID) === String(member))
    if (Number(member) !== 0 && cardType) params.ctid = cardType.ID
    // 上下限均含边界；20000以上只传下限。
    const ranges = [null, [1, 100], [101, 1000], [1001, 3000], [20000]]
    const bounds = ranges[Number(range)]
    if (bounds) {
      params.MinBonus = bounds[0]
      if (bounds.length > 1) params.MaxBonus = bounds[1]
    }
    return params
  },
  handleTouchMove: function () {
    return
  },
  //获取吸顶元素距离顶部的高度
  getTopHeight() {
    let that = this;
    const query = wx.createSelectorQuery(that);
    query.select('#d1').boundingClientRect(function (res) {
      that.data.top = res.top;
    }).exec();
  },
  scrollTopEvent(e) {
    let { scrollTop } = e.detail;

    if (scrollTop >= this.data.top - this.data.navigationBarHeight) {
      this.setData({
        isFixed: true,
      })
    } else {
      this.setData({
        isFixed: false,
      });
    }
  },
  /**
   * 绑定跳转事件
   */
  gotoOpenCardPage: function (e) {
    if (e.currentTarget.dataset.url) {
      common.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.routeType, false, false);
    }
  },

  /**
   * 加载更多
   */
  // 与活动列表一致：普通返回保留数据，下拉时主动重新加载。
  onRefresh: function () {
    if (this.data.loading) return
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    this.setData({ giftListRefreshing: true })
    this.getMallCard()
    this.getData(true)
    this.getRecommend()
  },
  loadMore: function () {
    this.getData(false);
  },
  /**
   * 加载全部数据
   */
  getData: async function (first) { //first:表示是否从第一页重新加载
    if (this._giftListVisible === false) return
    let _this = this;
    if (_this.data.loading) { //加载中
      return;
    }
    if (first) //如果重新加载则初始化pageIndex=1；items=[]
    {
      _this.setData({
        pageIndex: 1,
        items: [],
        over: false,
        dataNone: "none"
      })
    }
    if (_this.data.over) { //加载完成
      return;
    }

    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    const requestId = this._giftListRequestId = (this._giftListRequestId || 0) + 1
    const token = common.getAuthToken()
    const mallId = getApp().globalData.mallId
    const isCurrent = () => {
      if (requestId !== this._giftListRequestId) return false
      if (token !== common.getAuthToken() || mallId !== getApp().globalData.mallId) {
        _this._giftListVisible && wx.hideLoading()
        this.setData({ loading: false, giftListRefreshing: false, items: [], pageIndex: 1, over: false, loadText: '登录状态已变化，点击重试' })
        return false
      }
      return true
    }
    this.setData({ loading: true, loadText: '正在加载中...' })
    wx.showLoading({ title: '加载中', mask: true })
    let identity
    try {
      // 每次请求（含分页和筛选）先读最新身份，避免认证变更后沿用旧筛选。
      identity = await getGiftIdentityStatus()
    } catch (err) {
      if (isCurrent()) {
        _this._giftListVisible && wx.hideLoading()
        this.setData({ loading: false, giftListRefreshing: false, items: [], pageIndex: 1, over: false, loadText: '身份查询失败，点击重试' })
        common.showToast(err && err.e ? err.e : '身份查询失败，请重试')
      }
      return
    }
    if (!isCurrent()) return
    const excludedLabels = getExcludedGiftLabels(identity)
    const identityFilter = JSON.stringify(excludedLabels)
    if (this._giftIdentityFilter !== identityFilter && this.data.items.length) {
      // 分页期间认证状态发生变化时重新从第一页加载，不混入旧身份的礼品。
      this.setData({ pageIndex: 1, items: [], over: false, dataNone: 'none' })
    }
    this._giftIdentityFilter = identityFilter
    let postData = {
      mid: getApp().globalData.mallId,
      pi: _this.data.pageIndex,
      ps: _this.data.pageSize,
      cid: _this.data.categoryID,
      bs: _this.data.bonusSort,
      ce: _this.data.canexchange,
    };
    Object.assign(postData, this.getGiftFilterParams())
    if (excludedLabels.length) postData.exl = excludedLabels
    common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetGiftInfoList', postData, {
      successCallback: function (res) {
        if (!isCurrent()) return
        _this._giftListVisible && wx.hideLoading();
        let result = res.d;
        let list = _this.data.items;
        _this.data.dataNone = "none";

        if (result == null || result.length == 0) { //没有数据的时候
          if (_this.data.pageIndex == 1) {
            _this.data.loadText = "";
            _this.data.dataNone = "display";
          } else {
            _this.data.loadText = "以上为全部";
          }
          _this.data.over = true;
        } else {
          let dateNow = 0
          let timeDiff = 0
          let isShowCountdown = false
          for (let i = 0; i < result.length; i++) {
            isShowCountdown = result[i].IsShowCountdown
            let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4, 80, 'jpg')
            if (result[i].iht) {
              imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4, 80, 'jpg')
            }
            var integral = result[i].IsVipPrice ? result[i].DiscountBonus : result[i].b;
            var payMoney = result[i].IsVipPrice ? result[i].DiscountPayMoney : result[i].PayMoney;
            var marketPrice = result[i].MarketPrice


            let startTime = new Date(result[i].ExchangeStartTime.replace(/-/g, "/")).getTime()
            let endTime = new Date(result[i].ExchangeEndTime.replace(/-/g, "/")).getTime()
            dateNow = new Date(result[i].CurrentTime.replace(/-/g, "/")).getTime()
            timeDiff = Date.now() - dateNow;
            list.push({
              id: result[i].id,
              img: imgUrl,
              title: result[i].n,
              integralOrg: integral,
              integral: common.numSeparateFormat(integral),
              href: _this.data.giftWebDomain + getApp().globalData.mallId + '/detail?gid=' + result[i].id,
              stock: result[i].sc,
              payType: result[i].PayType,
              payMoneyOrg: payMoney,
              payMoney: common.numSeparateFormat(formatNonZeroMoney(payMoney)),
              IsVipPrice: result[i].IsVipPrice,
              marketPrice: marketPrice,
              IsAboutBegin: result[i].IsAboutBegin,
              LimitStockType: result[i].LimitStockType,
              LimitStockCount: result[i].LimitStockCount,
              Labels: result[i].Labels,
              MallCardTypeList: result[i].MallCardTypeList || [],
              startTime,
              endTime,
            });
          }
          _this.setData({
            timeDiff,
            dateNow,
            isShowCountdown
          })
          _this.data.loadText = "";
          if (result.length < _this.data.pageSize) {
            _this.data.loadText = "以上为全部";
            _this.data.over = true
          }
        }

        _this.setData({
          pageIndex: _this.data.pageIndex + 1,
          items: list,
          over: _this.data.over,
          loadText: _this.data.loadText,
          loading: false, giftListRefreshing: false,
          dataNone: _this.data.dataNone,
        })
        if (_this.data.isShowCountdown) {
          _this.handleInterval()
        }
      },
      errorCallback: function (res) {
        if (!isCurrent()) return
        _this._giftListVisible && wx.hideLoading();
        _this.setData({
          loading: false, giftListRefreshing: false,
          loadText: "",
        })
        wx.showToast({
          title: typeof (res.e) == 'undefined' ? "访问异常,请重试" : res.e,
          icon: 'none',
          duration: 2000
        })
      }
    }, 1);
  },
  hiddenMask: function () {
    this.setData({
      hiddenMask: true,
      hiddenCateBox: true,
    })
  },
  //处理定时器
  handleInterval: function () {
    if (!this._giftListVisible) return
    if (this.data.items == null || this.data.items.length == 0) {
      return;
    }
    if (this.data.intervalStarted) {
      return;
    }
    this.setData({
      intervalStarted: true,
    });
    //todo 开启定时器
    this.timeInterval();
  },
  timeInterval: function () {
    var self = this;

    var setTimeInterval = setInterval(function () {
      self.countDown();
    }, 1000);
    self.setData({
      setTimeInterval: setTimeInterval
    });
  },
  wen: function (leftTime) {
    let s = leftTime % 60;
    let m = parseInt(leftTime / 60 % 60);
    let h = parseInt(leftTime / 3600 % 24);

    let ss = s < 10 ? ('0' + s) : s;
    let mm = m < 10 ? ('0' + m) : m;
    let hh = h < 10 ? ('0' + h) : h;

    let time = {
      hour: hh,
      minute: mm,
      second: ss
    };

    return time;
  },
  countDown: function () {
    let items = this.data.items;
    let dateNow = this.data.dateNow;
    if (items.length == 0)
      return;
    for (var i in items) {
      var gift = items[i];
      if (dateNow < gift.startTime) { //未开始
        var leftTime = parseInt((gift.startTime - dateNow) / 1000);
        var day = parseInt(leftTime / 3600 / 24);
        if (day == 0) { //开始倒计时
          gift.time = this.wen(leftTime);
        }
        gift.day = day;
      } else if (dateNow < gift.endTime) { //进行中
        var endTime = parseInt((gift.endTime - dateNow) / 1000);
        var endday = parseInt(endTime / 3600 / 24);
        if (endday == 0) { //开始倒计时
          gift.time = this.wen(endTime);
        }
        gift.endday = endday;
      }
      items[i] = gift;
    }
    dateNow += 1000;
    this.setData({
      items: items,
      dateNow: dateNow
    });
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
    if (navBarSelectItem.length > 0) {
      let navBarItem = navBarSelectItem.find((item) => item.type == "cate");
      navBarItem.selected = true;
      let data = this.data.navBarData;
      this.setData({
        navBarData: data
      })
    }
    this.filterCatekey(this.data.categoryID);
  },

  /**
   * 获取分类数据
   */
  getCateData: function (event) {
    let self = this;
    if (self.data.cateData.length > 0) {
      let navBarItem = self.data.navBarData.find((item) => item.type == "cate")
      if (navBarItem.selected) { //判断“cate”的select的状态如果是选中的则变成不选中的
        navBarItem.selected = true;
        self.setData({
          hiddenCateBox: false,
          hiddenMask: false,
          navBarData: self.data.navBarData
        })
      } else //如果不是选中的则变成选中的
      {
        navBarItem.selected = true;
        self.setData({
          hiddenCateBox: false,
          hiddenMask: false,
          navBarData: self.data.navBarData
        })
      }
    }
  },
  /*积分排序 */
  getPointData: function () {
    let navBar_cate = this.data.navBarData.find((item) => item.type == "cate")
    let navBar_integral = this.data.navBarData.find((item) => item.type == "integral")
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
        item.selected = true;
      } else if (item.type == 'sort') {
        item.selected = false;
      }
    })
    let data = this.data.navBarData;
    let cname = "d-san";
    let bonusSort = "0";
    if (this.data.Cname == 'd-san') {
      cname = "s-san";
      bonusSort = "1";
    }
    this.setData({
      Cname: cname,
      bonusSort: bonusSort,
      navBarData: data,
      hiddenCateBox: true,
      hiddenMask: true,
    })
    this.getData(true);
    // }
  },
  /*默认排序*/
  getSortData: function () {
    let navBa_sort = this.data.navBarData.find((item) => item.type == "sort");
    let navBarsortSelect = navBa_sort.selected;
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'sort') {
        item.selected = true;
      } else if (item.type == 'integral') {
        item.selected = false;
      }
    })
    let data = this.data.navBarData;
    this.setData({
      hiddenCateBox: true,
      hiddenMask: true,
      navBarData: data,
      Cname: "",
      bonusSort: ""
    })
    //判断"sort"是否选中
    if (!navBarsortSelect) {
      this.getData(true);
    }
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
      hiddenMask: true
    })
    let navBarSelectItem = this.data.navBarData.filter(function (x) {
      return x.selected === true
    })
    if (navBarSelectItem.length > 0) {
      let navBarItem = navBarSelectItem.find((item) => item.type == "cate");
      navBarItem.selected = false;
      let data = this.data.navBarData;
      this.setData({
        navBarData: data
      })
    }
  },
  /**
   * 绑定选中的分类
   */
  filterCatekey: function (categoryID) {
    //更改分类的选择
    let cateDatas = this.data.cateData;
    cateDatas.forEach(function (item) {
      item.selected = false
    });
    let cateItem = cateDatas.find((item) => item.Code == categoryID);
    if (cateItem) {
      cateItem.selected = true;
      //更改分类选择之后的名称
      let navBarDatas = this.data.navBarData;
      let navBarItem = navBarDatas.find((item) => item.type == "cate");
      navBarItem.title = cateItem.Name;
      this.setData({
        cateData: cateDatas,
        navBarData: navBarDatas,
        categoryID: categoryID,
        hiddenMask: true
      })
    }
    //每次更改选中的分类都重新加载数据
    this.getData(true);
  },
  basicInit: function () {
    let _this = this;
    let postData = {
      mid: getApp().globalData.mallId
    };
    //获取分类
    common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetGiftCategoryList', postData, {
      successCallback: function (res) {
        let cateDatas = _this.data.cateData;
        let result = res.d;
        for (let i = 0; i < result.length; i++) {
          cateDatas.push({
            Code: result[i].ID,
            Name: result[i].n,
            imgURL: res.isp ? result[i].p ? common.formatImgUrl(result[i].p, 80, 80, 4, 80, 'jpg')  : '' : '',
            selected: i == 0 ? true : false
          })
          if(i==0&&res.isp) {
            cateDatas[i].imgURL = 'https://i1.mallcoo.cn/sp_mall/7dqch7d8-0b38-4b5d-b134-a7e77a394555.png'
          }
        }
        _this.setData({
          cateData: cateDatas,
          categoryImgCate: res.isp
        })
        //加载数据
        if (_this.options.cid) {
          _this.filterCatekey(_this.options.cid);
        } else {
          _this.getData(true);
        }
      },
      errorCallback: function (res) { }
    }, 1);
  },
  goAuthPage: function () {
    let pageUrl = this.pageUrl;
    common.goAuthPage(pageUrl);
  },
  //查询会员信息
  getMallCard: function () {
    let _this = this;
    let postData = {
      MallID: getApp().globalData.mallId,
      ISRealBonus: true
    };
    //获取分类
    common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetMallCard', postData, {
      successCallback: function (res) {
        let bonus = res.d.Bonus;
        _this.setData({
          perInforNum: bonus.toString().indexOf(".") > -1 ? bonus.toFixed(2) : bonus,
        })
      },
      errorCallback: function (res) {
        if (res.m == -1 || res.m == -909) // 超时
        {
          _this.setData({
            perInforNum: "0",
          })
        } else {
          _this.setData({
            perInforNum: "0",
          })
          if (res.m == 320) {
            let pageUrl = _this.pageUrl;
            common.goAuthPage(pageUrl);
            //common.goAuthPage()
          }
        }
      }
    }, 1)
  },

  //获取可兑换
  getCanExchangeData: function () {
    if (!this.data.isLogin) {
      common.goAuthPage(this.pageUrl);
      return;
    }
    let navBa_sort = this.data.navBarData.find((item) => item.type == "canexchange");
    let navBarsortSelect = navBa_sort.selected;
    var canexchange = 0;
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'canexchange') {
        item.selected = !item.selected;
        if (item.selected) {
          canexchange = 1;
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
      dataNone: "none",
      items: [], //；列表数据
      st: '',
      Cname: '', //d-san:升序
      bonusSort: this.data.bonusSort, // 积分排序 0:asc,1:desc
      canexchange: canexchange,
      navBarData: this.data.navBarData
    })
    this.getData(true);
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this._giftListVisible = true
    const refresh = giftPageRefresh.shouldRefresh(this)
    this.setData({
      isLogin: common.isLogin(),
      isShowRain: common.isLogin()
    })
    if (refresh) {
      this._giftListRequestId = (this._giftListRequestId || 0) + 1
      this.setData({ loading: false })
      if (this.data.isLogin) this.getMallCard()
      this.getData(true)
      this.getRecommend()
    } else if (this.data.isLogin && !this.data.loading) {
      // 认证可能在其他页面变更，只在专属礼品可见范围变化时重新加载。
      const requestId = this._giftListRequestId
      const token = common.getAuthToken()
      getGiftIdentityStatus().then(identity => {
        if (!this._giftListVisible || token !== common.getAuthToken() || requestId !== this._giftListRequestId) return
        if (this._giftIdentityFilter !== JSON.stringify(getExcludedGiftLabels(identity))) {
          this._giftListRequestId++
          this.setData({ loading: false })
          this.getData(true)
        }
      }).catch(() => {})
    }
    if (this.data.items != null && this.data.items.length > 0 && this.data.isShowCountdown) {
      let timeDiff = this.data.timeDiff;
      let dateNow = Date.now() - timeDiff;
      this.setData({
        dateNow: dateNow
      })
      this.handleInterval();
    }
  },
  invalidateGiftListRequest () {
    this._giftListVisible = false
    this._giftListRequestId = (this._giftListRequestId || 0) + 1
    if (this.data.loading) wx.hideLoading()
    this.setData({ loading: false })
  },
  //去注册登录
  gotoauthPage: function () {
    common.goAuthPage(this.pageUrl);
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    this._giftListVisible = false
    if (this.data.loading) wx.hideLoading()
    this.setData({
      intervalStarted: false,
    })
    clearInterval(this.data.setTimeInterval);
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this.invalidateGiftListRequest()
    this.setData({
      intervalStarted: false
    })
    clearInterval(this.data.setTimeInterval);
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
    let _this = this;
    let postData = {
      MallID: getApp().globalData.mallId
    };
    //获取推荐图
    common.invokeAPI(_this.data.giftAPIDomain + 'giftmanager/GetShareContent', postData, {
      successCallback: function (res) {
        let result = res.d;
        if (result.Photo) {
          result.Photo = common.formatImgUrl(result.Photo, 500, 400, 1, 80, 'jpg')
        }
        _this.setData({
          shareData: result
        })
      },
      errorCallback: function (res) { }
    });
  },
  getRecommend: function () {
    var self = this
    var postData = {
      MallID: getApp().globalData.mallId,
      ModuleID: 8,
      RefID: '',
      SubModuleID: 81,
       AppId: getApp().globalData.appId
    }
    common.invokeAPI(api.ApiRootUrl_Content + 'Recommend/GetRecommend', postData,
      {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            res.d.Photo = common.formatImgUrl(res.d.Photo, 750, 200, 1, 80, 'jpg')
            res.d.ResUrlModelList.forEach((item) => {
              var imgUrl = common.formatImgUrl(item.Photo, 750, 200, 1, 80, 'jpg')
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
    let shareUrl = this.shareUrl;
    let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : getApp().globalData.jifen + "换礼"
    let photo = this.data.shareData && this.data.shareData.Photo ? this.data.shareData.Photo : ''
    return {
      title: title,
      path: shareUrl,
      imageUrl: photo,
    }
  },
  onShareTimeline: function () {
    let title = this.data.shareData && this.data.shareData.Title ? this.data.shareData.Title : getApp().globalData.jifen + "换礼"
    return {
      title: title,
    }
  },

}))