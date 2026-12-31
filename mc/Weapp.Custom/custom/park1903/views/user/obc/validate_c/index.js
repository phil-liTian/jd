const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const siteCommon = require('../../../../utils/config/site.js')
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    mobile: '',
    mobileS: '',
    newPassword: '',
    isGraphicVcode: false,
    captchkey: '',
    captch: '',
    inputcaptch: '',
    phonecode: '',
    getcodeBtndisabled: false, //获取验证码按钮
    getcodeBtntext: '获取验证码', //获取验证码按钮文案
    disabledreset: 'disabled', //重置密码
    cangetnote: false, //获取验证码是否可点
    isCountDown: false, //开始倒计时
    timer: '', //定时器名字
    countNum: '60',
  },


  //输入新密码
  inputNewfuntion: function(e) {
    let self = this;
    var msg = e.detail.value;
    let disabledreset = this.data.disabledreset
    disabledreset = msg ? '' : 'disabled'
    self.setData({
      newPassword: msg,
      disabledreset: disabledreset,
    });
  },
  //获取输入的图形验证码内容
  inputcaptch: function(e) {
    let self = this;
    var msg = e.detail.value;
    let cangetnote = this.data.cangetnote
    cangetnote = msg ? true : false
    self.setData({
      inputcaptch: msg,
      cangetnote: cangetnote,
    });
  },
  //获取输入的验证码内容
  inputcode: function(e) {
    let self = this;
    var msg = e.detail.value;
    self.setData({
      phonecode: msg
    });
  },
  //重置密码  清空新密码
  clearnewresetpwd: function() {
    this.setData({
      newPassword: '',
      disabledreset: false,
    })
  },

  //是否需要图形验证码
  fillPasswordRest: function() {
    let self = this;
    var url = self.domain + "api/home/MallConfig/GetByMallID";
    var data = {
      MallID: getApp().globalData.mallId
    }
    common.invokeAPI(url, data, {
      successCallback: function(res) {
        var isGraphicVcode = res.d.IsRegVerifiCode;
        //显示图形验证码
        if (isGraphicVcode) {
          self.setData({
            isGraphicVcode: isGraphicVcode,

          })
          self.getGraphicVcode();
        }
      }
    });
  },
  //获取图形验证码
  getGraphicVcode: function() {
    let self = this;
    var url = self.domain + "api/user/GraphicVcode/Get";
    var data = {
      MallID: getApp().globalData.mallId,
      Width: 60,
      Height: 30,
      Scene: 2,
      Type: 2
    }
    common.invokeAPI(url, data, {
      successCallback: function(res) {
        if (res != null && res.d != null) {
          self.setData({
            captchkey: res.d.Keyword,
            captch: res.d.Image,
          });
        }
        // util.setLocalData('GraphicVcodeKeyword_' + $mid, res.d.Keyword);
        // $('#icode').attr('src', res.d.Image);
      }
    });

  },

  //获取手机验证码
  getCode: function() {
    let self = this;
    if (self.data.isGraphicVcode) {
      var graphicVCode = self.data.inputcaptch;
      if (common.isNullOrEmpty(graphicVCode)) {
        common.showToast("请输入验证字符");
        return false;
      }
    }
    var url = self.domain + "api/user/user/getcode";
    var keyword = self.data.captchkey;
    var postData = {
      Mobile: self.data.mobile,
      MallID: getApp().globalData.mallId,
      SMSType: 4,
      Scene: 2,
      GraphicType: 2,
      Keyword: keyword,
      GraphicVCode: graphicVCode
    };
    common.invokeAPI(url, postData, {
      successCallback: function(res) {
        self.setData({
          isCountDown: true,
        })
        self.countdown();
        common.showToast("验证码发送成功")
      },
      errorCallback: function(err) {
        if (err.code == 332) { //验证字符错误，请刷新后重新输入
          common.showToast("图形验证码错误或已过期，请刷新后重新输入");
          return false;
        }
        common.showToast(err.e);
        return false;
      }

    });
  },
  //倒计时
  countdown: function() {
    let that = this
    let countNum = this.data.countNum
    this.setData({
      timer: setInterval(function() {
        countNum--
        that.setData({
          countNum: countNum,
        })
        //倒计时过程
        if (countNum == 0) {
          clearInterval(that.data.timer)
          //关闭定时器之后
          that.setData({
            isCountDown: false,
            countNum: '60',
          })
        }
      }, 1000),
    })
  },

  //确认修改
  submitReset: function() {
    let self = this;
    if (self.data.isGraphicVcode) {
      //图形验证码
      var graphicVCode = self.data.inputcaptch;
      if (common.isNullOrEmpty(graphicVCode)) {
        common.showToast("请输入验证字符");
        return false;
      }
    }

    var code = self.data.phonecode;
    if (common.isNullOrEmpty(code)) {
      common.showToast("请输入正确的验证码");
      return false;
    }
    var pwd = self.data.newPassword;
    if (common.isNullOrEmpty(pwd)) {
      common.showToast("请输入您的密码");
      return false;
    }

    if (!common.isPwd(pwd)) {
      common.showToast("请输入 6-20 位数字与字母组合的密码。");
      return false;
    }
    var postData = {
      MallID: getApp().globalData.mallId,
      Pwd: pwd,
      Mobile: self.data.mobile,
      VCode: code,
      SMSType: 4,
      Keyword: self.data.captchkey,
      Scene: 2,
      GraphicType: 2,
      GraphicVCode: graphicVCode
    };
    common.invokeAPI(self.domain + "api/user/user/UpdateUserPwd", postData, {
      successCallback: function(res) {
        common.showToast('密码重置成功');
        common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + '/info', 'redirectTo')
      },
      errorCallback: function(res) {
        common.showToast(res.e);
      }

    });


  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    this.fillPasswordRest(); //调用接口是否显示图形验证码
    var mobile = !common.isNullOrEmpty(common.getCookie(siteCommon.Cookie_Mobile)) && common.getCookie(siteCommon.Cookie_Mobile) != 'null' ? common.getCookie(siteCommon.Cookie_Mobile) : '';
    this.setData({
      mobile: mobile
    });
    if (!common.isNullOrEmpty(mobile)) {
      this.mobileSecret();
    }

  },
  mobileSecret: function() {
    let self = this;
    if (!common.isNullOrEmpty(self.data.mobile)) {
      var showMobile = common.mobileDimmed(self.data.mobile);
      self.setData({
        mobileS: showMobile
      })
    }
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function() {

  }
}))