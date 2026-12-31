const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    title: "奖品兑换",
    isShowModal: true,
    kongge_phone: '',
    focusStatus: false,
    isable: false,
    iptStatus: true,
    pageInfo: {},
    isback: false,
    jifen: getApp().globalData.jifen
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      pageInfo: options
    })
    // console.log(options)
  },
  kongge_string: function (e) {
    var kongge_phone = e.replace(/\s*/g, "");
    var result = [];
    for (var i = 0; i < kongge_phone.length; i++) {
      if (i == 3 || i == 7) {
        result.push(" " + kongge_phone.charAt(i));
      }
      else {
        result.push(kongge_phone.charAt(i));
      }
    }
    kongge_phone = result.join("");
    this.setData({
      kongge_phone: kongge_phone
    })
  },
  iptChangeStatus() {
    this.setData({
      iptStatus: !this.data.iptStatus
    })
  },
  top_phone_input: function (e) {
    var phone = e.detail.value;
    if (phone.length >= 13) {
      wx.hideKeyboard()
    }
    this.kongge_string(phone);
  },
  phonekG(str) {
    return str.replace(/^(.{3})(.*)(.{4})$/, '$1 $2 $3');
  },
  clearValue() {
    this.setData({
      kongge_phone: ''
    })
  },
  isMobile(s){
      return /^1[0-9]{10}$/.test(s)
  },
  _click() {
    this.setData({
      tr: true
    })
  },
  submit() {
    if(this.data.loading) return;
    
    var str = this.data.kongge_phone.replace(/\s*/g,"")
    if(str.length != 11 || !this.isMobile(Number(str))) { return }

    var that = this
    wx.showLoading();
    that.data.loading = true;

    let data = {
      WinRecordID: that.data.pageInfo.WinRecordId,
      UserID: common.getCookie('_uid'),
      Phone: str,
      Address: '',
      AddressRemark: ''
    }
    common.invokeAPI(this.domain + 'api/fun/Lottery/V1/Record/User/Receive', data, {
      successCallback(res) {
        that.data.loading = false
        wx.hideLoading()
        if (res.m == 1) {
          wx.showToast({
            icon: 'success',
            title: '兑换成功'
          })
          
          if (that.options.from&&that.options.from==1) {
            let url= `${that.domain}a/fun/${getApp().globalData.mallId}/lottery/mylottery?tabIndex=2`;
            common.goRoutePage(url);
          } else {
            if(that.data.pageInfo && that.data.pageInfo.LotteryType == '0') {
              common.goRoutePage(`${that.domain}a/lipstickmachine/${getApp().globalData.mallId}/winninglist/index`)
            }else {
              common.goRoutePage(`${that.domain}a/lipstickmachine/${getApp().globalData.mallId}/winninglist/index?LotteryType=${that.data.pageInfo.LotteryType}`)
            }
            
          }
          that.setData({
            isback: true
          })
        }
      },
      errorCallback(res) {
        that.data.loading = false
        wx.hideLoading()
      }
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () { },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () { },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () { },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },


}))
