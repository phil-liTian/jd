const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
Page(
  master.build({
    
    data: {
      isFirstIn: true, //是否首次进入
      ua_page:'home',
      pageJson: [],
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, //会员消息相关
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', //会员卡条形码
        qrCodeUrl: '', //会员卡二维码
        cardNo: '', //卡号
        cardTitle: '', //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, //跳转地址集合
      giftHide: false, //礼包是否关闭
      giftMemerberHide: false, //完善个人资料是否关闭
      countdown: "刷新", //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      ref: true, //是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: "",
      //测试绑定手机号码
      isShowPhone: false,
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      popShow: false, //弹窗广告的切换
      longImgPageIndex: 1, //长图的pageIndex
      isAddminiShow: false,
      pageTitle: "",
      loadPageData:{},
      setListInterval:'',
      qrCodeShowLoading: false,
      isShowDistributionInfo:false,
      IsGrayTheme: '',
      //微信模板消息数据配置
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
        },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'home',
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
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this);
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl();

      if (common.isLogin()) {
        this.getUserAndMallCard();
        this.renderLoginTemps(this.data.renderData)
      }
      wx.onAppShow((result) => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
     /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        isFirstIn: true
      })
      clearInterval(this.data.setListInterval);
    },
    onHide: function () {
      clearInterval(this.data.setListInterval);
    },
    onLoad: function (options) {
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this);
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl();
      let loadPageData = {
        PageType: 1,
        Platform:11,
        AppId: getApp().globalData.appId
      }
      this.setData({
        loadPageData: loadPageData
      })
      let _this=this
      this.loadPageData(function(){
          _this.initCustomData()
      })
    },
    initCustomData:function(){
      let _this=this
      var customChangeMall=_this.data.pageJson.find(item=>item&&item.Name == '崇邦集团-小程序-切换商场(新)')
      if(!customChangeMall){
        customChangeMall=_this.data.pageJson.find(item=>item&&item.Name == '崇邦集团-小程序-切换商场')
      }
      var mall=_this.data.pageJson.find(item=>item&&item.PageAsse == 5)
      console.log(mall)
      if(mall&&customChangeMall){
        if(!mall.HasSideBar){
          mall.HasSideBar=true
          mall.SideBar=3
        }
        if(mall.SideBar==3||mall.SideBar==4){
          mall.SideBar=3
          mall.leftMenuState="left_menu"
          mall.navComStyle = `top:${getApp().globalData.statusBarHeight + 44}px;padding-top: 48rpx;`
          var jsData=customChangeMall.Js.replace("<js>","").replace("</js>","")
          mall.SideBarContent=JSON.parse(jsData)
        }
        mall.Is_Custom=true
        mall.CurrentAppId=getApp().globalData.appId
        var obj = `pageJson[0]`;
        _this.setData({
          [obj]: mall,
        })
      }
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(this.domain + 'a/home/' + getApp().globalData.mallId),
      }
    },
    onReachBottom() {
      this.reachBottom();
    },
     //切换商场
     changeCHBMall(e) {
      var appid = e.currentTarget.dataset.appid
      var path = e.currentTarget.dataset.path
      var mallId=e.currentTarget.dataset.mallid
      if (appid && appid !== getApp().globalData.appId) {
        wx.navigateToMiniProgram({
          appId: appid,
          path: path,
        })
      }else if(mallId&&mallId!=getApp().globalData.mallId){
        var homeUrl = getApp().globalData.domain + 'a/home/' + mallId
        getApp().setMallId(mallId)
        common.switchMall()
        common.setCookie('selectMallId', mallId)
        common.goRoutePage(homeUrl, 'reLaunch') //跳转回首页
      }
    },
    onPullDownRefresh: function (check) {
      let _this=this
      //需要对下拉高度进行判断
      this.loadPageData(function () {
        wx.stopPullDownRefresh({
          complete: function (res) {
            // 下拉刷新Ad
            if (check) {
              that.selectComponent('#mcPopAd').setSetting()
              that.selectComponent('#mcPopAd').maskADClose()
            }
            try {
              that.selectComponent('#mcPopAd').check(check)
              //切换商场弹窗广告的处理
              that.selectComponent('#mcFloatAd').check(check)
            } catch (error) {
              //
            }
          },
        })
        _this.initCustomData()
      })
    },
  })
)
