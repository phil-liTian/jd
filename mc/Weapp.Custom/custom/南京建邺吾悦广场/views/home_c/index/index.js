const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const initPageData = require('../../../extra/page/initPageData.js')
const master = require('../../../utils/app/master.js')
let getHomeConfigItemPromiseTimer = null
Page(
  master.build({
    data: {
      // 会员升级弹窗是否扎展示
      cardUpgradeStatus: false,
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
      showPopCouponGift: false,
      couponInformationList: [],
      memberId: '',
      businessCode: '',
      userToken: '',
      showProMemberUp: false,
      getHomeConfigItemPromise: [],
      /* 是否已经调用到autologinCallback */
      isExecAutologinCallback: false,
      adDialogShow: false,
    },

    onReady: function () {},
    onShow: function () {
      this.btnCustomClose()

      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      this.data.longImgPageIndex = 1
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.data.pageJson.map(item => {
          if (item && item.PageAsse === 19) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse === 2) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse === 101) {
            this.getNoticeFavoriteAndCheckinCount()
          } else if (item && item.PageAsse === 102) {
            this.getUserGiftPackage()
            this.getUserGiftPackageForMemerInfo()
          } else if (item && item.PageAsse === 103) {
            this.getMemberPlus()
          } else if (item && item.PageAsse === 108) {
            this.getDistribtutionSummary()
          }
        })
        console.log(this.data.pageJson)
        this.updateUserExclusive()
      }
      wx.onAppShow(result => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
    // 更新尊享权益
    updateUserExclusive () {
      const index = this.data.pageJson.findIndex(n => n.template === 'customNewestActivityCCode')
      if (index !== -1) {
        initPageData.getHomeConfigItem.call(this, 5)
      }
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
    setShowStatus (e) {
      const {type} = e.currentTarget.dataset
      this.setData({
        [`${type}Show`] : e.detail,
      })
    },
    autologinCallback () {
      this.setData({
        hasGetLoginStatus: true,
      })
      /* 是否执行的条件，若callback时还没有拿到组件就不执行 */
      this.data.isExecAutologinCallback = true
      if (this.data.getHomeConfigItemPromise.length) {
        this.execGetHomeConfigItemPromise()
      }
    },
    execGetHomeConfigItemPromise () {
      const data = {}
      const UID = common.getUid()
      if (UID) {
        data.UID = UID
      }
      this.data.getHomeConfigItemPromise.forEach(resolve => {
        resolve(data)
      })
    },
    getHomeConfigItemPromisePush (resolve) {
      this.data.getHomeConfigItemPromise.push(resolve)
      getHomeConfigItemPromiseTimer && clearTimeout(getHomeConfigItemPromiseTimer)
      getHomeConfigItemPromiseTimer = setTimeout(() => {
        /* 判断是否执行过，没执行过则可以执行 */
        if (this.data.isExecAutologinCallback) {
          this.execGetHomeConfigItemPromise()
        }
      }, 0)
    },
    onLoad: function () {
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
      this.loadPageData()
      // 判定是否是会员弹框
      this.queryCMemberInfo()
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(`${this.domain}a/home/${getApp().globalData.mallId}`),
      }
    },
    onReachBottom () {
      this.reachBottom()
    },
    onPullDownRefresh () {
      var that = this
      wx.stopPullDownRefresh({
        complete: () => {
          /* 刷新页面 */
          let loadPageData = {
            PageType: 1,
            Platform: 11,
            AppId: getApp().globalData.appId,
          }
          this.setData({
            loadPageData: loadPageData,
          })
          this.loadPageData()
          // 判定是否是会员弹框
          this.queryCMemberInfo()
        },
      })
    },
    // 注册会员
    registerCMember: function () {
      if (!common.isLogin()) {
        return
      }
      this.data.showProMemberUp = true
      var wxOpenID = common.getWxOpenId()
      var wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
      var wxMNPUnionID = common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName)

      let data = {
        mallID: getApp().globalData.mallId,
        wxOpenID: wxMNPOpenID, // 小程序openid
        wxUnionId: wxMNPUnionID,
        wxServiceId: wxOpenID, // 微信openid
      }

      common.invokeAPI(`${getApp().globalData.domain}api/custom/XCWY/registerCMember`, data, {
        successCallback: res => {
          if (res && res.m === 1) {
            this.queryCMemberInfo()
            this.setData({
              showPopEnable: false,
            })
          }
        },
        errorCallback: res => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          this.setData({
            showPopEnable: false,
          })
        },
      })
    },
    btnCustomClose () {
      this.setData({
        showPopEnable: false,
        showPopCouponGift: false,
      })
    },
    // 验证大会员
    queryCMemberInfo: function () {
      if (!common.isLogin()) {
        return
      }

      var wxOpenID = common.getWxOpenId()
      var wxMNPOpenID = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
      var wxMNPUnionID = common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName)

      let data = {
        mallID: getApp().globalData.mallId,
        wxOpenID: wxMNPOpenID, // 小程序openid
        wxUnionId: wxMNPUnionID,
        wxServiceId: wxOpenID, // 微信openid
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/XCWY/queryCMemberInfo`, data, {
        successCallback: res => {
          if (res && res.m === 1) {
            let resultData = res.d
            resultData.couponInformationList.forEach(e => {
              e.couponAmount = parseInt(e.couponAmount)
              e.full = parseInt(e.full)
            })
            let showPopCouponGift = true
            if (!this.data.showProMemberUp && resultData.popUpPro) {
              this.setData({
                showPopEnable: true,
                cardUpgradeStatus: false,
                showPopCouponGift: false,
              })
              showPopCouponGift = false
            }

            const cookiePopUp = common.getCookie('bigMemberPopUp')
            console.log('%c cookiePopUp===>', 'font-size:20px;color:#5c5c;', cookiePopUp)
            console.log('%c popUp===>', 'font-size:20px;color:#5c5c;', showPopCouponGift && !this.data.showProMemberUp && resultData.popUp)
            this.setData({
              showPopCouponGift: showPopCouponGift && !this.data.showProMemberUp && resultData.popUp && !cookiePopUp,
              couponInformationList: resultData.couponInformationList,
              memberId: resultData.memberId,
              businessCode: resultData.businessCode,
              userToken: resultData.userToken,
            })
          }
        },
        errorCallback: res => {
          if (res.m === 501 || res.m === 502) {
            this.setData({
              showPopEnable: true,
            })
          }
        },
      })
    },
    /**
     * @describe: 隐藏大会员升级弹窗
     * @user: holmes
     * @date: 2021/11/17
     * @params:
     * @return:
     */

    handlePopEnable: function () {
      this.setData({
        showPopEnable: false,
      })
    },
    /**
     * @describe: 优惠券弹窗跳转
     * @user: holmes
     * @date: 2021/11/17
     * @params:
     * @return:
     */

    getCoupon: function () {
      const { domain, mallId } = getApp().globalData
      const url = `${domain}a/custom/${mallId}/redirect/thirdparty?url=${encodeURIComponent('https://dhy-sc.xincheng.com/mall/wygc_right_list')}`
      common.goRoutePage(url)
    },
    /**
     * @describe: 会员升级
     * @user: holmes
     * @date: `2021/11/17`
     * @params:
     * @return:
     */

    getUpgradeStatusHandler (e) {
      this.setData({
        cardUpgradeStatus: e.detail,
      })
    },
    /* 广告弹窗 */
    setAdShowStatus (e) {
      this.setData({
        adDialogShow: e.detail,
      })
    },
    /* 锚点 dataset 锚点id */
    toAnchorHandler (e) {
      const query = wx.createSelectorQuery()
      query.select(`#${e.detail}`).boundingClientRect()
      // query.selectViewport().scrollOffset()
      query.exec(res => {
        console.log('%c ===>', 'font-size:20px;color:#5c5c;', res)
        if (res.length && res[0]) {
          wx.pageScrollTo({
            scrollTop: res[0].top,
            duration: 300,
          })
        }
      })
    },
  })
)
