const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
		ruledata:{isshow:false},//签到规则
		ishowdefaule:false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
		this.getrulerlist();
	},
	getrulerlist:function(){
		let self = this;
		var postData = { MallID: getApp().globalData.mallId};
		common.invokeAPI(api.ApiRootUrl_User + "User/GetCheckinRuleList", postData, {
			successCallback: function (res) {
				if (res != null && res.d != null) {
					if (!common.isNullOrEmpty(res.d.CheckinRuleDescribe)) {
						self.setData({
							ruledata: { isshow: true, data: common.formatRichText(res.d.CheckinRuleDescribe)}
						})
					} else {
						self.setData({
							ishowdefaule: true,
						})
						if (res.d.CheckinRewardRuleList.length > 0) {
							for (var i in res.d.CheckinRewardRuleList){
								var str = res.d.CheckinRewardRuleList[i].Num;
								str = str.replace(/\s+/g, " ");
								str = str.replace("（", "");
								str = str.replace("）", "");
								res.d.CheckinRewardRuleList[i].Num = str;
							}
							
						//	var listHtml = self.getListHtml(res.d.CheckinRewardRuleList);
							self.setData({
								ruledata: { isshow: false, data:res.d.CheckinRewardRuleList}
							})
							
						}
					}
				}

			}, errorCallback: function (res) {
				common.showToast(res.e);
				self.setData({
					ishowdefaule: true,
				})
			}
		});
	},
	getListHtml : function (list) {
		var html = '<li><h3 class="tit font16">连续签到奖励规则</h3></li>';
		var oneRow = '';
		var rowFormat = '<li>连续签到<em class="fc_default">{title}</em>，{day}奖励<em class="fc_default">{content}{num}</em>。</li>';
		 for(var i  in list){
			 oneRow = rowFormat.replace('{title}', list[i].RewardTitle).replace('{day}', list[i].IsPerDay ? "每天" : "当天").replace('{content}', list[i].RewardContent).replace('{num}', list[i].Num);
			 html += oneRow;
		 }
	

		return html;
	},
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {},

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
