const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
import { getUserAndMallCard2 as getUserAndMallCard } from '../../../extra/apis/common.js'
import {queryMemberVerify} from '../../../extra/apis/customV3.js'
Page(
  master.build({

    data: {
      showCertification: false,
      certificationStep: 1,
      isFirstIn: true, // 是否首次进入
      pageJson: [],
      ua_page:'center',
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
        },{
          msgkey: 204,
          template: null,
        },{
          msgkey: 503,
          template: null,
        },
      ],
      IsGrayTheme: '',
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
      pageKey: 'user',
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
    onLoad: function () {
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
      if (url.includes('#ownerCertification')) {
        this.ownerCertification()
        return
      }
      common.goRoutePage(url, routeType || routetype, false, this.needAuth)
    },
    gotoObc () {
      setTimeout(() => {
        const {domain,mallId} = getApp().globalData 
        const obcUrl = `${domain}a/user/${mallId}/obc}`
        common.gotoPage(obcUrl, 'redirectTo')

      }, 2000)
    },
    ownerCertification () {
      if(!common.isLogin()) {
        common.showToast('请先登录')
        return
      }
     
      if(!this.data.hasCard) {
        common.showToast('请先开通会员卡')
        this.gotoObc()
        return
      }

      queryMemberVerify().then(res => {
        if(res.d.bizCode === 1) {
          this.setData({
            showCertification: true,
            certificationStep: 2,
          })
        }else{
          this.setData({
            showCertification: true,
            certificationStep: 3,
            certificationError: res.d.msg,
          })
        }
      }).catch(res => {
        this.setData({
          showCertification: true,
          certificationStep: 3,
          certificationError: res?.d?.msg,
        })
      })
      

    },
    closeOwnerCertification () {
      this.setData({
        showCertification: false,
      })
    },
  })
)
