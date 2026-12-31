const common = require('../../../utils/common.js');
const initPageData = require('../../../extra/initPageData.js');
const master = require('../../../utils/app/master.js')
// const getOpenId = require("../../../utils/auth/getOpenId");

const app = getApp()
var selectMallId = 0

Page(
  master.build({
    
    data: {
      isFirstIn: true, //是否首次进入
      pageJson: [],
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
      loadPageData:{},
      setListInterval:'',
      qrCodeShowLoading: false,
      isShowDistributionInfo:false,
      mallList: [],//商场列表
    },

    onReady: function () { 
      
    },
    onShow: function () {

      let c_mid = common.getCookie('c_selectMallId')
      if (!common.isNullOrEmpty(c_mid)) {
        selectMallId = c_mid        
      }
      let cancelSM = common.getCookie('cancelSelectMallId')
      if (!common.isNullOrEmpty(cancelSM)) {
        selectMallId = cancelSM
      }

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
          }else if (item && item.PageAsse == 108) {
            this.getDistribtutionSummary();
          }
        })
      }
      wx.onAppShow((result) => {
        console.log('wx.onAppShow——Ticket：')
        console.log(result)
      })
    },
     /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        isFirstIn: true
      })
      clearInterval(this.data.setListInterval);
    },
    onHide: function () {
      clearInterval(this.data.setListInterval);
    },
    onLoad: function (options) {
      let id = options.id;
      initPageData.setPage(this);
      this.pageUrl = getApp().globalData.homePageUrl
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl();
      this.directMallGet()
      let loadPageData = {
        PageType: 1,
        Platform:11,
        AppId: getApp().globalData.appId
      }
      this.setData({
        loadPageData: loadPageData
      })
      this.loadPageData()
      this.getMallExtentionConfig()
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(this.domain + 'a/home/' + getApp().globalData.mallId),
      }
    },
    onReachBottom() {
      this.reachBottom();
    },
       //获取mall名称
       getMallName: function() {
        var that = this
        let postData = {
          ID: app.globalData.mallId,
        }
        common.invokeAPI(app.globalData.domain + 'api/home/Mall/Get', postData, {
          successCallback(res) {
            if (res.d) {
              let pageJson = that.data.pageJson
              if (pageJson) {
                let d = pageJson.find(item => {
                  return item && item.Name === '银泰小程序首页定制头部'
                })
                if (d) {
                  d.MallName = res.d.Name
                  that.setData({ pageJson: pageJson })
                }
              }
            }
          },
          errorCallback(err) {},
        })
      },
      //获取MallList
      getMallList: function() {
        var that = this
        let postData = {
          MallID: app.globalData.mallId,
          ConfigKey: 'YTC_Home_MallList',
        }
        common.invokeAPI(app.globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
          successCallback(res) {
            if (res.d) {
              var ConfigValue = res.d.ConfigValue
              if (ConfigValue != null) {
                var mallList = JSON.parse(ConfigValue)

                let citysModel = mallList.citys
                //银泰定位
                that.getLocation(citysModel);

                let pageJson = that.data.pageJson
                if (pageJson) {
                  let d = pageJson.find(item => {
                    return item && item.Name === '银泰小程序首页定制头部'
                  })
                  if (d) {
                    d.MallCount = mallList.count
                    that.setData({ pageJson: pageJson })
                  }
                }
              }
            }
          },
          errorCallback(err) {},
        })
      },
      getMallExtentionConfig: function() {
        let that = this
        return
        let postData = {
          MallID: getApp().globalData.mallId,
          ConfigKey: 'YTC_Home_MallList',
        }
        common.invokeAPI(this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
          successCallback: function(res) {
            let mallList = JSON.parse(res.d.ConfigValue)
            let configValue = mallList.citys
  
            //银泰定位
            that.getLocation(configValue);
          },
          errorCallback: function(res) {},
        })
      },
  
  })
)
