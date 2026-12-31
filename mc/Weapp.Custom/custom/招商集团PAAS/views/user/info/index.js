const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userData: {}, //用户消息
      infolist: [],
      showcropper: false,
      src: '',
      width: 250, //宽度
      height: 250, //高度
      avtarImg: '',
      submitBtnText: '退出登录',
      isChangeAccount: false,
      isShowComfirm: false,
      redirectUrl: '',
      isShow: false,
      userhead: {},
    },
    //获取商场配置（个人资料导出相关）
    getMallConfig: function() {
      common.invokeAPI(
        api.ApiRootUrl_User + 'Mall/GetMallConfig',
        { MallID: getApp().globalData.mallId },
        {
          successCallback: res => {
            if (res.m == 1 && res.d) {
              if (res.d.CanExportPersonalData) {
                this.appendExportItem()
              }
            }
          },
        }
      )
    },
    //追加个人资料导出入口
    appendExportItem: function() {
      let list = this.data.infolist || []
      const insertIndex = Math.max(0, list.length - 2)
      list.splice(insertIndex, 0, {
        name: '个人资料导出',
        url: this.domain + 'v/user/dataexport/index?mid=' + getApp().globalData.mallId,
        value: '',
      })
      this.setData({ infolist: list })
    },
    //获取会员卡信息（开卡时间、开卡商场）
    getMallCardInfo: function() {
      let self = this
      var postData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(getApp().globalData.ApiRootUrl_User + 'MallCard/Get', postData, {
        successCallback: function(res) {
          if (res.m == 1 && res.d) {
            var card = res.d
            var applyTime = card.ApplyTime ? card.ApplyTime.split(' ')[0].replace(/\//g, '-') : ''
            if (card.SourceMallID) {
              self.getSourceMallName(card.SourceMallID, applyTime)
            } else {
              self.prependCardInfoItems(applyTime, '')
            }
          }
        },
        errorCallback: function(res) {
          console.log('getMallCardInfo errorCallback = ' + JSON.stringify(res))
        },
      })
    },
    //获取开卡商场名称
    getSourceMallName: function(mallId, applyTime) {
      let self = this
      common.invokeAPI(api.ApiRootUrl_Home + 'Mall/Get', { ID: mallId }, {
        successCallback: function(res) {
          var mallName = res && res.d ? res.d.Name || '' : ''
          self.prependCardInfoItems(applyTime, mallName)
        },
        errorCallback: function() {
          self.prependCardInfoItems(applyTime, '')
        },
      })
    },
    //在列表最前面追加开卡时间、开卡商场
    prependCardInfoItems: function(applyTime, mallName) {
      let list = this.data.infolist || []
      //避免重复追加
      if (list.length && list[0].name === '开卡时间') {
        return
      }
      list.unshift(
        {
          name: '开卡时间',
          url: '',
          value: applyTime || '-',
          noArrow: true,
        },
        {
          name: '开卡商场',
          url: '',
          value: mallName || '-',
          noArrow: true,
        }
      )
      this.setData({ infolist: list })
    },
    //获取用户数据
    getuserInfo: function() {
      let self = this
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetUserAndMallcardSetting', requestData, {
        successCallback: function(res) {
          if (res.m == 1) {
            var data = res.d
            let userhead = self.data.userhead
            var strMobile = res.d.Mobile
            let customdata = '退出后需要使用当前手机号验证登录'
            if (common.isNullOrEmpty(data.Avatar)) {
              data.Avatar = 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
            } else {
              data.Avatar = common.getAvatar(data.Avatar, 320, 320)
            }
            var list = [] // self.data.infolist;
            list.push({
              name: '更新会员资料',
              url: self.domain + 'a/user/' + getApp().globalData.mallId + '/cardinfo',
              value: '',
            })
            userhead = {
              NickName: data?.NickName,
              Avatar: data?.Avatar,
            }
            //是否允许更换账号
            if (res.d.IsChangeAccount) {
              self.setData({
                isChangeAccount: true,
                submitBtnText: '切换账号',
              })
            }
            var isShowMobileChangePassword = true
            var showbindmobile = false //绑定手机号是否显示
            if ((!common.isNullOrEmpty(strMobile) && strMobile.indexOf('Pho') > -1) || common.isNullOrEmpty(strMobile)) {
              isShowMobileChangePassword = false
              showbindmobile = true
              customdata += '\n当账号未绑定手机号，退出后将导致当前账号无法再次登录'
            }

            if (res.d.IsHasPwd) {
              //是否需要修改密码
              list.push({
                name: '修改登录密码',
                url: self.domain + 'a/user/' + getApp().globalData.mallId + '/password?showcode=' + isShowMobileChangePassword,
                value: '',
              }) //
            }
            if (showbindmobile) {
              list.push({
                name: '绑定手机号',
                url: self.domain + 'a/user/' + getApp().globalData.mallId + '/bindmobile?redirectUrl=' + encodeURIComponent(self.pageUrl),
                value: '',
              })
            }
            //包含‘Phone’开头的手机号不能更换手机号只能绑定
            if (!common.isNullOrEmpty(strMobile) && strMobile.indexOf('Pho') < 0) {
              // var showMobile = common.mobileDimmed(strMobile);
              if (res.d.IsAllowChangeMobile) {
                //
                list.splice(4, 0, {
                  name: '更换手机号',
                  url: self.domain + 'a/user/' + getApp().globalData.mallId + '/changemobile?redirectUrl=' + encodeURIComponent(self.pageUrl),
                  value: strMobile,
                })
                self.getRealMobile()
              }
            }

            list.push(
              {
                name: '商场简介',
                url: self.domain + 'a/home/' + getApp().globalData.mallId + '/Mall/Introduction',
                value: '',
              },
              {
                name: '关于',
                url: self.domain + 'a/home/' + getApp().globalData.mallId + '/Mall/About',
                value: '',
              }
            )
            self.setData({
              infolist: list,
              userData: data,
              customdata: customdata,
              userhead,
            })
            self.getMallConfig() //获取商场配置，判断是否展示个人资料导出
            self.getMallCardInfo() //获取开卡时间、开卡商场
          }
        },
      })
    },
    //获取真实手机号避免国际号
    getRealMobile() {
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetUser', requestData, {
        successCallback: res => {
          if (res.m == 1) {
            var showMobile = common.mobileDimmed(res.d.Mobile)
            this.data.infolist.forEach(item => {
              if (item.name === '更换手机号') {
                item.value = showMobile
              }
            })
            this.setData({
              infolist: this.data.infolist,
            })
          }
        },
      })
    },
    //获取用户数据
    loginOut: function() {
      this.setData({
        isShowComfirm: true,
      })
    },
    confirm: function() {
      let self = this
      var requestData = {
        UserID: common.getUid(),
        OpenID: common.getWxOpenId() || '',
        MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_LiteApp + 'User/WxMinLoginOut', requestData, {
        successCallback: function(res) {
          if (res.m == 1) {
            common.removeCookie(siteCommon.Cookie_TokenName)
            common.removeCookie(siteCommon.Cookie_UidName)
            common.removeCookie(siteCommon.Cookie_WxOpenIDName) //清除所有的wxopenid
            common.removeCookie(siteCommon.Cookie_Mobile)
            common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
            // common.removeCookie(siteCommon.Cookie_MiniProgramOpenIDName);
            common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
            let url = self.data.redirectUrl ? self.data.redirectUrl : self.domain + 'a/user/' + getApp().globalData.mallId + '/center'
            common.goRoutePage(url, 'reLaunch')
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
          common.showToast(res.e)
        },
      })
    },

    //修改头像信息
    changeAvtar() {
      this.setData({
        isShow: true,
      })
    },

    //切换账号
    changeAccount: function() {
      if (this.data.isChangeAccount) {
        common.goRoutePage(this.domain + 'a/user/' + getApp().globalData.mallId + '/changeaccount?redirectUrl=' + encodeURIComponent(this.pageUrl))
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var redirectUrl = options.redirectUrl || ''
      redirectUrl = decodeURIComponent(redirectUrl)
      this.setData({
        redirectUrl,
      })
      this.getuserInfo() //获取用户消息
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  })
)
