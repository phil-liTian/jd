const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
import getUserCardOpenStatus from '../../../extra/components/getUserCardOpenStatus'
Page(master.build({
  data: {
    mallCardData: {}, //会员卡数据
    consumeConfigData: {}, //扫码积分配置数据
    mybonusUrl: '', //我的积分url
    applyRecordUrl: '', //拍照记录
    isNotMember: true, //判断是否开卡
    subscribeMessageConfig: [
      {
        msgkey: 500,
        template: null,
      },
    ],
    isIcedCard: false,
  },
  goBusinesscirclePlugin (e) {
    wx.navigateToMiniProgram({
      appId: 'wx851d911b862ef7b6',
      path: 'pages/mchIntergral/mchIntergral',
    })
  },
  goPhotoBonus () {
    if(this.data.isIcedCard) {
      this.handleIcedCard()
      return
    }
    common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/photobonus/index`)
  },
  gozfb () {
    const id = getApp().globalData.mallId == 12768 ? 25470 : 25548
    common.goRoutePage(`https://m.mallcoo.cn/v/marketing/article/classify_detail?id=${id}&mid=${getApp().globalData.mallId}`)
  },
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
          //跳转到积分指南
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
  getdata: function () {
    let self = this
    self.getMallCard()
    self.getConsumeConfig()
    var mybonusUrl = `${self.domain}a/user/${getApp().globalData.mallId}/Point/List`
    var applyRecordUrl = `${self.domain}a/user/${getApp().globalData.mallId}/ApplyRecord`
    self.setData({
      mybonusUrl: mybonusUrl, //我的积分url
      applyRecordUrl: applyRecordUrl, //拍照记录
    })
  },
  gotoOBC: function () {
    let self = this
    let localurl = `${self.domain}a/user/${getApp().globalData.mallId}/selfintegral`
    var url = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(localurl)}`
    common.goRoutePage(url, 'reLaunch')
  },
  goRecord () {
    if(this.data.isIcedCard) {
      this.handleIcedCard()
      return
    }
    const self = this
    var applyRecordUrl = `${self.domain}a/user/${getApp().globalData.mallId}/ApplyRecord`
    common.goRoutePage(applyRecordUrl)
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
        console.log(res)
        wx.hideLoading()
        if (res.m == 403) {
          self.gotoOBC()
        } else if(res.m == 416) {
          self.handleIcedCard()
          self.setData({
            isIcedCard: true,
          })
        } else {
          common.showToast(common.errMsg(res.e))
        }
      },
    })
  },
  handleIcedCard () {
    common.showToast('尊敬的会员您的国贸商城会员卡已冻结，如需解冻请到会员中心办理，谢谢！')
  },
  onLoad: function () {
    this.setData({ jifen: getApp().globalData.jifen })
    getUserCardOpenStatus.call(this)
  },
  onShow: function () {
    this.getdata()
  },
}))