import { getElement, getRect } from '../../../extra/util'
import templateMaping from './templateMaping'
import { getUnReadMessageCount } from '../../../extra/apis/message'
import { getModulesByName } from '../../../extra/apis/common'
const common = require('../../../utils/common.js')
const homeUtil = require('/homePageData.js')
const privacyConfig = require('../../../utils/app/privacyAgreement.js')
const { getLocationPoint } = require('../../../utils/util/locationUtil.js')
const { requireScope } = require('../../../utils/app/permissionGuard.js')
const app = getApp()
const master = require('../../../utils/app/master.js')
const { getMallExtentionConfig } = require('../../../extra/apis/common')
Page(
  master.build({
    data: {
      ...(function () {
        const { statusBarHeight } = getApp().globalData
        return {
          navbarHeight: statusBarHeight + 44,
        }
      })(),

      ua_page: 'home',
      /* 页面加载完成？ */
      pageLoadedFinish: false,
      getElement: () => {},
      mallId: '',
      homeTextConfigs: {},
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      codeJson: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) /
          2}px`,
      },
      isShowPhone: false,
      nearby: {}, // 距离最近的一个商场对象
      isShowModal: false, // 距离弹窗
      popShow: false, // 弹窗广告的切换
      longImgPageIndex: 1, // 长图的pageIndex
      swiperIndex: 0, // 定制每周精选swiper
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 503,
          template: null,
        },
        {
          msgkey: 10006,
          template: null,
        },
        {
          msgkey: 10007,
          template: null,
        },
      ],
    },
    closecallback () {
      this.setData({
        isAddminiShow: false,
      })
    },
    addMini () {
      //小程序收藏指引
      let scene = this.data.scene
      let nowTime = Date.now()
      if (scene != 1001 && scene != 1089 && scene != 1103 && scene != 1104) {
        let addMiniTime = common.getCookie('_addMiniTime')
        if (common.isNullOrEmpty(addMiniTime)) {
          this.setData({
            isAddminiShow: true,
          })
          common.setCookie('_addMiniTime', nowTime)
        } else {
          let timeDiff = (nowTime - addMiniTime) / 1000 / 3600 / 24
          console.log(`timeDiff = ${timeDiff}`)
          //未收藏小程序7天提醒一次
          if (timeDiff > 7) {
            this.setData({
              isAddminiShow: true,
            })
            common.setCookie('_addMiniTime', nowTime)
          }
        }
      } else {
        common.setCookie('_addMiniTime', nowTime)
      }
    },
    initUrl: function () {
      var redirect = `${this.domain}a/user/${getApp().globalData.mallId}/center`
      var obcUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/obc?redirectUrl=${encodeURIComponent(redirect)}`
      var openCardUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/register?redirectUrl=${encodeURIComponent(redirect)}` // 注册即开卡
      var ccUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/changecard?_type=changecard&redirectUrl=${encodeURIComponent(redirect)}`
      var loginUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/login?redirectUrl=${encodeURIComponent(redirect)}`
      var pointListUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/Point/List`
      var userRightUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/Right/Privilege`
      var checkInUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/Checkin/Detail`
      var raidersUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/Right/Raiders`
      var notOpenCheckTipUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/Checkin/NotOpenCheckTip`
      let favourlistUrl = `${this.domain}a/home/${
        getApp().globalData.mallId
      }/Shop/FavouriteList` // 跳转链接
      let noticelistUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/Notice/List` // 跳转链接
      let userinfoUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/Info` // 跳转链接
      let signUrl = `${this.domain}a/hui/${
        getApp().globalData.mallId
      }/activity/SignUpRecord?` // 跳转链接
      let couponUrl = `${this.domain}a/coupon/${getApp().globalData.mallId}` // 跳转链接

      var urlJson = {
        obcUrl: obcUrl,
        openCardUrl: openCardUrl,
        ccUrl: ccUrl,
        loginUrl: loginUrl,
        pointListUrl: pointListUrl,
        userRightUrl: userRightUrl,
        checkInUrl: checkInUrl,
        raidersUrl: raidersUrl,
        notOpenCheckTipUrl: notOpenCheckTipUrl,
        favourlistUrl: favourlistUrl,
        noticelistUrl: noticelistUrl,
        userinfoUrl: userinfoUrl,
        signUrl: signUrl,
        couponUrl: couponUrl,
      }
      this.setData({
        urlJson: urlJson,
      })
    },
    gotoUserInfo: function () {
      let isLogin = this.data.isLogin
      let userinfoUrl = this.data.urlJson.userinfoUrl
      if (isLogin) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(userinfoUrl)
      }
    },
    _click () {
      console.log('点击')
      this.setData({
        isShowPhone: true,
      })
    },
    closePhone () {
      this.setData({
        isShowPhone: false,
      })
    },
    onReady: function () {},
    onShow: function () {
      const { mallId, domain } = getApp().globalData
      this.getHomeTextConfigs()
      /* mallId */
      this.setData({
        mallId,
        userCenterUrl: `${domain}a/user/${mallId}/center`,
      })

      this.data.pageJson.map((item, index) => {
        if (
          item &&
          (item.PageAsse === 19 ||
            item.Name === '荟聚集团-小程序-首页-MiniMall会员信息组件')
        ) {
          this.getUserAndMallCard()
        }
      })
      this.initUrl()
      this.getUnReadMessageCount()
    },
    // 播放视频
    showVideo (e) {
      var that = this
      this.data.pageJson.map((item, index) => {
        if (item && item.ID == e.currentTarget.dataset.id) {
          var obj = `pageJson[${index}].play`
          var play = !this.data.pageJson[index].play
          this.setData(
            {
              [obj]: play,
            },
            function () {
              if (play) {
                that.myVideo.play()
              }
            }
          )
        }
      })
    },
    onHide: function () {},
    onLoad: function () {
      this.getModulesByName()

      this.setData({
        getElement: (...args) => {
          return getElement(this, ...args)
        },
      })

      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.directMallGet()
      this.reloadHomePageData()
      this.getUserAndMallCardForcustom()
    },
    directMallGet: function () {
      // directMallID
      let id = common.getCookie('directMallID')
      if (!common.isNullOrEmpty(id)) {
        this.selectMallId = id
        common.removeCookie('directMallID')
      }
    },
    getLocation (res) {
      if (!res.arr) return
      var arr = res.arr
      var _that = this
      if (!getApp().globalData.setMallStatus) {
        getApp().globalData.setMallStatus = 0
      }
      var that = this
      console.log('-------')
      // 获取当前位置
      const locate = () => {
        if (getApp().globalData.notSwitchMallByLocation) return
        getLocationPoint({
          type: 'wgs84',
          success (res) {
            if (getApp().globalData.notSwitchMallByLocation) return
            let { latitude, longitude } = res
            let minDistance = 0
            let nearBy = {}
            arr.map(item => {
              if (!item.Location) {
                return item
              }
              let distance = common.getDistance(
                latitude,
                longitude,
                item.Location.Latitude,
                item.Location.Longitude
              )
              if (minDistance == 0 || minDistance - distance > 0) {
                minDistance = distance
                nearBy = item
              }
            })
            if (
              getApp().globalData.mallId != nearBy.MallId &&
              getApp().globalData.setMallStatus == 0
            ) {
              let mallid = common.getCookie('selectMallId')
              if (!common.isNullOrEmpty(mallid) && !_that.selectMallId) {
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
      }
      requireScope({
        scene: 'location',
        checkOnly: true,
        action: locate,
        deny: reason => {
          if (reason === 'firstAsk' && typeof privacyConfig.checkPrivacyAuthorized === 'function') {
            return privacyConfig
              .checkPrivacyAuthorized()
              .then(authorized => {
                if (authorized) locate()
              })
              .catch(error => {
                console.log('定位隐私预检失败', error)
              })
          }
        },
      })
    },
    // 重载页面的内容
    reloadHomePageData: function (reloadCallback) {
      this.longImgStatus = false
      wx.showLoading({
        title: '首页内容加载',
      })
      var _that = this
      // 创建video实例
      this.myVideo = wx.createVideoContext('myVideo')

      homeUtil.getHomePageData(
        templateMaping,
        function (res, d) {
          var globalSetting = d
          //小程序收藏指引
          if (globalSetting.IsCollect) {
            _that.addMini()
          }
          var mainStyle = `background-color: ${globalSetting.BgColor};`

          if (!common.isNullOrEmpty(globalSetting.BgPhoto)) {
            globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto)
            mainStyle += `background-image: url('${globalSetting.BgPhoto}');`
          }

          // for (var item in templateMaping) {
          //   if (templateMaping[item].key == 101) {
          //     _that.getUserAndMallCard();
          //     _that.getNoticeFavoriteAndCheckinCount();
          //   }
          // }

          // 获取数据(定制组件)
          let mdata = res.find(item => {
            return (
              item &&
              [
                '荟聚集团-小程序-首页荟聚服务模块',
                '荟聚集团-小程序-首页每周精选模块',
              ].includes(item.Name)
            )
          })

          if (mdata) {
            _that.getCustomHJData()
          }
          // 先初始化值再设置值
          _that.setData({
            pageJson: [],
            mainStyle: '',
            mainClass: '',
            menuBottom: '',
            bottomMenuHeight: '',
            fAdBottom: '',
          })
          // 加一些活动数据
          res.map((item, index) => {
            if (item) {
              if (item.PageAsse == 15) {
                // 活动
                _that.getActivityList()
              } else if (item.PageAsse == 16) {
                // 优惠
                _that.getPromotionList()
              } else if (item.PageAsse == 17) {
                // 积分
                _that.getGiftInfo()
              } else if (
                item.PageAsse == 19 ||
                item.Name === '荟聚集团-小程序-首页-MiniMall会员信息组件'
              ) {
                // 未登陆获取卡样
                if (!common.isLogin()) {
                  _that.getMallCardImage()
                } else {
                  _that.getUserAndMallCard()
                }
              } else if (item.PageAsse == 20) {
                _that.longImgData = item
                // 重置页面index
                _that.data.longImgPageIndex = 1
                _that.getLongImgData()
              }
            }
          })
          // 计算位置
          if (res[0]?.PageAsse === 5 && res[0].SideBar === 3) {
            // 获取场景值
            _that.getLocation(res[0])
          }
          // 更新数据
          _that.setData({
            pageJson: res,
            mainStyle: mainStyle,
            mainClass: 'wrap wrap_v2',
          })

          _that.setMenuBottom()

          wx.hideLoading()
          reloadCallback && reloadCallback()

          wx.nextTick(() => {
            setTimeout(function () {
              // 加载完了
              _that.setData(
                {
                  pageLoadedFinish: true,
                },
                500
              )
            })
          })
        },
        function () {
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image:
              'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        }
      )
    },
    gotoLogin (e) {
      let url = ''
      common.goAuthPage(url)
    },
    // 页面上拉触底
    onReachBottom () {
      var that = this
      this.data.pageJson.map(res => {
        if (res && res.PageAsse === 20) {
          if (!this.longImgStatus) {
            that.data.longImgPageIndex++
            that.getLongImgData()
          }
        }
      })
    },
    // 获取图片的宽高
    imgLoad (e) {
      var allLoad = true
      this.data.pageJson.map(res => {
        if (res && res.PageAsse === 20) {
          res.imgArr[e.currentTarget.dataset.index].width = e.detail.width
          res.imgArr[e.currentTarget.dataset.index].height = e.detail.height
          // 判断是否全部加载完毕
          res.imgArr.map(item => {
            if (!item.height) {
              allLoad = false
            }
          })
        }
      })
      // 校验是否加载完毕
      if (allLoad) {
        this.setLongImgArr()
      }
    },
    // 设置数组的位置
    setLongImgArr () {
      var that = this
      var sourceArr = []
      var leftArr = []
      var rightArr = []
      this.data.pageJson.map(res => {
        if (res && res.PageAsse == 20) {
          sourceArr = res.imgArr
        }
      })
      // 处理数据
      sourceArr.map((item, index) => {
        var leftHeight = that.getHeight(leftArr) // 获取左边的高度
        var rightHeight = that.getHeight(rightArr) // 获取右边的高度
        if (leftHeight > rightHeight) {
          rightArr.push(item)
        } else {
          leftArr.push(item)
        }
      })
      var arr = this.data.pageJson.map(res => {
        if (res && res.PageAsse == 20) {
          res.leftArr = leftArr
          res.rightArr = rightArr
        }
        return res
      })
      this.setData({
        pageJson: arr,
      })
    },
    getHeight (arr) {
      if (arr.length == 0) return 0
      // 计算各个位置的高度
      var total = 0
      arr.map((item, index) => {
        var imgHeight = (item.height / item.width) * 331
        var titleHeight = item.t ? 28 + 12 : 0
        var subtitleHeight = item.s ? 24 + 16 : 0
        var authorHeight = item.a ? 67 : 0
        var zanHeight =
          (item.rc == 0 || item.lc == 0 || item.rc || item.lc) &&
          !item.iol &&
          !item.isndb
            ? 62
            : 0
        // console.log(index, imgHeight, titleHeight, subtitleHeight, authorHeight, zanHeight)
        // var totalImg = imgHeight + titleHeight + subtitleHeight + authorHeight + zanHeight;
        total +=
          imgHeight + titleHeight + subtitleHeight + authorHeight + zanHeight
      })
      return total
    },
    getLongImgData () {
      var that = this
      let postData = {
        mallid: getApp().globalData.mallId,
        pi: that.data.longImgPageIndex,
        ps: 10,
        cid: that.longImgData.CategoryID,
        scid: that.longImgData.SubCategoryID,
      }
      // var index = that.data.longImgPageIndex
      var arr = that.data.pageJson.map(res => {
        if (res && res.PageAsse == 20) {
          res.loading = true
        }
        return res
      })
      that.setData({
        pageJson: arr,
      })
      common.invokeAPI(
        `${this.domain}api/content/article/GetList?_type=3`,
        postData,
        {
          successCallback (res) {
            // that.data.longImgPageIndex = index
            if (res.d.l.length == 0 || res.d.l.length < 10) {
              // 没有数据了或者没有下一页了
              if (res.d.l.length == 0) {
                that.longImgStatus = true // true代表已经不需要触底加载了
                return
              } else {
                that.longImgStatus = true // true代表已经不需要触底加载了
              }
              var arr2 = that.data.pageJson.map(res => {
                if (res && res.PageAsse == 20) {
                  res.loading = false
                }
                return res
              })
              that.setData({
                pageJson: arr2,
              })
            }
            var arr = res.d.l
            var pageJson = that.data.pageJson
            arr.map(item => {
              item.p = `http://i1.mallcoo.cn/${item.p
                .replace(/\//g, '')
                .replace(/sp_mall/g, 'sp_mall/')}`
              if (item.iol) {
                item.url = item.olu
              } else {
                item.url = `${that.domain}a/content/${
                  getApp().globalData.mallId
                }/article/detail?id=${item.ID}&t=${item.t}`
              }
            })
            pageJson = pageJson.map(res => {
              if (res && res.PageAsse == 20) {
                if (that.data.longImgPageIndex != 1) {
                  res.imgArr = res.imgArr.concat(arr)
                } else {
                  res.imgArr = arr
                }
                res.loading = false
              }
              return res
            })
            that.setData({
              pageJson: pageJson,
            })
          },
          errorCallback (res) {},
        }
      )
    },
    // 关闭打开二维码弹窗
    changeCodeStatus () {
      var that = this
      var obj = {}
      this.data.pageJson.map((item, index) => {
        if (
          item &&
          (item.PageAsse === 19 ||
            item.Name === '荟聚集团-小程序-首页-MiniMall会员信息组件')
        ) {
          obj = `pageJson[${index}].userInfo.codeHide`
          that.setData({
            [obj]: !that.data.pageJson[index].userInfo.codeHide,
          })
        }
      })
    },
    // 获取会员的一些登录信息
    getUserAndMallCard: function () {
      if (!common.isLogin()) {
        return
      }
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
      }
      let postDataQuan = {
        MallId: getApp().globalData.mallId,
        SearchType: 1,
      }
      common.invokeAPI(
        `${this.domain}api/user/Coupon/GetMyCouponCount`,
        postDataQuan,
        {
          successCallback (res) {
            let pageJson = that.data.pageJson
            var quanNum = res.d
            var obj = {}
            var loginStatus = ''
            pageJson.map((item, index) => {
              if (
                item &&
                (item.PageAsse === 19 ||
                  item.Name === '荟聚集团-小程序-首页-MiniMall会员信息组件')
              ) {
                obj = `pageJson[${index}].quanNum`
                loginStatus = `pageJson[${index}].isLogin`
              }
            })
            that.setData({
              [obj]: quanNum,
              [loginStatus]: true,
            })
          },
        }
      )
      common.invokeAPI(
        `${this.domain}api/user/user/GetUserAndMallCard`,
        postData,
        {
          successCallback: function (res) {
            if (res.d) {
              let obj = {}
              let userInfo = {}
              let pageJson = that.data.pageJson
              var loginStatus = {}
              if (!common.isNullOrEmpty(userInfo.QrCode)) {
                var qrCodeUrl = `${that.domain}a/home/${
                  getApp().globalData.mallId
                }/service/CreateQrCode?code=${userInfo.QrCode}&w=440&h=440`
                var barCodeUrl = `${that.domain}a/home/${
                  getApp().globalData.mallId
                }/service/CreateBarCode?code=${userInfo.BarCode}&w=710&h=140`
              }
              userInfo.qrCodeUrl = qrCodeUrl
              userInfo.barCodeUrl = barCodeUrl
              userInfo.codeHide = false
              pageJson.map((item, index) => {
                if (
                  item &&
                  (item.PageAsse === 19 ||
                    item.Name === '荟聚集团-小程序-首页-MiniMall会员信息组件')
                ) {
                  userInfo = res.d
                  if (userInfo.Avatar && userInfo.Avatar.indexOf('http') < 0) {
                    userInfo.Avatar = `https://i1.mallcoo.cn/${userInfo.Avatar.replace(
                      /\//g,
                      ''
                    ).replace(/sp_mall/g, 'sp_mall/')}`
                  }
                  userInfo.CardPhoto = common.formatImgUrl(
                    userInfo.CardPhoto,
                    198,
                    118,
                    3,
                    80
                  )
                  obj = `pageJson[${index}].userInfo`
                  loginStatus = `pageJson[${index}].isLogin`
                  that.setData({
                    [obj]: userInfo,
                    [loginStatus]: true,
                  })
                }
              })
              that.setData({
                userInfo,
              })
            }
          },
          errorCallback: function (res) {},
        }
      )
    },
    // 获取积分换礼数据
    getGiftInfo: function () {
      let that = this
      let postData = {
        mid: getApp().globalData.mallId,
        pi: 1,
        ps: 4,
        cid: 0,
        bs: '',
      }

      common.invokeAPI(
        `${this.domain}api/gift/giftmanager/GetGiftInfoList`,
        postData,
        {
          successCallback: function (res) {
            let result = res.d
            let giftList = []
            for (let i = 0; i < result.length; i++) {
              let imgUrl = common.formatImgUrl(result[i].p, 375, 375, 1)
              if (result[i].iht) {
                imgUrl = common.formatImgUrl(result[i].tn, 375, 375, 1)
              }
              let price = result[i].b
              let priceRmb = ''
              if (result[i].PayType == 1) {
                priceRmb = result[i].PayMoney
              }
              var IsBegin = false
              var NowDate = new Date()
              var OnlineData = Date.parse(
                result[i].OnlineTime.replace(/\-/g, '/')
              )
              var ExchangeStartData = common.isNullOrEmpty(
                result[i].ExchangeStartTime
              )
                ? result[i].ExchangeStartTime
                : Date.parse(result[i].ExchangeStartTime.replace(/\-/g, '/'))
              if (OnlineData > NowDate || ExchangeStartData > NowDate) {
                IsBegin = true
              }
              giftList.push({
                img: imgUrl,
                title: result[i].n,
                price: price,
                stock: result[i].sc,
                href: `${that.domain}a/gift/${
                  getApp().globalData.mallId
                }/detail?gid=${result[i].id}`,
                IsBegin: IsBegin,
                priceRmb: priceRmb,
              })
            }
            let pageJson = that.data.pageJson
            for (var i in pageJson) {
              if (pageJson[i] && pageJson[i].PageAsse === 17) {
                pageJson[i].giftList = giftList
                pageJson[i].giftUrl = `${that.domain}a/gift/${
                  getApp().globalData.mallId
                }`
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          },
          errorCallback: function (res) {
            wx.showToast({
              title: typeof res.e === 'undefined' ? '访问异常,请重试' : res.e,
              icon: 'none',
              duration: 2000,
            })
          },
        }
      )
    },
    // 获取优惠数据
    getPromotionList: function () {
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        Type: 2,
        pageIndex: 1,
        pageSize: 3,
        dataType: 0,
        orderField: 6,
        shopID: null,
        CategoryID: -1,
        timeType: 0,
        isNeedSign: null,
      }

      common.invokeAPI(
        `${getApp().globalData.ApiRootUrl_Hui}Promotion/GetList?_type=3`,
        postData,
        {
          successCallback: function (res) {
            let result = res.d
            var proList = result.PromotionModelList
              ? result.PromotionModelList
              : []
            if (proList && proList.length > 0) {
              for (var i in proList) {
                proList[i].href = `${that.domain}a/hui/${
                  getApp().globalData.mallId
                }/promotion/detail?id=${proList[i].ID}`
                if (common.isNullOrEmpty(proList[i].Photo)) {
                  proList[i].Photo =
                    'https://res.mallcoo.net/custom_mini/10763/images/coupon-default.png'
                } else {
                  // common.formatImgUrl(item.Photo, 176, 175, 1, 80);
                  proList[i].Photo = common.formatImgUrl(
                    proList[i].Photo,
                    180,
                    180,
                    1,
                    100,
                    '_raw'
                  )
                }
                proList[i].captiontime = `${common.dateFormat(
                  proList[i].StartTime,
                  'yyyy.MM.dd'
                )}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
              }
            }
            let pageJson = that.data.pageJson
            for (var i in pageJson) {
              if (pageJson[i] && pageJson[i].PageAsse === 16) {
                pageJson[i].promotionList = proList
                // pageJson[i].promotionUrl = that.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/list?t=2'
                console.log(pageJson[i])
              }
            }
            that.setData({
              pageJson: pageJson,
            })
          },
          errorCallback: function (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        }
      )
    },
    // 获取活动数据
    getActivityList: function () {
      let that = this
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID = -1
      postData.pageIndex = 1
      postData.pageSize = 2
      postData.orderField = 6
      postData.timeType = 0
      postData.isNeedSign = null
      postData.dataType = 0
      common.invokeAPI(`${getApp().globalData.ApiRootUrl_Hui}Promotion/GetList`, postData, {
        successCallback: function (res) {
          let result = res.d
          var proList = result.PromotionModelList
            ? result.PromotionModelList
            : []
          if (proList && proList.length > 0) {
            for (var i in proList) {
              let version = proList[i].Version
              if (version == 2) {
                proList[i].href = `${that.domain}a/hui/${
                  getApp().globalData.mallId
                }/activity/detailV2?id=${proList[i].ID}`
              } else {
                proList[i].href = `${that.domain}a/hui/${
                  getApp().globalData.mallId
                }/activity/detail?id=${proList[i].ID}`
              }
              proList[i].Photo = common.formatImgUrl(
                proList[i].Photo,
                670,
                280,
                1,
                100,
                '_raw'
              )
              // var dateArray = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd').split('.')
              // var date = new Date(dateArray[0], parseInt(dateArray[1] - 1), dateArray[2])
              // var week = ' 周' + '日一二三四五六'.charAt(date.getDay())
              proList[i].captiontime = `${common.dateFormat(
                proList[i].StartTime,
                'yyyy.MM.dd'
              )}-${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
              // proList[i].dataStr = common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd') + week + ' ' + common.dateFormat(proList[i].StartTime, 'HH:mm')
              // let status = proList[i].Status
              // if (status == 1) {
              //   proList[i].flag = '进行中'
              // } else if (status == 2) {
              //   proList[i].flag = '即将开始'
              // } else if (status == 3) {
              //   proList[i].flag = '已经结束'
              // }

              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] =
                      'http://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  }
                }
              }
            }
          }
          let pageJson = that.data.pageJson
          for (var i in pageJson) {
            if (pageJson[i] && pageJson[i].PageAsse == 15) {
              pageJson[i].activityList = proList
              pageJson[i].activityUrl = `${that.domain}a/hui/${
                getApp().globalData.mallId
              }/promotion/index`
              console.log(pageJson[i])
            }
          }
          that.setData({
            pageJson: pageJson,
          })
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
    //切换商场
    changeMall (e) {
      getApp().globalData.setMallStatus = 1
      let mid = e.currentTarget.dataset.id
      getApp().setMallId(mid)
      common.setCookie('selectMallId', mid)
      common.switchMall(() => {
        this.onPullDownRefresh(true)
        privacyConfig.execute_switch(this) // 手动执行隐私协议判断
        // 在页面刷新完成后重新加载mc-floatnavi-global组件
        wx.nextTick(() => {
          const floatNaviComponent = this.selectComponent(
            '#mc-floatnavi-global'
          )
          if (floatNaviComponent) {
            floatNaviComponent.fetchConfig()
          }
        })
      })
    },
    // 切换商场确认
    confirmCallBack: function () {
      this.setData({
        isShowModal: false,
      })
      let mid = this.data.nearby.nearbyLocation.MallId
      // var selectMallId = mid
      getApp().setMallId(mid)
      // this.setData({
      //   popShow: true,
      // })
      common.setCookie('selectMallId', mid)
      this.onPullDownRefresh(true)
    },
    // 切换商场取消
    cancelCallBack: function () {
      this.setData({
        isShowModal: false,
      })
      // selectMallId = getApp().globalData.mallId
      // this.onPullDownRefresh();
    },
    // 积分点击跳转
    toPointList () {
      var pointListUrl = `${this.domain}a/user/${
        getApp().globalData.mallId
      }/Point/List`
      common.goRoutePage(pointListUrl)
    },
    menuTap: function () {
      var json = this.data.pageJson
      var mainClass = 'wrap wrap_v2'
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 5) {
          if (json[item].leftMenuState == 'left_menu') {
            json[item].leftMenuState = 'left_menu .on'
            if (json[item].SideBar != 3) {
              mainClass = 'wrap wrap_v2 on'
            } else {
            }
            json[item].maskState = 'mask on'
          } else {
            json[item].leftMenuState = 'left_menu'
            mainClass = 'wrap wrap_v2'
            json[item].maskState = 'mask'
          }
        }
      }
      this.setData({
        pageJson: json,
        mainClass: mainClass,
      })
    },
    openSiderBar: function () {
      var json = this.data.pageJson
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 5) {
          json[item].SideBarOpen = true
        }
      }
      this.setData({
        pageJson: json,
      })
    },
    closeSiderBar: function () {
      var json = this.data.pageJson
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 5) {
          json[item].SideBarOpen = false
        }
      }
      this.setData({
        pageJson: json,
      })
    },
    mcwxSwiperChage: function (e) {
      var json = this.data.pageJson
      for (var item in json) {
        if (json[item] && json[item].PageAsse == 1) {
          json[item].curMcwxSwiperIdx = e.detail.current
        }
      }
      this.setData({
        pageJson: json,
      })
    },
    onPullDownRefresh: function (check) {
      var that = this
      // 需要对下拉高度进行判断
      this.reloadHomePageData(function () {
        wx.stopPullDownRefresh({
          complete: function (res) {
            // 下拉刷新Ad
            if (check) {
              that.selectComponent('#mcPopAd').setSetting()
              that.selectComponent('#mcPopAd').maskADClose()
            }
            that.selectComponent('#mcPopAd').check(check)
            // 切换商场弹窗广告的处理
            that.selectComponent('#mcFloatAd').check()
          },
        })
      })
    },
    gotoPortal () {
      const url = `${getApp().globalData.domain}a/custom/${
        getApp().globalData.mallId
      }/whhj/portal?URL_TOKEN=P8lYDw7CKiUI-K5envUsmw`

      common.goRoutePage(url)
    },
    // 获取用户信息
    getUserAndMallCardForcustom: function () {
      var that = this
      var login = common.isLogin()
      if (!login) {
        return
      }

      let postData = {
        MallID: app.globalData.mallId,
      }
      common.invokeAPI(
        `${app.globalData.domain}api/custom/Common/GetUserAndMallCard`,
        postData,
        {
          successCallback (res) {
            if (res.d) {
              that.setData({
                userInfo: {
                  ...res.d,
                  Avatar: common.formatImgUrl(res.d.Avatar),
                },
              })
            }
          },
          errorCallback (err) {},
        }
      )
    },
    // 获取荟聚定制数据
    getCustomHJData () {
      common.invokeAPI(
        `${app.globalData.domain}api/custom/HJ/GetComponentsConfig`,
        {
          mallid: app.globalData.mallId,
        },
        {
          successCallback: res => {
            const data = res.d
            let pageJson = this.data.pageJson
            if (data && pageJson) {
              pageJson.forEach(item => {
                if (item && item.Name == '荟聚集团-小程序-首页荟聚服务模块') {
                  this.getUnReadMessageCount()
                  data.HJServiceList.forEach(subItem => {
                    subItem.ImageUrl = common.formatImgUrl(
                      subItem.ImageUrl,
                      208,
                      128,
                      3,
                      80
                    )
                    subItem.isService = subItem.JumpUrl?.includes('#service')
                  })
                  item.HJServiceList = data.HJServiceList
                } else if (
                  item &&
                  item.Name == '荟聚集团-小程序-首页每周精选模块'
                ) {
                  data.WeekGoodChoiceList?.forEach(subItem => {
                    subItem.ImageUrl = common.formatImgUrl(
                      subItem.ImageUrl,
                      324,
                      246,
                      3,
                      80
                    )
                  })
                  item.WeekGoodChoiceList = data.WeekGoodChoiceList
                }
              })

              this.setData({
                pageJson: pageJson,
              })
            }
          },
          errorCallback (err) {},
        }
      )
    },
    // 定制每周精选swiper滑动
    swiperChange (e) {
      const { current, source } = e.detail
      if (source === 'autoplay' || source === 'touch') {
        this.setData({
          swiperIndex: current,
        })
      }
    },
    // 未登陆获取卡样
    getMallCardImage: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(
        `${getApp().globalData.domain}api/custom/Common/GetMemberCardConfig`,
        postData,
        {
          successCallback: function (res) {
            if (res != null && res.d != null) {
              var result = res.d
              if (result.length > 0) {
                let cardImage = common.formatImgUrl(
                  result[0].Photo,
                  180,
                  106,
                  1,
                  80,
                  '_raw'
                )
                let pageJson = self.data.pageJson
                pageJson.forEach(item => {
                  if (
                    item &&
                    (item.PageAsse === 19 ||
                      item.Name === '荟聚集团-小程序-首页-MiniMall会员信息组件')
                  ) {
                    item.cardImage = cardImage
                  }
                })
                self.setData({
                  pageJson: pageJson,
                })
              }
            }
          },
        }
      )
    },
    // 去登陆注册
    gotoLogin: function () {
      common.goAuthPage()
    },
    // 用户头像
    getAvatar: function (avatar, w, h) {
      if (!common.isNullOrEmpty(avatar)) {
        if (avatar.indexOf('http://') == 0) {
          return avatar.replace('http:', 'https:')
        } else {
          return common.formatImgUrl(avatar, w, h)
        }
      } else {
        return common.formatImgUrl(
          'mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png'
        )
      }
    },
    // 如果有浮动广告且广告在底部，设置页面距离底部高度
    addfAdBottom: function (e) {
      this.setData({
        fAdBottom: `padding-bottom:${e.detail.h}rpx;`,
      })
    },

    // 底部有menu时，设置页面距底部的距离
    setMenuBottom: function () {
      wx.createSelectorQuery()
        .select('.fixed_b_menu')
        .boundingClientRect(rect => {
          if (rect != null) {
            this.setData({
              menuBottom: `padding-bottom:${rect.height}px;`,
              bottomMenuHeight: rect.height,
            })
          }
        })
        .exec()
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(
          `${this.domain}a/home/${getApp().globalData.mallId}`
        ),
      }
    },

    // scan
    goScan () {
      common.scanQRCode(function (res) {
        common.checkIntegral(res.result, common)
      })
    },
    getHomeTextConfigs () {
      getMallExtentionConfig({
        ConfigKey: 'HJ_HOME_TEXT_CONFIGS',
      })
        .then(res => {
          if (res.d) {
            this.setData({
              homeTextConfigs: JSON.parse(res.d.ConfigValue || '{}'),
            })
          }
        })
        .catch(console.log)
    },
    gotoPage (e) {
      const url = e.currentTarget.dataset.url
      if (url) {
        if (/#customHomeYjGoods$/.test(url || '')) {
          // 跳转到 customHomeYjGoods 组件
          getRect(this, '#customHomeYjGoods').then(res => {
            wx.pageScrollTo({
              scrollTop: res[0].top - 100,
              duration: 500, // 滚动动画的时长
            })
          })

          return
        }
        if (/#scanHandler$/.test(url || '')) {
          common.scanQRCode(function (res) {
            console.log(res.result)
            common.checkIntegral(res.result, common)
          })
          return
        }

        const type = e.currentTarget.dataset.routeType
        const pages = getCurrentPages()
        const currentPage = pages[pages.length - 1]
        if (currentPage.pageUrl !== url) {
          common.goRoutePage(url, type || 'navigateTo', false, true)
        }
      }
    },
    getUnReadMessageCount () {
      if (!common.isLogin()) {
        return
      }
      getUnReadMessageCount().then(res => {
        if (res.d) {
          this.setData({
            UnReadNoticeCount: res.d.count,
          })
        }
      })
    },
    getModulesByName () {
      getModulesByName({
        templateName: '荟聚-首页配置',
      })
        .then(res => {
          if (!res?.bizCode) {
            return
          }
          function getConfigt (list, name) {
            const item = list.find(n => n.name === name)
            const {
              linkConfig: { url },
              property: {
                icon: { value: iconValue },
                isShow: { value: isShowValue },
              },
            } = item?.elementList?.[0] || {
              linkConfig: {},
              property: { icon: { value: '' }, isShow: { value: '' } },
            }
            return {
              url,
              icon: iconValue,
              isShow: +isShowValue,
            }
          }
          this.setData({
            iconConfig1: getConfigt(res.data, '消息按钮-荟聚服务'),
            iconConfig2: getConfigt(res.data, '消息按钮-右侧'),
            iconConfig3: getConfigt(res.data, '客服'),
          })
        })
        .catch(console.log)
    },
  })
)
