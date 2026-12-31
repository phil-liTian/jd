const common = require('../../../../utils/common.js')
import myBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [myBehavior],
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      value: false,
      observer (value) {
        if (!value) {
          return
        }
        const isLogin = common.isLogin()
        this.setData({
          isLogin: common.isLogin(),
        })
        if (isLogin) {
          this.getUserInfo()
          this.getMallCard()
        }
      },
    },
  },
  data: {
    showCode: false,
    CardTitle: '',
    CardNo: '',
    barCodeUrl: '',
    qrCodeUrl: '',
    CardPhoto:'',
    raidersUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Raiders`,
    privilegeUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`,
  },
  methods: {
    hideCode () {
      this.setData({
        showCode: false,
      })
    },
    showqrCode () {
      this.setData({
        showCode: true,
      })
    },
    replaceStr (str) {
      return str.replace(/(.{4})/g, '$1 ')
    },
    getMallCard: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/Get`, postData, {
        successCallback: function (res) {
          let data = res.d
          if (data != null) {
            let barCode = data.BarCode
            let qrCode = data.QrCode
            let barCodeUrl = data.BarCode
            let qrCodeUrl = data.QrCode
            if (!common.isNullOrEmpty(barCode)) {
              barCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140`
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
            }
            self.setData({
              CardNo: self.replaceStr(data.CardNo),
              CardTitle: data.CardTitle,
              barCodeUrl,
              qrCodeUrl,
            })
          }
        },
        errorCallback: function () {},
      })
    },
 
    // 获取用户信息
    async getUserInfo () {
      var requestData = { MallId: getApp().globalData.mallId }
      const {d} = await common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetUserAndMallCard`, requestData)
      const CardTitle = d.CardTitle
      const CardLevel =  d.CardLevel
      let postData = {
        MallID: getApp().globalData.mallId,
        templateName: '天环广场个人中心会员卡',
      }
      const res = await common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, postData)
      const module = res.d.data.filter(ele => ele.moduleId === 'module1')
      if (module.length > 0) {
        const cardInfo = module[0].elementList.filter(ele => ele.property.module1ele1.value == CardLevel)
        const CardPhoto = common.formatImgUrl(cardInfo[0].property.module1ele2.value,428,622,1,100,'png')
        console.log('cardPhoto',CardPhoto)
        this.setData({
          CardPhoto,
        })
      }
    },

  },
})
