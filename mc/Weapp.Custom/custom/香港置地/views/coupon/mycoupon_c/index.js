const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const CUtil = require('../utils/CUtil.js')
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    pageIndex: 1,
    tabData: [{
      title: '我的礼券',
      select: true,
      url: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/index`,
    }, {
      title: '领券',
      select: false,
      url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=2`,
    }],
    cuponTabsData:
      [
        {
          name: '未使用',
          state: 1,
        },
        {
          name: '已使用',
          state: -3,
        },
        {
          name: '已过期',
          state: 3,
        },
      ],
    currentTab: '0',
    cuponTypeList: [
      {
        name: '全部',
        val: 0,
      }, {
        name: '代金券',
        val: 1,
      }, {
        name: '折扣券',
        val: 2,
      }, {
        name: '兑换券',
        val: 3,
      }, {
        name: '优惠券',
        val: 4,
      }, {
        name: '停车券',
        val: 5,
      }, {
        name: '入场券',
        val: 7,
      },
    ],
    currentTypeItem: {
      name: '全部',
      val: 0,
    },
    indexNum: 0,
    scrollLeft: 0,

    // 最近领取/即将到期
    couponTimeData: [
      {
        name: '最近领取',
        time: 1,
      },
      {
        name: '即将到期',
        time: 3,
      },
    ],
    currentTime: '0',

    checkTypeItem: {},
    showTypePicker: true,

    // cuponTypes: ['所有券', '代金券', '折扣券', '兑换券', '优惠券', '停车券', '入场券'],
    // index: 0,
    // currentType: ['所有券'],   
    // checkType: [],

    cuponbagList: [], // 可用券
    cuponbagListHis: [], // 历史券
    unUseNum: 0,

    // 每页显示的数量
    pageSize: 10,
    // 最小ID
    minID: 0,
    // 是否有数据
    isData: false,
    // 是否结束加载数据
    isOver: false,
    // 券类型 0：代表全部
    type: 0,
    // 券状态 1：代表可使用 -3：代表已使用 3：代表已过期
    UseState: 1,
    // 最近领取/即将到期 0：代表未选择
    time: 1,
    // 已加载数据数量
    LoadDataCount: 0,
    // 是否已调用过初始化方法
    isInit: false,
    // 即将过期的券是否有数据
    isAboutToExpireCoupon: false,

    isScroll: false,
    isDataTemp: false,
    isShowX: false,
    isShow: false,
    isShowD: false,

    loading: false, // 上拉加载更多的loading
    refreshLoading: false, // 下拉刷新页面的loading
    windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,


    // 订阅消息提示栏是否显示
    subscribeMsgIsShow: false,
    // 消息模板数组
    subscribeMessageConfig: [
      {
        msgkey: 1100,
        template: null,
      },
    ],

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

    // 埋点信息
    _st_data: {
      _cp: 'wsk_coupon/',
      _signid: 0,
      _tit: '',
    },
  },

  initList: function () {
    this.setData({
      refreshLoading: true,
    })
    this._pullRefresh()
    setTimeout(() => {
      this.setData({
        // list: [],
        refreshLoading: false,
      })
    }, 1000)

  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      mallId: getApp().globalData.mallId,
      scrollHeight: (getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44),
      href: `${CUtil.mDomain}/${getApp().globalData.mallId}/MyCoupon/Details?couponID=`,
      longagoUrl: `${CUtil.mDomain}/${getApp().globalData.mallId}/mycoupon/longAgo`,
      isIphoneX: getApp().globalData.isIphoneX || false,
      couponHistorySearch: JSON.parse(wx.getStorageSync('couponHistorySearch') || '[]'),
    })
    this.data.isInit = true
    this.data.checkTypeItem = this.data.cuponTypeList[0]

    this.Controllers()

  },
  // 阻止滚动的空函数
  preventTouchMove () { },
  changeData () {
    this.setData({
      currentTab: '0',
      currentTime: '0',
      // 最小ID
      minID: 0,
      // 是否有数据
      isData: false,
      // 是否结束加载数据
      isOver: false,
      isScroll: false,
      isDataTemp: false,
      cuponbagList: [], // 可用券
      cuponbagListHis: [], // 历史券
      // 已加载数据数量
      LoadDataCount: 0,
      // 从详情页返回，修改了记录
      isReturn: true,
    })
  },
  onShow: function () {
    if (this.data.isReturn) {
      this.data.isReturn = false
      this.Controllers()
    }

    // code在onLoad中已使用即立马清掉
    // 路径中没有code则读取用户剪切板中的信息是否为MNM开头的字符串，是的话自动带入并打开添加券弹窗
    if (this.data.code) {
      this.setData({
        code: null,
      })
    }

    // 动态设置订阅消息提示栏是否显示
    this.setSubscribeMsgIsShow()
  },
  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  // onPullDownRefresh: function () {
  //   this._pullRefresh();
  // },
  _pullRefresh () {
    wx.stopPullDownRefresh()
    this.setData({
      // currentTab: '0',
      cuponbagList: [], // 可用券
      cuponbagListHis: [], // 历史券
      // 最小ID
      minID: 0,
      // 是否有数据
      isData: false,
      // 是否结束加载数据
      isOver: false,
      // 券类型 0：代表全部
      // type: 0,
      // //券状态 1：代表可用券 3：代表历史券
      // UseState: 1,
      // //已加载数据数量
      // LoadDataCount: 0,
      // checkTypeItem: this.data.cuponTypeList[0],
      // currentTypeItem: {
      //   name: '所有券',
      //   val: 0
      // }
    })
    this.data.isInit = true
    this.Controllers()
    // this.GetAboutToExpireCoupon();
  },

  // 设置排序属性
  setSortParams (postData) {
    const index = this.data
    if (index.time === 0 || index.time === 1) {
      postData.ReceiveTimeSort = 2
    }
    if (index.time === 3) {
      postData.OverdueTimeSort = 1
    }
  },

  // 获取即将到期的券
  GetAboutToExpireCoupon () {
    let postData = {}, that = this, index = that.data
    // postData.MinID = index.minID
    postData.PageSize = 999
    postData.PageType = 2
    postData.PageIndex = 1
    postData.MallID = index.mallId
    postData.Keyword = index.asyncSearchKeyword
    if (index.type > 0) {
      postData.CouponTypeList = [index.type]
    }
    this.setSortParams(postData)
    common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetAboutToExpireCoupon`, postData, {
      successCallback: function (res) {
        if (res.d != null) {
          index.isDataTemp = true
          let list = res.d
          list.forEach((item) => {
            item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
            item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
            item.toExpire = true
            let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

            // 商户logo处理
            item.LogoList = CUtil.GetLogo(item, defImg)
            // 券列表右侧描述
            let descObj = that.GetRightDesc(item)
            item.isSupportMulti = descObj.isSupportMulti
            item.isShowRight = descObj.isShowRight
            item.text = descObj.text
            item.unit = descObj.unit

            // 标记为即将到期的券
            item.isWillOverdue = true
          })



          // 加载数据
          that.setData({
            cuponbagList: list,
            unUseNum: list.length,
            isData: true,
          })
        }
        index.minID = 0
        if (that.data.time == 3) {
          if (!(res.d && res.d.length)) {
            let opt = {
              isOver: true,
            }
            if (index.LoadDataCount == 0) {
              opt.isData = index.isDataTemp,
              opt.hasNoData = !index.isDataTemp
            }
            that.setData(opt)
            return
          }
        } else {
          that.data.pageIndex = 1
          that.GetNotAboutToExpireCoupon()
        }
      },
      errorCallback: function (res) {
        console.log(res)
      },
    })
  },
  // 获取非即将到期的券
  GetNotAboutToExpireCoupon: function () {
    this.data.isLoading = true
    let that = this, index = that.data, $mid = index.mallId
    // 判断是否还需要继续加载数据
    if (index.isOver) {
      return
    }
    index.isOver = true
    let postData = {}
    // postData.MinID = index.minID
    postData.PageSize = index.pageSize
    postData.MallID = $mid
    postData.Keyword = index.asyncSearchKeyword
    postData.PageType = 2
    postData.PageIndex = index.pageIndex
    this.setSortParams(postData)
    common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetNotAboutToExpireCoupon`, postData, {
      showLoading: true,
      successCallback: function (res) {
        that.data.isLoading = false
        if (!(res.d && res.d.length)) {
          let opt = {
            isOver: true,
          }
          if (index.LoadDataCount == 0) {
            opt.isData = index.isDataTemp,
            opt.hasNoData = !index.isDataTemp
          }
          that.setData(opt)
          return
        }
        let len = res.d.length, list = res.d, minid = 0
        // 设置已加载数据的数量
        index.LoadDataCount += len
        list.forEach(item => {
          item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
          item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
          let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`


          // 商户logo处理
          item.LogoList = CUtil.GetLogo(item, defImg)
          // 券列表右侧描述
          let descObj = that.GetRightDesc(item)
          item.isSupportMulti = descObj.isSupportMulti
          item.isShowRight = descObj.isShowRight
          item.text = descObj.text
          item.unit = descObj.unit
          // 取得最小ID
          minid = (minid == 0 ? item.CouponID : (item.CouponID < minid ? item.CouponID : minid))
        })
        console.log('---------------------', index.cuponbagList.concat(list))
        let cuponbagList = index.cuponbagList.concat(list)
        // 加载数据 //是否结束下拉加载数据
        that.setData({
          hasNoData: false,
          isData: true,
          cuponbagList,
          unUseNum: cuponbagList.length,
          isOver: (len < index.pageSize),
          minID: minid,
        })
      },
      errorCallback () {
        that.data.isLoading = false
      },
    })
  },
  // 获取历史券
  GetHistoryCoupon: function () {
    let that = this, index = that.data, $mid = index.mallId
    // 判断是否还需要继续加载数据
    if (index.isOver) {
      return
    }
    index.isOver = true
    var postData = {}
    postData.MinID = index.minID
    postData.PageSize = index.pageSize

    if (index.type > 0) {
      postData.CouponTypeList = [index.type]
    }
    postData.MallID = $mid
    postData.Keyword = index.asyncSearchKeyword
    postData.UseState = index.UseState == -3 ? 1 : 2
    this.setSortParams(postData)
    common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetHistoryCoupon`, postData, {
      successCallback: function (res) {
        let list = res.d || [], minid = 0

        list.forEach(item => {
          item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
          item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
          let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

          // 商户logo处理
          item.LogoList = CUtil.GetLogo(item, defImg)
          // 券列表右侧描述
          let descObj = that.GetRightDesc(item)
          item.isSupportMulti = descObj.isSupportMulti
          item.isShowRight = descObj.isShowRight
          item.text = descObj.text
          item.unit = descObj.unit

          // 取得最小ID
          minid = (minid == 0 ? item.CouponID : (item.CouponID < minid ? item.CouponID : minid))
        })

        // 查询已使用时，排除已过期
        // 查询已过期时，排除已使用
        // list = list.filter((item) => {
        //   if (index.UseState === -3) { // 已使用
        //     return item.UseState === 1
        //   }
        //   if (index.UseState === 3) { // 已过期
        //     return item.UseState === 2
        //   }
        // })

        if (!(list && list.length)) {
          let opt = {
            isOver: true,
          }
          if (index.LoadDataCount == 0) {
            opt.isData = index.isDataTemp,
            opt.hasNoData = !index.isDataTemp
          }
          that.setData(opt)
          return
        }
        index.isData = true
        // 设置已加载数据的数量
        index.LoadDataCount += list.length

        // 加载数据 //是否结束下拉加载数据
        that.setData({
          hasNoData: false,
          isData: true,
          cuponbagListHis: index.cuponbagListHis.concat(list),
          isOver: (list.length < index.pageSize),
          minID: minid,
        })
      },
    })
  },
  // 获取分类下的券
  GetCouponByType: function () {
    let that = this, index = that.data, $mid = index.mallId
    // 判断是否还需要继续加载数据
    if (index.isOver) {
      return
    }
    index.isOver = true
    var postData = {}
    postData.MinID = index.minID
    postData.PageSize = index.pageSize
    postData.CouponTypeList = [index.type]
    postData.SearchType = Math.abs(index.UseState)
    postData.MallID = $mid
    postData.Keyword = index.asyncSearchKeyword
    if (index.UseState === -3 || index.UseState === 3) {
      postData.UseState = index.UseState == -3 ? 1 : 2
    }
    this.setSortParams(postData)
    common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetCouponByType`, postData, {
      successCallback: function (res) {
        let list = res.d || [], minid = 0

        list.forEach((item, list_i) => {
          list[list_i].icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
          list[list_i].TypeDesc = CUtil.GetCouponTypeName(item.Type)
          let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo', defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`
          // 商户logo处理
          list[list_i].LogoList = CUtil.GetLogo(item, defImg)
          // 券列表右侧描述
          let descObj = that.GetRightDesc(item)
          list[list_i].isSupportMulti = descObj.isSupportMulti
          list[list_i].isShowRight = descObj.isShowRight
          list[list_i].text = descObj.text
          list[list_i].unit = descObj.unit

          // 取得最小ID
          minid = (minid == 0 ? item.CouponID : (item.CouponID < minid ? item.CouponID : minid))
        })

        // 查询已使用时，排除已过期
        // 查询已过期时，排除已使用
        // if (index.UseState === -3 || index.UseState === 3) {
        //   list = list.filter((item) => {
        //     if (index.UseState === -3) { // 已使用
        //       return item.UseState === 1
        //     }
        //     if (index.UseState === 3) { // 已过期
        //       return item.UseState === 2
        //     }
        //   })
        // }

        if (!(list && list.length)) {
          let opt = {
            isOver: true,
          }
          if (index.LoadDataCount == 0) {
            opt.isData = index.isDataTemp,
            opt.hasNoData = !index.isDataTemp
          }
          that.setData(opt)
          return
        }
        index.isData = true
        // 设置已加载数据的数量
        index.LoadDataCount += list.length

        // 加载数据 //是否结束下拉加载数据
        that.setData({
          hasNoData: false,
          isData: true,
          cuponbagList: ((index.UseState == 1) ? index.cuponbagList.concat(list) : []),
          cuponbagListHis: (Math.abs(index.UseState) ? index.cuponbagListHis.concat(list) : []),
          isOver: (list.length < index.pageSize),
          minID: minid,
        })
      },
    })
  },
  hidePick (e) {
    this.changetype(false)
  },
  // tab切换
  checkedTypenav: function (e) {
    if (this.data.currentTab != e.currentTarget.dataset.index) {
      this.setData({
        currentTab: e.currentTarget.dataset.index,
      })
      console.log(e.currentTarget.dataset.state)
      this.GetState(e.currentTarget.dataset.state)
    }
  },

  // 最近领取/即将到期切换
  handleSelectCouponTime (e) {
    if (this.data.currentTime != e.currentTarget.dataset.index) {
      this.setData({
        currentTime: e.currentTarget.dataset.index,
      })
      this.GetTime(e.currentTarget.dataset.time)
    }
  },

  /**
   * 点击券类型
   */
  handleSelectCouponType (e) {
    var index = e.currentTarget.dataset.index
    this.data.currentTypeItem = this.data.cuponTypeList[index]
    this.setData({
      currentTypeItem: this.data.currentTypeItem,
      indexNum: index,
    })
    this.GetType(this.data.currentTypeItem.val)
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
  changetypeT (e) {
    this.changetype(true)
  },
  /**
   * 选择券类型
   */
  changetype (isShow) {
    // this.setData({
    //   showTypePicker: !this.data.showTypePicker
    // })
    const that = this
    if (isShow) {
      that.setData({
        showTypePicker: false,
        isShowX: isShow,
        isShowD: false,
      })
      setTimeout(function () {
        that.setData({
          isShow: isShow,
        })
      }, 100)
    } else {
      that.setData({
        isShowX: isShow,
        isShowD: true,
      })
      setTimeout(function () {
        that.setData({
          showTypePicker: true,
          isShowD: false,
          isShow: isShow,
        })
      }, 250)
    }
  },

  /**
   * 滑动获取当前券
   */
  bindChange (e) {
    const val = e.detail.value
    this.setData({
      // checkType: this.data.cuponTypes[val[0]],
      checkTypeItem: this.data.cuponTypeList[val[0]],
    })
  },

  /**
   * 取消
   */
  cancelfuc () {
    // this.setData({
    //   showTypePicker: !this.data.showTypePicker
    // })
    this.changetype(false)
  },

  /**
   * 确定
   */
  submitfuc () {
    if (this.data.isScroll) {
      return
    }
    this.setData({
      showTypePicker: !this.data.showTypePicker,
      // currentType: this.data.checkType,
      currentTypeItem: this.data.checkTypeItem,
    })
    this.GetType(this.data.currentTypeItem.val)
  },
  loadMore () {
    let that = this, index = that.data
    if (index.currentTypeItem.name == '全部' && index.currentTab == 0) {
      if (!index.isInit) {
        return
      }
      if (that.data.time != 3) {
        if(that.data.isLoading) {
          return
        }
        that.data.pageIndex += 1
        that.GetNotAboutToExpireCoupon()

       
      }
    }
    else if (index.currentTypeItem.name != '全部' && index.currentTab == 0) {
      that.GetCouponByType()
    } else if (index.currentTab == 1 || index.currentTab == 2) {
      that.GetHistoryCoupon()
    }
  },
  // 通过券类型查询的数据
  GetType: function (type) {
    let that = this, index = that.data
    index.type = type
    that.Controllers()
  },
  // 通过最近领取/即将到期查询数据
  GetTime: function (time) {
    let that = this,
      index = that.data
    index.time = time
    that.Controllers()
  },
  // 通过券状态查询数据
  GetState: function (state) {
    let that = this, index = that.data
    index.UseState = state
    that.Controllers()
  },
  // 路由
  Controllers: function () {
    let that = this, index = that.data
    index.minID = 0
    index.LoadDataCount = 0

    that.setData({
      isOver: false,
      isData: false,
      isDataTemp: false,
      hasNoData: false,
      cuponbagList: [],
      cuponbagListHis: [],
    })
    if ((index.type == 0 && index.UseState == 1) || (index.UseState == 1 && index.time == 3)) {
      that.GetAboutToExpireCoupon()
    } else if (index.type == 0 && Math.abs(index.UseState) == 3) {
      that.GetHistoryCoupon()
    } else {
      that.GetCouponByType()
    }
  },
  start (e) {
    this.setData({
      isScroll: true,
    })
  },
  end (e) {
    this.setData({
      isScroll: false,
    })
  },

  GetRightDesc: function (item) {
    let text = ''
    let unit = ''
    if (item.Type == 1 || item.Type == 2 || item.Type == 5) {
      switch (item.Type) {
      case 1:
        text = item.ReduceMoney
        unit = '¥'
        break
      case 2:
        text = item.DiscountAmount
        unit = '折'
        break
      case 5:
        if (item.InsteadMoney > 0) {
          unit = '¥'
          text = item.InsteadMoney
        } else if (item.InsteadTime > 0) {
          text =
              item.InsteadTime % 30 == 0
                ? item.InsteadTime % 60 == 0
                  ? (item.InsteadTime / 60.0).toFixed(0)
                  : (item.InsteadTime / 60.0).toFixed(1)
                : item.InsteadTime
          unit = item.InsteadTime % 30 == 0 ? 'H' : 'M'
        }
        break
      default:
        break
      }
    }
    return {
      isSupportMulti: item.Verification == 3 && item.JoinShopList != undefined && item.JoinShopList != null && item.JoinShopList.length > 1,
      isShowRight: !common.isNullOrEmpty(text),
      text: text,
      unit: unit,
    }
  },

  // 动态设置订阅消息提示栏是否显示
  async setSubscribeMsgIsShow () {
    const needReAuth = await common.getSubscribeMessageAuth({ msgkey: 1100 })
    const subscribeMsgIsShow = needReAuth && this.data.subscribeMessageConfig.find(item => item.msgkey === 1100).template
    this.setData({
      subscribeMsgIsShow,
    })
  },

  // 订阅消息
  handleSubscribeMsg (e) {
    setTimeout(() => {
      // 动态设置订阅消息提示栏是否显示
      this.setSubscribeMsgIsShow()
    }, 500)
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
    this.Controllers()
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
      wx.setStorageSync('couponHistorySearch', JSON.stringify(this.data.couponHistorySearch))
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
    wx.setStorageSync('couponHistorySearch', JSON.stringify(this.data.couponHistorySearch))
  },
}))
