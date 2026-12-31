const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: getApp().globalData.windowHeight,
    scanType: -1, //
    mallCardData: {}, // 会员卡数据
    consumeConfigData: {}, // 扫码积分配置数据
    urldata: {}, // 页面跳转地址
    mybonusUrl: '', // 我的积分url
    applyRecordUrl: '', // 拍照记录
    isNotMember: true, // 判断是否开卡
    mpdata:{},
    isAutoReceiptDiscern:false,// 是否ai拍照积分
    regeneratorRuntime: require('../../../lib/runtime'),
    weixinbonusUrl:'',// 无感积分
    feedbackentryUrl:'',// 积分申诉
    selfintegralguideUrl:'',
    isShow:false,
    businessesUrl: '',
    userdef:'',
    obj:{},
    userInfo:{},
  },
  showScanHandler () {
    this.setData({
      scanType: 2,
    })
  },
  getMallExtentionConfig () {
    const postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'XTD_BonusComplaint',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
      successCallback: res => {
        if (res.d && res.d.ConfigValue) {
          console.log('af',res.d.ConfigValue)
          const feedbackentryUrl = res.d?.ConfigValue
          this.setData({
            feedbackentryUrl,
          })
        } else {
          // wx.showToast({
          //   title: '访问异常,请重试',
          //   icon: 'none',
          //   duration: 2000,
          // })
        }
      },
      errorCallback: err => {
        // wx.showToast({
        //   title: typeof err.e === 'undefined' ? '访问异常,请重试' : err.e,
        //   icon: 'none',
        //   duration: 2000,
        // })
      },
    })
  },


  getUserInfo () {
    let data = {
      MallID: getApp().globalData.mallId,
    }
    let that = this
    common.invokeAPI(`${getApp().globalData.domain}api/custom/xtd/GetHeaderComponentUser`, data, {
      successCallback (res) {
        res.d.Avatar = common.formatImgUrl(res.d.Avatar, 164, 164, 1, 100, '_raw')
        that.setData({
          userInfo: res.d,
        })
      },
      errorCallback (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
      tokenInvalid:function (){
        console.log('GetHeaderComponentUser----tokenInvalid获取用户信息失败')
      },
    })
  },

  getdata: function () {
    let self = this
    // 需要兼容之前的  如果不传参数  就直接从后台取数
    if (self.data.scanType <= 0) {
      common.invokeAPI(`${self.domain}api/user/User/GetSelfIntegralGuide`, {
        MallID: getApp().globalData.mallId,
      }, {
        successCallback: function (res) {
          var scanType
          if (res.m == 1) {
            if (res.d.IsScanBonus && res.d.IsPhotoBonus) {
              scanType = 1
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
            isShow:true,
          })
          // self.GetscanType(scanType);
        },
      })
    } else {
      // self.GetscanType(scanType);
    }
    // 页面元素赋值获取会员信息
    self.getMallCard()

    // 扫码积分配置
    self.getConsumeConfig()
    // 我的积分跳转到积分详情
    var mybonusUrl = `${self.domain}a/user/${getApp().globalData.mallId}/Point/List`
    // 跳转到拍照申请记录
    var applyRecordUrl = `${self.domain}a/user/${getApp().globalData.mallId}/ApplyRecord`

    // 跳转到积分指南
    var selfintegralGuideUrl = `${self.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`
    // 扫码积分
    self.setData({
      mybonusUrl: mybonusUrl, // 我的积分url
      applyRecordUrl: applyRecordUrl, // 拍照记录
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
  // 拍照积分
  cameraBtnclick: function () {
    
    let self = this
    if (self.data.isNotMember) {
      // self.gotoOBC();
      return
    }
    if (self.data.mpdata.IsAutoReceiptDiscern){
      self.setData({
        isAutoReceiptDiscern: self.data.mpdata.IsAutoReceiptDiscern,
      })
      self.selectComponent('#aiCamera').takealum()
    }else{
      wx.chooseImage({
        count: 1,
        sizeType: ['original'],
        sourceType: ['album', 'camera'],
        success: async function (res) {
          let file = res.tempFiles[0]
          try{
            let wxFilePath = await common.getCompressWxImage(file)
            try{
              let resFile = await common.getUploadImageData(wxFilePath)
              self.isUploadUserInfo(resFile)
            }catch(e){}
          }catch(e){}
        },
        fail: function (res) { },
        complete: function (res) { },
      })
    }
  },
  isUploadUserInfo: function (res1) {
    let self = this
    var imageUrl = res1.filePath
    var bonusImgList = []
    bonusImgList.push(imageUrl)
    wx.showLoading({
      title: '',
      mask: true,
    })
    common.invokeAPI(`${self.domain}api/user/user/IsUploadUserInfo`, {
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
            common.invokeAPI(`${self.domain}api/user/user/RegisterPosTicket`, {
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
    common.invokeAPI(`${self.domain}api/user/user/GetConsumeConfig`, {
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
          var nomorlDes = `更多${getApp().globalData.jifen}问题？`
          var lightDes = `看看自助${getApp().globalData.jifen}指南 >`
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
    common.invokeAPI(`${self.domain}api/user/user/GetMallCardInfo`, {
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
        self.setData({
          userdef:`${getApp().globalData.mallId}-${res.d.UID}`,
          mallCardData:data,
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
    })
  },

  aiChooseImage:function (){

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
  onReady: function () {
    
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getdata()
    this.getMallExtentionConfig()
    if(common.isLogin()){
      this.getUserInfo()
    }
    this.setData({
      weixinbonusUrl:`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/general/wxBusinessCircle`,
      selfintegralguideUrl:`${getApp().globalData.domain}a/User/${getApp().globalData.mallId}/selfintegralguide`,
      artificialbonusUrl:`${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/service/detail?id=4813&t=%E4%BA%BA%E5%B7%A5%E7%A7%AF%E5%88%86`,
      businessesUrl:`${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=19432`,
      businessesUrl2:`${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/detail?id=36071`,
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

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

}))
