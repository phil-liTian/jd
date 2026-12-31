const master = require('../../utils/app/master.js')
const common = require('../../utils/common')
let timer = null;
let count = 15
Page(
  master.build({
    data: {
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
      shoplistUrl:`${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/shop/list`,  //商户列表
      giftUrl:`${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}`,  //积分换礼
      curLevel:1,
      questionUrl:'',
      cards:[{
        name:'绿卡',
        level:1
      },{
        name:'银卡',
        level:2
      },{
        name:'金卡',
        level:3
      }],
      rightsList:[{
        level:1,
        cardName:'绿卡',
        joinCondit:'免费加入',
        cardPhoto:'https://i1.mallcoo.cn/sp_mall/7eb0o9f8-036a-4890-b02c-5f31cdc9ac57.png',
        items:[{
          name:'免费停车',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/76bdo65f-9ffb-423d-8c0d-5b5e1b1becd7.png',
          imgWidth:44,
          imgHeight:54
        },{
          name:'积分兑换礼品',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/7bb9ob29-270a-48f4-8648-04624bd1557e.png',
          imgWidth:53,
          imgHeight:52
        },{
          name:'积分兑换优惠券',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/77b6oe5d-53f2-4b6a-896c-d214529a72dc.png',
          imgWidth:54,
          imgHeight:47
        },{
          name:'低碳行为奖励',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/76bcob42-9a70-4706-897c-97cfbb57eea0.png',
          imgWidth:49,
          imgHeight:49
        },{
          name:'积分共享',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/78b4od41-1347-4faf-bdd4-ad20282646b1.png',
          imgWidth:61,
          imgHeight:50
        },{
          name:'生日周2倍积分',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/79b4o049-a57b-4d53-b7a3-3b14c6c538c9.png',
          imgWidth:61,
          imgHeight:50
        },{
          name:'欢迎礼100积分',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/7fb8o537-5193-4722-995f-243b794e336f.png',
          imgWidth:62,
          imgHeight:50
        }]
      },{
        level:2,
        cardName:'银卡',
        joinCondit:'当天消费满2千或12个月消费满5千',
        cardPhoto:'https://i1.mallcoo.cn/sp_mall/7bbdo568-948a-4fa4-95fb-8d41ea7ee07f.png',
        items:[{
          name:'免费停车',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/76bdo65f-9ffb-423d-8c0d-5b5e1b1becd7.png',
          imgWidth:44,
          imgHeight:54
        },{
          name:'积分兑换礼品',
          subTitle:'95折',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/7bb9ob29-270a-48f4-8648-04624bd1557e.png',
          imgWidth:53,
          imgHeight:52
        },{
          name:'积分兑换优惠券',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/77b6oe5d-53f2-4b6a-896c-d214529a72dc.png',
          imgWidth:54,
          imgHeight:47
        },{
          name:'低碳绿色积分',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/76bcob42-9a70-4706-897c-97cfbb57eea0.png',
          imgWidth:49,
          imgHeight:49
        },{
          name:'积分共享',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/78b4od41-1347-4faf-bdd4-ad20282646b1.png',
          imgWidth:61,
          imgHeight:50
        },{
          name:'生日周3倍积分',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/79b4o049-a57b-4d53-b7a3-3b14c6c538c9.png',
          imgWidth:61,
          imgHeight:50
        },{
          name:'升级礼',
          subTitle:'30元代金券',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/7fb8o537-5193-4722-995f-243b794e336f.png',
          imgWidth:51,
          imgHeight:51
        }]
      },{
        level:3,
        cardName:'金卡',
        joinCondit:'当天消费满5千或12个月消费满2万',
        cardPhoto:'https://i1.mallcoo.cn/sp_mall/71bdo56b-3e3d-4454-a080-13583b1ab8ba.png',
        items:[{
          name:'免费停车',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/76bdo65f-9ffb-423d-8c0d-5b5e1b1becd7.png',
          imgWidth:44,
          imgHeight:54
        },{
          name:'积分兑换礼品',
          subTitle:'9折',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/7bb9ob29-270a-48f4-8648-04624bd1557e.png',
          imgWidth:53,
          imgHeight:52
        },{
          name:'积分兑换优惠券',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/77b6oe5d-53f2-4b6a-896c-d214529a72dc.png',
          imgWidth:54,
          imgHeight:47
        },{
          name:'低碳行为奖励',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/76bcob42-9a70-4706-897c-97cfbb57eea0.png',
          imgWidth:49,
          imgHeight:49
        },{
          name:'积分共享',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/78b4od41-1347-4faf-bdd4-ad20282646b1.png',
          imgWidth:61,
          imgHeight:50
        },{
          name:'生日周5倍积分',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/79b4o049-a57b-4d53-b7a3-3b14c6c538c9.png',
          imgWidth:61,
          imgHeight:50
        },{
          name:'升级礼',
          subTitle:'88元代金券',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/7fb8o537-5193-4722-995f-243b794e336f.png',
          imgWidth:51,
          imgHeight:51
        },{
          name:'指定商户免排队',
          imgUrl:'https://i1.mallcoo.cn/sp_mall/77f518e1-0eb1-4fb7-af6a-0ac1fa1747d6.png',
          imgWidth:62,
          imgHeight:51
        }]
      }],
      winBonus:[{
        name:'消费积分',
        iconUrl:'https://i1.mallcoo.cn/sp_mall/7cb5pcbb-c354-4928-b4bf-0447684e572f.png',
        iconWidth:60,
        iconHeight:66
      },{
        name:'低碳积分',
        iconUrl:'https://i1.mallcoo.cn/sp_mall/79bfpf41-0613-447b-b133-eb3fab6cac71.png',
        iconWidth:68,
        iconHeight:60
      },{
        name:'小程序签到',
        iconUrl:'https://i1.mallcoo.cn/sp_mall/7ebdpdb7-9196-4108-8ab5-90fcfd39eb5a.png',
        iconWidth:64,
        iconHeight:65
      },{
        name:'完善资料',
        iconUrl:'https://i1.mallcoo.cn/sp_mall/76b8pf81-501f-4279-8fc9-4955e2e27a73.png',
        iconWidth:60,
        iconHeight:60
      }],
      consumeBonus:[{
        name:'兑换礼品',
        iconUrl:'https://i1.mallcoo.cn/sp_mall/77b3paf7-fcba-4e79-bd59-dbe450e819fd.png',
        iconWidth:58,
        iconHeight:64
      },{
        name:'兑换优惠券',
        iconUrl:'https://i1.mallcoo.cn/sp_mall/76b7p2df-0ae6-4827-b628-e3cb2e49032e.png',
        iconWidth:74,
        iconHeight:66
      },{
        name:'专属活动报名',
        iconUrl:'https://i1.mallcoo.cn/sp_mall/79bfp48d-cecc-4334-aa23-564ac48433a8.png',
        iconWidth:74,
        iconHeight:66
      },{
        name:'积分共享',
        iconUrl:'https://i1.mallcoo.cn/sp_mall/7bb1pfd4-6945-42d2-ae9c-8b48bd9de5ec.png',
        iconWidth:70,
        iconHeight:73
      }]
    },
    onUnload () {
      clearInterval(timer)
    },
    onHide () {
      clearInterval(timer)
    },
  
    onLoad() {
      this.gettimeConfig()
    },
    onShareAppMessage() {
      return {
        title: '加速升级，玩转积分，查看攻略赢奖励吧！',
        imageUrl: 'https://i1.mallcoo.cn/sp_mall/7ab0ya9d-4027-49d8-908a-8e8fbba704f7.jpg',
        path:this.shareUrl
      }
    },
    gettimeConfig () {
      let postData = {
        MallID: getApp().globalData.mallId,
        templateName: '吉宝季景天地-会员攻略',
      }
      common.invokeAPI(`${this.domain}api/customv3/CustomPage/getModulsByName`, postData,{
        successCallback:res => {
          console.log('时间配置',res)
          const elementList = res.d.data[0].elementList[0];
          const questionUrl = elementList.property.questionUrl.value;
          this.setData({
            questionUrl
          })
          let pageTime = +elementList.property.pageLookTime.value;
             timer = setInterval(() => {
              pageTime--
              console.log('pageTime',pageTime)
              if (pageTime == 0) {
                clearInterval(timer)
                this.getBonus()
              }
             },1000)
        }
      })
    },
    getBonus () {
      const params = {
        MallID:getApp().globalData.mallId
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/JiBao/BrowseReceive`,params,{
        successCallback:res => {
          console.log('浏览奖励积分',res)
        }
      })
    },

    changeClick (e) {
      const {level} = e.currentTarget.dataset;
      this.setData({
        curLevel:level
      })
    },
    changeCard (e) {
      const current = e.detail.current;
      const level = current + 1;
      this.setData({
        curLevel:level
      })
    }
  }),
)
