import master from '../../../utils/app/master'
import common from '../../../utils/common'
const api = require('../../../utils/config/api.js')
Page(master.build({
  data: {
    ...(function () {
      return {
        showModal: false,
        detail: {},
        rowList: [],
        scanType: -1, //
        mallCardData: {}, // 会员卡数据
        consumeConfigData: {}, // 扫码积分配置数据
        urldata: {}, // 页面跳转地址
        mybonusUrl: '', // 我的积分url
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
      }
    }()),
  },
  closeModal () {
    this.setData({
      showModal: false,
    })
  },
  openModal () {
    this.setData({
      showModal: true,
    })
  },
  onLoad: function (options) {
    this.setData({
      jifen: getApp().globalData.jifen,
    })
    this.getdata()
    if(options.status === '1') {
      this.getBonusList(options.code)
    }else {
      this.getDetails(options.code)
    }
  },
  getBonusList (code) {
    let self = this
    common.invokeAPI(`${api.ApiRootUrl_User}user/ApplyRecordDetals`, { id: code }, {
      successCallback: function (res) {
        if (res.m === 1 && res.d) {
          const model = res.d
          model.CreateTime = model.CreateTime?common.dateFormat(model.CreateTime, 'yyyy年MM月dd日'):''
          if (model.PosTicketPhotoList?.length) {
            var imgsrclist =[]
            for (var i = 0, len = model.PosTicketPhotoList.length; i < len; i++) {
              var img = model.PosTicketPhotoList[i]
              var hrefimg = common.formatImgUrl(`${common.img_folder}/${img}`)
              if (len == 1){
                var srcimg = common.formatImgUrl(`${common.img_folder}/${img}`)
              }else{
                var srcimg = common.formatImgUrl(`${common.img_folder}/${img}`, 110, 110)
              }
              model.PosTicketPhotoList[i] = srcimg
              imgsrclist.push(hrefimg)
            }
            self.setData({
              imgList: imgsrclist,
            })
          }
          const detail = {
            status: 1,
            ApproveDate: model.CreateTime,
            TicketPictureCode: model.PosTicketPhotoList[0],
          }
          self.setData({
            detail,
          })
    
        }

      },
    })
  },
  getDetails (code) {
    if(!code) return
    let that = this
    that.setData({
      rowList: [{
        label: '商场',
        key: 'BusinessUnit',
      },{
        label: '商户',
        key: 'TenantName',
      },{
        label: '金额总数',
        key: 'TransactionAmount',
      },{
        label: '交易日期',
        key: 'TransactionDate',
      },{
        label: '上传日期',
        key: 'InputDate',
      }],
    })
    let data = {
      MallID: getApp().globalData.mallId,
      TransactionCode: code,
    }
    wx.showLoading({
      title: '加载中',
    })
    common.invokeAPI(`${getApp().globalData.domain}api/custom/hl/GetTransactionDetail`, data, {
      successCallback (res)   {
        wx.hideLoading()
        if(res.d){
          const detail = {
            ...res.d,
            status: {
              100000000: 3,
              100000001: 1,
              100000002: 2,
              100000003: 2,
            }[res.d.Status],
            TransactionDate: res.d.TransactionDate?common.dateFormat(res.d.TransactionDate, 'yyyy年MM月dd日'):'',
            TransactionAmount: `￥${res.d.TransactionAmount.toLocaleString()}`,
            InputDate: res.d.InputDate?common.dateFormat(res.d.InputDate, 'yyyy年MM月dd日'):'',
            ApproveDate: res.d.ApproveDate?common.dateFormat(res.d.ApproveDate, 'yyyy年MM月dd日'):'',
            // TicketPictureCode: res.d.TicketPictureCode?res.d.TicketPictureCode.replace(/\\/g, '/'):'',
            RejectReason: res.d.RejectReason || ''
          }
          that.setData({
            detail,
          })
        }
      },
      errorCallback (err) {
        wx.hideLoading()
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
    var applyRecordUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/HL/PointWaitReview`

    // 跳转到积分指南
    var selfintegralGuideUrl = `${self.domain}a/user/${getApp().globalData.mallId}/SelfintegralGuide`
    // 扫码积分
    self.setData({
      mybonusUrl: mybonusUrl, // 我的积分url
      applyRecordUrl: applyRecordUrl, // 拍照记录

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
  getMallCard: function () {
    let self = this
    wx.showLoading({
      title: '',
    })
    common.invokeAPI(`${api.ApiRootUrl_User}user/GetMallCardInfo`, {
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
          mallCardData: data,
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

}))
