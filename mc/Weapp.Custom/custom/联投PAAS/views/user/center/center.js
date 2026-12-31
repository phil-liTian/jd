const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
import { getUserAndMallCard2 } from '../../../extra/apis/common.js'
Page(
  master.build({

    data: {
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
          msgkey: 10000,
          template: null,
        },
      ],
      IsGrayTheme: '',
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'user',
      IsEmployee: false
    },

    onReady: function () {
    },
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      this.autologinCallback();
      if (common.isLogin()) {
        this.getUserAndMallCard2();
      }
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this);
      if (common.isLogin()) {
        this.getUserAndMallCard();
        this.renderLoginTemps(this.data.renderData)
      }
    },
    autologinCallback() {
      this.setData({
        hasGetLoginStatus: common.isLogin(),
      })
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
      // 重写gotoPage
      const tempGotoPage = this.gotoPage;
      this.gotoPage = function (e) {
        const url = e.currentTarget.dataset.url;
        if(url.includes('#subscribeMsg')) {
          this.subscribeMsgClick();
        }else {
          tempGotoPage.call(this, e)
        }
      }
      //
      let id = options.id;
      initPageData.setPage(this);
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

    async subscribeMsgClick() {
      await this.requestSubscribeMessageByMsgkey(10000)
    },

    getUserAndMallCard2() {
      getUserAndMallCard2({ MallId: getApp().globalData.mallId })
      .then(res => {
          if (res != null && res.d != null) {
            //是否员工（1: 是 2:否 0: 未知）
            this.setData({
              IsEmployee: res.d.IsEmployee === 1
            })
          }
      }).catch(error => {
        console.error(error);
      })
    },

  })
)
