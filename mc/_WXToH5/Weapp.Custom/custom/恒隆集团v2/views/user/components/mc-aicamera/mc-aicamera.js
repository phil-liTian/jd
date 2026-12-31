// components/mc-camera/mc-camera.js
var common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const baseBehavior = require('../../../../utils/behavior/baseBehavior.js')

Component({
  options: {
    addGlobalClass: true,
  },
  behaviors: [baseBehavior],

  /**
   * 组件的初始数据
   */
  data: {
    isShow: false,
    photo: true,
    discern: false,
    url: '',
    bottom: -750,
    status: 1,
    top: '',
    receiptRes: {},
    imagedata: {},
    resultTips: '',
    timecountDown: 5,
    timeInterval: '',
    chooseimage: '',
    seaMoreTips: '',
    submitSuccessTips: '',
    cancelStatus: false,
    authPop: false,
    aiMainBGColor: '',
    dotList: [
      {
        x: 10,
        y: 10,
        delay: 1.3,
      },
      {
        x: 110,
        y: 410,
        delay: 2.3,
      },
      {
        x: 10,
        y: 310,
        delay: 3.1,
      },
      {
        x: 210,
        y: 210,
        delay: 0.3,
      },
      {
        x: 610,
        y: 110,
        delay: 4.2,
      },
      {
        x: 70,
        y: 210,
        delay: 5.9,
      },
      {
        x: 510,
        y: 40,
        delay: 3.2,
      },
      {
        x: 10,
        y: 10,
        delay: 1.8,
      },
      {
        x: 190,
        y: 410,
        delay: 0.3,
      },
      {
        x: -40,
        y: 310,
        delay: 2.1,
      },
      {
        x: 310,
        y: 210,
        delay: 0.9,
      },
      {
        x: 510,
        y: 160,
        delay: 5.3,
      },
      {
        x: 170,
        y: 310,
        delay: 3.2,
      },
      {
        x: 550,
        y: 60,
        delay: 2.1,
      },
      {
        x: 190,
        y: 720,
        delay: 0.8,
      },
      {
        x: 240,
        y: 390,
        delay: 2.7,
      },
      {
        x: 390,
        y: 230,
        delay: 0,
      },
      {
        x: 510,
        y: -160,
        delay: 1,
      },
      {
        x: 200,
        y: 610,
        delay: 6,
      },
      {
        x: 500,
        y: 660,
        delay: 2,
      },
    ],
    statusArray: {
      status4: [201, 202],
      status5: [203],
      status6: [204],
      status7: [212, 216, 217, 218, 222, 223, 224, 226, 227, 228, 230, 231, 240, 241, 242],
    },
    // eslint-disable-next-line max-len
    tipConDefault: `您可以调整拍摄环境或角度重拍一张（请保持小票平整、光线充足、背景干净，并确保小票无遮挡、阴影或涂改；拍摄内容需包含完整店铺信息、消费时间、消费金额及消费单号；如果小票过长，可折叠商品明细部分）。

    您也可以继续提交这张小票，我们将安排人工进行审核。`,
    tipPopCon: '',
    tipPopTitle: '抱歉未能准确识别您的小票',
    isTipPopShow: false,
    isRule: false,
    isShopRulePIC: false,
    isPrevSelectShop: false,
    selecedShop: false,
    isShowShopList: false,
    isShowShopItem: false,
    isSupplementVoucherPic: false,
    voucherPic: '',
    statusBarHeight: getApp().globalData.statusBarHeight,
    homeUrl: getApp().globalData.homePageUrl,
    searchList: [],
    shopData: {},
    scanType: -1,
    bottomStyle: '',
    maxh: '850',
    minh: '100',
    focus: true,
    statusStr: '正在上传...',
    recommendData: {},
    ShopTicketGuideList: [],
    subscribeMessageConfig: [
      {
        msgkey: 501,
        template: null,
      },
      {
        msgkey: 502,
        template: null,
      },
    ],
    IsSkipConfirmPage: false, // 是否跳过识别结果确认页
    consumeConfigData: {}, // 扫码积分配置数据
    urldata: {}, // 页面跳转地址
    mybonusUrl: '', // 我的积分url
    applyRecordUrl: '', // 拍照记录
    isNotMember: true, // 判断是否开卡
    mpdata: {},
    isOpenInvoiceDiscern: false,// 是否支持小票ai识别
    isInvoiceAutomaticPass: false, // 是否自动审核通过
  },

  /**
   * 组件的方法列表
   */
  methods: {
    takePhotoAgain: function () {
      this.takealum()
      // this.setData({
      //   url: '',
      //   status: 1,
      //   bottom:-750
      // })
    },
    takePhoto () {
      const ctx = wx.createCameraContext()
      ctx.takePhoto({
        quality: 'high',
        success: res => {
          this.setData({
            url: res.tempImagePath,
            status: 2,
            chooseimage: [res.tempImagePath],
            cancelStatus: false,
            timecountDown: 5,
          })
        },
      })
    },
    voucherPicUpdate: function () {
      let self = this
      wx.chooseImage({
        count: 1,
        sizeType: ['original'],
        sourceType: ['camera', 'album'],
        success: function (res) {
          var tempFiles = res.tempFiles
          self.compressImage(tempFiles, true)
        },
        fail: function (res) {
          console.log('=====================chooseImage.fail')
          console.log(res)
          if (res.errMsg.search('fail cancel') == -1) {
            common.showToast(`图片选取失败 ：${res.errMsg}`)
          }
        },
      })
    },
    // 相册选取
    takealum () {
      let self = this
      // self.triggerEvent(aiChooseImage);
      self.setData({
        url: '',
        status: 1,
        isTipPopShow: false,
        seaMoreTips: self.data.isSupplementVoucherPic ? '添加补充信息' : self.data.isPrevSelectShop ? '选择商户' : self.data.seaMoreTips,
      })
      wx.chooseImage({
        count: 1,
        sizeType: ['original'],
        sourceType: ['camera', 'album'],
        success: function (res) {
          self.setData({
            aiMainBGColor: '#000',
            statusStr: '正在上传...',
          })
          self.changeStatus(3, -750)
          var tempFiles = res.tempFiles
          self.compressImage(tempFiles)
        },
        fail: function (res) {
          self.setData({
            aiMainBGColor: '',
          })
          console.log('=====================chooseImage.fail')
          console.log(res)
          if (res.errMsg.search('fail cancel') == -1) {
            common.showToast(`图片选取失败 ：${res.errMsg}`)
          }
          self.backcancel()
          self.setData({
            isShow: false,
          })
        },
      })
    },

    compressImage: function (arrPath, isVoucherPic) {
      var self = this
      var qlt = 0
      var path = null
      arrPath.forEach((item, index, array) => {
        path = item.path
        if (item.size <= 1024 * 500) {
          qlt = 100
        } else if (item.size <= 1024 * 1024 * 1) {
          qlt = 80
        } else if (item.size <= 1024 * 1024 * 2) {
          qlt = 50
        } else if (item.size <= 1024 * 1024 * 3) {
          qlt = 40
        } else if (item.size <= 1024 * 1024 * 5) {
          qlt = 30
        } else {
          qlt = 20
        }
        wx.compressImage({
          src: path, // 图片路径
          quality: qlt, // 压缩质量
          success: function (res) {
            var tempFilePath = res.tempFilePath
            if (isVoucherPic) {
              self.setData({
                // voucherPic: tempFilePath.split(','),
                voucherPicUrl: tempFilePath,
              })
              self.setImgData(tempFilePath.split(','), isVoucherPic)
              return
            }
            self.setData({
              chooseimage: tempFilePath.split(','),
              url: tempFilePath,
              cancelStatus: false,
              timecountDown: 5,
            })
            self.setImgData(tempFilePath.split(','))
          },
          fail: function (res) {
            common.showToast(`图片压缩失败 ：${res.errMsg}`)
            self.backcancel()
          },
        })
      })
    },
    // 用户授权失败弹出提示框
    autherror: function () {
      let self = this
      self.setData({
        authPop: true,
        status: 10,
      })
    },

    // 权限设置开启
    authset: function () {
      console.log(111)
      let self = this
      self.setData({
        isShow: false,
      })
      wx.openSetting({
        success: function (res) {
          console.log(res)
          self.setData({
            isShow: true,
            authPop: false,
          })
          if (res.authSetting['scope.camera']) {
            self.setData({
              url: '',
              status: 1,
            })
          } else {
            self.canceltake()
            self.setData({
              url: '',
              status: 1,
            })
          }
        },
        fail: function (res) {
          self.setData({
            isShow: true,
            authPop: false,
          })
          console.log(res)
          // self.canceltake();
        },
      })
    },
    // 使用图片
    usePhoto: common.throttle(function () {
      this.setData({
        statusStr: '正在上传...',
      })
      this.changeStatus(3, -750)
      this.setImgData([this.data.url])
      // setTimeout(() => {
      //   this.changeStatus(4, -600)
      // }, 3000)
    }),
    // 设置图片值
    setImgData: function (arr, isVoucherPic) {
      let self = this
      var fs = wx.getFileSystemManager(),
        base64Array = []
      arr.forEach((item, index, array) => {
        let base64 = [`data:image/jpg;base64,${fs.readFileSync(item, 'base64')}`]
        base64Array = base64Array.concat(base64)
      })
      common.uploadBase64('1.jpg', common.img_folder, base64Array[0], {
        successCallback: function (res) {
          if (isVoucherPic) {
            self.setData({
              voucherPic: res,
            })
            console.log(JSON.stringify(self.data.voucherPic))
            return
          }
          self.setData({
            imagedata: res,
          })
          if (self.data.isPrevSelectShop || self.data.isSupplementVoucherPic) {
            self.changeStatus(99, 0)
          } else {
            self.isUploadUserInfo(res)
          }
        },
        errorCallback: function (res) {
          wx.hideLoading()
          console.log(res)
          common.showToast('图片上传失败请重试')
          self.backcancel()
        },
      })
    },
    // 图象识别接口
    isUploadUserInfo: function (res1) {
      let self = this
      common.invokeAPI(
        `${getApp().globalData.domain}api/receiptdiscern/receiptdiscernV2/receiptdiscernV2`,
        {
          MallID: getApp().globalData.mallId, //
          ImageUrl: res1.filePath,
        },
        {
          successCallback: function (res) {
            console.log(`返回结果${res}`)
          },
          errorCallback: function (res) {
            wx.hideLoading()
            console.log('返回结果', res)
            if (common.isNullOrEmpty(res)) {
              self.changeStatus(-1, 0)
              self.setData({
                resultTips: '您可以继续提交这张小票，我们将安排人工进行审核，或者您也可以重拍一张试试。感谢您的理解！',
              })
            } else {
              if (self.data.cancelStatus) {
                self.takePhotoAgain()
              } else {
                var data = res.d

                if (!common.isNullOrEmpty(data) && !common.isNullOrEmpty(data.OcrDataList)) {
                  for (var i in data.OcrDataList) {
                    var item = data.OcrDataList[i]
                    if (item.Key == 'shop') {
                      data.shopname = item.Value
                      data.shopid = item.RefID
                    }
                    if (item.Key == 'money') {
                      data.money = item.Value
                    }
                    if (item.Key == 'date') {
                      data.shopdate = common.dateFormat(item.Value, 'yyyy年MM月dd日 HH:mm:ss')
                    }
                  }
                }
                res.d = data
                self.setData({
                  receiptRes: res,
                  resultTips: res.e,
                })
                // 201，202,203,204,205   对应 产品的r1 到r5 成功是203
                // eslint-disable-next-line max-len
                // 识别状态1：结果准确可提交，2：金额过大，3:超过可积分时间，4：识别失败,5:超过商场单日识别上限，6：超过用户单日识别上限,7:商场不支持自动识别,8:商户不参与积分，9：小票不参与积分，10：小票模板配置不存在
                let statusArray = self.data.statusArray
                if (statusArray.status4.indexOf(res.m) > -1) {
                  self.changeStatus(4, 0)
                } else if (statusArray.status5.indexOf(res.m) > -1) {
                  if (self.data.IsSkipConfirmPage) {
                    setTimeout(() => {
                      self.submitAIresultHandle()
                    })
                  } else {
                    self.changeStatus(5, 0)
                    self.timedCount()
                  }
                } else if (statusArray.status6.indexOf(res.m) > -1) {
                  self.changeStatus(6, 0)
                } else if (statusArray.status7.indexOf(res.m) > -1) {
                  self.changeStatus(7, 0)
                }
              }
            }
          },
        }
      )
    },
    backcancel: function () {
      this.setData({
        aiMainBGColor: '',
        isShow: false,
        url: '',
        selecedShop: false,
        searchList: [],
        shopData: {},
        bottomStyle: '',
        voucherPic: '',
        isVoucherPic: false,
        voucherPicUrl: '',
        maxh: '850',
        minh: '100',
      })
      this.changeStatus(1, -750)
    },
    // 取消拍照
    canceltake: function () {
      this.setData({
        isShow: false,
      })
    },
    // 识别时候取消
    catchDiscern () {
      this.setData({
        cancelStatus: true,
      })
      this.changeStatus(1, -750)
    },
    changeStatus: function (status, bottom) {
      this.setData({
        status: status,
        bottom: bottom,
      })
    },
    // 倒计时
    timedCount: function () {
      var self = this
      var timesInterval = setInterval(function () {
        var times = self.data.timecountDown
        if (times == 0) {
          clearInterval(timesInterval)
          return false
        } else {
          times = times - 1
        }
        self.setData({
          timecountDown: times,
        })
      }, 1000)
    },
    async humanreviewHanlde () {
      await this.requestSubscribeMessageByMsgkey(502)
      this.humanreview()
    },
    // 提交人工审核
    humanreview: common.throttle(function () {
      this.setData({
        isTipPopShow: false,
      })

      let self = this
      var imageUrl = self.data.imagedata.filePath
      var checkcode = ''
      if (
        !common.isNullOrEmpty(self.data.receiptRes) &&
        !common.isNullOrEmpty(self.data.receiptRes.d) &&
        !common.isNullOrEmpty(self.data.receiptRes.d.CheckCode)
      ) {
        checkcode = self.data.receiptRes.d.CheckCode
      }
      wx.showLoading({
        title: '',
        mask: true,
      })
      let postData = {
        MallID: getApp().globalData.mallId,
        CheckCode: checkcode,
        IsInvoiceAutomaticPass: false,
        PosTicketPhotoList: [imageUrl],
      }
      if (this.data.isSupplementVoucherPic) {
        postData.PosTicketPhotoList.push(this.data.voucherPic.filePath)
        postData.PosTicketPhoto = this.data.voucherPic.filePath
      }
      common.invokeAPI(`${api.ApiRootUrl_User}user/RegisterPosTicketAutoV2`, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          if (res.m == 1) {
            self.setData({
              // eslint-disable-next-line max-len
              submitSuccessTips: `我们将尽快为您完成${getApp().globalData.jifen}审核，请保留您的小票直至确认${getApp().globalData.jifen}成功！`,
            })
            self.changeStatus(100, 0)
          }
        },
        errorCallback: function (res) {
          wx.hideLoading()
          if (common.isNullOrEmpty(res)) {
            common.showToast('系统超时')
          } else {
            self.setData({
              submitSuccessTips: res.e,
            })
            self.changeStatus(101, 0)
          }
          // common.showToast(res.e);
        },
      })
    }),
    // 查看申请记录
    seerecord: function () {
      common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointWaitReview`)
    },
    backHome: function () {
      common.goHomePage('reLaunch')
    },

    // },
    // 查看更多
    seeMore (e) {
      if (this.data.status == 99) {
        return
      }
      let self = this
      var type = e.currentTarget.dataset.btntype
      var bottom = self.data.bottom == 0 ? -652 : type == 1 ? self.data.bottom : 0
      // bottom == -652 && self.data.status == 6 ? bottom = -640 :'';
      // bottom == -652 && self.data.status == 4 ? bottom = -600 :'';
      var seemoretips = ''
      self.setData({
        seaMoreTips: seemoretips,
        bottomStyle: bottom != 0 ? 'none' : 'block',
        maxh: bottom != 0 ? '200' : this.data.recommendData.Photo ? '850' : '700',
        minh: bottom != 0 ? '100' : this.data.recommendData.Photo ? '850' : '700',
      })
      this.changeStatus(this.data.status, bottom)
    },
    async submitAIresultHandle () {
      await this.requestSubscribeMessageByMsgkey(501)
      this.submitAIresult()
    },
    // 提交
    submitAIresult: common.throttle(function () {
      let self = this
      wx.showLoading({
        title: '',
        mask: true,
      })
      var imageUrl = self.data.imagedata.filePath
      let postData = {
        MallID: getApp().globalData.mallId,
        CheckCode: self.data.receiptRes.d.CheckCode,
        IsInvoiceAutomaticPass: true,
        PosTicketPhotoList: [imageUrl],
      }
      if (this.data.isSupplementVoucherPic) {
        postData.PosTicketPhotoList.push(this.data.voucherPic.filePath)
        postData.PosTicketPhoto = this.data.voucherPic.filePath
      }
      common.invokeAPI(`${api.ApiRootUrl_User}user/RegisterPosTicketAutoV2`, postData, {
        successCallback: res => {
          wx.hideLoading()
          if (res.m == 1) {
            self.setData({
              submitSuccessTips: `系统将自动为您完成消费${getApp().globalData.jifen}！请保留您的小票直至确认${getApp().globalData.jifen}成功！`,
            })
            self.changeStatus(100, 0)
          }
        },
        errorCallback: function (res) {
          wx.hideLoading()
          if (common.isNullOrEmpty(res)) {
            common.showToast('系统超时')
          } else {
            if (res.m == 3 || res.m == 8) {
              self.setData({
                resultTips:
                  res.m == 3
                    ? '抱歉，系统检测到您的这张小票已成功提交，无需再次提交。感谢您的理解！'
                    : '抱歉，系统检测到您的这笔订单已经被其他用户使用，无法再次提交。感谢您的理解！',
              })
              self.changeStatus(102, 0)
            } else {
              self.setData({
                submitSuccessTips: res.e,
              })
              self.changeStatus(101, 0)
            }
          }
        },
      })
    }),
    // 商户积分规则
    getShopRule: common.throttle(function (item) {
      let self = this
      wx.showLoading({
        title: '',
        mask: true,
      })
      let shopId
      let shopName
      if (item.ID && item.Name) {
        shopId = item.ID
        shopName = item.Name
      } else if (this.data.status == 99 && this.data.selecedShop) {
        shopId = this.data.shopData.ID
        shopName = this.data.shopData.Name
      } else {
        shopId = this.data.receiptRes.d.shopid
        shopName = this.data.receiptRes.d.shopname
      }

      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetRVShopRuleConfig`,
        {
          MallID: getApp().globalData.mallId,
          ShopID: shopId,
        },
        {
          successCallback: function (res) {
            wx.hideLoading()
            let rule = '暂无配置'
            if (res.m == 1 && res.d && !common.isNullOrEmpty(res.d.BonusRuleGuideDefinition)) {
              rule = res.d.BonusRuleGuideDefinition
            }
            self.setData({
              isTipPopShow: true,
              isRule: true,
              isShopRulePIC: true,
              tipPopCon: rule,
              tipPopTitle: `${shopName}`,
              ShopTicketGuideList: res.d.ShopTicketGuideList
                ? res.d.ShopTicketGuideList.map(m => {
                    if (m.Thumbnail) {
                      m.Thumbnail = common.formatImgUrl(m.Thumbnail, null, null, 3, 100, '_row')
                    }
                    return m
                  })
                : [],
            })
          },
          errorCallback: function (res) {
            wx.hideLoading()
            if (common.isNullOrEmpty(res)) {
              common.showToast('系统超时')
            } else {
              common.showToast(res.e)
            }
          },
        }
      )
    }),
    // 商场规则配置信息
    getMallRule: common.throttle(function () {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetRVMallRuleConfig`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            if (res.m == 1 && res.d) {
              self.setData({
                isPrevSelectShop: res.d.IsPrevSelectShop,
                seaMoreTips: res.d.IsSupplementVoucherPic ? '添加补充信息' : res.d.IsPrevSelectShop ? '选择商户' : self.data.seaMoreTips,
                isSupplementVoucherPic: res.d.IsSupplementVoucherPic,
                supplementVoucherGuide: res.d.SupplementVoucherGuide,
                IsSkipConfirmPage: res.d.IsSkipConfirmPage,
                isInvoiceAutomaticPass: res.d.IsInvoiceAutomaticPass,
              })
            }
          },
          errorCallback: function (res) {
            wx.hideLoading()
            if (common.isNullOrEmpty(res)) {
              common.showToast('系统超时')
            } else {
              common.showToast(res.e)
            }
          },
        }
      )
    }),
    searchTap: function () {
      this.setData({
        focus: true,
      })
    },
    closepop: function () {
      this.setData({
        isTipPopShow: false,
        isShopRulePIC: false,
      })
    },
    resultTipPop: function () {
      this.setData({
        isTipPopShow: true,
        isRule: false,
        tipPopCon: this.data.tipConDefault,
        tipPopTitle: '抱歉未能准确识别您的小票',
      })
    },
    closeShopList: function () {
      this.setData({
        isShowShopList: false,
        isShowShopItem: false,
      })
    },
    backToHome: function () {
      common.goRoutePage(this.data.homeUrl, 'reLaunch')
    },
    showShopListNoShop: function () {
      this.setData({
        isShowShopList: true,
        isShowShopItem: true,
      })
      this.getShopList()
    },
    showShopList: function () {
      this.setData({
        isShowShopList: true,
      })
      this.getShopList()
    },
    onKeyInput: function (e) {
      let value = e.detail.value
      this.getShopList(value)
      // if (!common.isNullOrEmpty(value)) {
      // } else {
      //   this.setData({
      //     searchList: [],
      //   })
      // }
    },
    onKeyBlur: function (e) {
      this.setData({
        focus: false,
      })
    },
    getShopList: function (shopname) {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetReceiptShopList`,
        {
          MallID: getApp().globalData.mallId,
          ShopName: shopname,
        },
        {
          successCallback: function (res) {
            if (res.m == 1) {
              for (var i in res.d) {
                switch (res.d[i].ReceiptShopBonusType) {
                  case 1:
                    res.d[i].state = ''
                    break
                  case 2:
                    res.d[i].state = ''
                    res.d[i].tips = `该商户需人工审核${getApp().globalData.jifen}`
                    break
                  case 3:
                    res.d[i].state = ''
                    res.d[i].tips = `该商户需人工审核${getApp().globalData.jifen}`
                    break
                  case 4:
                    res.d[i].state = 'disabled'
                    res.d[i].tips = `该商户需服务台${getApp().globalData.jifen}`
                    break
                  case 5:
                    res.d[i].state = 'disabled'
                    res.d[i].tips = `该商户需扫码${getApp().globalData.jifen}`
                    break
                  case 6:
                    res.d[i].state = 'disabled'
                    res.d[i].tips = `该商户不参与拍照${getApp().globalData.jifen}`
                    break
                  default:
                    res.d[i].state = 'disabled'
                }
              }
              wx.createSelectorQuery()
                .in(self)
                .select('#search')
                .boundingClientRect()
                .exec(res => {
                  if (res[0] == null) return
                  let searchH = res[0].height
                  let height = wx.getSystemInfoSync().windowHeight - searchH - self.data.statusBarHeight - 60
                  self.setData({
                    height: height,
                  })
                })
              self.setData({
                searchList: res.d,
              })
            }
          },
          errorCallback: function (res) {
            if (common.isNullOrEmpty(res)) {
              common.showToast('系统超时')
            } else {
              common.showToast(res.e)
            }
          },
        }
      )
    },
    shopSelect: function (e) {
      let index = e.currentTarget.dataset.index
      if (this.data.isShowShopItem) {
        this.getShopRule(this.data.searchList[index])
        return
      }
      let type = this.data.searchList[index].ReceiptShopBonusType
      if (type == 1 || type == 2 || type == 3) {
        let subTxt = '提交人工审核'
        if (type == 1) {
          subTxt = '提交自动审核'
        }
        this.setData({
          shopData: this.data.searchList[index],
          isShowShopList: false,
          selecedShop: true,
          searchList: [],
          subTxt: subTxt,
        })
      }
    },
    // 选完商户后的提交
    submit: function () {
      if (this.data.isSupplementVoucherPic && common.isNullOrEmpty(this.data.voucherPicUrl)) {
        return
      }
      if (!this.data.isPrevSelectShop) {
        this.setData({
          seaMoreTips: '',
          statusStr: '正在识别...',
        })
        this.changeStatus(3, -750)
        this.isUploadUserInfo(this.data.imagedata)
        return
      }
      if (!this.data.selecedShop) {
        return
      }
      if (this.data.shopData.ReceiptShopBonusType == 1) {
        this.setData({
          seaMoreTips: '',
          statusStr: '正在识别...',
        })
        this.changeStatus(3, -750)
        this.isUploadUserInfo(this.data.imagedata)
      } else {
        wx.showLoading({
          title: '',
          mask: true,
        })
        let self = this
        var imageUrl = this.data.imagedata.filePath
        var bonusImgList = []
        bonusImgList.push(imageUrl)
        if (this.data.isSupplementVoucherPic) {
          bonusImgList.push(this.data.voucherPic.filePath)
        }
        common.invokeAPI(
          `${api.ApiRootUrl_User}user/RegisterPosTicket`,
          {
            MallID: getApp().globalData.mallId,
            PosTicketPhotoList: bonusImgList,
            ShopID: this.data.shopData.ID,
            ShopName: this.data.shopData.Name,
          },
          {
            successCallback: function (res) {
              wx.hideLoading()
              if (res.m == 1) {
                let url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/SelfIntegralOK?scanType=${self.data.scanType}`
                common.goRoutePage(url, 'reLaunch')
              }
            },
            errorCallback: function (res) {
              wx.hideLoading()
              // 如果没有会员卡的话，就跳转到开卡页面
              if (res.m == 403) {
                let localurl = `${getApp().globalData.domain.domain}a/user/${getApp().globalData.mallId}/selfintegral`
                var url = `${getApp().globalData.domain.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(localurl)}`
                common.goRoutePage(url, 'reLaunch')
              } else {
                common.showToast(common.errMsg(res.e))
              }
            },
          }
        )
      }
    },
    openScanCode () {
      common.scanQRCode(function (res) {
        common.checkIntegral(res.result, common)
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
            // self.GetscanType(scanType);
          },
        })
      }
  
      // 扫码积分配置
      self.getConsumeConfig()
      // 我的积分跳转到积分详情
      var mybonusUrl = `${self.domain}a/user/${getApp().globalData.mallId}/Point/List`
      // 跳转到拍照申请记录
      var applyRecordUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointWaitReview`
      // 扫码积分
      self.setData({
        mybonusUrl: mybonusUrl, // 我的积分url
        applyRecordUrl: applyRecordUrl, // 拍照记录
      })
  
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
    // 拍照积分
    openCamera: common.throttle(async function () {
      let self = this
      if (self.data.isNotMember) {
        return
      }
      self.setData({
        isShow: true,
      })
      if (self.data.mpdata.IsOpenInvoiceDiscern && self.data.isInvoiceAutomaticPass) {
        self.setData({
          isOpenInvoiceDiscern: self.data.mpdata.IsOpenInvoiceDiscern,
        })
        self.takealum()
      } else {
        await self.requestSubscribeMessageByMsgkey(500)
        wx.chooseImage({
          count: 1,
          sourceType: ['album', 'camera'],
          success: async function (res) {
            let file = res.tempFiles[0]
            try{
              let wxFilePath = await common.getCompressWxImage(file)
              try{
                wx.showLoading({
                  title: '上传中...',
                })
                let resFile = await common.getUploadImageData(wxFilePath)
                wx.hideLoading()
                self.isUploadUserInfo(resFile)
              }catch(e){}
            }catch(e){}
          },
          fail: function (res) {
            if (res.errMsg.search('fail cancel') == -1) {
              common.showToast(`图片选取失败 ：${res.errMsg}`)
            }
            self.setData({
              isShow: false,
            })
          },
        })
      }
    }, 3000),
    openScanCode () {
      const self = this
      if (self.data.isNotMember) {
        return
      }
      common.scanQRCode(function (res) {
        common.checkIntegral(res.result, common)
      })
    },
    // 图象识别接口
    isUploadUserInfo: function (res1) {
      let self = this
      common.invokeAPI(
        `${getApp().globalData.domain}api/receiptdiscern/receiptdiscernV2/receiptdiscernV2`,
        {
          MallID: getApp().globalData.mallId, //
          ImageUrl: res1.filePath,
        },
        {
          successCallback: function (res) {
            console.log(`返回结果${res}`)
          },
          errorCallback: function (res) {
            wx.hideLoading()
            console.log('返回结果', res)
            if (common.isNullOrEmpty(res)) {
              self.changeStatus(-1, 0)
              self.setData({
                resultTips: '您可以继续提交这张小票，我们将安排人工进行审核，或者您也可以重拍一张试试。感谢您的理解！',
              })
            } else {
              if (self.data.cancelStatus) {
                self.takePhotoAgain()
              } else {
                var data = res.d

                if (!common.isNullOrEmpty(data) && !common.isNullOrEmpty(data.OcrDataList)) {
                  for (var i in data.OcrDataList) {
                    var item = data.OcrDataList[i]
                    if (item.Key == 'shop') {
                      data.shopname = item.Value
                      data.shopid = item.RefID
                    }
                    if (item.Key == 'money') {
                      data.money = item.Value
                    }
                    if (item.Key == 'date') {
                      data.shopdate = common.dateFormat(item.Value, 'yyyy年MM月dd日 HH:mm:ss')
                    }
                  }
                }
                res.d = data
                self.setData({
                  receiptRes: res,
                  resultTips: res.e,
                })
                // 201，202,203,204,205   对应 产品的r1 到r5 成功是203
                // eslint-disable-next-line max-len
                // 识别状态1：结果准确可提交，2：金额过大，3:超过可积分时间，4：识别失败,5:超过商场单日识别上限，6：超过用户单日识别上限,7:商场不支持自动识别,8:商户不参与积分，9：小票不参与积分，10：小票模板配置不存在
                let statusArray = self.data.statusArray
                if (statusArray.status4.indexOf(res.m) > -1) {
                  self.changeStatus(4, 0)
                } else if (statusArray.status5.indexOf(res.m) > -1) {
                  if(self.data.IsSkipConfirmPage) {
                    setTimeout(() => {
                      self.submitAIresultHandle()
                    })
                  }else {
                    self.changeStatus(5, 0)
                    self.timedCount()
                  }
                } else if (statusArray.status6.indexOf(res.m) > -1) {
                  self.changeStatus(6, 0)
                } else if (statusArray.status7.indexOf(res.m) > -1) {
                  self.changeStatus(7, 0)
                }

              }
            }
          },
        }
      )
    },
    gotoOBC: function (message) {
      let self = this
      let localurl = `${self.domain}a/user/${getApp().globalData.mallId}/selfintegral`
      var url = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(localurl)}`
      common.goRoutePage(url, 'reLaunch')
    },
    getMallCard: function () {
      let self = this
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetMallCardInfo`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            self.setData({
              isNotMember: false,
            })
          },
        }
      )
    },
    initFunc () {
      if(!common.isLogin()) return
      this.getMallRule()
      this.getMallCard()
      this.setData({
        top: `${getApp().globalData.statusBarHeight + 54}px`,
        jifen: getApp().globalData.jifen,
      })
      this.getdata()
    },
  },
  ready () {
    this.initFunc()
  },
})
