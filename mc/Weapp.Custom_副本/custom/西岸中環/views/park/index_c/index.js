var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')
const app = getApp()
const basicData = require('../../../utils/app/basicData.js')
const auth = require('../../../utils/auth/auth.js')
const getLightUser = require('../../../utils/userInfo/lightUser.js')

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    pid: -1,// 车场id
    // minHeight: 667,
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
    IsShowKeybord: 0,// 0都不显示，1显示绑定车辆，2显示输入车牌
    dfPlateNo: '', // 京123456
    bindList: [],
    AuthChannel: 0,
    AuthChannels: [],
    defaultProvince: '',
    IsSupportNoPwdPay: false,
    isShowCardBind: false,
    isPeaceMode: false,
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

    loading: false, // 上拉加载更多的loading
    refreshLoading: false, // 下拉刷新页面的loading
    windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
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
    tabBarHeight: 250,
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
    parkMenuList: [],
    ParkIndexLogo: '',
    ParkIndexLogoHref: '',
    ParkIndexLogoTitle: '',
    ParkIndexLogoSubTitle: '',
  },
  getMenuList (pid = 0) {
    const domain = getApp().globalData.domain
    const mid = getApp().globalData.mallId

    const list = [{
      menuIconUrl: 'https://i1.mallcoo.cn/sp_mall/72oav136-b5e2-4570-9968-8c4b2dbc9c9d.png',
      menuUrl: `//${domain}a/parking/${mid}/Home/FeeDetails?pid=${pid}`,
      // menuUrl: `//${domain}a/home/${mid}/other/Comingsoon`,
      menuName: '缴费规则',
    }, {
      menuIconUrl: 'https://i1.mallcoo.cn/sp_mall/7ao9v4db-614f-4dfb-80ad-08b83bde0e5b.png',
      menuUrl: `//${domain}a/parking/${mid}/Order/List?pid=${pid}`,
      // menuUrl: `//${domain}a/home/${mid}/other/Comingsoon`,
      menuName: '缴费记录',
    }, {
      menuIconUrl: 'https://i1.mallcoo.cn/sp_mall/7eo1v28f-2044-49a0-8ae6-814439600023.png',
      menuUrl: `/${domain}a/parking/${mid}/Invoice/ApplyInvoice`,
      // menuUrl: `//${domain}a/home/${mid}/other/Comingsoon`,
      menuName: '开具发票',
    },
    //   {
    //   menuIconUrl: 'https://i1.mallcoo.cn/sp_mall/72oev6b4-fb86-45dd-b096-b720d7176442.png',
    //   // menuUrl: '',
    //   menuUrl: `//${domain}a/home/${mid}/other/Comingsoon`,
    //   menuName: '反向寻车',
    // }, {
    //   menuIconUrl: 'https://i1.mallcoo.cn/sp_mall/78o5v3dc-fe2a-45c6-a288-dfdee858387b.png',
    //   // menuUrl: '',
    //   menuUrl: `//${domain}a/home/${mid}/other/Comingsoon`,
    //   menuName: '找空车位',
    // }, {
    //   menuIconUrl: 'https://i1.mallcoo.cn/sp_mall/77o9v4e5-f923-42e7-be0b-eeb26f21aed8.png',
    //   // menuUrl: '',
    //   menuUrl: `//${domain}a/home/${mid}/other/Comingsoon`,
    //   menuName: '充电桩收费',
    // }
    ]
    return list
  },
  handleChooseWxPlate (e) {
    this.setData({
      dfPlateNo: e.detail.plateNumber,
    })
  },
  tokenInvalid (e) {
    console.log('tokenInvalid', e)
    this.LoginChange()
  },
  LoginChange () {
    let curHandle = this
    let token = common.getAuthToken()
    curHandle.setData({
      IsLogin: !(token == undefined || token == null || String.prototype.trim.call(token) === ''),
    })
    curHandle._switchPark()
  },
  initList: function () {
    this.setData({
      refreshLoading: true,
    })
    this._pullRefresh()
    setTimeout(() => {
      this.setData({
        // list: [],
        refreshLoading: false,
      })
      // this.getlist()
    }, 1000)
  },
  async userHelp () {
    try {
      await basicData.getMiniOpenIdSync()
      await auth.AcceptMNPTokenSync(this)
      await getLightUser.getLigthUIDSync()
    } catch (ex) {
      console.log('--------------------getLigthUIDSync')
      console.log(ex)
    }
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: async function (options) {
    // 处理token过期
    this.hooks.tokenInvalid = this.tokenInvalid

    const curHandle = this
    curHandle.setData({
      mallID: getApp().globalData.mallId,
      pid: options.pid || curHandle.data.pidD,
      topValueCalc: (parseFloat(curHandle.data.topPx || 0) + 12),
      oMCOpendID: options.MCOpendID || '',
      isPeaceMode: options.mode === 'peace',
    })
    if (curHandle.data.pid == 'undefined') {
      curHandle.data.pid = curHandle.data.pidD
    }
    console.log('onLoad_options', options)
    console.log('onLoad', curHandle.data)
    // curHandle._getData();
    this.getMallCard()
  },

  getTabBarDomInfo (e) {
    this.setData({
      tabBarHeight: e.detail.bottom,
    })
  },

  _getData () {
    const curHandle = this
    // 获取车场下拉
    util.invokeAPI_Util(util.apiPrefix('/Park/IndexList'), {
      mallID: curHandle.data.mallID,
    }).then((res) => {
      // console.log(res);
      if (res != null && res.d != null && res.m == 1) {
        let pl = res.d; console.log(pl)
        // curHandle.setData({
        //   parklist: pl
        // });
        pl.forEach((item, index, array) => {
          if (curHandle.data.pid == curHandle.data.pidD) {
            curHandle.data.pid = array[0].ID
            curHandle.setData({
              pid: array[0].ID,
              parkIndex: 0,
              lx_parkIndex: 0,
              IsHideVacancy: array[0].IsHideVacancy || false,
              RemainCount: array[0].RemainCount || 0,
              headTitle: util.toNullTrim(array[0].MallName),
              parkMenuList: curHandle.getMenuList(pl[0].ID),
            })
            wx.setNavigationBarTitle({
              title: util.toNullTrim(array[0].MallName),
            })
          } else {
            if (item.ID == curHandle.data.pid) {
              curHandle.setData({
                parkIndex: index,
                lx_parkIndex: index,
                IsHideVacancy: item.IsHideVacancy,
                RemainCount: item.RemainCount,
                headTitle: util.toNullTrim(item.MallName),
                parkMenuList: curHandle.getMenuList(item.ID),
              })
              wx.setNavigationBarTitle({
                title: util.toNullTrim(item.MallName),
              })
            }
          }
          item.name = item.ParkName
        })
        if (curHandle.data.pid == curHandle.data.pidD) {
          curHandle.data.pid = pl[0].ID
          curHandle.setData({
            pid: pl[0].ID,
            parkIndex: 0,
            lx_parkIndex: 0,
            IsHideVacancy: pl[0].IsHideVacancy,
            RemainCount: pl[0].RemainCount,
            headTitle: util.toNullTrim(pl[0].MallName),
            parkMenuList: curHandle.getMenuList(pl[0].ID),
          })
          wx.setNavigationBarTitle({
            title: util.toNullTrim(pl[0].MallName),
          })
        }
        curHandle.setData({
          parklist: pl,
        })
        curHandle.interfaceStatus()
        curHandle._switchPark()
      }
    }
    ).catch((res) => {
      console.log('res2', res)
    })
  },
  _switchPark () {
    const curHandle = this
    this.setData({
      isUseHM: false,
      carInputType: 0,
    })
    // 切换车场获取信息
    util.invokeAPI_Util(util.apiPrefix('/Park/SwitchPark'), {
      MallID: curHandle.data.mallID,
      PID: curHandle.data.pid,
      UID: curHandle.data.IsLogin ? curHandle.uid : 0,
      OpenID: curHandle.data.openid,
      UUID: common.getLigthUID(),
    }, {
      successCallback: function (res) {
        console.log('_switchPark_Suc_Handle', res)
        curHandle._switchPark_Suc_Handle(res)
      },
      errorCallback: function (res) {

      },
    })
  },
  _switchPark_Suc_Handle (res) {
    const curHandle = this
    if (res.m == 1) {
      let data = res.d; console.log(data)
      if (curHandle.data.env) {
        if (data.IsSupportNoPwdPay && (data.AuthChannels != null && data.AuthChannels.length > 0 && (util.inArray(data.AuthChannels, 2) || util.inArray(data.AuthChannels, 7)))) {
          let mCOpendID = common.getCookie(curHandle.data.mFwsName) || curHandle.data.oMCOpendID || ''
          if (mCOpendID == '') {
            let curpage = util.getCurentPageUrlWithArgs()
            let mFWS = `${curHandle.data.mDomain}/${getApp().globalData.mallId}${curHandle.data.mFWS}${encodeURIComponent(curpage)}`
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
      let parkList = (data.PlateNoList != null && data.PlateNoList.length > 1 ? data.PlateNoList.slice(1, 4) : []),
        dfPlateNo = (data.PlateNoList != null && data.PlateNoList.length > 0 && data.PlateNoList.slice(0, 1)[0]) || data.DefaultProvince || curHandle.data.dProvice, bindList = (!(data.IsSupportNoPwdPay && data.AuthChannels != null && data.AuthChannels.length > 0) ? data.CarList : data.CarList.filter(i => { return i.CarStatus == 1 })),
        IsShowKeybord = !(bindList != null && bindList.length > 0) ? 2 : 1,
        AuthChannel = (data.AuthChannels != null && data.AuthChannels.length > 0 && data.AuthChannels[0]), defaultProvince = data.DefaultProvince || curHandle.data.dProvice
      let AuthChannelsTemp = data.AuthChannels || []
      // 去除3权益抵扣
      let indexTemp = AuthChannelsTemp.indexOf(3)
      if (indexTemp > -1) {
        AuthChannelsTemp.splice(indexTemp, 1)
      }
      curHandle.data.CarLocationUrl = data.CarLocationUrl || ''
      curHandle.setData({
        // ParkIndexLogo: (data.ParkIndexLogo != '' ? common.formatImgUrl(data.ParkIndexLogo, 750, 420, 3, 80, '_raw') : 'https://i1.mallcoo.cn/mc/6673o81f-4c1e-4023-8020-c2ba584fd4d4_800x1_3_0_0.png'),
        // ParkIndexLogoHref: data.ParkIndexLogoHref || '',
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
      // curHandle._getCarSpace();
      // curHandle._getPayFee();
    }

  },
  getMallCard: function() {
    let self = this
    common.invokeAPI(
      `${getApp().globalData.domain}/api/custom/Common/GetUserAndMallCard`,
      {
        MallID: getApp().globalData.mallId,
      },
      {
        successCallback: function(res) {
          let cardLevel = res.m == 1 && res.d ? res.d.CardLevel : null
          self.getCustomIndexLogo(cardLevel)
        },
        errorCallback: function(res) {
          self.getCustomIndexLogo()
        },
      }
    )
  },
  //  定制站点自定义的头图
  getCustomIndexLogo (cardLevel) {
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, {
      MallID: this.data.mallID,
      templateName: '车场首页banner',
    }, {
      successCallback: (res) => {
        if (res.m === 1 && res.d.bizCode === 1 && res.d.data) {
          const module = res.d.data.find(item => item.moduleId === 'module1')
          const item = module.elementList[0]
          const imgUrl = item.property.parkIndexLogo.value
          const title = item.property.title.value
          const subTitle = item.property.subTitle.value
          const linkUrl = item.linkConfig.url
          let levelList = res.d.data.find(f => f.name == '等级图标')?.elementList
          levelList?.forEach(ele => {
            ele.property.icon.value = common.formatImgUrl(ele.property.icon.value, 40, 40, 0, 80, '_raw')
          })
          let iconList = res.d.data.find(f => f.name == 'icon')?.elementList
          iconList?.forEach(ele => {
            ele.property.icon.value = common.formatImgUrl(ele.property.icon.value, 200, 200, 0, 80, '_raw')
            if (ele.property.module2ele1.value == '1' && cardLevel) {
              //等级限制
              let level = ele.property.module2ele3.value.split(',')[0]
              if (Number(cardLevel) < Number(level)) {
                ele.icon = levelList.find(f => f.property.levelID.value == level).property.icon.value
              }
            }
          })
          this.setData({
            ParkIndexLogo: imgUrl ? common.formatImgUrl(imgUrl, 677, 353, 3, 80, '_raw') : 'https://i1.mallcoo.cn/mc/6673o81f-4c1e-4023-8020-c2ba584fd4d4_800x1_3_0_0.png',
            ParkIndexLogoHref: linkUrl || '',
            ParkIndexLogoTitle: title || '',
            ParkIndexLogoSubTitle: subTitle || '',
            iconList
          })
        }
      },
      errorCallback: (res) => { },
    })
  },
  openUrl(e) {
    let item = e.currentTarget.dataset.item;
    if(!item.icon && item.linkConfig?.url) {
      common.goRoutePage(item.linkConfig.url);
    }
  },
  _getBindCarInfo () {
    const curHandle = this
    let bindList = curHandle.data.bindList
    bindList.forEach(function (item, index) {
      if (item.CarStatus == 1) {
        curHandle._getCarSpace(index, item.PlateNo)
        curHandle._getPayFee(index, item.PlateNo, item.ParkID)
      }
    })
  },
  bind_carSpace (e) {
    const curHandle = this
    if (curHandle.data.CarLocationUrl == '') {
      return
    }
    let dataset = e.currentTarget.dataset, plateno = dataset.plateno, url = curHandle.data.CarLocationUrl
    url = url.replace('{0}', plateno)
    util.newGoToPage(url)
    console.log('url', url)
  },
  _getCarSpace (curIndex, plateNo) {
    const curHandle = this
    if (!curHandle.data.IsShowParkLocation) {
      return
    }
    let bindList = curHandle.data.bindList
    // 车辆车位信息
    util.invokeAPI_Util(util.apiPrefix('/Park/GetCarLocationNotCheck'), {
      MallID: curHandle.data.mallID,
      ParkID: curHandle.data.pid,
      PlateNo: plateNo,
      pageIndex: 1,
      pageSize: 1,
    }, {
      successCallback: function (res) {
        console.log('车辆车位信息', res)
        if (res != null && res.d != null && res.d.length > 0 && res.m == 1) {
          var data = res.d[0]
          if (data.SpaceNo != null && data.SpaceNo != '') {
            let sText = `${util.toNullTrim(data.FloorName)} ${util.toNullTrim(data.Area)} ${util.toNullTrim(data.SpaceNo)}`
            bindList[curIndex].CarSpace = sText
            bindList[curIndex].IsShowCarSpace = true
            curHandle.setData({
              bindList: bindList,
            })
          }
        }
      },
      errorCallback: function (res) {

      },
    })
  },
  _getPayFee (curIndex, plateNo, parkID) {
    const curHandle = this
    let bindList = curHandle.data.bindList
    // 车辆车费信息
    util.invokeAPI_Util(util.apiPrefix('/ParkFee/GetOnlyFee'), {
      MallID: curHandle.data.mallID,
      ParkID: parkID,
      PlateNo: plateNo,
    }, {
      successCallback: function (res) {
        // console.log(res);
        if (res != null && res.d != null && res.m == 1) {
          var data = res.d
          let ParkingTotalFee = util.priceToYuan(data.ParkingTotalFee),
            Minute = util.revert(data.ParkingMinutes)
          bindList[curIndex].Price = ParkingTotalFee
          bindList[curIndex].Minutes = Minute
          bindList[curIndex].IsShowPrice = true
          curHandle.setData({
            bindList: bindList,
          })

        }
      },
      errorCallback: function (res) {

      },
    })
  },
  bindPickerChange (e) {
    this.setData({
      pid: this.data.parklist[e.detail.value].ID,
      parkMenuList: curHandle.getMenuList(this.data.parklist[e.detail.value].ID),
      parkIndex: e.detail.value,
      lx_parkIndex: e.detail.value,
      RemainCount: this.data.parklist[e.detail.value].RemainCount,
      IsHideVacancy: this.data.parklist[e.detail.value].IsHideVacancy,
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
      MallID: getApp().globalData.mallId,
      UUID: common.getLigthUID(),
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
      // 防止windowHeight取值异常，导致scroll-view高度计算失败，导致键盘被裁切
      try {
        const res = wx.getSystemInfoSync()
        const windowHeight = res.windowHeight
        const statusBarHeight = res.statusBarHeight
        this.setData({
          windowHeight: windowHeight - statusBarHeight - 44,
        })
      } catch(e) {}
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: async function () {
    // 用户中心提供获取uuid
    if (!common.isLogin()) {
      this.setData({
        showLoginLoading: true,
      })
    }

    try {
      await basicData.getMiniOpenIdSync()
      try {
        await auth.AcceptMNPTokenSync(this)
        this.setData({
          showSystemError: false,
        })
      } catch (ex) {
        this.setData({
          showSystemError: true,
        })
      }
      await getLightUser.getLigthUIDSync()
    } catch (ex) { }

    this.setData({
      showLoginLoading: false,
      isUseHM: false,
      carInputType: 0,
    })

    this.getUUID()
    const curHandle = this
    let token = common.getAuthToken()

    this.data.openid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || ''
    curHandle.setData({
      mallID: getApp().globalData.mallId,
      isBtnDisWrapShow: false,
      IsShowKeybordD: false,
      IsLogin: !(token == undefined || token == null || String.prototype.trim.call(token) === ''),
    })
    curHandle._getData()
    console.log('curHandle.data.minHeight', curHandle.data.minHeight, curHandle.data.isIphoneX)
    wx.getSystemInfo({
      success: function (res) {
        // console.log(res);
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
    this._pullRefresh()
  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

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
    // this.setData({
    //   parkIndex: 0,
    //   //parklist: [],
    //   isDisable: true,
    //   plateNo: "",
    //   //IsLogin: false,
    //   IsHideVacancy: true,
    //   RemainCount: 0,
    //   pid: -1,
    //   //plateList: [],
    //   //IsShowKeybord: 0,
    //   //bindList: [],
    //   AuthChannel: 0,
    //   AuthChannels: [],
    //   defaultProvince: '',
    //   IsSupportNoPwdPay: false,
    //   isShowCardBind: false,
    //   isShow_WXModal: false,
    //   Interval: 0,
    //   curCount: 1,
    //   lx_parkIndex: -1,
    //   isShow_LX: false,
    //   lx_title: "",
    //   nowNum: 0,
    //   totalNum: 0,
    //   hasFee: false,
    //   isSeach: false,
    //   dfPlateNo: '',
    //   firstMessage: ''
    // });
    // this._getData();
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
    let plateNo = e.detail.plateNo, isDisabled = e.detail.isDisabled
    this.setData({
      plateNo: plateNo,
      isDisable: isDisabled,
      ['_btn_sadata_payFee.plate_no']: plateNo,
      ['_btn_sadata_wx_JXJF.plate_no']: plateNo,
    })
  },
  onPageScroll (e) {
  },
  payFee (e) {
    if (this.data.isDisable || this.data.isBtnDisWrapShow) {
      return
    }
    // 关闭键盘
    this.parkkeyborder.hidePanel_N()
    if (this.data.isShowCardBind && (this.data.IsLogin && this.uid > 0) && !(this.isBindCarNo()) && this.data.IsSupportNoPwdPay
      && (util.inArray(this.data.AuthChannels, 2) || util.inArray(this.data.AuthChannels, 7)) && !this.data.isPeaceMode) {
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
    const plate = this.data.plateNoHM.replace(/[^a-zA-Z0-9]/g, '').toUpperCase().slice(0, 10) // 港澳车牌数字+大写字母，最多10位
    if (plate) {
      this.setData({
        ['_btn_sadata_payFee.plate_no']: plate,
      })
      this.GoToFee(plate)
    } else {
      common.showToast('车牌号输入有误')
    }
  },
  GoToFee (plate) {
    const curHandle = this
    if (curHandle.data.parklist.length == 1) {
      curHandle.setData({
        isBtnDisWrapShow: true,
      })
      let url = util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/FeeDetails?pid=${curHandle.data.parklist[0].ID}&plate=${encodeURIComponent(plate)}&barcode=&carInputType=${curHandle.data.carInputType}`)
      util.newGoToPage(url)
      return
    } else {
      curHandle._LXHandle(plate)
      curHandle._LX_GetParkFee(plate)// 开启轮询
      curHandle._cancelTask()// 轮询结果检测
    }
  },
  _LX_GetParkFee (plate) {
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
      // console.log(curHandle.data);
      if (!curHandle.data.hasFee && !curHandle.data.isSeach) {

        if (curHandle.data.curCount > curHandle.data.parklist.length) {
          clearInterval(curHandle.data.Interval)
          // 有超时的去超时车场，没有超时的去错误页
          console.log('有超时的去超时车场，没有超时的去错误页')

          if (curHandle.data.delayParkIndex > -1) {// 有超时的park时候
            let url = util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/FeeDetails?pid=${curHandle.data.parklist[curHandle.data.delayParkIndex].ID}&plate=${encodeURIComponent(plate)}&barcode=&carInputType=${curHandle.data.carInputType}`)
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
          let url = util.createWholeUrl(`/${curHandle.data.mallID}/Error/Error?pid=${curHandle.data.parklist[curHandle.data.parkIndex].ID}&msg=${encodeURIComponent(curParkName + msg)}`)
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
        let url = util.createWholeUrl(`/${curHandle.data.mallID}/ParkFee/FeeDetails?pid=${parkID}&plate=${encodeURIComponent(plate)}&barcode=&carInputType=${curHandle.data.carInputType}`)
        util.newGoToPage(url)
        // wx.navigateTo({
        //   url: '../ParkFee/FeeDetails/FeeDetails',
        // })
        return
      }
    }, 100)
  },
  GetParkFee (plate) {
    const curHandle = this
    curHandle.data.isSeach = true
    let parkid = curHandle.data.parklist[curHandle.data.lx_parkIndex].ID
    // 车辆车费信息
    curHandle.data.intervalTask = util.invokeAPI_Task(util.apiPrefix('/ParkFee/GetParkFeeV3'), {
      MallID: curHandle.data.mallID,
      ParkID: parkid,
      PlateNo: plate,
    }, {
      successCallback: function (res) {
        if (res != null && res.data != null && res.data.d != null) {
          if (res.data.m == 1) {
            curHandle.data.hasFee = true
          } else {
            curHandle.data.hasFee = false
            curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
          }
          curHandle.data.curCount++
          curHandle.data.isSeach = false
        } else {
          curHandle.data.hasFee = false
          curHandle.data.curCount++
          curHandle.data.isSeach = false
          curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
        }
      },
      errorCallback: function (res) {
        // console.log("err", res);
        if (res.errMsg.indexOf('abort') > -1) {
          curHandle.data.delayParkIndex = curHandle.data.lx_parkIndex
        }
        curHandle.data.hasFee = false
        curHandle.data.curCount++
        curHandle.data.isSeach = false
        curHandle.data.lx_parkIndex = (curHandle.data.lx_parkIndex + 1) % curHandle.data.parklist.length
      },
    })
  },
  _LXHandle (plate) {
    const curHandle = this
    let item = curHandle.data.parklist[curHandle.data.lx_parkIndex]
    // console.log(item);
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
  lx_Cancel (e) {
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
  wx_LJKQ (e) {
    common.saAddEventArg(this.data._btn_sadata_wx_LJKQ)
    this._setWXModal(false)
    let url = util.createWholeUrl(`/${this.data.mallID}/BindCar/AddBindCar?plate=${encodeURIComponent(this.data.plateNo)}`)
    util.newGoToPage(url)
  },
  wx_JXJF (e) {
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
  delPlate (e) {
    const curHandle = this
    var postData = {
      MallID: curHandle.data.mallID,
      ParkID: curHandle.data.pid,
      UID: curHandle.data.IsLogin ? curHandle.uid : 0,
      OpenID: curHandle.data.openid,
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
      errorCallback: function (res) { },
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
  interfaceStatus (parkid) {
    const curHandle = this
    let postDataI = {
      MallID: curHandle.data.mallID,
      parkid: curHandle.data.pid,
    }
    util.invokeAPI_Util(util.apiPrefix('/Park/GetInterfaceStatus'), postDataI).then(res => {
      console.log('GetInterfaceStatus', res)
      if (res != null && res.d != null && res.d.isNormal) {
        return
      }
      let title = '暂无法提供停车缴费服务'
      let str = '请至停车场现场缴费，或咨询商场服务台。<br/><div style=\'color:#999;font-size:14px;margin-top:15px;\'>(停车场缴费接口异常)</div>'
      curHandle.setData({
        isShow_RDModal: true,
        isShowPhone: false,
        parkTel: util.toNullTrim(res.d.parkTel),
      })
    })
  },
  cancel_RD (e) {
    const curHandle = this
    curHandle.setData({
      isShow_RDModal: false,
      isShowPhone: false,
    })
    common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
  },
  confirm_RD (e) {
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
  closePhoneBox (e) {
    this.setData({
      isShow_RDModal: true,
      isShowPhone: false,
    })
  },
  // gotoLogin(e) {
  //   setTimeout(function () {
  //     common.goAuthPage();
  //   }, 300);
  // },
  getLoginStatus () {
    let token = common.getAuthToken()
    let uid = common.getUid()
    if (token) {
      this.setData({
        IsLogin: true,
        uid: uid,
      })
    }
    else {
      this.setData({
        IsLogin: false,
        uid: 0,
      })
    }
  },
  pickTap (e) {
    const curHandle = this
    curHandle.changePickView(!curHandle.data.pickIsShow)
  },
  changePickView (isShow) {
    if (this.data.isPickNow) {
      return
    }
    console.log(3, isShow)
    this.data.isPickNow = true
    this.setData({
      pickIsShow: isShow,
    })
    this.data.isPickNow = false
  },
  clCB (e) {
    console.log(2)
    this.changePickView(false)
  },
  cfCB (e) {
    const pickItem = e.detail.pickItem, indexVal = e.detail.indexVal
    this.changePickView(false)
    console.log('pickItem', pickItem)

    this.setData({
      pid: pickItem.ID,
      curHandle: this.getMenuList(pickItem.ID),
      parkIndex: indexVal,
      lx_parkIndex: indexVal,
      RemainCount: pickItem.RemainCount,
      IsHideVacancy: pickItem.IsHideVacancy,
    })
    this._switchPark()
  },
  handleSwitchRegion () {
    this.setData({
      isUseHM: !this.data.isUseHM,
    }, () => {
      if (this.data.isUseHM) {
        this.data.carInputType = 1
        if (this.data.keyboardStyle) {
          this._hideEvent()
        }
        this.getCommonPlates()
      } else {
        this.data.carInputType = 0
      }
    })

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
      MallID: getApp().globalData.mallId,
      OpenId: this.data.oMCOpendID,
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
        this.setData({
          plateListHM: data.PlateNoList?.length ? data.PlateNoList.slice(0, 2) : [],
          isDisableHM: !this.data.plateNoHM,
        }, () => {
          this.getCursorSpacingHM()
        })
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
    return new Promise((resolve) => {
      const dom = _this ? wx.createSelectorQuery().in(_this) : wx.createSelectorQuery()
      dom
        .select(ele)
        .boundingClientRect((res) => {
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
}))
