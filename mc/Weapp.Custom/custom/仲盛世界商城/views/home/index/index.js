const common = require('../../../utils/common.js')
const initPageData = require('../../../utils/page/initPageData.js')
const master = require('../../../utils/app/master.js')
import { getZssjHomeConfig } from '../../../extra/apis/config'
Page(
  master.build({
    
    data: {
      ...(function () {
        const { statusBarHeight } = getApp().globalData
        return {
          navbarHeight: statusBarHeight + 44,
        }
      })(),
      isFirstIn: true, //是否首次进入
      ua_page:'home',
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
      IsGrayTheme: '',
      //微信模板消息数据配置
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
      pageKey: 'home',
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
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this);
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl();

      if (common.isLogin()) {
        this.getUserAndMallCard();
        this.renderLoginTemps(this.data.renderData)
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
      this.pageUrl = getApp().globalData.homePageUrl
      initPageData.setPage(this);
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl();
      let loadPageData = {
        PageType: 1,
        Platform:11,
        AppId: getApp().globalData.appId
      }
      this.setData({
        loadPageData: loadPageData
      })
      this.loadPageData(this.getCustomTabNavData)
    },
    onShareAppMessage: function () {
      return {
        path: common.getShareUrl(this.domain + 'a/home/' + getApp().globalData.mallId),
      }
    },
    onReachBottom() {
      this.reachBottom();
    },
    // 重写下拉刷新：基类 onPullDownRefresh 的 loadPageData 回调未刷新 customTabNav，
    // 导致 pageJson 重设后 tabs 丢失、组件因 wx:if 隐藏，此处补充 getCustomTabNavData
    onPullDownRefresh: function (check) {
      this.loadPageData(() => {
        wx.stopPullDownRefresh({
          complete: () => {
            if (check) {
              try {
                this.selectComponent('#mcPopAd').setSetting()
                this.selectComponent('#mcPopAd').maskADClose()
              } catch (e) {}
            }
            try {
              this.selectComponent('#mcPopAd').check(check)
              this.selectComponent('#mcFloatAd').check(check)
            } catch (e) {}
          },
        })
        // loadPageData 已重设 pageJson（无 tabs），需重新拉取配置并挂载 tabs + initel
        this.getCustomTabNavData()
      })
    },
    onPageScroll(e) {
      try {
        this.selectComponent('#customTabNav').handleScroll(e)
      } catch (e) {
        // console.log('获取customTabNav失败')
      }
    },
    getCustomTabNavData () {
      getZssjHomeConfig().then(cfg => {
        const cfgTabs = cfg && cfg['tabs']
        let tabs = []
        console.log(cfgTabs)
        if (Array.isArray(cfgTabs) && cfgTabs.length > 0) {
          tabs = cfgTabs
        }
        if (tabs.length === 0) {
          console.warn('后台未配置 tabs,组件无内容')
          return
        }
        const defaultConfig = [
          {
            categoryId: 1,
            categoryName: '商场活动',
            categoryEnglishName: 'Activity',
          },
          {
            categoryId: 2,
            categoryName: '积分换礼',
            categoryEnglishName: 'Points',
          },
          {
            categoryId: 3,
            categoryName: '优惠',
            categoryEnglishName: 'Discount',
          },
          {
            categoryId: 4,
            categoryName: '团购',
            categoryEnglishName: 'Group Buy',
          },
        ]

        const result = tabs.map((item, index) => {
          return {
            tabIndex: index,
            categoryId: item.id,
            categoryName: item.label,
            categoryEnglishName:
              item.enLabel ||
              defaultConfig.find(
                item2 => item2.categoryId === item.id
              )?.categoryEnglishName ||
              '',
            Photo: item.photo && !item.photo.includes('noimage') ?
              common.formatImgUrl(item.photo, 750, 200, 1, 80, 'jpg') :
              '',
          }
        })

        this.data.pageJson.forEach(f => {
          if(f?.PageAsse) {
            if(f.PageAsse === 13) {
              f.tabs = result
            }
            // 商场活动
            if(f.PageAsse === 15) {
              const tabItem = result.find(i => i.categoryId === 1)
              tabItem.url = `${this.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=1`
              f.tabItem = tabItem
            }
            // 积分换礼
            if(f.PageAsse === 17) {
              const tabItem = result.find(i => i.categoryId === 2)
              tabItem.url = `${this.domain}a/gift/${getApp().globalData.mallId}/list`
              f.tabItem = tabItem
            }
            // 优惠
            if(f.PageAsse === 16) {
              const tabItem = result.find(i => i.categoryId === 3)
              tabItem.url = `${this.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=2`
              f.tabItem = tabItem
            }
            // 团购
            if(f.PageAsse === 21) {
              const tabItem = result.find(i => i.categoryId === 4)
              tabItem.url = `${this.domain}a/tuan/${getApp().globalData.mallId}/tuan/index`
              f.tabItem = tabItem
            }
          }
          
        })
        this.setData({
          pageJson: this.data.pageJson
        })
        const _this = this
        this.selectComponent('#customTabNav').initel(_this)
      console.log(this.data.pageJson)

      }).catch(err => {
        console.warn('[activity] tabs 配置读取失败,组件无内容', err)
      })
    },
  })
)