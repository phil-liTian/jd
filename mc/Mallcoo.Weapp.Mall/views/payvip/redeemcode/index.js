const common = require('../../../utils/common.js');
const master = require("../../../utils/app/master.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    isShow: true,
		//当前是否正在处理数据
	 processing : false,
	 pageTitle:'',
	 inputtext:'',
	 toastContent:'',
	 isshow:false,
  },
	//获取数据
	getdata: function () {
		var self = this;
		var postData = {
			MallID: getApp().globalData.mallId,
		}
		common.invokeAPI(self.domain + "a/vip/API/MemberPlus/Get", postData, {
			successCallback: function (res) {
				if (res != null || res.d != null) {
					self.setData({
						pageTitle: res.d.Title
					})
				}
			}
		})
  },
  inputValue(e){
    this.setData({
      inputtext:e.detail.value
    })
  },
	//提交
	submit:function(){
		var self = this;
		if (self.data.processing) {
			return false;
		}

		if (common.isNullOrEmpty(self.data.inputtext)) {
			common.showToast("请输入兑换码");
			return false;
		}
		self.setData({
			processing : true
		})
		var postData = {
			MallID: getApp().globalData.mallId,
			RedeemCode:self.data.inputtext
		}
		common.invokeAPI(self.domain + "a/vip/API/order/CheckRedeemCode", postData, {
			successCallback: function (res) {
				self.setData({
					processing: false
				})
				var confirmUrl = self.domain  + "a/vip/" + getApp().globalData.mallId +  "/order/confirm?redeemCode=" + self.data.inputtext;
				common.goRoutePage(confirmUrl);
				
			}, 
			errorCallback: function (err) {
				self.setData({
					processing: false
				})
				if (!err) {
					self.setData({
						isshow:true,
						toastContent: "此兑换码不存在或已被兑换"
					})
					//common.showToast("此兑换码不存在或已被兑换");
				//	lib.mcDialogNoBold('此兑换码不存在或已被兑换', '', function () { });
				}else if (err.e != undefined && !common.isNullOrEmpty(err.e)) {
					self.setData({
						isshow: true,
						toastContent: err.e
					})
				}
				return false;
			}
		})

	},
	hideRefuseConModal:function(){
		this.setData({
			isshow: false,
		})
	},
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
		this.getdata();
	},

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {},

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {},
  
  /*清空输入内容*/
  resetval: function(e) {
    var val = e.detail.value
    if (val !== '') {
      this.setData({
        isShow: false,
				inputtext:val
      })
    }
  },
  resetcontent: function() {
		
    this.setData({
      value: '',
      isShow: true,
    })
  },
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
