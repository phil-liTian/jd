import { getHomeConfig } from '../../../extra/apis/config'
import { getXtdActList } from '../../../extra/apis/activity'
import { getMemberCardConfigs } from '../../../extra/apis/memberRights'
import { collectCategoryIds } from '../../../extra/utilsv3/categoryValue'
import { formatLabels } from '../../../extra/utilsv3/common.js'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const CUtil = require('../utils/CUtil.js')
const app = getApp()

// 优惠券默认图（停车券/其余）
const DEFAULT_PARK_PIC = 'https://i1.mallcoo.cn/sp_mall/85f04895-c0fb-4a77-8376-cfc23709207f.png'
const DEFAULT_OTHER_PIC = 'https://i1.mallcoo.cn/sp_mall/83f942f4-63d8-4a11-9828-9eb229300402.png'

// 根据券类型解析最终展示的 logo URL（默认图按停车券/其余区分，商户图按 160×160 生成）
function resolveLogoUrl(item) {
  const logo0 = (item.LogoList && item.LogoList[0]) || {}
  if (logo0.isDefaultPics) {
    if (item.Type == 5) {
      return DEFAULT_PARK_PIC
    }
    return DEFAULT_OTHER_PIC
  }
  // 非默认图：GetLogo 默认 72 偏小，按 160×160 重新生成
  item.JoinShopList = item.JoinShopList || []
  let rawUrl = null
  if (item.Type != 5) {
    if (item.Verification == 2 || (item.Verification == 3 && item.JoinShopList.length != 1)) {
      return DEFAULT_OTHER_PIC
    } else if (item.JoinShopList.length > 0) {
      rawUrl = item.JoinShopList[0].Logo
    }
  }
  return common.formatImgUrl(rawUrl, 160, 160, 1, 100, '_raw')
}

