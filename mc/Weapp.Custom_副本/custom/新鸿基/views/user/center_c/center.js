const common = require('../../../utils/common.js')
const initPageData = require('../../../extra/initPageData.js')
const master = require('../../../utils/app/master.js')
Page(
  master.build({
    
    data: {
      dzmalllist: {
        curidx: 0,
        arr: {},
      },
      isFirstIn: true, // 是否首次进入
      pageJson: [],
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

      conditionData:{
        isshowuppop:false,  // 默认不显示弹框
      },
      swiper: {             // tab功能清单
        autoplay: false,
        interval: 5000,
        duration: 1000,
        current: 0,
        itemnum:4,
      },
      dzgiftdata:{
        curidx:0,
        Tabs:{},
        isshowmore:false, // 默认不显示查看更多弹框
      },  // 积分换礼
    },

    onReady: function () { 
     
    },
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      console.log('getApp().globalData.statusBarHeight:', getApp().globalData.statusBarHeight)
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse == 101) {
            this.getNoticeFavoriteAndCheckinCount()
          } else if (item && item.PageAsse == 102) {
            this.getUserGiftPackage()
            this.getUserGiftPackageForMemerInfo()
          } else if (item && item.PageAsse == 103) {
            this.getMemberPlus()
          } else if (item && item.PageAsse == 108) {
            this.getDistribtutionSummary()
          }
        })
      }
    },
     /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
    },


    onHide: function () {
      let self=this
      let conditionData=self.data.conditionData
      let dzgiftdata =self.data.dzgiftdata
      // 关闭弹框
      conditionData.isshowuppop=false
      dzgiftdata.isshowmore=false
      self.setData({
        conditionData:conditionData,
        dzgiftdata:dzgiftdata,
      })
    },
    onLoad: function (options) {

      let id = options.id
      
      initPageData.setPage(this)
      this.getgifttab()  // 页面加载时就获取积分换礼tab数据以获取列表
      this.getmallconfigValue() // 获取商场配置logo
      this.pageUrl = getApp().globalData.homePageUrl
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      this.directMallGet()
      let loadPageData = {
       // MallID: getApp().globalData.mallId,
        PageType: 2,
        Platform:11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData()
      this.Getmallconfig()

    },
    onReachBottom () {
      this.reachBottom()
    },
  })
)
