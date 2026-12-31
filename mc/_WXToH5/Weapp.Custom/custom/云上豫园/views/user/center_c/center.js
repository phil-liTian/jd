const common = require('../../../utils/common.js')
// const initPageData = require('../../../utils/page/initPageData.js')
const initPageData = require('../../../extra/page/initPageData.js')
const master = require('../../../utils/app/master.js')
Page(
  master.build({

    data: {
      isFirstIn: true, //是否首次进入
      pageJson: [],
      ua_page:'center',
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, //会员消息相关
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', //会员卡条形码
        qrCodeUrl: '', //会员卡二维码
        cardNo: '', //卡号
        cardTitle: '', //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, //跳转地址集合
      giftHide: false, //礼包是否关闭
      giftMemerberHide: false, //完善个人资料是否关闭
      countdown: "刷新", //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      ref: true, //是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: "",
      //测试绑定手机号码
      isShowPhone: false,
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      popShow: false, //弹窗广告的切换
      longImgPageIndex: 1, //长图的pageIndex
      isAddminiShow: false,
      pageTitle: "",
      loadPageData: {},
      pageUrl: '',
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        }
      ],
      //
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      condition: null, //升级规则
      iscanvas: false, //显示canvas
      isload: true, //loading
      iscat: false, //显示联系弹框
      IsCallPhone: false,
      UserCardLevel: 0, //卡等级
      IsBlackCardTag: false, //是否有黑卡标签
      isPetTag: false,
      scrollTop: 0,
			customUserCard: false,
    },
    
    canvasT(e) {
      let that = this
      let dataset = e.currentTarget.dataset;
      let imgUrl = dataset.url;
      //判断用户是否授权"保存到相册"
      wx.getSetting({
              success(res) {
                  //没有权限，发起授权
                  if (!res.authSetting['scope.writePhotosAlbum']) {
                      wx.authorize({
                          scope: 'scope.writePhotosAlbum',
                          success() {
                              //用户允许授权，保存图片到相册
                              that.saveFile()
                          },
                          fail() {
                              //用户点击拒绝授权，跳转到设置页，引导用户授权
                              common.showToast("图片保存失败，请开启图片保存权限")

                              wx.openSetting({
                                  success() {
                                      wx.authorize({
                                          scope: 'scope.writePhotosAlbum',
                                          success() {
                                              that.saveFile()
                                          },
                                      })
                                  },
                              })
                          },
                      })
                  } else {
                      //用户已授权，保存到相册
                      that.saveFile(imgUrl)
                  }
              },
          })
          //that.saveFile()
  },

  //保存文件
  saveFile(src) {
      let that = this
      wx.getImageInfo({
          src: src,
          fail(err) {
              console.log(err)
          },
          success(res) {
              console.log(res)
              wx.saveImageToPhotosAlbum({
                  filePath: res.path,
                  success: function(data) {
                      wx.showToast({
                          title: '保存成功',
                          icon: 'success',
                          duration: 2000,
                      })
                  },
                  fail: function(err) {
                      console.log(err)
                      if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                          console.log('当初用户拒绝，再次发起授权')
                          wx.openSetting({
                              success(settingdata) {
                                  console.log(settingdata)
                                  if (settingdata.authSetting['scope.writePhotosAlbum']) {
                                      console.log(
                                          '获取权限成功，给出再次点击图片保存到相册的提示。'
                                      )
                                  } else {
                                      console.log(
                                          '获取权限失败，给出不给权限就无法正常使用的提示'
                                      )
                                  }
                              },
                          })
                      }
                  },
                  complete(res) {
                      console.log(res)
                  },
              })
          },
      })
  },


    onReady: function () {

    },
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      console.log('getApp().globalData.statusBarHeight:', getApp().globalData.statusBarHeight)
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this);
      if (common.isLogin()) {
        this.getUserAndMallCard();
        this.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount();
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount();
          } else if (item && item.PageAsse == 101) {
            this.getNoticeFavoriteAndCheckinCount();
          } else if (item && item.PageAsse == 102) {
            this.getUserGiftPackage();
            this.getUserGiftPackageForMemerInfo();
          } else if (item && item.PageAsse == 103) {
            this.getMemberPlus();
          } else if (item && item.PageAsse == 108) {
            this.getDistribtutionSummary();
          } else if (item && item.Name == '豫园商城-小程序-个人中心勋章组件') {
             this.getMallExtentionConfig()
        	}
        })
      }
    },
    /**
    * 生命周期函数--监听页面卸载
    */
    onUnload: function () {
      this.setData({
        isFirstIn: true
      })
    },


    onHide: function () { },
    onLoad: function (options) {
      let id = options.id;
      initPageData.setPage(this);
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl();
      this.directMallGet()
      let loadPageData = {
        // MallID: getApp().globalData.mallId,
        PageType: 2,
        Platform: 11,
        AppId: getApp().globalData.appId
      }
      this.setData({
        loadPageData: loadPageData
      })
      this.loadPageData()
    },
    onReachBottom() {
      this.reachBottom();
    },
//跳转到优惠券
gotoMyCoupon: function () {
    let isLogin = this.data.isLogin;
    let myCouponUrl = getApp().globalData.domain + "a/coupon/" + getApp().globalData.mallId; //跳转链接
    if (isLogin) {
        common.goRoutePage(myCouponUrl);
    } else {
        common.goAuthPage(myCouponUrl);
    }
},
dispatchEvent(e) {
    const { eventname } = e.detail
    this[eventname]()
},
onPageScroll:function(e){ // 获取滚动条当前位置
    this.setData({
        scrollTop: e.scrollTop,
    })
},
  })
)