// 领取券业态 → 配置中心 promotionCategoryId* 字段映射
var RECEIVE_PROMO_KEY_MAP = {
  social: 'promotionCategoryIdSocial',
  office: 'promotionCategoryIdOffice',
  life: 'promotionCategoryIdLife',
}

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      cuponTabsData: [
        {
          name: '我的优惠券',
          state: 1,
        },
        {
          name: '领取优惠券',
          state: 1,
        },
        {
          name: '历史优惠券',
          state: 3,
        },
      ],
      currentTab: '0',
      cuponTypeList: [
        {
          name: '所有券',
          val: 0,
        },
        {
          name: '代金券',
          val: 1,
        },
        {
          name: '折扣券',
          val: 2,
        },
        {
          name: '兑换券',
          val: 3,
        },
        {
          name: '优惠券',
          val: 4,
        },
        {
          name: '停车券',
          val: 5,
        },
        {
          name: '入场券',
          val: 7,
        },
      ],
      currentTypeItem: {
        name: '所有券',
        val: 0,
      },
      checkTypeItem: {},
      showTypePicker: true,

      // 排序标签
      sortTagList: [
        { name: '最近领取' },
        { name: '即将到期' },
      ],
      currentSortTag: 0,
      // 类型标签（顺序固定：停车券、兑换券、代金券、折扣券、礼品券、优惠券、入场券）
      typeTagList: [
        { name: '全部', val: 0 },
        { name: '停车券', val: 5 },
        { name: '兑换券', val: 3 },
        { name: '代金券', val: 1 },
        { name: '折扣券', val: 2 },
        { name: '礼品券', val: 3 },
        { name: '优惠券', val: 4 },
        { name: '入场券', val: 7 },
      ],
      currentTypeTag: 0,

      // 历史券状态筛选（仅保留已使用/已过期）
      hisStateList: [
        { name: '已使用', val: 1 },
        { name: '已过期', val: 2 },
      ],
      currentHisState: 1,

      // cuponTypes: ['所有券', '代金券', '折扣券', '兑换券', '优惠券', '停车券', '入场券'],
      // index: 0,
      // currentType: ['所有券'],
      // checkType: [],

      cuponbagList: [], //可用券
      cuponbagListHis: [], //历史券

      //每页显示的数量
      pageSize: 10,
      //第一页
      pageIndex: 1,
      //最小ID
      minID: 0,
      //是否有数据
      isData: false,
      //是否结束加载数据
      isOver: false,
      //券类型 0：代表全部
      type: 0,
      //券状态 1：代表可用券 3：代表历史券
      UseState: 1,
      //已加载数据数量
      LoadDataCount: 0,
      //是否已调用过初始化方法
      isInit: false,
      //即将过期的券是否有数据
      isAboutToExpireCoupon: false,

      isScroll: false,
      isDataTemp: false,
      isShowX: false,
      isShow: false,
      isShowD: false,

      loading: false, //上拉加载更多的loading
      refreshLoading: false, //下拉刷新页面的loading
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,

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
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      // 搜索面板中输入框是否聚焦
      searchInputFocus: false,
      // 券历史搜索
      couponHistorySearch: [],

      //埋点信息
      _st_data: {
        _cp: 'wsk_coupon/',
        _signid: 0,
        _tit: '',
      },
      currentGetCoupon: [], //最新获取的券

      // 领取优惠券tab相关（业态写死，与首页 home-member-zone 口径一致）
      receiveCateList: [
        { type: 'all', Name: '全部' },
        { type: 'life', Name: '住宅' },
        { type: 'office', Name: '办公' },
      ], // 领取优惠券业态列表
      receiveCateActive: 'all', // 当前选中业态, all 代表全部
      receivePromoConfig: null, // 首页配置的各业态领券分类(promotionCategoryId*)
      // 领取券专享筛选（由 receive-exclusive-filter 组件通过 change 事件回填）
      receiveActLabel: '', // 当前专享标签(ActLabel)，'' 表示不过滤
      receiveSort: 0, // 排序：0=正序，1=最新上架(倒序)
      // 卡级筛选（文案写死，CardTypeID 动态拉取）
      cardLevelList: [
        { name: '全部', cardTypeId: 0 },
        { name: '黑金卡', cardTypeId: 0 },
        { name: '白金卡', cardTypeId: 0 },
        { name: '金卡', cardTypeId: 0 },
        { name: '银卡', cardTypeId: 0 },
      ],
      cardLevelActive: 0, // 当前选中卡级索引，0=全部
      receiveList: [], // 领取优惠券列表
      receivePageIndex: 1,
      receivePageSize: 10,
      receiveIsOver: false,
      receiveIsData: false,
      receiveHasNoData: false,
    },

    initList: function () {
      this.setData({
        refreshLoading: true,
      })
      this._pullRefresh()
      setTimeout(() => {
        this.setData({
          //list: [],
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
        scrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
        href: `${CUtil.mDomain}/${getApp().globalData.mallId}/MyCoupon/Details?couponID=`,
        longagoUrl: `${CUtil.mDomain}/${getApp().globalData.mallId}/mycoupon/longAgo`,
        isIphoneX: getApp().globalData.isIphoneX || false,
        couponHistorySearch: JSON.parse(wx.getStorageSync('couponHistorySearch') || '[]'),
      })
      this.data.isInit = true
      this.data.checkTypeItem = this.data.cuponTypeList[0]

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
      // 如果 routes 规则匹配后传入 options.t=2，则默认激活「领取优惠券」tab
      // t=2（领取优惠券）支持未登录访问，跳过需登录的「我的优惠券」数据加载
      if (options.t == 2) {
        this._receivePhase = 1
        // stag 直接作为专享筛选条件（不改下拉选项列表，仅写入 receiveActLabel）
        if (options.stag) {
          this.setData({ receiveActLabel: decodeURIComponent(options.stag) })
        }
        // 业态标识：从首页 home-member-zone 跳转时传入，选中对应 tab 并启用两段式分页
        // 仅当 bt 命中筛选标签(全部/住宅/办公)时才选中，否则默认选中「全部」
        if (options.bt) {
          const validTypes = this.data.receiveCateList.map(c => c.type)
          this.setData({ receiveCateActive: validTypes.indexOf(options.bt) > -1 ? options.bt : 'all' })
        }
        this.setData({
          currentTab: '1',
        })
        this.getReceiveCateList()
      } else {
        this.Controllers()
      }
    },
    //阻止滚动的空函数
    preventTouchMove () {},
    changeData () {
      this.setData({
        currentTab: '0',
        //最小ID
        minID: 0,
        //是否有数据
        isData: false,
        //是否结束加载数据
        isOver: false,
        isScroll: false,
        isDataTemp: false,
        cuponbagList: [], //可用券
        cuponbagListHis: [], //历史券
        //已加载数据数量
        LoadDataCount: 0,
        //从详情页返回，修改了记录
        isReturn: true,
      })
    },
    onShow: function () {
      // 领取优惠券tab未登录时，跳过需登录的「我的优惠券」数据加载
      if (this.data.isReturn) {
        this.data.isReturn = false
        if (!(this.data.currentTab == '1' && !common.isLogin())) {
          this.Controllers()
        }
      }

      // code在onLoad中已使用即立马清掉
      // 路径中没有code则读取用户剪切板中的信息是否为MNM开头的字符串，是的话自动带入并打开添加券弹窗
      if (this.data.code) {
        this.setData({
          code: null,
        })
      }
      //删除自动输入MQM的券码交互代码zzk2024-05-09

      // 动态设置订阅消息提示栏是否显示
      this.setSubscribeMsgIsShow()
      // 未登录时不拉取最近获取的券
      if (common.isLogin()) {
        this.getCurrentCoupon()
      }
    },
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    // onPullDownRefresh: function () {
    //   this._pullRefresh();
    // },
    _pullRefresh () {
      wx.stopPullDownRefresh()
      // 领取优惠券tab单独处理刷新
      if (this.data.currentTab == '1') {
        this._receivePhase = 1
        this.setData({
          receiveList: [],
          receivePageIndex: 1,
          receiveIsOver: false,
          receiveIsData: false,
          receiveHasNoData: false,
        })
        this.getReceiveList()
        return
      }
      this.setData({
        //currentTab: '0',
        cuponbagList: [], //可用券
        cuponbagListHis: [], //历史券
        //最小ID
        minID: 0,
        //是否有数据
        isData: false,
        //是否结束加载数据
        isOver: false,
        pageIndex: 1,
        //券类型 0：代表全部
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
    },
    // 判断领取券是否即将到期（EndTime<=3天）
    checkReceiveExpiringSoon (item) {
      if (!item.EndTime) return false
      const endDate = new Date(item.EndTime.replace(/\//g, '-'))
      if (isNaN(endDate.getTime())) return false
      const today = new Date()
      today.setHours(0, 0, 0, 0)
      const endDay = new Date(endDate.getFullYear(), endDate.getMonth(), endDate.getDate())
      const diffDays = Math.ceil((endDay - today) / (1000 * 60 * 60 * 24))
      return diffDays >= 0 && diffDays <= 3
    },
    // 判断券是否即将到期（有效期<=3天）
    checkExpiringSoon (item) {
      if (!item.OverdueTime) return false
      // 格式: "2026/09/09 23:59:59"
      const endDate = new Date(item.OverdueTime.replace(/\//g, '-'))
      if (isNaN(endDate.getTime())) return false
      const today = new Date()
      today.setHours(0, 0, 0, 0)
      const endDay = new Date(endDate.getFullYear(), endDate.getMonth(), endDate.getDate())
      const diffDays = Math.ceil((endDay - today) / (1000 * 60 * 60 * 24))
      return diffDays >= 0 && diffDays <= 3
    },
    // 判断券是否为最新领取（领取时间在2周内，按自然天计算）
    checkNewReceived (item) {
      const receiveTime = item.ReceiveTime || item.receiveTime
      if (!receiveTime) return false
      const receiveDate = new Date(String(receiveTime).replace(/\//g, '-'))
      if (isNaN(receiveDate.getTime())) return false
      const today = new Date()
      today.setHours(0, 0, 0, 0)
      const receiveDay = new Date(receiveDate.getFullYear(), receiveDate.getMonth(), receiveDate.getDate())
      const diffDays = Math.ceil((today - receiveDay) / (1000 * 60 * 60 * 24))
      return diffDays >= 0 && diffDays <= 14
    },
    //获取即将到期的券
    GetAboutToExpireCoupon () {
      let postData = {},
        that = this,
        index = that.data
      postData.PageSize = 999
      postData.PageType = 2
      postData.PageIndex = 1
      postData.MallID = index.mallId
      postData.Keyword = index.asyncSearchKeyword
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetAboutToExpireCoupon`, postData, {
        successCallback: function (res) {
          if (res.d != null) {
            index.isDataTemp = true
            let list = res.d
            list.forEach(item => {
              item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
              item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
              item.toExpire = true
              item.isExpiringSoon = that.checkExpiringSoon(item)
              item.isNewReceived = that.checkNewReceived(item)
              let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo',
                defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

              //商户logo处理
              item.LogoList = CUtil.GetLogo(item, defImg)
              item.logoUrl = resolveLogoUrl(item)
              //券列表右侧描述
              let descObj = CUtil.GetRightDesc(item)
              item.isSupportMulti = descObj.isSupportMulti
              item.isShowRight = descObj.isShowRight
              item.text = descObj.text
              item.unit = descObj.unit
            })
            console.log(list)

            //加载数据
            that.setData({
              cuponbagList: list,
              isData: true,
            })
          }
          index.minID = 0
          that.GetNotAboutToExpireCoupon()
        },
        errorCallback: function (res) {
          console.log(res)
        },
      })
    },
    //获取非即将到期的券
    GetNotAboutToExpireCoupon: function () {
      let that = this,
        index = that.data,
        $mid = index.mallId
      //判断是否还需要继续加载数据
      if (index.isOver) {
        return
      }
      index.isOver = true
      let postData = {}
      postData.PageType = 2
      postData.PageIndex = index.pageIndex
      postData.PageSize = index.pageSize
      postData.MallID = $mid
      postData.Keyword = index.asyncSearchKeyword
      // 根据排序标签传参
      if (index.currentSortTag === 0) {
        postData.ReceiveTimeSort = 2
      } else if (index.currentSortTag === 1) {
        const now = new Date()
        const pad = n => String(n).padStart(2, '0')
        const begin = `${now.getFullYear()}-${pad(now.getMonth() + 1)}-${pad(now.getDate())} 00:00:00`
        const endDate = new Date(now.getFullYear(), now.getMonth(), now.getDate() + 3)
        const end = `${endDate.getFullYear()}-${pad(endDate.getMonth() + 1)}-${pad(endDate.getDate())} 23:59:59`
        postData.OverdueTimeBegin = begin
        postData.OverdueTimeEnd = end
      }
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetAboutCoupon`, postData, {
        successCallback: function (res) {
          if (!(res.d && res.d.length)) {
            let opt = {
              isOver: true,
            }
            if (index.LoadDataCount == 0) {
              (opt.isData = index.isDataTemp), (opt.hasNoData = !index.isDataTemp)
            }
            that.setData(opt)
            return
          }
          let len = res.d.length,
            list = res.d,
            minid = 0
          //设置已加载数据的数量
          index.LoadDataCount += len
          list.forEach(item => {
            item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
            item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
            let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo',
              defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

            //商户logo处理
            item.LogoList = CUtil.GetLogo(item, defImg)
            item.logoUrl = resolveLogoUrl(item)
            //券列表右侧描述
            let descObj = CUtil.GetRightDesc(item)
            item.isSupportMulti = descObj.isSupportMulti
            item.isShowRight = descObj.isShowRight
            item.text = descObj.text
            item.unit = descObj.unit
            item.isExpiringSoon = that.checkExpiringSoon(item)
            item.isNewReceived = that.checkNewReceived(item)
            //取得最小ID
            minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
          })
          console.log('---------------------', index.cuponbagList.concat(list))
          //加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagList: index.cuponbagList.concat(list),
            isOver: len < index.pageSize,
            minID: minid,
            pageIndex: ++index.pageIndex,
          })
        },
      })
    },
    //获取历史券
    GetHistoryCoupon: function () {
      let that = this,
        index = that.data,
        $mid = index.mallId
      //判断是否还需要继续加载数据
      if (index.isOver) {
        return
      }
      index.isOver = true
      var postData = {}
      postData.PageSize = index.pageSize
      postData.PageType = 2
      postData.PageIndex = index.pageIndex

      if (index.type > 0) {
        postData.CouponTypeList = [index.type]
      }
      postData.MallID = $mid
      postData.Keyword = index.asyncSearchKeyword
      // 历史券状态筛选：已使用(1)/已过期(2)
      if (index.currentHisState > 0) {
        postData.UseState = index.currentHisState
      }
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetHistoryCoupon`, postData, {
        successCallback: function (res) {
          if (!(res.d && res.d.length)) {
            let opt = {
              isOver: true,
            }
            if (index.LoadDataCount == 0) {
              (opt.isData = index.isDataTemp), (opt.hasNoData = !index.isDataTemp)
            }
            that.setData(opt)
            return
          }
          index.isData = true
          let len = res.d.length,
            list = res.d,
            minid = 0
          //设置已加载数据的数量
          index.LoadDataCount += len
          list.forEach(item => {
            item.icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
            item.TypeDesc = CUtil.GetCouponTypeName(item.Type)
            let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo',
              defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

            //商户logo处理
            item.LogoList = CUtil.GetLogo(item, defImg)
            item.logoUrl = resolveLogoUrl(item)
            item.isNewReceived = that.checkNewReceived(item)

            //取得最小ID
            minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
          })
          //加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagListHis: index.cuponbagListHis.concat(list),
            isOver: len < index.pageSize,
            minID: minid,
            pageIndex: ++index.pageIndex,
          })
        },
      })
    },
    //获取分类下的券
    GetCouponByType: function () {
      let that = this,
        index = that.data,
        $mid = index.mallId
      //判断是否还需要继续加载数据
      if (index.isOver) {
        return
      }
      index.isOver = true
      var postData = {}
      postData.PageType = 2
      postData.PageIndex = index.pageIndex
      postData.PageSize = index.pageSize
      postData.CouponTypeList = [index.type]
      postData.SearchType = index.UseState
      postData.MallID = $mid
      postData.Keyword = index.asyncSearchKeyword
      common.invokeAPI(`${CUtil.apiDomain}/mycoupon/GetCouponByType`, postData, {
        successCallback: function (res) {
          if (!(res.d && res.d.length)) {
            let opt = {
              isOver: true,
            }
            if (index.LoadDataCount == 0) {
              (opt.isData = index.isDataTemp), (opt.hasNoData = !index.isDataTemp)
            }
            that.setData(opt)
            return
          }
          index.isData = true
          let len = res.d.length,
            list = res.d,
            minid = 0
          //设置已加载数据的数量
          index.LoadDataCount += len
          list.forEach((item, list_i) => {
            list[list_i].icon = CUtil.GetCouponTypeIcon(item.Type, item.PlatformType)
            list[list_i].TypeDesc = CUtil.GetCouponTypeName(item.Type)
            let defaultLogoName = item.Type == 5 ? 'logo2' : 'logo',
              defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`
            //商户logo处理
            list[list_i].LogoList = CUtil.GetLogo(item, defImg)
            list[list_i].logoUrl = resolveLogoUrl(item)
            //券列表右侧描述
            let descObj = CUtil.GetRightDesc(item)
            list[list_i].isSupportMulti = descObj.isSupportMulti
            list[list_i].isShowRight = descObj.isShowRight
            list[list_i].text = descObj.text
            list[list_i].unit = descObj.unit
            list[list_i].isExpiringSoon = that.checkExpiringSoon(item)
            list[list_i].isNewReceived = that.checkNewReceived(item)

            //取得最小ID
            minid = minid == 0 ? item.CouponID : item.CouponID < minid ? item.CouponID : minid
          })

          //加载数据 //是否结束下拉加载数据
          that.setData({
            hasNoData: false,
            isData: true,
            cuponbagList: index.UseState == 1 ? index.cuponbagList.concat(list) : [],
            cuponbagListHis: index.UseState == 3 ? index.cuponbagListHis.concat(list) : [],
            isOver: len < index.pageSize,
            minID: minid,
            pageIndex: ++index.pageIndex,
          })
        },
      })
    },
    hidePick (e) {
      this.changetype(false)
    },
    //tab切换
    checkedTypenav: function (e) {
      var tabIndex = e.currentTarget.dataset.index
      if (this.data.currentTab != tabIndex) {
        // 切换到「我的优惠券」或「历史优惠券」tab时，未登录需先登录
        if (tabIndex != '1' && !common.isLogin()) {
          common.goAuthPage(this.pageUrl)
          return
        }
        this.setData({
          currentTab: tabIndex,
        })
        console.log(e.currentTarget.dataset.state)
        // 领取优惠券tab切换时加载分类和列表
        if (tabIndex == '1') {
          this.getReceiveCateList()
        } else {
          this.GetState(e.currentTarget.dataset.state)
        }
      }
    },
    // 排序标签点击
    handleSortTagTap (e) {
      const index = e.currentTarget.dataset.index
      if (this.data.currentSortTag === index) return
      this.setData({ currentSortTag: index })
      this.Controllers()
    },
    // 类型标签点击
    handleTypeTagTap (e) {
      const index = e.currentTarget.dataset.index
      const val = e.currentTarget.dataset.val
      if (this.data.currentTypeTag === index) return
      this.setData({ currentTypeTag: index })
      this.GetType(val)
    },
    // 历史券状态标签点击（已使用/已过期）
    handleHisStateTap (e) {
      const val = e.currentTarget.dataset.val
      // 再次点击已选中项 → 取消筛选，显示全部
      if (this.data.currentHisState === val) {
        this.setData({ currentHisState: 0 })
      } else {
        this.setData({ currentHisState: val })
      }
      this.Controllers()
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
          pageIndex: 1,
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
        //checkType: this.data.cuponTypes[val[0]],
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
        //currentType: this.data.checkType,
        currentTypeItem: this.data.checkTypeItem,
      })
      this.GetType(this.data.currentTypeItem.val)
    },
    loadMore () {
      let that = this,
        index = that.data
      // 领取优惠券tab单独处理加载更多
      if (index.currentTab == '1') {
        that.loadMoreReceive()
        return
      }
      if (index.currentTypeItem.name == '所有券' && (index.currentTab == 0 || index.currentTab == 1)) {
        if (!index.isInit) {
          return
        }
        that.GetNotAboutToExpireCoupon()
      } else if (index.currentTypeItem.name != '所有券' && (index.currentTab == 0 || index.currentTab == 1)) {
        that.GetCouponByType()
      } else if (index.currentTab == 2) {
        that.GetHistoryCoupon()
      }
    },
    //通过券类型查询的数据
    GetType: function (type) {
      let that = this,
        index = that.data
      index.type = type
      that.Controllers()
    },
    //通过券状态查询数据
    GetState: function (state) {
      let that = this,
        index = that.data
      index.UseState = state
      // 切到历史券tab时重置状态筛选为默认已使用
      if (state == 3) {
        that.setData({ currentHisState: 1 })
      }
      that.Controllers()
    },
    //路由
    Controllers: function () {
      let that = this,
        index = that.data
      index.minID = 0
      index.LoadDataCount = 0

      that.setData({
        isOver: false,
        isData: false,
        isDataTemp: false,
        hasNoData: false,
        cuponbagList: [],
        cuponbagListHis: [],
        pageIndex: 1,
      })
      if (index.type == 0 && index.UseState == 1) {
        that.GetNotAboutToExpireCoupon()
      } else if (index.type == 0 && index.UseState == 3) {
        that.GetHistoryCoupon()
      } else {
        that.GetCouponByType()
      }
    },
    // ========== 领取优惠券tab相关方法 ==========
    // 拉取首页业态领券分类配置 + 卡级列表后加载列表
    getReceiveCateList () {
      const that = this
      const needConfig = !that.data.receivePromoConfig
      const needCard = that.data.cardLevelList[1].cardTypeId === 0
      const tasks = []
      if (needConfig) {
        tasks.push(
          getHomeConfig()
            .then(cfg => ({ cfg: cfg || {} }))
            .catch(() => ({ cfg: {} }))
        )
      } else {
        tasks.push(Promise.resolve({ cfg: that.data.receivePromoConfig }))
      }
      if (needCard) {
        tasks.push(
          getMemberCardConfigs({})
            .then(res => ({ cardList: (res && res.d) || [] }))
            .catch(() => ({ cardList: [] }))
        )
      } else {
        tasks.push(Promise.resolve({ cardList: null }))
      }
      Promise.all(tasks).then(results => {
        const cfg = results[0].cfg
        const cardList = results[1].cardList
        const patch = {}
        if (needConfig) patch.receivePromoConfig = cfg
        // 卡级列表：接口返回升序(银/金/白金/黑金)，反转为黑金/白金/金/银对应写死文案
        if (cardList && cardList.length) {
          const reversed = cardList.slice().reverse()
          patch.cardLevelList = that.data.cardLevelList.map((item, i) => {
            if (i === 0) return item
            const card = reversed[i - 1]
            return { name: item.name, cardTypeId: card ? card.ID : 0 }
          })
        }
        if (Object.keys(patch).length) that.setData(patch)
        that.getReceiveList()
      })
    },
    // 领取优惠券业态点击
    handleReceiveCateTap (e) {
      const { type } = e.currentTarget.dataset
      if (this.data.receiveCateActive === type) return
      this._receivePhase = 1
      this.setData({
        receiveCateActive: type,
        receiveList: [],
        receivePageIndex: 1,
        receiveIsOver: false,
        receiveIsData: false,
        receiveHasNoData: false,
      })
      this.getReceiveList()
    },
    // 卡级筛选点击
    handleCardLevelTap (e) {
      const { index } = e.currentTarget.dataset
      if (this.data.cardLevelActive === index) return
      this.setData({ cardLevelActive: index })
      this.resetReceiveAndReload()
    },
    // 最新上架排序切换
    handleReceiveSortTap () {
      this.setData({ receiveSort: this.data.receiveSort === 1 ? 0 : 1 })
      this.resetReceiveAndReload()
    },
    // 重置领取列表分页状态并重新拉取
    resetReceiveAndReload () {
      this._receivePhase = 1
      this.setData({
        receiveList: [],
        receivePageIndex: 1,
        receiveIsOver: false,
        receiveIsData: false,
        receiveHasNoData: false,
      })
      this.getReceiveList()
    },
    // 专享筛选组件 change 回调：回填 ActLabel/Sort 并重新拉取
    onReceiveFilterChange (e) {
      const { actLabel, sort } = e.detail
      this.setData({
        receiveActLabel: actLabel || '',
        receiveSort: sort || 0,
      })
      this.resetReceiveAndReload()
    },
    // 依据当前业态与首页配置，构造 getXtdActList 的分类过滤参数（phase1：本业态）
    // - all: 不传任何分类过滤（全量）
    // - social(商业): 反选 office+life 分类（ExcludeCategoryIDList/ExcludeSubCategoryIDList）
    // - office/life: 按自身配置包含取数（CategoryIDList/SubCategoryIDList）
    buildReceiveCateParams () {
      const { receiveCateActive, receivePromoConfig } = this.data
      const cfg = receivePromoConfig || {}
      if (receiveCateActive === 'all') return {}
      if (receiveCateActive === 'social') {
        const officeRaw = cfg[RECEIVE_PROMO_KEY_MAP.office] || ''
        const lifeRaw = cfg[RECEIVE_PROMO_KEY_MAP.life] || ''
        const { categoryIds, subCategoryIds } = collectCategoryIds(officeRaw, lifeRaw)
        return {
          ExcludeCategoryIDList: categoryIds.length ? categoryIds : null,
          ExcludeSubCategoryIDList: subCategoryIds.length ? subCategoryIds : null,
        }
      }
      const raw = cfg[RECEIVE_PROMO_KEY_MAP[receiveCateActive]] || ''
      const { categoryIds, subCategoryIds } = collectCategoryIds(raw)
      return {
        CategoryIDList: categoryIds.length ? categoryIds : null,
        SubCategoryIDList: subCategoryIds.length ? subCategoryIds : null,
      }
    },
    // phase2 参数（余下数据）：与 buildReceiveCateParams 互逆
    // - all: 无 phase2
    // - social: 包含 office+life 分类（CategoryIDList/SubCategoryIDList）
    // - office/life: 排除自身分类（ExcludeCategoryIDList/ExcludeSubCategoryIDList）
    buildReceiveCateParamsPhase2 () {
      const { receiveCateActive, receivePromoConfig } = this.data
      const cfg = receivePromoConfig || {}
      if (receiveCateActive === 'all') return {}
      if (receiveCateActive === 'social') {
        const officeRaw = cfg[RECEIVE_PROMO_KEY_MAP.office] || ''
        const lifeRaw = cfg[RECEIVE_PROMO_KEY_MAP.life] || ''
        const { categoryIds, subCategoryIds } = collectCategoryIds(officeRaw, lifeRaw)
        return {
          CategoryIDList: categoryIds.length ? categoryIds : null,
          SubCategoryIDList: subCategoryIds.length ? subCategoryIds : null,
        }
      }
      const raw = cfg[RECEIVE_PROMO_KEY_MAP[receiveCateActive]] || ''
      const { categoryIds, subCategoryIds } = collectCategoryIds(raw)
      return {
        ExcludeCategoryIDList: categoryIds.length ? categoryIds : null,
        ExcludeSubCategoryIDList: subCategoryIds.length ? subCategoryIds : null,
      }
    },
    // 获取领取优惠券列表（数据源与首页 home-member-zone 一致：getXtdActList UsedForType=2）
    getReceiveList () {
      const that = this
      if (that.data.receiveIsOver) return
      const phase = that._receivePhase || 1
      // 取消两段式分页：各业态仅按自身分类取数一次(住宅/办公用 CategoryIDList，商业用 Exclude)，不再补余下数据
      const hasPhase2 = false
      const postData = {
        UsedForType: 2,
        Type: 2,
        Sort: 6,
        ActLabel: that.data.receiveActLabel || null,
        ActSelLabel: null,
        StartTime: null,
        EndTime: null,
        PageIndex: that.data.receivePageIndex,
        PageSize: that.data.receivePageSize,
        // 卡级筛选：仅当用户选中具体卡级(>0)且对应 ID 已拉取到时传
        CardTypeID: (that.data.cardLevelActive > 0 && that.data.cardLevelList[that.data.cardLevelActive] && that.data.cardLevelList[that.data.cardLevelActive].cardTypeId > 0)
          ? that.data.cardLevelList[that.data.cardLevelActive].cardTypeId
          : null,
        ...(phase === 1 ? that.buildReceiveCateParams() : that.buildReceiveCateParamsPhase2()),
      }
      getXtdActList(postData)
        .then(res => {
          let proList = (res && Array.isArray(res.d) ? res.d : []).slice()
          for (let i = 0; i < proList.length; i++) {
            proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/promotion/detail?id=${proList[i].ID}`
            if (common.isNullOrEmpty(proList[i].Photo)) {
              proList[i].Photo = 'https://res.mallcoo.net/custom_mini/10763/images/coupon-default.png'
            } else {
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 180, 180, 1, 100, '_raw')
            }
            proList[i].captiontime = `${common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd')}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
            proList[i].isExpiringSoon = that.checkReceiveExpiringSoon(proList[i])
            // 标签口径与活动列表一致：取接口 ActLabels，命中专享前缀显示图标，其余 3 色循环
            proList[i].tags = formatLabels(proList[i].ActLabels)
          }
          const isLastPage = proList.length < that.data.receivePageSize
          const newList = that.data.receiveList.concat(proList)

          // 两段式 phase1 到末页 → 切换 phase2 自动加载
          if (phase === 1 && hasPhase2 && isLastPage) {
            that._receivePhase = 2
            that.setData({
              receiveList: newList,
              receivePageIndex: 1,
              receiveIsOver: false,
              receiveIsData: newList.length > 0,
              receiveHasNoData: false,
            })
            that.getReceiveList()
            return
          }

          that.setData({
            receiveList: newList,
            receiveIsOver: isLastPage,
            receiveIsData: newList.length > 0,
            receiveHasNoData: newList.length === 0,
            receivePageIndex: that.data.receivePageIndex + 1,
          })
        })
        .catch(res => {
          console.log('getReceiveList error', res)
        })
    },
    // 领取优惠券列表加载更多
    loadMoreReceive () {
      this.getReceiveList()
    },
    // 领取券按钮点击
    handleReceiveCoupon (e) {
      const url = e.currentTarget.dataset.url
      if (url) {
        this.gotoPage(e)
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

    // 添加券按钮
    handleOpenAddCouponPop () {
      // 添加券至券包需登录，未登录时引导登录
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      const that = this
      wx.getClipboardData({
        complete: res => {
          if (res.data && res.data.indexOf('MQM') === 0) {
            that.setData({
              addCouponPopIsShow: true,
              couponCodeIsFocus: false,
              couponCodeValue: res.data,
            })
            that.handleInputCoupon({
              detail: {
                value: res.data,
              },
            })
          } else {
            that.setData({
              addCouponPopIsShow: true,
              couponCodeIsFocus: true,
            })
          }
        },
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
      common.scanQRCode(res => {
        let content = ''
        if (res.result.indexOf('code=') !== -1) {
          // 结果为可扫码券码
          content = res.result.split('code=')[1]
        } else {
          // 结果为券码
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
      let postData = {},
        that = this,
        index = that.data
      postData.Code = index.couponCodeValue.replace(/-/g, '') // 去掉"-"后的值才是真正的提交券码
      postData.MallID = index.mallId
      common.invokeAPI(`${app.globalData.domain}api/couponcodeexport/codeexchange/exchange`, postData, {
        successCallback: function (res) {
          that.setData({
            confirmAddBtnLoading: false,
          })
          if (res.m === 1 && res.d.bizCode === 1) {
            // 添加成功
            const data = common.transformObjectPropertyFirstWordToUpperCase(res.d.data.couponRuleDetailDto) // 这个接口返回的字段首字母不是大写的，需要这个方法转一下才能统一
            data.CouponID = data.CouponId // 统一方法转完之后发现 券ID 这个字段比较特殊，需要CouponID这样子，因此特殊处理下这一个字段

            data.isNew = true // 手动添加的券

            data.icon = CUtil.GetCouponTypeIcon(data.Type, data.PlatformType)
            data.TypeDesc = CUtil.GetCouponTypeName(data.Type)
            const defaultLogoName = data.Type == 5 ? 'logo2' : 'logo',
              defImg = `${that.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`

            data.LogoList = CUtil.GetLogo(data, defImg) //商户logo处理
            data.logoUrl = resolveLogoUrl(data)

            const descObj = CUtil.GetRightDesc(data) //券列表右侧描述
            data.isSupportMulti = descObj.isSupportMulti
            data.isShowRight = descObj.isShowRight
            data.text = descObj.text
            data.unit = descObj.unit
            data.isExpiringSoon = that.checkExpiringSoon(data)
            data.isNewReceived = true // 手动添加的券视为最新领取

            that.setData({
              cuponbagList: [data].concat(that.data.cuponbagList),
              isData: true,
              hasNoData: false,
            })
            that.handleCloseAddCouponPop()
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

    // 动态设置订阅消息提示栏是否显示
    async setSubscribeMsgIsShow () {
      const needReAuth = await common.getSubscribeMessageAuth({ msgkey: 1100 })
      const templist = this.data.subscribeMessageConfig.find(item => item.msgkey === 1100).template
      const subscribeMsgIsShow = needReAuth && templist?.templateList?.length > 0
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
      this.setData(
        {
          asyncSearchKeyword: '',
        },
        function () {
          that.handleSearchPanelConfirm()
        }
      )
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
      this.setData(
        {
          asyncSearchKeyword: keyword,
        },
        function () {
          that.handleSearchPanelConfirm()
        }
      )
    },

    // 搜索面板触发历史关键词清空
    handleSearchPanelHistoryDel () {
      this.data.couponHistorySearch = []
      this.setData({
        couponHistorySearch: this.data.couponHistorySearch,
      })
      wx.setStorageSync('couponHistorySearch', JSON.stringify(this.data.couponHistorySearch))
    },
    //获取最近获取的券
    getCurrentCoupon () {
      this.setData({
        currentGetCoupon: [],
      })
      common.invokeAPI(
        `${CUtil.mDomain}/api/MyCoupon/GetMyCouponLatestRuleList`,
        {
          mallID: this.data.mallId,
          userId: '',
          platformTypeList: [],
        },
        {
          successCallback: res => {
            console.log('resdddd', res)
            if (res?.m === 1 && res?.d?.length) {
              res.d.forEach(item=>{
                item.showName = item.Name?.length > 20 ? `${item.Name.slice(0, 20)}...` : item.Name         
              })
              this.setData({
                currentGetCoupon: res.d,
              })
            }
          },
        }
      )
    },
  })
)
