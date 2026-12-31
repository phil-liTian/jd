/* eslint-disable */
import util from "../../../utils/util.js"
import common from "../../../../../utils/common.js"
import siteCommon from "../../../../../utils/config/site.js"
const baseBehavior = require("../../../../../utils/behavior/baseBehavior.js")

const app = getApp()

Component({
  properties: {
    config: {
      type: Object,
      value: {
        pid: 0,
        mCOpendID: "",
        mDomain: "",
        mFWS: "",
        mFwsName: "",
        mFwsExp: "",
        env: false,
      },
    },
  },

  /**
   * 组件混入
   */
  behaviors: [baseBehavior],

  data: {
    mallID: "",
    domain: "",
    headTitle: "车辆管理",
    bindLimitType: 0,
    bindCarList: [],
    bindCarNumber: 0,
    bindCarCount: 0,
    dayCountLimited: 0,
    countLimited: 0,
    numberLimited: 0,
    surplusTimesOfMonth: 0,
    bindCarCountOfDay: 0,
    isSupportNoPwdPay: false,
    isSupportRightsPay: false,
    isShow: false,
    weixinPath: "",
    weixinPathPass: "",
    weixinPointPath: "/pages/auth-creditpay/auth-creditpay",
    authList: [],
    curBCIndex: 0,
    isShowDis: false,
    deductionList: [],
    deduContent: "",
    isShow_modal: false,
    isShowTitle_modal: false,
    title_modal: "",
    content_modal: "",
    bttype_modal: 2,
    ywtype_modal: 0,
    url_modal: "",
    cancelText_modal: "取消",
    confirmText_modal: "确定",
    firstIn: true,
    isShow_RDModal: false,
    getUseRights: false,
    loading: false,
    isFirstIn: true,
  },

  lifetimes: {
    attached() {
      this.data.isFirstIn = true
      this.setData({
        mallID: app.globalData.mallId,
        domain: app.globalData.domain,
      })
      this._init()
      if (this.properties.config.env) {
        this._getMCOpenid()
      }
    },
  },

  pageLifetimes: {
    show() {
      if (this.data.isFirstIn) {
        this.data.isFirstIn = false
        return
      }
      this._init()
    },
  },

  methods: {
    _init() {
      const token = common.getAuthToken()
      const isLogin = !(
        token == null || String.prototype.trim.call(token) === ""
      )
      if (!isLogin) {
        return
      }
      this.setData({ mallID: app.globalData.mallId })
      this.getBindCarList()
    },

    setMcOpenid(mCOpendID) {
      this.setData({ mCOpendID })
    },

    _getMCOpenid() {
      const curHandle = this
      const cfg = curHandle.properties.config
      let mCOpendID = common.getCookie(cfg.mFwsName) || cfg.mCOpendID || ""
      if (mCOpendID !== "") {
        if (cfg.mCOpendID !== "") {
          common.setCookie(cfg.mFwsName, cfg.mCOpendID, cfg.mFwsExp)
        }
        curHandle.setMcOpenid(mCOpendID)
        return
      }
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/GetParkAuthConfig"), {
          MallID: curHandle.data.mallID,
          ParkID: cfg.pid,
        })
        .then(res => {
          curHandle._GetParkAuthConfig_Suc_Handle(res)
        })
    },

    _GetParkAuthConfig_Suc_Handle(res) {
      const curHandle = this
      const cfg = curHandle.properties.config
      if (res.m == 1) {
        let data = res.d
        if (
          data.IsSupportNoPwdPay &&
          data.AuthChannels != null &&
          data.AuthChannels.length > 0 &&
          (util.inArray(data.AuthChannels, 2) ||
            util.inArray(data.AuthChannels, 7))
        ) {
          let mCOpendID = common.getCookie(cfg.mFwsName) || cfg.mCOpendID || ""
          if (mCOpendID === "") {
            let curpage = util.getCurentPageUrlWithArgs()
            let mFWSUrl = `${cfg.mDomain}/${app.globalData.mallId}${
              cfg.mFWS
            }${encodeURIComponent(curpage)}`
            console.log("mFWSUrl:", mFWSUrl)
            wx.redirectTo({
              url: `/pages/index/index?url=${encodeURIComponent(
                mFWSUrl,
              )}&__direct=true`,
            })
            return
          } else {
            if (cfg.mCOpendID !== "") {
              common.setCookie(cfg.mFwsName, cfg.mCOpendID, cfg.mFwsExp)
              curHandle.setMcOpenid(cfg.mCOpendID)
            }
          }
        }
      }
    },

    openItem(e) {
      const curHandle = this
      let dataset = e.currentTarget.dataset,
        i = dataset.index,
        open = dataset.open
      if (open == 0 || curHandle.data.authList.length == 0) {
        return
      }
      curHandle.setData(
        {
          firstIn: false,
          [`bindCarList[${curHandle.data.curBCIndex}].isOpen`]: false,
        },
        function() {
          curHandle.data.curBCIndex = i
          setTimeout(function() {
            curHandle.setData({ [`bindCarList[${i}].isOpen`]: true })
            curHandle.getAuth()
          }, 200)
        },
      )
    },

    getBindCarList() {
      let self = this
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/GetBindCarInfo_min"), {
          MallID: self.data.mallID,
        })
        .then(res => {
          let result = res.d,
            bindCarSetting = result.BindCarSetting,
            authList = []
          if (result.BindCarInfo != null) {
            self.data.curBCIndex = 0
            result.BindCarInfo.forEach((item, index) => {
              result.BindCarInfo[index].isOpen = false
            })
          }
          let IsSupportRightsPay = result.IsSupportRightsPay || false
          if (
            !(
              result.AuthInfos.length == 1 &&
              result.AuthInfos[0].Auth == 3 &&
              !IsSupportRightsPay
            )
          ) {
            result.AuthInfos.forEach(item => {
              let classNameT = "",
                nameT = item.Name
              switch (item.Auth) {
                case 1:
                  classNameT = "zfbicon"
                  nameT = nameT || "支付宝"
                  break
                case 2:
                case 7:
                  classNameT = "wxicon"
                  nameT = nameT || "微信"
                  break
                case 4:
                  classNameT = "zsicon"
                  nameT = nameT || "招商"
                  break
                case 5:
                  classNameT = "yhkicon"
                  nameT = nameT || "银联"
                  break
                case 6:
                  classNameT = "jdicon"
                  nameT = nameT || "京东"
                  break
              }
              authList.push({
                auth: item.Auth,
                className: classNameT,
                name: nameT,
                desc: item.DiscountDesc,
                isFinish: 0,
              })
            })
          }
          self.getOfflineDeductionTypes()
          self.setData(
            {
              bindLimitType:
                bindCarSetting != null ? bindCarSetting.LimitType : 0,
              bindCarNumber:
                bindCarSetting != null ? bindCarSetting.BindCarNumber : 0,
              bindCarCount:
                bindCarSetting != null ? bindCarSetting.BindCarCount : 0,
              dayCountLimited:
                bindCarSetting != null ? bindCarSetting.DayCountLimited : 0,
              numberLimited:
                bindCarSetting != null ? bindCarSetting.NumberLimited : 0,
              countLimited:
                bindCarSetting != null ? bindCarSetting.CountLimited : 0,
              surplusTimesOfMonth:
                bindCarSetting != null ? bindCarSetting.SurplusTimesOfMonth : 0,
              bindCarCountOfDay:
                bindCarSetting != null
                  ? bindCarSetting.CountLimited -
                    bindCarSetting.SurplusTimesOfMonth
                  : 0,
              bindCarList: result.BindCarInfo || [],
              isSupportNoPwdPay: result.IsSupportNoPwdPay || false,
              isSupportRightsPay: result.IsSupportRightsPay || false,
              isShow: true,
              authList,
              curBCIndex: 0,
            },
            function() {
              if (
                self.data.bindCarList != null &&
                self.data.bindCarList.length > 0
              ) {
                if (app.globalData.isIos) {
                  self.setData({ "bindCarList[0].isOpen": true })
                } else {
                  setTimeout(() => {
                    self.setData({ "bindCarList[0].isOpen": true })
                  }, 350)
                }
              }
            },
          )
          if (self.data.bindCarList.length > 0) {
            self.getAuth()
          }
        })
        .catch(() => {
          wx.showToast({ icon: "none", title: "加载失败" })
        })
    },

    gotoOpen(e) {
      const curHandle = this
      let auth = e.currentTarget.dataset.auth
      let plateNo =
        curHandle.data.bindCarList[curHandle.data.curBCIndex].PlateNo
      let url = `/${
        curHandle.data.mallID
      }/BindCar/BindPayer?authorDefault=${auth}&plateno=${encodeURIComponent(
        plateNo,
      )}&_token=${common.getCookie("_token")}`
      switch (auth) {
        case 1:
          util.newGoToPage(util.createWholeUrl(url))
          break
        case 2:
          curHandle.gotoWeixin(true)
          break
        case 7:
          curHandle.gotoWeixinPoint(true)
          break
        case 3:
          curHandle.showDis()
          break
        case 4:
          util.newGoToPage(util.createWholeUrl(url))
          break
        case 6:
          util.newGoToPage(util.createWholeUrl(url))
          break
      }
    },

    gotoJD() {
      const curHandle = this
      let ReturnUrl = util.createWholeUrl(
        `/${curHandle.data.mallID}/BindCar/BindCarManageCMB`,
      )
      let NoticeUrl = util.apiPrefix("/BindCar/JDNetPaymentCallBack")
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/GetJDNetPayment"), {
          MallID: curHandle.data.mallID,
          ReturnUrl,
          NoticeUrl,
        })
        .then(res => {
          if (util.isHasData(res)) {
            util.newGoToPage(res.d.url)
          }
        })
    },

    getAuth() {
      const curHandle = this
      if (
        curHandle.data.authList.length == 1 &&
        curHandle.data.authList[0] == 3 &&
        !curHandle.data.isSupportRightsPay
      ) {
        return
      }
      curHandle.data.authList.forEach((item, index) => {
        curHandle.data.authList[index].isFinish = 0
        curHandle.setData({ authList: curHandle.data.authList }, function() {
          if (item.auth == 3) {
            curHandle.getDisAuth(index)
          } else {
            curHandle.getAuthInfo(item.auth, index)
          }
        })
      })
    },

    getDisAuth(index) {
      const curHandle = this
      let isFinish = 0
      if (curHandle.data.getUseRights) {
        isFinish =
          curHandle.data.deductionList.filter(x => x.isSelect).length > 0
            ? 2
            : 1
      }
      curHandle.setIsFinishData(index, isFinish)
    },

    getAuthInfo(auth, index) {
      const curHandle = this
      let wx_mnp_openid = common.getCookie(
        siteCommon.Cookie_MiniProgramOpenIDName,
      )
      let palteNo =
        curHandle.data.bindCarList[curHandle.data.curBCIndex].PlateNo
      let postData = {
        MallID: curHandle.data.mallID,
        PlateNo: palteNo,
        OpenId: auth == 7 ? wx_mnp_openid : curHandle.data.mCOpendID,
        auth,
        isWXApp: true,
        wxappID: auth == 7 ? app.globalData.appId : "",
      }
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/GetBindCarAuthInfo"), postData)
        .then(res => {
          let isFinish = 1
          if (
            res.m == 1 &&
            res.d != null &&
            res.d.BindCarInfo != null &&
            res.d.BindCarInfo.length > 0
          ) {
            let first = res.d.BindCarInfo[0]
            if (first.PlateNo == palteNo) {
              isFinish = first.AuthChannel == auth ? 2 : 1
            }
          }
          curHandle.setIsFinishData(index, isFinish)
        })
        .catch(() => {
          curHandle.setIsFinishData(index, 1)
        })
    },

    setIsFinishData(index, isFinish) {
      this.data.authList[index].isFinish = isFinish
      this.setData({ authList: this.data.authList })
    },

    gotoWeixin(needQueryState) {
      const curHandle = this
      let palteNo =
        curHandle.data.bindCarList[curHandle.data.curBCIndex].PlateNo
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/GetBindCarWeixin"), {
          MallID: curHandle.data.mallID,
          OpenId: curHandle.data.mCOpendID,
          PlateNo: palteNo,
          isWXApp: true,
          needQueryState,
        })
        .then(res => {
          if (util.isHasData(res)) {
            let pathRes = res.d.WeixinPath,
              parts = pathRes.split("?")
            curHandle.data.weixinPathPass =
              parts.length > 1 ? parts[0] : curHandle.data.weixinPathDefault
            curHandle.data.weixinPath = parts.length > 1 ? parts[1] : pathRes
            curHandle.weixinAuth(needQueryState)
          }
        })
    },

    gotoWeixinPoint(needQueryState) {
      const curhandle = this
      let plate_number =
        curhandle.data.bindCarList[curhandle.data.curBCIndex].PlateNo
      let wx_mnp_openid = common.getCookie(
        siteCommon.Cookie_MiniProgramOpenIDName,
      )
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/GetBindCarWeixinPoint"), {
          MallID: curhandle.data.mallID,
          OpenId: wx_mnp_openid,
          PlateNo: plate_number,
          isWXApp: true,
          needQueryState,
        })
        .then(res => {
          if (util.isHasData(res)) {
            let pathRes = res.d.WeixinPath,
              parts = pathRes.split("?")
            curhandle.data.weixinPointPath =
              parts.length > 1 ? parts[0] : curhandle.data.weixinPathDefault
            curhandle.data.weixinPath = parts.length > 1 ? parts[1] : pathRes
            curhandle.weixinPointAuth(needQueryState)
          }
        })
    },

    weixinPointAuth(needQueryState) {
      const curhandle = this
      let plate_number =
        curhandle.data.bindCarList[curhandle.data.curBCIndex].PlateNo
      let plate_color = plate_number.length == 8 ? "GREEN" : "BLUE"
      let wx_mnp_openid = common.getCookie(
        siteCommon.Cookie_MiniProgramOpenIDName,
      )
      let params = {
        mchid: curhandle.getParamsFromWeixinPath("mch_id"),
        sub_mchid: curhandle.getParamsFromWeixinPath("sub_mch_id"),
        openid: wx_mnp_openid || common.getWxOpenId(),
        plate_number,
        plate_color,
        trade_scene: "PARKING",
      }
      wx.navigateToMiniProgram({
        appId: "wxbcad394b3d99dac9",
        path: curhandle.data.weixinPointPath,
        extraData: params,
        success() {},
        fail() {},
        complete() {},
      })
    },

    weixinAuth(needQueryState) {
      const curhandle = this
      let params = {
        appid: curhandle.getParamsFromWeixinPath("appid"),
        sub_appid: curhandle.getParamsFromWeixinPath("sub_appid"),
        mch_id: curhandle.getParamsFromWeixinPath("mch_id"),
        sub_mch_id: curhandle.getParamsFromWeixinPath("sub_mch_id"),
        nonce_str: curhandle.getParamsFromWeixinPath("nonce_str"),
        sign_type: curhandle.getParamsFromWeixinPath("sign_type"),
        sign: curhandle.getParamsFromWeixinPath("sign"),
        trade_scene: "PARKING",
        plate_number:
          curhandle.data.bindCarList[curhandle.data.curBCIndex].PlateNo,
      }
      let sub_openid = curhandle.getParamsFromWeixinPath("sub_openid")
      if (sub_openid !== "" && sub_openid !== "null") {
        params["sub_openid"] = sub_openid
      } else {
        params["openid"] = curhandle.getParamsFromWeixinPath("openid")
      }
      let path = needQueryState
        ? curhandle.data.weixinPathPass
        : curhandle.data.wxUnAuthDefault
      wx.navigateToMiniProgram({
        appId: "wxbcad394b3d99dac9",
        extraData: params,
        path,
        success() {
          if (needQueryState) wx.showToast({ title: "正在跳转微信无感授权" })
        },
        fail() {},
        complete() {
          wx.hideToast()
        },
      })
    },

    getParamsFromWeixinPath(param) {
      let weixinPath = `&${this.data.weixinPath}&`
      let reg = new RegExp(`&${param}=.*?&`)
      let res = String(weixinPath.match(reg))
      return res.replace(`${param}=`, "").replace(/&/g, "")
    },

    showDis() {
      this.setData({
        isShowDis: true,
        isShowDisMove: true,
        isShowDis_M: true,
        isShowDisMove_M: true,
      })
    },

    setDis() {
      const curHandle = this
      if (
        curHandle.data.authList.length == 1 &&
        curHandle.data.authList[0].auth == 3
      ) {
        curHandle.getDisAuth(0)
      }
      curHandle.setData({ isShowDisMove_M: false, isShowDisMove: false })
      setTimeout(() => {
        curHandle.setData({ isShowDis: false, isShowDis_M: false })
      }, 250)
    },

    getOfflineDeductionTypes() {
      const self = this
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/GetOfflineOrderRecordV3"), {
          MallID: self.data.mallID,
        })
        .then(res => {
          self.getUserDeductionTypes(res.d)
        })
        .catch(() => {
          wx.showToast({ icon: "none", title: "获取车场权益失败" })
        })
    },

    getUserDeductionTypes(offlineDeduTypes) {
      const self = this
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/GetUserDeductionTypes"), {
          MallID: self.data.mallID,
        })
        .then(res => {
          let result = res.d
          if (offlineDeduTypes != null) {
            let list = [],
              offlineOrderRecords = offlineDeduTypes.OfflineOrderRecord || []
            offlineOrderRecords.forEach(type => {
              let isSelect =
                result != null &&
                result.AllowOrderRecord != null &&
                result.AllowOrderRecord.findIndex(x => x == type) > -1
              list.push({
                deductionType: type,
                deductionTypeString: offlineDeduTypes.OrderRecordName[type],
                isSelect,
              })
            })
            self.setData({
              deductionList: list,
              deduContent: offlineDeduTypes.DeduContent,
            })
          }
          self.data.getUseRights = true
          if (
            self.data.authList.length == 1 &&
            self.data.authList[0].auth == 3
          ) {
            self.getDisAuth(0)
          }
        })
        .catch(() => {
          wx.showToast({ icon: "none", title: "获取用户权益失败" })
        })
    },

    bindUserDeductionTypes() {
      const self = this
      if (self.data.loading) {
        return
      }
      let deduTypes = self.data.deductionList
        .filter(x => x.isSelect)
        .map(x => x.deductionType)
      self.setData({ loading: true })
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/BindUserDeductionTypesV3"), {
          MallID: self.data.mallID,
          AllowDeductionTypes: JSON.stringify(deduTypes),
        })
        .then(res => {
          self.setData({ loading: false })
          if (res.m == 1) {
            self.setDis()
          }
        })
    },

    selectDiscount(e) {
      let deductionList = this.data.deductionList
      let index = e.currentTarget.dataset.index
      deductionList[index].isSelect = !deductionList[index].isSelect
      this.setData({ deductionList })
    },

    unBindCarTip(e) {
      const curHandle = this
      let i = e.currentTarget.dataset.index
      curHandle.data.curBCIndex = i
      curHandle.setData({
        isShow_modal: true,
        isShowTitle_modal: false,
        content_modal: "确定解绑此车辆？",
      })
    },

    unBindCar() {
      const self = this
      if (self.data.loading) {
        return
      }
      self.setData({ loading: true })
      const { CarInputType, PlateNo } = self.data.bindCarList[
        self.data.curBCIndex
      ]
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/UnBindCar"), {
          MallID: self.data.mallID,
          CarInputType,
          PlateNo,
        })
        .then(res => {
          self.setData({ loading: false })
          if (res.m == 1) {
            self.data.authList.forEach(item => {
              if (item.isFinish == 2 && item.auth != 6 && item.auth != 3) {
                self.gotoUnauth(item.auth)
              }
            })
            self.reloadPage()
          }
        })
        .catch(res => {
          if (res.m === 1168) {
            common.showToast("此车牌号有误，请联系管理员进行解绑")
          }
          self.setData({ loading: false })
        })
    },

    gotoPayFee(e) {
      const { index } = e.currentTarget.dataset
      const { CarInputType, PlateNo } = this.data.bindCarList[index]
      util.newGoToPage(
        util.createWholeUrl(
          `/${this.data.mallID}?plate=${encodeURIComponent(
            PlateNo,
          )}&carInputType=${CarInputType}`,
        ),
        "reLaunch",
      )
    },

    gotoUnauthTap(e) {
      this.gotoUnauth(e.currentTarget.dataset.auth)
    },

    gotoUnauth(auth) {
      const curHandle = this
      switch (auth) {
        case 1:
          break
        case 2:
          curHandle.gotoWeixin(false)
          break
        case 7:
          curHandle.gotoWeixinPoint(false)
          break
        case 3:
          curHandle.showDis()
          break
        case 4:
          curHandle.unbindCMB()
          break
        case 6:
          curHandle.unbindJD()
          break
      }
    },

    unbindJD() {
      this.setData({ isShow_RDModal: true })
    },

    cancel_JD() {
      this.setData({ isShow_RDModal: false })
    },

    confirm_JD() {
      const self = this
      if (self.data.loading) {
        return
      }
      self.data.loading = true
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/GetJDPayCancelPayment"), {
          MallID: self.data.mallID,
        })
        .then(res => {
          self.data.loading = false
          if (res.m == 1 && res.d.Msg == "Y") {
            self.reloadPage()
          }
        })
        .catch(() => {
          self.data.loading = false
          wx.showToast({ icon: "none", title: "操作失败，请重新再试" })
        })
    },

    unbindCMB() {
      const self = this
      if (self.data.loading) {
        return
      }
      self.data.loading = true
      util
        .invokeAPI_Util(util.apiPrefix("/BindCar/UnBindCarCMB"), {
          MallID: self.data.mallID,
          PlateNo: self.data.bindCarList[self.data.curBCIndex].PlateNo,
        })
        .then(res => {
          self.data.loading = false
          if (res.m == 1) {
            self.reloadPage()
          }
        })
    },

    modal_confirm() {
      this.unBindCar()
      this.setData({ isShow_modal: false })
    },
    modal_cancel() {
      this.setData({ isShow_modal: false })
    },
    gotoPage(e) {
      const url = e.currentTarget.dataset.url
      if (url) util.newGoToPage(url)
    },
    reloadPage() {
      // util.newGoToPage(
      //   util.createWholeUrl(`/${self.data.mallID}/BindCar/BindCarManage`),
      //   "redirectTo",
      // )
      this.getBindCarList()
    },
  },
})
