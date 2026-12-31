const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js');
Page(
  master.build({

    data: {
      cardDetail:{},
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
      navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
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
      isLogin: false,
    },
    watch:{
      pageJson:{
        handler(v){
          console.log(v)
        }
      }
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
      initPageData.setPage(this);
      if (common.isLogin()) {
        this.getUserAndMallCard();
        this.renderLoginTemps(this.data.renderData)
      }else{
        this.setData({
          isLogin: false,
        })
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
      this.getBonus()
      this.loadPageData()
        setTimeout(()=>{
        console.log(this.data.pageJson,'ooooooooooooooo')
      },1000)
    },
    onReachBottom() {
      this.reachBottom();
    },
    //我的权益
    goMy(){
      wx.reLaunch({
        url: '/pages/index/index?url=https%3A%2F%2Fm.mallcoo.cn%2Fa%2Fview%2F12927%2Fpage%2Findex%3Fid%3D31418',
      })
    },
    //获取 剩余多少积分升级
    getBonus(){
       common.invokeAPI(api.ApiRootUrl_User + 'User/GetMallCardUpCondition',{ MallID: getApp().globalData.mallId },{
        successCallback:res=>{
          const data = res?.d ||{}
          console.log(data,'aaaaaa')
          if(Array.isArray(data.GradeConditionList) && data.GradeConditionList.length>0){
            this.setData({
              cardDetail:{
                remainingBonus:data.GradeConditionList[0].ConditionNumberValue,
                NextMemberCardName:data.NextMemberCardName || ''
              }
            })
          }
        }
       })
    }
  })
)
