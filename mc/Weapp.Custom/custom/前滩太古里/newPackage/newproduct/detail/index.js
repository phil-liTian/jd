const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    detail:{},
    mallId:`${getApp().globalData.mallId}`,
    _id:0,
    isShowDetail:false
  },

  getDetail: function() {
    var postData = {
      MallId: getApp().globalData.mallId,
      // MallId: 10296,
      ID:this.data._id
    }
    common.invokeAPI(this.domain + "api/custom/TGL/GetNewProductDetail", postData, {
      successCallback: (res)=> {
        let result = res.d;
        if (result != null) {
        result.ProductPhoto =  common.formatImgUrl(result.ProductPhoto, 750, 240, 1, 100, '_raw');
        result.ProductThumbnail =  common.formatImgUrl(result.ProductThumbnail, 750, 240, 1, 100, '_raw');
         this.setData({
           detail:result
         })
        setTimeout(() => {
          this.setData({
            isShowDetail:true
          })
        }, 1000);
        }
      },
      errorCallback: (res)=> {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });
  },
  
  
  
  //导航栏点击事件
  
 

  /**
   * 生命周期函数--监听页面加载
   */

  onLoad: function(options) {
    let _id = options.id;
    this.setData({
      _id
    })
    this.getDetail();
  },

  

  //获取分享数据
  getShareData: function () {
    let self = this;
    var postData = {
      MallId: getApp().globalData.mallId,
    };
    common.invokeAPI(api.ApiRootUrl_Tuan  + 'Tuan/TuanHomeShare', postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var data = res.d;
          if (data.Picture) {
            data.Picture = common.formatImgUrl(data.Picture, 300, 240, 1, 100, '_raw');
          } else {
            data.Picture = "";
          }

          self.setData({
            shareData: data,
          });
        }
      },
      errorCallback: function () {

      },
    });

  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {
    
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function(options) {
    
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
  onShareAppMessage: function () {
   
  },
  onShareTimeline: function () {
    
  },

}))