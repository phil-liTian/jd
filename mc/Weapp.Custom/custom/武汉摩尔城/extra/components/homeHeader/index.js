// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
import baseBehavior from '../../../utils/behavior/baseBehavior'
import {getModulesByName} from '../../apis/common'
import {getFocusPhotos} from '../../apis/custom'
var selectMallId = 0
Component({
  behaviors: [baseBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    headData: {
      type: Object,
      value: {},
    },
  },
  observers: {
    headData: function (newVal) {
      this.setData({
        userData: newVal,
      })
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    showMiniTip: false,
    top: getApp().globalData.statusBarHeight,
    proList: [],
    swiperlist: [],
    swipercurrent: 1,
    leftMenuState: 'left_menu',
    // navComStyle: `top:${getApp().globalData.statusBarHeight + 44}px;padding-top: 26rpx;`,
    navComStyle: 'top:0px; padding-top: 26rpx;',
    maskState: 'mask on',
    popStatus: false,
    mallList: [], // 城市列表
    nearbyMid: '', // 最近的城市
    nearbyMall: '', // 最近的商场
    login: common.isLogin(),
    userData: {},
    cardUrl: '',
    quanUrl: '',
    pointUrl: '',
    noticeUrl: '',
    centerUrl: '',
    medalUrl: '',
    obj: {
      isShowAboutClearPoints: true,
      isShowStandardMedal: true,
    },
    userInfo: {
      Bonus: '--',
      CouponCount: '--',
      CardTitle: '--',
    },
    isFixedtabTitle: false,
    expireBalance: '',
    medalCount: '--',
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
        msgkey: 1100,
        template: null,
      },
    ],
    UnReadNoticeCount:0,
  },
  created (){
    getModulesByName({
      templateName: '跳转配置',
    }).then(res => {
      if(res.d.bizCode !== 1) {
        return
      }
      const item = res.d.data?.find(n => n.name === '首页')?.elementList?.find(n => n.name === '头部组件-积分指南')

      this.setData({
        selfintegralGuideUrl: item?.linkConfig.url,
      })
    })

    getFocusPhotos({
      Code: 'WHMECHeader',
    }).then(res => {
      if(res.d) {
        this.setData({
          swiperlist: res.d?.map(n => ({
            imgUrl: common.formatImgUrl(n.Photo),
            link: n.Url,
          })),
        })
      }

    })

  },
  /**
   * 组件的方法列表
   */
  methods: {
    _getExpireBalance () {
      const postData = {
        Mallid: getApp().globalData.mallId,
      }
      Promise.all([common.invokeAPI(`${getApp().globalData.domain}api/custom/XTD/AllExpiredBouns`, postData), common.invokeAPI(`${getApp().globalData.domain}api/user/Bonus/GetUserExpiredBonus`, postData)]).then(([res,res1]) => {
        if (res.d && res1?.d?.ExpiredBounsTips) {
          this.setData({
            expireBalance: res.d,
          })
        }
      })
    },
    setFixed (status) {
      this.setData({
        isFixedtabTitle: status,
      })
    },
    init () {
      const {domain, mallId} = getApp().globalData
      var url = `${domain}a/home/${mallId}` // + '/center'
      var cardUrl = `${domain}a/user/${mallId}/obc?redirectUrl=${encodeURIComponent(url)}`
      var quanUrl = `${domain}a/coupon/${mallId}`
      var pointUrl = `${domain}a/user/${mallId}/Point/List`
      var noticeUrl = `${domain}a/user/${mallId}/Notice/List`
      var centerUrl = `${domain}a/user/${mallId}/center`
      var vipUrl = `${domain}a/user/${mallId}/Right/Privilege`
      var medalUrl = `${domain}a/medal/${mallId}/MedalList`
      this.setData({
        cardUrl,
        quanUrl,
        pointUrl,
        noticeUrl,
        centerUrl,
        vipUrl,
        medalUrl,
      })
    },
    getNoticeCount (){
      let data = {
        mallId: getApp().globalData.mallId,
      }
      let that = this
      common.invokeAPI(`${getApp().globalData.domain}api/msg2/notifyMessage/getUnReadMessageCount`, data, {
        successCallback (res) {
          that.setData({
            UnReadNoticeCount: res.d.count,
          })
        },
        errorCallback (res) {
          console.log('getUnReadMessageCount----errorCallback',res)
        },
        tokenInvalid: function () {
          console.log('getUnReadMessageCount----tokenInvalid获取用户信息失败')
        },
      })
    },
    getUserInfo () {
      let data = {
        MallID: getApp().globalData.mallId,
      }
      let that = this
      common.invokeAPI(`${getApp().globalData.domain}api/custom/xtd/GetHeaderComponentUser`, data, {
        successCallback (res) {
          res.d.Avatar = common.formatImgUrl(res.d.Avatar, 164, 164, 1, 100, '_raw')
          that.setData({
            userInfo: res.d,
          })
        },
        errorCallback (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
        tokenInvalid: function () {
          console.log('GetHeaderComponentUser----tokenInvalid获取用户信息失败')
        },
      })
    },
    // 轮播滚动切换
    swiperChangeHandle (evt) {
      let { current: swipercurrent } = evt.detail
      this.setData({
        swipercurrent,
      })
    },
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getList () {
      let data = {
        MallID: getApp().globalData.mallId,
        ComponentCode: '新天地-小程序-首页-头部组件',
      }
      let that = this
      common.invokeAPI(`${getApp().globalData.domain}api/custom/xtd/GetXTDComponents`, data, {
        successCallback (res) {
          let data = JSON.parse(res.d.ComponentContent)
          if (data.isShowAboutClearPoints == false) {
            data.isShowAboutClearPoints = false
          } else {
            data.isShowAboutClearPoints = true
          }
          data.bannerList.map(item => {
            item.imgUrl = common.formatImgUrl(item.imgUrl)
          })
          that.setData({
            // swiperlist: data.bannerList,
          })
        },
        errorCallback (res) {
          // wx.showToast({
          //   icon: 'none',
          //   duration: 2000,
          //   title: res.e ? res.e : res.errMsg,
          // })
        },
      })
    },
    menuTap: function () {
      this.setData({
        popStatus: !this.data.popStatus,
        leftMenuState: this.data.popStatus ? 'left_menu' : 'left_menu on',
      })
    },
    // 展示选择商场
    showSelect (data) {
      this.triggerEvent('showSelect', data)
    },
    changeMall (e) {
      this.triggerEvent('changeMall', e)
    },
    showPop (data) {
      if (getApp().globalData.setMallStatus != 1) {
        getApp().globalData.setMallStatus = 1
        this.triggerEvent('showPop', data)
      }
    },
    getMallExtentionConfig: function () {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'XTD_littleApp_CityMallList',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: function (res) {
          let configValue = JSON.parse(res.d.ConfigValue)
          wx.getLocation({
            type: 'wgs84',
            success (res) {
              let latitude = res.latitude
              let longitude = res.longitude

              for (var i in configValue) {
                let midMallDistance = common.getDistance(
                  latitude,
                  longitude,
                  configValue[i].mall[0].Location.latitude,
                  configValue[i].mall[0].Location.longitude
                )
                let nearbyMid = configValue[i].mall[0].mallId
                let nearbyMall = configValue[i].mall[0].mallName
                for (var n in configValue[i].mall) {
                  let location = configValue[i].mall[n].Location
                  let distance = common.getDistance(latitude, longitude, location.latitude, location.longitude)
                  if (distance < midMallDistance) {
                    midMallDistance = distance
                    nearbyMid = configValue[i].mall[n].mallId
                    nearbyMall = configValue[i].mall[n].mallName
                  }
                  configValue[i].mall[n].distance = distance
                }
                configValue[i].distance = midMallDistance
                configValue[i].nearbyMid = nearbyMid
                configValue[i].nearbyMall = nearbyMall
                // configValue[i].mall.sort(function (a, b) { return a.distance - b.distance });
              }

              configValue.sort(function (a, b) {
                return a.distance - b.distance
              })

              let mallid = common.getCookie('selectMallId')
              if (common.isNullOrEmpty(mallid) && getApp().globalData.mallId != configValue[0].nearbyMid) {
                // getApp().setMallId(configValue[0].nearbyMid)
                // common.switchMall()
                // common.setCookie('selectMallId', configValue[0].nearbyMid)
                that.changeMall({
                  currentTarget: {
                    dataset: {
                      id: configValue[0].nearbyMid,
                      name: configValue[0].nearbyMall,
                    },
                  },
                })
                // console.log()
                // debugger
                // that.setData({
                //   mallList: configValue,
                // })
                return
              }
              console.log(`当前mallid == ${getApp().globalData.mallId}`)
              console.log(`最近的mallid == ${configValue[0].nearbyMid}`)
              console.log(`selectMallId == ${selectMallId}`)
              if (getApp().globalData.mallId != configValue[0].nearbyMid && selectMallId == 0) {
                // 弹出弹窗
                that.showPop({
                  nearbyMid: configValue[0].nearbyMid,
                  nearbyMall: configValue[0].nearbyMall,
                })
                that.setData({
                  mallList: configValue,
                  nearbyMid: configValue[0].nearbyMid,
                  nearbyMall: configValue[0].nearbyMall,
                })
              } else {
                that.setData({
                  mallList: configValue,
                })
                // that.onPullDownRefresh();
              }
            },
            fail (res) {
              // console.log("定位fail="+JSON.stringify(res))
              // selectMallId = getApp().globalData.mallId
              // let pageJson = that.data.pageJson
              // if (pageJson != null) {
              //   for (var item in pageJson) {
              //     if (pageJson[item] && pageJson[item].PageAsse == 5) {
              //       pageJson[item].mallList = configValue
              //     }
              //   }
              //   that.setData({
              //     pageJson: pageJson,
              //   })
              // }
              that.setData({
                mallList: configValue,
              })
              // that.onPullDownRefresh();
              // 展示新手指引
              // that.showGuide('fail')
              that.showSelect(configValue)
            },
            complete (res) {},
          })
        },
        errorCallback: function (res) {},
      })
    },
    transitionChange ({ detail }) {
      // this.data.dx = detail.dx
      // console.log(detail.dx)
    },
    // 获取勋章数量
    getWinCountByUserID: function () {
      let data = {
        mallId: getApp().globalData.mallId,
      }
      let that = this
      common.invokeAPI(`${getApp().globalData.domain}api/medal/medalClassify/getListByUserID`, data, {
        successCallback (res) {
          let currentCount = 0
          if (res.d !== null) {
            let data = res.d
            for (var i in data) {
              currentCount += data[i].userWinCount
            }
          }
          that.setData({
            medalCount: currentCount,
          })
        },
        errorCallback (res) {},
        tokenInvalid: function () {
          console.log('getWinCountByUserID----tokenInvalid获取用户信息失败')
        },
      })
    },
    getUserAndMallCard () {
      var _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetMallCardInfo`, postData, {
        successCallback: function (res) {
          _this.setData({
            mallCardInfo: res.d,
            userdef: `${getApp().globalData.mallId}-${res.d.UID}`,
          })
        },
        errorCallback: function (res) {
          console.log('GetMallCardInfo----获取用户信息失败')
        },
        tokenInvalid: function () {
          console.log('GetMallCardInfo----tokenInvalid获取用户信息失败')
        },
      })
    },
  },

  ready () {
    this.init()
    this.getList()
    this.getMallExtentionConfig()
    this.getWinCountByUserID()
    if (common.isLogin()) {
      this._getExpireBalance()
      this.getUserInfo()
      this.getUserAndMallCard()
      this.getNoticeCount()
    }
  },
})
