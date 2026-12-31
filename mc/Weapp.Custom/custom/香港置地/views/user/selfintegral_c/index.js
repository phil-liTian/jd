
import getIcon from '../../../extra/extraUtils/iconManager'
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
import {getPageUrl} from '../../../extra/extraUtils/extraUtils'
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    ...getPageUrl([{
      pre: 'user',
      next: 'ApplyRecord',
      name: 'ApplyRecord',
    }]),
    giftWebDomain: `${getApp().globalData.domain}a/gift/`, //
    windowHeight: getApp().globalData.windowHeight,
    scanType: -1, //
    mallCardData: {}, // 会员卡数据
    consumeConfigData: {}, // 扫码积分配置数据
    urldata: {}, // 页面跳转地址
    mybonusUrl: '', // 我的积分url
    couponUrl: '',
    applyRecordUrl: '', // 拍照记录
    isNotMember: true, // 判断是否开卡
    mpdata: {},
    isOpenInvoiceDiscern: false,// 是否支持小票ai识别
    isInvoiceAutomaticPass: false, // 是否自动审核通过
    regeneratorRuntime: require('../../../lib/runtime'),
    subscribeMessageConfig: [
      {
        msgkey: 500,
        template: null,
      },
    ],
    quanNum: 0,
    giftList: [],
    showexample: 0,
    hasShowex1: false,
    hasShowex2: false,
    banners: [],
    giftPageIndex: 0,
    giftPageSize: 10,
    giftNomore: false,
    levelIcon: '',
    version: '',
  },
  handleTapFunc (e) {
    const self = this
    const t = e.currentTarget.dataset.t
    if(t == 1) {
      if(self.data.version === 'V2') {
        common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/aipj`)
      }else if(!this.data.hasShowex1) {
        this.setData({
          showexample: 1,
          hasShowex1: true,
        })
      }else {
        this.cameraBtnclick()
      }
    }
    if(t == 2) {
      if(!this.data.hasShowex2) {
        this.setData({
          showexample: 2,
          hasShowex2: true,
        })
      }else {
        this.scanCode()
      }
    }
  },
  closeEx () {
    this.setData({
      showexample: 0,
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
    } else {
      // self.GetscanType(scanType);
    }
    // 页面元素赋值获取会员信息
    self.getMallCard()
    self.getMyCouponCount()
    self.getGiftInfo()
    self.getbanner()
    self.getpopinfo()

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
      couponUrl: `${getApp().globalData.domain}a/coupon/${+ getApp().globalData.mallId}`,
    })

  },
  // 获取积分换礼数据
  getGiftInfo () {

    if(this.data.giftNomore) {
      return
    }

    const giftPageIndex = this.data.giftPageIndex + 1
    this.setData({giftPageIndex})

    const postData = {
      mid: getApp().globalData.mallId,
      pi: giftPageIndex,
      ps: this.data.giftPageSize,
      cid: 0,
      bs: '',
    }
    const that = this
    common.invokeAPI(`${getApp().globalData.domain}api/gift/giftmanager/GetGiftInfoList`, postData, {
      successCallback: function (res) {
        let result = res.d
        if ((!result || result.length === 0) && that.data.pageIndex === 1) {
          that.setData({
            hasNoDataText: true,
            hasLoadingText: false,
          })
          return
        }
        let giftList = that.data.giftList
        if (result && result.length > 0) {
          result.forEach(element => {
            element.imgUrl = element.iht ? common.formatImgUrl(element.tn, 325, 325, 1) : common.formatImgUrl(element.p, 325, 325, 1)
            element.integral = element.IsVipPrice ? element.DiscountBonus : element.b
            element.payMoney = element.IsVipPrice ? element.DiscountPayMoney : element.PayMoney
            element.startTime = new Date(element.ExchangeStartTime.replace(/-/g, '/')).getTime()
            element.endTime = new Date(element.ExchangeEndTime.replace(/-/g, '/')).getTime()
            element.dateNow = new Date(element.CurrentTime.replace(/-/g, '/')).getTime()
            let after7day = new Date(element.CurrentTime.replace(/-/g, '/'))
            after7day.setDate(after7day.getDate() + 7)
            element.href = `${that.data.giftWebDomain + getApp().globalData.mallId}/detail?gid=${element.id}`
            if (element.dateNow < element.startTime) {
              element.states = '将开始'
              element.statesCss = 'blue'
            }
            if (element.dateNow >= element.startTime && element.dateNow < element.endTime && after7day.getTime() < element.endTime) {
              element.states = '进行中'
              element.statesCss = 'green'
            }
            if (element.dateNow >= element.startTime && element.dateNow < element.endTime && after7day.getTime() >= element.endTime) {
              element.states = '将到期'
              element.statesCss = 'yellow'
            }
            if (element.dateNow >= element.endTime) {
              element.states = '已结束'
              element.statesCss = 'grey'
            }
          })
          giftList = giftList.concat(result)
        }
        if (result.length < that.data.pageSize) {
          that.setData({
            giftNomore: true,
            hasNoDataText: false,
            hasLoadingText: true,
            loadText: '以上为全部',
          })

        }
        that.setData({
          loading: false,
          giftList,
        })
      },
      errorCallback: function (res) {
        wx.showToast({
          title: typeof res.e === 'undefined' ? '访问异常,请重试' : res.e,
          icon: 'none',
          duration: 2000,
        })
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
      console.log(res.result)
      common.checkIntegral(res.result, common)
    })
  },
  // 拍照积分
  cameraBtnclick: common.throttle(async function () {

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
              let wxFilePath = await common.getCompressWxImage(res.tempFiles[i])
              try{
                let resFile = await common.getUploadImageData(wxFilePath)
                if(resFile) {
                  resFiles.push(resFile)
                }
                wx.showLoading({
                  title: '上传中...',
                })
              }catch(e){
                console.error(e)
              }
            } catch (e) {
              console.error(e)
              return
            }
          }
          self.isUploadUserInfo(resFiles[0])
          self.setData({resFiles})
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
    wx.showLoading({
      title: '',
      mask: true,
    })
    common.invokeAPI(`${api.ApiRootUrl_User}user/IsUploadUserInfo`, {
      MallID: getApp().globalData.mallId,
    }, {
      successCallback: function (res2) {
        wx.hideLoading()
        if (res2.m == 1) {
          if (res2.d) { // 跳转到用户资料页面
            wx.hideLoading()
            common.goRoutePage(`${self.domain}a/user/${getApp().globalData.mallId}/UserInfoSubmit?scanType=${self.data.scanType}&PosTicketPhoto=${imageUrl}&resFiles=${encodeURIComponent(self.data.resFiles.map(m => m.filePath))}`)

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
  getMyCouponCount: function () {
    const self = this
    var postData = {
      MallId: getApp().globalData.mallId,
      SearchType: 1,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`, postData, {
      successCallback: function (res) {
        var quanNum = res.d
        self.setData({
          quanNum,
        })
      },
      errorCallback: function (res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  getMallCard: function () {
    let self = this
    wx.showLoading({
      title: '',
    })
    common.invokeAPI(`${getApp().globalData.domain}/api/custom/Common/GetUserAndMallCard`, {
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
        if (data.Avatar) {
          data.Avatar = common.formatImgUrl(data.Avatar, 80, 80, 1, 80, '_raw')
        }
        data.img = img
        self.setData({
          mallCardData: data,
        })
        getIcon(String(data.CardLevel), '卡级图标').then(iconItem => {
          self.setData({
            levelIcon: iconItem?.icon ? common.formatImgUrl(iconItem.icon, 36, 22, 4, 100, '_raw') : '',
          })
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

  initMallRule: function (e) {
    let res = e.detail.res
    if(res && res.m == 1 && res.d) {
      this.setData({
        isInvoiceAutomaticPass : res.d.IsInvoiceAutomaticPass,
      })
    }
  },

  goBusinesscirclePlugin () {
    common.goRoutePage(this.data.unconsciousPointsUrl)
  },
  getbanner () {
    getDataByTemplate('Self service points', 'bannerList', ['pic', 'title', 'sectitle']).then(res => { 
      if (!res.show) { 
        return
      }
      this.setData({
        banners: res.list,
      })
    })
  },
  getpopinfo () {
    getDataByTemplate('Self service points', 'module1', ['validtime', 'mallname']).then(res => { 
      if (!res.show) { 
        return
      }
      const { validtime,mallname,url } = res.list[0] || {}
      this.setData({
        popinfo: {
          validtime,
          mallName: mallname,
          url: url || `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/Other/Comingsoon`,
        },
      })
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
        },
        errorCallback (res) {},
      }
    )
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({ jifen: getApp().globalData.jifen })
    this.getVersion()
    this.initBonusData()
    this.getConfig()
  },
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
  getConfig (){
    getDataByTemplate('Self service points', 'iconList', ['icon', 'params', 'handler']).then((res) => {
      if (!res.show) {
        return
      }
      this.setData({
        iconList: res?.list,
      })
    })
  },
  iconHandler (e) { 
    const { currentTarget: { dataset: { handler } } } = e
    this[handler]?.(e)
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
    this.getGiftInfo()
  },

}))
