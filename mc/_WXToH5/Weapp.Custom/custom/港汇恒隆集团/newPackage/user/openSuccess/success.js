const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
// const { push } = require('../../../config/route.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight:  getApp().globalData.statusBarHeight + 44,
      ShowContent:false,
      QRData:'',
      Type:'0',
      PageUrl:'',
    },

    
    GetMemberProfile: function () {
      var self = this
      let mobile = common.getCookie('_mobile')

      if (common.isNullOrEmpty(mobile)) {
        let url = this.data.pageUrl
        common.goAuthPage(url)
        return false
      }

      let data = {
        MallID: getApp().globalData.mallId,
        CheckMemberKey: mobile,
      }

      var dataString = this.data.Type + "," + this.data.QRData;
      // let customObcUrl = getApp().globalData.domain + "a/custom/" + getApp().globalData.mallId + "/HL/opencard?_ops_id=20001&_ops_data=" + encodeURIComponent(dataString);
      let customObcUrl = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/obc?_ops_id=20001&_ops_data=" + encodeURIComponent(dataString);

      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/GetMemberProfileV3', data, {
        successCallback(res) {
          if(res.d && res.d.MemberProfile){
            if(res.d.MemberProfile.TierCode !="000000000" && (res.d.mallcard == null || res.d.mallcard.ID==0)){
              //线下有会员，正式会有，线上无卡，直接绑卡
              common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/changecard?redirectUrl=" + encodeURIComponent(self.data.redirectUrl), "reLaunch");
              return
            }else if(res.d.MemberType == 1 && res.d.mallcard && res.d.mallcard.ID != 0 ){
              //线下有会员，线上有卡 //回首页
              common.goRoutePage(getApp().globalData.domain + "a/home/" + getApp().globalData.mallId, "reLaunch");
              return
            }else{
               common.goRoutePage(customObcUrl, "reLaunch");
            }

          }else{
            common.goRoutePage(customObcUrl, "reLaunch");
          }

        },
        errorCallback: function (err) {
          if (err.m == 10050001) {
            common.goRoutePage(customObcUrl, "reLaunch");
          }else if(err.m == -1){
             common.showToast('接口响应超时，请稍后再试')
          }
        }
      })

    },

    loadPage: function () {
      
      if (!common.isLogin()) {
        //未登录，直接加参数去登陆
        var pUrl = decodeURIComponent(this.data.PageUrl)
        var dataString = this.data.Type + "," + this.data.QRData;

        if (pUrl.indexOf("?") > -1) {
          pUrl += "&_ops_id=" + 20001;
          pUrl += "&_ops_data=" + encodeURIComponent(dataString);
        } else {
          pUrl += "?_ops_id=" + 20001;
          pUrl += "&_ops_data=" + encodeURIComponent(dataString);
        }
        debugger;
        console.log("77 -== " + pUrl);

        //_ops_id=20001,定制-武汉恒隆拉新 业务；
        var loginURL = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/login?hltype=cobc&_ops_id=20001&_ops_data="+ encodeURIComponent(dataString) +"&redirectUrl=" + encodeURIComponent(pUrl)
        // var loginURL = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/login?&type=cobc&redirectUrl=" + encodeURIComponent(pUrl)
        common.goRoutePage(loginURL, "reLaunch")

      }else{
        //验证会员状态
        this.GetMemberProfile()
      }

    },

    /**
     * 拉新活动 接口
     */
    getQROpenCardConfig: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        QRData: self.data.QRData,
        Type: self.data.Type,
      };
      common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/CheckQROpenCardActivity', postData, {
        successCallback: function (res) {

          self.loadPage()

        }, errorCallback: function (res) {
          if (!common.isNullOrEmpty(res.e)) {
            self.setData({
              ShowContent: true,
              ShowMessage: res.e,
            })
          }
        }
      });
    },


    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {

      if (options) {
        if(!common.isNullOrEmpty(options.msg)){
          this.setData({
            ShowContent: true,
            ShowMessage: decodeURIComponent(options.msg),
          })
          return;
        }
        if(!common.isNullOrEmpty(options.Type)){
          this.setData({
            Type:options.Type,
          })
        }

        if(!common.isNullOrEmpty(options.QRData)){
          this.setData({
            QRData:options.QRData,
          })
          //获取拉新活动信息
          this.getQROpenCardConfig();
        }
        if(!common.isNullOrEmpty(options.pageUrl)){
          this.setData({
            PageUrl:options.pageUrl,
          })
        }
      }
    },
    

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {

    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {

    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {

    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {

    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {

    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {

    },

    /**
     * 用户点击右上角分享
     */
    // onShareAppMessage: function () {

    // },
  })
)
