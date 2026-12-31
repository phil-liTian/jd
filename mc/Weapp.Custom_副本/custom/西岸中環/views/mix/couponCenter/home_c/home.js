const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const api = require('../../../../utils/config/api.js')
const app = getApp()
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    tabData: [{
      title: '我的礼券',
      select: false,
      url: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/index`,
    }, {
      title: '礼券中心',
      select: true,
      url: `${getApp().globalData.domain}a/cougethub/${getApp().globalData.mallId}/home`,
    }],
    categories: [{ id: 0, name: '全部' }],
    indexNum: 0,
    pageSize: 10,
    pageIndex: 1,
    loadmsg: '加载中',
    dataNone: 'none',
    _loadlist: true, // 是否加载列表，如果列表已到达尾部，不需要再加载
    loading: false,// 加载状态
    listdata: [],
    customQuanData: {},
    sortData: [
      {
        tit: '筛选条件',
        type: 'cate',
        tag: [{ Name: '代金券', type: '1', selected: false },
        { Name: '折扣券', type: '2', selected: false },
        { Name: '兑换券', type: '3', selected: false },
        { Name: '优惠券', type: '4', selected: false },
        { Name: '停车券', type: '5', selected: false },
          // { Name: '团购券', type: '6', selected: false },
          // { Name: '入场券', type: '7', selected: false }
        ],
      },
      {
        tit: '排序规则',
        type: 'sort',
        tag: [{ Name: '综合排序', type: '1', selected: false },
        { Name: '即将过期', type: '4', selected: false },
        { Name: '最新上架', type: '2', selected: false },
        { Name: '人气最高', type: '3', selected: false },
        ],
      },
    ],
    isShow: true,
    sortType: 0,
    tagId: 0,
    scrollLeft: 0,
    cvrTypeList: [],
    // 顶部分类导航
    navBarData: [{
      type: 'cate',
      title: '筛选条件',
      defaultTitle: '筛选条件',
      iconName: 'Siconv2-allpos',
      eventName: 'getCateData',
      selected: false,
    }, {
      type: 'sort',
      title: '默认排序',
      defaultTitle: '默认排序',
      iconName: 'Siconv2-sort',
      eventName: 'getSortData',
      selected: false,
    }],
    selectedData: {},
    toastData: {},
    hiddenCateBox: true,
    windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44 + 90 + 76),
    setTingData: {
      projectName: '领券中心',
      indexPosterImg: 'https://i1.mallcoo.cn/sp_mall/69r5be9f-1579-4a8b-86bc-66d5b00a313a.jpg',
      shareTitle: '领券中心',
      sharePosterImg: common.formatImgUrl('https://i1.mallcoo.cn/sp_mall/69r5be9f-1579-4a8b-86bc-66d5b00a313a.jpg', 500, 400, 1, 100, '_raw'),
    }, // 高级配置数据
    captchkeyData: {
      isShow: false,
      captch: '',
      captchkey: '',
      inputText: '',
      itemData: '',
      title: '输入验证码',
    },

    // 添加券弹窗是否显示
    addCouponPopIsShow: false,
    // 添加券弹窗表单校验是否通过
    addCouponPopFormValidateIsPass: true,
    // 添加券弹窗表单校验失败文案
    addCouponPopFormValidateFailText: '',
    // 券码输入框的值
    couponCodeValue: '',
    // 券码输入框是否聚焦
    couponCodeIsFocus: false,
    // 确认添加按钮是否禁用
    confirmAddBtnDisabled: true,
    // 确认添加按钮是否loading状态
    confirmAddBtnLoading: false,
    // 页面路径中券码参数code
    code: null,

    // 列表展示的搜索关键字
    listShowSearchKeyword: '',
    // 真实调接口的搜索关键字
    asyncSearchKeyword: '',
    // 搜索面板是否显示
    searchPanelIsShow: false,
    // 导航栏相关
    statusBarHeight: getApp().globalData.statusBarHeight,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    // 搜索面板中输入框是否聚焦
    searchInputFocus: false,
    // 券历史搜索
    couponHistorySearch: [],
  },
  // 图形验证码
  CaptchTextarea: function (e) {
    let self = this
    var msg = e.detail.value
    self.setData({
      ['captchkeyData.inputText']: msg,
    })
  },
  cancel: function () {
    let self = this
    self.setData({
      captchkeyData: {
        isShow: false,
        captch: '',
        captchkey: '',
        inputText: '',
        itemData: {},
        title:'请输入验证码',
      },
    })
  },
  confirm: function (e) {
    let self = this
    self.setData({
      ['captchkeyData.isShow']: false,
    })
    self.handleSubmitFn(self.data.captchkeyData.itemData)

  },
  refreshCaptch: function () {
    var self = this
    var postData = {
      MallId: getApp().globalData.mallId,
      type: 2,
      Scene: 7,
      width: 60,
      Height: 30,
    }
    common.invokeAPI(`${api.ApiRootUrl_User}GraphicVcode/Get`, postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          self.setData({
            ['captchkeyData.captchkey']: res.d.Keyword,
            ['captchkeyData.captch']: res.d.Image,
          })
        }
      },
    })
  },
  selectTag: function (e) {
    let self = this
    let nowIndex = e.currentTarget.dataset.index
    let cvrArray = []
    self.data.selectedData.tag.forEach((item, index) => {
      if (self.data.selectedData.type == 'cate') {
        if (nowIndex == index) {
          item.selected = !item.selected
        }
        if (item.selected) {
          cvrArray.push(item.type)
        }
      } else {
        if (nowIndex == index) {
          item.selected = true
        } else {
          item.selected = false
        }
      }
    })
    self.setData({
      selectedData: self.data.selectedData,
    })
    if (self.data.selectedData.type == 'cate') {
      self.setData({
        cvrTypeList: cvrArray,
      })
    } else {
      self.data.navBarData[1].title = self.data.selectedData.tag[nowIndex].Name
      self.setData({
        navBarData: self.data.navBarData,
        sortType: self.data.selectedData.tag[nowIndex].type,
        hiddenCateBox: true,
        pageIndex: 1,
        loadmsg: '加载中',
        dataNone: 'none',
        _loadlist: true, // 是否加载列表，如果列表已到达尾部，不需要再加载
        loading: false,// 加载状态
        listdata: [], // 清空列表
        customQuanData: {},
      })
      self.getList(true)
    }
  },
  resetSort: function () {
    let self = this
    self.data.sortData[0].tag.forEach((item) => {
      item.selected = false
    })
    self.setData({
      selectedData: self.data.selectedData,
      cvrTypeList: [],
    })
  },

  sureSort: function () {
    let self = this
    let cvrArray = []
    self.data.sortData[0].tag.forEach((item) => {
      item.selected ? cvrArray.push(item.type) : ''
    })
    self.setData({
      cvrTypeList: cvrArray,
      hiddenCateBox: true,
      pageIndex: 1,
      loadmsg: '加载中',
      dataNone: 'none',
      _loadlist: true, // 是否加载列表，如果列表已到达尾部，不需要再加载
      loading: false,// 加载状态
      listdata: [],// 清空列表
      customQuanData: {},

    })
    self.getList(true)
  },

  // 点击遮罩
  resetBoxStatus: function () {
    this.setData({
      hiddenCateBox: true,
    })
  },
  selectedNavMenu: function (e) {
    let self = this
    var data = []
    var type = e.currentTarget.dataset.type
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == type) {
        item.selected = true
        self.setData({
          selectedData: type == 'cate' ? self.data.sortData[0] : self.data.sortData[1],
          hiddenCateBox: false,
        })
      } else {
        item.selected = false
      }
    })
    data = this.data.navBarData
    this.setData({
      navBarData: data,
    })


  },
  // 展开导航菜单
  toggletab: function (e) {
    this.setData({
      isShow: !this.data.isShow,
      hiddenCateBox: true,
    })

  },
  toggletabitem: function (e) {
    this.setData({
      isShow: false,
    })
    this.checkviolation({ currentTarget: { dataset: { index: e.currentTarget.dataset.index } } })
  },
  checkviolation: function (e) {
    var that = this
    var index = e.currentTarget.dataset.index
    let tagId = this.data.categories[index].id
    that.setData({
      indexNum: index,
      tagId: tagId,
      pageIndex: 1,
      loadmsg: '加载中',
      dataNone: 'none',
      _loadlist: true, // 是否加载列表，如果列表已到达尾部，不需要再加载
      loading: false,// 加载状态
      listdata: [], // 清空列表
      customQuanData: {},
      toastData: {},
    })
    this.getList(true)
    if (index >= 3) {
      this.setData({
        scrollLeft: 300,
      })
    } else {
      this.setData({
        scrollLeft: 0,
      })
    }
  },
  // 券弹框
  showQuanToast: function (e) {
    let clickdata = e.detail
    clickdata.quanExtData.isShowGetCouponBtn = true
    this.setData({
      toastData: clickdata,
    })
  },
  loadMore: function () {
    // console.log("loadMore");
    this.getList(false)
  },
  closeReceivePop: function () {
    this.setData({
      isReceivePop: false,
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      couponHistorySearch: JSON.parse(wx.getStorageSync('recieveCouponHistorySearch') || '[]'),
    })
    this.getList(true)
    this.getTagList()
    this.getSet()

    this.setData({
      code: options.code,
    })
    // 如果路径中带有code参数，则自动带入并打开添加券弹窗
    if (options.code) {
      this.setData({
        addCouponPopIsShow: true,
        couponCodeValue: options.code,
        couponCodeIsFocus: true,
      })
      this.handleInputCoupon({
        detail: {
          value: options.code,
        },
      })
    }
  },
  getSet: function () {
    let self = this
    var postData = {
      mallId: getApp().globalData.mallId,

    }
    var url = `${api.ApiRootUrl_Cougethub}advancesetting/get`
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (!!res.d && !!res.d.data) {
          if (!common.isNullOrEmpty(res.d.data.indexPosterImg)) {
            res.d.data.indexPosterImg = common.formatImgUrl(res.d.data.indexPosterImg, 686, 200, 1, 100, '_raw')
          } else {
            res.d.data.indexPosterImg = 'https://i1.mallcoo.cn/sp_mall/69r5be9f-1579-4a8b-86bc-66d5b00a313a.jpg'
          }
          res.d.data.projectName = common.isNullOrEmpty(res.d.data.projectName) ? '领券中心' : res.d.data.projectName
          res.d.data.shareTitle = common.isNullOrEmpty(res.d.data.shareTitle) ? res.d.data.projectName : res.d.data.shareTitle
          res.d.data.sharePosterImg = common.isNullOrEmpty(res.d.data.sharePosterImg) ? common.formatImgUrl(res.d.data.indexPosterImg, 500, 400, 1, 100, '_raw') : common.formatImgUrl(res.d.data.sharePosterImg, 500, 400, 1, 100, '_raw')
          self.setData({
            setTingData: res.d.data,
          })
        }
      },
      errorCallback: function (res) {

      },
    })

  },
  // 获取标签
  getTagList: function () {
    let self = this
    var postData = {
      mallId: getApp().globalData.mallId,
      pageIndex: self.data.pageIndex,
      pageSize: self.data.pageSize,
      sortType: self.data.sortType,
      tagId: self.data.tagId,
      cvrTypeList: self.data.cvrTypeList,
    }
    var url = `${api.ApiRootUrl_Cougethub}tag/getAll`
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (res.m == 1 && !!res.d && !!res.d.data && !!res.d.data.tagList && res.d.data.tagList.length > 0) {
          self.setData({
            categories: self.data.categories.concat(res.d.data.tagList),
          })
        }
      },
      errorCallback: function (res) {

      },
    })
  },
  getList: function (first) { // first:是否初次加载
    let self = this
    if (!this.data._loadlist) {
      return
    }
    var postData = {
      mallId: getApp().globalData.mallId,
      pageIndex: self.data.pageIndex,
      pageSize: self.data.pageSize,
      sortType: self.data.sortType,
      tagId: self.data.tagId,
      cvrTypeList: self.data.cvrTypeList,
      key: self.data.asyncSearchKeyword,
    }
    this.setData({
      loading: true,
    })
    var url = `${api.ApiRootUrl_Cougethub}rule/getList`
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        var list = null// 订单List
        if (res.m == 1 && res.d != null && res.d.bizCode == 1) {

          if (res.d.data == null || res.d.data.ruleList.length < 1) {
            let loadmsg
            let dataNone = 'none'
            if (first) {
              loadmsg = ''
              dataNone = 'display'
            } else {
              loadmsg = '以上为全部'
            }
            self.setData({
              _loadlist: false,
              loadmsg: loadmsg,
              dataNone: dataNone,
            })
          } else {
            list = res.d.data.ruleList
            let loadmsg
            let dataNone = 'none'
            if (list.length == 0) {
              if (first) {
                loadmsg = ''
                dataNone = 'display'
              } else {
                loadmsg = '以上为全部'
              }
              self.setData({
                loadmsg: loadmsg,
                dataNone: dataNone,
              })
            } else {
              if (list.length < self.data.pageSize) {
                self.setData({
                  _loadlist: false,
                  loadmsg: '以上为全部',
                })
              }
              self.handel(list)
              self.data.pageIndex += 1
            }
          }
          self.setData({
            loading: false,
            pageIndex: self.data.pageIndex,
          })
        } else {
          self.setData({
            loadmsg: '',
            dataNone: 'display',
          })
        }
      },
      errorCallback: function (err) {
        common.showToast(err?.e)
        self.setData({
          loadmsg: '',
          dataNone: 'display',
        })
      },
    })

  },
  handel: function (data) {
    let self = this
    var list = self.data.listdata
    var itemlist = data
    itemlist.forEach((item) => {
      item.title = '立即领取'
      item.disabled = false
      if (item.noQuate) {
        item.title = '今日已领完'
        item.disabled = true
      }
      if (item.noStock) {
        item.title = '已领完'
        item.disabled = true
      }
      if (item.rightLimit && (!item.noQuate && !item.noStock)) {
        item.title = '会员专享领取'
      }
      list.push({
        ID: item.putInId,
        showCustomText: true,
        quanExtData: { text: item.title, disabled: item.disabled, id: item.id, openHighVerify: item.openHighVerify },
      })
    })
    self.setData({
      listdata: list,
      customQuanData: { quanList: list },
    })

  },

  clickReceive: function (e) {
    let self = this
    let item = e.detail
    // let item = this.data.listdata[index];
    if (item.disabled) {
      return
    }
    self.setData({
      ['captchkeyData.itemData']: item,
    })
    if (item.openHighVerify) {
      self.setData({
        ['captchkeyData.isShow']: true,
      })
      self.refreshCaptch()
      return
    }
    self.handleSubmitFn(item)

  },
  handleSubmitFn (item) {
    let self = this
    let ruleID = item.id
    let postData = {
      mallId: getApp().globalData.mallId,
      ruleId: ruleID,
      graphicVCode: self.data.captchkeyData.inputText,
      keyWord: self.data.captchkeyData.captchkey,
      graphicType: 2,
      scene: 7,
    }
    var url = `${api.ApiRootUrl_Cougethub}order/submit`
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        self.setData({
          ['captchkeyData.inputText']: '',
          ['captchkeyData.captchkey']: '',
        })
        if (res?.m == 1 && res?.d?.bizCode === 1) {
          self.setData({
            isReceivePop: true,
          })
          self.setData({
            pageIndex: 1,
            loadmsg: '加载中',
            dataNone: 'none',
            _loadlist: true, // 是否加载列表，如果列表已到达尾部，不需要再加载
            loading: false,// 加载状态
            listdata: [], // 清空列表
            customQuanData: {},
          })
          self.getList(true)
        } else if (res?.d.bizCode === 9) {
          // 没有输入验证码
          self.setData({
            ['captchkeyData.isShow']: true,
          })
          self.refreshCaptch()
        } else if (res?.d.bizCode === 10) {
          // 验证码错误
          self.setData({
            ['captchkeyData.isShow']: true,
            ['captchkeyData.title']: '验证码输入错误，请重新输入',
          })
          self.refreshCaptch()
        } else {
          common.showToast(res.d.msg)
        }
      },
      errorCallback (res) {
        self.setData({
          ['captchkeyData.inputText']: '',
          ['captchkeyData.captchkey']: '',
        })
        common.showToast(res.e)
      },
    })
  },
  // 获取券类型简称
  GetCouponTypeName: function (couponType) {
    let className = ''
    let name = ''
    switch (couponType) {
      case 1:
        className = 'ptag-2'// 代
        name = '代金券'
        break
      case 2:
        className = 'ptag-3'// 折
        name = '折扣券'
        break
      case 3:
        className = 'ptag-1'// 兑
        name = '兑换券'
        break
      case 4:
        className = 'ptag-5'// 惠
        name = '优惠券'
        break
      case 5:
        className = 'ptag-6'// 停
        name = '停车券'
        break
      case 7:
        className = 'ptag-4'// 入
        name = '入场券'
        break
    }
    return { className: className, typeName: name }
  },

  // 领取记录
  recordsBtn: function () {
    let self = this
    self.setData({
      isReceivePop: false,
    })
    let url = `${this.domain}a/hui/${getApp().globalData.mallId}/promotion/prizelist?pageType=couponCenter`
    common.goRoutePage(url)
  },

  // 添加券按钮
  handleOpenAddCouponPop () {
    this.setData({
      addCouponPopIsShow: true,
    })
  },

  // 监听添加券弹窗中表单输入事件
  handleInputCoupon (e) {
    const val = e.detail.value.replace(/-/g, '')
    if (val) {
      this.setData({
        confirmAddBtnDisabled: false,
      })
      if (val.indexOf('MQM') === 0) {
        const valArr = val.split('')
        let valStr = ''
        for (let i = 0; i < valArr.length; i++) {
          if ((i + 1) % 4 === 0 && i + 1 !== valArr.length) {
            valStr += `${valArr[i]}-`
          } else {
            valStr += valArr[i]
          }
        }
        this.setData({
          couponCodeValue: valStr,
        })
      } else {
        this.setData({
          couponCodeValue: val,
        })
      }
    } else {
      this.setData({
        couponCodeValue: '',
        confirmAddBtnDisabled: true,
      })
    }
  },

  // 添加券弹窗中清除按钮
  handleClearInput () {
    this.setData({
      couponCodeValue: '',
      couponCodeIsFocus: true,
    })
    this.handleInputCoupon({
      detail: {
        value: '',
      },
    })
  },

  // 添加券弹窗中扫一扫按钮
  handleScan () {
    const that = this
    common.scanQRCode((res) => {
      let content = ''
      if (res.result.indexOf('code=') !== -1) { // 结果为可扫码券码
        content = res.result.split('code=')[1]
      } else { // 结果为券码
        content = res.result
      }
      that.setData({
        couponCodeValue: content,
        couponCodeIsFocus: true,
      })
      that.handleInputCoupon({
        detail: {
          value: content,
        },
      })
    })
  },

  // 添加券弹窗中放弃按钮
  handleCloseAddCouponPop () {
    this.setData({
      addCouponPopIsShow: false,
      addCouponPopFormValidateIsPass: true,
      addCouponPopFormValidateFailText: '',
    })
    this.handleClearInput()
  },

  // 添加券弹窗中确认添加按钮
  handleConfirmAdd () {
    if (this.data.confirmAddBtnLoading) {
      return
    }
    this.setData({
      confirmAddBtnLoading: true,
    })
    let postData = {}, that = this, index = that.data
    postData.Code = index.couponCodeValue.replace(/-/g, '') // 去掉"-"后的值才是真正的提交券码
    postData.MallID = getApp().globalData.mallId
    common.invokeAPI(`${app.globalData.domain}api/couponcodeexport/codeexchange/exchange`, postData, {
      successCallback: function (res) {
        that.setData({
          confirmAddBtnLoading: false,
        })
        if (res.m === 1 && res.d.bizCode === 1) {
          // 添加成功
          that.handleCloseAddCouponPop()
          const url = `${this.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/index`
          common.goRoutePage(url)
        } else {
          // 添加失败
          that.setData({
            addCouponPopFormValidateIsPass: false,
            addCouponPopFormValidateFailText: res.d.msg,
          })
        }
      },
    })
  },

  // 点击搜索栏
  handleSearchPanelOpen () {
    this.setData({
      searchPanelIsShow: true,
      searchInputFocus: true,
      asyncSearchKeyword: this.data.listShowSearchKeyword,
    })
  },

  // 点击搜索栏清除按钮
  handleSearchKeywordDel () {
    const that = this
    this.setData({
      asyncSearchKeyword: '',
    }, function () {
      that.handleSearchPanelConfirm()
    })
  },

  // 搜索面板返回按钮
  handleSearchPanelClose () {
    this.setData({
      searchPanelIsShow: false,
    })
  },

  // 搜索面板触发input
  handleSearchPanelInput (e) {
    const { value } = e.detail
    this.setData({
      asyncSearchKeyword: value.replace(/(^\s*)|(\s*$)/g, ''),
    })
  },

  // 搜索面板触发搜索
  handleSearchPanelConfirm () {
    this.setData({
      listShowSearchKeyword: this.data.asyncSearchKeyword,
      searchPanelIsShow: false,
    })
    this.setData({
      pageIndex: 1,
      loadmsg: '加载中',
      dataNone: 'none',
      _loadlist: true, // 是否加载列表，如果列表已到达尾部，不需要再加载
      loading: false,// 加载状态
      listdata: [], // 清空列表
      customQuanData: {},
    })
    this.getList(true)
    // 缓存历史搜索
    if (this.data.asyncSearchKeyword) {
      this.data.couponHistorySearch.forEach((item, index) => {
        if (item === this.data.asyncSearchKeyword) {
          this.data.couponHistorySearch.splice(index, 1)
        }
      })
      this.data.couponHistorySearch.unshift(this.data.asyncSearchKeyword)
      this.data.couponHistorySearch = this.data.couponHistorySearch.slice(0, 5)
      this.setData({
        couponHistorySearch: this.data.couponHistorySearch,
      })
      wx.setStorageSync('recieveCouponHistorySearch', JSON.stringify(this.data.couponHistorySearch))
    }
  },

  // 搜索面板触发历史关键词搜索
  handleSearchPanelHistoryItem (e) {
    const that = this
    const { keyword } = e.target.dataset
    this.setData({
      asyncSearchKeyword: keyword,
    }, function () {
      that.handleSearchPanelConfirm()
    })
  },

  // 搜索面板触发历史关键词清空
  handleSearchPanelHistoryDel () {
    this.data.couponHistorySearch = []
    this.setData({
      couponHistorySearch: this.data.couponHistorySearch,
    })
    wx.setStorageSync('recieveCouponHistorySearch', JSON.stringify(this.data.couponHistorySearch))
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

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    let self = this
    return {
      title: self.data.setTingData.shareTitle,
      path: self.shareUrl,
      imageUrl: self.data.setTingData.sharePosterImg,
    }
  },
}))