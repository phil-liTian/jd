const common = require('../../../utils/common.js')
const thousandSeparator = require('../../common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    CardPhoto: '',
    validDate: '',
    userInfo: {},
    minValue: '',
    maxValue: '',
    bound: 0,
    groupamt: 0,
    needValue: 0,
    isLogin: true,
    showCode: false,
    pageUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`,
    barCodeUrl: '', //条形码
    qrCodeUrl: '', //二维码
    nextGradeName: '',
    progressRate: 0,
    showCom: false,
    typeid: '',
  },

  async attached() {
    const isLogin = common.isLogin()
    this.setData({
      isLogin,
    })
    if (common.isLogin()) {
      // await this._getgroupDetail()
      this.getUserInfo()
      this.getData()
    } else {
      this._getCardPgoto(0)
    }
  },

  /**
   * 组件的方法列表
   */
  methods: {
    codeClose() {
      this.setData({
        showCode: false,
      })
    },
    getMallCard() {
      if (!common.isLogin()) {
        common.showToast('请先登录')
        return
      }
      this.setData({
        showCode: true,
      })
      const params = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/Get`, params, {
        successCallback: res => {
          console.log('条形码', res)
          let data = res.d

          if (data) {
            let barCode = encodeURIComponent(data.BarCode)
            let qrCode = encodeURIComponent(data.QrCode)
            let barCodeUrl = data.BarCode
            let qrCodeUrl = data.QrCode
            if (!common.isNullOrEmpty(barCode)) {
              barCodeUrl = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateBarCode?code=' + barCode + '&w=710&h=140'
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId + '/service/CreateQrCode?code=' + qrCode + '&w=440&h=440'
            }
            console.log('barCodeUrl', barCodeUrl)
            console.log('qrCodeUrl', qrCodeUrl)

            this.setData({
              barCodeUrl,
              qrCodeUrl,
            })
          }
        },
      })
    },
    gotoLogin() {
      let url = this.data.pageUrl
      common.goAuthPage(url)
    },
    gotoUserInfo: function() {
      const url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info`
      if (common.isLogin()) {
        common.goRoutePage(url + '?redirectUrl=' + encodeURIComponent(this.data.pageUrl))
      } else {
        common.goAuthPage(this.data.pageUrl)
      }
    },
    gotoObc: function() {
      const redirect = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center#p=openorbindcard`
      var obcurl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/changecard?type=choosecard&redirectUrl=${encodeURIComponent(
        `${redirect}`,
      )}`
      common.goRoutePage(obcurl)
    },
    _getgroupDetail() {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/WuShang/groupamt`, params, {
        successCallback: res => {
          if (res.d.data) {
            const groupamt = JSON.parse(res.d.data).groupamt
            const bound = JSON.parse(res.d.data).bound || '0'
            this.setData({
              bound,
              groupamt,
            })
            const typeid = this.data.typeid
            this.getCardInfo(typeid)
            // this.getUserInfo()
          }
        },
      })
    },
    getData() {
      const { domain, mallId } = getApp().globalData

      const mallIds = [10822, 10757, 10750, 10748, 10747, 10573, 10572, 10486, 10244, 10572, 10714, 10008, 10135]
      if (!mallIds.includes(mallId)) {
        return
      }
      common.invokeAPI(
        `${domain}api/customv2/WuShang/GetMemberValidDate`,
        {
          mallId,
        },
        {
          successCallback: res => {
            if (res.d) {
              const { validDate } = res.d
              // const time = new Date(validDate)
              this.setData({
                validDate: validDate,
              })
            }
          },
          errorCallback: console.log,
        },
      )
    },
    getUserInfo() {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetUserAndMallCard`, params, {
        successCallback: res => {
          console.log('定制用户信息', res)
          const userInfo = res.d
          const CardLevel = res.d.CardLevel
          this._getCardPgoto(CardLevel)

          userInfo.CardNo = userInfo.CardNo.replace(/\s/g, '').replace(/(.{4})/g, '$1 ')
          const typeid = res.d.CardTypeID

          if (common.isNullOrEmpty(userInfo.Avatar)) {
            userInfo.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          } else if (userInfo.Avatar.indexOf('http') < 0) {
            userInfo.Avatar = common.formatImgUrl(userInfo.Avatar, 105, 105, 1, 100, '_raw')
          }
          this.setData({
            userInfo,
            typeid,
          })
          this._getgroupDetail()

          this._getNexCardName(CardLevel)
        },
      })
    },
    async getCardInfo(id) {
      const postData = {
        id,
        MallID: getApp().globalData.mallId,
      }
      const res = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/WuShang/getCardScheduleConfig`, postData)
      const minValue = thousandSeparator.thousandSeparator(res.d.data.start)
      const maxValue = thousandSeparator.thousandSeparator(res.d.data.end)
      const groupamt = +this.data.groupamt
      console.log('groupamt---', groupamt)
      let needValue = thousandSeparator.thousandSeparator(parseFloat(res.d.data.end - groupamt))
      if (res.d.data.end - groupamt <= 0) {
        needValue = 0
      }
      const progressRate = (groupamt / res.d.data.end) * 100
      this.setData({
        minValue,
        maxValue,
        needValue,
        progressRate,
      })
    },
    async _getCardPgoto(CardLevel) {
      let postData = {
        MallID: getApp().globalData.mallId,
        templateName: '武商卡样',
      }
      const res = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData)
      const eleList = res.d.data[0].elementList
      const curLevel = eleList.filter(ele => +ele.property.module1ele0.value === CardLevel)
      const CardPhoto = common.formatImgUrl(curLevel[0].property.module1ele1.value, 710, 370, 1, 80, 'jpg')
      this.setData({
        CardPhoto,
      })
    },
    async _getNexCardName(CardLevel) {
      const postData = {
        MallID: getApp().globalData.mallId,
      }
      const res = await common.invokeAPI(`${getApp().globalData.domain}api/user/User/GetMemberRaidersCard`, postData)
      console.log('卡列表', res)
      const MemberCardConfigList = res.d.MemberCardConfigList
      const index = MemberCardConfigList.findIndex(ele => ele.CardLevel === CardLevel)
      try {
        const nextGradeName = MemberCardConfigList[index + 1].Title
        console.log('nextGradeName', nextGradeName)

        this.setData({
          nextGradeName,
        })
      } catch (error) {
        console.log('nextGradeName', '无')

        this.setData({
          nextGradeName: null,
        })
      }
    },
  },
})
