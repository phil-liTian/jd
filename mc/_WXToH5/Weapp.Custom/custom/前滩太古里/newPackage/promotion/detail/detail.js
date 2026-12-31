// views/promotion/detail/index.js
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const $mid = 0

const $SiteQuan_API = 'a/coupon/api/'
const $SiteDomain = 'a/hui/'
const $SiteDomain_Res = 'https://res.mallcoo.net/'
const app = getApp()
const master = require('../../../utils/app/master.js')
const siteCommon = require('../../../utils/config/site.js')

var $SiteMyCoupon = '' // http://m-t.mallcoo.cn/a/custom/
var $SiteDomain_MyCoupon_WebSite = '' // m-t.mallcoo.cn/a/coupon/10057
var $Bindmobile = '' // m-t.mallcoo.cn/a/user/10057/bindmobile?redirectUrl+ encodeURIComponent(window.location.href)
var $ObcUrl = ''
var $confirmType = ''
var $confirmUrl = ''

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      customQuanData: {},
      signid: 0,
      purarch: [],
      pageTitle: '',
      detailData: [],
      conditionDesc: '',
      show: 1,
      btnShow: 1,
      buttenTitle: '',
      processing: false,
      disabled: 'disabled',
      allDisabled: 'disabled',
      isAdd: '',
      isAddName: '',
      isShow: false,
      confirmText: '确定',
      cancelText: '取消',
      beginShare: false, // 是否分享
      isReceivePop: false,
      isReceiveSuccess: false,
      receiveTitle: '',
      receiveErr: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {},

    onShow: function () {
      var that = this
      that.setData({
        signid: that.options.id,
      })

      $SiteMyCoupon = `${that.domain}a/custom/`
      $SiteDomain_MyCoupon_WebSite = `${that.domain}a/coupon/${that.mallId}`
      $Bindmobile =
        `${that.domain 
        }a/user/${ 
        that.mallId 
        }/bindmobile?redirectUrl=${ 
        encodeURIComponent(`${that.domain}a/hui/${that.options.mallId}/promotion/detail?id=${that.options.id}`)}`
      $ObcUrl =
        `${that.domain 
        }a/user/${ 
        that.mallId 
        }/obc?redirectUrl=${ 
        encodeURIComponent(`${that.domain}a/hui/${that.options.mallId}/promotion/detail?id=${that.options.id}`)}`
      this.innitGetDetail()
    },

    /**
     * 初始化优惠详情
     */
    innitGetDetail: function (callback) {
      var that = this
      console.log(that.mallId)
      var postData = {
        MallID: that.mallId,
        PromotionID: that.options.id,
        UserToken: common.getCookie(siteCommon.Cookie_TokenName),
      }

      common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}Get`, postData, {
        successCallback: function (res) {
          if (res == null || res.d == null) return
          var result = res.d

          result.IsSupportAppletShare ? wx.showShareMenu() : wx.hideShareMenu()

          var buttenTitle = '领取全部优惠'
          var allDisabled = ''
          if (result.Status == 3) {
            buttenTitle = '优惠过期'
            allDisabled = 'disabled'
          } else if (result.Status == 2) {
            buttenTitle = '优惠未开始'
            allDisabled = 'disabled'
          }

          // 领取条件 start
          // 领取条件说明
          var conditionDesc = ''
          var show = 1
          // 开启了领取条件
          if (res.d.MemberLimit && res.d.MemberLimit.IsGetLimit) {
            // 绑定手机号
            if (res.d.IsBindMobile) {
              conditionDesc = '领取时需提供手机号'
            }
            // 付费会员
            if (res.d.IsIncludeVipCard) {
              conditionDesc += `限${res.d.VipCardName}`
            }
            // 会员等级
            if (res.d.IsNeedCardType && !common.isNullOrEmpty(res.d.MemberLimit.MallCardTypeName)) {
              if (conditionDesc.length > 0) {
                conditionDesc += ','
              }
              if (res.d.IsIncludeVipCard) {
                if (res.d.IsAllCardType) {
                  conditionDesc += '且为会员可领取'
                } else {
                  conditionDesc += `且类型为:${res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1)}的会员可领取`
                }
              } else {
                if (res.d.IsAllCardType) {
                  conditionDesc += '限会员领取'
                } else {
                  conditionDesc += `限${res.d.MemberLimit.MallCardTypeName.substring(0, res.d.MemberLimit.MallCardTypeName.length - 1)}会员领取`
                }
              }
            }
          }
          // 如果为空，领取条件不展示
          if (conditionDesc == '') {
            show = 0
          }

          result.Photo = common.formatImgUrl(res.d.Photo, 710, 340, 0, 100, 'jpg')
          // result.Article = common.formatRichText(result.Article);
          if (result.SharePhoto != '') {
            result.SharePhoto = common.formatImgUrl(res.d.SharePhoto, 300, 240, 1, 100, '_raw')
          }
          if (result.NotShowInList) {
            wx.hideShareMenu({
              complete: res => {},
            })
          }

          that.setData({
            detailData: result,
            conditionDesc: conditionDesc,
            show: show,
            buttenTitle: buttenTitle,
            pageTitle: result.Name,
            allDisabled: allDisabled,
          })
          that.innitGetDiscountList()
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          wx.showModal({
            content: res.e,
            showCancel: false,
            success: function (res) {
              if (res.confirm) {
                // 这里是点击了确定以后
                wx.navigateBack({
                  delta: 1,
                })
              } else {
              }
            },
          })
        },
      })
    },

    /**
     * 初始化优惠券
     */
    // innitGetDiscountList: function(callback) {
    //   var that = this
    //   var postData = {
    //     MallID: that.mallId,
    //     PromotionID: that.options.id,
    //   }
    //   var url = api.ApiRootUrl_Hui_Promotion + 'GetNoLoginDiscountList'
    //   if (!common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_TokenName))) {
    //     url = api.ApiRootUrl_Hui_Promotion + 'GetDiscountList'
    //   }
    //   common.invokeAPI(url, postData, {
    //     successCallback: function(res) {
    //       if (res == null || res.d == null) {
    //         that.setData({
    //           btnShow: 0,
    //         })
    //         return
    //       }
    //
    //       that.setData({
    //         disabled: '',
    //       })
    //
    //       var result = res.d
    //       var isAdd = ''
    //       var isAddName = ''
    //       var isDisabled = true
    //       result.forEach(function(item) {
    //         if (item.CouponSysType == 2) {
    //           item.couponTypeName = that.GetCouponTypeName2(item.Type)
    //         } else {
    //           item.couponTypeName = that.GetCouponTypeName(item.Type)
    //         }
    //         item.title = ''
    //         item.strText = ''
    //         if (item.Status == -1 && that.data.buttenTitle != '优惠过期') {
    //           item.title = '已过期'
    //           item.disabled = 'disabled'
    //         } else if (item.Status == 0 && that.data.buttenTitle != '优惠过期') {
    //           item.title = '已领光'
    //           item.disabled = 'disabled'
    //         } else if (item.Status == 1) {
    //           //1:已达到每人领取上限
    //           item.title = '查看'
    //         } else if (item.Status == 2 && that.data.buttenTitle != '优惠过期') {
    //           //2:未领取
    //           item.title = '立即领取'
    //           isDisabled = false
    //         } else if (item.Status == 3 && that.data.buttenTitle != '优惠过期') {
    //           //3:未领完
    //           item.strText = '已领' + item.UserGetCount + '张'
    //           item.title = '立即领取'
    //           isDisabled = false
    //         } else if (item.Status == 4 && that.data.buttenTitle != '优惠过期') {
    //           //4:已达到每日领取上限
    //           item.title = '今日领完'
    //           item.disabled = 'disabled'
    //         }
    //         if (that.data.buttenTitle == '优惠未开始') {
    //           item.title = ''
    //           item.strText = ''
    //           isDisabled = false
    //         }
    //         if (that.data.buttenTitle == '优惠过期') {
    //           isDisabled = false
    //         }
    //         if (item.Status == 2 || item.Status == 3) {
    //           if (common.isNullOrEmpty(isAdd)) {
    //             isAdd = item.ID
    //           } else {
    //             isAdd = isAdd + ',' + item.ID
    //           }
    //           if (common.isNullOrEmpty(isAddName)) {
    //             isAddName = item.Name
    //           } else {
    //             isAddName = isAddName + ',' + item.Name
    //           }
    //         }
    //       })
    //       //未过期已领完情况下 不展示
    //       if (isDisabled) {
    //         var btnShow = 0
    //         that.setData({
    //           btnShow: btnShow,
    //         })
    //       }
    //       that.setData({
    //         // purarch: result,
    //         isAdd: isAdd,
    //         isAddName: isAddName,
    //       })
    //       that.GetRuleByPutIDs(result)
    //     },
    //     errorCallback: function(res) {
    //       console.log('errorCallback = ' + JSON.stringify(res))
    //     },
    //   })
    // },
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
              btnShow: 0,
            })
            return
          }

          that.setData({
            disabled: '',
          })

          var result = res.d
          var isAdd = ''
          var isAddName = ''
          var isDisabled = true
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
              item.title = '已领光'
              item.disabled = 'disabled'
            } else if (item.Status == 1) {
              // 1:已达到每人领取上限
              item.title = '已达上限'
            } else if (item.Status == 2 && that.data.buttenTitle != '优惠过期') {
              // 2:未领取
              item.title = '立即领取'
              isDisabled = false
            } else if (item.Status == 3 && that.data.buttenTitle != '优惠过期') {
              // 3:未领完
              item.strText = `已领${item.UserGetCount}张`
              item.title = '立即领取'
              isDisabled = false
            } else if (item.Status == 4 && that.data.buttenTitle != '优惠过期') {
              // 4:已达到每日领取上限
              item.title = '今日领完'
              item.disabled = 'disabled'
            }
            if (that.data.buttenTitle == '优惠未开始') {
              item.title = ''
              item.strText = ''
              isDisabled = false
            }
            if (that.data.buttenTitle == '优惠过期') {
              isDisabled = false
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
          // 未过期已领完情况下 不展示
          if (isDisabled) {
            var btnShow = 0
            that.setData({
              btnShow: btnShow,
            })
          }
          that.setData({
            // purarch: result,
            isAdd: isAdd,
            isAddName: isAddName,
          })
          // that.GetRuleByPutIDs(result)
          that.setData({
            customQuanData: {
              maxDisplay: null, // 最大展示条数 null:不限制
              quanList: result,
              isDiscount: true, // 优惠券
              isCanReceive: that.data.allDisabled != 'disabled', // 是否可以领取
            },
          })
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },
    GetRuleByPutIDs: function (result) {
      var that = this

      let PICMIDList = result.map(item => {
        return item.ID
      })
      var postData = {
        MallID: that.mallId,
        PICMIDList: PICMIDList,
      }
      var url = `${that.domain + $SiteQuan_API}CouponRule/GetRuleByPutIDs` // 券api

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

              let w = 72,
                h = w,
                defImg = `${getApp().globalData.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${defaultLogoName}.png`
              if (dItem.Type != 5) {
                dItem.LogoList.forEach((m, i) => {
                  dItem.LogoList[i] = {
                    url: common.formatImgUrl(m, w, h, 1, 100, '_raw'),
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
                item.LogoList = [
                  {
                    url: defImg,
                    isDefaultPics: true,
                  },
                ]
              }
            }
          })
          that.setData({
            purarch: result,
          })

          // 处理是否展示“商户信息
          result.forEach((item, index) => {
            if (item.JoinShopList.length > 1) {
              let firstOne = 0
              wx.createSelectorQuery()
                .select(`#JoinShopList_${item.ID}_0`)
                .boundingClientRect(rect => {
                  firstOne = rect.top
                  console.log('firstOne', firstOne)
                })
                .exec()
              let lastIndex = 0,
                isFinish = false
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
                          console.log('firstOne___End', firstOne, rect.top, lastIndex)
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
                  })
                  .exec()
              })
            }
          })
        },
        errorCallback: function (res) {
          // console.log("errorCallback = " + JSON.stringify(res))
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
      if (e.detail) {
        e = e.detail
      }
      var that = this
      var count = e.currentTarget.dataset['count']
      var cviid = e.currentTarget.dataset['cviid']
      var id = e.currentTarget.dataset['id']
      var status = e.currentTarget.dataset['status']
      var name = e.currentTarget.dataset['name']
      if (status == 2 || status == 3) {
        // 领取
        that.lead(id, name, 1)
      } else if (status == 1) {
        // 查看
        var config = that.data.detailData.CouponSysType
        if (config == 2) {
          common.goRoutePage(`${$SiteMyCoupon + that.mallId}/ThirdCoupon/CouponList `)
        } else {
          if (count > 1) {
            // 多张
            common.goRoutePage($SiteDomain_MyCoupon_WebSite)
            return
          } // 单张
          else {
            var url = `${$SiteDomain_MyCoupon_WebSite}/MyCoupon/Details?couponID=${cviid}`
            common.goRoutePage(url)
            return
          }
        }
      }
    },

    /**
     *全部领取
     */
    clickReceiveAll: function (e) {
      var that = this
      var id = e.currentTarget.dataset['id']
      var name = e.currentTarget.dataset['name']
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
            duration: 2000, // 持续的时间
          })
          break
      }
    },

    lead: function (id, name, type) {
      // 领券 type(1:单券领取;2:多券领取; )
      var that = this
      if (!common.isLogin()) {
        let pageUrl = that.pageUrl
        common.goAuthPage(pageUrl)
        // that.setData({
        //   isShow: true,
        //   title: '请先登录',
        //   confirmText:'登陆'
        // })
        $confirmType = 1
        $confirmUrl = `${that.domain}a/user/${that.mallId}/login`
      } else {
        wx.showLoading({
          mask: true,
        })
        if (that.data.processing) {
          wx.showToast({
            title: '当前正在提交订单，请勿重复操作',
            icon: 'none',
            duration: 2000, // 持续的时间
          })
          return false
        }
        var postData = {
          MallID: that.mallId,
          PromotionID: that.options.id,
          RefIDList: id,
          PromotionName: name,
          GiftPackageID: that.giftPackageID, // H5无此参数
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
                currPn: 'act_promotion::get', // 优惠：act_promotion::get   活动：act_activity::get
                prevPn: '',
                mid: that.mallId,
                // mobile,
                _r: that.options.id,
                _rt: name,
              }
              // statistics.doActEvent(postData_actEvent);

              that.innitGetDiscountList() // 刷新列表
              if (false) {
                // $IsFromMp && type == 1 && res.d.WXCardID != undefined && res.d.WXCardID != "" && res.d.WXCardID != null
                // var openid = util.getCookie($OpenIDCookieName);
                // mp.addWxCard($WxCardSignatureAPI, that.mallId, res.d.WXCardID, res.d.VCode.toString(), openid);
              } else {
                // 单张券领取成功
                // if (type == 1) {
                that.setData({
                  isReceivePop: true,
                  isReceiveSuccess: true,
                  receiveErr: '可点击下方按钮查看领取结果',
                  // title: '领取成功',
                  // confirmText: '查看券包'
                })
                $confirmType = 2

                // } else { //全部券领取成功
                //   that.setData({
                //     isReceivePop: true,
                //     isReceiveSuccess: true
                //     // isShow: true,
                //     // title: '领取成功',
                //     // content: '您已全部领取成功',
                //     // confirmText: '查看券包'
                //   })
                //   $confirmType = 2;
                // }
              }
            } // 部分失败
            else {
              // //部分券领取成功部分券领取失败
              // if (type == 2 && res.d.IsPartSuccess != undefined && res.d.IsPartSuccess != null && res.d.IsPartSuccess) {
              //   that.innitGetDiscountList(); //刷新列表
              //   that.setData({
              //     // isShow: true,
              //     // title: '领取结果',
              //     // content: res.d.ErrName,
              //     // confirmText: '查看券包',
              //     receiveTitle: "领取结果",
              //     receiveErr: res.d.ErrName,
              //     isReceivePop: true,
              //     isReceiveSuccess: false
              //   })
              //   $confirmType = 2;
              // } else { //全部失败
              that.setData({
                isReceivePop: true,
                receiveTitle: '领取失败',
                receiveErr: res.d.ErrName,
              })
              $confirmType = 2
              // }
            }
          },
          errorCallback: function (res) {
            wx.hideLoading()
            that.setData({
              processing: false,
            })
            if (res.m == 329) {
              // wx.showModal({
              //   title: '提示',
              //   content: '您还没有绑定手机号，无法报名领取此优惠券。是否去绑定手机号？',
              //   showCancel: true,
              //   confirmText: '确定',
              //   success: function(res) {
              //     if (res.confirm) {
              //       common.goRoutePage($Bindmobile);
              //     }
              //   },
              // });

              // that.setData({
              //   isShow: true,
              //   title: '提示',
              //   content: '您还没有绑定手机号，无法报名领取此优惠券。是否去绑定手机号？',
              //   confirmText: '确定'
              // })
              // $confirmType = 1;
              // $confirmUrl = $Bindmobile;
              common.goRoutePage($Bindmobile)
            } else if (res.m == 403) {
              // wx.showModal({
              //   title: '提示',
              //   content: '您还不是会员，无法领取。是否先开通会员卡？',
              //   showCancel: true,
              //   confirmText: '确定',
              //   success: function(res) {
              //     if (res.confirm) {
              //       common.goRoutePage($ObcUrl);
              //     }
              //   },
              // });
              // that.setData({
              //   isShow: true,
              //   title: '提示',
              //   content: '您还不是会员，无法领取。是否先开通会员卡？',
              //   confirmText: '确定'
              // })
              // $confirmType = 1;
              // $confirmUrl = $ObcUrl;
              common.goRoutePage($ObcUrl)
            } else {
              wx.showToast({
                title: res.e,
                icon: 'none',
                duration: 2000, // 持续的时间
              })
            }
          },
        })
      }
    },

    // 获取券类型简称
    GetCouponTypeName: function (couponType) {
      switch (couponType) {
        case 1:
          return 'ptag-2' // 代
        case 2:
          return 'ptag-3' // 折
        case 3:
          return 'ptag-1' // 兑
        case 4:
          return 'ptag-5' // 惠
        case 5:
          return 'ptag-6' // 停
        case 7:
          return 'ptag-4' // 入
      }
    },

    // 获取集团券类型简称
    GetCouponTypeName2: function (couponType) {
      switch (couponType) {
        case 1:
          return 'ptag-2' // 代
        case 2:
          return 'ptag-3' // 折
        case 3:
          return '' // 礼(无)
        case 4:
          return 'ptag-6' // 停
        case 5:
          return '' // 通(无)
      }
    },

    goCouponIndex: function () {
      var that = this
      var config = that.data.detailData.CouponSysType
      if (config == 2) {
        common.goRoutePage(`${$SiteMyCoupon + that.mallId}/ThirdCoupon/CouponList `)
      }
      if (config == 1) {
        common.goRoutePage(`${that.domain}a/hui/${that.mallId}/promotion/prizelist`) // $SiteDomain_MyCoupon_WebSite
      }
      if (config <= 0) {
        wx.showToast({
          title: '读取配置信息出错！',
          icon: 'none',
          duration: 2000, // 持续的时间
        })
        return
      }
    },

    closeReceivePop: function () {
      this.setData({
        isReceivePop: false,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    // 取消回调函数
    cancelCallBack () {
      this.setData({
        isReceivePop: false,
      })
    },
    // 确定回调函数
    confirmCallBack () {
      var that = this
      if ($confirmType == 1) {
        // 跳转url
        if (!common.isNullOrEmpty($confirmUrl)) {
          common.goRoutePage($confirmUrl)
        }
      } else if ($confirmType == 2) {
        // 查看券包
        that.goCouponIndex()
      }
      this.setData({
        isReceivePop: false,
      })
    },

    // 点击分享操作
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
      var that = this
      var shareTitle = ''
      var sharePhoto = ''
      if (this.data.detailData.ShareTitle != '') {
        shareTitle = this.data.detailData.ShareTitle
      } else {
        shareTitle = this.data.detailData.Name
      }

      if (this.data.detailData.SharePhoto != '') {
        sharePhoto = this.data.detailData.SharePhoto
      } else {
        sharePhoto = this.data.detailData.Photo
      }
      let shareUrl = this.shareUrl
      return {
        title: shareTitle,
        path: shareUrl, // "/views/promotion/detail/detail?id=" + this.data.detailData.ID + "&mallId=" + that.options.mallId,
        // imageUrl: sharePhoto,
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
      }
    },
  })
)
