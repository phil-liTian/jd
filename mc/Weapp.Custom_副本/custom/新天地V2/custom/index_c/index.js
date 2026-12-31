const common = require('../../utils/common.js')
const initPageData = require('../../utils/page/initPageData.js')
const master = require('../../utils/app/master.js')
Page(
  master.build({
    
    data: {
      isFirstIn: true, // 是否首次进入
      pageJson: [],
      ua_page:'index',
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, // 会员消息相关
      syncErrCode: 0, // 开卡失败状态
      isNotFillFieldForReCreateMallCard: false, // 重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, // 跳转地址集合
      giftHide: false, // 礼包是否关闭
      giftMemerberHide: false, // 完善个人资料是否关闭
      countdown: '刷新', // 刷新倒计时
      intervalStarted: false, // 倒计时是否开始
      ref: true, // 是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      // 测试绑定手机号码
      isShowPhone: false,
      nearby: {}, // 距离最近的一个商场对象
      isShowModal: false, // 距离弹窗
      popShow: false, // 弹窗广告的切换
      longImgPageIndex: 1, // 长图的pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData: {},
      isShowDistributionInfo: false,
      IsGrayTheme: '',
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },{
          msgkey: 204,
          template: null,
        },{
          msgkey: 503,
          template: null,
        },{
          msgkey: 10006,
          template: null,
        },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      isMessageComfirm:false,
      msgtip:'',
    },

    onReady: function () { 
      
    },
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
    },
    closeConfirm () {
      this.setData({
        isMessageComfirm: false,
      })
    },
     /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
    },
    onHide: function () { },
    onLoad: function (options) {
      let id = options.id
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      let loadPageData = {
        // MallID: getApp().globalData.mallId,
        PageID: id, 
      }
      this.setData({
        loadPageData: loadPageData,
      })
     var _this=this
     this.loadPageData(function (){
      _this.data.pageJson.map((item, index) => {
        if (item && item.Name=='新天地-小程序-自定义页面-消息订阅') {
          _this.getMsgTip()
        }
      })
    })
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/view/${getApp().globalData.mallId}/page/index?id=${this.data.loadPageData.PageID}`),
      }
    },
    onReachBottom () {
      this.reachBottom()
    },
    messageComfirmCancel (){
         this.setData({
          isMessageComfirm:false,
         })
    },
    messageComfirmConfirm:async function (){
      await this.requestSubscribeMessageByMsgkey(10006)
    },
    getMsgTip: function () {
      var postData = {
        MallId: getApp().globalData.mallId,
        ConfigKey: 'XTD_CustomPage_MsgTip',
      }
      let _this = this
      common.invokeAPI(`${this.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: function (res) {
          let configValue = res.d.ConfigValue
          if (configValue) {
            _this.setData({
              msgtip:configValue,
             },function (){
              _this.setData({
                isMessageComfirm:true,
               })
             })
          }else{
            _this.setData({
              msgtip:'丰富权益，一键订阅',
             },function (){
              _this.setData({
                isMessageComfirm:true,
               })
             })
          }
        },
        errorCallback: function (res) {
           _this.setData({
            msgtip:'丰富权益，一键订阅',
           },function (){
            _this.setData({
              isMessageComfirm:true,
             })
           })
        },
      })
    },
  })
)
