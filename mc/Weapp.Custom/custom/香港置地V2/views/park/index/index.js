import { getParkAgreementConfig } from '../../../extra/apis/config.js'

var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const app = getApp()
const basicData = require('../../../utils/app/basicData.js')
const auth = require('../../../utils/auth/auth.js')
const getLightUser = require('../../../utils/userInfo/lightUser.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pid: -1, //车场id
      //minHeight: 667,
      headTitle: '',
      parkIndex: 0,
      parklist: [],
      isDisable: true,
      plateNo: '',
      // IsLogin: false,
      IsHideVacancy: true,
      RemainCount: 0,
      // isIphoneX: false,
      buttonList: [],
      plateList: [],
      plateListHM: [],
      IsShowKeybord: 0, //0都不显示，1显示绑定车辆，2显示输入车牌
      dfPlateNo: '', //京123456
      bindList: [],
      AuthChannel: 0,
      AuthChannels: [],
      defaultProvince: '',
      IsSupportNoPwdPay: false,
      isShowCardBind: false,
      isShow_WXModal: false,
      Interval: 0,
      curCount: 1,
      lx_parkIndex: -1,
      isShow_LX: false,
      lx_title: '',
      nowNum: 0,
      totalNum: 0,
      hasFee: false,
      isSeach: false,
      firstMessage: '',
      intervalTask: null,
      cancel_Interval: 0,
      delayParkIndex: -1,

      isBtnDisWrapShow: false,
      bindCarList: [],

      isShowPhone: false,
      parkTel: '',
      pickIsShow: false,

      loading: false, //上拉加载更多的loading
      refreshLoading: false, //下拉刷新页面的loading
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      //埋点信息
      _st_data: {
        _cp: 'home/index',
        _tit: '车场首页',
      },

      IsShowKeybordD: false,
      CarLocationUrl: '',
      isshowbottom: true,
      //按钮埋点信息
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
      tabBarHeight: 0,
      showLoginLoading: false,
      showSystemError: false,
      showWxBtn: true,
      isSupportSpecailRegion: false,
      isUseHM: false,
      isActivePlate: false,
      isDisableHM: true,
      hasLogoLoad: false,
      plateNoHM: '',
      carInputType: 0,
      keyboardStyle: '',
      scrollTop: 0,
      cursorSpacingHM: 0,
      distanceBottom: 0,
      isPeaceMode: false,
      fromPlateNo: '',
      fromCarInputType: 0,
      indexListPromise: null,
      firstLx: false,
      // 车场协议（配置中心 WBCParkAgreement）
      agreementVisible: false,
      agreementTitle: '',
      agreementContent: '',
      domain: getApp().globalData.domain,
    },
    async onLoad (options) {
      const curHandle = this
      curHandle.setData({
        mallID: getApp().globalData.mallId,
        pid: options.pid || curHandle.data.pidD,
        topValueCalc: parseFloat(curHandle.data.topPx || 0) + 12,
        oMCOpendID: options.MCOpendID || '',
        isPeaceMode: options.mode === 'peace' ? true : false,
        fromPlateNo: options.plate ? (+options.carInputType === 1 ? decodeURIComponent(options.plate) : decodeURIComponent(options.plate).slice(0, 8)) : '', // 带入车牌号
        fromCarInputType: options.carInputType ? +options.carInputType : 0, // 带入车牌类型
      })
      if (curHandle.data.pid == 'undefined') {
        curHandle.data.pid = curHandle.data.pidD
      }
      curHandle.loadParkAgreement()
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady () {
      // 防止windowHeight取值异常，导致scroll-view高度计算失败，导致键盘被裁切
      try {
        const res = wx.getSystemInfoSync()
        const windowHeight = res.windowHeight
        const statusBarHeight = res.statusBarHeight
        this.setData({
          windowHeight: windowHeight - statusBarHeight - 44,
        })
      } catch (e) {}
    },

    /**
     * 生命周期函数--监听页面显示
     */
    async onShow () {
      this.setData({
        mallID: getApp().globalData.mallId,
        isBtnDisWrapShow: false,
        IsShowKeybordD: false,
        isUseHM: false,
        carInputType: 0,
        showLoginLoading: !common.isLogin(),
      })

      // IndexList 必发（用于渲染车场下拉 + 计算 parkIndex）
      this.getParkList()

      await this.userHelp()

      this.setData({
        showLoginLoading: false,
        IsLogin: common.isLogin(),
      })

      this.getUUID()
      this.getParkData()

      wx.getSystemInfo({
        success: res => {
          var option = {
            minHeight: res.windowHeight,
          }
          if (res.model.includes('iPhone X') || res.model.includes('iPhone 11') || res.model.includes('iPhone 12')) {
            option.isIphoneX = true
          }
          this.setData(option)
          app.globalData.windowHeight = option.minHeight
          app.globalData.isIphoneX = option.isIphoneX
        },
      })
    },
    handleChooseWxPlate (e) {
      this.setData({
        dfPlateNo: e.detail.plateNumber,
      })
    },
    initList: function () {
      this.setData({
        refreshLoading: true,
      })
      this._pullRefresh()
      setTimeout(() => {
        this.setData({
          refreshLoading: false,
        })
      }, 1000)
    },
    userHelp () {
      return new Promise(async resolve => {
        const isLogin = await this.checkUserToken()
        if (!isLogin) {
          try {
            await auth.AcceptMNPTokenSync(this)
            this.setData({ showSystemError: false })
          } catch (e) {
            this.setData({ showSystemError: true })
          }
        }
        try {
          const hasOpenId = !!common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
          const hasLightId = !!common.getCookie(siteCommon.Cookie_LightUID)
          if (!hasOpenId) {
            await basicData.getMiniOpenIdSync()
          }
          if (!hasLightId) {
            await getLightUser.getLigthUIDSync()
          }
        } catch (e) {}
        resolve()
      })
    },
    getTabBarDomInfo (e) {
      this.setData({
        tabBarHeight: e.detail.bottom + 15,
      })
    },
    /**
     * 车场协议：配置中心 WBCParkAgreement 的配置位于 d.data.configValuesJson。
     * 只负责取文案渲染底部入口，弹窗由用户点击入口触发，不在进页面时自动弹出。
     */
    async loadParkAgreement () {
      try {
        const response = await getParkAgreementConfig(getApp().globalData.mallId)
        let config = response || {}
        if (response && response.d) {
          if (response.m !== 1 || response.d.bizCode !== 1) return
          const configValuesJson = response.d.data && response.d.data.configValuesJson
          if (!configValuesJson) return
          config = JSON.parse(configValuesJson)
        }
        const { isOpen, title, content } = config || {}
        if (!isOpen || !content) return
        this.setData({
          agreementTitle: title || '',
          agreementContent: content,
        })
      } catch (e) {
        // 配置读取或 JSON 解析失败时不弹协议，不影响停车缴费主流程
      }
    },
    showParkAgreement () {
      if (!this.data.agreementContent) return
      this.setData({
        agreementVisible: true,
      })
    },
    handleAgreementConfirm () {
      this.setData({
        agreementVisible: false,
      })
    },
    // 先判断用户是否登录
    checkUserToken () {
      return new Promise(resolve => {
        util
          .invokeAPI_Util(util.apiPrefix('/Park/GetUserId'), {
            MallID: this.data.mallID,
          })
          .then(res => {
            if (res.m === 1 && res.d.UID) {
              resolve(true)
            } else {
              resolve(false)
            }
          })
          .catch(() => {
            resolve(false)
          })
      })
    },
    // 获取下拉列表
    getParkList () {
      this.data.indexListPromise = util
        .invokeAPI_Util(util.apiPrefix('/Park/IndexList'), { mallID: this.data.mallID })
        .then(res => this._handleIndexList(res))
        .catch(() => {
          return null
        })
    },
    getParkData () {
      // 路由是否已带 pid：带了就可以把三个请求全部并行发起
      const knownPid = this.data.pid && this.data.pid !== this.data.pidD ? this.data.pid : null

      if (knownPid) {
        this.interfaceStatus(knownPid)
        this._switchPark(knownPid)
      } else {
        // 未知 pid：等 IndexList 选出 pid 后并行两个请求
        this.data.indexListPromise.then(selectedPid => {
          if (!selectedPid) return
          this.interfaceStatus(selectedPid)
          this._switchPark(selectedPid)
        })
      }
    },

    /**
     * 处理 IndexList 返回：合并 pid/parkIndex/headTitle 等字段为一次 setData；返回最终选中的 pid
     */
    _handleIndexList (res) {
      if (res == null || res.d == null || res.m != 1) return null

      const pl = res.d
      if (!pl || !pl.length) return null

      // 统一预处理：补 name 字段
      pl.forEach(item => {
        item.name = item.ParkName
      })

      const hasKnownPid = this.data.pid && this.data.pid !== this.data.pidD
      let selectedIndex = 0
      if (hasKnownPid) {
        const idx = pl.findIndex(it => it.ID == this.data.pid)
        if (idx >= 0) selectedIndex = idx
      }
      const selected = pl[selectedIndex]
      const vacancy = this._calcTotalVacancy(pl)

      this.setData({
        parklist: pl,
        pid: selected.ID,
        parkIndex: selectedIndex,
        lx_parkIndex: selectedIndex,
        IsHideVacancy: vacancy.IsHideVacancy,
        RemainCount: vacancy.RemainCount,
        headTitle: util.toNullTrim(selected.MallName),
      })
      wx.setNavigationBarTitle({
        title: util.toNullTrim(selected.MallName),
      })

      return selected.ID
    },
    /**
     * 首页「空闲停车位」口径：所有车场剩余车位累计（隐藏空位的车场不参与累计）
     * @param {Array} parklist 车场列表
     * @returns {{RemainCount: number, IsHideVacancy: boolean}}
     */
    _calcTotalVacancy (parklist) {
      const list = Array.isArray(parklist) ? parklist : []
      const visibleList = list.filter(item => item && !item.IsHideVacancy)
      const total = visibleList.reduce((sum, item) => {
        const remain = Number(item.RemainCount)
        return sum + (Number.isFinite(remain) ? remain : 0)
      }, 0)

      return {
        RemainCount: total,
        IsHideVacancy: !visibleList.length,
      }
    },
    /**
     * 发起接口状态检测
     */
    interfaceStatus (pid) {
      const curHandle = this
      const targetPid = pid || curHandle.data.pid
      util
        .invokeAPI_Util(util.apiPrefix('/Park/GetInterfaceStatus'), {
          MallID: curHandle.data.mallID,
          parkid: targetPid,
        })
        .then(res => {
          if (res != null && res.d != null && res.d.isNormal) {
            return
          }
          if (res == null || res.d == null) return
          curHandle.setData({
            isShow_RDModal: true,
            isShowPhone: false,
            parkTel: util.toNullTrim(res.d.parkTel),
          })
        })
        .catch(() => {
        })
    },

    _switchPark (pid) {
      const targetPid = pid || this.data.pid
      this.setData({
        isUseHM: false,
        carInputType: 0,
      })
      //切换车场获取信息
      util.invokeAPI_Util(
        util.apiPrefix('/Park/switchPark'),
        {
          MallID: this.data.mallID,
          PID: targetPid,
          // 实时读取 _uid cookie（this.uid 是页面创建时的快照，页面内登录后不会更新）
          UID: common.getUid() || 0,
          OpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
          UUID: common.getLigthUID(),
        },
        {
          successCallback: res => {
            this._switchPark_Suc_Handle(res)
          },
          errorCallback: () => {},
        }
      )
    },
    _switchPark_Suc_Handle (res) {
      const curHandle = this
      if (res.m == 1) {
        let data = res.d
        if (curHandle.data.env) {
          if (
            data.IsSupportNoPwdPay &&
            data.AuthChannels != null &&
            data.AuthChannels.length > 0 &&
            (util.inArray(data.AuthChannels, 2) || util.inArray(data.AuthChannels, 7))
          ) {
            let mCOpendID = common.getCookie(curHandle.data.mFwsName) || curHandle.data.oMCOpendID || ''
            if (mCOpendID == '') {
              let curpage = util.getCurentPageUrlWithArgs()
              let mFWS = `${curHandle.data.domain}a/parking/${getApp().globalData.mallId}${curHandle.data.mFWS}${encodeURIComponent(curpage)}`
              wx['redirectTo']({
                url: `/pages/index/index?url=${encodeURIComponent(mFWS)}&__direct=true`,
              })
              return
            } else {
              if (curHandle.data.oMCOpendID != '') {
                common.setCookie(curHandle.data.mFwsName, curHandle.data.oMCOpendID, curHandle.data.mFwsExp)
              }
            }
          }
        }

        data.CarList = data.CarList || []
        data.CarList.forEach(item => {
          item.showAiBeeBtn = data.CarLocationUrl?.includes('/v/park/aibee/findCar') || false
        })
        let parkList = data.PlateNoList != null && data.PlateNoList.length > 1 ? data.PlateNoList.slice(1, 4) : [],
          dfPlateNo =
            (data.PlateNoList != null && data.PlateNoList.length > 0 && data.PlateNoList.slice(0, 1)[0]) || data.DefaultProvince || curHandle.data.dProvice,
          bindList = !(data.IsSupportNoPwdPay && data.AuthChannels != null && data.AuthChannels.length > 0)
            ? data.CarList
            : data.CarList.filter(i => {
              return i.CarStatus == 1
            }),
          IsShowKeybord = !(bindList != null && bindList.length > 0) ? 2 : 1,
          AuthChannel = data.AuthChannels != null && data.AuthChannels.length > 0 && data.AuthChannels[0],
          defaultProvince = data.DefaultProvince || curHandle.data.dProvice
        let AuthChannelsTemp = data.AuthChannels || []
        // 去除3权益抵扣
        let indexTemp = AuthChannelsTemp.indexOf(3)
        if (indexTemp > -1) {
          AuthChannelsTemp.splice(indexTemp, 1)
        }
        curHandle.data.CarLocationUrl = data.CarLocationUrl || ''

        // 如果有带入车牌号则直接展示该车牌号
        if (curHandle.data.fromPlateNo) {
          if (curHandle.data.fromCarInputType == 1) {
            curHandle.setData({
              isUseHM: true,
              isDisableHM: false,
              plateNoHM: curHandle.data.fromPlateNo,
              carInputType: +curHandle.data.fromCarInputType,
              fromCarInputType: 0,
            })
          } else {
            dfPlateNo = curHandle.data.fromPlateNo
          }
          IsShowKeybord = 2
          curHandle.setData({
            IsShowKeybordD: true,
            fromPlateNo: '',
          })
        }

        curHandle.setData({
          ParkIndexLogo:
            data.ParkIndexLogo != ''
              ? common.formatImgUrl(data.ParkIndexLogo, 750, 340, 1, 80, '_raw')
              : 'https://i1.mallcoo.cn/sp_mall/7bw04cc2-b80b-4cbd-b36a-4655afc4c2c9.jpg',
          ParkIndexLogoHref: data.ParkIndexLogoHref || '',
          isShowCardBind: data.isShowCardBind,
          IsSupportNoPwdPay: data.IsSupportNoPwdPay,
          IsShowParkLocation: data.IsShowParkLocation || false,
          defaultProvince: defaultProvince,
          plateList: parkList,
          dfPlateNo: dfPlateNo,
          IsShowKeybord: IsShowKeybord,
          bindList: bindList || [],
          bindCarList: data.CarList || [],
          AuthChannel: AuthChannel,
          AuthChannels: AuthChannelsTemp,
          isSupportSpecailRegion: data.IsSupportSpecailRegion,
        })
        if (data.CarList != null && data.CarList.length > 0) {
          curHandle._getBindCarInfo()
        }
      }
    },
    /**
     * 拉取所有 CarStatus==1 车辆的车位 + 车费，并行请求 + 一次性 setData
     * 原实现：N 辆车 -> 2N 次 setData(bindList)，每次都触发整树 diff，列表项越多越卡
     * 新实现：所有请求并行；全部 settle 后只 setData 一次
     */
    _getBindCarInfo () {
      const curHandle = this
      // 浅拷贝，避免在请求过程中污染当前 data.bindList 的引用
      const list = (curHandle.data.bindList || []).slice()
      const targets = []
      list.forEach((item, index) => {
        if (item && item.CarStatus == 1) {
          targets.push({ item, index })
        }
      })
      if (targets.length === 0) return

      const tasks = targets.map(({ item, index }) => {
        return Promise.all([curHandle._fetchCarSpace(item.PlateNo).catch(() => null), curHandle._fetchPayFee(item.PlateNo, item.ParkID).catch(() => null)])
          .then(([space, fee]) => {
            if (space) {
              list[index].CarSpace = space.text
              list[index].IsShowCarSpace = true
            }
            if (fee) {
              list[index].Price = fee.price
              list[index].Minutes = fee.minutes
              list[index].IsShowPrice = true
            }
          })
          .catch(() => {
          })
      })

      Promise.all(tasks).then(() => {
        curHandle.setData({ bindList: list })
      })
    },
    bind_carSpace (e) {
      const curHandle = this
      if (curHandle.data.CarLocationUrl == '') {
        return
      }
      let dataset = e.currentTarget.dataset,
        plateno = dataset.plateno,
        url = curHandle.data.CarLocationUrl
      url = url.replace('{0}', plateno)
      util.newGoToPage(url)
    },
    /**
     * 纯请求函数：根据车牌拉取车位信息。返回 {text} 或 null（不直接 setData）
     */
    _fetchCarSpace (plateNo) {
      const curHandle = this
      if (!curHandle.data.IsShowParkLocation) {
        return Promise.resolve(null)
      }
      return util
        .invokeAPI_Util(util.apiPrefix('/Park/GetCarLocationNotCheck'), {
          MallID: curHandle.data.mallID,
          ParkID: curHandle.data.pid,
          PlateNo: plateNo,
          pageIndex: 1,
          pageSize: 1,
        })
        .then(res => {
          if (res != null && res.d != null && res.d.length > 0 && res.m == 1) {
            var data = res.d[0]
            if (data.SpaceNo != null && data.SpaceNo != '') {
              const text = `${util.toNullTrim(data.FloorName)} ${util.toNullTrim(data.Area)} ${util.toNullTrim(data.SpaceNo)}`
              return { text }
            }
          }
          return null
        })
    },
    /**
     * 纯请求函数：根据车牌拉取车费信息。返回 {price, minutes} 或 null（不直接 setData）
     */
    _fetchPayFee (plateNo, parkID) {
      const curHandle = this
      return util
        .invokeAPI_Util(util.apiPrefix('/ParkFee/GetOnlyFee'), {
          MallID: curHandle.data.mallID,
          ParkID: parkID,
          PlateNo: plateNo,
        })
        .then(res => {
          if (res != null && res.d != null && res.m == 1) {
            var data = res.d
            return {
              price: util.priceToYuan(data.ParkingTotalFee),
              minutes: util.revert(data.ParkingMinutes),
            }
          }
          return null
        })
    },
    bindPickerChange (e) {
      this.setData({
        pid: this.data.parklist[e.detail.value].ID,
        parkIndex: e.detail.value,
        lx_parkIndex: e.detail.value,
        // RemainCount: this.data.parklist[e.detail.value].RemainCount,
        // IsHideVacancy: this.data.parklist[e.detail.value].IsHideVacancy,
      })
      this._switchPark()
    },
    imageLoad () {
      setTimeout(() => {
        this.setData({
          hasLogoLoad: true,
        })
      }, 200)
    },
    _taskAbort () {
      let task = this.data.intervalTask
      if (task != null) {
        task.abort()
      }
    },
    addUuidInfo () {
      const postData = {
        MallID: this.data.mallID,
        UUID: common.getLigthUID(),
      }
      util.invokeAPI_Util(util.apiPrefix('/UUIDInfo/AddUuidInfo'), postData, {
        successCallback: function () {},
        errorCallback: function () {},
      })
    },
    getUUID () {
      common.getLigthUID(() => {
        this.addUuidInfo()
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this._clearAllTimers()
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this._clearAllTimers()
    },

    /**
     * 清理所有定时器与未完成的请求任务，避免页面跳走后泄露
     */
    _clearAllTimers: function () {
      if (this.data.Interval) {
        clearInterval(this.data.Interval)
        this.data.Interval = 0
      }
      if (this.data.cancel_Interval) {
        clearInterval(this.data.cancel_Interval)
        this.data.cancel_Interval = 0
      }
      if (this.data.intervalTask && typeof this.data.intervalTask.abort === 'function') {
        try {
          this.data.intervalTask.abort()
        } catch (e) {}
        this.data.intervalTask = null
      }
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {
      this._pullRefresh()
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        path: shareUrl,
      }
    },
    onShareTimeline: function () {
      this.data.shareData.ShareTitle = this.data.headTitle
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
    _pullRefresh () {
      wx.stopPullDownRefresh()
      this._switchPark()
    },
    async _showEvent (e) {
      // 计算抬高距离
      const ele = await this.queryElementInfoSync('#payBtnID')
      if (ele) {
        const distance = getApp().globalData.windowHeight - (ele.top + ele.height + 20)
        const bottom = e.detail.keyboardHeight - distance
        this.setData({
          distanceBottom: bottom,
        })
        if (bottom > 0) {
          this.setData({
            keyboardStyle: `padding-bottom: ${bottom}px;min-height: ${this.data.windowHeight}px;box-sizing: content-box;`,
          })
        }
        const nowScrollTop = this.data.scrollTop + bottom
        setTimeout(() => {
          this.selectComponent('#refreshListID').setScrollTop(nowScrollTop)
        }, 200)
      }
      this.setData({
        isshowbottom: false,
      })
    },
    _hideEvent () {
      const nowScrollTop = this.data.scrollTop - this.data.distanceBottom
      this.selectComponent('#refreshListID').setScrollTop(nowScrollTop)
      this.setData({
        keyboardStyle: '',
        distanceBottom: 0,
      })
      setTimeout(() => {
        this.setData({
          isshowbottom: true,
        })
      }, 200)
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
    onPageScroll () {},
    payFee () {
      if (this.data.isDisable || this.data.isBtnDisWrapShow) {
        return
      }
      // 关闭键盘
      this.selectComponent('#plateKB')?.hidePanel_N()
      if (
        this.data.isShowCardBind &&
        this.data.IsLogin &&
        common.getUid() > 0 &&
        !this.isBindCarNo() &&
        this.data.IsSupportNoPwdPay &&
        (util.inArray(this.data.AuthChannels, 2) || util.inArray(this.data.AuthChannels, 7)) &&
        !this.data.isPeaceMode
      ) {
        this._setWXModal(true)
      } else {
        const plate = this.data.plateNo
        this.GoToFee(plate)
      }
    },
    payFeeHM () {
      if (this.data.isDisableHM || this.data.isBtnDisWrapShow) {
        return
      }
      const plate = this.data.plateNoHM
        .replace(/[^a-zA-Z0-9]/g, '')
        .toUpperCase()
        .slice(0, 10) // 港澳车牌数字+大写字母，最多10位
      if (plate) {
        this.setData({
          ['_btn_sadata_payFee.plate_no']: plate,
        })
        this.GoToFee(plate)
      } else {
        common.showToast('车牌号输入有误')
      }
    },
    GoToFee (plate, carInputType = '') {
      const curHandle = this
      if (curHandle.data.parklist.length == 1) {
        curHandle.setData({
          isBtnDisWrapShow: true,
        })
        let url = util.createWholeUrl(
          `/${ 
            curHandle.data.mallID 
          }/ParkFee/FeeDetails?pid=${ 
            curHandle.data.parklist[0].ID 
          }&plate=${ 
            encodeURIComponent(plate) 
          }&barcode=&carInputType=${ 
            carInputType !== '' ? carInputType : curHandle.data.carInputType}`
        )
        util.newGoToPage(url)
        return
      } else {
        curHandle.data.firstMessage = ''
        curHandle.data.firstLx = true
        curHandle._LXHandle(plate)
        curHandle._LX_GetParkFee(plate, carInputType) //开启轮询
        curHandle._cancelTask() //轮询结果检测
      }
    },
    _LX_GetParkFee (plate, carInputType = '') {
      const curHandle = this
      curHandle.data.Interval = setInterval(function () {
        let option = {
          hasFee: false,
          isSeach: false,
          Interval: 0,
          lx_parkIndex: curHandle.data.parkIndex,
          isShow_LX: false,
          nowNum: 0,
          totalNum: 0,
          curCount: 1,
          delayParkIndex: -1,
        }
        if (!curHandle.data.hasFee && !curHandle.data.isSeach) {
          if (curHandle.data.curCount > curHandle.data.parklist.length) {
            clearInterval(curHandle.data.Interval)
            //有超时的去超时车场，没有超时的去错误页
            if (curHandle.data.delayParkIndex > -1) {
              //有超时的park时候
              let url = util.createWholeUrl(
                `/${ 
                  curHandle.data.mallID 
                }/ParkFee/FeeDetails?pid=${ 
                  curHandle.data.parklist[curHandle.data.delayParkIndex].ID 
                }&plate=${ 
                  encodeURIComponent(plate) 
                }&barcode=&carInputType=${ 
                  carInputType !== '' ? carInputType : curHandle.data.carInputType}`
              )
              curHandle.setData(option)
              util.newGoToPage(url)
              return true
            }

            let curParkName = curHandle.data.parklist[curHandle.data.lx_parkIndex].ParkName || ''
            curHandle.setData(option)

            clearInterval(curHandle.data.cancel_Interval)
            var msg = curHandle.data.firstMessage || '查询结果：未查询到该车牌的停车信息'
            if (msg.indexOf('查询结果：') === -1) {
              msg = `查询结果：${msg}`
            }
            let url = util.createWholeUrl(
              `/${ 
                curHandle.data.mallID 
              }/Error/Error?pid=${curHandle.data.parklist[curHandle.data.parkIndex].ID}&msg=${ 
                encodeURIComponent(curParkName + msg)}`
            )
            util.newGoToPage(url)
            return
          }
          curHandle._LXHandle(plate)
        }
        if (curHandle.data.hasFee) {
          clearInterval(curHandle.data.Interval)
          let parkID = curHandle.data.parklist[curHandle.data.lx_parkIndex].ID

          curHandle.setData(option)

          clearInterval(curHandle.data.cancel_Interval)
          let url = util.createWholeUrl(
            `/${ 
              curHandle.data.mallID 
            }/ParkFee/FeeDetails?pid=${ 
              parkID 
            }&plate=${ 
              encodeURIComponent(plate) 
            }&barcode=&carInputType=${ 
              carInputType !== '' ? carInputType : curHandle.data.carInputType}`
          )
          util.newGoToPage(url)
          return
        }
      }, 100)
    },
    GetParkFee (plate) {
      const curHandle = this
      curHandle.data.isSeach = true
      let parkid = curHandle.data.parklist[curHandle.data.lx_parkIndex].ID
      let index = curHandle.data.lx_parkIndex
      //车辆车费信息
      curHandle.data.intervalTask = util.invokeAPI_Task(
        util.apiPrefix('/ParkFee/GetParkFeeV3'),
        {
          MallID: curHandle.data.mallID,
          ParkID: parkid,
          PlateNo: plate,
        },
        {
          successCallback: function (res) {
            if (res != null && res.data != null && res.data.d != null) {
              if (res.data.m == 1) {
                curHandle.data.hasFee = true
              } else {
                curHandle.data.hasFee = false
                curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
                // 记录首次的错误提示消息
                if (curHandle.data.firstLx) {
                  curHandle.data.firstMessage = res.data.e || ''
                  curHandle.data.firstLx = false
                }
              }
              curHandle.data.curCount++
              curHandle.data.isSeach = false
            } else {
              curHandle.data.hasFee = false
              curHandle.data.curCount++
              curHandle.data.isSeach = false
              curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
              // 记录首次的错误提示消息
              if (curHandle.data.firstLx) {
                curHandle.data.firstMessage = res.data.e || ''
                curHandle.data.firstLx = false
              }
            }
          },
          errorCallback: function (res) {
            if (res.errMsg.indexOf('abort') > -1) {
              curHandle.data.delayParkIndex = curHandle.data.lx_parkIndex
            }
            curHandle.data.hasFee = false
            curHandle.data.curCount++
            curHandle.data.isSeach = false
            curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
          },
        }
      )
    },
    _LXHandle (plate) {
      const curHandle = this
      let item = curHandle.data.parklist[curHandle.data.lx_parkIndex]
      curHandle.setData({
        isShow_LX: true,
        lx_title: item.ParkName,
        nowNum: this.data.curCount,
        totalNum: curHandle.data.parklist.length,
      })
      curHandle.GetParkFee(plate)
    },
    _cancelTask () {
      const curHandle = this
      curHandle.data.cancel_Interval = setInterval(function () {
        if (curHandle.data.isSeach) {
          curHandle._taskAbort()
          clearInterval(curHandle.data.cancel_Interval)
          curHandle._cancelTask()
        }
      }, 5000)
    },
    lx_Cancel () {
      const curHandle = this
      clearInterval(curHandle.data.Interval)
      clearInterval(curHandle.data.cancel_Interval)
      curHandle.setData({
        hasFee: false,
        isSeach: false,
        Interval: 0,
        lx_parkIndex: curHandle.data.parkIndex,
        isShow_LX: false,
        nowNum: 0,
        totalNum: 0,
        curCount: 1,
        delayParkIndex: -1,
      })
    },
    _setLXModal (isActive) {
      this.setData({
        isShow_LX: isActive,
      })
    },
    _setWXModal (isActive) {
      this.setData({
        isShow_WXModal: isActive,
      })
    },
    wx_LJKQ () {
      common.saAddEventArg(this.data._btn_sadata_wx_LJKQ)
      this._setWXModal(false)
      let url = util.createWholeUrl(`/${this.data.mallID}/BindCar/AddBindCar?plate=${encodeURIComponent(this.data.plateNo)}`)
      util.newGoToPage(url)
    },
    wx_JXJF () {
      common.saAddEventArg(this.data._btn_sadata_wx_JXJF)
      this._setWXModal(false)
      this.GoToFee(this.data.plateNo)
    },
    isBindCarNo () {
      const curHandle = this
      let isBind = false,
        bindList = curHandle.data.bindCarList
      for (let i = 0, bindListLength = bindList.length; i < bindListLength; i++) {
        if (bindList[i] != '' && bindList[i].PlateNo == curHandle.data.plateNo) {
          isBind = true
          break
        }
      }
      return isBind
    },
    history_tap (e) {
      if (this.data.isUseHM) {
        this.setData({
          plateNoHM: e.currentTarget.dataset.plateno,
        })
      } else {
        this.setData({
          dfPlateNo: e.currentTarget.dataset.plateno,
        })
      }
    },
    delPlate () {
      const curHandle = this
      var postData = {
        MallID: curHandle.data.mallID,
        ParkID: curHandle.data.pid,
        UID: common.getUid() || 0,
        OpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
        UUID: common.getLigthUID(),
        CarInputType: this.data.isUseHM ? 1 : 0,
      }
      util.invokeAPI_Util(util.apiPrefix('/ParkFee/DelCommonPlates'), postData, {
        successCallback: function (res) {
          if (curHandle.data.isUseHM) {
            curHandle.setData({
              plateListHM: [],
            })
          } else {
            curHandle.setData({
              plateList: [],
            })
          }
        },
        errorCallback: function (res) {},
      })
    },
    switchKB () {
      this.setData({
        IsShowKeybord: 2,
        IsShowKeybordD: true,
      })
    },
    bind_tap (e) {
      const { bindplate, bindcarinputtype } = e.currentTarget.dataset
      this.GoToFee(bindplate, bindcarinputtype)
    },
    cancel_RD () {
      const curHandle = this
      curHandle.setData({
        isShow_RDModal: false,
        isShowPhone: false,
      })
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    },
    confirm_RD () {
      const curHandle = this
      if (curHandle.data.parkTel == '') {
        curHandle.setData({
          isShow_RDModal: false,
        })
        common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
      } else {
        curHandle.setData({
          isShow_RDModal: false,
          isShowPhone: true,
        })
      }
    },
    closePhoneBox () {
      this.setData({
        isShow_RDModal: true,
        isShowPhone: false,
      })
    },
    getLoginStatus () {
      let token = common.getAuthToken()
      let uid = common.getUid()
      if (token) {
        this.setData({
          IsLogin: true,
          uid: uid,
        })
      } else {
        this.setData({
          IsLogin: false,
          uid: 0,
        })
      }
    },
    pickTap () {
      const curHandle = this
      curHandle.changePickView(!curHandle.data.pickIsShow)
    },
    changePickView (isShow) {
      if (this.data.isPickNow) {
        return
      }
      this.data.isPickNow = true
      this.setData({
        pickIsShow: isShow,
      })
      this.data.isPickNow = false
    },
    clCB () {
      this.changePickView(false)
    },
    cfCB (e) {
      const pickItem = e.detail.pickItem,
        indexVal = e.detail.indexVal
      this.changePickView(false)

      this.setData({
        pid: pickItem.ID,
        parkIndex: indexVal,
        lx_parkIndex: indexVal,
        // RemainCount: pickItem.RemainCount,
        // IsHideVacancy: pickItem.IsHideVacancy,
      })
      this._switchPark()
    },
    handleSwitchRegion () {
      this.setData(
        {
          isUseHM: !this.data.isUseHM,
        },
        () => {
          if (this.data.isUseHM) {
            this.data.carInputType = 1
            if (this.data.keyboardStyle) {
              this._hideEvent()
            }
            this.getCommonPlates()
          } else {
            this.data.carInputType = 0
          }
        }
      )
    },
    handleFocusPlate () {
      this.setData({
        isActivePlate: true,
      })
    },
    handleBlurPlate () {
      this.setData({
        isActivePlate: false,
      })
    },
    handlePlateInput (e) {
      this.setData({
        plateNoHM: e.detail.value.toUpperCase(),
        isDisableHM: e.detail.value === '',
      })
    },
    getCommonPlates () {
      let postData = {
        MallID: this.data.mallID,
        OpenId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
        UUID: common.getLigthUID(),
        CarInputType: 1,
      }
      util.invokeAPI_Util(util.apiPrefix('/ParkFee/GetCommonPlateListV2'), postData).then(res => {
        if (res.d != null) {
          let data = res.d
          if (data.PlateNoList?.length) {
            this.setData({
              plateNoHM: data.PlateNoList[0],
            })
          }
          this.setData(
            {
              plateListHM: data.PlateNoList?.length ? data.PlateNoList.slice(0, 2) : [],
              isDisableHM: !this.data.plateNoHM,
            },
            () => {
              this.getCursorSpacingHM()
            }
          )
        } else {
          this.getCursorSpacingHM()
        }
      })
    },
    // 计算input框聚焦时的距离
    async getCursorSpacingHM () {
      const ele = await this.queryElementInfoSync('#plateWrapHMID')
      if (ele) {
        this.setData({
          cursorSpacingHM: ele.height + 20,
        })
      }
    },
    queryElementInfoSync (ele, _this = null) {
      return new Promise(resolve => {
        const dom = _this ? wx.createSelectorQuery().in(_this) : wx.createSelectorQuery()
        dom
          .select(ele)
          .boundingClientRect(res => {
            if (res != null) {
              resolve(res)
            } else {
              resolve(null)
            }
          })
          .exec()
      })
    },
    pageScroll (e) {
      this.data.scrollTop = e.detail
    },
  })
)
