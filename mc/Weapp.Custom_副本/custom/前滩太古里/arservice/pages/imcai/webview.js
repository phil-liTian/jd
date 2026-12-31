Page({
  arpdata: null,
  data: {
    TARGET_URL: "",
  },
  onLoad: function(option) {
    this.arpdata = wx.getStorageSync('arpdata');
    wx.removeStorageSync('arpdata');
    this.setData({
      TARGET_URL: this.makeURL()
    });
  },
  makeURL: function() {
    var url = this.arpdata.url;
    var oid = this.arpdata.userid;
    const accountInfo = wx.getAccountInfoSync();
    var appid = accountInfo.miniProgram.appId;
    var uid = 0;//deprecated
    if (url.indexOf('?') == -1) {
      url = url + "?wca=" + uid + "&wcappid=" + appid + "&oid=" + oid;
    } else {
      url = url + "&wca=" + uid + "&wcappid=" + appid + "&oid=" + oid;
    }
    return url;
  },
})