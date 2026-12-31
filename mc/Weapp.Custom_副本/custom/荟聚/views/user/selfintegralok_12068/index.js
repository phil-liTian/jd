const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    scanType:'',
		recommendData: {},
    orderNo: '',
    pagetype: '',
    infos: null,
    pageLoading: 0,
    jifen: '',
  },
  //继续积分
  backpoint: function () {
    wx.navigateBack({
      delta: 1
    })
  },
  continuepoint: function () {
    let self = this;
    var url = self.domain + 'a/user/' + getApp().globalData.mallId + "/selfIntegral";
    common.goRoutePage(url);
  },
  goPoint() {
    let self = this;
    common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + "/Point/List")
  },
	//获取商场推荐位
	getrecommend: function () {
		var self = this;
		common.invokeAPI(api.ApiRootUrl_Content + "Recommend/GetRecommend", { "MallID": getApp().globalData.mallId, ModuleID: 6, RefID: '', SubModuleID: 62 }, {
			successCallback: function (res) {
				if (res != null && res.d != null) {
					var imgUrl = common.formatImgUrl(res.d.Photo);
					res.d.Photo = imgUrl;
					if (!common.isNullOrEmpty(res.d.ResUrl)) {
						// var dataHref = res.d.ResUrl.replace("{PPRID}", res.d.ID);
						// res.d.ResUrl = dataHref;
					} else {
						res.d.ResUrl = '';
					}
					self.setData({
						recommendData: res.d
					})
				}
			}
		})

	},
  //查看申请记录
  seerecord:function(){
    let self = this;
    common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + "/ApplyRecord")
  },
  
  handleBonus() {
    const self = this
    common.invokeAPI(
      getApp().globalData.domain + 'api/photobonus/Ticket/ReviewSuccess',
      {
        mallId: getApp().globalData.mallId,
        orderNo: self.data.orderNo
      },
      {
        successCallback(res) {
          if(res?.d?.data) {
            const infos = res.d.data
            if(infos.avatar) {
              infos.avatar = common.formatImgUrl(infos.avatar, 70, 70, 3, 100, '_row')
            }
            self.setData({infos})
          }
        }, 
        errorCallback(res) {
          //
        },
      }
    )
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    const isMiniMall = [12068,12170,12481].includes(getApp().globalData.mallId)
    this.setData({
      jifen: isMiniMall ? '审核' : getApp().globalData.jifen,
    })
     this.setData({
       scanType: options.scanType,
       orderNo: options.orderNo,
       pagetype: options.pagetype,
     })
		this.getrecommend();
    if(options.orderNo) {
      this.handleBonus()
    }
    this.setData({
      pageLoading: 1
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