// views/promotion/detail/index.js
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const { getUserIdentityRequirement } = require('../../../extra/extraUtils/userIdentity')

const $mid = 0

const $SiteQuan_API = 'a/coupon/api/'
const $SiteDomain = 'a/hui/'
const $SiteDomain_Res = 'https://res.mallcoo.net/'
const app = getApp()
const master = require('../../../utils/app/master.js')
const siteCommon = require('../../../utils/config/site.js')
const receivePendingImg = '/views/promotion/detail/assets/receive-pending.png'
const receiveSuccessImg = '/views/promotion/detail/assets/receive-success.png'

const IDENTITY_CODE_OFFICE = 'OFFICE'


var $SiteMyCoupon = '' //http://m-t.mallcoo.cn/a/custom/
var $SiteDomain_MyCoupon_WebSite = '' //m-t.mallcoo.cn/a/coupon/10057
var $Bindmobile = '' //m-t.mallcoo.cn/a/user/10057/bindmobile?redirectUrl+ encodeURIComponent(window.location.href)
var $ObcUrl = ''
var $confirmType = ''
var $confirmUrl = ''

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    signid: 0,
    purarch: [],
    pageTitle: '',
    detailData: [],
    conditionDesc: '',
    show: 1,
    btnShow: false,
    buttenTitle: '',
    processing: false,
    disabled: 'disabled',
    allDisabled: 'disabled',
    receiveAllDisabled: true,
    isAdd: '',
    isAddName: '',
    isShow: false,
    confirmText: '确定',
    cancelText: '取消',
    beginShare: false,//是否分享
    isReceivePop: false,
    isReceiveSuccess: false,
    receiveTips: '',
    isReceiveLimitShow: false,
    errorwords: '',// 领取错误提示
    posterdata: {},//海报分享数据
    bussinessID: '',
    receiveOrderID: '',
    receiveImg: '',
    receiveTxt: '',
    numbers: 0,
    seekEnd: false,
    identityChecking: false,
    isIdentityAuthShow: false,
    identityAuthDesc: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    if (options && options.mallId && options.mallId != getApp().globalData.mallId) {
      getApp().setMallId(options.mallId)
      common.switchMall()
      common.setCookie('selectMallId', options.mallId)
    }
  },

  onShow: function () {
    var that = this
    that.setData({
      signid: that.options.id,
      seekEnd: false,
    })
    $SiteMyCoupon = `${that.domain}a/custom/`
    $SiteDomain_MyCoupon_WebSite = `${that.domain}a/coupon/${that.mallId}`
    $Bindmobile = `${that.domain}a/user/${that.mallId}/bindmobile?redirectUrl=${encodeURIComponent(`${that.domain}a/hui/${that.options.mallId}/promotion/detail?id=${that.options.id}`)}`
    $ObcUrl = `${that.domain}a/user/${that.mallId}/obc?redirectUrl=${encodeURIComponent(`${that.domain}a/hui/${that.options.mallId}/promotion/detail?id=${that.options.id}`)}`
    this.innitGetDetail()
  },

  /**
   * 初始化优惠详情
   */
  innitGetDetail: function (callback) {
    var that = this
    var postData = {
      MallID: that.mallId,
      PromotionID: that.options.id,
      UserToken: common.getCookie(siteCommon.Cookie_TokenName),
    }

    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}Get`, postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) return
        var result = res.d
        var buttenTitle = '领取全部优惠券'
        var allDisabled = ''
        if (result.Status == 3) {
          buttenTitle = '优惠过期'
          allDisabled = 'disabled'
        } else if (result.Status == 2) {
          buttenTitle = '优惠未开始'
          allDisabled = 'disabled'
        }

        //领取条件 start
        //领取条件说明
        var conditionDesc = ''
        var show = 1
        //开启了领取条件
        if (res.d.MemberLimit && res.d.MemberLimit.IsGetLimit) {
          //绑定手机号
          if (res.d.IsBindMobile) {
            conditionDesc = '领取时需提供手机号'
          }
          //付费会员
          if (res.d.IsIncludeVipCard) {
            conditionDesc += `限${res.d.VipCardName}`
          }
          //会员等级
          if (res.d.IsNeedCardType && !common.isNullOrEmpty(res.d.MemberLimit.MallCardTypeName)) {
            if (conditionDesc.length > 0) {
              conditionDesc += ','
            }
            if (res.d.IsIncludeVipCard) {
              if (res.d.IsAllCardType) {
                conditionDesc += '且为会员可领取'
              } else {
                conditionDesc += `且类型为:${res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1)}可领取`
              }
            } else {
              if (res.d.IsAllCardType) {
                conditionDesc += '限会员领取'
              } else {
                conditionDesc += `限${res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1)}领取`
              }
            }
          }
        }
        //如果为空，领取条件不展示
        if (conditionDesc == '') {
          show = 0
        }

        result.Photo = common.formatImgUrl(res.d.Photo, 750, 229, 1, 80, 'jpg')
        result.IsSupportAppletShare ? wx.showShareMenu() : wx.hideShareMenu()       

        that.setData({
          detailData: result,
          conditionDesc: conditionDesc,
          show: show,
          buttenTitle: buttenTitle,
          pageTitle: result.Name,
          allDisabled: allDisabled,
          posterdata: {
            titType: 6,//团购 秒杀 拼团 储值卡 活动 优惠
            Bonus: 0,
            SkuPrice: 0,
            MarketPrice: 0,
            Name: result.Name,//商品名称
            goodsImg: result.Photo,//商品图片
            miniQrcode: `${api.ApiRootUrl_LiteApp}WxMiniAppCode/GetWxaShortCodeV2?appId=${getApp().globalData.appId}&path=${encodeURIComponent(that.pageUrl)}&mallId=${getApp().globalData.mallId}`, //分享链接地址
            bImg: 'https://i1.mallcoo.cn/sp_mall/770a1dc3-52df-4e67-ae4d-af47ddbd2c52.png',//爆款图标
          },
        })
        that.innitGetDiscountList()
      },
      errorCallback: function (res) {
        wx.showModal({
          content: res.e,
          showCancel: false,
          success: function (res) {
            if (res.confirm) { //这里是点击了确定以后
              wx.navigateBack({
                delta: 1,
              })
            } else { }
          },
        })
      },
    })

  },

  /**
   * 初始化优惠券
   */
  innitGetDiscountList: function (callback) {
    var that = this
    var postData = {
      MallID: that.mallId,
      PromotionID: that.options.id,
    }
    var url = `${api.ApiRootUrl_Hui_Promotion}GetNoLoginDiscountList`
    if (!common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_TokenName))) {
      url = `${api.ApiRootUrl_Hui_Promotion}GetDiscountList`
    }
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) {
          that.setData({
            btnShow: false,
          })
          return
        }

        that.setData({
          disabled: '',
        })

        var result = res.d
        var isAdd = ''
        var isAddName = ''
        var btnShow = result.length > 0
        result.forEach(function (item) {
          item.showCustomText = true
          if (item.CouponSysType == 2) {
            item.couponTypeName = that.GetCouponTypeName2(item.Type)
          } else {
            item.couponTypeName = that.GetCouponTypeName(item.Type)
          }
          item.title = ''
          item.strText = ''
          if (item.Status == -1 && that.data.buttenTitle != '优惠过期') {
            item.title = '已过期'
            item.disabled = 'disabled'
          } else if (item.Status == 0 && that.data.buttenTitle != '优惠过期') {
            item.title = '库存不足'
            item.disabled = 'disabled'
          } else if (item.Status == 1 || item.Status == 5) { //1:已达到每人领取上限 5:今日已领
            item.title = '今日已领'
            item.disabled = 'disabled'
          } else if (item.Status == 2 && that.data.buttenTitle != '优惠过期') { //2:未领取
            item.title = '去领取'
            btnShow = true
          } else if (item.Status == 3 && that.data.buttenTitle != '优惠过期') { //3:未领完
            item.strText = `已领${item.UserGetCount}张`
            item.title = '去领取'
            btnShow = true
          } else if (item.Status == 4 && that.data.buttenTitle != '优惠过期') { //4:已达到每日领取上限
            item.title = '已达上限'
            item.disabled = 'disabled'
          }
          if (that.data.buttenTitle == '优惠未开始') {
            item.title = ''
            item.strText = ''
            btnShow = true
          }
          if (that.data.buttenTitle == '优惠过期') {
            btnShow = true
          }
          if (item.Status == 2 || item.Status == 3) {
            if (common.isNullOrEmpty(isAdd)) {
              isAdd = item.ID
            } else {
              isAdd = `${isAdd},${item.ID}`
            }
            if (common.isNullOrEmpty(isAddName)) {
              isAddName = item.Name
            } else {
              isAddName = `${isAddName},${item.Name}`
            }
          }
        })
        var receiveAllDisabled = that.data.allDisabled == 'disabled' || common.isNullOrEmpty(isAdd)
        that.setData({
          btnShow: btnShow,
          receiveAllDisabled: receiveAllDisabled,
          isAdd: isAdd,
          isAddName: isAddName,
        })
        that.setData({
          customQuanData: {
            maxDisplay: null, //最大展示条数 null:不限制
            quanList: result,
            isDiscount: true, //优惠券
            isCanReceive: that.data.allDisabled != 'disabled', // 是否可以领取
          },
        })
      },
      errorCallback: function (res) {
      },
    })

  },

  GetRuleByPutIDs: function (result) {
    var that = this

    let PICMIDList = result.map((item) => {
      return item.ID
    })
    var postData = {
      MallID: that.mallId,
      PICMIDList: PICMIDList,
    }
    var url = `${that.domain + $SiteQuan_API}CouponRule/GetRuleByPutIDs` //券api

    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) return
        let data = res.d
        result.forEach(function (item) {
          var dItem = data.find(function (subitem) {
            return subitem.PICMID == item.ID
          })
          if (dItem) {
            item.JoinShopList = dItem.JoinShopList || []
            item.TypeDesc = dItem.TypeDesc
            let defaultLogoName = dItem.Type == 5 ? 'logo2' : 'logo'

            let w = 72, h = w, defImg = `${getApp().globalData.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`
            if (dItem.Type != 5) {
              dItem.LogoList.forEach((m, i) => {
                dItem.LogoList[i] = {
                  url: common.formatImgUrl(
                    m,
                    w,
                    h,
                    1,
                    80,
                    'jpg'
                  ),
                  isDefaultPics: false,
                }
              })
              let length = dItem.JoinShopList.length > 0 ? dItem.JoinShopList.length : 1
              for (let j = dItem.LogoList.length; j < 3 && j < length; j++) {
                dItem.LogoList[j] = {
                  url: defImg,
                  isDefaultPics: true,
                }
              }
              item.LogoList = dItem.LogoList
            } else {
              item.LogoList = [{
                url: defImg,
                isDefaultPics: true,
              }]
            }
          }
        })
        that.setData({
          purarch: result,
        })
        //处理是否展示“商户信息
        result.forEach((item, index) => {

          if (item.JoinShopList.length > 1) {
            let firstOne = 0
            wx.createSelectorQuery()
              .select(`#JoinShopList_${item.ID}_0`)
              .boundingClientRect(rect => {
                firstOne = rect.top
              })
              .exec()
            let lastIndex = 0, isFinish = false
            item.JoinShopList.forEach(function (iShop, j) {

              wx.createSelectorQuery()
                .select(`#JoinShopList_${item.ID}_${j}`)
                .boundingClientRect(rect => {
                  if (rect != null) {
                    if (rect.top == firstOne) {
                      lastIndex = j
                    } else {
                      if (!isFinish) {
                        isFinish = true
                        if (lastIndex == 0) {
                          lastIndex = lastIndex + 1
                        }
                        item.JoinShopList[lastIndex].Name = '···'
                        item.JoinShopList = item.JoinShopList.slice(0, lastIndex + 1)
                        that.setData({
                          purarch: result,
                        })
                      }
                    }
                  }
                }).exec()
            })
          }
        })
      },
      errorCallback: function (res) {
        that.setData({
          purarch: result,
        })
      },
    })
  },
  /**
   *领取/查看 优惠券
   */
  clickReceive: function (e) {
    var that = this
    var id = e.detail.currentTarget.dataset['id']
    var status = e.detail.currentTarget.dataset['status']
    var name = e.detail.currentTarget.dataset['name']
    if (status == 2 || status == 3) //领取
    {
      that.lead(id, name, 1)
    }
  },

  /**
   *全部领取
   */
  clickReceiveAll: function (e) {
    var that = this
    var id = e.currentTarget.dataset['id']
    var name = e.currentTarget.dataset['name']
    if (common.isNullOrEmpty(id)) {
      return
    }
    switch (that.data.detailData.Status) {
    case 1:
      that.lead(id, name, 2)
      break
    case 2:
      break
    case 3:
      break
    default:
      wx.showToast({
        title: '领取失败!',
        icon: 'none',
        duration: 2000, //持续的时间
      })
      break
    }
  },

  lead: function (id, name, type, skipIdentityCheck) { //领券 type(1:单券领取;2:多券领取; )
    var that = this
    if (!common.isLogin()) {
      let pageUrl = that.pageUrl
      common.goAuthPage(pageUrl)
      $confirmType = 1
      $confirmUrl = `${that.domain}a/user/${that.mallId}/login`
    } else {
      var identityRequirement = that.getPromotionIdentityRequirement()
      if (!skipIdentityCheck && identityRequirement) {
        that.checkPromotionIdentityBeforeReceive(identityRequirement, id, name, type)
        return
      }
      wx.showLoading({
        mask: true,
      })
      if (that.data.processing) {
        wx.showToast({
          title: '当前正在提交订单，请勿重复操作',
          icon: 'none',
          duration: 2000, //持续的时间

        })
        return false
      }
      
      var postData = {
        MallID: that.mallId,
        PromotionID: that.options.id,
        RefIDList: id,
        PromotionName: name,
        GiftPackageID: that.giftPackageID, //H5无此参数
      }
      that.setData({
        processing: true,
      })

      common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}ReceiveCoupon`, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          that.setData({
            processing: false,
          })
          if (res.m == 1) {
            var postData_actEvent = {
              currPn: 'act_promotion::get', //优惠：act_promotion::get   活动：act_activity::get
              prevPn: '',
              mid: that.mallId,
              //mobile,
              _r: that.options.id,
              _rt: name,
            }
            that.innitGetDiscountList() //刷新列表
            that.setData({
              numbers: 1,
              bussinessID: res.d.BussinessID,
              receiveOrderID: res.d.ReceiveOrderID,
              isReceivePop: true,
              receiveImg: receivePendingImg,
              receiveTxt: '正在提交请求，请稍后',
              receiveTips: '最终领取结果以系统实际发放结果为准',
              receiveStatus: '',
            })
            setTimeout(() => {
              that.getUserReceiveStatus()
            }, 2000)
            $confirmType = 2
          } else {
            that.setData({
              isReceivePop: true,
              receiveTxt: '领取失败',
              receiveImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png',
              receiveTips: res.d.ErrName,
            })
            $confirmType = 2
          }
        },
        errorCallback: function (res) {
          wx.hideLoading()
          that.setData({
            processing: false,
          })
          if (res.m == 329) {
            common.goRoutePage($Bindmobile)

          } else if (res.m == 403) {
            common.goRoutePage($ObcUrl)

          } else if (res.m == 507) {
            that.setData({
              isReceiveLimitShow: true,
              errorwords: '暂无该优惠领取权限，详情可查看优惠详情或咨询商场',
            })
          } else {
            that.setData({
              isReceiveLimitShow: true,
              errorwords: res.e,
            })
          }
        },
      })
    }
  },

  // 身份限制只读取专用身份字段，普通优惠筛选标签不参与认证。
  getPromotionIdentityRequirement: function () {
    return getUserIdentityRequirement(this.data.detailData.UserIdentityList)
  },

  // 由优惠后端统一查询办公/公寓认证状态，C 端不直连认证 service
  getPromotionIdentityAuth: function () {
    var that = this
    var postData = {
      MallID: that.mallId,
      UserToken: common.getCookie(siteCommon.Cookie_TokenName),
    }
    return new Promise(function (resolve, reject) {
      common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetxgzdIdentityStatus`, postData, {
        successCallback: function (res) {
          var identity = res && res.d
          if (!identity
            || typeof identity.officeAuthenticated != 'boolean'
            || typeof identity.apartmentAuthenticated != 'boolean') {
            reject({ e: '身份认证状态返回异常' })
            return
          }
          resolve(identity)
        },
        errorCallback: function (res) {
          reject(res || { e: '身份认证状态查询失败' })
        },
      })
    })
  },

  checkPromotionIdentityBeforeReceive: function (requirement, id, name, type) {
    var that = this
    if (that.data.identityChecking) return
    that.setData({ identityChecking: true })
    wx.showLoading({ mask: true })
    that.getPromotionIdentityAuth()
      .then(function (auth) {
        wx.hideLoading()
        that.setData({ identityChecking: false })
        // 同时配置多个身份时，任意一个身份认证通过即可领取
        var authenticated = (requirement.needOffice && auth.officeAuthenticated)
          || (requirement.needApartment && auth.apartmentAuthenticated)
        if (authenticated) {
          that.lead(id, name, type, true)
          return
        }
        var missingIdentities = requirement.identities.filter(function (identity) {
          if (identity.code == IDENTITY_CODE_OFFICE) return !auth.officeAuthenticated
          return !auth.apartmentAuthenticated
        })
        that.showIdentityAuthLimit(missingIdentities)
      })
      .catch(function (err) {
        wx.hideLoading()
        that.setData({ identityChecking: false })
        wx.showToast({
          title: err && err.e ? err.e : '身份认证状态读取失败，请稍后重试',
          icon: 'none',
        })
      })
  },

  showIdentityAuthLimit: function (identities) {
    var identityName = identities.map(function (identity) {
      return identity.title
    }).join('/')
    this.setData({
      isIdentityAuthShow: true,
      identityAuthDesc: `请先完成${identityName}身份认证后再领取对应优惠券`,
    })
  },

  closeIdentityAuthLimit: function () {
    this.setData({ isIdentityAuthShow: false })
  },

  goIdentityCertification: function () {
    this.setData({ isIdentityAuthShow: false })

    var redirectUrl = this.pageUrl
    if (!redirectUrl && this.options && this.options.pageUrl) {
      redirectUrl = decodeURIComponent(this.options.pageUrl)
    }
    if (!redirectUrl) {
      var currentParams = Object.keys(this.options || {}).filter(function (key) {
        return key != 'pageUrl'
      }).map(function (key) {
        return `${encodeURIComponent(key)}=${encodeURIComponent(this.options[key])}`
      }, this).join('&')
      redirectUrl = `${this.domain}a/hui/${this.mallId}/promotion/detail${currentParams ? `?${currentParams}` : ''}`
    }

    var identityAuthUrl = `${this.domain}a/custom/${this.mallId}/officeIdentity/index?cb=${encodeURIComponent(redirectUrl)}`
    common.goRoutePage(identityAuthUrl)
  },
  getUserReceiveStatus: function () {
    var that = this
    let seekEnd = this.data.seekEnd
    if (seekEnd) {
      return
    }
    var postData = {
      ReceiveOrderID: that.data.receiveOrderID,
      BussinessID: that.data.bussinessID,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetUserReceiveStatus`, postData, {
      successCallback: function (res) {
        if (seekEnd) {
          return
        }
        if (res.m == 1) {
          let numbers = that.data.numbers
          let receiveStatus = res.d.ReceiveStatus
          switch (parseInt(receiveStatus)) {
          case 1:
            that.innitGetDiscountList()
            that.setData({
              isReceivePop: true,
              receiveImg: receiveSuccessImg,
              receiveTxt: '领取成功',
              receiveTips: '已成功领取，您可进入领取记录查看详情',
              receiveStatus,
            })
            break
          case 2:
            that.setData({
              isReceivePop: true,
              receiveImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png',
              receiveTxt: '领取失败',
              receiveTips: '可点击下方按钮查看优惠领取失败原因',
              receiveStatus,
            })
            break
          case 3:
            that.innitGetDiscountList()
            that.setData({
              isReceivePop: true,
              receiveImg: receiveSuccessImg,
              receiveTxt: '优惠部分领取成功',
              receiveTips: '可点击下方按钮查看优惠领取结果',
              receiveStatus,
            })
            break
          case 4:
            if (numbers == 3) {
              that.setData({
                isReceivePop: true,
                receiveImg: 'https://i1.mallcoo.cn/sp_mall/7cb3q440-b445-4bd1-9119-9f5f59652d62.png',
                receiveTxt: '抱歉，优惠领取超时',
                receiveTips: '可点击下方按钮查看发放结果',
                receiveStatus: 5,
              })
              return
            }
            numbers++
            that.setData({
              isReceivePop: true,
              receiveImg: receivePendingImg,
              receiveTxt: '正在提交请求，请稍后',
              receiveTips: '最终领取结果以系统实际发放结果为准',
              receiveStatus,
              numbers,
            })
            setTimeout(() => {
              that.getUserReceiveStatus()
            }, 3000)
            break
          }
        } else {
          that.setData({
            isReceivePop: true,
            receiveImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/handlefail-v3.png',
            receiveTxt: '领取失败',
            receiveTips: '可点击下方按钮查看优惠领取失败原因',
            receiveStatus: 2,
          })
        }
      },
      errorCallback: function (res) {
        if (seekEnd) {
          return
        }
        that.setData({
          isReceivePop: true,
          receiveImg: 'https://i1.mallcoo.cn/sp_mall/7cb3q440-b445-4bd1-9119-9f5f59652d62.png',
          receiveTxt: '抱歉，优惠领取超时',
          receiveTips: '可点击下方按钮查看发放结果',
          receiveStatus: 5,
        })
      },
    })
  },

  //获取券类型简称
  GetCouponTypeName: function (couponType) {
    switch (couponType) {
    case 1:
      return 'ptag-2'//代
    case 2:
      return 'ptag-3'//折
    case 3:
      return 'ptag-1'//兑
    case 4:
      return 'ptag-5'//惠
    case 5:
      return 'ptag-6'//停
    case 7:
      return 'ptag-4'//入
    }
  },


  //获取集团券类型简称
  GetCouponTypeName2: function (couponType) {
    switch (couponType) {
    case 1:
      return 'ptag-2'//代
    case 2:
      return 'ptag-3'//折
    case 3:
      return ''//礼(无)
    case 4:
      return 'ptag-6'//停
    case 5:
      return ''//通(无)

    }
  },

  goCouponIndex: function () {
    var that = this
    var config = that.data.detailData.CouponSysType
    if (config == 2) {
      common.goRoutePage(`${$SiteMyCoupon + that.mallId}/ThirdCoupon/CouponList `)
    }
    if (config == 1) {
      let url = that.data.receiveStatus == 1 ? `${that.domain}a/coupon/${getApp().globalData.mallId}` : `${that.domain}a/hui/${that.mallId}/promotion/prizelist`
      common.goRoutePage(url)//$SiteDomain_MyCoupon_WebSite
    }
    if (config <= 0) {
      wx.showToast({
        title: '读取配置信息出错！',
        icon: 'none',
        duration: 2000, //持续的时间

      })
      return
    }
  },

  closeReceivePop: function () {
    if ($confirmType == 1) {//跳转url
      if (!common.isNullOrEmpty($confirmUrl)) {
        common.goRoutePage($confirmUrl)
      }
    } else if ($confirmType == 2) {//查看领取记录
      this.viewCouponRecord()
    }
    this.setData({
      isReceivePop: false,
      seekEnd: true,
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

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

  //取消回调函数
  cancelCallBack () {
    this.setData({
      isReceivePop: false,
    })
  },

  closeReceiveLimit () {
    this.setData({
      isReceiveLimitShow: false,
    })
  },

  viewReceiveLimitRecord () {
    this.setData({
      isReceiveLimitShow: false,
    })
    common.goRoutePage(`${this.domain}a/hui/${this.mallId}/promotion/prizelist`)
  },

  viewCouponRecord () {
    common.goRoutePage(`${this.domain}a/hui/${this.mallId}/promotion/prizelist`)
  },

  //确定回调函数
  confirmCallBack () {
    if ($confirmType == 1) {//跳转url
      if (!common.isNullOrEmpty($confirmUrl)) {
        common.goRoutePage($confirmUrl)
      }
    } else if ($confirmType == 2) {//查看领取记录
      this.viewCouponRecord()
    }
    this.setData({
      isReceivePop: false,
      seekEnd: true,
    })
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
    let shareTitle = this.data.detailData.appletShareTitle || this.data.detailData.Name
    let sharePhoto = this.data.detailData.appletShareImg
    let shareUrl = this.shareUrl
    sharePhoto = sharePhoto ? common.formatImgUrl(sharePhoto, 500, 500, 3, 80, 'jpg') : sharePhoto
    return {
      title: shareTitle,
      path: shareUrl,// "/views/promotion/detail/detail?id=" + this.data.detailData.ID + "&mallId=" + that.options.mallId,
      imageUrl: sharePhoto,
    }
  },
  onShareTimeline: function () {
    var shareTitle = ''
    if (this.data.detailData.ShareTitle != '') {
      shareTitle = this.data.detailData.ShareTitle
    } else {
      shareTitle = this.data.detailData.Name
    }
    return {
      title: shareTitle,
      query: `id=${this.data.signid}&mallId=${this.options.mallId}&changeMid=${getApp().globalData.mallId}&pageUrl=${encodeURIComponent(this.pageUrl)}`,
    }
  },

}))
