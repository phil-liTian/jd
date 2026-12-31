const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const { getMemberRaidersCard } = require('../../../extra/apis/user/index')
const { getAppConfig } = require('../../../extra/apis/config')
Page(
  master.build({
    data: {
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
      hasGetLoginStatus: false,
      currentCardLevel: null, // mc-member-level 当前选中的卡级，会同步给 mc-upgrade-gift 与 loadBodyBg
    },
    autologinCallback () {
      this.setData({
        hasGetLoginStatus: true,
      })
      this.loadBodyBg()
    },
    async loadBodyBg (overrideCardLevel) {
      try {
        const config = await getAppConfig('THUserCenterConfig')
        const cardLevels = config?.cardLevels || []
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[bodyBg] config:', config)

        // 非登录态不调用接口，直接取配置第一条作为背景
        const isLogin = common.isLogin()
        let cardLevel = null
        if (isLogin) {
          const cardRes = await getMemberRaidersCard()
          console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[bodyBg] cardRes:', cardRes)
          if (cardRes.m !== 1) {
            console.log('%c ===>', 'font-size:20px;color:#f00;', '[bodyBg] getMemberRaidersCard 失败 m:', cardRes.m)
            return
          }
          const allLevels = cardRes.d?.MemberCardConfigList || []
          const currentItem = allLevels.find(item => item.ID === cardRes.d?.MenberCardConfigID)
          cardLevel = overrideCardLevel != null ? overrideCardLevel : currentItem?.CardLevel
        } else {
          const firstLevel = cardLevels[0]
          cardLevel = overrideCardLevel != null ? overrideCardLevel : firstLevel?.cardLevel
        }

        console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[bodyBg] cardLevel:', cardLevel)
        if (cardLevel == null) {
          console.log('%c ===>', 'font-size:20px;color:#f00;', '[bodyBg] cardLevel 为空，跳过')
          return
        }

        console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[bodyBg] cardLevels 配置:', cardLevels)
        const levelCfg = cardLevels.find(c => parseInt(c.cardLevel) === parseInt(cardLevel))
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', '[bodyBg] 匹配到 levelCfg:', levelCfg)
        if (!levelCfg) {
          console.log('%c ===>', 'font-size:20px;color:#f00;', '[bodyBg] 未找到匹配卡级，cardLevel:', cardLevel)
          return
        }

        let mainStyle = ''
        levelCfg.bgImage = levelCfg.bgImage.split('|')[0]
        if (levelCfg.bgImage) {
          mainStyle = `background-image: url(${common.formatImgUrl(levelCfg.bgImage)}); background-size: cover; background-repeat: no-repeat;`
        } else if (levelCfg.bgColor) {
          mainStyle = `background-color: ${levelCfg.bgColor};`
        }
        if (mainStyle) {
          this.setData({ mainStyle2: mainStyle })
        }
      } catch (e) {
        console.log('%c ===>', 'font-size:20px;color:#f00;', '[bodyBg] 异常:', e)
      }
    },
    onMemberLevelChange (e) {
      const detail = e?.detail || {}
      const cardLevel = detail.cardLevel
      if (cardLevel == null) return
      this.setData({ currentCardLevel: cardLevel })
      this.loadBodyBg(cardLevel)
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
            this.getMemberGradeSetting()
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

    onHide: function () {},
    onLoad: function (options) {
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
    onReachBottom () {
      this.reachBottom()
    },
  })
)
