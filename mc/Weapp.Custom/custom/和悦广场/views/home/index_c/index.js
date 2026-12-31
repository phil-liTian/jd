const common = require('../../../utils/common.js')
const initPageData = require('../../../extra/page/initPageData.js')
const master = require('../../../utils/app/master.js')
import { getHomeBanner, shareArticle } from '../../../extra/apis/sns'
import { dealWidthImage,throttle, getRect} from '../../../extra/extraUtils/extraUtils'
Page(
  master.build({
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      isFirstIn: true, // 是否首次进入
      ua_page: 'home',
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
      IsGrayTheme: '',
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
      showSubMenu: false, // 控制二级目录的和隐藏
      lastScrollTop: 0, // 记上次滚动的
    },

    onReady: function () {},
    getHomeBanner () {
      getHomeBanner().then(res => {
        if (res.d?.data) {
          const { Banners: list, BannerHeight } = res.d?.data
          this.setData({
            bannerData: {
              PhotoInfoList: list?.map(n => ({
                Photo: dealWidthImage(n.Picture),
                Name: n.Title,
                Url: n.Url,
                isVideo: false,
              })),
              FocusPhotoStyle: 4,
              DisplayWidth: 750,
              DisplayHeight: BannerHeight,
              PageAsse: 1,
              PageAsseID: 0,
              PlatForm: 11,
              PageType: 1,
              MarginTop: 0,
              MarginLeft: 0,
              MarginRight: 0,
              template: 'focusPhotosCCode',
              curMcwxSwiperIdx: 0,
              showDots: false,
              swiperHeight: `${BannerHeight}rpx`,
              auto: true,
              play: false,
              playTime: 0,
              top: 100 - BannerHeight,
              navigationBarHeight: this.data.navigationBarHeight,
              sHeight: '228rpx',
              swiperMargin: '40rpx',
            },
          })
        }
      })
    },

    articleOnshow () {
      /* 判断是否重新请求数据，如果是发布的就需要重新请求，其他的不用 */
      if (this.data.isFormPublish) {
        this.selectComponent('#contentCategory')?.getList(true)
        this.gotoTop()
      }
      this.data.isFormPublish = false
    },
    gotoTop () {
      Promise.all([getRect(this, '.custom-banner')]).then(([res]) => {
        const { height } = res
        const { isCategoryContainerSticky } = this.data
        wx.pageScrollTo({
          scrollTop: isCategoryContainerSticky ? height : 0,
          duration: 0,
        })
      })
    },
    onShow: function () {
      this.data.shareObjItem = {}
      this.getHomeBanner()
      // this.articleOnshow()
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      this.directMallGet()

      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount()
            typeof this.getNewTip === 'function' && this.getNewTip()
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
      wx.onAppShow(result => {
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
      let id = options.id
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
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
      this.loadPageData()
    },
    onShareAppMessage: function () {
      const { shareObjItem } = this.data

      if (shareObjItem?.Id) {
        shareArticle({ ArticleId: shareObjItem?.Id })
        this.selectComponent('#contentCategory')?.addShareCount(shareObjItem?.Id)
      }
      return {
        title: shareObjItem?.Title,
        imageUrl: shareObjItem?.Pictures?.[0] ? dealWidthImage(shareObjItem?.Pictures[0]) : '',
        path: shareObjItem.path ? common.getShareUrl(shareObjItem.path) : common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },
    setShare (item) {
      this.data.shareObjItem = item
    },
    onReachBottom () {
      this.reachBottom()
      this.selectComponent('#contentCategory')?.reachBottom()
    },
    updateList (data) {
      this.selectComponent('#contentCategory')?.updateList(data)
    },
    removeItem (id) {
      this.selectComponent('#contentCategory')?.removeItem(id)
    },
    pageTouchmove (e) {
      const clientY = e.touches[0].clientY
      this.touchDirection = clientY >= this.clientY ? 'reach': 'pull'
      this.clientY = clientY
    },
    pageTouchstart (e) {
      this.clientY = e.touches[0].clientY
    },
    pageTouchend () {
    },
    setShowSubMenu: throttle(function setShowSubMenu (scrollTop) {
      const { navigationBarHeight } = this.data
      if (this.touchDirection === 'reach' && scrollTop <= navigationBarHeight + 82) {
        this.setData({
          showSubMenu: true,
        })
      }
      if(this.touchDirection === 'pull' && scrollTop > navigationBarHeight + 82) {
        this.setData({
          showSubMenu: false,
        })
      }

    }, 50, 50),
    onPageScroll: throttle(
      function pageScrollHandler (e) {
        const { navigationBarHeight, categoryTop } = this.data
        const { scrollTop } = e
        this.setShowSubMenu(scrollTop)
        this.data.lastScrollTop = scrollTop

        const contentCategory = this.selectComponent('#contentCategory')
        if(!contentCategory) {
          return
        }
        wx.createSelectorQuery()
        .in(this.selectComponent('#contentCategory'))
        .select('.category-container')
        .boundingClientRect()
        .exec(rect => {
          const top = rect[0]?.top
            if (top <= navigationBarHeight && (categoryTop !== top || top === navigationBarHeight)) {
              this.selectComponent('#contentCategory')?.closeMoreCategory()
            }
            this.data.categoryTop = top
            this.setData({
              isCategoryContainerSticky: scrollTop >= navigationBarHeight + 82 ,
            })
          })
      },
      50,
      50
    ),
  })
)
