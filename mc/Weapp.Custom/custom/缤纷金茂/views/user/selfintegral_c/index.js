const master = require("../../../utils/app/master.js")
const common = require("../../../utils/common.js")
const api = require("../../../utils/config/api.js")

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight: getApp().globalData.windowHeight,
      scanType: 3, //
      JMType: 0, // 1:长沙金茂 样式；2:上海金茂 样式；3:青岛金茂 样式 (具有通用可能)
      JMDescribeType: 0, // 1:长沙金茂; 2:上海金茂; 3:青岛金茂; 4:长沙金茂; 5:南京金茂;
      mallCardData: {}, //会员卡数据
      consumeConfigData: {}, //扫码积分配置数据
      urldata: {}, //页面跳转地址
      mybonusUrl: "", //我的积分url
      applyRecordUrl: "", //拍照记录
      isNotMember: false, //判断是否开卡
      mpdata: {},
      isAutoReceiptDiscern: false, //是否ai拍照积分
      isShowpop: false, //自助积分说明弹窗
      popStatus: false, //上海金茂、长沙金茂自助积分按钮
      selfPointDescription: null, //自助积分说明文案
      articleID: 0, //自助积分文案ID
      regeneratorRuntime: require("../../../lib/runtime"),
      pageLoading: true,
      maxnum: 1,
      resFiles: [],
    },

    getdata: function () {
      let self = this
      //需要兼容之前的  如果不传参数  就直接从后台取数
      //  if (self.data.scanType <= 0) {
      common.invokeAPI(
        api.ApiRootUrl_User + "User/GetSelfIntegralGuide",
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            // var scanType
            // if (res.m == 1) {
            //   if (res.d.IsScanBonus && res.d.IsPhotoBonus) {
            //     scanType = 3
            //   } else if (res.d.IsScanBonus) {
            //     scanType = 2
            //   } else if (res.d.IsPhotoBonus) {
            //     scanType = 1
            //   }
            // } else {
            //   scanType = 3
            // }
            self.setData({
              //scanType: scanType,
              mpdata: res.d,
            })
            // self.GetscanType(scanType);
          },
        },
      )
      // } else {
      //self.GetscanType(scanType);
      // }
      //页面元素赋值
      //self.getMallCard();

      //扫码积分配置
      //self.getConsumeConfig();
      //我的积分跳转到积分详情
      // var mybonusUrl = self.domain + 'a/user/' + getApp().globalData.mallId + "/Point/List";
      //跳转到拍照申请记录
      // var applyRecordUrl = self.domain + 'a/user/' + getApp().globalData.mallId + "/ApplyRecord";

      //跳转到积分指南
      // var selfintegralGuideUrl = self.domain + 'a/user/' + getApp().globalData.mallId + "/SelfintegralGuide";
      //扫码积分
      // self.setData({
      //   mybonusUrl: mybonusUrl,//我的积分url
      //   applyRecordUrl: applyRecordUrl,//拍照记录

      // })
    },

    scanCode: function () {
      let self = this
      if (self.data.isNotMember) {
        //self.gotoOBC();
        return
      }
      common.scanQRCode(function (res) {
        console.log(res.result)
        common.checkIntegral(res.result, common)
      })
    },
    //拍照积分
    cameraBtnclick: common.throttle(function () {
      let self = this
      if (self.data.isNotMember) {
        //self.gotoOBC();
        return
      }
      if (
        self.data.mpdata.IsAutoReceiptDiscern &&
        !self.data.mpdata.IsManyPhoto &&
        !self.data.mpdata.IsUserInfo
      ) {
        self.setData({
          isAutoReceiptDiscern: self.data.mpdata.IsAutoReceiptDiscern,
        })
        self.selectComponent("#aiCamera").takealum()
      } else {
        wx.chooseImage({
          count: self.data.maxnum,
          sizeType: ["compressed"],
          sourceType: ["album", "camera"],
          success: async function (res) {
            wx.showLoading({
              title: '上传中...'
            })
            let resFiles = []
            for (let i = 0, len = res.tempFiles.length; i < len; i++) {
              try {
                let wxFilePath = await self.getCompressWxImage(res.tempFiles[i]);
                try {
                  let resFile = await common.getUploadImageData(wxFilePath);
                  if (resFile) {
                    resFiles.push(resFile)
                  }
                  wx.showLoading({
                    title: '上传中...'
                  })
                } catch (e) { }
              } catch (e) {
                return;
              }
            }
            self.isUploadUserInfo(resFiles[0]);
            self.setData({ resFiles })
          },
        })
      }
    }, 3000),
    getCompressWxImage: function (file) {
      let qlt = 0;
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
            resolve(res.tempFilePath);
          },
          fail: () => {
            reject();
          },
        });
      })
    },
    isUploadUserInfo: function (res1) {
      let self = this
      var imageUrl = res1.filePath
      var bonusImgList = []
      bonusImgList.push(imageUrl)
      wx.showLoading({
        title: "",
        mask: true,
      })
      common.invokeAPI(
        api.ApiRootUrl_User + "user/IsUploadUserInfo",
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res2) {
            wx.hideLoading()
            if (res2.m == 1) {
              if (res2.d) {
                // 跳转到用户资料页面
                //wx.hideLoading();
                common.goRoutePage(
                  getApp().globalData.domain +
                  "a/user/" +
                  getApp().globalData.mallId +
                  "/UserInfoSubmit?scanType=" +
                  self.data.scanType +
                  "&PosTicketPhoto=" +
                  imageUrl +
                  "&resFiles=" +
                  encodeURIComponent(self.data.resFiles.map(m => m.filePath))
                )
              } else {
                // 直接返回成功
                //wx.hideLoading();
                common.invokeAPI(
                  api.ApiRootUrl_User + "user/RegisterPosTicket",
                  {
                    MallID: getApp().globalData.mallId,
                    PosTicketPhotoList: bonusImgList,
                  },
                  {
                    successCallback: function (res) {
                      // wx.hideLoading();
                      if (res.m == 1) {
                        common.goRoutePage(
                          getApp().globalData.domain +
                          "a/user/" +
                          getApp().globalData.mallId +
                          "/SelfIntegralOK?scanType=" +
                          self.data.scanType,
                          "reLaunch",
                        )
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
                  },
                )
              }
            }
          },
          errorCallback: function (res) {
            wx.hideLoading()
          },
        },
      )
    },
    gotoOBC: function (message) {
      let self = this
      let localurl =
        self.domain + "a/user/" + getApp().globalData.mallId + "/selfintegral"
      var url =
        self.domain +
        "a/user/" +
        getApp().globalData.mallId +
        "/obc?redirectUrl=" +
        encodeURIComponent(localurl)
      common.goRoutePage(url, "reLaunch")
    },

    //扫码积分配置
    getConsumeConfig: function () {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_User + "user/GetConsumeConfig",
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            if (!common.isNullOrEmpty(res.d)) {
              var data = res.d
              if (!common.isNullOrEmpty(res.d.ConsumeDesc)) {
                data.ConsumeDesc = data.ConsumeDesc
              } else {
                data.ConsumeDesc = ""
              }
              //跳转到积分指南
              var selfintegralGuideUrl =
                getApp().globalData.domain +
                "a/user/" +
                getApp().globalData.mallId +
                "/SelfintegralGuide"
              var nomorlDes = "不知如何" + getApp().globalData.jifen + "？看看"
              var lightDes = "自助" + getApp().globalData.jifen + "指南"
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
    getMallCard: function () {
      let self = this
      wx.showLoading({
        title: "",
      })
      common.invokeAPI(
        api.ApiRootUrl_User + "user/GetMallCardInfo",
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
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
                cardnoformat += cardnoArr[i] + " "
              }
            }
            data.cardnoformat = cardnoformat
            var img
            if (res.d.CardPhoto && res.d.CardPhoto.length > 0) {
              img = common.formatImgUrl(res.d.CardPhoto, 710, 420)
            } else {
              img = self.domain_res + "mobile/css/1.0.0/images/card.png"
            }
            data.img = img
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
        },
      )
    },

    aiChooseImage: function () { },
    // 弹出自助积分说明
    showPop() {
      this.setData({
        isShowpop: !this.data.isShowpop,
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({ jifen: getApp().globalData.jifen })
      this.getVersion()
    },

    getVersion() {
      const self = this

      const whiteList = [12240, 11249, 12195, 13169] //天津金茂汇,青岛金茂湾购物中心,青岛金茂览秀城直接走标准页面处理
      const mid = getApp().globalData.mallId

      if(whiteList.includes(mid)) {
        common.goRoutePage(`${self.domain}a/custom/${getApp().globalData.mallId}/ocr/index`, "redirectTo")
        return
      }
      
      common.invokeAPI(
        getApp().globalData.domain + "api/photobonus/Ticket/GetBonusVersion",
        {
          mallId: getApp().globalData.mallId,
        },
        {
          successCallback(res) {
            if (res?.d?.data) {
              if (res.d.data == "V2") {
                common.goRoutePage(`${self.domain}a/custom/${getApp().globalData.mallId}/ocr/index`, "redirectTo")
                return
              }
            }
            self.setData({ pageLoading: false })
          },
          errorCallback(res) {
            self.setData({ pageLoading: false })
          },
        },
      )
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      //this.getdata();//暂时没有扫码积分
    },
    getMallExtentionConfig: function () {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: "BFJM_SelfPoint_Description",
      }
      common.invokeAPI(
        _this.domain + "api/custom/MallExtentionConfig/GetMallExtentionConfig",
        postData,
        {
          successCallback: function (res) {
            if (res.d) {
              var ConfigValue = res.d.ConfigValue
              _this.setData({
                articleID: ConfigValue,
              })
              _this.getArticleDetail()
            }
          },
        },
      )
    },
    //获取文章
    getArticleDetail: function () {
      var self = this
      if (self.data.articleID != 0) {
        var postData = {
          MallID: getApp().globalData.mallId,
          ID: self.data.articleID,
        }
        common.invokeAPI(
          getApp().globalData.domain + "api/content/Article/GetDetail",
          postData,
          {
            successCallback: function (res) {
              if (res.d) {
                var article = res.d
                self.setData({
                  selfPointDescription: article.c,
                })
              }
            },
          },
        )
      }
    },
    //初始化用户积分资料
    initBonusData: function () {
      let self = this;
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetMallBonusConfig', { MallID: getApp().globalData.mallId }, {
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
          common.showToast(common.errMsg(res.e));
        }
      })

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      // this.getMallCard()
      this.getMallExtentionConfig()
      this.initBonusData()

      if (
        getApp().globalData.mallId == 11258 ||
        getApp().globalData.mallId == 11255 ||
        getApp().globalData.mallId == 11257 ||
        getApp().globalData.mallId == 11256 ||
        getApp().globalData.mallId == 13137
      ) {
        this.setData({
          JMType: 2,
          popStatus: true,
        })
        if (
          getApp().globalData.mallId == 11257 ||
          getApp().globalData.mallId == 11256
        ) {
          this.setData({
            JMDescribeType: 5, // 南京金茂 金茂丽江
          })
        }
      } else if (
        getApp().globalData.mallId == 11231 ||
        getApp().globalData.mallId == 10008
      ) {
        this.setData({
          JMType: 1,
          popStatus: true,
          JMDescribeType: 1, //长沙金茂，读取配置
        })
      } else if (getApp().globalData.mallId == 11230) {
        this.getdata()
        this.setData({
          JMType: 3,
          popStatus: true,
          JMDescribeType: 1, //长沙金茂，读取配置
        })
      } else if (
        getApp().globalData.mallId == 13169 ||
        getApp().globalData.mallId == 11249 ||
        getApp().globalData.mallId == 10276 ||
        getApp().globalData.mallId == 12195
      ) {
        this.getdata()
        this.setData({
          JMType: 3,
          popStatus: true,
          JMDescribeType: 3, //青岛金茂
        })
      } else if (getApp().globalData.mallId == 12240) {
        this.getdata()
        this.setData({
          JMType: 4,
          popStatus: true,
          JMDescribeType: 1, //长沙金茂，读取配置
        })
      } else if (getApp().globalData.mallId == 11927) {
        this.getdata()
        this.setData({
          JMType: 5,
          popStatus: false,
          JMDescribeType: 1, //长沙金茂，读取配置
        })
      } else {
        //如没有特殊要求，则直接复用长沙金茂
        this.setData({
          JMType: 1,
          popStatus: true,
          JMDescribeType: 1, //长沙金茂，读取配置
        })
      }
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

    // /**
    //  * 用户点击右上角分享
    //  */
    // onShareAppMessage: function () {

    // }
  }),
)
