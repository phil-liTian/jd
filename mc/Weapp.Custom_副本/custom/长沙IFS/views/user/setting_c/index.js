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
      changeSuccess: false,
      changeStatus: 0,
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
      updateUserUrl: 'https://mallcoo.cn/a/user/10232/cardinfo',
    },
    //获取用户数据
    getuserInfo: function() {
      let self = this
      var requestData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetUserAndMallcardSetting', requestData, {
        successCallback: function(res) {
          if (res.m == 1) {
            var data = res.d
            var strMobile = res.d.Mobile
            let customdata = '退出后需要使用当前手机号验证登录'
            if (common.isNullOrEmpty(data.Avatar)) {
              data.Avatar = 'https://i1.mallcoo.cn/sp_mall/64gdy208-0058-4630-a986-8cc32ebb1a12.png'
            } else {
              data.Avatar = common.getAvatar(data.Avatar, 320, 320)
            }
            var list = [] // self.data.infolist;
            list.push({
              name: '修改昵称',
              url: self.domain + 'a/user/' + getApp().globalData.mallId + '/nickname?name=' + data.NickName,
              value: '',
            })
            list.push({
              name: '更新会员资料',
              url: self.domain + 'a/user/' + getApp().globalData.mallId + '/cardinfo',
              value: '',
            })
            //是否允许更换账号
            if (res.d.IsChangeAccount) {
              self.setData({
                isChangeAccount: true,
                submitBtnText: '切换账号',
              })
            }
            var isShowMobileChangePassword = true
            var showbindmobile = false //绑定手机号是否显示
            if (common.isNullOrEmpty(strMobile)) {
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
            if (!common.isNullOrEmpty(strMobile)) {
              var showMobile = common.mobileDimmed(strMobile)
              if (res.d.IsAllowChangeMobile) {
                //
                list.splice(4, 0, {
                  name: '更换手机号',
                  url: self.domain + 'a/user/' + getApp().globalData.mallId + '/changemobile?redirectUrl=' + encodeURIComponent(self.pageUrl),
                  value: showMobile,
                })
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
              },
            )
            self.setData({
              infolist: list,
              userData: data,
              customdata: customdata,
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
    //修改头像按钮点击事件
    changeAvtar: function() {
      let self = this
      wx.chooseImage({
        count: 1,
        sizeType: ['original', 'compressed'],
        sourceType: ['album', 'camera'],
        success: function(res) {
          const tempFilePaths = res.tempFilePaths
          self.setData({
            src: tempFilePaths,
            showcropper: true,
          })
          self.cropper = self.selectComponent('#image-cropper')
          //重置图片角度、缩放、位置
          self.cropper.imgReset()
        },
        fail: function(res) {},
        complete: function(res) {},
      })
    },

    cropperload() {
      console.log('cropper初始化完成')
    },
    loadimage(e) {
      console.log('图片加载完成', e.detail)
      //wx.hideLoading()
      //重置图片角度、缩放、位置
      this.cropper.imgReset()
    },
    //取消
    cancelCropper() {
      this.setData({
        showcropper: false,
      })
    },
    //提交裁剪图片
    submitCropper() {
      // let self = this
      this.cropper.getImg(obj => {
        let imgSrc = obj.url
        this.setData({
          showcropper: false,
          src: imgSrc,
          changeStatus: 1,
        })
      })
    },
    //设置图片值
    submit() {
      const arr = [this.data.src].filter(Boolean)
      let self = this
      wx.showLoading({
        // title: 'Loading',
      })
      var fs = wx.getFileSystemManager(),
        base64Array = []

      arr.forEach(item => {
        let base64 = ['data:image/jpg;base64,' + fs.readFileSync(item, 'base64')]
        base64Array = base64Array.concat(base64)
      })
      const { ID, NickName } = this.data.userData
      const body = {
        ID,
        NickName,
        MallID: getApp().globalData.mallId,
      }
      if (base64Array.length) {
        common.uploadBase64('1.jpg', common.img_folder, base64Array[0], {
          successCallback: function(res) {
            body.Avatar = common.img_folder + '/' + res.filePath
            self.submitUpdate.call(self, body)
          },
        })
      } else {
        this.submitUpdate.call(this, body)
      }
    },
    submitUpdate(body) {
      const self = this
      common.invokeAPI(api.ApiRootUrl_User + 'user/UpdateUser', body, {
        successCallback() {
          self.setData({
            changeSuccess: true,
          })
          wx.hideLoading()
          // common.showToast('头像修改成功')
          self.getuserInfo() //获取用户消息
        },
        errorCallback() {
          wx.hideLoading()
        },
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
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getuserInfo() //获取用户消息
    },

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
    goBack() {
      wx.navigateBack()
    },
    nickNameChange(e) {
      this.setData({
        'userData.NickName': e.detail.value,
        changeStatus: 1,
      })
    },
  }),
)
