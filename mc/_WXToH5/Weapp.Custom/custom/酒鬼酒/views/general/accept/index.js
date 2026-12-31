// views/shopping/winegroup/mygroup/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      myBlessUrl: '', //我的祝福地址
      blessRankUrl: '', //祝福榜地址
      inviteUrl: '', //发送祝福页
      gotoBuy: '', //购酒页
      ivtuid: '',
      BlessCode: '',
      udata: {},
      isShowPop: false, //是否显示弹框
      IsLimit: false, //领取是否达上限
      isLogin: false,
      wImg: '', //酒瓶图
      wImg_o: '',
      isshowImg: false,
      isshoww: false,
    },

    autologinCallback() {
      // if (!this.data.udata.IsAccetpBless) {
      //   this.actbless()
      // }else{
      //   common.showToast('该条祝福已被领取')
      // }
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let code = options.BlessCode
      let ivtuid = options.ivtuid

      let isLogin = common.isLogin() ? true : false

      this.setData({
        myBlessUrl: `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/mybless/index`,
        blessRankUrl: `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/blessrank/index`,
        inviteUrl: `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/invite/index`,
        gotoBuy: `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/custommade`,
        BlessCode: code,
        ivtuid,
        isLogin,
      })

      //如果邀请本人打开链接是邀请首页
      if (this.data.ivtuid == common.getUid()) {
        common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/invite/index`, 'reLaunch')
        return
      }
    },

    //查询祝福数据
    pollbless() {
      var postData = {
        MallID: getApp().globalData.mallId,
        BlessCode: this.data.BlessCode,
      }
      var url = `${api.ApiRootUrl_Shopping}WineBlessActivity/GetBless`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d)) {
            let result = res.d
            result.HeadImg = common.formatImgUrl(result.HeadImg, 80, 80, 0, 100, 'jpg')
            //如果该祝福已被领取
            //领取人是自己，按钮变成祝福已收下
            if (result.IsAccetpBless) {
              if (result.IsMyselfAceepted) {
                result.actClass = 'acpbtn_owned'
              } else {
                result.actClass = 'disabled'
              }
            }

            this.setData(
              {
                udata: result,
              },
              () => {
                this.getImg()
              },
            )
          }
        },
      })
    },

    //收下祝福接口
    actbless() {
      var postData = {
        MallID: getApp().globalData.mallId,
        BlessCode: this.data.BlessCode,
      }
      var url = `${api.ApiRootUrl_Shopping}WineBlessActivity/AcceptdBless`
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res.m == 1) {
            //领券已达上限
            let IsLimit = this.data.IsLimit
            IsLimit = res.d.IsLimit
            wx.pageScrollTo({ scrollTop: 0 })
            this.setData({
              isShowPop: true,
              IsLimit,
            })
          }
        },
        errorCallback: res => {
          common.showToast(res.e)
        },
      })
    },

    //点击收下祝福
    actclick() {
      let udata = this.data.udata
      if (!common.isLogin()) {
        //未登录
        let url = `${this.domain}a/custom/${getApp().globalData.mallId}/shopping/accept/index?BlessCode=${this.data.BlessCode}&ivtuid=${this.data.ivtuid}`
        common.goAuthPage(url)
        return
      }
      //如果该祝福已被领取
      //领取人是自己，按钮变成祝福已收下
      if (udata.IsAccetpBless) {
        if (udata.IsMyselfAceepted) {
          common.showToast('你已经接收过TA的祝福啦')
        } else {
          common.showToast('该条祝福已被他人领取')
        }
      } else {
        this.actbless()
      }
    },

    //关闭弹框
    closepal() {
      this.setData({
        isShowPop: false,
      })
      this.pollbless()
    },

    //获取酒瓶图
    getImg() {
      let self = this
      if (self.data.wImg) return
      return new Promise((resolve, reject) => {
        wx.request({
          url: `${this.domain}api/dawn/puppeteer/h5screenshot`,
          data: {
            url: `${this.domain}a/view/shopping/showImg?data=${encodeURIComponent(
              JSON.stringify({
                type: 2,
                text: encodeURIComponent(self.data.udata.AcceptNickName),
                year: '3d预览',
                fontType: '正楷体',
                fontSize: '',
              }),
            )}`,
            className: `new_img`,
          },
          method: 'post',
          success(res) {
            if (res.data.m == 1) {
              resolve(res.data.d)
              let img = `${res.data.d.split('.png')[0]}_252x614_0_0_60.png`
              self.setData({
                wImg: res.data.d,
                wImg_o: img,
                isshowImg: true,
              })
            } else {
              common.showToast(res.data.e)
            }
          },
          fail(err) {
            console.log(err)
            reject()
            common.showToast('生成失败请重试')
          },
        })
      })
    },

    wimgload() {
      setTimeout(() => {
        this.setData({
          isshoww: true,
        })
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
      this.setData({
        isShowPop: false,
      })
      this.pollbless()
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

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},
  }),
)
