// views/integral/index/index.js
import { getHomeConfig } from '../../../extra/apis/config'
import {
  leafCategoryIds,
  leafCategoryIdsFromMany,
} from '../../../extra/utilsv3/categoryValue'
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
    activeNavIndex: -1, //当前展开下拉的导航索引，-1表示无
    categoryID: 0, // 初始业态
    // 两段式分页参数（从首页 home-member-zone 跳转时由 bt 业态驱动）
    phaseCids: [], // 本业态叶子分类ID数组
    phaseOrder: 'include-first', // 两段式顺序：include-first(office/life) / exclude-first(social)
    cateData: [], // 分类数据
    pageIndex: 1,
    pageSize: 10,
    loadText: '', //加载提醒文案
    loading: false, //加载状态   true表示加载中
    scrollTop: 0, //滚动条置顶,
    Cname: '', //d-san:升序
    bonusSort: '', // 积分排序 0:asc,1:desc
    st: '', // 排序类型: ''=默认, 1=最新, 2=最热(参考V2)
    excl: [], // 专享筛选: List类型，传UI文案数组如 ['业主专享']
    isnew: 0, // 最新上架: 1=只查近三个月内创建的礼品
    canexchange: 0,//1时展示我可兑换 
    imgUrls: [],
    indicatorDots: true,//是否显示点
    // items: [], // 已迁移至 gift-waterfall 组件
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
    giftEmpty: false,
    isShowTouchMask: true,
    // 列表倒计时相关已迁移至 gift-waterfall 组件
    giftHeader: {
      avatar: '',
      name: '',
      cardName: '',
      tag: [],
      bonus: '0',
      expireInfo: '',
    },
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

    var that = this
    let optionCid = options.cid ? options.cid : ''
    this.data.categoryID = optionCid
    // 业态标识：从首页 home-member-zone 跳转时传入，驱动两段式分页（先本业态后余下）
    this.data.bt = options.bt || ''
    this._isFirstShow = true // 首次 onShow 跳过 reload，由 basicInit 负责首次加载
    // stag 直接作为专享筛选条件（不改下拉选项列表，仅写入 excl + 高亮导航项）
    var initStag = options.stag ? decodeURIComponent(options.stag) : ''
    if (initStag) {
      this.data.excl = [initStag]
    }
    //顶部切换数据
    var defaultNavData = [{
      type: 'sort',
      index: '0',
      title: '默认',
      eventName: 'onNavTap',
      selected: true,
      hasDropdown: true,
      options: [
        { key: 'default', label: '默认排序' },
        { key: 'time', label: '时间排序' },
        { key: 'hot', label: '人气排序' },
        { key: 'asc', label: '积分从低到高' },
        { key: 'desc', label: '积分从高到低' },
      ],
      activeOption: 'default',
    }, {
      type: 'exclusive',
      index: '1',
      title: initStag || '你的专享',
      eventName: 'onNavTap',
      selected: !!initStag,
      hasDropdown: true,
      options: [
        { key: '业主专享', label: '业主专享' },
        { key: '办公专享', label: '办公专享' },
        { key: '黑金专享', label: '黑金专享' },
      ],
      activeOption: initStag,
    }, {
      type: 'newlyAdded',
      index: '2',
      title: '最新上架',
      eventName: 'onNavTap',
      selected: false,
      hasDropdown: false,
      options: [],
      activeOption: '',
    }, {
      type: 'canexchange',
      index: '3',
      title: '我可兑换',
      eventName: 'onNavExchange',
      selected: false,
      hasDropdown: false,
      options: [],
      activeOption: '',
    }, 
    // 单独移出来布局了
    // {
    //   type: 'cate',
    //   index: '4',
    //   title: '分类',
    //   iconName: 'Siconv2-allpos',
    //   eventName: 'getCateData',
    //   selected: false
    // },
    ]
    this.setData({
      navBarData: defaultNavData,
      recordHref: `${this.data.giftWebDomain + getApp().globalData.mallId}/record`,
      jifen: getApp().globalData.jifen,
    }),
    //获取页面高度用于scroll分页加载
    wx.getSystemInfo({
      success: function (res) {
        that.setData({
          windowHeight: res.windowHeight,
        })
      },
    })
    this.basicInit() //初始化获取数据(分类以及推荐位图)
    //获取顶部的高度
    setTimeout(() => {
      this.getTopHeight()
      this.setData({
        isShowTouchMask: false,
      })
    }, 1500)
    this.getShareContent()
  },
  handleTouchMove: function () {
    return
  },
  //获取吸顶元素距离顶部的高度
  getTopHeight () {
    let that = this
    const query = wx.createSelectorQuery(that)
    query.select('#d1').boundingClientRect(function (res) {
      if (res) {
        that.data.top = res.top
      }
    }).exec()
  },
  scrollTopEvent (e) {
    // 滚动时关闭下拉框
    if (this.data.activeNavIndex !== -1) {
      this.setData({ activeNavIndex: -1 })
    }
  },
  /**
   * 外层 scroll-view 触底：触发礼品瀑布流组件加载下一页
   */
  onListScrollToLower: function () {
    let waterfall = this.selectComponent('#giftWaterfall')
    if (waterfall && typeof waterfall.loadMore === 'function') {
      waterfall.loadMore()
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
   * 礼品列表空状态变化（由 gift-waterfall 组件触发）
   */
  onGiftEmptyChange: function (e) {
    this.setData({ giftEmpty: e.detail.empty })
  },
  /**
   * 礼品项点击事件（由 gift-waterfall 组件触发）
   */
  onGiftItemTap: function (e) {
    let item = e.detail.item
    if (item && item.href) {
      common.goRoutePage(item.href, null, false, false)
    }
  },
  /**
   * 触发礼品瀑布流组件重载（筛选条件变化时调用）
   */
  triggerGiftWaterfallReload: function () {
    let component = this.selectComponent('#giftWaterfall')
    if (component && typeof component.reload === 'function') {
      component.reload()
    }
  },

  /**
   * 根据业态标识 bt 读取配置中心的积分换礼分类，计算两段式分页参数后触发重载
   * - office/life: phaseCids=本业态叶子分类, phaseOrder=include-first（先含后排除）
   * - social: phaseCids=office+life 叶子分类, phaseOrder=exclude-first（先排除后含）
   */
  _initPhaseByBusinessType: function () {
    var _this = this
    var bt = this.data.bt
    var giftKeyMap = {
      life: 'giftCategoryIdForZoneLife',
      office: 'giftCategoryIdForZoneOffice',
      social: 'giftCategoryIdForZoneSocial',
    }
    getHomeConfig()
      .then(function (cfg) {
        if (!cfg) {
          _this.triggerGiftWaterfallReload()
          return
        }
        if (bt === 'social') {
          var officeRaw = cfg[giftKeyMap.office] || ''
          var lifeRaw = cfg[giftKeyMap.life] || ''
          var cids = leafCategoryIdsFromMany(officeRaw, lifeRaw)
          _this.setData({ phaseCids: cids, phaseOrder: 'exclude-first' }, function () {
            _this.triggerGiftWaterfallReload()
          })
        } else {
          var raw = cfg[giftKeyMap[bt]] || ''
          var cids = leafCategoryIds(raw)
          _this.setData({ phaseCids: cids, phaseOrder: 'include-first' }, function () {
            _this.triggerGiftWaterfallReload()
          })
        }
      })
      .catch(function () {
        _this.triggerGiftWaterfallReload()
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
   * 新版分类横滑条 - 点击分类
   */
  onInlineCateTap: function (e) {
    let key = e.currentTarget.dataset.key
    if (key === this.data.categoryID) return
    this.filterCatekey(key)
  },

  /**
   * 兑换记录入口
   */
  onRecordTap: function () {
    if (!this.data.recordHref) return
    common.goRoutePage(this.data.recordHref, null, false, false)
  },

  /**
   * 新版导航 - 点击导航项
   */
  onNavTap: function (e) {
    let index = e.currentTarget.dataset.index
    let item = this.data.navBarData[index]
    if (!item) return

    // 无下拉框的项（newlyAdded/canexchange）：toggle 选中状态，与其他筛选项组合
    if (!item.hasDropdown) {
      this._triggerNavAction(item.type)
      this.setData({ activeNavIndex: -1 })
      return
    }

    // 有下拉框的项（sort/exclusive）：切换下拉展开/收起
    let activeNavIndex = this.data.activeNavIndex === index ? -1 : index
    this.setData({
      activeNavIndex: activeNavIndex,
      hiddenMask: activeNavIndex === -1,
    })
  },

  /**
   * 新版导航 - 我可兑换（无下拉框，直接切换）
   */
  onNavExchange: function (e) {
    // 未登录则跳转登录
    if (!this.data.isLogin) {
      common.goAuthPage(this.pageUrl)
      return
    }
    this.getCanExchangeData()
  },

  /**
   * 新版导航 - 点击下拉选项
   * 组合模式：排序/专享各自只更新自己的字段，不重置其他维度
   */
  onNavOptionTap: function (e) {
    let navIndex = e.currentTarget.dataset.navIndex
    let optionKey = e.currentTarget.dataset.optionKey
    let navData = this.data.navBarData
    let item = navData[navIndex]
    if (!item) return

    item.activeOption = optionKey
    let selectedOption = item.options.find(opt => opt.key === optionKey)
    if (selectedOption) {
      if (item.type === 'sort') {
        if (optionKey === 'asc' || optionKey === 'desc') {
          item.displayTitle = selectedOption.label.length > 4
            ? `${selectedOption.label.substring(0, 4)}...`
            : selectedOption.label
        } else {
          item.displayTitle = selectedOption.label.substring(0, 2)
        }
      } else if (item.type === 'exclusive') {
        item.displayTitle = selectedOption.label.length > 4
          ? `${selectedOption.label.substring(0, 4)}...`
          : selectedOption.label
      }
    }

    // 组合模式：只高亮当前项，不取消其他维度的高亮
    item.selected = !!optionKey

    this.setData({
      navBarData: navData,
      activeNavIndex: -1,
      hiddenMask: true,
    })

    if (item.type === 'sort') {
      this._handleSortOption(optionKey)
    } else if (item.type === 'exclusive') {
      this._handleExclusiveOption(optionKey)
    }
  },

  /**
   * 内部方法 - 触发导航项对应逻辑
   */
  _triggerNavAction: function (type) {
    switch (type) {
    case 'newlyAdded':
      this._loadNewlyAdded()
      break
    case 'canexchange':
      this.getCanExchangeData()
      break
    }
  },

  /**
   * 处理"默认"排序选项（已合并原积分排序 asc/desc）
   * 组合模式：只更新排序，保留专享/最新上架/我可兑换状态
   */
  _handleSortOption: function (optionKey) {
    let st = ''
    let bonusSort = ''
    let cname = ''
    switch (optionKey) {
    case 'default': st = ''; break
    case 'time':    st = 1;  break
    case 'hot':     st = 2;  break
    case 'asc':  bonusSort = '0'; cname = 'd-san'; break
    case 'desc': bonusSort = '1'; cname = 's-san'; break
    }
    this.setData({ st, Cname: cname, bonusSort })
    this.triggerGiftWaterfallReload()
  },

  /**
   * 处理"你的专享"选项（单选）
   * 组合模式：只更新 excl，保留排序/最新上架/我可兑换状态
   */
  _handleExclusiveOption: function (optionKey) {
    this.setData({ excl: optionKey ? [optionKey] : [] })
    this.triggerGiftWaterfallReload()
  },

  /**
   * 加载最新上架（toggle模式：可选中/可取消）
   * 组合模式：只更新 isnew，保留排序/专享/我可兑换状态
   */
  _loadNewlyAdded: function () {
    let navData = this.data.navBarData
    let newlyAddedIndex = navData.findIndex(item => item.type === 'newlyAdded')
    if (newlyAddedIndex === -1) return
    let newlyAddedItem = navData[newlyAddedIndex]
    newlyAddedItem.selected = !newlyAddedItem.selected
    let isnew = newlyAddedItem.selected ? 1 : 0
    this.setData({ isnew, navBarData: navData })
    this.triggerGiftWaterfallReload()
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
    this.triggerGiftWaterfallReload()
    // }
  },
  /*默认排序*/
  getSortData: function () {
    let navBa_sort = this.data.navBarData.find((item) => item.type == 'sort')
    let navBarsortSelect = navBa_sort.selected
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'sort') {
        item.selected = true
      } else if (item.type == 'integral') {
        item.selected = false
      }
    })
    let data = this.data.navBarData
    this.setData({
      hiddenCateBox: true,
      hiddenMask: true,
      navBarData: data,
      Cname: '',
      bonusSort: '',
    })
    //判断"sort"是否选中
    if (!navBarsortSelect) {
      this.triggerGiftWaterfallReload()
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
      hiddenMask: true,
      activeNavIndex: -1,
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
      this.setData({
        cateData: cateDatas,
        categoryID: categoryID,
        hiddenMask: true,
      })
    }
    //每次更改选中的分类都重新加载数据
    this.triggerGiftWaterfallReload()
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
            imgURL: res.isp ? result[i].p ? common.formatImgUrl(result[i].p, 80, 80, 4, 80, 'jpg')  : '' : '',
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
        //加载数据
        if (_this.options.cid) {
          _this.filterCatekey(_this.options.cid)
        } else if (_this.data.bt) {
          _this._initPhaseByBusinessType()
        } else {
          _this.triggerGiftWaterfallReload()
        }
      },
      errorCallback: function (res) {
        // 分类接口失败时兜底：仍触发一次列表加载，避免首屏永久空白
        if (_this.data.bt) {
          _this._initPhaseByBusinessType()
        } else {
          _this.triggerGiftWaterfallReload()
        }
      },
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
        let d = res.d
        let bonus = d.Bonus
        _this.setData({
          perInforNum: bonus.toString().indexOf('.') > -1 ? bonus.toFixed(2) : bonus,
        })
        // 从 GetUserAndMallCard 获取头像和昵称
        _this._loadUserAndMallCard()
        _this.getBonusTips()
        _this.getUserTags()
        // userBonus 已更新，若本次 onShow 因登录态变化需刷新列表，用最新积分 reload
        if (_this._reloadAfterMallCard) {
          _this._reloadAfterMallCard = false
          _this._reloadWaterfall()
        }
      },
      errorCallback: function (res) {
        // 会员信息接口失败时，仍按需 reload 列表（避免登录回来列表不刷新），此时用兜底积分
        if (_this._reloadAfterMallCard) {
          _this._reloadAfterMallCard = false
          _this._reloadWaterfall()
        }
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
          }
        }
      },
    }, 1)
  },

  // 从 GetUserAndMallCard 获取头像和昵称
  _loadUserAndMallCard: function () {
    let _this = this
    let postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_User}user/GetUserAndMallCard`, postData, {
      successCallback: function (res) {
        if (res && res.d) {
          let d = res.d
          let avatar = d.Avatar || ''
          let formattedBonus = common.numSeparateFormat(d.Bonus || '') // 格式化积分（千位逗号分隔）
          if (avatar) {
            avatar = common.formatImgUrl(avatar, 160, 160, 1, 80, 'jpg') // 格式化头像
          }
          _this.setData({
            'giftHeader.avatar': avatar,
            'giftHeader.name': d.NickName || '',
            'giftHeader.cardName': d.CardTitle || '',
            'giftHeader.bonus': formattedBonus,
          })
        }
      },
      errorCallback: function () {
        // 获取头像昵称失败时不影响主流程，静默处理
      },
    }, 1)
  },

  // 获取过期积分
  getBonusTips: function (){
    var requestData = { MallID: getApp().globalData.mallId }
    let that = this
    common.invokeAPI(`${api.ApiRootUrl_User}Bonus/GetUserExpiredBonus`, requestData, {
      successCallback: function (res) {
        if (res != null && res != '' && res.d != null && res.d != '' && !common.isNullOrEmpty(res.d.ExpiredBounsTips)) {
          // 去掉时分秒部分，如 "2027年04月01日 00:00:00" -> "2027年04月01日"
          var tips = res.d.ExpiredBounsTips.replace(/\s\d{2}:\d{2}:\d{2}/g, '')
          that.setData({
            'giftHeader.expireInfo': tips,
          })
        }
      },
    })
  },

  // 获取用户标签
  getUserTags: function () {
    var _this = this
    var postData = {
      MallID: getApp().globalData.mallId,
      group: true,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/Common/GetUserTags`, postData, {
      successCallback: function (res) {

        if (res && res.d && res.d.bizCode === 1 && Array.isArray(res.d.data)) {
          var tags = res.d.data.map(function (item) {
            return item.tag_name || ''
          }).filter(function (name) {
            return name !== ''
          })
          _this.setData({
            'giftHeader.tag': tags,
          })
        }
      },
    })
  },

  //获取可兑换
  // 组合模式：只更新 canexchange，保留排序/专享/最新上架状态
  getCanExchangeData: function () {
    if (!this.data.isLogin) {
      common.goAuthPage(this.pageUrl)
      return
    }
    let navData = this.data.navBarData
    let canexchangeIndex = navData.findIndex((item) => item.type === 'canexchange')
    if (canexchangeIndex === -1) return
    let canexchangeItem = navData[canexchangeIndex]
    canexchangeItem.selected = !canexchangeItem.selected
    let canexchange = canexchangeItem.selected ? 1 : 0
    this.setData({ canexchange, navBarData: navData })
    this.triggerGiftWaterfallReload()
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    let loginChanged = this.data.isLogin !== common.isLogin()
    this.setData({
      isLogin: common.isLogin(),
      isShowRain: common.isLogin(),
    })
    this.getRecommend()
    // 首次 onShow 跳过 reload（basicInit 已负责首次加载）
    if (this._isFirstShow) {
      this._isFirstShow = false
      // 首屏也拉取会员信息（用于头部展示及 userBonus）
      if (this.data.isLogin) {
        this.getMallCard()
      }
      return
    }
    // 非首次 onShow：登录态变化时需刷新列表（如登录回来后显示专享礼品、我可兑换等）
    // 已登录：先拉会员信息，待 userBonus 更新后再 reload（避免用旧积分渲染“立即兑换/积分不足”）
    if (this.data.isLogin) {
      this._reloadAfterMallCard = loginChanged
      this.getMallCard()
    } else if (loginChanged) {
      // 退出登录：积分不再依赖，直接 reload
      this._reloadWaterfall()
    }
  },
  /**
   * 安全触发瀑布流重载
   */
  _reloadWaterfall: function () {
    let waterfall = this.selectComponent('#giftWaterfall')
    if (waterfall && typeof waterfall.reload === 'function') {
      waterfall.reload()
    }
  },
  //去注册登录
  gotoauthPage: function () {
    common.goAuthPage(this.pageUrl)
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    // 倒计时逻辑已迁移至 gift-waterfall 组件
    let waterfall = this.selectComponent('#giftWaterfall')
    if (waterfall && typeof waterfall._clearInterval === 'function') {
      waterfall._clearInterval()
    }
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    // 倒计时逻辑已迁移至 gift-waterfall 组件
    let waterfall = this.selectComponent('#giftWaterfall')
    if (waterfall && typeof waterfall._clearInterval === 'function') {
      waterfall._clearInterval()
    }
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
          result.Photo = common.formatImgUrl(result.Photo, 500, 400, 1, 80, 'jpg')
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
      AppId: getApp().globalData.appId,
    }
    common.invokeAPI(`${api.ApiRootUrl_Content}Recommend/GetRecommend`, postData,
      {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            res.d.Photo = common.formatImgUrl(res.d.Photo, 750, 200, 1, 80, 'jpg')
            res.d.ResUrlModelList.forEach((item) => {
              var imgUrl = common.formatImgUrl(item.Photo, 750, 200, 1, 80, 'jpg')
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

}))