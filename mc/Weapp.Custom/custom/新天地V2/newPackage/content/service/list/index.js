const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const app = getApp();

Page(master.build({


  /**
   * 页面的初始数据
   */
  data: {
    svitems:[],
    windowHeight: ''
  },

 getdata:function(){
   let self = this;
   common.invokeAPI(self.domain + "api/content/ServiceModule/getlist", { "mallid": getApp().globalData.mallId}, {
     successCallback: function (res) {
       if (res != null && res.d != null) {
          var list = res.d.List;
         for (let i = 0; i < list.length; i++) {
           var arrdata = list[i];
           var img = common.formatImgUrl(arrdata.TitleImage, 106, 106, 1, 100, 'png');
           arrdata.img = img;
           arrdata.url = self.domain +'a/content/'+ getApp().globalData.mallId + "/service/detail?id=" + arrdata.ID + "&t=" + encodeURIComponent(arrdata.Title)
           list[i]= arrdata;
          }
          self.setData({
            svitems:list
          })
       }

     }, errorCallback: function (res) {
       if (res.Code == 320) { common.goAuthPage(this.pageUrl); return false; }
       common.showToast(res.e);
     },
     
   })

 },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    //获取页面高度用于scroll分页加载
    this.setData({
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },
   /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    return {
      title: "商场服务",
      path: common.getShareUrl(this.domain + 'a/content/' + getApp().globalData.mallId + '/Service/list'),
    }
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getdata();
  },

  stopPageScroll(){
    return;
  }

}))