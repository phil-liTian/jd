// components/mc-siderlink/mc-siderlink.js
import common from '../../../utils/common.js';
let siderlink_x = 0;
let siderlink_y = 0;
let siderlink_isMove = false;

let siderlink_w = 0;
let siderlink_h = 0;
let shenmuApp_key="_shenmu_app"

//默认图片有上下留白，这里当做整体处理，不单独计算

Component({

  /**
   * 组件的初始数据
   */
  data: {
    _windowWidth: 0,
    _imgURL: '',
    _x: 0,
    _y: 0,
    _imgStyle: '',
    _damping: 1000, //180
  },

  /**
   * 组件的方法列表
   */
  methods: {
    _setSiderLinkPosition() {
      wx.getSystemInfo({
        success: (res) => {
          this.setData({
            _windowWidth: res.windowWidth,
            _x: res.windowWidth - siderlink_w / 2 - 24,
            _y: res.windowHeight * 0.9,
            _imgStyle: `width:${siderlink_w }rpx;height:${siderlink_h}rpx;`
          })
        }
      })
    },
    _siderChange(e) {
      siderlink_x = e.detail.x
      siderlink_y = e.detail.y;
    },
    _touchMove(e) {
      siderlink_isMove = true;
    },
    _touchEnd(e) {
      if (siderlink_isMove && siderlink_y < 64) {
        if ((siderlink_x + siderlink_w / 4) <= this.data._windowWidth / 2) {
          this.setData({
            _x: 24,
            _y: 64
          })
        } else {
          this.setData({
            _x: this.data._windowWidth - siderlink_w / 2 - 24,
            _y: 64
          })
        }
        siderlink_isMove = false;
      }
    },
    _imgLoad(e) {
      siderlink_w = e.detail.width;
      siderlink_h = e.detail.height;
      this._setSiderLinkPosition();
    },
    getMallExtentionConfig: function () {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'ShenMu_BackApp_config',
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function (res) {
          let arryconfig = JSON.parse(res.d.ConfigValue)
          let shenmuApp_value= common.getCookie(shenmuApp_key)
          console.log(arryconfig,shenmuApp_value)
          if(arryconfig.HasShow&&shenmuApp_value=="1"){
            _this.setData({
              _imgURL: arryconfig.ImgURL,
            })
          }
        }
      })
    },
    launchAppError:function(err){
        console.log("打开小程序报错：",err)
    }
  },

  ready() {
    let options = wx.getLaunchOptionsSync()
    console.log("options.scene:",options.scene)
    if (options.scene == 1069) {
        common.setCookie(shenmuApp_key,1)
    }else if([1001,1038,1089,1090,1131,1187].indexOf(options.scene)<0){
        common.setCookie(shenmuApp_key,0)
    }
    console.log("shenmuApp_key:",common.getCookie(shenmuApp_key))
    this.getMallExtentionConfig()
  }
})