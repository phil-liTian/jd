const master = require("../../../utils/app/master.js")
const common = require("../../../utils/common.js")
const api = require("../../../utils/config/api.js")
// const {getModulesByName} = require('../../../extra/apis/common.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight,
      scanType: -1, //
      mallCardData: {}, // 会员卡数据
      consumeConfigData: {}, // 扫码积分配置数据
      urldata: {}, // 页面跳转地址
      mybonusUrl: "", // 我的积分url
      applyRecordUrl: "", // 拍照记录
      isNotMember: true, // 判断是否开卡
      mpdata: {},
      isOpenInvoiceDiscern: false, // 是否支持小票ai识别
      isInvoiceAutomaticPass: false, // 是否自动审核通过
      regeneratorRuntime: require("../../../lib/runtime"),
      subscribeMessageConfig: [
        {
          msgkey: 500,
          template: null,
        },
      ],
      openScanCodeDailog: 0,
      isScanNotTip: false,
      isCameraNotTip: false,
      mallName: "",
      isShowCardPop: false,
      IsComplete: false, // 是否完善资料
      Money: getApp().globalData.mallId === 10131 ? "十" : "二",
      isSH: [10131].includes(getApp().globalData.mallId),
      zhifubaoImage: "",
      wxPointsUrl:getApp().globalData.domain+'a/home/' + getApp().globalData.mallId + '/general/wxBusinessCircle',
      zhifubaoImageUrl:getApp().globalData.domain+'a/user/' + getApp().globalData.mallId + '/zhifubaoImage',
      show:'',
    },

    getdata: function() {
      let self = this
      // 需要兼容之前的  如果不传参数  就直接从后台取数
      if (self.data.scanType <= 0) {
        common.invokeAPI(
          `${api.ApiRootUrl_User}User/GetSelfIntegralGuide`,
          {
            MallID: getApp().globalData.mallId,
          },
          {
            successCallback: function(res) {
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
          },
        )
      } else {
        // self.GetscanType(scanType);
      }
      // 页面元素赋值获取会员信息
      self.getMallCard()
      self.getMallInfo()
      // 扫码积分配置
      self.getConsumeConfig()
      // 我的积分跳转到积分详情
      var mybonusUrl = `${self.domain}a/user/${
        getApp().globalData.mallId
      }/Point/List`
      // 跳转到拍照申请记录
      var applyRecordUrl = `${getApp().globalData.domain}a/custom/${
        getApp().globalData.mallId
      }/HL/PointWaitReview`

      // 跳转到积分指南
      var selfintegralGuideUrl = `${self.domain}a/user/${
        getApp().globalData.mallId
      }/SelfintegralGuide`
      // 扫码积分
      self.setData({
        mybonusUrl: mybonusUrl, // 我的积分url
        applyRecordUrl: applyRecordUrl, // 拍照记录
      })
    },
    getMallInfo() {
      let self = this
      common.invokeAPI(
        api.LiteAppGetMall,
        {
          ID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            if (res.m == 1) {
              self.setData({
                mallName: res.d.Name,
              })
            }
          },
        },
      )
    },
    handleChangeTip() {
      const isScanNotTip = this.data.isScanNotTip
      const isCameraNotTip = this.data.isCameraNotTip
      this.setData({
        isScanNotTip: !isScanNotTip,
        isCameraNotTip: !isCameraNotTip,
      })
    },
    handleScanCode() {
      const self = this
      if (self.data.isNotMember) {
        return
      }
      if (this.data.isScanNotTip) {
        common.setCookie("_openScanCodeStatus", 1)
      }
      this.closeDialog()
      common.scanQRCode(function(res) {
        common.checkIntegral(res.result, common)
      })
    },
    closeDialog() {
      this.setData({
        openScanCodeDailog: 0,
        isCameraNotTip: false,
        isScanNotTip: false,
      })
    },

    getcardIscomplete() {
      let mobile = common.getCookie("_mobile")
      let data = {
        MallId: getApp().globalData.mallId,
        CheckMemberKey: mobile,
      }

      common.invokeAPI(
        `${getApp().globalData.domain}api/custom/HL/GetMemberProfile`,
        data,
        {
          successCallback: res => {
            if (!common.isNullOrEmpty(res.d)) {
              let result = res.d
              this.setData({
                IsComplete: result.MemberProfile.IsComplete,
              })
            }
          },
        },
      )
    },

    scanCode(e) {
      let stype = e.currentTarget.dataset.stype
      this.setData({
        stype,
      })
      this.judgesetting()
    },
    handleCamera(e) {
      let stype = e.currentTarget.dataset.stype
      this.setData({
        stype,
      })
      this.judgesetting()
    },
    // 拍照积分
    cameraBtnclick: common.throttle(async function() {
      let self = this
      if (self.data.isNotMember) {
        // self.gotoOBC();
        return
      }
      if (this.data.isCameraNotTip) {
        common.setCookie("_openCameraCodeStatus", 1)
      }
      this.closeDialog()
      if (
        self.data.mpdata.IsOpenInvoiceDiscern &&
        self.data.isInvoiceAutomaticPass
      ) {
        self.setData({
          isOpenInvoiceDiscern: self.data.mpdata.IsOpenInvoiceDiscern,
        })
        self.selectComponent("#aiCamera").takealum()
      } else {
        await self.requestSubscribeMessageByMsgkey(500)
        wx.chooseImage({
          count: 1,
          sourceType: ["camera"],
          success: async function(res) {
            let file = res.tempFiles[0]
            try {
              let wxFilePath = await common.getCompressWxImage(file)
              try {
                wx.showLoading({
                  title: "上传中...",
                })
                let resFile = await common.getUploadImageData(wxFilePath)
                wx.hideLoading()
                self.isUploadUserInfo(resFile)
              } catch (e) {}
            } catch (e) {}
          },
          fail: function(res) {
            if (res.errMsg.search("fail cancel") == -1) {
              common.showToast(`图片选取失败 ：${res.errMsg}`)
            }
          },
        })
      }
    }, 3000),
    isUploadUserInfo: function(res1) {
      let self = this
      var imageUrl = res1.filePath
      var bonusImgList = []
      bonusImgList.push(imageUrl)
      wx.showLoading({
        title: "",
        mask: true,
      })
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/IsUploadUserInfo`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res2) {
            wx.hideLoading()
            if (res2.m == 1) {
              if (res2.d) {
                // 跳转到用户资料页面
                wx.hideLoading()
                common.goRoutePage(
                  `${self.domain}a/user/${
                    getApp().globalData.mallId
                  }/UserInfoSubmit?scanType=${
                    self.data.scanType
                  }&PosTicketPhoto=${imageUrl}`,
                )
              } else {
                // 直接返回成功
                wx.showLoading()
                common.invokeAPI(
                  `${api.ApiRootUrl_User}user/RegisterPosTicket`,
                  {
                    MallID: getApp().globalData.mallId,
                    PosTicketPhotoList: bonusImgList,
                  },
                  {
                    successCallback: function(res) {
                      wx.hideLoading()
                      if (res.m == 1) {
                        common.goRoutePage(
                          `${self.domain}a/user/${
                            getApp().globalData.mallId
                          }/SelfIntegralOK?scanType=${self.data.scanType}`,
                          "reLaunch",
                        )
                      }
                    },
                    errorCallback: function(res) {
                      // 如果没有会员卡的话，就跳转到开卡页面
                      if (res.m == 403) {
                        self.gotoOBC()
                      } else {
                        common.showToast(common.errMsg(res.e))
                        // ui_ctrl.showError(errMsg(res.e));
                      }
                    },
                  },
                )
              }
            }
          },
          errorCallback: function(res) {
            wx.hideLoading()
          },
        },
      )
    },
    gotoOBC: function(message) {
      let self = this
      let localurl = `${self.domain}a/user/${
        getApp().globalData.mallId
      }/selfintegral`
      var url = `${self.domain}a/user/${
        getApp().globalData.mallId
      }/obc?redirectUrl=${encodeURIComponent(localurl)}`
      common.goRoutePage(url, "reLaunch")
    },

    // 扫码积分配置
    getConsumeConfig: function() {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetConsumeConfig`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            if (!common.isNullOrEmpty(res.d)) {
              var data = res.d
              if (!common.isNullOrEmpty(res.d.ConsumeDesc)) {
                data.ConsumeDesc = data.ConsumeDesc
              } else {
                data.ConsumeDesc = ""
              }
              // 跳转到积分指南
              var selfintegralGuideUrl = `${self.domain}a/user/${
                getApp().globalData.mallId
              }/SelfintegralGuide`
              var nomorlDes = `不知如何${getApp().globalData.jifen}？看看`
              var lightDes = `自助${getApp().globalData.jifen}指南`
              if (!common.isNullOrEmpty(res.d.ConsumeCenterDesc)) {
                var desc = res.d.ConsumeCenterDesc
                var subDesc = desc.substring(
                  desc.indexOf("{") + 1,
                  desc.lastIndexOf("}"),
                )
                if (
                  common.isNullOrEmpty(res.d.ConsumeCenterDescURL) ||
                  desc.indexOf("{") == -1 ||
                  desc.lastIndexOf("}") == -1 ||
                  subDesc == "" ||
                  subDesc.replace(/{/g, "").replace(/}/g, "") == ""
                ) {
                  desc = desc.replace(/{/g, "").replace(/}/g, "")
                  nomorlDes = desc
                  lightDes = ""
                  selfintegralGuideUrl = ""
                } else {
                  var strDesc = subDesc.replace(/{/g, "").replace(/}/g, "")
                  lightDes = strDesc
                  nomorlDes = desc.substring(0, desc.indexOf("{"))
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
        },
      )
    },
    getMallCard: function() {
      let self = this
      wx.showLoading({
        title: "",
      })
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetMallCardInfo`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            wx.hideLoading()
            self.setData({
              isNotMember: false,
            })
            var data = res.d
            var cardnoArr = res.d.CardNo.split("")
            var cardnoformat = ""
            for (var i = 0; i < cardnoArr.length; i++) {
              if ((i + 1) % 4 != 0) {
                cardnoformat += cardnoArr[i]
              } else {
                cardnoformat += `${cardnoArr[i]} `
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
            self.setData({
              mallCardData: data,
            })
          },
          errorCallback: function(res) {
            wx.hideLoading()
            // 如果没有会员卡的话，就跳转到开卡页面
            if (res.m == 403) {
              self.gotoOBC()
            } else {
              common.showToast(common.errMsg(res.e))
              // ui_ctrl.showError(errMsg(res.e));
            }
          },
        },
      )
    },

    initMallRule: function(e) {
      let res = e.detail.res
      if (res && res.m == 1 && res.d) {
        this.setData({
          isInvoiceAutomaticPass: res.d.IsInvoiceAutomaticPass,
        })
      }
    },

    aiChooseImage: function() {},

    // 判断是否需要完善信息
    judgesetting() {
      if (!this.data.IsComplete) {
        // 只要有一个未填项则都需要完善信息
        // 没有完善过资料且今天没有弹过则弹，如果今天弹过了则不必再弹
        let d0 = Date.parse(new Date().toLocaleDateString()) / 1000
        let now = wx.getStorageSync("cardpop")
        if (now > d0) {
          // 缓存时间大于今天0点，说明显示过了
          this.setData({
            isShowCardPop: false,
          })
          this.guideshow()
        } else {
          wx.setStorageSync("cardpop", Date.parse(new Date()) / 1000)
          this.setData({
            isShowCardPop: true,
          })
        }
      } else {
        this.guideshow()
      }
    },

    // 关闭引导完善信息弹框
    closepop() {
      this.setData({
        isShowCardPop: false,
      })
      this.guideshow()
    },

    // 扫码引导弹框
    guideshow() {
      if (this.data.stype == 1) {
        const openScanCodeStatus = common.getCookie("_openScanCodeStatus")
        if (!openScanCodeStatus) {
          this.setData({ openScanCodeDailog: 1 })
          return
        }
        this.handleScanCode()
      } else {
        const openCameraCodeStatus = common.getCookie("_openCameraCodeStatus")
        if (!openCameraCodeStatus) {
          this.setData({ openScanCodeDailog: 2 })
          return
        }
        this.cameraBtnclick()
      }
    },
    // 跳转完善信息页
    gotoCardinfo() {
      let url = `${this.domain}a/user/${getApp().globalData.mallId}/cardinfo`
      common.goRoutePage(url)
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      const {show = ''} = options
      this.setData({
        jifen: getApp().globalData.jifen,
        isSH: [10131].includes(getApp().globalData.mallId),
        show:show || [13159].includes(getApp().globalData.mallId) || ''
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getdata()
      this.getcardIscomplete()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  }),
)
