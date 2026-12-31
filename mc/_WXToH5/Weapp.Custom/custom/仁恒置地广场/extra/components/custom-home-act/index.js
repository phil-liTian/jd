const common = require("../../../utils/common.js");
import myBehavior from '../commonBehavior'
Component({
  behaviors: [myBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
 
  },

  /**
   * 组件的初始数据
   */
  data: {
    giftUrl:`${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}`,
    promotionUrl:`${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=1&orderF=5&IsNew=true`,
    
    actType:-1,
    giftList:[],
    activityList:[],
    newShopList:[],
    articleInfo:{},
    type:1,
    tabs:[],
    classifiid:''
  },
  attached() {
   
    this.getModule()
    
  },
  ready() {},
  /**
   * 组件的方法列表
   */
  methods: {
    gotoPages () {
      const cid = this.data.classifiid
      const url = `${getApp().globalData.domain}a/content/${getApp().globalData.mallId}/article/list?cid=${cid}&t=`;
      common.goRoutePage(url)
    },
    getModule () {
      const params = {
        MallID: getApp().globalData.mallId,
        templateName: '首页-分类配置',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, params, {
        successCallback:res => {
          console.log('res',res)
          const data = res.d.data;
          if (data[0].show && data.length > 0) {
            const elementList = data[0].elementList.filter(ele => ele.property.module1ele1.value == 1)
            for (const item of elementList) {
             console.log('item',item)
              item.type = item.property.module1ele2.value;
              item.classifiid = item.property.module1ele0.value;
            }
            this.setData({
              tabs:elementList,
              actType:elementList[0].type
            })
            const  {tabs} = this.data;
            const type = tabs[0].type;
            
            const classifiid = tabs[0].classifiid
            this.setData({
              classifiid
            })
            this.switchType(type,classifiid)
          }
        
        }
      })
    },
    switchType(type,classifId) {
      
      switch(type) {
        case '0':
          this.getNewShop(classifId)
          break;
        case '1':
          this.getgiftList()
          break;
        case '2':
          this.getActs()
          break;
        case "3":
          this.getNewShop(classifId)
          break;
      }
    },
    resetData () {
      this.setData({
        giftList:[],
        activityList:[],
        newShopList:[],
      })
    },
    tabClick:common.throttle(function(e){
      const {type,classifiid} = e.currentTarget.dataset
      if (this.data.actType == type) {
        return;
      }
      this.resetData()

      this.switchType(type,classifiid)
      this.setData({
        classifiid,
        actType:type
      })
    },300),
    
    // 新店开业
    getNewShop (classifiid) {
      // wx.showLoading({
      //   title:'加载中',
      //   mask:true
      // })
      const params = {
        cid: classifiid,
        mallid: getApp().globalData.mallId,
        pi: 1,
        ps: 6,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/content/article/GetList`,params,{
        successCallback: res => {
          console.log('00000')
          wx.hideLoading()
          const {l,c} = res.d;

          if (l && l.length > 0) {
            for (const item of l) {
              item.img = common.formatImgUrl(item.p,302,302,1, 100, '_raw')
            }
            this.setData({
              articleInfo:c,
              newShopList:l
            })
          }
        }
      })
    },
    getgiftList () {
      // wx.showLoading({
      //   title:'加载中',
      //   mask:true
      // })
      const params = {
        bs: "",
        ce: 0,
        cid: "",
        mid: getApp().globalData.mallId,
        pi: 1,
        ps: 6
      }
      common.invokeAPI(`${getApp().globalData.domain}api/gift/giftmanager/GetGiftInfoList`,params,{
        successCallback:res => {
          wx.hideLoading()
          console.log('积分换礼',res)
          const result = res.d
          const giftList = this.data.giftList
          for (let i = 0; i < result.length; i++) {
            let imgUrl = common.formatImgUrl(result[i].p, 750, 375, 4)
            if (result[i].iht) {
              imgUrl = common.formatImgUrl(result[i].tn, 750, 375, 4)
            }
            var integral = result[i].IsVipPrice ? result[i].DiscountBonus : result[i].b;
            var payMoney = result[i].IsVipPrice ? result[i].DiscountPayMoney : result[i].PayMoney;
            var marketPrice = result[i].MarketPrice
            giftList.push({
              id: result[i].id,
              img: imgUrl,
              title: result[i].n,
              integralOrg: integral,
              integral: common.numSeparateFormat(integral),
              href:  `${getApp().globalData.domain}a/gift/${getApp().globalData.mallId}/detail?gid=${ result[i].id}`,
              stock: result[i].sc,
              payType: result[i].PayType,
              payMoneyOrg: payMoney,
              payMoney: common.numSeparateFormat(payMoney),
              IsVipPrice: result[i].IsVipPrice,
              marketPrice: marketPrice,
              IsAboutBegin: result[i].IsAboutBegin

            });
          }
          this.setData({
            giftList
          })
        },
        errorCallback: function() {
          wx.hideLoading()
        }
      })
    },
    // 活动
    getActs () {
      // wx.showLoading({
      //   title:'加载中',
      //   mask:true
      // })
      const params = {
        MallID: getApp().globalData.mallId,
        Type: "1",
        dataType: 0,
        orderField: 1,
        pageIndex: 1,
        pageSize: 6
      }
      common.invokeAPI(`${getApp().globalData.ApiRootUrl_Hui}Promotion/GetProIndexList`,params,{
        successCallback:res => {
          console.log('活动',res)
          wx.hideLoading()
          const result = res.d.PromotionModelList
          var that = this;
          result.forEach(function(item) {
            // 调整跳转链接
              if (item.Version == 2) {
                item.hrefUrl = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${item.ID}`
              } else {
                item.hrefUrl = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${item.ID}`
              }
      
            //状态
            switch (item.Status) {
              case 1:
                item.tagName = '进行中';
                item.tagClassName = 'flag2';
                break;
              case 2:
                item.tagName = '即将开始';
                item.tagClassName = 'flag1';
                break;
              case 3:
                item.tagName = '已结束';
                item.tagClassName = 'flag3';
                break;
              default:
                break;
            }
            item.imgUrl = common.formatImgUrl(item.Photo, 142, 142, 1, 80);
            //活动时间
            item.Time = common.dateFormat(item.StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(item.EndTime, 'yyyy.MM.dd')
          })
          this.setData({
            activityList:result
          })
        },
        errorCallback: function() {
          wx.hideLoading()
        }
      })
    },
   
  },
})
