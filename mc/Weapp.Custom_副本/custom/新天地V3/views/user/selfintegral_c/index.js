import { getUserExpiredBonus } from '../../../extra/apis/user/index'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      zhifubaoUrl: '',
      windowHeight: getApp().globalData.windowHeight,
      scanType: -1,
      mallCardData: {},
      consumeConfigData: {},
      urldata: {},
      mybonusUrl: '',
      applyRecordUrl: '',
      isNotMember: true,
      mpdata: {},
      isAutoReceiptDiscern: false,
      regeneratorRuntime: require('../../../lib/runtime'),
      weixinbonusUrl: '',
      feedbackentryUrl: '',
      selfintegralguideUrl: '',
      isShow: false,
      businessesUrl: '',
      photoShopListUrl: '',
      scanShopListUrl: '',
      autoShopListUrl: '',
      pointsList: [],
      isMiniCameraShow: false,
      mBonus: 0,
      expiringBonus: 0,
      wxAuthState: 0,
      phoneNumber: '',
      totalBonus: 0,
      giftEmpty: false,
    },
    call: function () {
      if (!this.data.phoneNumber) return;
      wx.makePhoneCall({
        phoneNumber: this.data.phoneNumber
      })
    },
    getBonusHistoryList() {
      const that = this
      common.invokeAPI(getApp().globalData.domain + "api/user/Bonus/GetBonusHistoryList", {
        MallID: getApp().globalData.mallId, PageIndex: 1, PageSize: 1
      }, {
        successCallback: function (res) {
          var result = res.d;
          that.setData({
            phoneNumber: result.TelPhone,
            totalBonus: result.TotalBonus,
          });
        }
      })
    },
    gotoPointDetail(e) {
      const url = e?.currentTarget?.dataset?.item?.url || ''
      common.goRoutePage(url)
    },
    goShopList(e) {
      const { url } = e.currentTarget.dataset
      if (url) common.goRoutePage(url)
    },
    // 礼品项点击（由 gift-waterfall 组件触发）
    onGiftItemTap(e) {
      const item = e.detail && e.detail.item
      if (item && item.href) {
        common.goRoutePage(item.href, null, false, false)
      }
    },
    // 礼品列表空状态变化（由 gift-waterfall 组件触发）
    onGiftEmptyChange(e) {
      this.setData({ giftEmpty: e.detail.empty })
    },
    // 跳转积分换礼列表
    gotoGiftList() {
      common.goRoutePage(this.domain + 'a/gift/' + getApp().globalData.mallId)
    },
    _loadExpiredBonus() {
      getUserExpiredBonus()
        .then(res => {
          if (!res || !res.d) return
          const tips = res.d.ExpiredBounsTips
          if (!tips) return
          const jifen = getApp().globalData.jifen || '积分'
          const point = tips.match(new RegExp(`\\d+${jifen}`))?.[0]?.match(/\d+/)?.[0]
          const dateStr = tips.match(/\d+年\d+月\d+日/)?.[0]
          if (!point || !dateStr) return
          const normalized = dateStr.replace(/年|月/g, '/').replace(/日/, '')
          const expireTime = new Date(normalized).getTime()
          const now = Date.now()
          const days30 = 30 * 24 * 60 * 60 * 1000
          if (expireTime > now && expireTime - now <= days30) {
            this.setData({ expiringBonus: Number(point) })
          }
        })
        .catch(() => {})
    },
    
    //获取积分换礼数据
    getGiftInfo: function(obj) {
      const that = this
      let postData = {
        mid: getApp().globalData.mallId,
        pi: 1,
        ps: 4,
        cid: 0,
        bs: '',
      }

      common.invokeAPI(getApp().globalData.domain + 'api/gift/giftmanager/GetGiftInfoList', postData, {
        successCallback: function(res) {
          let result = res.d
          let giftList = []
          for (let i = 0; i < result.length; i++) {
            let imgUrl = common.formatImgUrl(result[i].p, 288, 288, 1)
            if (result[i].iht) {
              imgUrl = common.formatImgUrl(result[i].tn, 288, 288, 1)
            }
            let price = result[i].b
            giftList.push({
              image: imgUrl,
              title: result[i].n,
              points: price,
              url: getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/detail?gid=' + result[i].id,
            })
          }
          that.setData({
            pointsList: giftList,
          })
        },
        errorCallback: function(res) {
          //
        },
      })
    },

    getdata: function() {
      let self = this
      //需要兼容之前的  如果不传参数  就直接从后台取数
      if (self.data.scanType <= 0) {
        common.invokeAPI(
          self.domain + 'api/user/User/GetSelfIntegralGuide',
          {
            MallID: getApp().globalData.mallId,
          },
          {
            successCallback: function(res) {
              var scanType
              if (res.m === 1) {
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
                isShow: true,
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
      self.queryWxAuthStatus()
      self.getBonusHistoryList()
      self._loadExpiredBonus()

      //扫码积分配置
      self.getConsumeConfig()
      //我的积分跳转到积分详情
      var mybonusUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/Point/List'
      //跳转到拍照申请记录
      var applyRecordUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/ApplyRecord'

      //跳转到积分指南
      // var selfintegralGuideUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/SelfintegralGuide'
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
    closeMiniCamera() {
      this.setData({
        isMiniCameraShow: false,
      })
    },
    onPhotoHistory(e) {
      const { url } = e.detail
      if (url) common.goRoutePage(url)
    },
    async takeMiniCameraPhoto(res) {
      let wxFilePath = res?.detail?.tempImagePath || ''
      let resFile = await common.getUploadImageData(wxFilePath)
      this.isUploadUserInfo(resFile)
    },
    //拍照积分
    cameraBtnclick: function() {
      let self = this
      if (self.data.isNotMember) {
        // self.gotoOBC();
        return
      }
      this.setData({
        isMiniCameraShow: true,
      })
      return
      if (self.data.mpdata.IsAutoReceiptDiscern) {
        self.setData({
          isAutoReceiptDiscern: self.data.mpdata.IsAutoReceiptDiscern,
        })
        self.selectComponent('#aiCamera').takealum()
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
                // eslint-disable-next-line no-empty
              } catch (e) {}
              // eslint-disable-next-line no-empty
            } catch (e) {}
          },
          fail: function() {},
          complete: function() {},
        })
      }
    },
    isUploadUserInfo: function(res1) {
      console.log(res1)
      let self = this
      var imageUrl = res1.filePath
      var bonusImgList = []
      bonusImgList.push(imageUrl)
      wx.showLoading({
        title: '',
        mask: true,
      })
      common.invokeAPI(
        self.domain + 'api/user/user/IsUploadUserInfo',
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res2) {
            wx.hideLoading()
            if (res2.m === 1) {
              if (res2.d) {
                // 跳转到用户资料页面
                wx.hideLoading()
                common.goRoutePage(
                  self.domain + 'a/user/' + getApp().globalData.mallId + '/UserInfoSubmit?scanType=' + self.data.scanType + '&PosTicketPhoto=' + imageUrl + '&resFiles=' + encodeURIComponent(imageUrl),
                )
              } else {
                // 直接返回成功
                wx.showLoading()
                common.invokeAPI(
                  self.domain + 'api/user/user/RegisterPosTicket',
                  {
                    MallID: getApp().globalData.mallId,
                    PosTicketPhotoList: bonusImgList,
                  },
                  {
                    successCallback: function(res) {
                      wx.hideLoading()
                      if (res.m === 1) {
                        common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + '/SelfIntegralOK?scanType=' + self.data.scanType, 'reLaunch')
                      }
                    },
                    errorCallback: function(res) {
                      //如果没有会员卡的话，就跳转到开卡页面
                      if (res.m === 403) {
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
          errorCallback: function() {
            wx.hideLoading()
          },
        },
      )
    },
    gotoOBC: function() {
      let self = this
      let localurl = self.domain + 'a/user/' + getApp().globalData.mallId + '/selfintegral'
      var url = self.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(localurl)
      common.goRoutePage(url, 'reLaunch')
    },

    //扫码积分配置
    getConsumeConfig: function() {
      let self = this
      common.invokeAPI(
        self.domain + 'api/user/user/GetConsumeConfig',
        {
          MallID: getApp().globalData.mallId,
        },
        {
          successCallback: function(res) {
            if (!common.isNullOrEmpty(res.d)) {
              var data = res.d
              if (!common.isNullOrEmpty(res.d.ConsumeDesc)) {
                // eslint-disable-next-line no-self-assign
                data.ConsumeDesc = data.ConsumeDesc
              } else {
                data.ConsumeDesc = ''
              }
              //跳转到积分指南
              var selfintegralGuideUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/SelfintegralGuide'
              var nomorlDes = '更多' + getApp().globalData.jifen + '问题？'
              var lightDes = '看看自助' + getApp().globalData.jifen + '指南 >'
              if (!common.isNullOrEmpty(res.d.ConsumeCenterDesc)) {
                var desc = res.d.ConsumeCenterDesc
                var subDesc = desc.substring(desc.indexOf('{') + 1, desc.lastIndexOf('}'))
                if (
                  common.isNullOrEmpty(res.d.ConsumeCenterDescURL) ||
                  desc.indexOf('{') === -1 ||
                  desc.lastIndexOf('}') === -1 ||
                  subDesc === '' ||
                  subDesc.replace(/{/g, '').replace(/}/g, '') === ''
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
    // 查询无感积分（微信商圈）授权状态
    queryWxAuthStatus() {
      let self = this
      common.invokeAPI(
        self.domain + 'api/businesscircle/OfflineAccount/QueryUserAuthStatus',
        {
          MallId: getApp().globalData.mallId,
          AppID: getApp().globalData.appId,
          ChannelUserId: common.getCookie('_mnp_openid'),
          OffLinePayChannel: 2,
        },
        {
          successCallback: function(res) {
            let isAuthorized = !!(res && res.m === 1 && res.d && res.d.AuthorizeState === 2)
            self.setData({ wxAuthState: isAuthorized ? 2 : 1 })
          },
          errorCallback: function() {
            self.setData({ wxAuthState: 1 })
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
        self.domain + 'api/user/user/GetMallCardInfo',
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
              if ((i + 1) % 4 !== 0) {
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
              mBonus: data.Bonus || 0,
            })
          },
          errorCallback: function(res) {
            wx.hideLoading()
            //如果没有会员卡的话，就跳转到开卡页面
            if (res.m === 403) {
              self.gotoOBC()
            } else {
              common.showToast(common.errMsg(res.e))
              //ui_ctrl.showError(errMsg(res.e));
            }
          },
        },
      )
    },

    aiChooseImage: function() {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      const { jifen, mallId } = getApp().globalData
      this.setData({
        jifen,
        zhifubaoUrl: `https://m.mallcoo.cn/v/marketing/article/classify_detail?id=38232&mid=13373`,
      })
      this.getdata()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      const { domain, mallId } = getApp().globalData
      this.setData({
        weixinbonusUrl: `${domain}a/home/${mallId}/general/wxBusinessCircle`,
        feedbackentryUrl: `${domain}a/user/${mallId}/center`,
        selfintegralguideUrl: `${domain}a/User/${mallId}/selfintegralguide`,
        artificialbonusUrl: `${domain}a/content/${mallId}/service/detail?id=3557&t=%E4%BA%BA%E5%B7%A5%E7%A7%AF%E5%88%86`,
        businessesUrl: `${domain}a/content/${mallId}/article/detail?id=13348`,
        photoShopListUrl: `${domain}a/content/${mallId}/article/detail?id=38593`,
        scanShopListUrl: `${domain}a/content/${mallId}/article/detail?id=38594`,
        autoShopListUrl: `${domain}a/content/${mallId}/article/detail?id=38595`,
      })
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
