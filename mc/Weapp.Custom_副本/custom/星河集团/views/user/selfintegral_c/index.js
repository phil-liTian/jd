const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import { getModulesByName } from '../../../extra/apis/common.js'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showPhotoTemp: false,
      isShowPhotoType: false,
      windowHeight: getApp().globalData.windowHeight,
      scanType: -1, //
      consumeConfigData: {}, // 扫码积分配置数据
      urldata: {}, // 页面跳转地址
      mybonusUrl: '', // 我的积分url
      applyRecordUrl: '', // 拍照记录
      isNotMember: true, // 判断是否开卡
      mpdata: {},
      isOpenInvoiceDiscern: false, // 是否支持小票ai识别
      isInvoiceAutomaticPass: false, // 是否自动审核通过
      regeneratorRuntime: require('../../../lib/runtime'),
      projectName: '',
      subscribeMessageConfig: [
        {
          msgkey: 500,
          template: null,
        },
      ],
      articleIds: {
        12706: {
          id1: 22655,
          id2: 22656,
          name: '福田COCOPark',
        },
        12707: {
          id1: 22653,
          id2: 22654,
          name: '星河WORLDCOCOPark',
        },
        12708: {
          id1: 22651,
          id2: 22652,
          name: '龙岗COCOPark',
        },
        12709: {
          id1: 22649,
          id2: 22650,
          name: '龙华COCOCity',
        },
        12710: {
          id1: 22647,
          id2: 22648,
          name: '龙华iCO',
        },
        12711: {
          id1: 22645,
          id2: 22646,
          name: '惠州星河COCOGarden',
        },
        12712: {
          id1: 22643,
          id2: 22644,
          name: '厦门星河COCO Park',
        },
        12713: {
          id1: 22641,
          id2: 22642,
          name: '常州COCOCity',
        },
        12714: {
          id1: 22639,
          id2: 22640,
          name: '嘉兴星河COCOCity',
        },
        12715: {
          id1: 22637,
          id2: 22638,
          name: '鄂尔多斯COCOCity',
        },
        12716: {
          id1: 22635,
          id2: 22636,
          name: '中山天奕COCOCity',
        },
        12717: {
          id1: 22633,
          id2: 22634,
          name: '星河第三空间',
        },
        12657: {
          id1: 22667,
          id2: 22668,
          name: '山东日照星河iCO',
        },
        12658: {
          id1: 22665,
          id2: 22666,
          name: '济宁星河iCO',
        },
        12659: {
          id1: 22663,
          id2: 22664,
          name: '江阴星河COCO City',
        },
        12660: {
          id1: 22661,
          id2: 22662,
          name: '六安星河COCOCity',
        },
        12661: {
          id1: 22659,
          id2: 22660,
          name: '广州南沙星河COCO Park',
        },
        12662: {
          id1: 22657,
          id2: 22658,
          name: '广州健康港星河COCO Park',
        },
      },
      version: '',
    },

    getdata: function () {
      let self = this
      let mid = getApp().globalData.mallId
      // 需要兼容之前的  如果不传参数  就直接从后台取数
      if (self.data.scanType <= 0) {
        common.invokeAPI(
          `${api.ApiRootUrl_User}User/GetSelfIntegralGuide`,
          {
            MallID: mid,
          },
          {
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
          }
        )
      } else {
        // self.GetscanType(scanType);
      }
      // 页面元素赋值获取会员信息
      self.getMallCard()
      self.getVersion()

      // 扫码积分配置
      self.getConsumeConfig()
      // 我的积分跳转到积分详情
      var mybonusUrl = `${self.domain}a/user/${mid}/Point/List`
      // 跳转到拍照申请记录
      var applyRecordUrl = `${self.domain}a/user/${mid}/ApplyRecord`

      // 跳转到积分指南
      var selfintegralGuideUrl = `${self.domain}a/user/${mid}/SelfintegralGuide`

      let id1 = this.data.articleIds[mid] ? this.data.articleIds[mid].id1 : ''
      let id2 = this.data.articleIds[mid] ? this.data.articleIds[mid].id2 : ''
      let projectName = this.data.articleIds[mid] ? this.data.articleIds[mid].name : ''
      const articleDetail = `${self.domain}a/content/${mid}/article/detail?id=${id1}`
      const serviceDetail = `${self.domain}a/content/${mid}/article/detail?id=${id2}`
      // 扫码积分
      self.setData({
        mybonusUrl: mybonusUrl, // 我的积分url
        applyRecordUrl: applyRecordUrl, // 拍照记录
        articleDetail,
        serviceDetail,
        projectName,
      })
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
    getVersion () {
      const self = this
      common.invokeAPI(
        `${getApp().globalData.domain}api/photobonus/Ticket/GetBonusVersion`,
        {
          mallId: getApp().globalData.mallId,
        },
        {
          successCallback (res) {
            if(res?.d?.data) {
              self.setData({
                version: res.d.data,
              })
            }
            self.setData({pageLoading: false})
          },
          errorCallback (res) {
            self.setData({pageLoading: false})
          },
        }
      )
    },
    async uploadHandler (file, noCompress) {
      await this.requestSubscribeMessageByMsgkey(500)
      try {
        let wxFilePath = noCompress ? file.path : await common.getCompressWxImage(file)
        try {
          wx.showLoading({
            title: '上传中...',
          })
          let resFile = await common.getUploadImageData(wxFilePath)
          await this.isUploadUserInfo(resFile)
          wx.hideLoading()

        } catch (e) { 
          console.error(e)
        }
      } catch (e) {
        console.error(e)
       }
      return {}
    },
    // 拍照积分
    cameraBtnclick: common.throttle(async function (e, sourceType) {
      let self = this
      if (self.data.isNotMember) {
        // self.gotoOBC();
        return
      }
      if(self.data.version === 'V2') {
        common.goRoutePage(`${self.domain}a/custom/${getApp().globalData.mallId}/ocr/index`)
      }else if (self.data.mpdata.IsOpenInvoiceDiscern && self.data.isInvoiceAutomaticPass) {
        self.setData({
          isOpenInvoiceDiscern: self.data.mpdata.IsOpenInvoiceDiscern,
        })
        self.selectComponent('#aiCamera').takealum()
      } else {
        await self.requestSubscribeMessageByMsgkey(500)
        wx.chooseImage({
          count: 1,
          sourceType: sourceType || ['album', 'camera'],
          success (res) {
            let file = res.tempFiles[0]
            self.uploadHandler(file)
          },
          fail: function (res) {
            if (res.errMsg.search('fail cancel') == -1) {
              common.showToast(`图片选取失败 ：${res.errMsg}`)
            }
          },
        })
      }
    }, 3000),
    isUploadUserInfo: function (res1) {
      let self = this
      var imageUrl = res1.filePath
      var bonusImgList = []
      bonusImgList.push(imageUrl)
      return new Promise((resolve, reject) => {
        common.invokeAPI(
          `${api.ApiRootUrl_User}user/IsUploadUserInfo`,
          {
            MallID: getApp().globalData.mallId,
          },
          {
            successCallback: function (res2) {
              if (res2.m == 1) {
                if (res2.d) {
                  // 跳转到用户资料页面
                  common.goRoutePage(
                    `${self.domain
                    }a/user/${getApp().globalData.mallId
                    }/UserInfoSubmit?scanType=${self.data.scanType
                    }&PosTicketPhoto=${imageUrl
                    }&resFiles=${encodeURIComponent([imageUrl])}`
                  )
                  resolve(res2)
                } else {
                  // 直接返回成功
                  common.invokeAPI(
                    `${api.ApiRootUrl_User}user/RegisterPosTicket`,
                    {
                      MallID: getApp().globalData.mallId,
                      PosTicketPhotoList: bonusImgList,
                    },
                    {
                      successCallback: function (res) {
                        if (res.m == 1) {
                          common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/SelfIntegralOK?scanType=${self.data.scanType}`, 'reLaunch')
                        }
                        resolve(res)
                      },
                      errorCallback: function (res) {
                        // 如果没有会员卡的话，就跳转到开卡页面
                        if (res.m == 403) {
                          self.gotoOBC()
                        } else {
                          common.showToast(common.errMsg(res.e))
                          // ui_ctrl.showError(errMsg(res.e));
                        }
                        reject(res)
                      },
                    }
                  )
                }
              }
            },
            errorCallback: function (res) {
              reject(res)
            },
          }
        )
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
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetConsumeConfig`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            if (!common.isNullOrEmpty(res.d)) {
              var data = res.d
              // 跳转到积分指南
              var selfintegralGuideUrl = `${self.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`
              var nomorlDes = `不知如何${getApp().globalData.jifen}？看看`
              var lightDes = `自助${getApp().globalData.jifen}指南`
              if (!common.isNullOrEmpty(res.d.ConsumeCenterDesc)) {
                var desc = res.d.ConsumeCenterDesc
                var subDesc = desc.substring(desc.indexOf('{') + 1, desc.lastIndexOf('}'))
                if (
                  common.isNullOrEmpty(res.d.ConsumeCenterDescURL) ||
                  desc.indexOf('{') == -1 ||
                  desc.lastIndexOf('}') == -1 ||
                  subDesc == '' ||
                  subDesc.replace(/{/g, '').replace(/}/g, '') == ''
                ) {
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
        }
      )
    },
    getMallCard: function () {
      let self = this
      wx.showLoading({
        title: '',
      })
      common.invokeAPI(
        `${api.ApiRootUrl_User}user/GetMallCardInfo`,
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function (res) {
            wx.hideLoading()
            self.setData({
              isNotMember: false,
            })
          },
          errorCallback: function (res) {
            wx.hideLoading()
            // 如果没有会员卡的话，就跳转到开卡页面
            if (res.m == 403) {
              self.gotoOBC()
            } else {
              common.showToast(common.errMsg(res.e))
              // ui_ctrl.showError(errMsg(res.e));
            }
          },
        }
      )
    },

    initMallRule: function (e) {
      let res = e.detail.res
      if (res && res.m == 1 && res.d) {
        this.setData({
          isInvoiceAutomaticPass: res.d.IsInvoiceAutomaticPass,
        })
      }
    },

    goBusinesscirclePlugin: function () {
      common.goRoutePage(`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/general/businessCircle`)
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({ jifen: getApp().globalData.jifen })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getdata()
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
    takePhoto () {
      this.closeShowPhotoType()
      this.selectComponent('#takePhoto').show()
    },
    takePhotoHandler ({ detail, currentTarget: { dataset: { type } } }) {
      if (detail === 'album' || type === 'album') {
        this.cameraBtnclick({}, ['album'])
      }
      if (detail === 'camera') {
        this.directPhoto()
      }
      if(detail === 'scan' ) {
        this.scanCode()
      }
      this.closeShowPhotoType()
    },
    /* 直接拍照  */
    directPhoto () {
      const ctx = wx.createCameraContext()
      ctx.takePhoto({
        quality: 'original',
        success: (res) => {
          const { tempImagePath } = res
          console.log(res)
          this.setData({
            showPhotoTemp: true,
            photoTemp: tempImagePath,
          })
          // try {
          //   await this.uploadHandler({
          //     path: tempImagePath,
          //   }, true)
          //   // this.selectComponent('#takePhoto').close()
          // } catch (e) {
          //   console.error(e)
          //   common.showToast('上传失败，请稍后重试')
          // }
          wx.hideLoading()
        },
      })
    },
    reTake () {
      this.setData({
        showPhotoTemp: false,
      })
    },
    async userPhoto () {
      wx.showLoading({
        mask: true,
      })
      try {
        await this.uploadHandler({
          path: this.data.photoTemp,
        }, true)
        // this.selectComponent('#takePhoto').close()
      } catch (e) {
        console.error(e)
        common.showToast('上传失败，请稍后重试')
      }
      wx.hideLoading()
    },
    closeShowPhotoType () {
      this.setData({
        isShowPhotoType: false,
      })
    },
    showPhotoType () {
      this.setData({
        isShowPhotoType: true,
      })
    },
    getCustomConfig () {
      if(!this.data.getCustomConfigPromise) {
        this.data.getCustomConfigPromise = getModulesByName({
          configNo: 'selfintegralConfigs',
        }, { noShowLoading : true})
      }
      return this.data.getCustomConfigPromise
    },
    async takeGetPoints () {
      let isCustom = false
      try{
        const res = await this.getCustomConfig()
        if (res.d.bizCode === 1) {
          const item = res?.d?.data.find(n => n.name === '拍照弹窗')
          isCustom = item?.show
          this.setData({
            examplePhoto: common.formatImgUrl(item?.elementList[0]?.property?.photo?.value, null, null, 1, 100, '_raw'),
          })
        }
      }catch(e) {
        console.log(e)
      }

      if (isCustom) {
        this.showPhotoType()
      }else{
        this.cameraBtnclick({})
      }
    },
  })
)
