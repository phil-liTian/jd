const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import { getFocusPhotos } from '../../../extra/apis/config/index'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight,
      scanType: -1, //
      mallCardData: {}, //会员卡数据
      consumeConfigData: {}, //扫码积分配置数据
      urldata: {}, //页面跳转地址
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
      bgs: {
        scan: '',
        photo: '',
      },
    },

    getdata: function() {
      let self = this
      //需要兼容之前的  如果不传参数  就直接从后台取数
      if (self.data.scanType <= 0) {
        common.invokeAPI(
          api.ApiRootUrl_User + 'User/GetSelfIntegralGuide',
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
        //self.GetscanType(scanType);
      }
      //页面元素赋值获取会员信息
      self.getMallCard()

      //扫码积分配置
      self.getConsumeConfig()
      //我的积分跳转到积分详情
      var mybonusUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/Point/List'
      //跳转到拍照申请记录
      var applyRecordUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/ApplyRecord'

      //跳转到积分指南
      var selfintegralGuideUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/SelfintegralGuide'
      //扫码积分
      self.setData({
        mybonusUrl: mybonusUrl, //我的积分url
        applyRecordUrl: applyRecordUrl, //拍照记录
      })
    },

    scanCode: function() {
      let self = this
      if (self.data.isNotMember) {
        // self.gotoOBC();
        return
      }
      common.scanQRCode(function(res) {
        console.log(res.result)
        common.checkIntegral(res.result, common)
      })
    },
    //拍照积分
    cameraBtnclick: common.throttle(function() {
      let self = this
      if (self.data.isNotMember) {
        // self.gotoOBC();
        return
      }
      if (self.data.mpdata.IsOpenInvoiceDiscern && self.data.isInvoiceAutomaticPass) {
        self.setData({
          isOpenInvoiceDiscern: self.data.mpdata.IsOpenInvoiceDiscern,
        })
        self.selectComponent('#aiCamera').takealum()
      } else {
        const { requestSubscribeMessageByTemplate } = require('../../../utils/page/msgTemplate')
        const temp = self.data.subscribeMessageConfig.find(f => f.msgkey == 500)
        if (temp && temp.template) {
          requestSubscribeMessageByTemplate(temp.template, function(res) {
            wx.chooseImage({
              count: 1,
              sizeType: ['original'],
              sourceType: ['album', 'camera'],
              success: async function(res) {
                let file = res.tempFiles[0]
                try {
                  let wxFilePath = await common.getCompressWxImage(file)
                  try {
                    let resFile = await common.getUploadImageData(wxFilePath)
                    self.isUploadUserInfo(resFile)
                  } catch (e) {}
                } catch (e) {}
              },
              fail: function(res) {
                if (res.errMsg.search('fail cancel') == -1) {
                  common.showToast('图片选取失败 ：' + res.errMsg)
                }
              },
            })
          })
        } else {
          wx.chooseImage({
            count: 1,
            sizeType: ['original'],
            sourceType: ['album', 'camera'],
            success: async function(res) {
              let file = res.tempFiles[0]
              try {
                let wxFilePath = await common.getCompressWxImage(file)
                try {
                  let resFile = await common.getUploadImageData(wxFilePath)
                  self.isUploadUserInfo(resFile)
                } catch (e) {}
              } catch (e) {}
            },
            fail: function(res) {
              if (res.errMsg.search('fail cancel') == -1) {
                common.showToast('图片选取失败 ：' + res.errMsg)
              }
            },
          })
        }
      }
    }, 3000),
    isUploadUserInfo: function(res1) {
      let self = this
      var imageUrl = res1.filePath
      var bonusImgList = []
      bonusImgList.push(imageUrl)
      wx.showLoading({
        title: '',
        mask: true,
      })
      common.invokeAPI(
        api.ApiRootUrl_User + 'user/IsUploadUserInfo',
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
                  self.domain + 'a/user/' + getApp().globalData.mallId + '/UserInfoSubmit?scanType=' + self.data.scanType + '&PosTicketPhoto=' + imageUrl,
                )
              } else {
                // 直接返回成功
                wx.showLoading()
                common.invokeAPI(
                  api.ApiRootUrl_User + 'user/RegisterPosTicket',
                  {
                    MallID: getApp().globalData.mallId,
                    PosTicketPhotoList: bonusImgList,
                  },
                  {
                    successCallback: function(res) {
                      wx.hideLoading()
                      if (res.m == 1) {
                        common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + '/SelfIntegralOK?scanType=' + self.data.scanType, 'reLaunch')
                      }
                    },
                    errorCallback: function(res) {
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
          errorCallback: function(res) {
            wx.hideLoading()
          },
        },
      )
    },
    gotoOBC: function(message) {
      let self = this
      let localurl = self.domain + 'a/user/' + getApp().globalData.mallId + '/selfintegral'
      var url = self.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(localurl)
      common.goRoutePage(url, 'reLaunch')
    },

    //扫码积分配置
    getConsumeConfig: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_User + 'user/GetConsumeConfig',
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
                data.ConsumeDesc = ''
              }
              //跳转到积分指南
              var selfintegralGuideUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/SelfintegralGuide'
              var nomorlDes = '不知如何' + getApp().globalData.jifen + '？看看'
              var lightDes = '自助' + getApp().globalData.jifen + '指南'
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
        },
      )
    },
    getMallCard: function() {
      let self = this
      wx.showLoading({
        title: '',
      })
      common.invokeAPI(
        api.ApiRootUrl_User + 'user/GetMallCardInfo',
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
            var cardnoArr = res.d.CardNo.split('')
            var cardnoformat = ''
            for (var i = 0; i < cardnoArr.length; i++) {
              if ((i + 1) % 4 != 0) {
                cardnoformat += cardnoArr[i]
              } else {
                cardnoformat += cardnoArr[i] + ' '
              }
            }
            data.cardnoformat = cardnoformat
            var img
            if (res.d.CardPhoto && res.d.CardPhoto.length > 0) {
              img = common.formatImgUrl(res.d.CardPhoto, 710, 420)
            } else {
              img = self.domain_res + 'mobile/css/1.0.0/images/card.png'
            }
            data.img = img
            self.setData({
              mallCardData: data,
            })
          },
          errorCallback: function(res) {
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

    initMallRule: function(e) {
      let res = e.detail.res
      if (res && res.m == 1 && res.d) {
        this.setData({
          isInvoiceAutomaticPass: res.d.IsInvoiceAutomaticPass,
        })
      }
    },
    async getFocusPhotos() {
      const data = {
        Code: 'JCWH_CustomJF_Images',
      }
      const res = await getFocusPhotos(data)
      let bgs = {
        scan: '',
        photo: '',
      }
      if (res?.d && Array.isArray(res.d) && res.d.length) {
        res.d.map(bg => {
          if (bg.Title === '拍照积分') {
            bgs.photo = bg.Photo
          } else if (bg.Title === '扫码积分') {
            bgs.scan = bg.Photo
          }
        })
      }
      bgs.scan = common.formatImgUrl(bgs.scan)
      bgs.photo = common.formatImgUrl(bgs.photo)
      this.setData({
        bgs,
      })
    },
    aiChooseImage: function() {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({ jifen: getApp().globalData.jifen })
      this.getFocusPhotos()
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
