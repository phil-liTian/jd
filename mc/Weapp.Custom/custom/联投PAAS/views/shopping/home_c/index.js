const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
import { getUserAndMallCard2 } from '../../../extra/apis/common.js'

Page(
  master.build({
    data: {
      isFirstIn: true, //是否首次进入
      pageJson: [],
      ua_page: 'shopping',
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
      countdown: '刷新', //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      ref: true, //是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      //测试绑定手机号码
      isShowPhone: false,
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      popShow: false, //弹窗广告的切换
      longImgPageIndex: 1, //长图的pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData: {},
      isShowDistributionInfo: false,
      searchHeight: 0,
      isfixedsearch: false,
      scrollbarLeft: 0,
      IsGrayTheme: '',
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },
        {
          msgkey: 204,
          template: null,
        },
        {
          msgkey: 503,
          template: null,
        },
      ],
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'shopping',
      SearchDefault: '搜索好物、旺铺', //搜索默认文案
      isLogin: common.isLogin(),
      IsEmployee: false,
    },
    //搜索
    bindlinkto() {
      var url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/search'
      common.goRoutePage(url)
    },

    onReady: function() {},
    onShow: function() {
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard2();
      }
      this.loadfuc()
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        isFirstIn: true,
      })
    },

  
    onHide: function() {},
    onLoad: function(options) {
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
        //MallID: getApp().globalData.mallId,
        // PageID: id
        PageType: 5,
        Platform: 0,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData()
      this.getSeachConfig() //获取搜索placeholder 默认文案
    },
    getSeachConfig() {
      const that = this
      var url = api.ApiRootUrl_Shopping + 'Config/GetMallConfigByMallID?_mid=' + getApp().globalData.mallId
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (!common.isNullOrEmpty(res?.d?.SearchDefault)) {
              that.setData({
                SearchDefault: res.d.SearchDefault,
              })
            }
          },
        }
      )
    },
    onShareAppMessage: function() {
      return {
        path: common.getShareUrl(`${this.domain}a/shopping/${getApp().globalData.mallId}`),
      }
    },
    onReachBottom() {
      this.reachBottom()
    },
    getSearchHeight() {
      let that = this
      const query = wx.createSelectorQuery()
      query
        .select('#searchbox')
        .boundingClientRect(function(res) {
          that.setData({
            searchHeight: res.top,
          })
        })
        .exec()
    },
    //监听页面滚动
    onPageScroll(e) {
      var topheight = 'top:' + getApp().globalData.statusBarHeight + 'px'
      var barheight = this.data.searchHeight - getApp().globalData.statusBarHeight
      if (e.scrollTop >= 44 && !this.data.isfixedsearch) {
        this.setData({
          isfixedsearch: true,
          topheight: topheight,
        })
      } else if (e.scrollTop < 44 && this.data.isfixedsearch) {
        this.setData({
          isfixedsearch: false,
          topheight: '',
        })
      }
    },
    loadfuc() {
      this.getSearchHeight()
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
