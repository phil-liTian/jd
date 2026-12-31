const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

const app = getApp();

Page(master.build({


  /**
   * 页面的初始数据
   */
  data: {
    svitems:[],
    windowHeight: '',
    topImg:'',
  },

 getdata:function(){
   let self = this;
   common.invokeAPI(api.ApiRootUrl_Content + "ServiceModule/getlist", { "mallid": getApp().globalData.mallId}, {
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
    let self = this;
    this.setData({
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      topImg: 'https://i1.mallcoo.cn/sp_mall/74o5n8cb-c0c8-48d7-879d-7a5e6f2a5adc.png',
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
    this.getdata();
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


}))