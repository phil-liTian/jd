const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const master = require('../../../utils/app/master.js')
const initPageData = require('../../../extra/page/initPageData.js')
import {getWxMiniOpenID,syncWyUser} from '../../../extra/apis/user/index'
Page(
  master.build({
    autologinCallback: function () {
      console.log('身份获取结束')
      this.setData({
        hasGetLoginStatus: true,
      })
      if(common.isLogin()) {
        /* 获取openId unionId */
        this.getUserWxId()
      }

    },
    setShowStatus (e) {
      const {type} = e.currentTarget.dataset
      this.setData({
        [`${type}Show`] : e.detail,
      })
    },
    data: {
      hasGetLoginStatus: false,
      isFirstIn: true, // 是否首次进入
      ua_page: 'home',
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, // 会员消息相关
      syncErrCode: 0, // 开卡失败状态
      isNotFillFieldForReCreateMallCard: false, // 重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, // 跳转地址集合
      giftHide: false, // 礼包是否关闭
      giftMemerberHide: false, // 完善个人资料是否关闭
      countdown: '刷新', // 刷新倒计时
      intervalStarted: false, // 倒计时是否开始
      ref: true, // 是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      // 测试绑定手机号码
      isShowPhone: false,
      nearby: {}, // 距离最近的一个商场对象
      isShowModal: false, // 距离弹窗
      popShow: false, // 弹窗广告的切换
      longImgPageIndex: 1, // 长图的pageIndex
      tabShowIndex: 0,
      tabShoppingList: [],
      isAddminiShow: false,
      showPopEnable: false,
      showPopCouponGift: false,
      couponInformationList: [],
      memberId: '',
      businessCode: '',
      userToken: '',
    },
    getCoupon: function () {
      let url =
        `https://dhy-sc.xincheng.com/mall/home?memberId=${ 
        this.data.memberId 
        }&businessCode=${ 
        this.data.businessCode 
        }&userMallToken=${ 
        this.data.userToken}`
      common.goRoutePage(url)
    },
    // 验证大会员
    queryCMemberInfo: function () {
      if (!common.isLogin()) {
        return
      }
      var wxOpenID = common.getWxOpenId()
      var wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
      var wxMNPUnionID = common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName)

      let data = {
        mallID: getApp().globalData.mallId,
        wxOpenID: wxMNPOpenID, // 小程序openid
        wxUnionId: wxMNPUnionID,
        wxServiceId: wxOpenID, // 微信openid
      }

      common.invokeAPI(`${getApp().globalData.domain}api/custom/XCWY/queryCMemberInfo`, data, {
        successCallback: res => {
          if (res && res.m == 1) {
            let resultData = res.d
            resultData.couponInformationList.forEach((e, i) => {
              e.couponAmount = parseInt(e.couponAmount)
              e.full = parseInt(e.full)
            })
            this.setData({
              showPopCouponGift: true,
              couponInformationList: resultData.couponInformationList,
              memberId: resultData.memberId,
              businessCode: resultData.businessCode,
              userToken: resultData.userToken,
            })
          }
        },
        errorCallback: res => {
          if (res.m == 501 || res.m == 502) {
            this.setData({
              showPopEnable: true,
            })
          }
        },
      })
    },
    // 注册会员
    registerCMember: function () {
      if (!common.isLogin()) {
        return
      }
      var wxOpenID = common.getWxOpenId()
      var wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
      var wxMNPUnionID = common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName)

      let data = {
        mallID: getApp().globalData.mallId,
        wxOpenID: wxMNPOpenID, // 小程序openid
        wxUnionId: wxMNPUnionID,
        wxServiceId: wxOpenID, // 微信openid
      }

      common.invokeAPI(`${getApp().globalData.domain}api/custom/XCWY/registerCMember`, data, {
        successCallback: res => {
          if (res && res.m == 1) {
            this.queryCMemberInfo()
            this.setData({
              showPopEnable: false,
            })
          }
        },
        errorCallback: res => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          this.setData({
            showPopEnable: false,
          })
        },
      })
    },
    handlePopEnable: function () {
      this.setData({
        showPopEnable: false,
      })
    },
    onReady: function () {},
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
        statusBarHeight: getApp().globalData.statusBarHeight + 9,
      })
      if (this.data.isFirstIn) {
        return
      }
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      this.directMallGet()

      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount()
            this.getUserAndMallCard()
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount()
            this.getNewTip()
          } else if (item && item.PageAsse == 101) {
            this.getNoticeFavoriteAndCheckinCount()
          } else if (item && item.PageAsse == 102) {
            this.getMemberGradeSetting()
            this.getUserGiftPackage()
            this.getUserGiftPackageForMemerInfo()
          } else if (item && item.PageAsse == 103) {
            this.getMemberPlus()
          } else if (item && item.PageAsse == 108) {
            this.getDistribtutionSummary()
          }
        })
      }
      wx.onAppShow(result => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
      clearInterval(this.data.setListInterval)
    },
    onHide: function () {
      clearInterval(this.data.setListInterval)
    },
    onLoad: function (options) {
      let id = options.id
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      this.directMallGet()
      this.getShops()
      let loadPageData = {
        PageType: 1,
        Platform: 11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData()

      let cancelSelectMallId = common.getCookie('cancelSelectMallId')
      if (!common.isNullOrEmpty(cancelSelectMallId)) {
        // 不为空，
        this.selectMallId = cancelSelectMallId
      }

      // 判定是否是会员弹框
      this.queryCMemberInfo()
    },
    /* 获取openId unionId */
    async getUserWxId () {
      let userWxID = wx.getStorageSync('userWxIDSync')
      if(!userWxID) {
        const res = await wx.login()
        if(!res.code) {
          return
        }
        const code2Json = await getWxMiniOpenID({
          AppId: getApp().globalData.appId,
          AuthCode: res.code,
        })
        const {WxMiniUnionId,WxMiniOpenId} = code2Json.d
        userWxID = {
          unionid: WxMiniUnionId,
          wxMiniOpenID: WxMiniOpenId,
        }
        syncWyUser({
          unionid: WxMiniUnionId,
          wxMiniOpenID: WxMiniOpenId,
        }).then((res) => {
          if(res.d.bizCode !== 1) {
            return
          }
          wx.setStorage({
            key: 'userWxIDSync',
            data: {
              unionid: WxMiniUnionId,
              wxMiniOpenID: WxMiniOpenId,
            },
          })
        })
      }
    },
    getShops () {
      const app = getApp()
      let { domain } = app.globalData,
        that = this,
        data = { groupId: getApp().globalData.groupId },
        groupmalls = common.getCookie('xcwyGroupMalls') || '[]'
      groupmalls = JSON.parse(groupmalls)

      if (groupmalls.length) {
        this.locationHandle(groupmalls)
        return
      }

      common.invokeAPI(`${domain}api/custom/XCWY/GroupMalls`, data, {
        successCallback: res => {
          if (res && res.m == 1) {
            common.setCookie('xcwyGroupMalls', JSON.stringify(res.d))
            that.locationHandle(res.d)
          }
        },
        errorCallback (err) {},
      })
    },
    locationHandle (res) {
      let malldata = { arr: [] }
      res.forEach(item => {
        item.list &&
          item.list.forEach(city => {
            city.list.forEach(shop => {
              malldata.arr.push({
                City: city.MallCityName,
                MallName: shop.MallName,
                MallId: shop.MallID,
                Location: {
                  Longitude: shop.Longitude,
                  Latitude: shop.Latitude,
                },
              })
            })
          })
      })

      this.getLocation(malldata)
    },
    getLocation (res) {
      if (!res.arr) return
      var arr = res.arr
      var _that = this

      if (!getApp().globalData.setMallStatus) {
        getApp().globalData.setMallStatus = 0
      }
      var that = this
      // 获取当前位置
      wx.getLocation({
        type: 'wgs84',
        success (res) {
          let { latitude, longitude } = res
          let minDistance = 0
          let nearBy = {}
          arr.map(item => {
            let distance = common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
            if (minDistance === 0 || minDistance - distance > 0) {
              minDistance = distance
              nearBy = item
            }
          })
          if (getApp().globalData.mallId !== nearBy.MallId && getApp().globalData.setMallStatus === 0) {
            let mallid = common.getCookie('selectMallId')
            if (!common.isNullOrEmpty(mallid) && !_that.selectMallId && nearBy.MallId && nearBy.MallId > 0) {
              // 不一致且非首次进入
              _that.setData({
                isShowModal: true,
                nearby: {
                  minDistance,
                  nearbyLocation: nearBy,
                },
              })
            } else {
              // 不一致且首次进入
              if (nearBy.MallId && common.isNullOrEmpty(mallid)) {
                _that.selectComponent('#mcAddress').setMallName(nearBy.MallName)
                getApp().setMallId(nearBy.MallId)
                common.switchMall()
                common.setCookie('selectMallId', nearBy.MallId)
                that.onPullDownRefresh(true)
              }
            }
            getApp().globalData.setMallStatus = 1 // 弹窗的状态
          }
        },
        fail (err) {
          console.log(err)
        },
      })
    },

    onReachBottom () {
      this.reachBottom()
    },
    // 切换商场确认
    confirmCallBack: function () {
      this.setData({
        isShowModal: false,
      })
      this.selectComponent('#mcAddress').setMallName(this.data.nearby.nearbyLocation.MallName)
      let mid = this.data.nearby.nearbyLocation.MallId
      // var selectMallId = mid
      getApp().setMallId(mid)
      // this.setData({
      //   popShow: true,
      // })
      common.setCookie('selectMallId', mid)
      this.onPullDownRefresh(true)
    },

    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },
    getMallTabHomeControl: function () {
      var app = getApp()
      var that = this
      let postData = {
        MallID: app.globalData.mallId,
      }
      common.invokeAPI(`${app.globalData.domain}api/custom/CustomControl/TabHomeControl`, postData, {
        successCallback (res) {
          if (res.d) {
            var resList = res.d
            var dateNow = Date.now()

            for (var i in resList) {
              var itemList = resList[i].Items

              if (resList[i].DataSource == 1) {
                resList[i].listUrl = `${app.globalData.domain}a/tuan/${app.globalData.mallId}/tuan/index`
              } else if (resList[i].DataSource == 2) {
                resList[i].listUrl = `${app.globalData.domain}a/gift/${app.globalData.mallId}`
              } else if (resList[i].DataSource == 3) {
                resList[i].listUrl = `${app.globalData.domain}a/hui/${app.globalData.mallId}/promotion/index?t=1&orderF=5&IsNew=true`
              } else if (resList[i].DataSource == 4) {
                resList[i].listUrl = `${app.globalData.domain}a/hui/${app.globalData.mallId}/promotion/index?t=2&orderF=5&IsNew=true`
              }
              for (var j in itemList) {
                if (!common.isNullOrEmpty(itemList[j].Image)) {
                  if (resList[i].ShowType == 2) {
                    itemList[j].imageUrl = common.formatImgUrl(itemList[j].Image, 330, 330, 1, 100, '_raw')
                  } else {
                    itemList[j].imageUrl = common.formatImgUrl(itemList[j].Image, 180, 180, 1, 100, '_raw')
                  }
                }
                if (resList[i].DataSource != 2) {
                  // 非积分换礼
                  if (!common.isNullOrEmpty(itemList[j].BeginTime) && !common.isNullOrEmpty(itemList[j].EndTime)) {
                    let sTime = itemList[j].BeginTime
                    let eTime = itemList[j].EndTime
                    sTime = sTime.replace(/-/g, '/')
                    eTime = eTime.replace(/-/g, '/')
                    let bTime = new Date(sTime)
                    bTime = bTime.getTime()
                    let endTime = new Date(eTime)
                    endTime = endTime.getTime()
                    if (dateNow > endTime) {
                      itemList[j].tagName = '已结束'
                      itemList[j].tagType = 2
                    } else if (dateNow < bTime) {
                      if (resList[i].DataSource == 1) {
                        // 团购
                        itemList[j].tagName = '未开始'
                        itemList[j].tagType = 2
                      } else {
                        itemList[j].tagName = '即将开始'
                        itemList[j].tagType = 3
                      }
                    } else if (bTime < dateNow && dateNow < endTime) {
                      itemList[j].tagType = 1

                      if (resList[i].DataSource == 1) {
                        // 团购
                        if (itemList[j].Type === 3) {
                          itemList[j].tagName = '秒杀'
                        }
                      } else {
                        itemList[j].tagName = '进行中'
                      }
                    }
                    let st = itemList[j].BeginTime.replace(/-/g, '.').split(' ')[0]
                    let et = itemList[j].EndTime.replace(/-/g, '.').split(' ')[0]
                    itemList[j].Timestring = `${st}-${et}`
                  }
                }
                if (resList[i].DataSource == 1) {
                  itemList[j].detailUrl = `${app.globalData.domain}a/tuan/${app.globalData.mallId}/tuan/detail?tid=${itemList[j].ID}`
                } else if (resList[i].DataSource == 2) {
                  itemList[j].detailUrl = `${app.globalData.domain}a/gift/${app.globalData.mallId}/detail?gid=${itemList[j].ID}`
                } else if (resList[i].DataSource == 3) {
                  itemList[j].detailUrl = `${app.globalData.domain}a/hui/${app.globalData.mallId}/activity/detailV2?id=${itemList[j].ID}`
                } else if (resList[i].DataSource == 4) {
                  itemList[j].detailUrl = `${app.globalData.domain}a/hui/${app.globalData.mallId}/promotion/detail?id=${itemList[j].ID}`
                } else if (resList[i].DataSource == 5) {
                  itemList[j].detailUrl = `${app.globalData.domain}a/shopping/${app.globalData.mallId}/Product/Detail?id=${itemList[j].ID}`
                }
              }
            }

            let pageJson = that.data.pageJson
            if (pageJson) {
              let dlist = pageJson.find(item => {
                return item && item.Name === '吾悦集团-小程序-首页Tab组件'
              })
              if (dlist) {
                dlist.dataList = resList
                that.setData({
                  pageJson: pageJson,
                  tabShoppingList: resList[0],
                  tabShowIndex: 0,
                })
              }
            }
          }
        },
        errorCallback (err) {},
      })
    },
    //
    tapShow: function (e) {
      var index = e.currentTarget.dataset.index
      let pageJson = this.data.pageJson
      if (pageJson) {
        let dlist = pageJson.find(item => {
          return item && item.Name === '吾悦集团-小程序-首页Tab组件'
        })
        if (dlist) {
          this.setData({
            tabShowIndex: index,
            tabShoppingList: dlist.dataList[index],
          })
        }
      }
    },

    // 获取mall活动列表
    getMallWYHomeControl: function () {
      const app = getApp()
      var that = this
      let postData = {
        MallID: app.globalData.mallId,
      }
      common.invokeAPI(`${app.globalData.domain}api/custom/CustomControl/WYHomeControl`, postData, {
        successCallback (res) {
          if (res.d) {
            var resList = res.d
            var dateNow = Date.now()

            for (var i in resList) {
              var itemList = resList[i].Items

              if (resList[i].DataSource == 1) {
                resList[i].listUrl = `${app.globalData.domain}a/tuan/${app.globalData.mallId}/tuan/index`
              } else if (resList[i].DataSource == 2) {
                resList[i].listUrl = `${app.globalData.domain}a/gift/${app.globalData.mallId}`
              } else if (resList[i].DataSource == 3) {
                resList[i].listUrl = `${app.globalData.domain}a/hui/${app.globalData.mallId}/promotion/index?t=1&orderF=5&IsNew=true`
              } else if (resList[i].DataSource == 4) {
                resList[i].listUrl = `${app.globalData.domain}a/hui/${app.globalData.mallId}/promotion/index?t=2&orderF=5&IsNew=true`
              }

              for (var j in itemList) {
                if (!common.isNullOrEmpty(itemList[j].Image)) {
                  if (resList[i].ShowType == 1) {
                    itemList[j].imageUrl = common.formatImgUrl(itemList[j].Image, 120, 120, 1, 100, '_raw')
                  } else {
                    itemList[j].imageUrl = common.formatImgUrl(itemList[j].Image, 306, 306, 1, 100, '_raw')
                  }
                }
                if (resList[i].DataSource != 2) {
                  // 非积分换礼

                  if (!common.isNullOrEmpty(itemList[j].BeginTime) && !common.isNullOrEmpty(itemList[j].EndTime)) {
                    let sTime = itemList[j].BeginTime
                    let eTime = itemList[j].EndTime
                    sTime = sTime.replace(/-/g, '/')
                    eTime = eTime.replace(/-/g, '/')
                    let bTime = new Date(sTime)
                    bTime = bTime.getTime()
                    let endTime = new Date(eTime)
                    endTime = endTime.getTime()
                    if (dateNow > endTime) {
                      itemList[j].tagName = '已结束'
                      itemList[j].tagType = 2
                    } else if (dateNow < bTime) {
                      if (resList[i].DataSource == 1) {
                        // 团购
                        itemList[j].tagName = '未开始'
                        itemList[j].tagType = 2
                      } else {
                        itemList[j].tagName = '即将开始'
                        itemList[j].tagType = 3
                      }
                    } else if (bTime < dateNow && dateNow < endTime) {
                      itemList[j].tagType = 1

                      if (resList[i].DataSource == 1) {
                        // 团购
                        if (itemList[j].Type === 3 && itemList[j].Stock != 0) {
                          itemList[j].tagName = '秒杀'
                        } else if (itemList[j].Type === 1 && itemList[j].Stock != 0) {
                          itemList[j].tagName = '进行中'
                        } else if (itemList[j].Stock == 0) {
                          itemList[j].tagName = '已售罄'
                          itemList[j].tagType = 2
                        }
                      } else {
                        itemList[j].tagName = '进行中'
                      }
                    }
                    let st = itemList[j].BeginTime.replace(/-/g, '.').split(' ')[0]
                    let et = itemList[j].EndTime.replace(/-/g, '.').split(' ')[0]
                    itemList[j].Timestring = `${st}-${et}`
                  }
                }
                if (resList[i].DataSource == 1) {
                  itemList[j].detailUrl = `${app.globalData.domain}a/tuan/${app.globalData.mallId}/tuan/detail?tid=${itemList[j].ID}`
                } else if (resList[i].DataSource == 2) {
                  itemList[j].tagName = '进行中'
                  itemList[j].detailUrl = `${app.globalData.domain}a/gift/${app.globalData.mallId}/detail?gid=${itemList[j].ID}`
                } else if (resList[i].DataSource == 3) {
                  itemList[j].detailUrl = `${app.globalData.domain}a/hui/${app.globalData.mallId}/activity/detailV2?id=${itemList[j].ID}`
                } else if (resList[i].DataSource == 4) {
                  itemList[j].detailUrl = `${app.globalData.domain}a/hui/${app.globalData.mallId}/promotion/detail?id=${itemList[j].ID}`
                }
              }
            }

            let pageJson = that.data.pageJson
            if (pageJson) {
              let dlist = pageJson.find(item => {
                return item && item.Name === '吾悦集团-小程序-首页定制'
              })
              if (dlist) {
                dlist.dataList = resList
                that.setData({ pageJson: pageJson })
              }
            }
          }
        },
        errorCallback (err) {},
      })
    },
  })
)
