const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js');
const api = require('../../../../utils/config/api.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    searchInput: '',
    searchKeyword: '',
    headerOpaque: false,
    toolbarSticky: false,
    toolbarHeadGap: 30,
    filterMaskTop: 0,
    viewportWidth: 375,
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    pageSize: 10,
    pageIndex: 1,
    loadmsg: "加载中",
    dataNone: "none",
    _loadlist: true, //是否加载列表，如果列表已到达尾部，不需要再加载
    loading: false,//加载状态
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
        ]
      },
      {
        tit: '排序规则',
        type: 'sort',
        tag: [{ Name: '综合排序', type: '1', selected: false },
        { Name: '即将过期', type: '4', selected: false },
        { Name: '最新上架', type: '2', selected: false },
        { Name: '人气最高', type: '3', selected: false },
        ]
      },
    ],
    sortType: 0,
    tagId: 0,
    cvrTypeList: [],
    //顶部分类导航
    navBarData: [{
      type: 'cate',
      title: '筛选条件',
      defaultTitle: '筛选条件',
      iconName: 'Siconv2-allpos',
      eventName: 'getCateData',
      selected: false
    }, {
      type: 'sort',
      title: '默认排序',
      defaultTitle: '默认排序',
      iconName: 'Siconv2-sort',
      eventName: 'getSortData',
      selected: false
    }],
    selectedData: {},
    toastData: {},
    hiddenCateBox: true,
    windowHeight: getApp().globalData.windowHeight,
    setTingData: {
      projectName: '领券中心',
      indexPosterImg: 'https://i1.mallcoo.cn/sp_mall/69r5be9f-1579-4a8b-86bc-66d5b00a313a.jpg',
      shareTitle: '领券中心',
      sharePosterImg: common.formatImgUrl('https://i1.mallcoo.cn/sp_mall/69r5be9f-1579-4a8b-86bc-66d5b00a313a.jpg', 500, 400, 1, 100, '_raw')
    }, //高级配置数据
    captchkeyData: {
      isShow: false,
      captch: '',
      captchkey: '',
      inputText: '',
      itemData: '',
      title: '输入验证码',
    },
    hiddenLimitBox: false,
    limittext: '',
  },
  //图形验证码
  CaptchTextarea: function (e) {
    let self = this;
    var msg = e.detail.value;
    self.setData({
      ['captchkeyData.inputText']: msg
    });
  },
  cancel: function () {
    let self = this;
    self.setData({
      captchkeyData: {
        isShow: false,
        captch: '',
        captchkey: '',
        inputText: '',
        itemData: {},
        title:'请输入验证码'
      }
    });
  },
  confirm: function (e) {
    let self = this;
    self.setData({
      ['captchkeyData.isShow']: false,
    });
    self.handleSubmitFn(self.data.captchkeyData.itemData);

  },
  refreshCaptch: function () {
    var self = this;
    var postData = {
      MallId: getApp().globalData.mallId,
      type: 2,
      Scene: 7,
      width: 60,
      Height: 30
    };
    common.invokeAPI(api.ApiRootUrl_User + "GraphicVcode/Get", postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          self.setData({
            ['captchkeyData.captchkey']: res.d.Keyword,
            ['captchkeyData.captch']: res.d.Image,
          });
        }
      }
    });
  },
  selectTag: function (e) {
    let self = this;
    let nowIndex = e.currentTarget.dataset.index;
    let cvrArray = [];
    self.data.selectedData.tag.forEach((item, index) => {
      if (self.data.selectedData.type == "cate") {
        if (nowIndex == index) {
          item.selected = !item.selected
        }
        if (item.selected) {
          cvrArray.push(item.type);
        }
      } else {
        if (nowIndex == index) {
          item.selected = true;
        } else {
          item.selected = false
        }
      }
    })
    self.setData({
      selectedData: self.data.selectedData,
    })
    if (self.data.selectedData.type == "cate") {
      self.setData({
        cvrTypeList: cvrArray
      })
    } else {
      self.data.navBarData[1].title = self.data.selectedData.tag[nowIndex].Name;
      self.setData({
        navBarData: self.data.navBarData,
        sortType: self.data.selectedData.tag[nowIndex].type,
        hiddenCateBox: true,
        pageIndex: 1,
        loadmsg: "加载中",
        dataNone: "none",
        _loadlist: true, //是否加载列表，如果列表已到达尾部，不需要再加载
        loading: false,//加载状态
        listdata: [], //清空列表
        customQuanData: {},
      })
      self.getList(true);
    }
  },
  resetSort: function () {
    let self = this;
    self.data.sortData[0].tag.forEach((item) => {
      item.selected = false
    })
    self.setData({
      selectedData: self.data.selectedData,
      cvrTypeList: []
    })
  },

  sureSort: function () {
    let self = this;
    let cvrArray = [];
    self.data.sortData[0].tag.forEach((item) => {
      item.selected ? cvrArray.push(item.type) : ''
    })
    self.setData({
      cvrTypeList: cvrArray,
      hiddenCateBox: true,
      pageIndex: 1,
      loadmsg: "加载中",
      dataNone: "none",
      _loadlist: true, //是否加载列表，如果列表已到达尾部，不需要再加载
      loading: false,//加载状态
      listdata: [],//清空列表
      customQuanData: {},

    });
    self.getList(true);
  },

  // 点击遮罩
  resetBoxStatus: function () {
    this.setData({
      hiddenCateBox: true,
    })
  },
  selectedNavMenu: function (e) {
    this.updateFilterMaskTop()
    let self = this;
    var data = [];
    var type = e.currentTarget.dataset.type;
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == type) {
        item.selected = true;
        self.setData({
          selectedData: type == 'cate' ? self.data.sortData[0] : self.data.sortData[1],
          hiddenCateBox: false
        })
      } else {
        item.selected = false;
      }
    })
    data = this.data.navBarData;
    this.setData({
      navBarData: data,
    })


  },
  // 券弹框
  showQuanToast: function (e) {
    let clickdata = e.detail
    clickdata.quanExtData.isShowGetCouponBtn = true
    this.setData({
      toastData: clickdata
    })
  },
  loadMore: function () {
    //console.log("loadMore");
    this.getList(false);
  },
  closeReceivePop: function () {
    this.setData({
      isReceivePop: false
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    const systemInfo = wx.getSystemInfoSync()
    this.setData({ windowHeight: systemInfo.windowHeight, viewportWidth: systemInfo.windowWidth })
    this.getList(true);
    this.getSet();
  },
  handleSearchInput(e) {
    this.setData({ searchInput: e.detail.value })
  },
  handleSearchConfirm() {
    this.setData({
      searchKeyword: this.data.searchInput.trim(),
      hiddenCateBox: true,
      pageIndex: 1,
      loadmsg: '加载中',
      dataNone: 'none',
      _loadlist: true,
      loading: false,
      listdata: [],
      customQuanData: {},
    })
    this.getList(true)
  },
  handleSearchClear() {
    this.setData({ searchInput: '' })
    this.handleSearchConfirm()
  },
  handlePageScroll(e) {
    const headerOpaque = e.detail.scrollTop >= 660 * this.data.viewportWidth / 750 - this.data.navigationBarHeight
    const toolbarSticky = e.detail.scrollTop >= (660 + 72 - this.data.toolbarHeadGap) * this.data.viewportWidth / 750 - this.data.navigationBarHeight
    if (headerOpaque !== this.data.headerOpaque || toolbarSticky !== this.data.toolbarSticky) {
      this.setData({ headerOpaque, toolbarSticky })
    }
    if (!this.data.hiddenCateBox) this.updateFilterMaskTop()
  },
  updateFilterMaskTop() {
    this.createSelectorQuery().select('.coupon-controls').boundingClientRect(res => {
      if (res) this.setData({ filterMaskTop: Math.max(0, res.bottom) })
    }).exec()
  },
  getSet: function () {
    let self = this;
    var postData = {
      mallId: getApp().globalData.mallId,

    };
    var url = api.ApiRootUrl_Cougethub + 'advancesetting/get';
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (!!res.d && !!res.d.data) {
          if (!common.isNullOrEmpty(res.d.data.indexPosterImg)) {
            res.d.data.indexPosterImg = common.formatImgUrl(res.d.data.indexPosterImg, 750, 660, 3, 100, '_raw')
          } else {
            res.d.data.indexPosterImg = 'https://i1.mallcoo.cn/sp_mall/69r5be9f-1579-4a8b-86bc-66d5b00a313a.jpg'
          }
          res.d.data.projectName = common.isNullOrEmpty(res.d.data.projectName) ? "领券中心" : res.d.data.projectName;
          res.d.data.shareTitle = common.isNullOrEmpty(res.d.data.shareTitle) ? res.d.data.projectName : res.d.data.shareTitle
          res.d.data.sharePosterImg = common.isNullOrEmpty(res.d.data.sharePosterImg) ? common.formatImgUrl(res.d.data.indexPosterImg, 500, 400, 1, 100, '_raw') : common.formatImgUrl(res.d.data.sharePosterImg, 500, 400, 1, 100, '_raw')
          self.setData({
            setTingData: res.d.data
          })
        }
      },
      errorCallback: function (res) {

      }
    })

  },
  getList: function (first) { //first:是否初次加载
    let self = this;
    if (!this.data._loadlist || (!first && this.data.loading)) {
      return
    }
    const requestId = this._listRequestId = (this._listRequestId || 0) + 1
    var postData = {
      mallId: getApp().globalData.mallId,
      pageIndex: self.data.pageIndex,
      pageSize: self.data.pageSize,
      sortType: self.data.sortType,
      tagId: self.data.tagId,
      cvrTypeList: self.data.cvrTypeList,
      key: self.data.searchKeyword,
    };
    this.setData({
      loading: true
    });
    var url = api.ApiRootUrl_Cougethub + 'rule/getList'
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (requestId !== self._listRequestId) return
        var list = null;//订单List
        if (res.m == 1 && res.d != null && res.d.bizCode == 1) {

          if (res.d.data == null || res.d.data.ruleList.length < 1) {
            let loadmsg;
            let dataNone = "none";
            if (first) {
              loadmsg = "";
              dataNone = "display";
            } else {
              loadmsg = "以上为全部";
            }
            self.setData({
              _loadlist: false,
              loadmsg: loadmsg,
              dataNone: dataNone
            })
          } else {
            list = res.d.data.ruleList;
            let loadmsg;
            let dataNone = "none";
            if (list.length == 0) {
              if (first) {
                loadmsg = "";
                dataNone = "display";
              } else {
                loadmsg = "以上为全部";
              }
              self.setData({
                loadmsg: loadmsg,
                dataNone: dataNone,
              })
            } else {
              if (list.length < self.data.pageSize) {
                self.setData({
                  _loadlist: false,
                  loadmsg: "以上为全部",
                })
              }
              self.handel(list);
              self.data.pageIndex += 1;
            }
          }
          self.setData({
            loading: false,
            pageIndex: self.data.pageIndex,
          })
        } else {
          self.setData({
            loading: false,
            loadmsg: '',
            dataNone: "display",
          })
        }
      },
      errorCallback: function (err) {
        if (requestId !== self._listRequestId) return
        common.showToast(err?.e);
        self.setData({
          loading: false,
          loadmsg: '',
          dataNone: "display",
        })
      }
    })

  },
  handel: function (data) {
    let self = this;
    var list = self.data.listdata;
    var itemlist = data;
    itemlist.forEach((item) => {
      item.title = "立即领取";
      item.disabled = false;
      if (item.noQuate) {
        item.title = "今日已领完"
        item.disabled = true
      }
      if (item.noStock) {
        item.title = "已领完"
        item.disabled = true
      }
      if (item.rightLimit && (!item.noQuate && !item.noStock)) {
        item.title = "会员专享领取"
      }
      list.push({
        ID: item.putInId,
        showCustomText: true,
        cvrName: item.cvrName,
        startTime: item.startTime,
        endTime: item.endTime,
        quanExtData: { text: item.title, disabled: item.disabled, id: item.id, openHighVerify: item.openHighVerify }
      });
    })
    self.setData({
      listdata: list,
      customQuanData: { quanList: list }
    })

  },

  clickReceive: function (e) {
    let self = this;
    let item = e.detail;
    // let item = this.data.listdata[index];
    if (item.disabled) {
      return
    }
    self.setData({
      ['captchkeyData.itemData']: item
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
  handleSubmitFn(item) {
    let self = this;
    let ruleID = item.id;
    let postData = {
      mallId: getApp().globalData.mallId,
      ruleId: ruleID,
      graphicVCode: self.data.captchkeyData.inputText,
      keyWord: self.data.captchkeyData.captchkey,
      graphicType: 2,
      scene: 7,
    }
    var url = api.ApiRootUrl_Cougethub + 'order/submit'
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
            loadmsg: "加载中",
            dataNone: "none",
            _loadlist: true, //是否加载列表，如果列表已到达尾部，不需要再加载
            loading: false,//加载状态
            listdata: [], //清空列表
            customQuanData: {}
          })
          self.getList(true)
        } else if (res?.d.bizCode === 9) {
          //没有输入验证码
          self.setData({
            ['captchkeyData.isShow']: true
          })
          self.refreshCaptch()
        } else if (res?.d.bizCode === 10) {
          //验证码错误
          self.setData({
            ['captchkeyData.isShow']: true,
            ['captchkeyData.title']: '验证码输入错误，请重新输入'
          })
          self.refreshCaptch()
        } else if(res?.d.bizCode === 11) {
          self.setData({
            hiddenLimitBox: true,
            limittext: res.d.msg
          })
        } else {
          common.showToast(res.d.msg)
        }
      },
      errorCallback(res) {
        self.setData({
          ['captchkeyData.inputText']: '',
          ['captchkeyData.captchkey']: '',
        })
        common.showToast(res.e)
      }
    })
  },
  handleCloseLimit() {
    this.setData({
      hiddenLimitBox: false,
      limittext: ''
    })
  },
  //获取券类型简称
  GetCouponTypeName: function (couponType) {
    let className = '';
    let name = '';
    switch (couponType) {
      case 1:
        className = "ptag-2";//代
        name = "代金券";
        break;
      case 2:
        className = "ptag-3";//折
        name = "折扣券";
        break;
      case 3:
        className = "ptag-1";//兑
        name = "兑换券";
        break;
      case 4:
        className = "ptag-5";//惠
        name = "优惠券";
        break;
      case 5:
        className = "ptag-6";//停
        name = "停车券";
        break;
      case 7:
        className = "ptag-4";//入
        name = "入场券";
        break;
    }
    return { className: className, typeName: name }
  },

  //领取记录
  recordsBtn: function () {
    let self = this;
    self.setData({
      isReceivePop: false
    })
    let url = `${this.domain}a/hui/${getApp().globalData.mallId}/promotion/prizelist?pageType=couponCenter`;
    common.goRoutePage(url)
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
    let self = this;
    return {
      title: self.data.setTingData.shareTitle,
      path: self.shareUrl,
      imageUrl: self.data.setTingData.sharePosterImg
    }
  }
}))
