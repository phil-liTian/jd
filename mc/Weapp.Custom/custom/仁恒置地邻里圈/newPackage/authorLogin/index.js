// views/integral/index/index.js
const master = require("../../utils/app/master.js");
const common = require("../../utils/common.js");
const app = getApp()
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    mobileVcode: null,
    disabledLogin: 'disabled',
    btnVcodeText: '获取验证码',
    btnVcodeDisabledCss: 'disabled',
    btnVcodeDisabled: false,
    t_countdown: null,
    articleID:'',
    recommendData:'',
    isshow:false,
    showresult:true,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
      this.getisowner() //进入页面判断是否是业主
      this.getPersonInfo()
  },

  //验证是否是业主
  getisowner:function(){
    let that = this
    let postData = {
      MallId: app.globalData.mallId
    }
    common.invokeAPI(app.globalData.domain + "api/custom/ZDGC/CheckOwner", postData, {
      successCallback: function (res) {
        if(res.d){
          that.getPersonInfo();
          that.setData({
            isshow:true,
            showresult:false,
            isower:true
          })
        }else{
          that.setData({
            isshow:true,
            showresult:true,
            isower:false
          })
        }
      },
      errorCallback: function (res) {
        that.setData({
          isshow:true,
          showresult:true,
          isower:false
        })
      }
    })
  },

  //获取填写的手机号码
  getMobile: function (e) {
    this.setData({
      mobile: e.detail.value
    })
    this.disabledLogin();
  },

  //获取填写的手机短信验证码
  getMobileVCode: function (e) {
    this.setData({
      mobileVcode: e.detail.value
    })
    this.disabledLogin();
  },
  disabledLogin: function () {
    var disabledLogin = 'disabled';
    if (!!this.data.mobile && !!this.data.mobileVcode) {
      disabledLogin = '';
    }
    this.setData({
      disabledLogin: disabledLogin
    })
  },

  //发送（获取）短信验证码
  getVcode: function (e) {
    var self = this;
    var mobile = self.data.mobile || mobile;
    if (!common.isMobile(mobile)) {
      common.showToast('请输入正确的手机号')
      return false;
    }
    self.setData({
      mobile: mobile
    })
    var postData = {
      MallID: app.globalData.mallId,
      Mobile: self.data.mobile,
    }
    common.invokeAPI(app.globalData.domain + "api/custom/ZDGC/GetCode", postData, {
      successCallback: function (res) {
        self.countdown();
        common.showToast('验证码发送成功')
      },
      errorCallback: function (res) {
        common.showToast(res.e)
      }
    })
  },

  countdown: function () {
    var self = this;
    self.setData({
      btnVcodeDisabled: 'disabled'
    });
    var n = 60;
    self.data.t_countdown = setInterval(function () {
      if (n == 0) {
        clearInterval(self.data.t_countdown);
        n = 60;
        self.setData({
          btnVcodeText: '获取验证码',
          btnVcodeDisabled: false
        })
        return false;
      }
      self.setData({
        btnVcodeText: n-- + '秒后重试'
      })
    }, 1000);
  },

  //绑定业主信息
  checkForm: function () {
    var self = this;
    var mobile = self.data.mobile;
    if (!mobile || !common.isMobile(mobile)) {
      self.setData({
        disabledLogin: false
      })
      common.showToast('请输入正确的手机号')
      return false;
    }
    self.setData({
      mobile: mobile
    })

    var mobileCode = self.data.mobileVcode;
    if (!mobileCode) {
      self.setData({
        disabledLogin: false
      })
      common.showToast('请输入正确的短信验证码')
      return false;
    }

    //绑定业主
    var postData = {
      MallID: app.globalData.mallId,
      Mobile: self.data.mobile,
      Code:self.data.mobileVcode,
    }
    common.invokeAPI(app.globalData.domain + "api/custom/ZDGC/BindOwner", postData, {
      successCallback: function (res) {
        debugger
        var memberdata=res.d;
        var UserName =memberdata.UserName;
        var CardTitle = memberdata.CardTitle;
        self.setData({
          showresult:false,
          isower:true,
          memberdata:memberdata,
        })
      },
      errorCallback: function (res) {
        self.setData({
          showresult:false,
          isower:false
        })
      }
    })
  },

  getconfigValue: function() {
    var that = this
    let postData = {
      MallID: app.globalData.mallId,
      ConfigKey: 'ZDGC_AuthOwner_Config',
    }
    common.invokeAPI(app.globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
      successCallback(res) {
        if (res.d) {
          var _value = JSON.parse(res.d.ConfigValue)
          if (_value != null) {
            that.data.articleID = _value.SuccessContentID;
            that.getRecommend();
          }
        }
      },
      errorCallback() {},
    })
  },

  //获取图文
  getRecommend: function () {
    var self = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      ID: self.data.articleID
    }
    common.invokeAPI(self.domain + "api/content/Article/GetDetail", postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          self.setData({
            recommendData: res.d.c
          })
        }
      }
    })
  },

  //获取个人信息
  getPersonInfo() {
    let that = this
    let postData = {
      MallId: app.globalData.mallId
    }
    common.invokeAPI(this.domain + 'api/user/user/GetUserAndMallCard',postData, {
        successCallback(res) {
          if(res.d) {
            var memberdata = res.d
            var mobile = res.d.Mobile
            that.setData({
              memberdata: memberdata
              // mobile:mobile
            })
          }
        },
        errorCallback(res) {

        }
      })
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
    this.getconfigValue();
    this.getRecommend();
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    clearInterval(this.data.t_countdown);
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    clearInterval(this.data.t_countdown);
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
  onShareAppMessage: function () {

  }
})
)