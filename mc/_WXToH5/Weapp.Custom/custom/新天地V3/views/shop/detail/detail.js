// views/shop/detail/index.js
var $mid = 0
var $drop = 0
var $num = 2
var $SiteDomain_API = ''
var $Domain_Home_API1 = ''
var $SiteDomain_Map_WebSite = ''
var $SiteDomain_Content_API = ''
var $SiteDomain_Cinema_API = ''
var $SiteDomain_Cinema_WebSite = ''
var $Domain_Home_WebSite = '' //'https://m-t.mallcoo.cn/a/home/';
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const extraCommon = require('../../../extra/utilsv3/common.js')


Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    signid: 0,
    hasHeaderImg: false, //是否有头图
    _sid: '', //商铺id,
    pageTitle: '商户详情',
    shopDetailData: {}, //商户详情数据
    isAddress: 1,
    shopData: {}, //商户 优惠、团购、活动 数据
    giftdata: {}, //积分换礼数据
    recommendData: {}, //商户推荐位
    commentListData: {}, //评论列表数据
    pModel: 0, //优惠
    aModel: 0, //活动
    gModel: 0, //团购
    recommend: 0, //商户推荐位
    laudCount: 0, //点赞数
    isCancel: false, //是否取消收藏，true：取消；false：收藏
    laudClass: '', //点赞高亮class
    cellectClass: '', //收藏高亮class
    anum: $num, //活动默认展示数量
    pnum: $num, //优惠默认展示数量
    gnum: $num, //团购默认展示数量
    hnum: $num, //积分换礼默认展示数量
    aRetract: true,
    pRetract: true,
    gRetract: true,
    hRetract: true,
    showPrdMsgCon: false,
    showPrdMsgBtn: false,
    // dropDown: "",
    prdMsg: '展开阅读全文',
    isShowPhoneModal: false,
    isShowWxQrcodeModal: false, // 企微二维码弹框是否显示
    beginShare: false, //是否分享
    hiddenArrow: true,
    toggleDropDown: false,
    canBuy: false, //电影是否有配置信息
    isHaveShops: false, //是否有电商商品
    shopsList: [], //电商列表
    giftWebDomain: `${getApp().globalData.domain}a/gift/`, //web域名
    _wechatAdID: '',
    _WechatAdType: '',
    showWxad: true,
    userInfo: {},
    shopExtraShopDetail: {}, // 商户额外配置
    currentTab: 0, // 当前Tab索引
    visibleTabs: [], // 有数据的tab列表 [{name, sectionId, index}]
    relatedShops: [], // 相关推荐商户
  },
  /**
  * 获取电影院配置
  */
  GetCinemaConfig (IsComment, floorID, hasMap) {
    let that = this, isComment = IsComment || false
    let postData = {
      ShopID: this.data._sid,
      MallID: $mid,
    }
    common.invokeAPI(`${$SiteDomain_Cinema_API}Cinema/GetCinemaConfig`, postData, {
      successCallback: function (res) {
        if (res.m == 1) {
          let data = res.d
          that.setData({
            canBuy: true,
            cinemaUrl: `${$SiteDomain_Cinema_WebSite}home/selectMovie?SID=${data.ShopID}&SName=${encodeURIComponent(data.ShopName || '')}&CID=${data.CinemaID}&MName=${encodeURIComponent(data.MallName || '')}&isComment=${isComment}&Address=${encodeURIComponent(data.Position || '')}&floorID=${floorID}&hasMap=${hasMap}`,
          })
        }
      },
      errorCallback: function (res) {

      },
    })
  },
  /**
   * 获取商户详情
   */
  getShopDetail: function () {
    var that = this
    var postData = {
      ID: this.data._sid,
      // ShopID: this.data._sid,
      Source: 1,
      MallID: $mid,
    }
    common.invokeAPI(`${$SiteDomain_API}shop/get`, postData, {
    // common.invokeAPI(`${$Domain_Home_API1}XTD/Shop/GetShopExtraField`, postData, {
      successCallback: function (res) {
        
        if (res == null || res.d == null) return
        var result = res.d
        var floorID = res.d.FloorID == null ? 0 : res.d.FloorID
        if (result.ShopType == 3) {
          //电影院的情况下去查看开通接口是否开启
          that.GetCinemaConfig(result.IsComment, floorID, (result.HasMap && result.ShopMode == 2))
        }
        result.Desc = common.formatRichText(res.d.Desc)
        if (common.isNullOrEmpty(res.d.Photo)) {
          result.shopPhoto = ''
        } else {
          result.shopPhoto = common.formatImgUrl(res.d.Photo, 750, 562, '', '', '', '', 2) //头图
        }

        let piclist = []
        if(result.IsSupportCarousel){
          result.Photos.map((item)=>{
            piclist.push(common.formatImgUrl(item, 750, 562, 0, 100, '_raw'))
          })
        }

        result.intervaltime = result.CarouselFrequency * 1000
        if (!common.isNullOrEmpty(res.d.OpStatus) && res.d.OpStatus != '营业中') {
          result.tagOShow = true
          result.OpStatus = res.d.OpStatus
        } else {
          result.tagOShow = false
          result.OpStatus = ''
        }
        if (common.isNullOrEmpty(res.d.Logo)) {
          result.logo = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
        } else {
          result.logo = common.formatImgUrl(res.d.Logo, 160, 160) //Logo
        }
        if (result.SPhoto != '') {
          result.SPhoto = common.formatImgUrl(res.d.SPhoto, 300, 240, 1, 100, '_raw') //分享图片
        }

        if (common.isNullOrEmpty(result.PromotionInfo)) {
          result.PromotionInfo = ''
        }
        if (common.isNullOrEmpty(result.AddressExt)) {
          result.AddressExt = ''
        }
        if (common.isNullOrEmpty(result.BusinessHours)) {
          result.BusinessHours = ''
        }
        if (common.isNullOrEmpty(result.Desc)) {
          result.Desc = ''
        }
        if (!common.isNullOrEmpty(result.TelphoneList)) {
          let telArr = []
          for (var telItem of result.TelphoneList) {
            if (!common.isNullOrEmpty(telItem.Phone)) {
              telArr.push(telItem.Phone)
            }
          }
          result.TelphoneString = telArr.join()
          result.TelPhoneStringCopy = telArr.join('，')
        } else {
          result.TelphoneString = ''
          result.TelPhoneStringCopy
        }
        //虚拟商户无地址
        if (result.ShopMode == 2) {
          var isAddress = 0
          that.setData({
            isAddress: isAddress,
          })
        }

        result.mapURL = `${$SiteDomain_Map_WebSite + $mid}/shop/p0#p=p1&mode=shop&fid=${floorID}&searchType=3&searchVal=${that.data._sid}`
        if (!common.isNullOrEmpty(result.Tag)) {
          var tagArr = result.Tag.split(',')
          var tagList = []
          var _colorIndex = 0 // 普通标签独立计数器(命中图标的不占用)
          tagArr.forEach(function (item) {
            let obj = {}
            var _text = String(item || '').trim()
            obj.tagName = _text
            obj.tagUrl = `${getApp().globalData.domain}a/home/${$mid}/shop/list?key=${encodeURI(item)}`
            var _icon = extraCommon.LABEL_ICON_MAP[_text.substring(0, 2)] || ''
            if (_icon) {
              obj.icon = _icon
              obj.typeIndex = -1
            } else {
              obj.icon = ''
              obj.typeIndex = _colorIndex % extraCommon.TAG_COLOR_COUNT
              _colorIndex++
            }
            tagList.push(obj)
          })
          result.tagList = tagList
        }
        if (result.PerCost) {
          result.PerCost = result.PerCost.toFixed(2)
        }

        that.setData({
          shopDetailData: result,
          piclist,
        })
        that.updateVisibleTabs()
        // 关联埋点
        let _sa = that.data._sa
        that.setData({
          '_sa': {
            ..._sa,
            tit: result.Name,
            id: that.data.signid,
          },
        })

        if (result.PromotionInfo) {
          that.isShowToggleArrow()
        }

        if (result.HasQueue) {
          that.getLineList()
        }

        if (result.HasGift) {
          that.getgift()
        }
        // 获取相关推荐商户
        that.getRelatedShops()
        // setPrdBtnStatus 由 mc-richtext 的 bindready 事件触发（onShopDescReady）
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },

  /**
   * 获取商户额外配置
   */
  getShopExtraFieldList () {
    var that = this
    var postData = {
      ShopID: this.data._sid,
      MallID: $mid,
    }
    common.invokeAPI(`${$Domain_Home_API1}XTD/Shop/GetShopExtraField`, postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) return
        let extraData = res.d?.data
        if (extraData && extraData.BrandBannerImages && extraData.BrandBannerImages.length > 0) {
          extraData.BrandBannerImages = extraData.BrandBannerImages.map(item => common.formatImgUrl(item, 750, 400, 0, 100, '_raw'))
        }

        if (extraData && extraData.CateringTags && extraData.CateringTags.length > 0) {
          extraData.CateringTags = extraData.CateringTags.map(item => common.formatImgUrl(item, 750, 400, 0, 100, '_raw'))
        }

        if (extraData && extraData.RecommendDishes && extraData.RecommendDishes.length > 0) {
          extraData.RecommendDishes = extraData.RecommendDishes.map(item => {
            return {
              ...item,
              ThumbnailUrl: common.formatImgUrl(item.ThumbnailUrl, 750, 400, 0, 100, '_raw'),
            }
          })
        }

        // 企微二维码图片格式化
        if (extraData && extraData.WechatQrCodeUrl) {
          extraData.WechatQrCodeUrl = common.formatImgUrl(extraData.WechatQrCodeUrl, 480, 480, 0, 100, '_raw')
        }

        that.setData({
          shopExtraShopDetail: extraData,
        })
        that.updateVisibleTabs()
      },
      errorCallback: function (res) {
        console.log(`getShopExtraFieldList errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },

  /**
   * 获取相关推荐商户
   * 使用当前商户的 subCommercialTypeID 查询同类型商户
   */
  getRelatedShops () {
    var that = this
    var shopExtraShopDetail = this.data.shopExtraShopDetail
    if (!shopExtraShopDetail || !shopExtraShopDetail.SubCommercialTypeID) return

    var postData = {
      MallID: $mid,
      subCommercialTypeID: shopExtraShopDetail.SubCommercialTypeID,
      commercialTypeID: shopExtraShopDetail.CommercialTypeID,
      pageIndex: 1,
      // pageSize: 6,
      count: 6,
      shopId: shopExtraShopDetail.ShopID,
    }

    common.invokeAPI(`${$Domain_Home_API1}XTD/Shop/GetShopRecommendList`, postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) return
        var result = res.d.data
        // var result = res.d.data && res.d.data.data
        if (result && result.length > 0) {
          // 过滤掉当前商户
          var list = result
          // .filter(function (item) {
          //   return item.ShopID != shopExtraShopDetail.ShopID
          // })
          list.forEach(function (item) {
            if (item.Logo) {
              item.Logo = common.formatImgUrl(item.Logo, 160, 160)
            }
            item.AddressExt = item.ShopFloorList?.map(item => `${item.FloorName} ${item.DoorNo}`).join(' ')
            item.detailUrl = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${item.ShopID}`
            // 相关推荐标签与上方 shop-tag-list 逻辑保持一致(图标/颜色循环)
            var _rawTags = []
            if (Array.isArray(item.TagList)) {
              _rawTags = item.TagList
            } else if (!common.isNullOrEmpty(item.Tag)) {
              _rawTags = item.Tag.split(',')
            }
            var _tagList = []
            var _colorIdx = 0 // 普通标签独立计数器(命中图标的不占用)
            _rawTags.forEach(function (t) {
              var _text = String(t || '').trim()
              if (!_text) return
              var obj = {
                tagName: _text,
                tagUrl: `${getApp().globalData.domain}a/home/${$mid}/shop/list?key=${encodeURI(_text)}`,
              }
              var _ic = extraCommon.LABEL_ICON_MAP[_text.substring(0, 2)] || ''
              if (_ic) {
                obj.icon = _ic
                obj.typeIndex = -1
              } else {
                obj.icon = ''
                obj.typeIndex = _colorIdx % extraCommon.TAG_COLOR_COUNT
                _colorIdx++
              }
              _tagList.push(obj)
            })
            item.TagList = _tagList
          })
          that.setData({
            relatedShops: list,
          })
        }
      },
      errorCallback: function (res) {
        console.log(`getRelatedShops errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },

  /**
   * 切换Tab
   */
  switchTab (e) {
    const tab = parseInt(e.currentTarget.dataset.tab)
    this.setData({ currentTab: tab })
    const visibleTabs = this.data.visibleTabs
    if (visibleTabs[tab]) {
      wx.pageScrollTo({
        selector: `#${visibleTabs[tab].sectionId}`,
        offsetTop: -100,
        duration: 300,
      })
    }
  },

  /**
   * 计算可见Tab列表
   * 每个tab对应的内容区域没数据时不展示该tab
   * 只有1个或0个可见tab时，整个tab栏不展示
   */
  updateVisibleTabs () {
    const { shopDetailData, shopExtraShopDetail, shopData } = this.data
    const isCatering = shopDetailData.ShopType === 2
    const hasActivity = (shopData.AModelList && shopData.AModelList.length > 0) || (shopData.PModelList && shopData.PModelList.length > 0)
    const hasDishes = shopExtraShopDetail.RecommendDishes && shopExtraShopDetail.RecommendDishes.length > 0
    const hasFeature = !!shopDetailData.Desc
    const hasBrand = (shopExtraShopDetail.BrandBannerImages && shopExtraShopDetail.BrandBannerImages.length > 0) || !!shopExtraShopDetail.BrandIntroduction

    var visibleTabs = []
    if (isCatering) {
      // 餐饮：活动和优惠、推荐菜、特色信息
      if (hasActivity) visibleTabs.push({ name: '活动和优惠', sectionId: 'section-activity' })
      if (hasDishes) visibleTabs.push({ name: '推荐菜', sectionId: 'section-dishes' })
      if (hasFeature) visibleTabs.push({ name: '特色信息', sectionId: 'section-feature' })
    } else {
      // 非餐饮：品牌简介、活动和优惠、特色信息
      if (hasBrand) visibleTabs.push({ name: '品牌简介', sectionId: 'section-brand' })
      if (hasActivity) visibleTabs.push({ name: '活动和优惠', sectionId: 'section-activity' })
      if (hasFeature) visibleTabs.push({ name: '特色信息', sectionId: 'section-feature' })
    }

    this.setData({ visibleTabs, currentTab: '' })
  },

  //判断是否显示卡优惠右侧箭头
  isShowToggleArrow () {
    wx.createSelectorQuery()
      .select('#couponTagID')
      .boundingClientRect()
      .exec(res => {
        if (res[0] == null) return
        wx.createSelectorQuery()
          .select('#couponDetailID')
          .boundingClientRect()
          .exec(res1 => {
            if (res1[0] == null) return
            if (res1[0].height > 24) {
              this.setData({
                hiddenArrow: false,
                toggleDropDown: true,
              })
            } else {
              this.setData({
                hiddenArrow: true,
                toggleDropDown: false,
              })
            }
          })
      })
  },
  getLineList () {
    let shopDetailData = this.data.shopDetailData
    if (shopDetailData) {
      let ids = []
      ids.push(shopDetailData.ID)
      var postData = {
        MallID: $mid,
        ShopIDList: ids,
      }
      let that = this
      common.invokeAPI(`${getApp().globalData.domain}api/catering/Restaurant/GetLineStatusBatch`, postData, {
        successCallback: function (res) {
          let isQueue = res.d.IsQueue
          let shopQueueStatusList = res.d.ShopQueueStatusList
          if (isQueue && shopQueueStatusList != null) {
            for (var i in shopQueueStatusList) {
              if (shopQueueStatusList[i].ShopID == shopDetailData.ID) {
                let status = shopQueueStatusList[i].ShopQueueStatus
                let number = 0
                switch (status) {
                case 0:
                  let seatModelList = shopQueueStatusList[i].SeatModelList
                  for (var m in seatModelList) {
                    number += seatModelList[m].WaitNum
                  }
                  shopQueueStatusList[i].numStr = number + shopQueueStatusList[i].QueueUnit
                  shopQueueStatusList[i].statusStr = '正在排队'
                  shopQueueStatusList[i].isNeednLineUp = true
                  shopQueueStatusList[i].lineUpUrl = `${getApp().globalData.domain}a/catering/${$mid}/food/lineup?sid=${shopQueueStatusList[i].ShopID}`
                  break
                case 1:
                  shopQueueStatusList[i].statusStr = '需要现场取号'
                  shopQueueStatusList[i].isNeednLineUp = false
                  break
                case 2:
                  shopQueueStatusList[i].statusStr = '当前不需要排队'
                  shopQueueStatusList[i].isNeednLineUp = false
                  break
                case 3:
                  shopQueueStatusList[i].statusStr = '休息中'
                  shopQueueStatusList[i].isNeednLineUp = false
                  break
                case 4:
                  shopQueueStatusList[i].statusStr = '暂停取号~'
                  shopQueueStatusList[i].isNeednLineUp = false
                  break
                case 5:
                  shopQueueStatusList[i].statusStr = '暂停取号'
                  shopQueueStatusList[i].isNeednLineUp = false
                  break
                }
                shopDetailData.shopQueueStatusList = shopQueueStatusList[i]
              }
            }
            that.setData({
              shopDetailData: shopDetailData,
            })
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    $Domain_Home_WebSite = `${getApp().globalData.domain}a/home/`
  },

  //商户 活动、优惠、团购 数据
  promotionList: function () {
    var that = this
    var postData = {
      ID: this.data._sid,
      MallID: $mid,
    }
    common.invokeAPI(`${$SiteDomain_API}Shop/GetPG_ByShop`, postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) return
        var result = res.d

        //优惠 Start
        if (res.d.PModelList && res.d.PModelList.length > 0) {
          var pModel = 1
          that.setData({
            pModel: pModel,
          })
          result.PModelList.forEach(function (item) {
            item.Photo = common.formatImgUrl(item.Photo, 60 * 2, 60 * 2, 1, 100, 'png')
            item.detailUrl = `${getApp().globalData.domain}a/hui/${$mid}/promotion/detail?id=${item.ID}`
          })
        }
        //优惠 End
        //活动 Start
        if (res.d.AModelList && res.d.AModelList.length > 0) {
          var aModel = 1
          that.setData({
            aModel: aModel,
          })
          result.AModelList.forEach(function (item) {
            item.Photo = common.formatImgUrl(item.Photo, 710, 360, 3, 80, 'png')
            item.detailUrl = `${getApp().globalData.domain}a/hui/${$mid}/Activity/detailV2?id=${item.ID}`
          })
        }
        //活动 End
        //团购 Start
        if (res.d.GModelList && res.d.GModelList.length > 0) {
          var gModel = 1
          that.setData({
            gModel: gModel,
          })
          result.GModelList.Photo = common.formatImgUrl(result.GModelList.Photo, 104, 104)
          result.GModelList.forEach(function (item) {
            item.Photo = common.formatImgUrl(item.Photo, 60 * 2, 60 * 2, 1, 100, 'png')
            item.detailUrl = `${getApp().globalData.domain}a/tuan/${$mid}/tuan/detail?tid=${item.ID}`
            
            item.showPrice = item.Price
            item.showPriceOnly = true
            
            if (item.IsCompatFullScore && item.IsAllowScoreDeduct) {
              item.showPriceOnly = false
              
              if (item.Type == 2 && !item.IsAllowDynamicDeduct) {
                // 拼团且不支持动态抵扣
                item.payAmount = item.GroupPayAmount
                item.payScore = item.GroupPayScore
              } else if (item.Type == 2 && item.IsAllowDynamicDeduct) {
                // 拼团且支持动态抵扣
                item.showPriceOnly = true
              } else {
                // 其他类型团购
                if (item.IsAllowDynamicDeduct) {
                  item.showPriceOnly = true
                } else {
                  item.payAmount = item.TuanPayAmount
                  item.payScore = item.TuanPayScore
                }
              }
              
              // 生成payment字段 (对应 line 301-313)
              if (item.payAmount > 0) {
                item.payment = `￥${item.payAmount}`
                if (item.payScore > 0) {
                  item.payment += `+${item.payScore}${that.data.jifen || '积分'}`
                }
              } else {
                if (item.payScore > 0) {
                  item.payment = item.payScore + (that.data.jifen || '积分')
                }
              }
            }
            
            // 设置showPrice字段，用于showPriceOnly模式
            if (item.showPriceOnly) {
              if (item.Type == 2) {
                item.showPrice = item.GroupPrice
              } else {
                item.showPrice = item.Price
              }
            }
            
          })

        }
        //团购 End
        that.setData({
          shopData: result,
        })
        that.updateVisibleTabs()
        
        // 如果有团购数据且用户已登录，获取会员折扣信息
        if (result.GModelList && result.GModelList.length > 0 && common.isLogin()) {
          that.getMallCard()
        }

      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })

  },
  getMallCard: function () {
    var requestData = { MallID: getApp().globalData.mallId }
    let that = this
    let userInfo = this.data.userInfo
    common.invokeAPI(`${api.ApiRootUrl_User}user/GetMallCard`, requestData, {
      successCallback: function (res) {
        userInfo.cardTypeID = res.d.CardTypeID
        userInfo.cardTitle = res.d.CardTitle
        that.setData({
          userInfo,
        })
        that.getMemberPlus()
      },
      errorCallback: function (res) {},
    })
  },
  // 获取会员信息
  getMemberPlus: function () {
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    let that = this
    
    common.invokeAPI(`${getApp().globalData.domain}a/vip/API/MemberPlus/Get`, postData, {
      successCallback: function (res) {
        let data = res.d
        if (data != null) {
          let shopData = that.data.shopData
          
          if (shopData.GModelList && shopData.GModelList.length > 0) {
            shopData.GModelList.forEach(function (item) {
              // 为每个团购项目应用会员折扣逻辑
              if (item.MemberCardDiscountParams && item.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
                let userInfo = that.data.userInfo || {}
                userInfo.isMemberPlus = data.MemberPlusStatus == 2 && item.MemberCardDiscountParams.PaidMemberCardDiscount.length > 0
                userInfo.cardLevelID = data.CardLevelID
                userInfo.showDiscountFloat = data.MemberPlusStatus != 2
                
                // 更新userInfo到页面数据中
                that.setData({
                  userInfo: userInfo,
                })
                
                let discountData = []
                if (item.MemberCardDiscountParams.IsOpenMemberLevelDiscount) {
                  let paidMemberCardDiscount = item.MemberCardDiscountParams.PaidMemberCardDiscount
                  let mallCardDiscount = discountData.concat(item.MemberCardDiscountParams.MallCardDiscount)
                  paidMemberCardDiscount.forEach(element => {
                    element.IsVipCard = true
                    element.url = `${that.domain}a/vip/${getApp().globalData.mallId}/order/confirm` + `?paymemberID=${element.Id}`
                    discountData.push(element)
                  })
                  mallCardDiscount.forEach(element => {
                    element.IsVipCard = false
                    discountData.push(element)
                  })
                }
                
                let nowSelectDiscountData = null
                discountData.forEach(ele => {
                  ele.IsOpen = ele.Id == that.data.userInfo.cardTypeID
                  ele.IsOpen = ele.Id == that.data.userInfo.cardLevelID && data.MemberPlusStatus == 2 ? true : ele.IsOpen
                  ele.ischoosed = ele.Id == that.data.userInfo.cardTypeID
                  if (!userInfo.isMemberPlus) {
                    nowSelectDiscountData = ele.Id == that.data.userInfo.cardTypeID ? ele : nowSelectDiscountData
                  }
                  if (userInfo.isMemberPlus) {
                    ele.ischoosed = ele.Id == that.data.userInfo.cardLevelID
                    nowSelectDiscountData = ele.Id == that.data.userInfo.cardLevelID ? ele : nowSelectDiscountData
                  }
                })
                if (nowSelectDiscountData) {
                  if (item.showPriceOnly) {
                    item.showPrice = nowSelectDiscountData.Price
                  } else {
                    item.payment = ''
                    if (nowSelectDiscountData.PayAmount > 0) {
                      item.payment = `￥${nowSelectDiscountData.PayAmount}`
                    }
                    if (nowSelectDiscountData.PayAmount > 0 && nowSelectDiscountData.PayScore > 0) {
                      item.payment += '+'
                    }
                    if (nowSelectDiscountData.PayScore > 0) {
                      item.payment += nowSelectDiscountData.PayScore + (that.data.jifen || '积分')
                    }
                  }
                }
              }
            })
            
            // 更新数据
            that.setData({
              shopData: shopData,
            })
          }
        }
      },
      errorCallback: function (res) {
        console.log(`getMemberPlus errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },

  //积分换礼数据
  getgift () {
    let postData = {
      ShopId: this.data._sid,
      ps: 200,
      mid: $mid,
    }
    common.invokeAPI(`${api.ApiRootUrl_Gift}GiftManager/GetGiftInfoList`, postData, {
      successCallback: (res) => {
        if (!common.isNullOrEmpty(res.d) && res.d.length > 0) {
          let result = res.d
          result.forEach((item) => {
            item.Photo = common.formatImgUrl(item.p, 120, 120, 1, 100, 'png')
            item.integralOrg = item.IsVipPrice ? item.DiscountBonus : item.b
            item.integral = common.numSeparateFormat(item.integralOrg)
            item.payMoneys = item.IsVipPrice ? item.DiscountPayMoney : item.PayMoney
            item.payMoney = common.numSeparateFormat(item.payMoneys)
            item.marketPrice = item.MarketPrice
            item.href = `${this.data.giftWebDomain + getApp().globalData.mallId}/detail?gid=${item.id}`
          })
          this.setData({
            giftdata: result,
          })
        }
      },
    })
  },

  //商户详情推荐位
  recommend: function () {
    var that = this
    var postData = {
      RefID: this.data._sid,
      AppId: getApp().globalData.appId,
      MallID: $mid,
      ModuleID: 1, //1、 商户
      SubModuleID: 11, //11、商户详情
    }
    common.invokeAPI(`${$SiteDomain_Content_API}Recommend/GetRecommend`, postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) return
        var recommend = 1
        var result = res.d
        result.Photo = common.formatImgUrl(result.Photo, 710, 360, 3, 80, 'png')
        
        if(result.ShowType){
          //多图
          result.ResUrlModelList.map((item)=>{
            item.Photo = common.formatImgUrl(item.Photo, 280, 280, 3, 80, 'png')
          })
        }
        that.setData({
          recommendData: result,
          recommend: recommend,
          _wechatAdID: result.WechatAdID,
          _WechatAdType: result.WechatAdType,
        })

      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })

  },
  wxadLoadError: function (e) {
    this.setData({
      showWxad: false,
    })
  },
  wxadLoad: function (e) {
    this.setData({
      showWxad: true,
    })
  },

  // 商品列表
  getShops: function (first) {
    let self = this

    //iCan bool 默认false ;myBonus 我的积分
    var url = `${api.ApiRootUrl_Shopping}Product/GetList?_mid=${getApp().globalData.mallId}&categoryId=&typeId=401&pi=1&ps=10&_sid=${this.data._sid}`
    common.invokeAPI(url, {}, {
      successCallback: function (res) {
        if (res.m == 1 && res.d.ProducList != null && res.d.ProducList.length > 0) {
          self.setData({
            isHaveShops: true,
          })
          var list = []
          for (var i = 0; i < res.d.ProducList.length; i++) {
            if (i < 2) {
              var data = res.d.ProducList[i]
              var urlold = 'i1.mallcoo.cn/'
              var url = data.PhotoDefault
              if (!common.isNullOrEmpty(url) && url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }
              data.img = common.formatImgUrl(url, 165 * 2, 165 * 2, 1, 80, 'jpg')
              data.pageurl = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${data.ID}&sid=${data.ShopID}`
              list.push(data)
            }
          }
          self.setData({
            shopsList: list,
          })
        }

      },
      errorCallback: function (res) {

      },

    })
  },

  gotoShops: function () {
    var gourl = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/list?cateID=&parentName=${this.data.shopDetailData.Name}&shopID=${this.data._sid}`
    common.goRoutePage(gourl)
  },

  //评论列表
  commentList: function () {
    var that = this
    var postData = {
      RID: this.data._sid,
      MallID: $mid,
      CommentType: 1,
    }
    common.invokeAPI(`${$SiteDomain_API}Comment/GetList`, postData, {
      successCallback: function (res) {
        var result = res.d
        result.List.forEach(function (item) {
          if (common.isNullOrEmpty(item.UserAvatar)) {
            item.imgAvatar = 'https://i1.mallcoo.cn/sp_mall/8edfcd06-f44b-4ee8-85d8-c69683ca7a03.png'
          } else {
            item.imgAvatar = common.getAvatar(item.UserAvatar, 100, 100)
          }
          item.CommentTime = common.dateSlotFromat(item.CommentTime)
          if (common.isNullOrEmpty(item.ReplyContent)) {
            item.ReplyContent = ''
          }
          var arrImg = item.Photo.split(',')
          item.arrImg = arrImg.filter(item => item != '').map(item => common.formatImgUrl(item))
        })
        result.commentListUrl = `${getApp().globalData.domain}a/home/${$mid}/Comment/List?rid=${that.data._sid}`
        result.addCommentUrl = `${getApp().globalData.domain}a/home/${$mid}/Comment/Add?rid=${that.data._sid}`
        that.setData({
          commentListData: result,
        })

      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })

  },

  //点赞数
  laudCount: function () {
    var that = this
    var postData = {
      RID: this.data._sid,
      MID: $mid,
      Type: 1,
    }
    common.invokeAPI(`${$SiteDomain_API}shop/IsLaud`, postData, {
      successCallback: function (res) {
        var laudClass = ''
        if (res.d != null && res.d.IsLaud) {
          var laudClass = 'Siconv2-assist cur'
        }
        if (res.d != null) {
          var laudCount = '0'
          var count = res.d.LaudCount
          if (count > 0 && count < 1000) {
            laudCount = count
          } else if (count >= 1000) {
            laudCount = '999+'
          }
        }
        that.setData({
          laudCount: laudCount,
          laudClass: laudClass,
        })

      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })

  },

  //是否收藏
  favourite: function () {
    var that = this
    var postData = {
      RID: this.data._sid,
      MID: $mid,
      Type: 3,
    }
    common.invokeAPI(`${$SiteDomain_API}shop/IsCollection`, postData, {
      successCallback: function (res) {
        var cellectClass = ''
        if (res.d) { //true 收藏
          cellectClass = 'Siconv2-store cur'
          var isCancel = true
          that.setData({
            isCancel: isCancel,
            cellectClass: cellectClass,
          })
        } else { //false 未收藏
          var isCancel = false
          that.setData({
            isCancel: isCancel,
            cellectClass: cellectClass,
          })
        }


      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })

  },
  //查看更多
  findMore: function (e) {
    var that = this
    var id = e.currentTarget.dataset['id']
    if (id == 'a') {
      var anum = that.data.shopData.AModelList.length
      var aRetract = false
      that.setData({
        anum: anum,
        aRetract: aRetract,
      })
    } else if (id == 'p') {
      var pnum = that.data.shopData.PModelList.length
      var pRetract = false
      that.setData({
        pnum: pnum,
        pRetract: pRetract,
      })
    } else if (id == 'g') {
      var gnum = that.data.shopData.GModelList.length
      var gRetract = false
      that.setData({
        gnum: gnum,
        gRetract: gRetract,
      })
    } else if (id == 'h') {
      var hnum = that.data.giftdata.length
      var hRetract = false
      that.setData({
        hnum,
        hRetract,
      })
    }
    that.promotionList()
  },

  //收起
  shou: function (e) {
    var that = this
    var id = e.currentTarget.dataset['id']
    if (id == 'a') {
      var anum = $num
      var aRetract = true
      that.setData({
        anum: anum,
        aRetract: aRetract,
      })
    } else if (id == 'p') {
      var pnum = $num
      var pRetract = true
      that.setData({
        pnum: pnum,
        pRetract: pRetract,
      })
    } else if (id == 'g') {
      var gnum = $num
      var gRetract = true
      that.setData({
        gnum: gnum,
        gRetract: gRetract,
      })
    } else if (id == 'h') {
      var hnum = $num
      var hRetract = true
      that.setData({
        hnum,
        hRetract,
      })
    }
    that.promotionList()
  },

  //点赞
  toLaud: function (e) {
    var that = this
    if (!common.isLogin()) {
      let pageUrl = that.pageUrl
      common.goAuthPage(pageUrl)
      // 去登陆界面
      // wx.showModal({
      //   title: '请先登录',
      //   showCancel: false,
      //   confirmText: '登陆',
      //   success: function (res) {
      //     that.gotoPage(that.domain + 'a/user' + getapp().getdata.mallId + '/login')
      //   },
      // });
    } else {
      var postData = {
        RID: this.data._sid,
        MID: $mid,
        Type: 1,
      }
      common.invokeAPI(`${$SiteDomain_API}shop/LaudInsertAsy`, postData, {
        successCallback: function (res) {
          var laudClass = 'Siconv2-assist cur'
          //更新点赞数
          var count = res.d
          var laudCount = '0'
          if (count > 0 && count < 1000) {
            laudCount = count
            that.setData({
              laudCount: laudCount,
            })
          } else if (count >= 1000) {
            laudCount = '999+'
            that.setData({
              laudCount: laudCount,
            })
          }
          that.setData({
            laudClass: laudClass,
          })

        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })

    }

  },

  //收藏
  collection: function (e) {
    var that = this
    if (!common.isLogin()) {
      // 去登陆界面
      let pageUrl = that.pageUrl
      common.goAuthPage(pageUrl)
      // wx.showModal({
      //   title: '请先登录',
      //   showCancel: false,
      //   confirmText: '登陆',
      //   success: function (res) {
      //     that.gotoPage(that.domain + 'a/user' + getapp().getdata.mallId + '/login')
      //   },
      // });
    } else {
      var postData = {
        RID: this.data._sid,
        MID: $mid,
        Type: 3,
        IsCancel: that.data.isCancel,

      }
      common.invokeAPI(`${$SiteDomain_API}shop/Favourite`, postData, {
        successCallback: function (res) {
          var cellectClass = ''
          if (res.d) { //true收藏
            cellectClass = 'Siconv2-store cur'
            var isCancel = true
            that.setData({
              isCancel: isCancel,
              cellectClass: cellectClass,
            })
          } else { //false 取消收藏
            var isCancel = false
            that.setData({
              isCancel: isCancel,
              cellectClass: cellectClass,
            })
          }


        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })

    }

  },

  imgPreview: function (e) {
    common.imgPreview(e)
  },

  call: function (e) {
    var num = e.currentTarget.dataset.num
    wx.makePhoneCall({
      phoneNumber: num, // 仅为示例，并非真实的电话号码
    })

  },

  dropDown: function (e) {
    // var that = this;
    // var dropDown = "";
    // if ($drop == 0) {
    //   dropDown = "drop-down";
    //   $drop = 1;
    //   that.setData({
    //     dropDown: dropDown
    //   })
    // } else if ($drop == 1) {
    //   $drop = 0;
    //   that.setData({
    //     dropDown: dropDown
    //   })
    // }
    this.setData({
      toggleDropDown: !this.data.toggleDropDown,
    })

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

    var that = this
    $mid = getApp().globalData.mallId
    $SiteDomain_Map_WebSite = `${getApp().globalData.domain}a/map/`
    $SiteDomain_API = api.ApiRootUrl_Home // home api
    $SiteDomain_Content_API = api.ApiRootUrl_Content
    $Domain_Home_API1 = `${getApp().globalData.domain}api/customv3/`

    $SiteDomain_Cinema_API = `${getApp().globalData.domain}api/cinema/`
    $SiteDomain_Cinema_WebSite = `${getApp().globalData.domain}a/cinema/${$mid}/`

    this.setData({
      _sid: that.options.id,
      signid: that.options.id, //埋点需要
      jifen: getApp().globalData.jifen,
    })

    that.getShopDetail() // 获取商户数据
    that.getShopExtraFieldList() // 获取商户额外配置
    that.promotionList()
    that.recommend()
    that.commentList()
    if (common.isLogin()) {
      that.laudCount()
      that.favourite()
    }
    that.getShops()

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
  //点击分享操作
  shareThis: function () {
    if (Object.keys(this.data.shopDetailData).length == 0) return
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
    var that = this
    var shareTitle = ''
    var sharePhoto = ''
    if (this.data.shopDetailData.STitle != '') {
      shareTitle = this.data.shopDetailData.STitle
    } else {
      shareTitle = this.data.shopDetailData.Name
    }

    if (this.data.shopDetailData.SPhoto != '') {
      sharePhoto = this.data.shopDetailData.SPhoto
    } else {
      sharePhoto = this.data.shopDetailData.shopPhoto
    }
    let shareUrl = this.shareUrl
    return {
      title: shareTitle,
      path: shareUrl, //"/views/shop/detail/detail?id=" + this.data.shopDetailData.ID + "&mallId=" + $mid,
      imageUrl: sharePhoto,
    }
  },
  onShareTimeline: function () {
    var shareTitle = ''
    if (this.data.shopDetailData.STitle != '') {
      shareTitle = this.data.shopDetailData.STitle
    } else {
      shareTitle = this.data.shopDetailData.Name
    }
    return {
      title: shareTitle,
      query: `id=${this.data._sid}&changeMid=${getApp().globalData.mallId}&pageUrl=${encodeURIComponent(this.pageUrl)}`,
    }
  },

  // mc-richtext 渲染完成回调（高度已稳定）
  onShopDescReady: function () {
    this.setPrdBtnStatus()
  },

  //设置查看商户简介按钮初始状态
  setPrdBtnStatus: function () {
    var that = this
    wx.createSelectorQuery().select('#shopDesc').boundingClientRect((rect) => {
      if (rect && rect.height && rect.height > 330) {
        that.setData({
          showPrdMsgCon: true,
          showPrdMsgBtn: true,
        })
      }
    }).exec()
  },

  //查看商户简介详情
  showPrdMsg: function () {
    if (this.data.showPrdMsgCon) {
      this.setData({
        showPrdMsgCon: false,
        prdMsg: '收起',
      })
    } else {
      this.setData({
        showPrdMsgCon: true,
        prdMsg: '展开阅读全文',
      })
    }
  },

  // 打开电话弹窗
  openPhoneModal: function () {
    this.setData({
      isShowPhoneModal: true,
    })
  },

  // 关闭电话弹窗
  closePhoneModal: function () {
    this.setData({
      isShowPhoneModal: false,
    })
  },

  // 打开企微二维码弹框
  openWxQrcodeModal: function () {
    if ( !this.data.shopExtraShopDetail.WechatQrCodeUrl ) return
    this.setData({
      isShowWxQrcodeModal: true,
    })
  },

  // 关闭企微二维码弹框
  closeWxQrcodeModal: function () {
    this.setData({
      isShowWxQrcodeModal: false,
    })
  },
}))