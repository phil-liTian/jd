const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    id:'',
    pagedata:{},
    isShowPhoneModal:false,

  },

  getdata: function () {
    let self = this;
    common.invokeAPI(api.ApiRootUrl_Content + "ServiceModule/GetDetail", { "id": self.data.id }, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var data = res.d;
          if (common.isNullOrEmpty(data.DetailImage)){
            data.DetailImage = '';
          }else{
            data.DetailImage = common.formatImgUrl(data.DetailImage, 640, 300, 1);
          }
         
          if (data.RelatedServiceType == 2  ){
            if (!common.isNullOrEmpty(data.RelatedServiceContent)) {
              data.RelatedServiceContent = common.formatImgUrl(data.RelatedServiceContent, 640, 300, 1);
            }
            
          }
         
          if (!common.isNullOrEmpty(data.ServiceLineList)) {
            let telArr = [];
            for (var telItem of data.ServiceLineList) {
              if (!common.isNullOrEmpty(telItem.CallNum)) {
                telArr.push(telItem.CallNum);
              }
            }
            data.telPhoneNumberstr = telArr.join();
            data.telPhoneNumberstrCopy = telArr.join('，');
          } else {
            data.telPhoneNumberstr = '';
            data.telPhoneNumberstrCopy
          }
         
          self.setData({
            pagedata: data
          })
        }

      }, errorCallback: function (res) {
        if (res.Code == 320) { common.goAuthPage(this.pageUrl); return false; }
        common.showToast(res.e);
      },

    })

  },
  //跳转到地图页面
  goMap:function(e){
    var url = e.currentTarget.dataset.url;
    var floor = url.FloorID;
    var searchVal = url.Facility;
    var frontTitle = url.FrontTitle;
    var searchType = 3;
		if (isNaN(searchVal)) {
      searchType = 0;
    }
    url = this.domain +"a/map/" + getApp().globalData.mallId + "/Shop/p0#p=p1" + "&mode=shop&fid=" + floor + "&searchType=" + searchType + "&searchVal=" + searchVal+'&serviceArea='+frontTitle;
    // }
    common.goRoutePage(url);

  },
  // 打开电话弹窗
  openPhoneModal: function () {
    this.setData({
      isShowPhoneModal: true
    })
  },
  // 关闭电话弹窗
  closePhoneModal: function () {
    this.setData({
      isShowPhoneModal: false
    })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
     this.setData({
       id:options.id
     });
     this.getdata();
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

}))