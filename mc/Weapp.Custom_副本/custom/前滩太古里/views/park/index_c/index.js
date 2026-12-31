var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')
const app = getApp()
const basicData = require('../../../utils/app/basicData.js')
const auth = require('../../../utils/auth/auth.js')
const getLightUser = require('../../../utils/userInfo/lightUser.js')
const weixinPointAuth = require('../BindCar_c/weixinPointAuth')
import { getMallExtentionConfig } from '../../../extra/apis/common'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: (app.globalData.statusBarHeight + 44),
      showNoLoginModal: false,
      isPeaceMode: false,
      bindListNoPwdPay: [],
      noPwdPayIconList: [
        {
          photo: 'https://i1.mallcoo.cn/sp_mall/7547w878-4dc2-4c6e-a7bf-c1eabe68a1a1.png',
          desc: '无感支付\n优惠更多',
        },
        {
          photo: 'https://i1.mallcoo.cn/sp_mall/704ew3f2-4152-40af-963d-a74bca51e1c7.png',
          desc: '出场免缴费\n极速离场',
        },
      ],
      navIndex: 1,
      IsSupportNoPwdPay: false,
      pid: 0, // 车场id
      headTitle: '',
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      IsShowKeybord: 0, // 0都不显示，1显示绑定车辆，2显示输入车牌
      dfPlateNo: '',
      plateList: [],
      // 埋点信息
      _st_data: {
        _cp: 'home/index',
        _tit: '车场首页',
      },
      IsShowKeybordD: false,
      CarLocationUrl: '',
      isshowbottom: true,
      // 按钮埋点信息
      _btn_sadata_payFee: {
        _btnEvent: 'check_parking',
        plate_no: '',
        event_type: 'click',
      },
      _btn_sadata_wx_JXJF: {
        _btnEvent: 'continue_pay',
        plate_no: '',
        event_type: 'click',
      },
      _btn_sadata_wx_LJKQ: {
        _btnEvent: 'experience_nontouch_now',
        event_type: 'click',
      },
      shareData: {
        ShareTitle: '停车缴费首页',
      },
      isShowWaitPayOrder: false,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: async function () {
      if (!this.options.parkType) {
        this.options.parkType = 0
      }
      this.setData({
        isPeaceMode: this.options.mode === 'peace',
      })
      this.loginModalConfig()
      this.getDataByTemplate()
    },
    getDataByTemplate () {
      getDataByTemplate('parkConfig', 'config', ['homeTips']).then(res => {
        const item = res.list?.[0] || {}
        this.setData({
          homeTips: item.homeTips,
        })
      })
    },
    loginModalConfig () {
      getMallExtentionConfig({
        ConfigKey: 'QTTGL_PARK_LOGIN_MODAL',
      }).then(res => {
        if (res.d) {
          this.setData({
            isShowLoginModalConfig: +res.d.ConfigValue,
          })
        }
      })
    },
    loop () { },
    showNoLoginModalHandler () {
      setTimeout(() => {
        this.tapProxy(
          {
            currentTarget: {
              dataset: {
                eventarg: '423704',
                tap: 'loop',
              },
            },
          },
          4000
        )
      })
      this.setData({
        showNoLoginModal: true,
      })
    },
    hideNoLoginModalHandler () {
      this.setData({
        showNoLoginModal: false,
      })
    },
    loadHandler () {
      const options = this.options
      const curHandle = this
      curHandle.setData({
        mallID: getApp().globalData.mallId,
        pid: options.pid,
        topValueCalc: parseFloat(curHandle.data.topPx || 0) + 12,
        oMCOpendID: options.MCOpendID || '',
      })
      wx.showLoading({
        title: '数据加载中',
      })
      if (!curHandle.data.pid) {
        this.getParkId()
      } else {
        this._getData()
      }
      this.getHistoryPlate()
      this.getPlateNoList()
    },
    // 没有pid时默认获取第一个车场id
    getParkId () {
      const postData = {
        mallID: getApp().globalData.mallId,
        parkType: this.options.parkType,
      }
      const api = `${getApp().globalData.domain}api/taikooli/Park/ParkInfoList`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (util.isHasData(res)) {
            this.setData({
              pid: res.d[0].parkID,
            })
            this._getData()
          }
        },
        errorCallback: err => { },
      })
    },

    _getData () {
      const postData = {
        mallID: getApp().globalData.mallId,
        // uuid: common.getLigthUID(),
        parkID: this.data.pid,
        parkType: this.options.parkType,
      }
      const api = `${getApp().globalData.domain}api/taikooli/Park/ParkInfo`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          const data = res.d
          data.buttonList.forEach(item => {
            item.icon = common.formatImgUrl(item.icon, 300, 300, 1, 60, '_raw')
          })
          this.setData({
            // homeTips: data.tips,
            headTitle: data.parkName,
            ParkIndexLogo: common.formatImgUrl(data.logo, 750, 240, 3, 80, '_raw'),
            ParkIndexLogoHref: data.logoUrl,
            ParkName: data.parkName,
            isShowPage: true,
            IsSupportNoPwdPay: data.isSupportNoPwdPay,
            // bindList: data.plateNoList || [],
            // IsShowKeybord: (data.plateNoList && data.plateNoList.length > 0) ? 1 : 2
          })
          wx.hideLoading()
          this.parkkeyborder = this.selectComponent('#plateKB')
        },
        errorCallback: err => {
          wx.hideLoading()
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },

    // 获取车牌数据
    getPlateNoList () {
      if (common.isLogin()) {
        const postData = {
          mallID: getApp().globalData.mallId,
          uuid: common.getLigthUID(),
          parkType: this.options.parkType,
        }

        const api = `${getApp().globalData.domain}api/taikooli/Park/UserPlateNoList`

        common.invokeAPI(api, postData, {
          successCallback: res => {
            const data = res.d
            this.setData({
              bindList: data || [],
              bindListNoPwdPay: data?.filter(n => n.isSupportNoPwdPay && n.noPwdPayUseStatus),
              IsShowKeybord: data && data.length > 0 ? 1 : 2,
            })
          },
          errorCallback: err => {
            this.setData({
              IsShowKeybord: 2,
            })
          },
        })
      } else {
        this.setData({
          IsShowKeybord: 2,
        })
      }
    },

    getHistoryPlate () {
      const list = JSON.parse(wx.getStorageSync('history_plates') || '[]')
      this.setData({
        plateList: list.slice(1),
        dfPlateNo: list.length > 0 ? list[0] : '沪',
      })
    },

    addUuidInfo () {
      const postData = {
        MallID: getApp().globalData.mallId,
        UUID: common.getLigthUID(),
        parkType: this.options.parkType,
      }
      util.invokeAPI_Util(util.apiPrefix('/UUIDInfo/AddUuidInfo'), postData, {
        successCallback: function (res) { },
        errorCallback: function (res) { },
      })
    },
    getUUID () {
      return new Promise((resolve, reject) => {
        common.getLigthUID(() => {
          this.addUuidInfo()
          resolve()
        })
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.parkkeyborder = this.selectComponent('#plateKB')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: async function () {
      if (common.isLogin() || this.data.isPeaceMode) {
        this.hideNoLoginModalHandler()
      } else {
        this.showNoLoginModalHandler()
      }

      try {
        await basicData.getMiniOpenIdSync()
        await auth.AcceptMNPTokenSync(this)
        await getLightUser.getLigthUIDSync()
      } catch (ex) {
        console.log('--------------------getLigthUIDSync')
        console.log(ex)
      }

      this.getUUID()
      const curHandle = this

      this.data.openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || ''
      curHandle.setData({
        mallID: getApp().globalData.mallId,
        isBtnDisWrapShow: false,
        IsShowKeybordD: false,
        IsLogin: common.isLogin(),
      })
      // curHandle._getData();
      console.log('curHandle.data.minHeight', curHandle.data.minHeight, curHandle.data.isIphoneX)
      wx.getSystemInfo({
        success: function (res) {
          console.log('res.model', res.model)
          var option = {
            minHeight: res.windowHeight,
          }

          if (res.model.includes('iPhone X') || res.model.includes('iPhone 11') || res.model.includes('iPhone 12')) {
            option.isIphoneX = true
          }
          console.log('res.model', option)
          curHandle.setData(option)
          app.globalData.windowHeight = option.minHeight
          app.globalData.isIphoneX = option.isIphoneX
        },
      })

      curHandle.getWaitPayOrder()
      this.loadHandler()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage () {
      let shareUrl = this.shareUrl
      return {
        path: `${shareUrl.includes('?') ? `${shareUrl}&` : `${shareUrl}?`}parkType=${this.options.parkType}`,
      }
    },
    onShareTimeline: function () {
      this.data.shareData.ShareTitle = this.data.headTitle
      return {
        title: this.data.shareData.ShareTitle,
      }
    },

    _tapEvent (e) {
      let plateNo = e.detail.plateNo,
        isDisabled = e.detail.isDisabled
      this.setData({
        plateNo: plateNo,
        isDisable: isDisabled,
        ['_btn_sadata_payFee.plate_no']: plateNo,
        ['_btn_sadata_wx_JXJF.plate_no']: plateNo,
      })
    },
    // onPageScroll(e){
    // },

    // 存储历史车牌记录
    saveHistoryPlates (plate) {
      const list = JSON.parse(wx.getStorageSync('history_plates') || '[]')
      const index = list.indexOf(plate)
      if (index > -1) {
        list.splice(index, 1)
      }
      if (list.length === 3) {
        list.shift()
      }
      list.unshift(plate)
      wx.setStorageSync('history_plates', JSON.stringify(list))
    },

    payFee (e) {
      const curHandle = this
      if (curHandle.data.isDisable || curHandle.data.isBtnDisWrapShow) {
        return
      }
      // 关闭键盘
      this.parkkeyborder.hidePanel_N()
      // if (curHandle.data.isShowCardBind && (curHandle.data.IsLogin && curHandle.uid > 0) && !(curHandle.isBindCarNo()) && curHandle.data.IsSupportNoPwdPay && util.inArray(curHandle.data.AuthChannels, 2)) {
      //   curHandle._setWXModal(true);
      // } else {
      //   const plate = curHandle.data.plateNo;
      //   curHandle.GoToFee(plate);
      // }
      const plate = curHandle.data.plateNo
      curHandle.saveHistoryPlates(plate)
      curHandle.GoToFee(plate)
    },
    GoToFee (plate) {
      const curHandle = this
      console.log(curHandle.data)
      curHandle.setData({
        isBtnDisWrapShow: true,
      })
      let url = util.createWholeUrl(
        `/${curHandle.data.mallID}/ParkFee/FeeDetails?parkType=${curHandle.options.parkType}&pid=${curHandle.data.pid}&plate=${encodeURIComponent(
          plate
        )}&barcode=`
      )
      util.newGoToPage(url)
    },
    // 查看是否有待支付订单
    getWaitPayOrder () {
      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
        parkType: this.options.parkType,
      }
      const api = `${getApp().globalData.domain}api/taikooli/ParkOrder/ParkOrderWaitPay`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.d) {
            this.setData({
              isShowWaitPayOrder: true,
              waitPayOrder: res.d,
            })
          }
        },
        errorCallback: err => {
          // common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },

    tapCancel (e) {
      this.cancelOrder()
    },
    tapConfirm (e) {
      this.setData({
        isShowWaitPayOrder: false,
      })
      // 跳去快照页
      util.newGoToPage(
        util.createWholeUrl(
          `/${this.data.mallID}/ParkFee/FeeSnapShot?parkType=${this.options.parkType}&orderid=${this.data.waitPayOrder.orderID}&pid=${this.data.pid}`
        ),
        'redirectTo'
      )
    },
    // 取消订单
    cancelOrder: function () {
      const postData = {
        mallID: getApp().globalData.mallId,
        uuid: common.getLigthUID(),
        orderID: this.data.waitPayOrder.orderID,
        parkType: this.options.parkType,
      }
      const api = `${getApp().globalData.domain}api/taikooli/ParkOrder/CancelOrder`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          common.showToast('订单取消成功，请重新下单')
          this.setData({
            isShowWaitPayOrder: false,
          })
        },
        errorCallback: err => {
          common.showToast(typeof err.e === 'undefined' ? '网络异常,请重试' : err.e)
        },
      })
    },
    history_tap (e) {
      this.setData({
        dfPlateNo: e.currentTarget.dataset.plateno,
      })
    },
    delPlate (e) {
      const curHandle = this

      curHandle.setData({
        plateList: [],
      })

      wx.removeStorage({
        key: 'history_plates',
      })
    },
    switchKB (e) {
      this.setData({
        IsShowKeybord: 2,
        IsShowKeybordD: true,
      })
      // console.log(this);
      // this.showPlateKB(this);
    },
    bind_tap (e) {
      let bindPlate = e.currentTarget.dataset.bindplate
      this.GoToFee(bindPlate)
    },
    navChange (e) {
      const { index } = e.currentTarget.dataset
      this.setData({
        navIndex: index,
      })
    },
    gotoUnauthTap (e) {
      let auth = e.currentTarget.dataset.auth
      this.gotoUnauth(auth, e)
    },
    gotoUnauth (auth, e) {
      const { item } = e.target.dataset
      weixinPointAuth.gotoWxPointOpen(item, '/pages/auth-creditpay/auth-creditpay' || this.data.weixinPathDefault, false)
    },
  })
)
