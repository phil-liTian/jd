const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')

import {getMallExtentionConfig,getArticleContent} from '../../../extra/apis/common'
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    showConfirm1: false,
    showConfirm2: false,
    userInfo: '',// 用户信息
    userbgdata: '',
    selfintegralGuideUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`, // 自助积分指南
    applyRecordUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/ApplyRecord`, // 拍照申请记录
    pointListUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`,  // 积分列表
    quanListUrl: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/index`,  // 券列表
    userinfoUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info`,  // 账户设置
    quickpiontUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/quickpoint`,  // 快速积分
    isshowCode: true, // 二维码弹框
    linkitems: [], // 新增条入口数据
    gifarr: ['https://i1.mallcoo.cn/sp_mall/68q8239f-5a44-4be6-80f9-c07e34dcf63d.gif', 'https://i1.mallcoo.cn/sp_mall/6fq82152-ce12-4b15-b484-7ed7de3b37f1.gif'],  // 首页切换图
    gifImage: '',
    scanType: -1, //
    isNotMember: true, // 判断是否开卡
    mpdata: {},
    isAutoReceiptDiscern: false,// 是否ai拍照积分
    isshowpg: false, // 等判断是会员已开卡才显示
    regeneratorRuntime: require('../../../lib/runtime'),
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function () {
    this.setData({
      jifen: getApp().globalData.jifen,
    })

    //拍照积分说明
    getMallExtentionConfig({
      ConfigKey: 'SLT_selfIntegralProtocolsArticleId',
    }).then(res => {
      if (res.d) {
        this.getContent1(res.d?.ConfigValue)
      }
    })

    //扫码积分说明
    getMallExtentionConfig({
      ConfigKey: 'SLT_PhotographyArticleId',
    }).then(res => {
      if (res.d) {
        this.getContent2(res.d?.ConfigValue)
      }
    })
  },
  getVersion() {
    const self = this
    return new Promise((resolve, reject) => {
      common.invokeAPI(
        getApp().globalData.domain + 'api/photobonus/Ticket/GetBonusVersion',
        {
          mallId: getApp().globalData.mallId,
        },
        {
          successCallback(res) {
            wx.hideLoading()
            if(res?.d) {
              if(res.d.bizCode === 6000) {
                resolve('V2')
                self.setData({
                  version: 'V2',
                })
              }else {
                resolve(res.d.data || 'V1')
                self.setData({
                  version: res.d.data || 'V1',
                })
              }
            }else {
              resolve('V1')
            }
            self.setData({pageLoading: false})
          },
          errorCallback(res) {
            wx.hideLoading()
            resolve('V1')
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
    })
    
  },
  async showConfirmHandler1 () {
    const res = await this.getVersion()
    if(res === 'V2') {
      common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegralnew`)
      return
    }
    this.setData({
      showConfirm1: true,
    })
  },
  showConfirmHandler2 () {
    this.setData({
      showConfirm2: true,
    })
  },
  confirmHandler1 () {
    this.cameraBtnclick()
  },
  confirmHandler2 () {
    this.scanCode()
  },
  getContent1 (id) {
    getArticleContent({
      id,
    }).then(res => {
      if (res.d) {
        this.setData({
          modalContent1: res.d?.c,
        })
      }
    })
  },
  getContent2 (id) {
    getArticleContent({
      id,
    }).then(res => {
      if (res.d) {
        this.setData({
          modalContent2: res.d?.c,
        })
      }
    })
  },
  cancelHandler1 () {
    this.setData({
      showConfirm1: false,
    })
  },
  cancelHandler2 () {
    this.setData({
      showConfirm2: false,
    })
  },

  // 获取登录人信息
  getUserInfo: function () {
    let self = this
    var url = `${api.ApiRootUrl_User}user/GetUserAndMallCard`
    var data = {
      MallId: getApp().globalData.mallId,
    }
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }

    common.invokeAPI(url, data, {
      successCallback: function (res) {
        self.setData({
          isNotMember: false,
        })
        if (res != null && res.d != null) {
          var userInfo = res.d
          userInfo.userAvatar = res.d.Avatar
          userInfo.NickName = res.d.NickName
          userInfo.Bonus = common.numSeparateFormat(res.d.Bonus)

          // 如果会员卡号是空则跳到开卡页
          if (!(userInfo.CardNo)) {
            var redirect = self.pageUrl
            var obcUrl = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
            common.goRoutePage(obcUrl, 'redirectTo')
          } else {
            self.data.isshowpg = true
            userInfo.CardNo = res.d.CardNo.replace(/\s/g, '').replace(/(.{4})/g, '$1 ')
            self.setData({
              isshowpg: self.data.isshowpg,
            })
          }

          // 会员卡图片
          let imgUserCard = res.d.CardPhoto
          if (!common.isNullOrEmpty(imgUserCard)) {
            imgUserCard = common.formatImgUrl(imgUserCard, 750, 540, 0, 100, '_raw')
          } else {
            imgUserCard = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 750, 540, 0, 100, '_raw')
          }
          userInfo.CardPhoto = imgUserCard

          self.setData({
            userInfo: userInfo,
          })
        }
      },
    })
  },

  // 展示二维码、条形码
  getMallCard: function (e) {
    var self = this
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${self.domain}api/user/MallCard/Get`, postData, {
      successCallback: function (res) {
        let data = res.d
        if (data != null) {
          let userInfo = self.data.userInfo
          let barCode = data.BarCode
          let qrCode = data.QrCode
          let barCodeUrl = data.BarCode
          let qrCodeUrl = data.QrCode
          if (!common.isNullOrEmpty(barCode)) {
            barCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140`
          }
          if (!common.isNullOrEmpty(qrCode)) {
            qrCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
          }
          userInfo.barCodeUrl = barCodeUrl
          userInfo.qrCodeUrl = qrCodeUrl

          // 显示弹框
          self.setData({
            isshowCode: false,
            userInfo: userInfo,
          })
        }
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

  // 关闭打开二维码弹窗
  changeCodeStatus (e) {
    this.setData({
      isshowCode: true,
    })
  },

  confirm: function () {
    let self = this
    var requestData = {
      UserID: common.getUid(),
      OpenID: getApp().globalData.appId,
      MiniOpenID: common.getWxOpenId(),
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_LiteApp}User/WxMinLoginOut`, requestData, {
      successCallback: function (res) {
        if (res.m == 1) {
          common.removeCookie(siteCommon.Cookie_TokenName)
          common.removeCookie(siteCommon.Cookie_UidName)
          common.removeCookie(siteCommon.Cookie_WxOpenIDName)// 清除所有的wxopenid
          common.removeCookie(siteCommon.Cookie_Mobile)
          common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
          common.removeCookie(siteCommon.Cookie_MiniProgramOpenIDName)
          common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
          common.goRoutePage(`${self.domain}a/home/${getApp().globalData.mallId}`, 'reLaunch')
        }
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
        common.showToast(res.e)
      },
    })
  },

  // 跳转账户设置
  gotoUserInfo: function () {
    let userinfoUrl = this.data.userinfoUrl
    if (common.isLogin()) {
      common.goRoutePage(userinfoUrl)
    } else {
      common.goAuthPage(userinfoUrl)
    }
  },

  // 获取个人中心信息
  getUserLevel: function () {
    let self = this
    var url = `${getApp().globalData.domain}api/custom/Common/GetUserAndMallCard`
    var data = {
      MallId: getApp().globalData.mallId,
    }
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    common.invokeAPI(url, data, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var userbgdata = res.d
          var CardLeverbg = ''
          var Cardbg = ''
          var addClass = ''
          userbgdata.CardLevel = res.d.CardLevel
          if (userbgdata.CardLevel == 1) {
            userbgdata.Cardbg = 'https://i1.mallcoo.cn/sp_mall/7cg5qe0b-4c92-4dc0-ad78-21e727e20c62.png'
            userbgdata.CardTitleEng = 'ELECTRONIC MEMBER'
            // 最低等级是电子会员时 永久有效
            userbgdata.RunTime = '永久有效' 
          } else if (userbgdata.CardLevel == 2) {
            userbgdata.Cardbg = 'https://i1.mallcoo.cn/sp_mall/78g0q6c0-7a63-4152-9dd3-c44e6be41a8b.png'
            userbgdata.CardTitleEng = 'SILVER MEMBER'
          } else if (userbgdata.CardLevel == 3) {
            userbgdata.Cardbg = 'https://i1.mallcoo.cn/sp_mall/7cgfq50d-bcf9-440e-8096-b3a55d1468d7.png'
            userbgdata.CardTitleEng = 'GOLD MEMBER'
          } else if (userbgdata.CardLevel == 4) {
            userbgdata.Cardbg = 'https://i1.mallcoo.cn/sp_mall/72g9qd67-78b1-4c05-b44c-1814d70b949b.png'
            userbgdata.CardTitleEng = 'BLACK MEMBER'
            userbgdata.addClass = 'c_white1'
          } else if (userbgdata.CardLevel == 5) {
            userbgdata.Cardbg = 'https://i1.mallcoo.cn/sp_mall/7ag7q8b3-8495-4a97-9f3a-e097c279f0d4.png'
            userbgdata.CardTitleEng = 'DIAMOND MEMBER'
            userbgdata.addClass = 'c_white2'
          }

          self.setData({
            userbgdata: userbgdata,
          })

          // 根据时间切换gift
          var date = new Date().getHours()
          if (date >= 6 && date <= 18) {
            self.setData({
              gifImage: self.data.gifarr[0],
            })
          } else {
            self.setData({
              gifImage: self.data.gifarr[1],
            })
          }
        }
      },
    })
  },

  getdata: function () {
    let self = this
    // 需要兼容之前的  如果不传参数  就直接从后台取数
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

    // 扫码积分配置
    self.getConsumeConfig()

  },
  payCode: function () {
    let quickpiontUrl = this.data.quickpiontUrl
    if (common.isLogin()) {
      common.goRoutePage(quickpiontUrl)
    }
  },
  scanCode: function () {
    let self = this
    if (self.data.isNotMember) {
      // self.gotoOBC();
      return
    }
    common.scanQRCode(function (res) {
      console.log(res.result)
      common.checkIntegral(res.result, common)
    })
  },
  // 拍照积分
  cameraBtnclick: common.throttle(function () {
    let self = this
    if (self.data.isNotMember) {
      // self.gotoOBC();
      return
    }
    if (self.data.mpdata.IsAutoReceiptDiscern && !self.data.mpdata.IsManyPhoto && !self.data.mpdata.IsUserInfo) {
      self.setData({
        isAutoReceiptDiscern: self.data.mpdata.IsAutoReceiptDiscern,
      })
      self.selectComponent('#aiCamera').takealum()
   } else {
      wx.chooseImage({
        count: 1,
        sizeType: ['original'],
        sourceType: ['album', 'camera'],
        success: async function (res) {
          let file = res.tempFiles[0]
          try {
            let wxFilePath = await common.getCompressWxImage(file)
            try {
              let resFile = await common.getUploadImageData(wxFilePath)
              self.isUploadUserInfo(resFile)
            } catch (e) { }
          } catch (e) { }
        },
        fail: function (res) {
          // common.showToast(`图片选取失败 ：${res.errMsg}`)
        },
      })
    }
  }, 3000),
  isUploadUserInfo: function (res1) {
    let self = this
    var imageUrl = res1.filePath
    var bonusImgList = []
    bonusImgList.push(imageUrl)
    wx.showLoading({
      title: '',
      mask: true,
      success: function (res) { },
      fail: function (res) { },
      complete: function (res) { },
    })
    common.invokeAPI(`${api.ApiRootUrl_User}user/IsUploadUserInfo`, {
      MallID: getApp().globalData.mallId,
    }, {
      successCallback: function (res2) {
        wx.hideLoading()
        if (res2.m == 1) {
          if (res2.d) { // 跳转到用户资料页面
            wx.hideLoading()
            common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/UserInfoSubmit?scanType=${self.data.scanType}&PosTicketPhoto=${imageUrl}`)
          } else { // 直接返回成功
            wx.showLoading()
            common.invokeAPI(`${api.ApiRootUrl_User}user/RegisterPosTicket`, {
             MallID: getApp().globalData.mallId,
              PosTicketPhotoList: bonusImgList,
            }, {
              successCallback: function (res) {
                wx.hideLoading()
                if (res.m == 1) {
                  common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/SelfIntegralOK?scanType=${self.data.scanType}`, 'reLaunch')
               }
              },
              errorCallback: function (res) {
                // 如果没有会员卡的话，就跳转到开卡页面
                if (res.m == 403) {
                  self.gotoOBC()
                } else {
                  common.showToast(common.errMsg(res.e))
                  // ui_ctrl.showError(errMsg(res.e));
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

  // 扫码积分配置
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
          // 跳转到积分指南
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

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    var self = this
    self.setData({
      isLogin: common.isLogin(),
    })
    if (this.data.isLogin) {
      self.getUserLevel()// 获取用户信息
      self.getUserInfo()
    }
    self.getdata()
    self.Getgradenew()// 获取会员有效期
  },

  // 会员有效期 新接口
  Getgradenew: function () {
    var _this = this
    var postData = {
      MallID: getApp().globalData.mallId,
    }
    // `${getApp().globalData.domain}api/custom/common/GetMallCardPreDeConditionV3`
    common.invokeAPI(api.ApiRootUrl_User + 'User/GetMallCardUpCondition', postData, {
      successCallback: function (res) {
        let result = res.d
        let userbgdata = _this.data.userbgdata
        if (!common.isNullOrEmpty(result)) {
          if (userbgdata.CardLevel != 1) {
            userbgdata.RunTime = result?.RunTime?common.dateFormat(result.RunTime, 'yyyy年MM月dd日'):''
         }
          _this.setData({
            userbgdata,
          })
        }
      },
      errorCallback: function (res) {
      },
    })
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },
  /**
   * 页面相关事件处理函数--监听用户下拉动作

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  },
}))
