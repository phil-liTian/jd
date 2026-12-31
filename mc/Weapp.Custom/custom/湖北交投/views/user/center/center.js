const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
import getDataByTemplate from '../../../extra/extraUtils/getDataByTemplate2'
Page(
  master.build({

    data: {
      backgroundValue:'transparent',
      isFirstIn: true, //是否首次进入
      pageJson: [],
      ua_page:'center',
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
      loadPageData: {},
      pageUrl: '',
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
      IsGrayTheme: '',
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'user',
      safeAreaBottom:0,
      customConfig:{}
    },

    onReady: function () {
    },

    toOpencard() {
      common.goRoutePage(this.data.urlJson?.obcUrl)
    },

    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      this.computedBottom()
      this.setData({
        scene: obj.scene,
        isLogin: common.isLogin(),
      })
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this);
      if (common.isLogin()) {
        this.getUserAndMallCard();
        this.renderLoginTemps(this.data.renderData)
      }
    },
    /**
    * 生命周期函数--监听页面卸载
    */
    onUnload: function () {
      this.setData({
        isFirstIn: true
      })
    },


    onHide: function () { },
    onLoad: function (options) {
      let id = options.id;
      initPageData.setPage(this);
      this.getTemplate()
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      
      this.initUrl();
      let loadPageData = {
        // MallID: getApp().globalData.mallId,
        PageType: 2,
        Platform: 11,
        AppId: getApp().globalData.appId
      }
      this.setData({
        loadPageData: loadPageData
      })
      this.loadPageData()
      
    },
    onReachBottom() {
      this.reachBottom();
    },
    scrollEvent(e){
      
    },
    onPageScroll(e) {
      const { scrollTop } = e
      const rawVal = scrollTop>20?'#fff':'transparent'
      if(this.data.backgroundValue !== rawVal ){
          this.setData({
            backgroundValue:rawVal
          })
      }
    },
    computedBottom() {
      const systemInfo = wx.getSystemInfoSync()
      const safeArea = systemInfo.safeArea
      const screenHeight = systemInfo.screenHeight
      const bottomSafeArea = screenHeight - safeArea.bottom + 10
      this.setData({
        safeAreaBottom: bottomSafeArea,
      })
    },
    getTemplate(){
      getDataByTemplate('jtHomeConfig', ['bottomMenuFontColor']).then(res => {
        // this.setData({
        //   'customConfig.bottomMenuCCode': res.list[0],
        // })
      })
    }
  })
)
