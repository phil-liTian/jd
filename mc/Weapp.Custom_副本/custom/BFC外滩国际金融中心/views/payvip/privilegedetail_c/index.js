const common = require('../../../utils/common.js');
const master = require("../../../utils/app/master.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    indicatorDots: false,
    autoplay: false,
    interval: 5000,
    duration: 1000,
		privilegeList:[],
		privilegeID:'',
		swiperIndex:0,
		detaildata:{},
  },
	//获取数据
	getdata: function () {
		var self = this;
		var postData = {
			MallID: getApp().globalData.mallId,
		}
		common.invokeAPI(self.domain + "a/vip/API/MemberPlus/GetAll", postData, {
			successCallback: function (res) {
				if (res != null && res.d != null && res.d.PrivilegeList!=null) {
					var result = res.d;
					var privilegeID = (self.data.privilegeID == null || self.data.privilegeID <= 0) ? result.PrivilegeList[0].ID : self.data.privilegeID;
					//获取选中得权益下表
					var index = 0;
					for (var i = 0; i < result.PrivilegeList.length; i++) {
						if (result.PrivilegeList[i].ID == privilegeID) {
							index = i;
						}
						var data = result.PrivilegeList[i];
						data.Photo = common.formatImgUrl(data.Photo, 40, 40, 3, 80, '_raw');
					}
					self.setData({
						swiperIndex:index ,
						privilegeID:privilegeID,
						privilegeList: result.PrivilegeList
					})
					self.getPrivilegeDetail();
				}
			}
		})
	},
	//获取某权益信息
	getPrivilegeDetail:function(){
		var self = this;
		var postData = {
			MallID: getApp().globalData.mallId,
			PrivilegeID:self.data.privilegeID
		}
		common.invokeAPI(self.domain + "a/vip/API/MemberPlus/GetPrivilegeDetail", postData, {
			successCallback: function (res) {
				if (res != null && res.d != null ) {
					var result = res.d;
					result.SupportCardList = result.SupportCardList.split(',');
					var width ='';
					if (result.ProgressBarVisible && result.MemberPlusStatus == 2){
						width = Math.round(((result.ReceiveCount / result.ProgressBarCount * 10000) / 100.00) > 100 ? 100 : ((result.ReceiveCount / result.ProgressBarCount * 10000) / 100.00)) + '%';
					}
					result.width = width;
					result.Content = common.formatRichText(result.Content);
					var confirmurl = '';
					if (result.MemberPlusStatus == 1 || result.MemberPlusStatus == 3){
						confirmurl = self.domain + "a/vip/" + getApp().globalData.mallId + "/order/confirm";
					}
          if (common.isNullOrEmpty(result.SubName)){
            result.SubName = '';
          }
					result.confirmurl = confirmurl;
					self.setData({
						detaildata:result
					})
				}
			}
		})
	},
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
		this.setData({
			privilegeID: common.isNullOrEmpty(options.id) ? '' : options.id
		})
		this.getdata();
	},
  //swiper
  swiperChange(e) {
    const that = this;
		var index = e.detail.current;
    console.log(e.detail.current)
    that.setData({
      swiperIndex: e.detail.current,
			privilegeID: that.data.privilegeList[index].ID
    })
		that.getPrivilegeDetail();
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {
		
	},

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {},
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {},

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {},

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {},

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {},


}))
