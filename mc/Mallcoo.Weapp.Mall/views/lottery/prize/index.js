// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js')
const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: '',
    prizeDetail: {},
    _PrizeID: '',
    _WinRecordID: "",
    APIDomain: getApp().globalData.domain + 'api/fun/', //api域名
    WebDomain: getApp().globalData.domain + 'a/fun/', //web域名
    pageUrl: getApp().globalData.homePageUrl,
    addrId: 0,
    chooseAddressUrl: "",
    userAddressBox: {},
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let headborderList = Array.prototype.map.call([...Array(22)], (_, i) => {
      return i
    })
    this.setData({
      _FortuneID: options.FortuneID,
      _WinRecordID: options.WinRecordID,
      _PrizeID: options.PrizeID
    })
    this.setData({
      headborder: headborderList,
    })
    this.getPrizeDetail();
    this.getAddressUrlData();
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },
  /**
  * 获取详情页信息
  */
  getPrizeDetail: function () {
    let postData = {
      PrizeID: this.data._PrizeID
    }
    let _this = this;
    common.invokeAPI(getApp().globalData.domain + 'api/fun/Lottery/V1/Prize/GetPrizeDetail', postData, {
      successCallback: function (res) {
        if (res.d) {
          let resData = res.d;
          // let Photos = resData.Photos;
          // console.log("Photoooooooooooooooo"+Photos);
          if (resData.Photos!=null) {
            for (let j in resData.Photos) {
              resData.Photos[j] = common.formatImgUrl(resData.Photos[j], 160, 160, 0, 100, '_raw');
            }
          } else {
            resData.Photos = common.formatImgUrl(resData.Photos, 160, 160, 0, 100, '_raw');
          }
          _this.setData({
            prizeDetail: resData
          })
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  getAddressUrlData() {
    let addid = this.data.addrId;
    let self = this;
    let url = getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId + '/User/UserAddressList' + '?attrId=' + addid + '&callbackUrl=' + encodeURIComponent(self.data.pageUrl);
    console.log("url" + url);
    self.setData({
      chooseAddressUrl: url,
    })
  },
  //根据地质id获取用户相关消息
  getdata: function () {
    let self = this;
    wx.showLoading({
      title: '',
    })
    common.invokeAPI(api.ApiRootUrl_Shopping + 'UserInfo/GetByUidAndId?_mid=' + getApp().globalData.mallId + '&addrId=' + self.data.addrId, {}, {
      successCallback: function (res) {
        wx.hideLoading();
        if (res != null && res.m == 1 && res.d != null) {
          let addr = res.d.addr;
          self.setData({
            userAddressBox: addr
          })
        }
      },
      errorCallback: function (res) {
        wx.hideLoading();
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      }

    })
  },
  receive: function () {
    let postData = {
      WinRecordID: this.data._WinRecordID,
      UserID: common.getUid(),
      Receiver: this.data.userAddressBox.UserName,
      Phone: this.data.userAddressBox.Mobile,
      Address: this.data.userAddressBox.Province+this.data.userAddressBox.City+this.data.userAddressBox.District+this.data.userAddressBox.Address,
      AddressRemark: ""
    }
    let _this = this;
    common.invokeAPI(this.domain + 'api/fun/Lottery/V1/Record/User/Receive', postData, {
      successCallback: function (res) {
        if (res.m == 1) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: "领取成功",
            success: function (res) {
              if (getCurrentPages().length > 1) {
                let pages = getCurrentPages()[getCurrentPages().length - 2];
                pages.setData({
                  tabIndex: 2,
                });
               // pages.getTabList();
              }
              wx.navigateBack({
                delta: 1
              });
              //common.goRoutePage(this.data.WebDomain + getApp().globalData.mallId + '/lottery/mylottery?index='+2);
            },
          })
        }
      },
      errorCallback: function (res) {
        //self.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  }
}))