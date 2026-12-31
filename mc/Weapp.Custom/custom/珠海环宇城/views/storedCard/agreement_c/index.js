//const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js');


Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      agreementContent:'' //隐私协议
    },

    onLoad() {
      this.getbaseinfo()
    },

    //获取海报
    getbaseinfo() {
      let postData={ mallId: getApp().globalData.mallId };
      let self=this
      common.invokeAPI(api.ApiRootUrl_storedCard + "baseConfig/get", postData, {
        successCallback: function (res) {
          let result = res.d.data
          let agreementContent=this.data.agreementContent
          if (!common.isNullOrEmpty(result)){
            agreementContent=result.agreement
          }
          self.setData({
            agreementContent:agreementContent
          })
        }
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {

    },

    /**
    * 生命周期函数--监听页面初次渲染完成
    */
    onReady: function () { },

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
  })
)
