const common = require('../../utils/common.js')
const initPageData = require('../../utils/page/initPageData.js')
const master = require('../../utils/app/master.js')
import { getUserAndMallCard2 as getUserAndMallCard } from '../../extra/apis/common'
Page(
  master.build({
    
    data: {
      isFirstIn: true, // 是否首次进入
      pageJson: [],
      ua_page:'index',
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
      isShowDistributionInfo: false,
      IsGrayTheme: '',
      // 微信模板消息数据配置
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
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: '',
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
        this.renderLoginTemps(this.data.renderData)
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
    onHide: function () { },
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
      let loadPageData = {
        // MallID: getApp().globalData.mallId,
        PageID: id, 
      }
      this.setData({
        loadPageData: loadPageData,
        pageKey: id,
      })
      this.loadPageData()
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/view/${getApp().globalData.mallId}/page/index?id=${this.data.loadPageData.PageID}`),
      }
    },
    onReachBottom () {
      this.reachBottom()
    },
    autologinCallback () {
      if (this.data.needRenderLoginTemps && common.isLogin()) {
        this.getUserAndMallCard()
        this.renderLoginTemps(this.data.renderData)
      }
      if (common.isLogin()) {
        getUserAndMallCard().then(res => {
          this.setData({
            hasCard: res.d.SyncState === 2,
          })
        })
      }
    },
    gotoPage (e) {
      const { url, routeType, routetype } = e.currentTarget.dataset
      if (!url) {
        return
      }
      if (url.includes('checkMember=1') && !this.data.hasCard) {
        common.goAuthPage(url, null,null,'redirectTo')
        return
      }
      let newUrl = url
      const {cardNo} = this.data
     
      if(url.includes('{会员ID')) {
        newUrl = url.replace('{会员ID}', cardNo)
      }
      const urlArr = url.split('?')

      const options = common.queryStringToObj(urlArr[1] || '') || {}
      if(options.path?.includes('{会员ID}')) {
        options.path = options.path.replace('{会员ID}', cardNo)
        newUrl = `${urlArr[0]}?${common.objToQueryString(options)}`
      }
      common.goRoutePage(newUrl, routeType || routetype, false, this.needAuth)
    },
  })
)
