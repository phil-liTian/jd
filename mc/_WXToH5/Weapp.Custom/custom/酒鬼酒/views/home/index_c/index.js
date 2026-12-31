const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
import { getFocusPhotos } from '../../../extra/apis/common'
import { dealWidthImage } from '../../../extra/extraUtils/extraUtils'

Page(
  master.build({
    data: {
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
      from: '',
      cpGiftData: {
        isShow: false,
        showCancle: false,
        content: '',
      },
    },
    cpGiftCancelCallBack() {
      this.setData({
        ['cpGiftData.isShow']: false,
      })
    },
    onReady: function() {},
    onShow: function() {
      wx.stopPullDownRefresh()
      var obj = wx.getLaunchOptionsSync()
      console.log('getApp().globalData.statusBarHeight:', getApp().globalData.statusBarHeight)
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
        console.log(mallid)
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
        console.log(this.data.pageJson)
      }
      wx.onAppShow(result => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        isFirstIn: true,
      })
      clearInterval(this.data.setListInterval)
    },
    onHide: function() {
      clearInterval(this.data.setListInterval)
    },
    onLoad: function(options) {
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
        from: options.from,
      })
      if (options?.ubindcode) {
        this.getbind(options?.ubindcode)
      }
      this.loadPageData()
      if (options?.cpQRGift === 'cpgift' || options?.cpQRGift === 'wchatgift') {
        // 扫码企业微信领券发放奖励
        if (common.isLogin()) {
          this.getQRGfit(options?.cpQRGift)
        } else {
          common.goRoutePage(`${this.domain}a/user/${getApp().globalData.mallId}/Login?redirectUrl=${options?.pageUrl}`)
        }
      }
    },
    getQRGfit(type) {
      let url = type === 'cpgift' ? 'WeChatAct/PushAward' : 'WeChatAct/PushAwardForJD'
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}${url}?_mid=${getApp().globalData.mallId}`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: res => {
            this.setData({
              ['cpGiftData.isShow']: true,
              ['cpGiftData.content']: res?.e,
            })
          },
          errorCallback: err => {
            this.setData({
              ['cpGiftData.isShow']: true,
              ['cpGiftData.content']: err?.e,
            })
          },
        },
      )
    },
    getbind(code) {
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}CustomDistribution/CustomerBindByUserCode`,
        { MallID: getApp().globalData.mallId, DistributCode: code },
        {
          successCallback: res => {},
        },
      )
    },
    onShareAppMessage() {
      const promise = new Promise(resolve => {
        getFocusPhotos({
          Code: 'JGJHomeShareImage',
        }).then(res => {
          if (!res.d) {
            resolve({})
            return
          }
          const item = res.d[0] || {}
          console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', dealWidthImage(res.Photo))
          resolve({
            path: common.getShareUrl(item.Url),
            imageUrl: dealWidthImage(item.Photo),
          })
        })
      })
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
        promise,
      }
    },
    // onReachBottom() {
    //   this.reachBottom()
    // },
  }),
)
