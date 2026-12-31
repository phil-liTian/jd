const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const { getCustomConfig } = require('../../../extra/apis/common')
const api = require('../../../utils/config/api.js')
const { generateQRCodeDataURL } = require('./qrcode-svg')
const privacyConfig = require('../../../utils/app/privacyAgreement.js')

const removeImgSize = url => {
  if (!url || typeof url !== 'string') return url
  return url.replace(/(\|\d+)+$/, '')
}
const addHref = (type, id, href) => {
  switch (type) {
  case 1:
    return {
      href: `${getApp().globalData.domain}a/hui/${
        getApp().globalData.mallId
      }/activity/detailV2?id=${id}`,
      eventarg: '',
    }
  case 2:
    return {
      href: `${getApp().globalData.domain}a/tuan/${
        getApp().globalData.mallId
      }/tuan/detail?tid=${id}`,
      eventarg: '',
    }
  case 3:
    return {
      //芸豆商城
      href: `${getApp().globalData.domain}a/gift/${
        getApp().globalData.mallId
      }/detail?gid=${id}`,
      eventarg: 'GiftClickGift',
    }
  case 4:
    return {
      href: href && href.Url ? href.Url : href,
      eventarg: '',
    }
  default:
    return {}
  }
}
let timer = null
Page(
  master.build({
    data: {
      messageUrl: `${getApp().globalData.domain}a/user/${
        getApp().globalData.mallId
      }/Notice/List`, //消息中心链接
      showAnimal: false, //是否显示开屏动画
      statusBarHeight: getApp().globalData.statusBarHeight,
      btnList: [
        {
          icon:
            'https://i1.mallcoo.cn/sp_mall/8b94x96a-b224-43c6-8cdb-229b11b4df67.png',
          name: '首页',
          url: '',
        },
        {
          icon:
            'https://i1.mallcoo.cn/sp_mall/879ex4d6-2922-4e7d-b2f5-7c5010615510.png',
          name: '品牌',
          url: `${getApp().globalData.domain}a/home/${
            getApp().globalData.mallId
          }/shop/list`,
        },
        {
          icon:
            'https://i1.mallcoo.cn/sp_mall/8c95xd16-a93b-4184-a3e0-2b73e9dd1e73.png',
          name: '',
          url: `${getApp().globalData.domain}a/user/${
            getApp().globalData.mallId
          }/Right/Privilege`,
        },
        {
          icon:
            'https://i1.mallcoo.cn/sp_mall/8796x1aa-9cd5-4a69-a8c4-8a0be34899cd.png',
          name: '服务',
          url: `${getApp().globalData.domain}a/service/${
            getApp().globalData.mallId
          }/service/index`,
        },
        {
          icon:
            'https://i1.mallcoo.cn/sp_mall/889axced-d62d-4138-bfd5-dc380354ab90.png',
          name: '我的',
          url: `${getApp().globalData.domain}a/user/${
            getApp().globalData.mallId
          }/center`,
        },
      ],
      currentHomeConfig: {},
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      isFirstIn: true, //是否首次进入
      ua_page: 'home',
      pageJson: [],
      isNewTemplate: false, //接口 PageItemList 含 PageAsse==998 标识 → 新版首页模板,控制8组件白名单是否渲染
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, //会员消息相关
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', //会员卡条形码
        qrCodeUrl: '', //会员卡二维码
        cardNo: '', //卡号
        cardTitle: '', //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) /
          2}px`,
      },
      urlJson: {}, //跳转地址集合
      giftHide: false, //礼包是否关闭
      giftMemerberHide: false, //完善个人资料是否关闭
      countdown: '刷新', //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      ref: true, //是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      //测试绑定手机号码
      isShowPhone: false,
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      nearbyMallInfo: null, //离用户最近的商场信息（首页弹窗使用）
      popShow: false, //弹窗广告的切换
      longImgPageIndex: 1, //长图的pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData: {},
      setListInterval: '',
      qrCodeShowLoading: false,
      isShowDistributionInfo: false,
      IsGrayTheme: '',
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },
        {
          msgkey: 204,
          template: null,
        },
        {
          msgkey: 503,
          template: null,
        },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'home',
      centerUrl: `${getApp().globalData.domain}/a/user/${
        getApp().globalData.mallId
      }/center`,
      quanNum: 0,
      // 未登录时 getUserInfo 不会执行,这里给个默认头像兜底,登录后由 getUserInfo 覆盖
      userInfo: { Avatar: 'https://i1.mallcoo.cn/sp_mall/88ba9415-6de3-421d-a89c-b9f97bf95131.png' },
      tabsList: [
        {
          name: '活动列表',
          value: 1,
          // reqUrl:`${api.ApiRootUrl_Hui_Promotion}GetProIndexList`,
          // orderKey:'activeOrder',
          // params:{
          //   MallID: getApp().globalData.mallId,
          //   Type: '1',
          //   dataType: 0,
          //   orderField: 1,
          //   pageIndex: 1,
          //   pageSize: 10,
          // },
          orderKey: 'activeOrder',
          reqUrl: `${api.ApiRootUrl_Hui_Promotion}GetList`,
          route: `${getApp().globalData.domain}a/hui/${
            getApp().globalData.mallId
          }/promotion/list?t=1&cateID=-2`,
          params: {
            MallID: getApp().globalData.mallId,
            CategoryID: -2,
            SubCategoryID: '-1',
            Type: '1',
            dataType: 0, //0正常有效期内数据 1 已售罄结束
            orderField: 1,
            pageIndex: 1,
            pageSize: 10,
            timeType: 0,
          },
        },
        {
          name: '团购列表',
          value: 2,
          reqUrl: `${api.ApiRootUrl_Tuan}Tuan/List`,
          orderKey: 'tuanOrder',
          route: `${getApp().globalData.domain}a/tuan/${
            getApp().globalData.mallId
          }/tuan/index`,
          params: {
            MallId: getApp().globalData.mallId,
            CategoryId: 0,
            PageIndex: 0,
            Count: 10,
            DataSource: 10,
            QueryCategory: false,
            QueryListType: false,
            DataType: 1, //0、默认；1、有效且有库存；2、展示期间类无库存or过期了
          },
        },
        {
          name: '荟豆商城',
          value: 3,
          reqUrl: `${api.ApiRootUrl_Gift}giftmanager/GetGiftInfoList`,
          orderKey: 'yunOrder',
          route: `${getApp().globalData.domain}a/gift/${
            getApp().globalData.mallId
          }/list`,
          params: {
            mid: getApp().globalData.mallId,
            pi: 1,
            ps: 10,
            cid: '',
            bs: '',
            ce: 0,
            InStock:true, //true 有库存 false 无库存 不传全部数据混在一起按权重排序
          },
        },
        {
          name: '花海社群',
          value: 4,
          reqUrl: '',
          orderKey: 'huasortOrder',
          params: {},
        },
      ],
      currentTab: 1,
      listData: [],
      allTabsData: {},
      showTabsBox: false,
      jifen: getApp().globalData.jifen || '荟豆',
      quanUrl: `${getApp().globalData.domain}a/coupon/${
        getApp().globalData.mallId
      }`,
      floatIcon: (() => {
        const sys = wx.getSystemInfoSync()
        const targetArea = parseInt((sys.screenWidth / 750) * 106)
        return {
          show: false,
          movex: sys.safeArea.right - targetArea,
          movey: sys.safeArea.bottom - 100 - targetArea,
          url: '',
          _timeStamp: 0,
        }
      })(),
    },
    // 金刚区按钮链接：用当前 mallId 动态生成，切场后调用即可刷新
    buildKingkongUrls () {
      const domain = getApp().globalData.domain
      const mallId = getApp().globalData.mallId
      return [
        `${domain}v/park/index/index?mid=${mallId}`, //停车
        `${domain}a/newPoints/${mallId}/newPoints/index`, //快速积芸豆
        `${domain}a/user/${mallId}/point/list`, //芸豆查询
        `${domain}v/coupon/mycoupon/index?mid=${mallId}`, //我的券包
        `${domain}v/user/checkin/index/index?mid=${mallId}`, //签到
        '',
        '',
        '', //one 蛇口
      ]
    },
    // 切场后重建首页所有写死 mallId 的 URL 字段，保证跳转 mallId 与当前商场一致
    refreshMallUrls () {
      const domain = getApp().globalData.domain
      const mallId = getApp().globalData.mallId
      // 底部 tab bar 的跳转 url（品牌/权益/服务/我的）
      const btnList = this.data.btnList.map((item, idx) => {
        if (idx === 0) return item // 首页 tab，url 为空
        return { ...item, url: item.url ? item.url.replace(/(\/a\/[a-z]+\/)\d{5}(\/|\?)/, `$1${mallId}$2`) : item.url }
      })
      // tabsList 的 route/params 动态注入当前 mallId
      const tabsList = this.data.tabsList.map(item => {
        if (!item.value || item.value === 4) return item
        const route = item.route
          ? item.route.replace(/(\/a\/[a-z]+\/)\d{5}(\/|\?)/, `$1${mallId}$2`)
          : item.route
        const params = { ...(item.params || {}), MallID: mallId, MallId: mallId, mid: mallId }
        return { ...item, route, params }
      })
      this.setData({
        messageUrl: `${domain}a/user/${mallId}/Notice/List`,
        centerUrl: `${domain}/a/user/${mallId}/center`,
        quanUrl: `${domain}a/coupon/${mallId}`,
        btnList,
        tabsList,
      })
    },
    //获取当前mallid name
    async getCurrentMall () {
      // const {m,d} = await common.invokeAPI(`${getApp().globalData.domain}api/home//Mall/Get`,{ID: getApp().globalData.mallId})
      const {
        d: { data, bizCode },
      } = await common.invokeAPI(
        `${
          getApp().globalData.domain
        }api/paas-custom/CaseNameConfig/GetCaseNameConfigListByGroup`,
        { MallId: getApp().globalData.mallId }
      )
      if (bizCode === 1) {
        const item = data.find(i => i.mallId === getApp().globalData.mallId)
        this.setData({
          // city:City,
          mallName: item.caseName,
        })
      }
    },
    onReady: function () {
      // tabs 数据在 getHomeData 回调中统一获取
    },
    loadData () {
      const item = this.data.tabsList.find(
        i => i.value === this.data.currentTab
      )
      item.route && common.goRoutePage(item.route)
    },
    // 自定义浮标触摸开始
    floatNaviTouchStart (e) {
      this.setData({ 'floatIcon._timeStamp': e.timeStamp })
    },
    // 自定义浮标拖拽移动
    floatNaviTouchMove (e) {
      const SystemInfo = wx.getSystemInfoSync()
      const targetArea = parseInt((SystemInfo.screenWidth / 750) * 106)
      let movex = e.changedTouches[0].clientX - targetArea / 2
      let movey = e.changedTouches[0].clientY - targetArea / 2
      const safeArea = SystemInfo.safeArea
      if (movex <= safeArea.left) movex = safeArea.left
      if (movex >= safeArea.right - targetArea)
        movex = safeArea.right - targetArea
      if (movey <= safeArea.top + 44) movey = safeArea.top + 44
      if (movey >= safeArea.bottom - 44 - targetArea)
        movey = safeArea.bottom - 44 - targetArea
      this.setData({ 'floatIcon.movex': movex, 'floatIcon.movey': movey })
    },
    // 自定义浮标触摸结束（点击跳转）
    floatNaviTouchEnd (e) {
      const { floatIcon } = this.data
      if (e.timeStamp - floatIcon._timeStamp < 200) {
        if (floatIcon.url) {
          const common = require('../../../utils/common.js')
          common.goRoutePage(floatIcon.url)
        }
      }
    },
    // 重写混入的 changeCodeStatus：脱离 pageJson/PageAsse==19，
    // 直接用页面级 codeJson 驱动 userQRCCode 弹窗（getMallCard 的 type=1 分支）
    changeCodeStatus (e) {
      const { codeJson } = this.data
      if (!codeJson.codeHide) {
        this.codeClose()    // 展开中 → 关闭
      } else {
        this.getMallCard(e) // 隐藏中 → 拉会员卡并展开
      }
    },

    changeTab (e) {
      const {
        currentTarget: {
          dataset: {
            value: { value },
          },
        },
      } = e
      this.setData(
        {
          currentTab: value,
        },
        () => {
          this.getListData()
        }
      )
    },
    // 统一处理数据结构
    handlerData (val, type, isFallback) {
      // 1 活动 2 团购 3 商城 4 花海
      const map = {
        1: {
          id: 'ID',
          name: 'Name',
          img: 'Photo',
        },
        2: {
          id: 'Id',
          name: 'Name',
          img: 'SmallImageList',
        },
        3: {
          id: 'id',
          name: 'n',
          img: 'HomeThumbnail',
        },
        4: {
          id: 'id',
          name: 'title',
          img: 'photo',
          href: 'photoLink',
        },
      }
      let data = []
      if (Array.isArray(val)) {
        data = val
      } else {
        data = val.PromotionModelList || val.Tuans || []
      }
      // 团购售罄/结束判断依赖服务端时间与 ShowSoldout 开关（非数组响应 d 上携带）
      const serverMs = !Array.isArray(val) && val.ServerTime ? +new Date(val.ServerTime * 1000) : Date.now()
      const showTuanSoldout = !Array.isArray(val) ? val.ShowSoldout !== false : true
      return data.map(i => {
        let imgUrl = common.formatImgUrl(i[map[type].img], 150, 200, 4)
        // if (i.iht) {
        //   imgUrl = common.formatImgUrl(i.tn, 150, 200, 4)
        // }
        const item = {
          id: i[map[type].id],
          name: i[map[type].name],
          imgUrl: imgUrl,
          tabType: type,
          ...addHref(type, i[map[type].id], i[map[type].href]),
        }
        // 金额字段：3 荟豆商城（对齐 gift/index_c：主价以 DiscountPrice 是否存在为准，无优惠价回退原价 b/PayMoney）
        if (type === 3) {
          const discount = i.DiscountPrice
          const hasDiscount = discount !== null && discount !== undefined
          const integralOrg = hasDiscount ? discount.Bonus : i.b
          const payMoneyOrg = hasDiscount ? discount.Price : i.PayMoney
          item.integralOrg = integralOrg
          item.integral = common.numSeparateFormat(integralOrg)
          item.payType = i.PayType
          item.payMoneyOrg = payMoneyOrg
          item.payMoney = common.numSeparateFormat(payMoneyOrg)
        } else if (type === 2) {
          // 复用 list 接口原始字段推导 showPriceOnly/payScore/payAmount，
          // 价格展示结构与 tuan/detail 保持一致：纯价格 / 积分+金额 / 原价划线
          const jifen = getApp().globalData.jifen || '荟豆'
          let showPriceOnly = true
          let payScore = 0
          let payAmount = 0
          if (i.IsCompatFullScore) {
            showPriceOnly = false
            if (i.Type == 2) {
              if (!i.IsAllowScoreDeduct) {
                payAmount = i.GroupPrice
              } else {
                payScore = i.GroupPayScore
                payAmount = i.GroupPayAmount
                if (i.IsAllowDynamicDeduct) {
                  payAmount = i.GroupPrice
                  payScore = 0
                }
              }
            } else if (!i.IsAllowDynamicDeduct && i.IsAllowScoreDeduct) {
              payScore = i.TuanPayScore
              payAmount = i.TuanPayAmount
            } else {
              showPriceOnly = true
            }
          }
          const showPrice = i.Type == 2 ? i.GroupPrice : i.Price
          item.payType = 1
          item.integralOrg = 0
          item.payMoney = common.numSeparateFormat(showPrice)
          item.tuanType = i.Type
          item.showPriceOnly = showPriceOnly
          item.hasPayScore = payScore > 0
          item.payScoreText = item.hasPayScore ? common.numSeparateFormat(payScore) : ''
          item.hasPayAmount = payAmount > 0
          item.payAmountText = item.hasPayAmount ? common.numSeparateFormat(payAmount) : ''
          item.showPrice = common.numSeparateFormat(showPrice)
          item.hasMarketPrice = i.MarketPrice != null && i.MarketPrice > 0
          item.marketPrice = item.hasMarketPrice ? common.numSeparateFormat(i.MarketPrice) : ''
          item.jifen = jifen
        }
        // 售罄/结束标记（用于列表遮罩展示）
        if (type === 1) {
          // 活动：Status=3 已结束；回退查的 dataType:1 均为已售罄/结束数据
          if (i.Status === 3 || isFallback) {
            item.soldOut = true
            item.stateTag = '活动结束'
          }
        } else if (type === 2) {
          // 团购：超过结束时间→已结束；期间内无库存→已售罄（与 tuan/index 判定一致）
          const endMs = i.EndTime ? +new Date(i.EndTime * 1000) : 0
          const groupMasters = i.GroupMasterInfos || []
          if (endMs && serverMs > endMs) {
            item.soldOut = true
            item.stateTag = '已结束'
          } else if (showTuanSoldout && i.Stock === 0 && groupMasters.length <= 0) {
            item.soldOut = true
            item.stateTag = '已售罄'
          }
        } else if (type === 3) {
          // 商城：库存≤0 或 限购库存≤0 →已售罄
          const limitType = i.LimitStockType || 0
          const limitCount = i.LimitStockCount || 0
          if ((i.sc || 0) <= 0 || (limitType !== 0 && limitCount <= 0)) {
            item.soldOut = true
            item.stateTag = '已售罄'
          }
        }
        return item
      })
    },
    // 并发获取所有 tab 的数据，完成后更新 hasData 标志和整块显隐
    // 注: 3 个 tab 主请求已用 Promise.all 并发; 各 tab 内 fallback 为条件串行(仅 <4 条时触发)。
    async getAllTabsData (){
      const {tabsList, huahaiList} = this.data
      const mallId = getApp().globalData.mallId
      const VALID_MIN = 4   // 有效数据不足此数则补查历史已售罄/已结束数据
      const PAGE_MAX = 10   // 合并后最多展示条数（与各 tab pageSize 一致）
      // 各 tab 不足有效数据时，补查已售罄/已结束数据的参数覆盖
      const fallbackOverride = {
        1: { dataType: 1 },      // 活动：0 有效期内→1 已售罄/结束
        2: { DataType: 2 },      // 团购：1 有效且有库存→2 无库存/过期
        3: { InStock: false },   // 商城：true 有库存→false 无库存
      }
      const allTabsData = {}
      await Promise.all(tabsList.map(async (item) => {
        if (item.value !== 4) {
          // 动态注入当前 mallId，防止切换商场后 params 里还是旧值
          const params = { ...item.params, MallID: mallId, MallId: mallId, mid: mallId }
          const {m, d} = await common.invokeAPI(item.reqUrl, params)
          let list = m === 1 ? this.handlerData(d, item.value, false) : []
          // 有效数据不足 VALID_MIN 个时，补查已售罄/已结束数据拼到末尾，去重后补满一页
          if (list.length < VALID_MIN && fallbackOverride[item.value]) {
            const fbParams = { ...params, ...fallbackOverride[item.value] }
            const fb = await common.invokeAPI(item.reqUrl, fbParams)
            if (fb.m === 1) {
              const seen = new Set(list.map(i => i.id))
              const soldoutList = this.handlerData(fb.d, item.value, true)
                .filter(i => !seen.has(i.id))
              list = list.concat(soldoutList)
            }
          }
          // 统一限制每个 tab 最多展示 PAGE_MAX 条（兜底接口返回超量）
          allTabsData[item.value] = list.slice(0, PAGE_MAX)
        } else {
          allTabsData[item.value] = this.handlerData(huahaiList || [], 4, false)
        }
      }))
      const newTabsList = tabsList.map(item => ({
        ...item,
        hasData: (allTabsData[item.value] || []).length > 0,
      }))
      const showTabsBox = newTabsList.some(item => item.hasData)
      const firstValidTab = newTabsList.find(item => item.hasData)
      const currentTab = firstValidTab
        ? firstValidTab.value
        : this.data.currentTab
      const listData = allTabsData[currentTab] || []
      this.setData(
        {
          allTabsData,
          tabsList: newTabsList,
          showTabsBox,
          currentTab,
          listData,
        }
      )
    },
    //请求tab列表（切换 tab 时从缓存取数据）
    getListData () {
      const { allTabsData, currentTab } = this.data
      const listData = allTabsData[currentTab] || []
      this.setData({ listData })
    },
    //覆盖标准 pageExt.gotoPage：活动/优惠组件"查看更多"原指向活动优惠首页(/promotion/index)，改写为对应列表页
    gotoPage (e) {
      let url = e.currentTarget.dataset.url
      if (url) {
        if (url.indexOf('/promotion/index?t=1') > -1) {
          //活动组件"查看更多" → 活动列表
          url = url.replace('/promotion/index?t=1', '/promotion/list?t=1&cateID=-2')
        } else if (url.indexOf('/promotion/index?t=2') > -1) {
          //优惠组件"查看更多" → 优惠列表（定位到"全部"tab，cateID=-2 与活动列表一致）
          url = url.replace('/promotion/index?t=2&orderF=5&IsNew=true', '/promotion/list?t=2&cateID=-2')
        }
      }
      common.goRoutePage(url, e.currentTarget.dataset.routeType || e.currentTarget.dataset.routetype, false, this.needAuth)
    },
    //活动列表（覆盖标准 initPageData.getActivityList：图片取 HeadImage 而非 Photo）
    getActivityList (obj) {
      const that = this
      const postData = {
        MallID: getApp().globalData.mallId,
        Type: 1,
        shopID: null,
        CategoryID: -1,
        pageIndex: 1,
        pageSize: obj.ExhibitNum ? obj.ExhibitNum : 2,
        orderField: 6,
        timeType: 0,
        isNeedSign: null,
        dataType: 0,
      }
      common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetList`, postData, {
        successCallback: function (res) {
          const result = res.d
          const proList = result.PromotionModelList ? result.PromotionModelList : []
          if (proList && proList.length > 0) {
            for (let i = 0; i < proList.length; i++) {
              const version = proList[i].Version
              if (version == 2) {
                proList[i].href = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${proList[i].ID}`
              } else {
                proList[i].href = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${proList[i].ID}`
              }
              proList[i].HeadImage = common.formatImgUrl(proList[i].HeadImage, 670, 280, 1, 100, '_raw')
              proList[i].captiontime = `${common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd')}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (const n in proList[i].Avatars) {
                  if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  }
                }
              }
            }
          }
          const pageJson = that.data.pageJson
          for (const i in pageJson) {
            if (pageJson[i] && pageJson[i].PageAsse == 15) {
              pageJson[i].activityList = proList
              pageJson[i].activityUrl = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=1`
            }
          }
          that.setData({ pageJson: pageJson })
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    //积分换礼（覆盖标准 initPageData.getGiftInfo：价格口径对齐首页 list_wrap 荟豆商城与 gift/index_c）
    //优惠价以 DiscountPrice 是否存在为准，无则回退原价 b/PayMoney；统一 numSeparateFormat 千分位
    getGiftInfo (obj) {
      const that = this
      const postData = {
        mid: getApp().globalData.mallId,
        pi: 1,
        ps: obj.ExhibitNum ? obj.ExhibitNum : 3,
        cid: '',
        bs: '',
        ce: 0,
        InStock: true,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/gift/giftmanager/GetGiftInfoList`, postData, {
        successCallback: function (res) {
          const result = res.d
          const giftList = []
          for (let i = 0; i < result.length; i++) {
            let imgUrl = common.formatImgUrl(result[i].p, 375, 375, 1)
            if (result[i].iht) {
              imgUrl = common.formatImgUrl(result[i].tn, 375, 375, 1)
            }
            // 优惠价以 DiscountPrice 对象是否存在为准；无优惠价回退到原价 b / PayMoney
            const discount = result[i].DiscountPrice
            const hasDiscount = discount !== null && discount !== undefined
            const priceOrg = hasDiscount ? discount.Bonus : result[i].b
            const priceRmbOrg = hasDiscount ? discount.Price : result[i].PayMoney
            let IsBegin = false
            const NowDate = new Date()
            const OnlineData = Date.parse(result[i].OnlineTime.replace(/\-/g, '/'))
            const ExchangeStartData = common.isNullOrEmpty(result[i].ExchangeStartTime)
              ? result[i].ExchangeStartTime
              : Date.parse(result[i].ExchangeStartTime.replace(/\-/g, '/'))
            if (OnlineData > NowDate || ExchangeStartData > NowDate) {
              IsBegin = true
            }
            giftList.push({
              img: imgUrl,
              title: result[i].n,
              price: common.numSeparateFormat(priceOrg),
              priceOrg: priceOrg,
              priceRmb: common.numSeparateFormat(priceRmbOrg),
              priceRmbOrg: priceRmbOrg,
              payType: result[i].PayType,
              stock: result[i].sc,
              LimitStockType: result[i].LimitStockType,
              LimitStockCount: result[i].LimitStockCount,
              href: `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/detail?gid=${result[i].id}`,
              IsBegin: IsBegin,
            })
          }
          const pageJson = that.data.pageJson
          for (const i in pageJson) {
            if (pageJson[i] && pageJson[i].PageAsse == 17) {
              pageJson[i].giftList = giftList
              pageJson[i].giftUrl = `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}`
            }
          }
          that.setData({ pageJson: pageJson })
        },
        errorCallback: function (res) {
          wx.showToast({
            title: typeof res.e === 'undefined' ? '访问异常,请重试' : res.e,
            icon: 'none',
            duration: 2000,
          })
        },
      })
    },
    async getUserInfo () {
      if (!common.isLogin()) return
      const { m, d } = await common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, { MallId: getApp().globalData.mallId })
      if (m !== 1 || !d) return
      let avatar = d.Avatar || ''
      if (avatar && avatar.indexOf('http') < 0) {
        avatar = getApp().globalData.domain_dynamicImagePath + avatar.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/').replace(/mc/g, 'mc/')
      }
      if (!avatar) {
        avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
      }
      this.setData({
        userInfo: { ...d, Avatar: avatar },
        // isLogin: true,
      })
    },
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      this.getBonus()
      this.getCurrentMall()
      this.getUserInfo()
      this.setData({
        scene: obj.scene,
        isLogin: common.isLogin(),
      })
      const animalComp = this.selectComponent('#animalHome')
      if (animalComp) animalComp.computedAnimal()
      if (this.data.isFirstIn) {
        return
      }
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        getApp().setMallId(mallid)
        common.switchMall()
        // 切场后重建首页写死 mallId 的 URL 字段，保证跳转与当前商场一致
        this.refreshMallUrls()
      }
      this.initUrl()
      this.isShowMenuButton()
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
      wx.onAppShow(result => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
    menuTapCustom () {
      var mallListUrl = `${getApp().globalData.domain}a/home/${
        getApp().globalData.mallId
      }/chooseMall/index`
      common.goRoutePage(mallListUrl)
    },
    async getBonus () {
      // 未登录时不请求用户态接口,避免触发全局 320 跳登录,保证首页可匿名访问
      if (!common.isLogin()) return
      const postData = {
        MallId: getApp().globalData.mallId,
        SearchType: 1,
      }
      const { d } = await common.invokeAPI(
        `${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`,
        postData
      )
      this.setData({ quanNum: d })
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
      clearInterval(this.data.setListInterval)
    },
    onHide: function () {
      clearInterval(this.data.setListInterval)
    },
    // 320/311 兜底拦截: 切到未登录过的商场时, 旧 token 调新商场用户态接口可能 320,
    // 全局兜底已清掉 cookie, 这里只切游客态渲染, 不 redirectTo 登录页, 保证首页可达。
    // 对齐同集团 park 页面的 hooks.tokenInvalid 处理。
    tokenInvalid () {
      this.setData({ isLogin: false })
    },
    onLoad: function (options) {
      this.pageUrl = getApp().globalData.homePageUrl
      this.hooks.tokenInvalid = this.tokenInvalid
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        getApp().setMallId(mallid)
        common.switchMall()
        // 切场后重建首页写死 mallId 的 URL 字段，保证跳转与当前商场一致
        this.refreshMallUrls()
      }
      this.initUrl()
      let loadPageData = {
        PageType: 1,
        Platform: 11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData(() => {
        // 接口 ExItemList 含 PageAsse==998 占位项(经商场 templateMapping_c 兜住未置空) → 新版首页模板,
        // 启用8组件白名单渲染; 无998则为旧模板, pagejson-wrap 整块不渲染
        const hasNewFlag = (this.data.pageJson || []).some(i => i && i.PageAsse == 998)
        this.setData({ isNewTemplate: hasNewFlag })
        this.getLeftMenuData()
      })
      this.getHomeData()
      this.isShowMenuButton()
    },
    //获取胶囊按钮位置
    async isShowMenuButton () {
      const res = wx.getSystemInfoSync()
      const { right, width } = wx.getMenuButtonBoundingClientRect()
      const rightGap = res.screenWidth - right
      this.setData({ rightGap: rightGap + width })
      // 未登录时不请求未读消息数,避免触发全局 320 跳登录,保证首页可匿名访问
      if (!common.isLogin()) return
      const { m, d } = await common.invokeAPI(
        `${
          getApp().globalData.domain
        }api/msg2/notifyMessage/getUnReadMessageCount`,
        { mallId: getApp().globalData.mallId }
      )
      if (m == 1) {
        this.setData({ messageCount: d.count })
      }
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(
          `${this.domain}a/home/${getApp().globalData.mallId}`
        ),
      }
    },
    onReachBottom () {
      this.reachBottom()
    },
    getLeftMenuData () {
      const self = this
      const nvbarData = this.data.pageJson.find(item => item && item.PageAsse === 5)
      if (nvbarData && nvbarData.HasSideBar) {
        // console.log(nvbarData)
        common.invokeAPI(
          `${getApp().globalData.domain}a/liteapp/api/lapp/GetMallSidebar`,
          {
            MallID: getApp().globalData.mallId,
          },
          {
            successCallback (res) {
              const {
                StyleType,
                MeneIconType,
                MenuIcon,
                PageLocations,
              } = JSON.parse(res.d)
              nvbarData.SideBar = StyleType
              nvbarData.isNaviFloat = nvbarData.IsNaviFloat
              if (MeneIconType === 2 && MenuIcon) {
                nvbarData.tImgOpen = common.formatImgUrl(
                  MenuIcon,
                  54,
                  54,
                  2,
                  80,
                  '_raw',
                  2
                )
                nvbarData.SideBarOpenIcon = nvbarData.tImgOpen
              }
              nvbarData.cssSideBar = MeneIconType === 2 ? '' : 'menu_default'
              if (StyleType === 3 && PageLocations?.length) {
                nvbarData.arr = PageLocations.reduce((acc, cur) => {
                  return cur.Mall?.length ? [...acc, ...cur.Mall] : acc
                }, [])
                nvbarData.SideBarContent = PageLocations
              }
              if (StyleType === 4 && PageLocations?.length) {
                getApp().globalData.mallInfoList = PageLocations
                self.checkNearbyMall()
              }
              if (StyleType === 0) {
                nvbarData.SideBarContent = []
                getApp().globalData.mallInfoList = []
              }
              const index = self.data.pageJson.findIndex(
                item => item && item.PageAsse === 5
              )
              const k = `pageJson[${index}]`
              console.log(k, nvbarData)
              self.setData({
                [k]: nvbarData,
              })
            },
          }
        )
      }
    },
    // 解析首页主题配置(同步): 从已拉取的 zsThemeMap 配置中按 skinType 后缀筛选
    // 原实现内置 await getCustomConfig, 与 zsHomeConfig 串行; 现在 getHomeData 中并发拉取后传入, 省一个 RTT
    buildHomeTheme (themeRes, type) {
      const themeD = (themeRes && themeRes.d) || {}
      const { bizCode, data } = themeD
      if (bizCode != 1) return {}
      const res = JSON.parse(data?.configValuesJson || '{}')
      const currentTheme = {}
      for (const k in res) {
        if (k.endsWith(`_${type}`)) {
          const key = k.replace(`_${type}`, '')
          currentTheme[key] = res[k]
          if (key === 'btnList' && Array.isArray(currentTheme[key])) {
            currentTheme[key].forEach(i => {
              i.icon = common.formatImgUrl(
                removeImgSize(i.icon),
                'undefined',
                'undefined',
                1,
                80,
                '_raw'
              )
            })
          }
        }
      }
      currentTheme.btnsBg = common.formatImgUrl(
        removeImgSize(currentTheme.btnsBg),
        674,
        210,
        1,
        100,
        '_raw'
      )
      currentTheme.btnsBg2 = common.formatImgUrl(
        removeImgSize(currentTheme.btnsBg2),
        686,
        307,
        1,
        100,
        '_raw'
      )
      currentTheme.bottomBarOneIcon = common.formatImgUrl(
        removeImgSize(currentTheme.bottomBarOneIcon),
        42,
        42,
        1,
        100,
        '_raw'
      )
      currentTheme.bottomBarThreeIcon = common.formatImgUrl(
        removeImgSize(currentTheme.bottomBarThreeIcon),
        111,
        153,
        1,
        100,
        '_raw'
      )
      currentTheme.useryoyo = common.formatImgUrl(
        removeImgSize(currentTheme.useryoyo),
        437,
        160,
        1,
        100,
        '_raw'
      )
      return currentTheme
    },
    //获取首页配置数据
    // 检测最近商场并弹窗提示（每个推荐商场仅弹一次，取消后不再重复提示）
    checkNearbyMall () {
      const mallInfoList = getApp().globalData.mallInfoList || []
      if (!mallInfoList.length) return
      const dismissedMallId = wx.getStorageSync('dismissedNearbyMallId')
      common.getLocation({ type: 'wgs84', compFunc: (res) => {
        if (res.errMsg !== 'getLocation:ok') return
        const { latitude, longitude } = res
        const currentMallId = getApp().globalData.mallId
        let minDistance = Infinity
        let nearbyMall = null
        mallInfoList.forEach(city => {
          const malls = city.Mall || []
          malls.forEach(item => {
            if (!item.Location) return
            const dist = common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
            if (dist < minDistance) {
              minDistance = dist
              nearbyMall = item
            }
          })
        })
        if (nearbyMall && nearbyMall.MallId !== currentMallId && nearbyMall.MallId !== dismissedMallId) {
          this.setData({ nearbyMallInfo: nearbyMall, isShowModal: true })
        }
      }})
    },
    // 确认切换到最近商场
    confirmNearbyMall () {
      const { nearbyMallInfo } = this.data
      if (!nearbyMallInfo) return
      this.setData({ isShowModal: false })
      const mallId = nearbyMallInfo.MallId
      wx.setStorageSync('preMallid', getApp().globalData.mallId)
      getApp().setMallId(mallId)
      common.switchMall()
      common.setCookie('selectMallId', mallId)
      common.goRoutePage(`${getApp().globalData.domain}a/home/${mallId}`, 'reLaunch')
    },
    // 取消切换商场（记忆本次取消的商场, 避免下次进入首页再次弹窗）
    cancelNearbyMall () {
      const { nearbyMallInfo } = this.data
      if (nearbyMallInfo) {
        wx.setStorageSync('dismissedNearbyMallId', nearbyMallInfo.MallId)
      }
      this.setData({ isShowModal: false })
    },
    //获取首页配置数据
    // 优化: zsHomeConfig 与 zsThemeMap 并发拉取(原本串行两次 getCustomConfig),
    // 主题解析改为同步 buildHomeTheme; 接口侧省一个 RTT, 首屏 showHome 更快出现
    async getHomeData () {
      const [homeRes, themeRes] = await Promise.all([
        getCustomConfig({ key: 'zsHomeConfig' }),
        getCustomConfig({ key: 'zsThemeMap', MallID: 12080 }),
      ])
      const { bizCode, data } = homeRes?.d || {}
      if (bizCode == 1) {
        const config = JSON.parse(data?.configValuesJson || '{}')
        config.bannerImage = config?.bannerImage
          ?.map(i => {
            i.url = common.formatImgUrl(
              removeImgSize(i.url),
              750,
              750,
              4,
              100,
              '_raw'
            )
            return i
          })
          .sort((a, b) => a.order - b.order)
        const currentHomeConfig = this.buildHomeTheme(themeRes, config.skinType)

        // 金刚区按钮链接：切场后用当前 mallId 重建，避免保留旧商场 mallId
        const urls = this.buildKingkongUrls()
        urls.forEach((i, idx) => {
          if (currentHomeConfig.btnList && currentHomeConfig.btnList[idx]) {
            currentHomeConfig.btnList[idx].url = i
          }
        })
        const btnList5 =
          currentHomeConfig.btnList && currentHomeConfig.btnList[5]
        if (btnList5) {
          btnList5.text = config.kingkongP6Name
          btnList5.url = config.kingkongP6NameLink?.Url
        }
        const btnList6 =
          currentHomeConfig.btnList && currentHomeConfig.btnList[6]
        if (btnList6) {
          btnList6.text = config.kingkongP7Name
          btnList6.url = config.kingkongP7NameLink?.Url
        }
        const btnList7 =
          currentHomeConfig.btnList && currentHomeConfig.btnList[7]
        if (btnList7) {
          btnList7.text = config.kingkongP8Name
          btnList7.url = config.kingkongP8NameLink?.Url
        }

        const btnList = this.data.btnList
        btnList[0].icon = currentHomeConfig.bottomBarOneIcon
        btnList[2].icon = currentHomeConfig.bottomBarThreeIcon
        const huahaiList = config.huaOrder || [] //花海社群

        //tab 顺序
        const tabs = this.data.tabsList
        tabs[0].orderKey = config.activeOrder
        tabs[1].orderKey = config.tuanOrder
        tabs[2].orderKey = config.yunOrder
        tabs[3].orderKey = config.huasortOrder
        tabs.sort((a, b) => a.orderKey - b.orderKey)
        currentHomeConfig.qrcode = generateQRCodeDataURL({
          color: currentHomeConfig.btnColor,
          size: 40,
        })
        // 处理浮标图标配置：图片优先用后台上传的 floatImage，没有则用默认图
        const floatIconConfig = config.floatIcon
        const floatIcon = this.data.floatIcon
        if (floatIconConfig && floatIconConfig.Url) {
          const SystemInfo = wx.getSystemInfoSync()
          const targetArea = parseInt((SystemInfo.screenWidth / 750) * 106)
          floatIcon.image = config.floatImage
            ? common.formatImgUrl(removeImgSize(config.floatImage), 106, 106, 1, 100, '_raw')
            : 'https://i1-bms.cmsk1979.com/sp_mall/89abo697-8358-4597-9d85-9efe32eca77a_106x106_1_0_80.png'
          floatIcon.url = floatIconConfig.Url
          floatIcon.movex = SystemInfo.safeArea.right - targetArea
          floatIcon.movey = SystemInfo.safeArea.bottom - 70 - targetArea
          floatIcon.show = true
        } else {
          floatIcon.show = false
        }

        this.setData(
          {
            homeConfig: config,
            currentHomeConfig,
            btnList,
            huahaiList,
            tabsList: tabs,
            showHome: true,
            floatIcon,
          },
          () => {
            this.getAllTabsData()
          }
        )
      }
    },
  })
)
