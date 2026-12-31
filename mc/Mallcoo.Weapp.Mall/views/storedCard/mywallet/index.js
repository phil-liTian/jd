//const { lastRun } = require('gulp');
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      phoneList: [], //存储处理后的电话号码列表
      baseInfo: {}, //基础信息
      userinfo: {}, //个人信息
      shopUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/index`, //商店url
      quanUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/storedlist`, //我的卡包
      orderUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/order`, //我的订单
      consumeUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/consumerecord`, //消费记录
      transferUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/transferrecord`, //转赠记录
      agreeUrl: `${getApp().globalData.domain}a/storedCard/${getApp().globalData.mallId}/agreement`,
      isshowuseRule: false, //使用须知
      isShowPhoneModal: false, //电话弹框
      isCardBind: false, //实体卡绑定
      DialogContent: {
        tit: '实体卡绑定',
        cancleBtn: '', //为空时候不显示
        confirmBtn: '立即绑定',
        isShowBottomBtn: true, //显示底部按钮
        isShowClose: true, //是否展示X 关闭
      },
      cardStyleList: [], //卡样
      curindex: 0,
      ref: true, //是否可以刷新会员卡信息
      binddata: {
        cardNo: '',
        cardPwd: '',
        cardStyleId: '',
      }, //用于卡绑定调接口
      isShowcard: false, //重新绑卡
      isshowAuth: false, //授权弹框
      authdata: '',
      supportdata: {}, //配置数据
      realNameAuthShow: false,
    },

    realNameAuthCallback(e) {
      console.log(e,'realNameAuthCallback')
      this.setData({
        isCardBind:!e.detail.needAuth || (e.detail.needAuth && e.detail.authed),
        realNameAuthShow:false
      })
      if(e.detail.needAuth && e.detail.authed){
        // this.getmywallet()
        this.setData({
          ['userinfo.hadAuth']:true
        })
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      this.getbaseinfo()
      this.getmywallet()
      this.getcardStyleList()
      this.getAuthState()
      this.getconfig()
    },

    checkauth() {
      let self = this
      let baseInfo = self.data.baseInfo
      let authdata = self.data.authdata
      if (baseInfo.grantNeed && (authdata == null || authdata.grant == false)) {
        //出授权弹框
        self.setData({
          isshowAuth: true,
        })
      }
    },

    //获取海报
    getbaseinfo() {
      let postData = { mallId: getApp().globalData.mallId }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'baseConfig/get', postData, {
        successCallback: function(res) {
          let result = res.d.data
          if (!common.isNullOrEmpty(result)) {
            result.myWalletPostPic = common.formatImgUrl(result.myWalletPostPic, 686, 320)
            // 处理电话号码列表
            let phones = []
            if (result.phone) {
              phones.push(result.phone)
            }
            if (result.mobile && result.mobile !== '-') {
              phones.push(result.mobile)
            }
            self.setData({
              phoneList: phones,
            })
          }
          self.setData({
            baseInfo: result,
          })
          self.checkauth()
        },
      })
    },

    //我的钱包
    getmywallet() {
      let postData = { mallId: getApp().globalData.mallId }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'member/myWallet', postData, {
        successCallback: function(res) {
          let result = res.d.data
          if (!common.isNullOrEmpty(result)) {
            result.avatar = common.formatImgUrl(result.avatar, 180, 180)
            if (!common.isNullOrEmpty(result.balance)) {
              result.balance = common.numFormat(result.balance)
            }
            if (result.unPayOrderCount > 0) {
              self.data.orderUrl += '?orderType=3'
            }
          }
          self.setData({
            userinfo: result,
            orderUrl: self.data.orderUrl,
          })
        },
      })
    },

    //使用须知
    useRule() {
      this.setData({
        isshowuseRule: true,
      })
    },

    //联系电话
    openPhoneModal: function() {
      this.setData({
        isShowPhoneModal: true,
      })
    },
    closePhoneModal: function() {
      this.setData({
        isShowPhoneModal: false,
      })
    },

    //实体卡绑定
    cardbind() {
      this.setData({
        realNameAuthShow: true,
      })
    },

    //关闭实体卡绑定
    hidecardpop() {
      let self = this
      self.setData({
        isCardBind: false,
      })
    },

    //立即绑定
    HandleConfirm() {
      let self = this
      let cardStyleList = self.data.cardStyleList
      let binddata = self.data.binddata
      if (common.isNullOrEmpty(binddata.cardNo)) {
        common.showToast('请输入卡号')
        return
      }
      if (common.isNullOrEmpty(binddata.cardPwd)) {
        common.showToast('请输入密码')
        return
      }
      let postData = {
        mallId: getApp().globalData.mallId,
        cardNo: binddata.cardNo,
        cardPwd: binddata.cardPwd,
        cardStyleId: binddata.cardStyleId ? binddata.cardStyleId : cardStyleList[0].id,
      }
      wx.showLoading({
        title: '绑定中...',
      })
      common.invokeAPI(api.ApiRootUrl_storedCard + 'card/bindEntityCard', postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res.d.bizCode == 1 && res.m == 1) {
            common.showToast('绑定成功！')
            self.setData({
              isCardBind: false,
            })
            //绑定成功后跳转到我的卡包页
            setTimeout(() => {
              common.goRoutePage(`${self.data.quanUrl}?index=1`)
            }, 500)
          } else {
            binddata.cardNo = ''
            binddata.cardPwd = ''
            self.setData({
              isShowcard: true,
              isCardBind: false,
              binddata: binddata,
            })
          }
        },
        errorCallback(err) {
          wx.hideLoading()
          binddata.cardNo = ''
          binddata.cardPwd = ''
          self.setData({
            isShowcard: true,
            isCardBind: false,
            binddata: binddata,
          })
        },
      })
    },

    //重新绑卡
    HandleBindCard() {
      let self = this
      self.setData({
        isCardBind: true,
      })
    },

    //获取卡样列表
    getcardStyleList() {
      let requestData = { mallId: getApp().globalData.mallId }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'cardStyle/getStyleList', requestData, {
        successCallback: function(res) {
          let result = res.d.data.cardStyleList
          if (!common.isNullOrEmpty(result)) {
            result.forEach(item => {
              item.pic = common.formatImgUrl(item.pic, 316, 190)
            })

            self.setData({
              cardStyleList: result,
            })
          }
        },
        errorCallback: function(res) {},
      })
    },

    //选择卡样
    chosecard(e) {
      let self = this
      let idx = e.currentTarget.dataset.index
      let cardStyleList = self.data.cardStyleList
      let binddata = self.data.binddata
      binddata.cardStyleId = cardStyleList[idx].id

      self.setData({
        curindex: idx,
        binddata: binddata,
      })
    },

    //刷新会员卡信息
    refreshMember: function() {
      let self = this
      let ref = self.data.ref
      let userinfo = self.data.userinfo

      if (ref) {
        self.setData({
          ref: false,
        })
        var postData = {
          MallId: getApp().globalData.mallId,
        }
        common.invokeAPI(api.ApiRootUrl_storedCard + 'member/myWallet', postData, {
          successCallback: function(res) {
            let result = res.d.data
            if (!common.isNullOrEmpty(result)) {
              if (!common.isNullOrEmpty(result.balance)) {
                result.balance = common.numFormat(result.balance)
                self.setData({
                  [`userinfo.balance`]: common.numFormat(result.balance),
                })
              }
            }
            //刷新成功提示
            common.showToast('刷新成功')
          },
          errorCallback: function(res) {},
        })
      } else {
        wx.showModal({
          content: '请稍后再试',
        })
      }
      setTimeout(function() {
        self.setData({
          ref: true,
        })
      }, 10000)
    },

    //输入卡号
    bindNo: function(e) {
      var self = this
      let cardno = e.detail.value
      let binddata = self.data.binddata
      binddata.cardNo = cardno
      self.setData({
        binddata: binddata,
      })
    },

    //输入密码
    bindPwd: function(e) {
      var self = this
      let pwd = e.detail.value
      let binddata = self.data.binddata
      binddata.cardPwd = pwd
      self.setData({
        binddata: binddata,
      })
    },

    //判断是否授权 一次性授权当点击授权后再进入就不会再弹框
    getAuthState() {
      let postData = {
        mallId: getApp().globalData.mallId,
      }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'grantRecord/getByUser', postData, {
        successCallback: function(res) {
          self.data.authdata = res.d.data
          self.checkauth()
        },
      })
    },

    //关闭授权弹框
    closepop() {
      this.setData({
        isshowAuth: false,
      })
      //强制返回
      this.cancelAuth()
    },

    //不同意授权
    cancelAuth() {
      if (getCurrentPages().length == 1) {
        //说明当前是第一页
        common.goRoutePage(this.data.homeUrl, 'reLaunch')
      } else {
        //返回上一页
        wx.navigateBack({
          delta: 1,
        })
      }
    },

    //同意授权
    confirmAuth() {
      let postData = {
        mallId: getApp().globalData.mallId,
      }
      let self = this
      common.invokeAPI(api.ApiRootUrl_storedCard + 'GrantRecord/Confirm', postData, {
        successCallback: function(res) {
          if (!(res.m == 1 && res.d.bizCode == 1)) {
            self.cancelAuth()
          }
        },
      })
    },

    //获取高级配置
    getconfig() {
      let postData = {
        mallId: getApp().globalData.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_storedCard + 'AdvanceConfig/get', postData, {
        successCallback: res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            let result = res.d.data
            this.setData({
              supportdata: result,
            })
          }
        },
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getmywallet()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
  })
)
