const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
Page(
  master.build({
    
    data: {
      ua_page:'shopping',
      isFirstIn: true, //是否首次进入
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
      loadPageData: {},
      isShowDistributionInfo: false,
      searchHeight: 0,
      isfixedsearch: false,
      scrollbarLeft: 0
    },
    //搜索
    bindlinkto() {
      var url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/search';
      common.goRoutePage(url);
    },

    onReady: function () { 
      
    },
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      console.log('getApp().globalData.statusBarHeight:', getApp().globalData.statusBarHeight)
      this.setData({
        scene: obj.scene,
      })
      this.loadfuc()
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this);
      if (common.isLogin()) {
        this.getUserAndMallCard();
        this.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount();
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount();
          } else if (item && item.PageAsse == 101) {
            this.getNoticeFavoriteAndCheckinCount();
          } else if (item && item.PageAsse == 102) {
            this.getUserGiftPackage();
            this.getUserGiftPackageForMemerInfo();
          } else if (item && item.PageAsse == 103) {
            this.getMemberPlus();
          }else if (item && item.PageAsse == 108) {
            this.getDistribtutionSummary();
          }
        })
      }
    },
     /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        isFirstIn: true
      })
    },

    onShow : function () {
      initPageData.setPage(this);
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
      this.directMallGet()
      let loadPageData = {
        //MallID: getApp().globalData.mallId,
        // PageID: id 
        PageType: 5,
        Platform: 0
      }
      this.setData({
        loadPageData: loadPageData
      })
      this.loadPageData()
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/view/${getApp().globalData.mallId}/page/index?id=${this.data.loadPageData.PageID}`),
      }
    },
    onReachBottom() {
      this.reachBottom();
    },
    getSearchHeight() {
      let that = this;
      const query = wx.createSelectorQuery();
      query.select('#searchbox').boundingClientRect(function (res) {
        that.setData({
          searchHeight: res.top
        })
      }).exec();
    },
    //监听页面滚动
    onPageScroll(e) {
      var topheight = "top:" + getApp().globalData.statusBarHeight + "px";
      var barheight = this.data.searchHeight - getApp().globalData.statusBarHeight;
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
    }
  })
)
