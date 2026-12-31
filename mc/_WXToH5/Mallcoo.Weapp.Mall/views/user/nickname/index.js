
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

const app = getApp();

Page(master.build({
  data: {
    nameStr:'',
    userId:'',
		disabled:'',

  },
  //修改用户昵称
	submitname:function(){
		let self = this;
    var nName = this.data.nameStr;
    if (common.isNullOrEmpty(nName)) {
      common.showToast("请输入昵称");
      return false;
    }
		var postData = { ID: self.data.userId, NickName: nName, MallID: getApp().globalData.mallId };
		common.invokeAPI(api.ApiRootUrl_User + "user/UpdateUser", postData, {
      successCallback: function (res) {
				common.showToast("昵称修改成功");
        wx.navigateBack({
					
        })
      }
    });
  },
  //输入用户名称
	bindinput:function(e){
    let self = this;
    let msg = e.detail.value;
    if(msg){
      self.setData({
        nameStr: msg,
        disabled: '',
      });
    }else{
      self.setData({
        nameStr: '',
        disabled: 'disabled',
      });
    }
  },
	//清除内容
	clearname: function () {
		this.setData({
			nameStr: '',
			disabled: 'disabled',
		})
	},
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      //userId:options.uid,
      nameStr:options.name,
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

