import { getUserBindCards } from '../../../extra/apis/card/index'
import { getMalls } from '../../../extra/extraUtils/extraUtils'
import { getParkConfig, changeYzcMall } from '../../../extra/extraUtils/extraUtils'
const common = require('../../../utils/common.js')
const privacyConfig = require('../../../utils/app/privacyAgreement.js')
const { getLocationPoint } = require('../../../utils/util/locationUtil.js')
const { requireScope } = require('../../../utils/app/permissionGuard.js')
const app = getApp()
const master = require('../../../utils/app/master.js')
var selectMallId = 0
Page(
  master.build({
    autologinCallback: function() {
      this.setData({
        isLogin: common.isLogin(),
      })
      this.initCardInfo()
    },
    data: {
      tipsPullDownRefresh: false,
      plateColorList: [
        {
          colorValue: '#1890FF',
          colorText: '蓝牌',
          value: 1,
        },

        {
          colorValue: '#FAC914',
          colorText: '黄牌',
          value: 2,
        },
        {
          colorValue: '#52C41A',
          colorText: '绿牌',
          value: 3,
        },
      ],
      menuList: [
        {
          name: '首页',
          icon: 'home-hl',
          active: true,
        },
        {
          name: '我的',
          icon: 'user',
          url: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`,
          type: 'redirectTo',
        },
      ],
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      isLogin: false,
      bindCards: [],
      parkConfig: null,
      isFirstIn: true,
    },
    onReady: function() {},
    onShow: async function() {
      if (this.data.isFirstIn) {
        this.setData({
          isFirstIn: false,
        })
        return
      }
      this.setData({
        isLogin: common.isLogin(),
      })
      this.initCardInfo()
    },
    async initCardInfo() {
      const parkConfig = await getParkConfig(true)
      this.setData({
        parkConfig: parkConfig,
      })
      if (this.data.isLogin) {
        this.getUserBindCards()
      }
    },
    async onPullDownRefresh() {
      if (this.data.isLogin) {
        await this.getUserBindCards()
      }
      wx.stopPullDownRefresh()
    },
    onUnload: function() {
      this.setData({
        isFirstIn: true,
      })
    },
    onLoad: function(options) {
      console.log('重新onLoad-------------------------------------', options)
      this.pageUrl = getApp().globalData.homePageUrl
      console.log(getApp().globalData, 'global')
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.directMallGet()
      this.getShops()
      // let c_mid = common.getCookie('c_selectMallId')
      // if (!common.isNullOrEmpty(c_mid)) {//不为空，
      //   this.selectMallId = c_mid
      // }

      let cancelSelectMallId = common.getCookie('cancelSelectMallId')
      if (!common.isNullOrEmpty(cancelSelectMallId)) {
        //不为空，
        this.selectMallId = cancelSelectMallId
      }
      // this.initCardInfo()
    },
    directMallGet: function() {
      //directMallID
      let id = common.getCookie('directMallID')
      if (!common.isNullOrEmpty(id)) {
        this.selectMallId = id
        common.removeCookie('directMallID')
      }
    },
    getLocation(res) {
      if (!res.arr) return
      var arr = res.arr
      var _that = this
      if (!getApp().globalData.setMallStatus) {
        getApp().globalData.setMallStatus = 0
      }
      //获取当前位置
      const locate = () => {
        if (getApp().globalData.notSwitchMallByLocation) return
        getLocationPoint({
          type: 'wgs84',
          success(res) {
            if (getApp().globalData.notSwitchMallByLocation) return
            let { latitude, longitude } = res
            let minDistance = 0
            let nearBy = {}
            arr.map(item => {
              let distance = common.getDistance(latitude, longitude, item.Location.Latitude, item.Location.Longitude)
              if (minDistance == 0 || minDistance - distance > 0) {
                minDistance = distance
                nearBy = item
              }
            })
            console.log(nearBy, '距离最近的商场')
            if (getApp().globalData.mallId != nearBy.MallId && getApp().globalData.setMallStatus == 0) {
              let mallid = common.getCookie('selectMallId')
              if (!common.isNullOrEmpty(mallid) && !_that.selectMallId && nearBy.MallId && nearBy.MallId > 0) {
                //不一致且非首次进入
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
                  changeYzcMall(nearBy.MallId)
                  // getApp().setMallId(nearBy.MallId)
                  // common.switchMall()
                  // common.setCookie('selectMallId', nearBy.MallId)
                  // // 首次进入mallid为空，刷新parkconfig
                  // _that.initCardInfo()
                }
              }
              getApp().globalData.setMallStatus = 1 //弹窗的状态
            }
          },
          fail(err) {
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
    async getShops() {
      const mallShops = await getMalls()
      this.setData({
        mallShops,
      })
      common.setCookie('wyyzcGroupMalls', JSON.stringify(mallShops))
      this.locationHandle(mallShops)
    },
    //切换商场取消
    cancelCallBack: function() {
      this.setData({
        isShowModal: false,
      })
      // selectMallId = getApp().globalData.mallId
      //this.onPullDownRefresh();
    },
    locationHandle(res) {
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
      console.log(malldata, '商场列表')
      this.getLocation(malldata)
    },
    gotoLogin() {
      let url = ''
      common.goAuthPage(url)
    },
    onShareAppMessage: function() {
      return {
        path: common.getShareUrl(this.domain + 'a/home/' + getApp().globalData.mallId),
      }
    },
    //切换商场确认
    confirmCallBack: function() {
      this.setData({
        isShowModal: false,
      })
      this.selectComponent('#mcAddress').setMallName(this.data.nearby.nearbyLocation.MallName)
      let mid = this.data.nearby.nearbyLocation.MallId
      changeYzcMall(mid)
    },
    async getUserBindCards() {
      try {
        let res = await getUserBindCards()
        const plateColorList = this.data.plateColorList
        if (Array.isArray(res)) {
          res.forEach(car => {
            car.effectiveDate = car.effectiveDate ? car.effectiveDate.split('T')[0].split(' ')[0] : ''
            car.invalidDate = car.invalidDate ? car.invalidDate.split('T')[0].split(' ')[0] : ''
            if (this.data.parkConfig.beforeRenewalDay && car.invalidDate) {
              car.showRenewal = +new Date(car.invalidDate) - +new Date() <= 86400000 * this.data.parkConfig.beforeRenewalDay
            }
            car.plateColor = plateColorList.find(n => n.value === car.plateColor) || plateColorList[0]
          })
        } else {
          res = []
        }
        this.setData({
          bindCards: res,
        })
        return null
      } catch (e) {
        this.setData({
          tipsPullDownRefresh: true,
        })
        return e
      }
    },
    gotoRuleRoute() {
      var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/wyyzc/monthlyRule'
      common.goRoutePage(url)
    },
    gotoBindRoute() {
      if (this.data.bindCards.length === this.data.parkConfig.maxBindCarOwner || !this.data.isLogin) return
      var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/wyyzc/bindLPStep1'
      common.goRoutePage(url)
    },
    applicationMonthly(e) {
      const bindCardId = e.currentTarget.dataset.id
      const hasParkInfo = e.currentTarget.dataset.hasparkinfo
      const { item } = e.currentTarget.dataset
      const { domain, mallId } = getApp().globalData
      var url = `${domain}a/custom/${mallId}/wyyzc/applicationMonthly?bindCardId=${bindCardId}&type=created&applyType=1&hasParkInfo=${hasParkInfo ||
        false}&isRenewalAfterExpiration=${item.hasParkInfo && !item.effectiveDate ? 1 : 0}`
      common.goRoutePage(url)
    },
    renewal(e) {
      const { id, applyid, invaliddate, hasparkinfo } = e.currentTarget.dataset
      var url =
        getApp().globalData.domain +
        'a/custom/' +
        getApp().globalData.mallId +
        `/wyyzc/applicationMonthly?bindCardId=${id}&type=created&applyType=0&invalidDate=${invaliddate || ''}&applyId=${applyid ||
          ''}&hasParkInfo=${hasparkinfo || false}`
      common.goRoutePage(url)
    },
    applicationRecords(e) {
      const cardNo = e.currentTarget.dataset.cardno
      var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/applicationRecords?cardNo=${cardNo}`
      common.goRoutePage(url)
    },
    goApplicationDetail(e) {
      const applyId = e.currentTarget.dataset.id
      var url = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + `/wyyzc/applicationDetail?applyId=${applyId}`
      common.goRoutePage(url)
    },
  }),
)
