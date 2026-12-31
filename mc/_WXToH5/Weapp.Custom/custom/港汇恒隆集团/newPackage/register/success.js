const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight:  getApp().globalData.statusBarHeight + 44,
      ShowStatus:0,//1:成功 2:处理中 3:开卡异常
      SyncMsg: '',//开卡异常状态值
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {

      if (options) {
        if(options.redirectUrl){
          var redirectUrl = decodeURIComponent(options.redirectUrl)
          if (!common.isNullOrEmpty(redirectUrl)) {
            this.setData({
              redirectUrl: redirectUrl
            })
          }
        }

        if(common.isNullOrEmpty(options.msg)){
          this.GetMemberProfile()
        }else{
          var errMsg = decodeURIComponent(options.msg)

          if(options.code == 407){
            //开卡接口 报错 ,开卡中
            this.setData({
              ShowStatus: 2,
              SyncMsg: errMsg,
            })
          }else{
            //开卡接口 报错
            this.setData({
              ShowStatus: 3,
              SyncMsg: errMsg,
            })
          }
        }

      }else{
        this.GetMemberProfile()
      }

    },
    //获取会员开卡状态
    GetMemberProfile() {
      //获取手机号码
      let self = this
      let data = {
        MallID: getApp().globalData.mallId,
        ISRealBonus: true,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/common/GetMallCard', data, {
        successCallback(res) {
          if (res.d) {
            //开卡成功 显示成功样式
            self.setData({
              ShowStatus: 1,
            })
          }
        },
        errorCallback: function (err) {
          if(err.m == 403 && err.d){

            if (err.d.SyncState == 1 || err.d.SyncState == 3) {
              if (err.d.SyncState == 1) {
                //开卡处理中 正在开卡中,请稍候...
                self.setData({
                  ShowStatus: 2,
                })
              }else{
                self.setData({
                  ShowStatus: 3,
                })
              }
              //处理报错信息，取值message后面的值
              if(!common.isNullOrEmpty(err.d.SyncMsg)){
                var codeMessage = err.d.SyncMsg.split(',')
                if (codeMessage.length >= 2) {
                  var syncMsgCode = -1
                  var syncMsg = ''

                  var codeText = codeMessage[0]
                  if(!common.isNullOrEmpty(codeText)){
                    var codeList = codeText.split('code:')
                    if (codeList.length >= 2) {
                      syncMsgCode = codeList[1]
                    }
                  }
                  var messageText = codeMessage[1]
                  if(!common.isNullOrEmpty(codeMessage)){
                    var messageList = messageText.split('message:')
                    if (messageList.length >= 2) {
                      syncMsg = messageList[1]
                    }
                  }

                  if (syncMsgCode == 0) {
                    //开卡中有明确报错，当作错误处理；
                    self.setData({
                      ShowStatus: 3,
                      SyncMsg: syncMsg,
                    })
                  }

                }else{
                  self.setData({
                    ShowStatus: 3,
                    SyncMsg: "未开通线上会员卡或已冻结",
                  })
                }
              }
              
            }else{
              self.setData({
                ShowStatus: 3,
                SyncMsg: "未开通线上会员卡或已冻结",
              })
            }

          }
        },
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

    /**
     * 用户点击右上角分享
     */
    // onShareAppMessage: function () {

    // },
    OK: function () {
      if(this.data.ShowStatus == 1){
        if(common.isNullOrEmpty(this.data.redirectUrl)){
          common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
        }else{
          common.goRoutePage(this.data.redirectUrl, "reLaunch");
        }
      }else{
        common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
      }
    }
  })
)
