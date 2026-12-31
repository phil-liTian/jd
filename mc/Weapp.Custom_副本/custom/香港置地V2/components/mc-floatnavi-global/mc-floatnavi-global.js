const baseBehavior = require('../../utils/behavior/baseBehavior.js')
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js');
const _domain = `${getApp().globalData.domain}`;
var SystemInfo = wx.getSystemInfoSync()

Component({
  properties: {
    locateid: {
      type: Number,
      value: {},
      observer: function(newVal) {
        this.setData({
          locateid: newVal
        },()=>{
          this.fetchConfig();
        });
      },
    },
    ua_page: {
      type: String,
      value: '',
    },
    idx: {
      type: Number,
      value: 0,
    }
  },

  behaviors: [baseBehavior],
  
  data: {
    systemInfo: SystemInfo,
    isMoving: false,
    movex: 0,
    movey: 0,
    targetArea: parseInt(((SystemInfo.screenWidth)/750)*106),
    backgroundImage: '',
    link: '',
    timeStamp: 0,
    isShow: false,
    environment: ''
  },

  methods: {
    loadfuc: function() {
      this.setData({
        movex: this.data.systemInfo.safeArea.right-this.data.targetArea,
        movey: this.data.systemInfo.safeArea.bottom-100-this.data.targetArea
      })
    },
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    startMove(e) {
      this.setData({
        timeStamp: e.timeStamp
      })
    },
    endMove(e) {
      let _this = this
      if(e.timeStamp - this.data.timeStamp < 200) {
        common.saAddEventArg({
          eventarg: _this.properties.ua_page + '_114_' + _this.properties.idx,
          iconname: '浮标',
          iconurl: _this.data.backgroundImage,
          ua_type: '2'
        });
        common.goRoutePage(_this.data.link)
      }
    },
    moving(e) {
      let _targetArea = this.data.targetArea
      let _movex = e.changedTouches[0].clientX-_targetArea/2
      let _movey = e.changedTouches[0].clientY-_targetArea/2
      let safeArea = SystemInfo.safeArea
      if(_movex <= safeArea.left) {
        _movex = safeArea.left
      }
      if(_movex >= safeArea.right-_targetArea) {
        _movex = safeArea.right-_targetArea
      }
      if(_movey <= safeArea.top+44) {
        _movey = safeArea.top+44
      }
      if(_movey >= safeArea.bottom-44-_targetArea) {
        _movey = safeArea.bottom-44-_targetArea
      }
      this.setData({
        movex: _movex,
        movey: _movey
      })
    },
    stopTouchMove() {
      wx.stopPullDownRefresh()
      return false
    },
    fetchConfig() {
      let postData = {
        ShowEnvironment: 1,  // 1 首页; 2 团购； 3 优惠； 4 活动； 5 商户； 6 个人中心； 7停车场； 8 公共设施
        MallID: getApp().globalData.mallId,
        ShowLocation: this.data.locateid,     // 1 微信；2 H5；4 支付宝
      }
      common.invokeAPI(api.ApiRootUrl_Content + 'AdsBuoy/AdsBuoyShow', postData, {
        successCallback: (res) => {
          if(res.m==1 && !common.isNullOrEmpty(res.d)){
            let result = res.d
            result.Img = common.formatImgUrl(result.Img, 106, 106, 1, 100, '_raw');
            this.setData({
              backgroundImage:result.Img,
              link:result.Url,
              isShow: true,
            });
          }
        },
        errorCallback: (res)=> {
          //没有数据返回说明没有配置浮标
          this.setData({
            isShow: false
          });
        }
      })
    },
  },
  lifetimes: {
    ready() {
      this.loadfuc();
    },
  },
})
