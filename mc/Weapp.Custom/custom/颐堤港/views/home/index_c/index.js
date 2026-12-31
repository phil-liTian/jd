const common = require('../../../utils/common.js')
const initPageData = require('../../../extra/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const getOpenId = require('../../../utils/auth/getOpenId')
import custom from './custom'

Page(
  master.build({
    behaviors: [custom],
    data: {
      ua_page: 'home',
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
      setListInterval: '',
      qrCodeShowLoading: false,
      isShowDistributionInfo: false,
      skipTop: getApp().globalData.statusBarHeight + 44
    },

    onReady: function () { },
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
      wx.onAppShow(result => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
      clearInterval(this.data.setListInterval)
    },
    onHide: function () {
      clearInterval(this.data.setListInterval)
    },
    onLoad: function (options) {
      this.initPage()

      let id = options.id
      this.pageUrl = getApp().globalData.homePageUrl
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
        PageType: 1,
        Platform: 11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      let _this = this
      this.loadPageData(function () {
        const has = _this.data.pageJson.some(
          item => item && item.Name === '太古集团-小程序-AiAgent-开场动画'
        );
        if (!has) {
          const idx = _this.data.pageJson.findIndex(
            item => item && item.Name === '太古集团-小程序-AiAgent-悬浮球'
          );
          var obj = `pageJson[${idx}].showBall`
          _this.setData(
            {
              [obj]: false,
            }
          )
        }
      })
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },
    onReachBottom() {
      this.reachBottom()
    },
    AiAgentAnimationClose() {
      let _this = this
      _this.data.pageJson.map((item, index) => {
        if (item && item.Name == "太古集团-小程序-AiAgent-悬浮球") {
          var obj = `pageJson[${index}].showBall`
          _this.setData(
            {
              [obj]: false,
            }
          )
        }
      })
    },
    onPullDownRefresh: function (check) {
      let _this = this
      let that = this
      //需要对下拉高度进行判断
      _this.loadPageData(function () {
        const has = _this.data.pageJson.some(
          item => item && item.Name === '太古集团-小程序-AiAgent-开场动画'
        );
        if (!has) {
          const idx = _this.data.pageJson.findIndex(
            item => item && item.Name === '太古集团-小程序-AiAgent-悬浮球'
          );
          var obj = `pageJson[${idx}].showBall`
          _this.setData(
            {
              [obj]: false,
            }
          )
        }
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
      })
    },
  })
)
