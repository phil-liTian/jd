// components/mc-siderlink/mc-siderlink.js
import common from '../../../utils/common.js';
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
    _windowHeight: 0,
    _imgURL: '',
    _bottom: 185,
    _x: 0,
    _y: 0,
    _imgStyle: '',
    _damping: 1000, //180
    appId: "",
    path: "",
    params: "",
    showall:false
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
          params: decodeURIComponent(data.params)
        });
      }
    },
    _setSiderLinkPosition() {
      wx.getSystemInfo({
        success: (res) => {
          this.setData({
            _windowWidth: res.windowWidth,
            _windowHeight:res.windowHeight,
            _x: res.windowWidth,
            _y: res.windowHeight*0.8,
            _imgStyle: `width:${siderlink_w }rpx;height:${siderlink_h}rpx;`
          })
        }
      })
    },
    _siderChange(e) {
      siderlink_x = e.detail.x;
      siderlink_y = e.detail.y;
    },
    _touchMove(e) {
      siderlink_isMove = true;
    },
    _touchEnd(e) {
      if (siderlink_isMove) {
        let mh=0;
        let mw=0;
      if(siderlink_y>this.data._windowHeight*0.8||siderlink_y<this.data._windowHeight*0.2){
        if(siderlink_y-this.data._windowHeight*0.8>0){
          mh=this.data._windowHeight;
          mw=siderlink_x;
        }else{
          mw=siderlink_x;
          mh=80;
        }
      }else if(siderlink_x>= this.data._windowWidth/2)  {
        mw=this.data._windowWidth;
        mh=siderlink_y;
    }else{
      mw=0;
      mh=siderlink_y;
    }
    this.setData({
      _x: mw,
      _y: mh
    })

        // if ((siderlink_x + siderlink_w / 4) <= this.data._windowWidth / 2) {
        //   this.setData({
        //     _x: 0,
        //     _y: siderlink_y
        //   })
        // } else {
        //   this.setData({
        //     _x: this.data._windowWidth - siderlink_w / 2,
        //     _y: siderlink_y
        //   })
        // }
        siderlink_isMove = false;
      }
    },
    _imgLoad(e) {
      siderlink_w = e.detail.width;
      siderlink_h = e.detail.height;
      this._setSiderLinkPosition();
    },
    imgclick(){   
      var gotoUrl = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/conversation/index';
      common.goRoutePage(gotoUrl);
    }
  },

  ready() {
    this.setData({
      _imgURL:"https://i1.mallcoo.cn/sp_mall/6ct91070-3332-40b4-96d1-12ce67ac0356.png?next="+Math.random(),
      backAppid:"12333213"
    })
  }
})