const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const usermall = require('../../../extra/apis/user/index')
function getTemplate (json, templateName, number) {
  var count = 0
  for (var i = 0; i < json.length; i++) {
    if (json[i] && json[i].template === templateName) {
      if (count + 1 === number) {
        return json.splice(i, 1)
      }
      count = count + 1
    }
  }
  return {}
}
Page(
  master.build({
    data: {
      inviteModalShow: false,
      orderMenu: [],
      listMenu: [],
      pageJsonNew: [],
      userLogged: false, // 用户登录后设置成true
      isFirstIn: true, // 是否首次进入
      pageJson: [],
      ua_page: 'center',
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
      pageUrl: '',
      // 微信模板消息数据配置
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
      IsGrayTheme: '',
      userName: '', // 昵称
    },
    autologinCallback () {
      const isLogin = common.isLogin()
      if (this.data.needRenderLoginTemps && isLogin) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
      this.setData({
        isLogin,
        userLogged: common.isLogin(),
      })
      
    },

    onReady: function () {},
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
        this.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount()
            usermall.getUserAndMallCard().then(res => {
              if (res.d) {
                this.setData({
                  userName: res.d.NickName,
                })
              }
            })
          } else if (item && item.PageAsse == 101) {
            this.getNoticeFavoriteAndCheckinCount()
          } else if (item && item.PageAsse == 102) {
            this?.getMemberGradeSetting()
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
    watchPageJson () {
      let pageJson = this.data.pageJson
      const that = this
      Object.defineProperty(this.data, 'pageJson', {
        configurable: true,
        enumerable: true,
        set (value) {
          const json = [...value]
          const orderMenu = getTemplate(json, 'ucMenuCCode', 1)
          const listMenu = getTemplate(json, 'ucMenuCCode', 1)
          pageJson = value
          that.setData({
            orderMenu,
            listMenu,
            pageJsonNew: json,
          })
        },
        get () {
          return pageJson
        },
      })
    },
    onHide: function () {},
    onLoad: function (options) {
      // this.watchPageJson()
      let id = options.id
      initPageData.setPage(this)
      const autologinCallback = this.autologinCallback
      this.autologinCallback = function () {
        this.setData({
          userLogged: common.isLogin(),
        })
        autologinCallback()
      }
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
    onReachBottom () {
      this.reachBottom()
    },
    inviteModalClose () {
      this.setData({
        inviteModalShow: false,
      })
    },
    inviteHandler () {
      if (!common.isLogin()) {
        common.gotoLogin()
        return
      }

      this.setData({
        inviteModalShow: true,
      })
    },
    gotoPage (e) {
      const { url, name, routeType, routetype } = e.currentTarget.dataset
      if (name === '邀请好友' || url === 'https://m.mallcoo.cn#shareFirend') {
        this.inviteHandler()
        return
      }
      common.goRoutePage(url, routeType || routetype, false, this.needAuth)
    },
    getUserInfo (e) {
      this.setData({
        userInfo: e.detail,
      })
    },
  })
)
