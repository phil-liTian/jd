const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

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

    self.Getserviceconfig(); //获取服务头图

    this.setData({
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
    })
  },

  //获取服务头图
  Getserviceconfig:function(){
    let self=this;
    let postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: "XHJ_Service_TopImage"
    }
    common.invokeAPI(getApp().globalData.domain+"api/custom/MallExtentionConfig/GetMallExtentionConfig", postData, {
        successCallback: function (res) {

          let result = res.d.ConfigValue;
          if (res.d){   
            self.setData({
              topImg:result
            })
          }
        },
        errorCallback: function (res) {
          //没有配置情况读默认图片
          self.setData({
            topImg:'https://i1.mallcoo.cn/sp_mall/66t8s980-fa18-42c6-8dac-b9b6e2b97a71.png'
          })
        }
    });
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