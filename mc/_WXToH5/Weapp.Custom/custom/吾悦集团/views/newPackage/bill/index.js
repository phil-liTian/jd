const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      billData: {},
      backgroundValue: 'rgba(255, 255, 255, 0)',
      UserInfo:"",
      mallName:""
    },

    onLoad: function () {
      this.getMemberMonthConsumeBill();
      this.getUserAndMallCard();
      this.GetMallName();
    },
    onReady: function () {

    },
    
    getMemberMonthConsumeBill: function () {
      let postData = {
        Mallid: app.globalData.mallId,
      };
      common.invokeAPI(app.globalData.domain + 'api/custom/XCWY/GetMemberMonthConsumeBill', postData, {
        successCallback: (res) => {
          if (res && res.d) {
            let billData = res.d;
            if (res.d.BillingTime) {
              let billingTime = new Date(res.d.BillingTime.replace(/-/g, '/'));
              billData.billingTimeYear = billingTime.getFullYear();
              billData.billingTimeMonth = billingTime.getMonth() + 1;
            }
            let consumeLevel = res.d.ConsumeLevel;
            let level = 0;
            switch (consumeLevel) {
              case 0:
                level = 0;
                break;
              case 1:
                level = 99;
                break;
              case 2:
                level = 98;
                break;
              case 3:
                level = 97;
                break;
              case 4:
                level = 96;
                break;
              case 5:
                level = 95;
                break;
              case 6:
                level = 90;
                break;
              case 7:
                level = 80;
                break;
              case 8:
                level = 70;
                break;
              case 9:
                level = 60;
                break;
              case 10:
                level = 59;
                break;
            }
            billData.consumeLevel = level;
            this.setData({
              billData
            })
          }
        },
        errorCallback: (res) => {
          wx.showToast({
            icon: 'none',
            title: res.e,
          })
        }
      })
    },
    getUserAndMallCard: function () {
      let self = this;
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(self.domain + 'api/custom/Common/GetUserAndMallCard', postData, {
        successCallback: function (res) {
          if (res.d !== null) {

            let UserInfo = res.d 
            self.setData({
              UserInfo
            })
          }
        },
        errorCallback: function (res) {
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    },
    GetMallName: function () {
      let self = this;
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(self.domain + 'api/custom/Mall/GetMallName', postData, {
        successCallback: function (res) {
          if (res.d !== null) {

            let mallName = res.d 
            self.setData({
              mallName
            })
          }
        },
        errorCallback: function (res) {
          //self.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg
          });
        }
      });
    },
  })
)
