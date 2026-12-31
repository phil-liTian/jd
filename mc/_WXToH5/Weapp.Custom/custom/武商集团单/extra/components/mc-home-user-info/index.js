const common = require('../../../utils/common.js')
Component({
  properties: {
    
  },
  data: {
    isLogin:false,
    bound:0,
    Mobile:'',
    showData:false,
    cardList:[{
      cardLevel:1,
      CardPhoto:'https://i1.mallcoo.cn/sp_mall/7acf20b0-4425-4e7c-a83b-89fb4141ea76.png',
    },{
      cardLevel:2,
      CardPhoto:'https://i1.mallcoo.cn/sp_mall/7acf20b0-4425-4e7c-a83b-89fb4141ea76.png',
    },{
      cardLevel:3,
      CardPhoto:'https://i1.mallcoo.cn/sp_mall/7ac52e24-b477-47e7-9b8c-d7ae6b4efbdf.png',
    },{
      cardLevel:4,
      CardPhoto:'https://i1.mallcoo.cn/sp_mall/70c72c9b-7f7d-479a-8b7e-8e2d546d643f.png',
    },{
      cardLevel:5,
      CardPhoto:'https://i1.mallcoo.cn/sp_mall/7bc225b2-cd3a-45c2-97f2-bb34c18a44e2.png',
    },{
      cardLevel:6,
      CardPhoto:'https://i1.mallcoo.cn/sp_mall/74c72de3-52ee-4937-acec-68173ef3990d.png',
    },{
      cardLevel:7,
      CardPhoto:'https://i1.mallcoo.cn/sp_mall/76cd2988-57e1-447f-890b-702ff1475c64.png',
    },{
      cardLevel:8,
      CardPhoto:'https://i1.mallcoo.cn/sp_mall/75cb2035-1dd6-4ddb-a0a5-a05139a3de9b.png',
    },{
      cardLevel:9,
      CardPhoto:'https://i1.mallcoo.cn/sp_mall/7dc02f22-dad9-4feb-bc92-2309b8b3e5ac.png',
    },{
      cardLevel:10,
      CardPhoto:'https://i1.mallcoo.cn/sp_mall/7bc427aa-db61-4e4c-aac9-adb38c03d8d5.png',
    }],
  },
  attached () {
    const isLogin = common.isLogin()
    this.setData({
      isLogin,
    })
    if (common.isLogin()) {
      this.getUserInfo()
      this._getgroupDetail()
    } 
  },
  ready () {},
  methods: {
    gotoLogin () {
      let url = this.data.pageUrl
      common.goAuthPage(url)
    },
    gotoUserInfo () {
      const url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
      if (common.isLogin()) {
        common.goRoutePage(`${url}?redirectUrl=${encodeURIComponent(this.data.pageUrl)}`)
      } else {
        common.goAuthPage(this.data.pageUrl)
      }
    },
   
    gotoObc () {
      const redirect = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center#p=openorbindcard`
      var obcurl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/changecard?type=choosecard&redirectUrl=${encodeURIComponent(
        `${redirect}`
      )}`
      common.goRoutePage(obcurl)
    },
    _getgroupDetail () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/WuShang/groupamt`, params, {
        successCallback: res => {
          if (res.d.data) {
            const bound = JSON.parse(res.d.data).bound || '0'
            this.setData({
              bound,
              showData:true,
            })
          }
        },
      })
    },
    getUserInfo () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetUserAndMallCard`, params, {
        successCallback: res => {
          console.log('定制用户信息', res)
          const userInfo = res.d
          const reg = /^(\d{3})\d{4}(\d{4})$/  
          const Mobile = userInfo.Mobile.replace(reg, '$1****$2')
          const CardLevel = res.d.CardLevel
          const {cardList} = this.data
          const cardPhoto = cardList.find(ele => ele.cardLevel === CardLevel).CardPhoto
          console.log('cardPhoto',cardPhoto)
          this.setData({
            Mobile,
            cardPhoto,
            userInfo,
          })
        },
      })
    },
  },
})
