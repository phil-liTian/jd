const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const siteCommon = require('../../../utils/config/site.js')
import { uploadFile} from '../../../extra/apis/upload'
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
    uplist1: [],
    uplist2: [],
    uplist3: [],
    canUserCamera: true,
    
    activeTab: 'upload',
    windowHeight: getApp().globalData.windowHeight,
    scanType: -1, //
    mallCardData: {}, //会员卡数据
    consumeConfigData: {}, //扫码积分配置数据
    urldata: {}, //页面跳转地址
    mybonusUrl: '', //我的积分url
    applyRecordUrl: '', //拍照记录
    isNotMember: true, //判断是否开卡
    mpdata: {},
    isOpenInvoiceDiscern: false,//是否支持小票ai识别
    isInvoiceAutomaticPass: false, //是否自动审核通过
    regeneratorRuntime: require('../../../lib/runtime'),
    subscribeMessageConfig: [
      {
        msgkey: 500,
        template: null,
      },
    ],
    currentPageBtnType: 1, // 新版拍照积分按钮 1 拍照 2 扫码
    applyRecordUrlOcr: '',
    selfintegralGuideUrlOcr: '',
    pageLoading: true,
    version: '',
    maxnum: 9, // 支持最多上传9张图片
    resFiles: [],
    MallName: '',
    Photo: '',
    pluginUrl: '',
    enablePointsDisplay: false,
    enableScanPoints: false,
    scanPointsRule: '',
    minAppId: '',
    minPath: '',
    whiteBills: [],
    enableDoubleConfirm: false,
    enableBonusRule: false,
    customerService: {},
    showConfigRules: false,
    ericConfig: {
      enableElectronicBill: false,
      enableElectronicBillIntercept: false,
      electronicBillInterceptSubmitContent: '',
      electronicBillInterceptOnlyRemindContent: '',
      electronicBillRule: '',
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
          // self.GetscanType(scanType);
        },
      })
    } else {
      //self.GetscanType(scanType);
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
    //扫码积分
    const _token = common.getCookie(siteCommon.Cookie_TokenName).split(',')[0]
    self.setData({
      mybonusUrl: mybonusUrl, //我的积分url
      applyRecordUrl: applyRecordUrl, //拍照记录
      applyRecordUrlOcr: `${applyRecordUrl}?ocr=1`,
      selfintegralGuideUrl,
      selfintegralGuideUrlOcr: `${selfintegralGuideUrl}?ocr=2`, //新版积分规则
    })
    
    common.invokeAPI(
      `${getApp().globalData.domain}api/photobonus/config/mall`,
      {
        mallId: getApp().globalData.mallId,
      },
      {
        successCallback (res) {
          if(res?.d?.data) {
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
            } = res.d.data
            const whiteBills = whiteBillTypeList?.length ? whiteBillTypeList.map(m => BillTypeEnum.find(n => n.value == m)?.label) : []
            self.setData({
              whiteBills,
              enableDoubleConfirm,
              enableBonusRule,
              enableElectronicBillIntercept,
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
              },
            })
            setTimeout(() => {
              self.setData({showConfigRules: true})
            }, 200)
          }
        },
        errorCallback (res) {
          //
        },
      }
    )
  },

  scanCode: function () {
    let self = this
    if (self.data.isNotMember) {
      // self.gotoOBC();
      return
    }
    common.scanQRCode(function (res) {
      common.checkIntegral(res.result, common)
    })
  },

  //拍照积分
  cameraBtnclick: common.throttle(async function (e) {

    let self = this
    if (self.data.isNotMember) {
      // self.gotoOBC();
      return
    }
    const {currentTarget: {dataset: {
      type,
    }}} = e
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
              try{
                let resFile = await uploadFile(wxFilePath, {
                  folder: 'sp_mall',
                })
                if(resFile) {
                  resFiles.push(resFile)
                }
                wx.hideLoading()
              }catch(e){
                wx.hideLoading()
              }
            } catch (e) {
              wx.hideLoading()
              return
            }
          }
          const {currentTarget: {dataset: {
            type,
          }}} = e
          self.data[`uplist${type}`] = resFiles
          self.setData({
            [`uplist${type}`]: resFiles,
            uploadCount: (self.data.uplist1?.length || 0) + (self.data.uplist2?.length || 0),
          })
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
      } else if (file.size <= 1024 * 1024 * 1) {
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
  submitUpload () {
    this.isUploadUserInfo()
  },
  isUploadUserInfo: function (res1) {
    let self = this
    const {uplist1, uplist2, uplist3} = this.data
    // 收集所有已上传的图片路径
    var bonusImgList = []
    if (uplist1 && uplist1.length > 0) {
      bonusImgList = bonusImgList.concat(uplist1.map(item => item.filePath))
    }
    if (uplist2 && uplist2.length > 0) {
      bonusImgList = bonusImgList.concat(uplist2.map(item => item.filePath))
    }
    if (uplist3 && uplist3.length > 0) {
      bonusImgList = bonusImgList.concat(uplist3.map(item => item.filePath))
    }
    common.invokeAPI(`${api.ApiRootUrl_User}user/IsUploadUserInfo`, {
      MallID: getApp().globalData.mallId,
    }, {
      successCallback: function (res2) {
        wx.hideLoading()
        if (res2.m == 1) {
          if (res2.d) { // 跳转到用户资料页面
            wx.hideLoading()
            common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/UserInfoSubmit?scanType=${self.data.scanType}&PosTicketPhoto=${bonusImgList[0]}&resFiles=${encodeURIComponent(bonusImgList)}`)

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
                  //ui_ctrl.showError(errMsg(res.e));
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
    common.invokeAPI(`${api.ApiRootUrl_User}user/GetMallCardInfo`, {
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
        if(data.Bonus > 0) {
          data.Bonus = data.Bonus.toLocaleString()
        }
        self.setData({
          mallCardData: data,
        })

      },
      errorCallback: function (res) {
        wx.hideLoading()
        //如果没有会员卡的话，就跳转到开卡页面
        if (res.m == 403) {
          self.gotoOBC()
        } else {
          common.showToast(common.errMsg(res.e))
          //ui_ctrl.showError(errMsg(res.e));
        }
      },
    })
  },

  initMallRule: function (e) {
    let res = e.detail.res
    if(res && res.m == 1 && res.d) {
      this.setData({
        isInvoiceAutomaticPass : res.d.IsInvoiceAutomaticPass,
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

  openOcr () {
    this.selectComponent('#ocrComponent').openOcr()
  },

  openEric () {
    this.selectComponent('#ocrComponent').openEric()
  },

  getVersion () {
    const self = this
    common.invokeAPI(
      `${getApp().globalData.domain}api/photobonus/Ticket/GetBonusVersion`,
      {
        mallId: getApp().globalData.mallId,
      },
      {
        successCallback (res) {
          wx.hideLoading()
          if(res?.d) {
            if(res.d.bizCode === 6000) {
              self.setData({
                version: 'V2',
              })
            }else if(res.d.data) {
              self.setData({
                version: res.d.data,
              })
            }
          }
          self.setData({pageLoading: false})
        },
        errorCallback (res) {
          wx.hideLoading()
          self.setData({pageLoading: false})
        },
      }
    )
    setTimeout(() => {
      if(this.data.pageLoading) {
        wx.showLoading({
          title: '加载中',
        })
      }
    }, 500)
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

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({ jifen: getApp().globalData.jifen })
    this.getdata()
    this.getVersion()
    this.initBonusData()
    this.getMallRule()
    this.selectComponent('#ocrComponent').init()
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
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

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },
  cameraRefuse () {
    this.setData({
      canUserCamera: false,
    })
  },
  showRulePopup ({currentTarget: {dataset: {index}}}) {
    this.setData({
      currentIndex: index,
      isShowSelectedPopup: true,
    })
  },
  closeExplainImage () {
    this.setData({
      isShowExplainImage: false,
    })
  },
  showExplainImage () {
    this.setData({
      isShowExplainImage: true,
    })
  },
  closeRulePopup (){
    this.setData({
      isShowExplainImage: false,
      isShowSelectedPopup: false,
    })
  },
  // 上传图片
  selectImage ({currentTarget: {dataset: {source}}}) {
    this.uploadImg({
      currentTarget: {
        dataset: {
          index: this.data.currentIndex,
        },
      },
    }, [source])
  },
  takePhoto () {
    const ctx = wx.createCameraContext()
    ctx.takePhoto({
      quality: 'high',
      success: (res) => {
        const idx = this.data.currentIndex
        const {tempImagePath} = res
        wx.showLoading({
          title: '上传中',
          mask: true,
        })
        try {
          console.log('%c ===>', 'font-size:20px;color:#5c5c;',tempImagePath )
          this.uploadHandler(tempImagePath, idx)
        }catch (e) {
          console.error(e)
          common.showToast('上传失败，请稍后重试')
        }
        wx.hideLoading()
        this.setData({
          isShowSelectedPopup: false,
        })
      },
    })
  },
  uploadImg (e, sourceType) {
    var idx = e.currentTarget.dataset.index
    // 计算还可以上传多少张图片
    const currentList = this.data[`uplist${idx + 1}`]
    let maxCount = this.data.maxnum
    if (idx === 0 || idx === 1) {
      maxCount = 1
    }
    const remainingCount = maxCount - (currentList?.length || 0)
    if (remainingCount <= 0) {
      common.showToast(`最多只能上传${maxCount}张`)
      return
    }

    wx.chooseImage({
      count: remainingCount > 9 ? 9 : remainingCount,
      sizeType: ['original', 'compressed'],
      sourceType: sourceType || ['album', 'camera'],
      success: async (res) => {
        wx.showLoading({
          title: '上传中',
          mask: true,
        })
        try {
          // 循环上传选中的所有图片
          for (const tempFilePath of res.tempFilePaths) {
            await this.uploadHandler(tempFilePath, idx)
          }
          wx.hideLoading()
          this.setData({
            isShowSelectedPopup: false,
          })
        } catch (e) {
          wx.hideLoading()
        }
      },
    })
  },
  // 删除
  deleteImg (e) {
    var idx = e.currentTarget.dataset.index
    var fileIndex = e.currentTarget.dataset.fileIndex || 0
    // 根据idx删除对应的uplist数组中的图片
    const uplistKey = `uplist${idx + 1}`
    const newUplist = [...this.data[uplistKey]]
    newUplist.splice(fileIndex, 1)
    console.log(newUplist, uplistKey)
    this.setData({
      [uplistKey]: newUplist,
    })
    this.countlgh()
  },
  countlgh () {
    this.setData({
      uploadTimes: (this.data.uplist1?.length > 0 ? 1 : 0) + (this.data.uplist2?.length > 0 ? 1 : 0),
      uploadCount: (this.data.uplist1?.length || 0) + (this.data.uplist2?.length || 0) + (this.data.uplist3?.length || 0),
    })
  },
  uploadHandler (tempFilePath,idx) {
    return uploadFile(tempFilePath, {
      folder: 'sp_mall',
    }).then( (res1) => {
      // 使用动态属性名合并逻辑
      const listKey = `uplist${idx + 1}`
      const newList = [...(this.data[listKey] || []), res1]
      this.setData({
        [listKey]: newList,
      })
      this.countlgh()
    })
  },
  openSetting () {
    wx.openSetting({
      success: ()=> {
        wx.authorize({
          scope: 'scope.camera',
          success: ()=> {
            this.setData({
              canUserCamera: true,
            })
          },
        })
      },
    })
  },
  // 重新上传 - 先删除再上传
  reUpload (e) {
    const { currentTarget: { dataset: { type, fileIndex } } } = e

    // 根据索引删除对应图片
    const uplistKey = `uplist${type}`
    const list = this.data[uplistKey] || []
    if (list.length > fileIndex) {
      list.splice(fileIndex, 1)
      this.setData({
        [uplistKey]: list,
      })
    }

    // 更新计数
    this.countlgh()

    // 延迟一下确保数据更新完成，然后调用上传逻辑
    setTimeout(() => {
      // 调用上传逻辑, uploadImg 需要 index (type - 1)
      this.showRulePopup({
        currentTarget: {
          dataset: {
            index: type - 1,
            fileIndex,
          },
        },
      })
    }, 100)
  },
}))