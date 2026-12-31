const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
import {slcUserStatus,slcUserActivite,slcUserBind, slcUserInfo, slcExchangeBind} from './api'
Page(
  master.build({

    data: {
      showExchangeBindModal: false,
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
    async autologinCallback () {
      this.setData({
        isLogin: common.isLogin(),
      })
      const {mallId, domain} = getApp().globalData
      this.options = {
        ...(this.options || {}),
        mallId: mallId,
        pageUrl: encodeURIComponent(`${domain}a/user/${mallId}/center`),
      }
      const {options: {code, state}, data: {isLogin}} = this
      const {shangriLaState} = getApp().globalData
      /* 从香格里拉小程序授权过来 */
      if(code && isLogin) {
        if(+state !== +shangriLaState && state && shangriLaState) {
          setTimeout(() => {
            wx.hideLoading()
            common.showToast('授权过期，请重新授权')
          }, 1500)
          return
        }
        const res = await slcUserStatus()
        if(!res.d.bizCode) {
          return
        }
        const {data} = res.d
        let changeRes = null
        /* 绑定 */
        /*  以绑定获取用户信息 */
        if(data === 1) {
          try {
            changeRes = await slcUserBind({
              code,
            })
          }catch (error){
            console.log('%c ===>error', 'font-size:20px;color:#5c5c;', error )
          }
        }else if(data === 0) {
          /* 激活 */
          try {
            changeRes = await slcUserActivite({
              code,
            })
          }catch (error){
            console.log('%c ===>error', 'font-size:20px;color:#5c5c;', error )
          }
        }
        if(changeRes && changeRes?.d?.bizCode === 1) {
          this.selectComponent('#userComponent').setData({
            userStatus: 2,
          })
          /* 不是同一个用户 */
        }else if(changeRes && changeRes?.d?.bizCode === 2){
          this.setData({
            showExchangeBindModal: true,
          })

        }else if(changeRes && changeRes?.d?.bizCode !== 1){
          setTimeout(() => {
            common.showToast(changeRes?.d?.msg, false, 2500)
          }, 1500)
        }
        this.setData({
          initUserComponent: true,
        })
      }else if(isLogin){
        this.setData({
          initUserComponent: true,
        })
      }
    },
    getSlcUserInfo () {
      slcUserInfo().then(res => {
        if(!res.d.bizCode) {
          return
        }
        this.setData({
          slcUserInfo: res.d.data,
        })
      })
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
      console.log('%c ===>options', 'font-size:20px;color:#5c5c;', options)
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
    confirmHandler () {
      wx.showLoading({
        mask: true,
      })
      slcExchangeBind().then(res => {
        wx.hideLoading()
        if(res.d.bizCode === 1) {
          setTimeout(() => {
            wx.hideLoading()
            common.showToast('绑定成功', false, 2500)
          }, 1500)
        }
      }).catch( () => wx.hideLoading())
    },
    cancelHandler () {
      this.setData({
        showExchangeBindModal: false,
      })
    },
  })
)
