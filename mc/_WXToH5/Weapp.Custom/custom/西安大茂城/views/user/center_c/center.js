const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const userApis = require('../../../extra/apis/user')
Page(
  master.build({
    data: {
      canUpGradeLevel2: false, // 是否等级二升级
      isFirstIn: true, //是否首次进入
      pageJson: [],
      ua_page: 'center',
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
      pageUrl: '',
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },
      ],
    },

    onReady: function() {},
    onShow: function() {
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })

      const isLogin = common.isLogin()
      /* 判断是否等级二可以升级 */
      if (isLogin) {
        this.getIsupGrade()
      }

      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this)
      if (isLogin) {
        this.getUserAndMallCard()
        // eslint-disable-next-line no-unused-vars
        this.data.pageJson.map((item, index) => {
          // eslint-disable-next-line eqeqeq
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount()
            // eslint-disable-next-line eqeqeq
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount()
            // eslint-disable-next-line eqeqeq
          } else if (item && item.PageAsse == 101) {
            this.getNoticeFavoriteAndCheckinCount()
            // eslint-disable-next-line eqeqeq
          } else if (item && item.PageAsse == 102) {
            this.getUserGiftPackage()
            this.getUserGiftPackageForMemerInfo()
            // eslint-disable-next-line eqeqeq
          } else if (item && item.PageAsse == 103) {
            this.getMemberPlus()
            // eslint-disable-next-line eqeqeq
          } else if (item && item.PageAsse == 108) {
            this.getDistribtutionSummary()
          }
        })
      }
    },
    getIsupGrade() {
      userApis
        .getIsUpGrade({
          mobile: common.getCookie('_mobile'),
        })
        .then(res => {
          this.setData({
            canUpGradeLevel2: res.d && res.m === 1,
          })
        })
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
      // eslint-disable-next-line no-unused-vars
      let id = options.id
      initPageData.setPage(this)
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
        Platform: 11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData()
    },
    onReachBottom() {
      this.reachBottom()
    },
  }),
)
