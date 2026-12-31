const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const CUtil = require('../utils/CUtil.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      //初始化数据
      initData: {},

      applyMerchList: [],

      isGiftPopShow: false,
      errorTitle:"",
      errorInfo:"",
    },
    onLoad: function(options) {
      console.log('CUtil', CUtil)
      console.log('optionsoptions', options)
      this.setData({
        id: options.id || 0,
        type: options.type,
      })
    },
    onShow: function() {
      this.getDetail();
    },
    getDetail() {
      let postData = {},
        that = this,
        details = that.data
      postData.ID = details.id
      common.invokeAPI(getApp().globalData.domain + 'api/home/SmallTicketQrCode/GetInfoByID', postData, {
        successCallback: function(res) {
          if (res.d != null) {
            let tempData = res.d

            tempData.Desc = `<div style="word-break: break-word;white-space: pre-wrap;">${tempData.Desc}</div>`

            tempData.UseDesc = CUtil.toNullTrim(tempData.UseDesc) != "" ? common.formatRichText(CUtil.toNullTrim(tempData.UseDesc)) : CUtil.toNullTrim(tempData.UseDesc)

            //加载数据
            that.setData({
              initData: tempData,
            })

            //获取商户信息
            if (tempData.Verification == 3) {
              that.GetShop(tempData.ID)
            }
          }
        },
        errorCallback: function(res) {
          let info = res.e
          if(res.m == 0){
            info = "数据不存在"
          }else if(res.m == 638){
            info = "亲，这张券已经被领取过了哦"
          }
          that.setData({
            isGiftPopShow: true,
            errorTitle: '领取失败',
            errorInfo: info
          })
        },
      })
    },

    //获取商户信息
    GetShop: function(cvrID) {
      let that = this
      var postData = {}
      common.invokeAPI(CUtil.apiDomain + '/mycoupon/GetShopByCVRID?cvrID=' + cvrID, postData, {
          successCallback: function(res) {
            console.log('res', res)
            if (res != null) {
              //判断数据是否获取失败
              if (res.m == 0) {
                common.showToast(res.e)
                return
              }
              let data = res.d || [];  
              data.forEach(item => {    
                if (item.ShopList){
                  item.ShopList = item.ShopList.filter(function (item) {
                    return item.ShopName != null && item.ShopName != ''
                  })
                }        
              })
              let firstMallId = 0;
              data.forEach((item, index)=>{
                item.showMallTitle = true
                if (index == 0) {
                  firstMallId = item.MallID;
                  item.firisOpen = true
                } else {
                  if (item.MallID == firstMallId){
                    item.firisOpen = true
                  }else{
                    item.firisOpen = false
                  }
                  if (item.MallID == data[index - 1].MallID){
                    item.showMallTitle = false
                  }
                }
              });
              
              that.setData({
                applyMerchList: data
              })

              //处理”展示“是否存在,初始化商户信息
              data.forEach((item, index) => {
                if (item.ShopList && item.ShopList.length > 1) {
                  let firstOne = 0
                  let firstHeight = 0
                  wx.createSelectorQuery().select(`#sbord_${item.ShopList[0].ShopID}`).boundingClientRect(rect => {
                      if(rect != null) {
                        firstOne = rect.top
                        firstHeight = rect.height
                      }
                    })
                    .exec()
                  wx.createSelectorQuery().select(`#sbord_${item.ShopList[item.ShopList.length - 1].ShopID}`)
                    .boundingClientRect(rect => {
                      //console.log('rect.top == firstOne', rect.top == firstOne);
                      if (rect != null) {
                        //console.log(firstOne, rect.top);
                        let maxH = 2 * (firstHeight + 10)
                        item.isShow = rect.top - firstOne >= maxH
                        //item.isShow = (rect.top != firstOne)
                      }
                      that.setData({
                        applyMerchList: data,
                      })
                    }).exec()
                }
              })
            }
          },
        }
      )
    },
    // 商场 展开/收起
    togshop: function(e){
      var idx = e.currentTarget.dataset.index;
      var applyMerchList = this.data.applyMerchList;
      var mallid = applyMerchList[idx].MallID;
      var firisOpen = applyMerchList[idx].firisOpen
      applyMerchList.forEach((item) => {
        if (item.MallID == mallid){
          item.firisOpen = !firisOpen
        }
      });
      this.setData({
        applyMerchList: applyMerchList,
      })
    },
    gotoDetail(e) {
      let id = e.currentTarget.dataset.id;
      let mallid = e.currentTarget.dataset.mallid
      if (mallid == getApp().globalData.mallId) {
        let url = this.domain + "a/home/" + mallid + "/shop/detail?id=" + id;
        common.goRoutePage(url)
      }
    },
    /**
     * 点击适用商户
     */
    checkapply: function(e) {
      var idx = e.currentTarget.dataset.index
      // this.data.applyMerchList[idx].isOpen = !this.data.applyMerchList[idx]
      //   .isOpen

      this.setData({
        [`applyMerchList[${idx}].isOpen`]: !this.data.applyMerchList[idx].isOpen,
        [`applyMerchList[${idx}].isShow`]: false
      })
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl;
      return {
        path: shareUrl
      }
    },
    /**
     * 立即领取
    */
    handleReceive () {
      let postData = {},
        that = this,
        details = that.data
      postData.ID = details.id
      postData.sendType = details.type
      postData.MallID = getApp().globalData.mallId
      common.invokeAPI(CUtil.apiDomain + '/MyCoupon/GetCoupon', postData, {
        successCallback: function(res) {
          //判断是否领取成功
          if (res.m == 1) {
            common.showToast("领取成功")
            setTimeout(function () {
              let url = `${CUtil.mDomain}/${getApp().globalData.mallId}/MyCoupon/Details?couponID=${res.d}`
              common.goRoutePage(url);
            }, 1500);
          }
        },
        errorCallback: function(res) {
          let info = res.e
          if(res.m == 636){
            info = "您今日已达到此券的领取数量上限"
          }else if(res.m == 637){
            info = "您已达到此券的领取数量上限"
          }else if(res.m == 638){
            info = "抱歉，此券已无库存"
          }
          that.setData({
            isGiftPopShow: true,
            errorTitle: '领取失败',
            errorInfo: info
          })
        },
      })
    },
    gotoHome: function(){
      common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
    },
  })
)
