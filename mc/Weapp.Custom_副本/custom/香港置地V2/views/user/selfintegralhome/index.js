const { formatNonZeroMoney } = require('../../../extra/extraUtils/money')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const { getGiftIdentityStatus, getExcludedGiftLabels } = require('./identity')
import { getDynamicMallCard } from '../../../extra/apis/user'
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'

const BillTypeEnum = [
  { label: '支付渠道账单', value: 1 },
  { label: '点菜单', value: 2 },
  { label: '发票', value: 3 },
  { label: '非票据', value: 4 },
  { label: '结账单', value: 5 },
  { label: '客用单', value: 6 },
  { label: '签购单', value: 7 },
  { label: '消费清单', value: 8 },
  { label: '预结单', value: 9 },
  { label: '手写收据', value: 10 },
  { label: '外卖单', value: 11 },
]

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    scanType: -1, //积分方式 1拍照 2扫码 3全部
    mallCardData: {}, //会员卡数据
    cardLevel: 0, //会员卡等级（wbc-user-avatar 徽标）
    consumeConfigData: {}, //扫码积分配置数据
    mybonusUrl: '', //我的积分url
    applyRecordUrl: '', //拍照记录
    isNotMember: true, //判断是否开卡
    mpdata: {},
    isOpenInvoiceDiscern: false, //是否支持小票ai识别
    isInvoiceAutomaticPass: false, //是否自动审核通过
    regeneratorRuntime: require('../../../lib/runtime'),
    subscribeMessageConfig: [
      {
        msgkey: 500,
        template: null,
      },
    ],
    currentPageBtnType: 1, // 当前选中按钮 1 拍照 2 扫码
    applyRecordUrlOcr: '',
    selfintegralGuideUrlOcr: '',
    maxnum: 1,
    resFiles: [],
    MallName: '',
    Photo: '',
    scanPointsRule: '',
    whiteBills: [],
    enableDoubleConfirm: false,
    enableBonusRule: false,
    customerService: {},
    showConfigRules: false,
    showScanDialog: false,
    showQrErrDialog: false, //非本商场域名二维码识别失败弹框
    scanDialogStyle: '', //扫码弹框避让胶囊按钮的动态内边距
    scanImgHeight: '', //扫码弹框范例图预留高度（按真实宽高比计算，图片加载完成后不再撑大弹框）
    giftListUrl: '', //热门推荐更多跳转链接
    giftitems: [], //热门推荐礼品列表
    giftPageIndex: 1, //热门推荐当前页码
    giftPageSize: 10, //热门推荐每页条数
    giftLoading: false, //热门推荐是否加载中
    giftOver: false, //热门推荐是否已加载全部
    giftLoadText: '', //热门推荐底部文案（加载中/以上为全部）
    dateNow: 0, //服务器当前时间
    timeDiff: 0, //服务器当前时间与手机当前时间差
    intervalStarted: false, //倒计时定时器是否开启
    setTimeInterval: '', //倒计时定时器
    isShowCountdown: false, //是否开启倒计时
    unconsciousPointsUrl: '', //无感积分授权页
    banners: [], //首页 Banner（CMS 配置「Self service points/bannerList」）
    iconList: [], //功能入口（CMS 配置「Self service points/iconList」）
    ericConfig: {
      enableElectronicBill: false,
      enableElectronicBillIntercept: false,
      electronicBillInterceptSubmitContent: '',
      electronicBillInterceptOnlyRemindContent: '',
      electronicBillRule: '',
      imageUploadMode: '',
      multiPicRuleType: '',
      multiPicFixedCount: 0,
      multiPicMinCount: 0,
      multiPicMaxCount: 0,
      userInputFields: [],
    },
  },

  getdata: function () {
    let self = this
    //需要兼容之前的  如果不传参数  就直接从后台取数
    if (self.data.scanType <= 0) {
      common.invokeAPI(`${api.ApiRootUrl_User}User/GetSelfIntegralGuide`, {
        MallID: getApp().globalData.mallId,
      }, {
        successCallback: function (res) {
          var scanType
          if (res.m == 1) {
            if (res.d.IsScanBonus && res.d.IsPhotoBonus) {
              scanType = 3
            } else if (res.d.IsScanBonus) {
              scanType = 2
            } else if (res.d.IsPhotoBonus) {
              scanType = 1
            }
          } else {
            scanType = 3
          }
          self.setData({
            scanType: scanType,
            mpdata: res.d,
          })
        },
      })
    }
    //页面元素赋值获取会员信息
    self.getMallCard()

    //扫码积分配置
    self.getConsumeConfig()
    //我的积分跳转到积分详情
    var mybonusUrl = `${self.domain}a/user/${getApp().globalData.mallId}/Point/List`
    //跳转到拍照申请记录
    var applyRecordUrl = `${self.domain}a/user/${getApp().globalData.mallId}/ApplyRecord`
    //跳转到积分指南
    var selfintegralGuideUrl = `${self.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`
    self.setData({
      mybonusUrl: mybonusUrl,
      applyRecordUrl: applyRecordUrl,
      applyRecordUrlOcr: `${applyRecordUrl}?ocr=1`,
      selfintegralGuideUrl: selfintegralGuideUrl,
      // selfintegralGuideUrlOcr: `${selfintegralGuideUrl}?ocr=2`, //新版积分规则
      giftListUrl: `${self.domain}a/gift/${getApp().globalData.mallId}`,
      unconsciousPointsUrl: `${self.domain}a/user/${getApp().globalData.mallId}/unconsciouspoints`,
    })

    common.invokeAPI(
      `${getApp().globalData.domain}api/photobonus/config/mall`,
      {
        mallId: getApp().globalData.mallId,
      },
      {
        successCallback (res) {
          if (res?.d?.data) {
            const {
              whiteBillTypeList,
              enableDoubleConfirm,
              enableBonusRule,
              customerServicePhoneCheck,
              customerServiceType,
              customerServicePhone,
              onlineCustomerService,
              enableElectronicBill,
              enableElectronicBillIntercept,
              electronicBillInterceptSubmitContent,
              electronicBillInterceptOnlyRemindContent,
              electronicBillRule,
              imageUploadMode,
              multiPicRuleType,
              multiPicFixedCount,
              multiPicMinCount,
              multiPicMaxCount,
              userInputFields,
            } = res.d.data
            const whiteBills = whiteBillTypeList?.length ? whiteBillTypeList.map(m => BillTypeEnum.find(n => n.value == m)?.label) : []
            self.setData({
              whiteBills,
              enableDoubleConfirm,
              enableBonusRule,
              customerService: {
                customerServicePhoneCheck,
                customerServiceType,
                customerServicePhone,
                onlineCustomerService,
              },
              ericConfig: {
                enableElectronicBill,
                enableElectronicBillIntercept,
                electronicBillInterceptSubmitContent,
                electronicBillInterceptOnlyRemindContent,
                electronicBillRule,
                imageUploadMode,
                multiPicRuleType,
                multiPicFixedCount,
                multiPicMinCount,
                multiPicMaxCount,
                userInputFields,
              },
            })
            setTimeout(() => {
              self.setData({ showConfigRules: true })
            }, 200)
          }
        },
        errorCallback (res) {
          //
        },
      }
    )
  },

  //扫码弹框范例图：提前下载进缓存并取真实宽高比，弹框打开时图片秒出且高度稳定
  preloadScanImg: function () {
    wx.getImageInfo({
      src: 'https://i1.mallcoo.cn/sp_mall/75s3j852-cdd3-4998-8c71-28074b593e29.png',
      success: (res) => {
        //与样式 .sih-scan-dialog__image 的 597rpx 宽保持一致，按真实宽高比换算高度
        const height = Math.round(597 * res.height / res.width)
        this.setData({ scanImgHeight: `${height}rpx` })
      },
    })
  },

  scanCode: function () {
    let self = this
    if (self.data.isNotMember) {
      return
    }
    self.setData({
      showScanDialog: true,
    })
  },

  closeScanDialog: function () {
    this.setData({
      showScanDialog: false,
    })
  },

  confirmScanDialog: function () {
    let self = this
    if (self.data.isNotMember) {
      return
    }
    self.setData({
      showScanDialog: false,
    })
    common.scanQRCode(function (res) {
      const domain = getApp().globalData.domain || ''
      if (!res.result || res.result.indexOf(domain) === -1) {
        self.setData({ showQrErrDialog: true })
        return
      }
      common.checkIntegral(res.result, common)
    })
  },

  rescanQRCode: function () {
    let self = this
    if (self.data.isNotMember) {
      return
    }
    self.setData({ showQrErrDialog: false })
    common.scanQRCode(function (res) {
      const domain = getApp().globalData.domain || ''
      if (!res.result || res.result.indexOf(domain) === -1) {
        self.setData({ showQrErrDialog: true })
        return
      }
      common.checkIntegral(res.result, common)
    })
  },

  gotoHomePageFromQrErr: function () {
    this.setData({ showQrErrDialog: false })
    // common.goHomePage()
  },

  //拍照积分
  cameraBtnclick: common.throttle(async function () {
    let self = this
    if (self.data.isNotMember) {
      return
    }
    if (self.data.mpdata.IsOpenInvoiceDiscern && self.data.isInvoiceAutomaticPass) {
      self.setData({
        isOpenInvoiceDiscern: self.data.mpdata.IsOpenInvoiceDiscern,
      })
      self.selectComponent('#aiCamera').takealum()
    } else {
      await self.requestSubscribeMessageByMsgkey(500)
      wx.chooseImage({
        count: self.data.maxnum,
        sourceType: ['album', 'camera'],
        success: async function (res) {
          wx.showLoading({
            title: '上传中...',
          })
          let resFiles = []
          for (let i = 0, len = res.tempFiles.length; i < len; i++) {
            try {
              let wxFilePath = await self.getCompressWxImage(res.tempFiles[i])
              try {
                let resFile = await common.getUploadImageData(wxFilePath)
                if (resFile) {
                  resFiles.push(resFile)
                }
                wx.showLoading({
                  title: '上传中...',
                })
              } catch (e) {}
            } catch (e) {
              return
            }
          }
          self.isUploadUserInfo(resFiles[0])
          self.setData({ resFiles })
        },
        fail: function (res) {
          if (res.errMsg.search('fail cancel') == -1) {
            common.showToast(`图片选取失败 ：${res.errMsg}`)
          }
        },
      })
    }
  }, 3000),

  getCompressWxImage: function (file) {
    let qlt = 0
    return new Promise((resolve, reject) => {
      if (file.size <= 1024 * 500) {
        qlt = 100
      } else if (file.size <= 1024 * 1024) {
        qlt = 80
      } else if (file.size <= 1024 * 1024 * 2) {
        qlt = 50
      } else if (file.size <= 1024 * 1024 * 3) {
        qlt = 40
      } else if (file.size <= 1024 * 1024 * 5) {
        qlt = 30
      } else {
        qlt = 20
      }
      wx.compressImage({
        src: file.path,
        quality: qlt,
        success: (res) => {
          resolve(res.tempFilePath)
        },
        fail: () => {
          reject()
        },
      })
    })
  },

  isUploadUserInfo: function (res1) {
    let self = this
    var imageUrl = res1.filePath
    var bonusImgList = []
    bonusImgList.push(imageUrl)
    common.invokeAPI(`${api.ApiRootUrl_User}user/IsUploadUserInfo`, {
      MallID: getApp().globalData.mallId,
    }, {
      successCallback: function (res2) {
        wx.hideLoading()
        if (res2.m == 1) {
          if (res2.d) { // 跳转到用户资料页面
            wx.hideLoading()
            common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/UserInfoSubmit?scanType=${self.data.scanType}&PosTicketPhoto=${imageUrl}&resFiles=${encodeURIComponent(self.data.resFiles.map(m => m.filePath))}`)
          } else { // 直接返回成功
            wx.showLoading()
            common.invokeAPI(`${api.ApiRootUrl_User}user/RegisterPosTicket`, {
              MallID: getApp().globalData.mallId,
              PosTicketPhotoList: bonusImgList,
            }, {
              successCallback: function (res) {
                wx.hideLoading()
                if (res.m == 1) {
                  common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/SelfIntegralOK?scanType=${self.data.scanType}`)
                }
              },
              errorCallback: function (res) {
                //如果没有会员卡的话，就跳转到开卡页面
                if (res.m == 403) {
                  self.gotoOBC()
                } else {
                  common.showToast(common.errMsg(res.e))
                }
              },
            })
          }
        }
      },
      errorCallback: function (res) {
        wx.hideLoading()
      },
    })
  },

  gotoOBC: function (message) {
    let self = this
    let localurl = `${self.domain}a/user/${getApp().globalData.mallId}/selfintegral`
    var url = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(localurl)}`
    common.goRoutePage(url, 'reLaunch')
  },

  //扫码积分配置
  getConsumeConfig: function () {
    let self = this
    common.invokeAPI(`${api.ApiRootUrl_User}user/GetConsumeConfig`, {
      MallID: getApp().globalData.mallId,
    }, {
      successCallback: function (res) {
        if (!common.isNullOrEmpty(res.d)) {
          var data = res.d
          if (!common.isNullOrEmpty(res.d.ConsumeDesc)) {
            data.ConsumeDesc = data.ConsumeDesc
          } else {
            data.ConsumeDesc = ''
          }
          //跳转到积分指南
          var selfintegralGuideUrl = `${self.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`
          var nomorlDes = `不知如何${getApp().globalData.jifen}？看看`
          var lightDes = `自助${getApp().globalData.jifen}指南`
          if (!common.isNullOrEmpty(res.d.ConsumeCenterDesc)) {
            var desc = res.d.ConsumeCenterDesc
            var subDesc = desc.substring(desc.indexOf('{') + 1, desc.lastIndexOf('}'))
            if (common.isNullOrEmpty(res.d.ConsumeCenterDescURL) || desc.indexOf('{') == -1 || desc.lastIndexOf('}') == -1 || subDesc == '' || subDesc.replace(/{/g, '').replace(/}/g, '') == '') {
              desc = desc.replace(/{/g, '').replace(/}/g, '')
              nomorlDes = desc
              lightDes = ''
              selfintegralGuideUrl = ''
            } else {
              var strDesc = subDesc.replace(/{/g, '').replace(/}/g, '')
              lightDes = strDesc
              nomorlDes = desc.substring(0, desc.indexOf('{'))
              selfintegralGuideUrl = res.d.ConsumeCenterDescURL
            }
          }
          data.nomorlDes = nomorlDes
          data.lightDes = lightDes
          data.url = selfintegralGuideUrl
          self.setData({
            consumeConfigData: data,
            selfintegralGuideUrlOcr: selfintegralGuideUrl,
          })
        }
      },
    })
  },

  getMallCard: function () {
    let self = this
    wx.showLoading({
      title: '',
    })
    common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/GetUserAndMallCard`, {
      MallID: getApp().globalData.mallId,
    }, {
      successCallback: function (res) {
        wx.hideLoading()
        self.setData({
          isNotMember: false,
        })
        var data = res.d
        var cardnoArr = res.d.CardNo.split('')
        var cardnoformat = ''
        for (var i = 0; i < cardnoArr.length; i++) {
          if ((i + 1) % 4 != 0) {
            cardnoformat += cardnoArr[i]
          } else {
            cardnoformat += (`${cardnoArr[i]} `)
          }
        }
        data.cardnoformat = cardnoformat
        var img
        if (res.d.CardPhoto && res.d.CardPhoto.length > 0) {
          img = common.formatImgUrl(res.d.CardPhoto, 710, 420)
        } else {
          img = `${self.domain_res}mobile/css/1.0.0/images/card.png`
        }
        data.img = img
        if (data.Bonus > 0) {
          data.Bonus = data.Bonus.toLocaleString()
        }
        // v1 接口头像已过期，清空不渲染，避免先出旧图再被 v2 覆盖造成闪烁；
        // 头像置空由 wbc-user-avatar 回退新版 DEFAULT_AVATAR 占位，等 v2 返回后再上真实头像。
        data.Avatar = ''
        self.setData({
          mallCardData: data,
        })
        //获取会员卡等级，用于 wbc-user-avatar 会员徽标
        self.getCardLevel()
        // v1 接口头像已过期，补充读取 v2 接口头像
        self.getAvatar()
      },
      errorCallback: function (res) {
        wx.hideLoading()
        //如果没有会员卡的话，就跳转到开卡页面
        if (res.m == 403) {
          self.gotoOBC()
        } else {
          common.showToast(common.errMsg(res.e))
        }
      },
    })
  },

  //获取会员卡等级，用于 wbc-user-avatar 会员徽标
  getCardLevel: function () {
    getDynamicMallCard()
      .then(res => {
        const d = res && res.d
        if (!d) return
        this.setData({
          cardLevel: Number(d.CardLevel) || 0,
        })
      })
      .catch(() => {})
  },

  //获取会员卡头像：v1 接口（api/custom/Common/GetUserAndMallCard）头像已过期，
  //补充读取 v2 接口（api/user/user/GetUserAndMallCard）的头像覆盖
  getAvatar: function () {
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, {
      MallId: getApp().globalData.mallId,
    }, {
      successCallback: (res) => {
        const avatar = res && res.d && res.d.Avatar
        if (!avatar) return
        // v2 头像带前导斜杠（/sp_mall/...），去掉后与 v1 相对路径口径一致
        const normalized = avatar.charAt(0) === '/' && avatar.charAt(1) !== '/' ? avatar.slice(1) : avatar
        this.setData({
          'mallCardData.Avatar': common.formatImgUrl(normalized, 80, 80, 1, 80, '_raw'),
        })
      },
    }).catch(() => {
      // 头像补充失败静默降级，保留 v1 头像
    })
  },

  initMallRule: function (e) {
    let res = e.detail.res
    if (res && res.m == 1 && res.d) {
      this.setData({
        isInvoiceAutomaticPass: res.d.IsInvoiceAutomaticPass,
      })
    }
  },

  aiChooseImage: function () {

  },

  switchBtn () {
    this.setData({
      currentPageBtnType: this.data.currentPageBtnType === 1 ? 2 : 1,
    })
  },

  async openOcr () {
    const self = this
    wx.showToast({ title: '', icon: 'loading' })
    await this.requestSubscribeMessageByMsgkey(1402)
    wx.getSetting({
      success: (res) => {
        if (res.authSetting['scope.camera'] === false) {
          self.selectComponent('#ocrComponent').erroracmera()
        } else {
          self.selectComponent('#ocrComponent').openOcr()
        }
      },
      fail: () => {
        wx.hideToast()
      },
    })
  },

  goSelfintegralPhoto () {
    common.goRoutePage(`${this.domain}a/user/${getApp().globalData.mallId}/selfintegralphoto`)
  },

  async openEric () {
    wx.showToast({ title: '', icon: 'loading' })
    await this.requestSubscribeMessageByMsgkey(1403)
    this.selectComponent('#ocrComponent').openEric()
  },

  goBusinesscirclePlugin () {
    common.goRoutePage(this.data.unconsciousPointsUrl)
  },

  //首页 Banner：读取 CMS「Self service points/bannerList」（pic/title/sectitle），与 V1 selfintegral_c getbanner 一致
  getBanner () {
    getDataByTemplate('Self service points', 'bannerList', ['pic', 'title', 'sectitle']).then((res) => {
      if (!res.show) {
        return
      }
      this.setData({
        banners: res?.list || [],
      })
    }).catch(() => {})
  },
  //功能入口配置：读取 CMS「Self service points/iconList」（icon/params/handler），按 V1 selfintegral_c 逻辑渲染
  getConfig () {
    getDataByTemplate('Self service points', 'iconList', ['icon', 'params', 'handler']).then((res) => {
      if (!res.show) {
        return
      }
      this.setData({
        iconList: res?.list || [],
      })
    }).catch(() => {})
  },
  //入口点击：按配置的 handler 派发到对应方法（handleTapFunc/gotoPage/...）
  iconHandler (e) {
    const { currentTarget: { dataset: { handler } } } = e
    if (this[handler]) {
      this[handler](e)
    }
  },
  //拍照/扫码入口：按 params 派发（1=拍照 2=扫码），与 V1 handleTapFunc 一致
  handleTapFunc (e) {
    const t = String(e.currentTarget.dataset.t)
    if (t === '1') {
      this.goSelfintegralPhoto()
    }
    if (t === '2') {
      this.scanCode()
    }
  },

  //初始化用户积分资料
  initBonusData: function () {
    let self = this
    common.invokeAPI(`${api.ApiRootUrl_User}user/GetMallBonusConfig`, { MallID: getApp().globalData.mallId }, {
      successCallback: function (res) {
        if (res.m == 1 && res != null && res.d != null) {
          if (res.d.IsManyPhoto) {
            if (res.d.ManyPhotoType === 1) {
              self.setData({
                maxnum: res.d.ManyPhotoMaxNumber,
              })
            } else {
              self.setData({
                maxnum: res.d.PhotoNumber,
              })
            }
          }
        }
      },
      errorCallback: function (res) {
        common.showToast(common.errMsg(res.e))
      },
    })
  },

  getMallRule: function () {
    let self = this
    common.invokeAPI(
      `${api.ApiRootUrl_Home}Mall/Get`,
      {
        ID: getApp().globalData.mallId,
      },
      {
        successCallback: function (res) {
          if (res.m == 1 && res.d) {
            self.setData({
              MallName: res.d.Name,
              Photo: res.d.Logo ? common.formatImgUrl(res.d.Logo, 72, 72) : 'https://i1.mallcoo.cn/sp_mall/73u9qb93-f43e-4d74-8f15-5b86d36f5946.png',
            })
          }
        },
        errorCallback: function (res) {
          //
        },
      }
    )
  },

  //热门推荐:获取礼品列表
  // first=true 从第一页重新加载（下拉刷新/初始化）；first=false 加载下一页（上拉加载）
  getGift: async function (first) {
    let self = this
    if (self.data.giftLoading) {
      //加载中触发刷新：标记待刷新，待当前请求结束后重试一次
      if (first) {
        self._giftPendingRefresh = true
      }
      return
    }
    if (self.data.giftOver && !first) {
      return
    }
    if (first) {
      self.setData({
        giftPageIndex: 1,
        giftitems: [],
        giftOver: false,
        giftLoadText: '正在加载中...',
      })
    } else {
      self.setData({
        giftLoadText: '正在加载中...',
      })
    }
    self.setData({
      giftLoading: true,
    })
    // 与 gift/index 一致：每次请求（含分页）先读最新身份认证状态，未认证的专属礼品通过 exl 入参排除
    let excludedLabels = []
    if (common.isLogin()) {
      let identity
      try {
        identity = await getGiftIdentityStatus()
      } catch (err) {
        common.showToast(err && err.e ? err.e : '身份查询失败，请重试')
        self.setData({
          giftLoading: false,
          giftLoadText: '身份查询失败，请重试',
        })
        if (self.data.giftPageIndex == 1) {
          self.setData({
            giftitems: [],
          })
        }
        self.finishGiftRefresh()
        return
      }
      excludedLabels = getExcludedGiftLabels(identity)
      const identityFilter = JSON.stringify(excludedLabels)
      if (self._giftIdentityFilter !== identityFilter && self.data.giftitems.length) {
        //分页期间认证状态发生变化时重新从第一页加载，不混入旧身份的礼品
        self.setData({
          giftPageIndex: 1,
          giftitems: [],
          giftOver: false,
        })
      }
      self._giftIdentityFilter = identityFilter
    }
    let postData = {
      mid: getApp().globalData.mallId,
      pi: self.data.giftPageIndex,
      ps: self.data.giftPageSize,
      cid: '',
      bs: '',
      ce: 0,
    }
    if (excludedLabels.length) postData.exl = excludedLabels
    common.invokeAPI(`${api.ApiRootUrl_Gift}giftmanager/GetGiftInfoList`, postData, {
      successCallback: function (res) {
        let result = res.d
        if (result == null || result.length == 0) {
          //首页即空：清空列表，不显示底部文案
          if (self.data.giftPageIndex == 1) {
            self.setData({
              giftitems: [],
              giftLoadText: '',
            })
          } else {
            self.setData({
              giftLoadText: '以上为全部',
            })
          }
          self.setData({
            giftOver: true,
            giftLoading: false,
          })
          self.finishGiftRefresh()
          return
        }
        let list = self.data.giftitems
        let dateNow = self.data.dateNow
        let isShowCountdown = self.data.isShowCountdown
        for (let i = 0; i < result.length; i++) {
          isShowCountdown = result[i].IsShowCountdown
          let imgUrl = common.formatImgUrl(result[i].p, 337, 337, 1)
          if (result[i].iht) {
            imgUrl = common.formatImgUrl(result[i].tn, 337, 337, 1)
          }
          var integral = result[i].IsVipPrice ? result[i].DiscountBonus : result[i].b
          var payMoney = result[i].IsVipPrice ? result[i].DiscountPayMoney : result[i].PayMoney
          var marketPrice = result[i].MarketPrice
          let startTime = new Date(result[i].ExchangeStartTime.replace(/-/g, '/')).getTime()
          let endTime = new Date(result[i].ExchangeEndTime.replace(/-/g, '/')).getTime()
          dateNow = new Date(result[i].CurrentTime.replace(/-/g, '/')).getTime()
          list.push({
            id: result[i].id,
            img: imgUrl,
            title: result[i].n,
            integralOrg: integral,
            integral: common.numSeparateFormat(integral),
            href: `${self.domain}a/gift/${getApp().globalData.mallId}/detail?gid=${result[i].id}`,
            marketPrice,
            stock: result[i].sc,
            payType: result[i].PayType,
            payMoneyOrg: payMoney,
            payMoney: common.numSeparateFormat(formatNonZeroMoney(payMoney)),
            IsVipPrice: result[i].IsVipPrice,
            LimitStockType: result[i].LimitStockType,
            LimitStockCount: result[i].LimitStockCount,
            Labels: result[i].Labels,
            MallCardTypeList: result[i].MallCardTypeList || [],
            startTime,
            endTime,
          })
        }
        let giftOver = result.length < self.data.giftPageSize
        self.setData({
          giftitems: list,
          giftPageIndex: self.data.giftPageIndex + 1,
          giftOver: giftOver,
          giftLoading: false,
          giftLoadText: giftOver ? '以上为全部' : '',
          dateNow,
          timeDiff: Date.now() - dateNow,
          isShowCountdown,
        })
        if (isShowCountdown) {
          self.handleGiftInterval()
        }
        self.finishGiftRefresh()
      },
      errorCallback: function (res) {
        self.setData({
          giftLoading: false,
          giftLoadText: '',
        })
        if (self.data.giftPageIndex == 1) {
          self.setData({
            giftitems: [],
          })
        }
        self.finishGiftRefresh()
      },
    }, 1)
  },

  //结束下拉刷新动画：当前请求完成且无待重试的刷新时停止
  finishGiftRefresh: function () {
    if (this._giftPendingRefresh) {
      this._giftPendingRefresh = false
      //上一请求结束后补一次真正的刷新加载
      this.getGift(true)
      return
    }
    wx.stopPullDownRefresh()
  },

  handleGiftInterval: function () {
    if (this.data.giftitems == null || this.data.giftitems.length == 0) {
      return
    }
    if (this.data.intervalStarted) {
      return
    }
    this.setData({
      intervalStarted: true,
    })
    this.startGiftInterval()
  },

  startGiftInterval: function () {
    let self = this
    let setTimeInterval = setInterval(function () {
      self.giftCountDown()
    }, 1000)
    self.setData({
      setTimeInterval: setTimeInterval,
    })
  },

  formatGiftLeftTime: function (leftTime) {
    let s = leftTime % 60
    let m = parseInt(leftTime / 60 % 60)
    let h = parseInt(leftTime / 3600 % 24)
    return {
      hour: h < 10 ? (`0${h}`) : h,
      minute: m < 10 ? (`0${m}`) : m,
      second: s < 10 ? (`0${s}`) : s,
    }
  },

  giftCountDown: function () {
    let items = this.data.giftitems
    let dateNow = this.data.dateNow
    if (items.length == 0) {
      return
    }
    for (var i in items) {
      var gift = items[i]
      if (dateNow < gift.startTime) {
        var leftTime = parseInt((gift.startTime - dateNow) / 1000)
        var day = parseInt(leftTime / 3600 / 24)
        if (day == 0) {
          gift.time = this.formatGiftLeftTime(leftTime)
        }
        gift.day = day
      } else if (dateNow < gift.endTime) {
        var endTime = parseInt((gift.endTime - dateNow) / 1000)
        var endday = parseInt(endTime / 3600 / 24)
        if (endday == 0) {
          gift.time = this.formatGiftLeftTime(endTime)
        }
        gift.endday = endday
      }
      items[i] = gift
    }
    dateNow += 1000
    this.setData({
      giftitems: items,
      dateNow: dateNow,
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({ jifen: getApp().globalData.jifen })
    //扫码弹框：避让右上角小程序胶囊按钮（三个点/关闭），内容从胶囊下方开始布局
    if (wx.getMenuButtonBoundingClientRect) {
      const menuRect = wx.getMenuButtonBoundingClientRect()
      //胶囊不可见（如 PC 端）时回退到常用安全高度
      const safeTop = menuRect?.height ? menuRect.bottom + 12 : 96
      this.setData({
        scanDialogStyle: `padding-top: ${safeTop}px; padding-bottom: calc(24px + env(safe-area-inset-bottom));`,
      })
    } else {
      this.setData({
        scanDialogStyle: 'padding-top: 96px; padding-bottom: calc(24px + env(safe-area-inset-bottom));',
      })
    }
    this.getdata()
    this.initBonusData()
    this.getMallRule()
    this.getBanner()
    this.getConfig()
    this.preloadScanImg()
    const ocrComponent = this.selectComponent('#ocrComponent')
    if (ocrComponent) {
      ocrComponent.init()
    }
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getGift(true)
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
    this.setData({
      intervalStarted: false,
    })
    clearInterval(this.data.setTimeInterval)
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this.setData({
      intervalStarted: false,
    })
    clearInterval(this.data.setTimeInterval)
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {
    //下拉刷新：重置热门推荐并重新拉取首屏数据（Banner、功能入口、会员卡、扫码配置）
    //下拉动画由 getGift 完成后的 finishGiftRefresh 统一停止
    this.getGift(true)
    this.getBanner()
    this.getConfig()
    this.getMallCard()
    this.getConsumeConfig()
  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    //上拉加载：拉取下一页热门推荐
    this.getGift(false)
  },

}))
