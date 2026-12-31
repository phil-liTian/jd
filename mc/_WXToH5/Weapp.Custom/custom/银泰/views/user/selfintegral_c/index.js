const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight,
      scanType: 1, //
      mallCardData: {}, //会员卡数据
      consumeConfigData: {}, //扫码积分配置数据
      urldata: {}, //页面跳转地址
      mybonusUrl: '', //我的积分url
      applyRecordUrl: '', //拍照记录
      regeneratorRuntime: require('../../../lib/runtime'),
    },

    getdata: function() {
      let self = this
      //需要兼容之前的  如果不传参数  就直接从后台取数
      if (self.data.scanType <= 0) {
        common.invokeAPI(
          self.domain + 'api/user/User/GetSelfIntegralGuide',
          { MallID: getApp().globalData.mallId },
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
              })
              // self.GetscanType(scanType);
            },
          }
        )
      } else {
        //self.GetscanType(scanType);
      }
      //页面元素赋值
      self.getMallCard()

      //扫码积分配置
      self.getConsumeConfig()
      //我的积分跳转到积分详情
      var mybonusUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/Point/List'
      //跳转到拍照申请记录
      var applyRecordUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/ApplyRecord'

      //跳转到积分指南
      var selfintegralGuideUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/SelfintegralGuide'

      self.setData({
        mybonusUrl: mybonusUrl, //我的积分url
        applyRecordUrl: applyRecordUrl, //拍照记录
      })
    },

    scanCode: function() {
      common.scanQRCode(function(res) {
        console.log(res.result)
        common.checkIntegral(res.result, common)
      })
    },
    //拍照积分
    cameraBtnclick: function() {
      let self = this
      wx.chooseImage({
        count: 1,
        sizeType: ['original', 'compressed'],
        sourceType: ['album', 'camera'],
        success: async function (res) {
          let wxFilePath = res.tempFiles[0].path;
          try{
            let resFile = await common.getUploadImageData(wxFilePath);
            self.isUploadUserInfo(resFile);
          }catch(e){}
        },
      })
    },
    isUploadUserInfo: function(res1) {
      let self = this
      var imageUrl = res1.filePath
      var bonusImgList = []
      bonusImgList.push(imageUrl)
      common.invokeAPI(
        self.domain + 'api/user/user/IsUploadUserInfo',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function(res2) {
            if (res2.m == 1) {
              if (res2.d) {
                // 跳转到用户资料页面
                common.goRoutePage(
                  self.domain +
                    'a/user/' +
                    getApp().globalData.mallId +
                    '/UserInfoSubmit?scanType=' +
                    self.data.scanType +
                    '&PosTicketPhoto=' +
                    imageUrl
                )
              } else {
                // 直接返回成功
                common.invokeAPI(
                  self.domain + 'api/user/user/RegisterPosTicket',
                  { MallID: getApp().globalData.mallId, PosTicketPhotoList: bonusImgList },
                  {
                    successCallback: function(res) {
                      if (res.m == 1) {
                        common.goRoutePage(
                          self.domain + 'a/user/' + getApp().globalData.mallId + '/SelfIntegralOK?scanType=' + self.data.scanType + '&isSuccess=1',
                          'redirectTo'
                        )
                      }
                    },
                    errorCallback: function(res) {
                      //如果没有会员卡的话，就跳转到开卡页面
                      if (res.m == 403) {
                        self.gotoOBC(res.e)
                      } else {
                        common.showToast(common.errMsg(res.e))
                        //ui_ctrl.showError(errMsg(res.e));
                        common.goRoutePage(// 失败跳到 失败页面
                          self.domain + 'a/user/' + getApp().globalData.mallId + '/SelfIntegralOK?scanType=' + self.data.scanType + '&isSuccess=0',
                          'redirectTo'
                        )
                      }
                    },
                    showLoadingFun: function() {},
                  }
                )
              }
            }
          },
          errorCallback: function(res) {},
          showLoadingFun: function() {},
        }
      )
    },
    gotoOBC: function(message) {
      let self = this
      let localurl = self.domain + 'a/user/' + getApp().globalData.mallId + '/selfintegral'
      var url = self.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(localurl)
      common.goRoutePage(url, 'redirectTo')
    },

    //积分配置
    getConsumeConfig: function() {
      let self = this
      common.invokeAPI(
        self.domain + 'api/user/user/GetConsumeConfig',
        { MallID: getApp().globalData.mallId },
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
              var nomorlDes = '不知如何积分？看看'
              var lightDes = '自助积分指南'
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
    getMallCard: function() {
      let self = this
      common.invokeAPI(
        self.domain + 'api/user/user/GetMallCardInfo',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function(res) {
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
            //如果没有会员卡的话，就跳转到开卡页面
            if (res.m == 403) {
              self.gotoOBC(res.e)
            } else {
              common.showToast(common.errMsg(res.e))
              //ui_ctrl.showError(errMsg(res.e));
            }
          },
        }
      )
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {},

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.getdata()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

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

    // /**
    //  * 用户点击右上角分享
    //  */
    // onShareAppMessage: function () {

    // }
  })
)
