// components/mc-siderlink/mc-siderlink.js
import common from '../../../../utils/common.js';
let siderlink_x = 0;
let siderlink_y = 0;
let siderlink_isMove = false;

let siderlink_w = 0;
let siderlink_h = 0;

//默认图片有上下留白，这里当做整体处理，不单独计算

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    //图片地址
    imgUrl: {
      type: String,
      value: '',
      observer: function(val) {
        this.setData({
          _imgURL: val
        })
      }
    },
    //链接
    linkUrl: {
      type: String,
      value: '',
      observer: function(val) {
        this.formatNavigateUrl(val);
        // this.setData({
        //   _linkURL: val
        // })
      }
    },
    //距离底部的距离
    bottom: {
      type: Number,
      value: 0,
      observer: function(val) {
        if (!isNaN(val)) {
          console.log(val)
          this.setData({
            _bottom: val
          })
        }
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _windowWidth: 0,
    _linkURL: '',
    _imgURL: '',
    _bottom: 75,
    _isHidden: true,
    _x: 0,
    _y: 0,
    _imgStyle: '',
    _damping: 1000, //180
    appId: "",
    path: "",
    params: "",
    isMiniProgramLink: true,
    isshow:true
  },

  /**
   * 组件的方法列表
   */
  methods: {
    formatNavigateUrl: function(url) {
      if(url.indexOf('navigateToMiniProgram') != -1){
        var index = url.indexOf('?');
        if (index > -1) {
          url = url.substring(index + 1);
        }
        var data = common.queryStringToObj(url);
        this.setData({
          appId: data.appId,
          path: decodeURIComponent(data.path),
          params: decodeURIComponent(data.params),
          isMiniProgramLink: true,
        });
      }else{
        this.setData({
          isMiniProgramLink: false,
          _linkURL: url,
        })
      }
    },
    gotoPage: function(e) {
      common.goRoutePage(e.currentTarget.dataset.url);
    },
    _setSiderLinkPosition() {
      wx.getSystemInfo({
        success: (res) => {
          this.setData({
            _windowWidth: res.windowWidth,
            _x: res.windowWidth - siderlink_w / 2-10,
            _y: res.windowHeight - this.data._bottom - siderlink_h / 2,
            _imgStyle: `width:${siderlink_w / 2}px;height:${siderlink_h / 2}px;`
          })
        }
      })
    },
    _siderChange(e) {
      if (e.detail.y == this.data._y) {
        this.setData({
          _isHidden: false
        })
      }
      siderlink_x = e.detail.x
      siderlink_y = e.detail.y;
    },
    _touchMove(e) {
      siderlink_isMove = true;
    },
    _touchEnd(e) {
      if (siderlink_isMove) {
        if ((siderlink_x + siderlink_w / 4) <= this.data._windowWidth / 2) {
          this.setData({
            _x: 0,
            _y: siderlink_y
          })
        } else {
          this.setData({
            _x: this.data._windowWidth - siderlink_w / 2 -10,
            _y: siderlink_y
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
    //关闭
    _closetap(){
      this.setData({
        isshow:false
      })
    }
  },

  ready() {}
})