const common = require("../../utils/common.js");
const baseBehavior = require('../../utils/behavior/baseBehavior.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    recommendData: {
      type: Object
    },
    customStyle: {
      type: String,
      value: '',
      observer: function (val) {
        this.setData({
          _customStyle: val
        })
      }
    },
    imgCustomStyle: {
      type: String,
      value: '',
      observer: function (val) {
        this.setData({
          _imgcustomStyle: val
        })
      }
    },
    bgImgCustomStyle: {
      type: String,
      value: '',
      observer: function (val) {
        this.setData({
          _bgImgCustomStyle: val
        })
      }
    },
    customStyleType: {
      type: String,
      value: '',
      observer: function (val) {
        this.setData({
          _customStyleType: val
        })
      }
    },
    imgUrl: {
      type: String,
      value: '',
      observer: function (val) {
        this.setData({
          _imgUrl: val
        })
      }
    },
    imgName: {
      type: String,
      value: '',
      observer: function (val) {
        this.setData({
          _imgName: val
        })
      }
    },
    imgUrlList: {
      type: Array,
      value: '',
      observer: function (val) {
        this.setData({
          _imgUrlList: val
        })
      }
    },
    //单独推荐位多图数据
    imgList: {
      type: Array,
      value: '',
      observer: function (val) {
        this.setData({
          _imgList: val
        })
      }
    },
    linkUrl: {
      type: String,
      value: '',
      observer: function (val) {
        this.setData({
          _linkUrl: val
        })
      }
    },
    needReLaunch: {
      type: Boolean,
      value: false,
      observer: function (val) {
        this.setData({
          _needReLaunch: val
        })
      }
    },
    wechatAdID: {
      type: String,
      value: '',
      observer: function (val) {

        this.setData({
          _wechatAdID: val
        })
      }
    },
    WechatAdType: {
      type: String | Number,
      value: '',
      observer: function (val) {

        this.setData({
          _WechatAdType: val
        })
      }
    },
  },

  /**
   * 组件混入
   */
   behaviors: [baseBehavior],

  /**
   * 组件的初始数据
   */
  data: {
    _customStyle: '', //外部自定义样式（用于设置边距）
    _imgcustomStyle: '', //外部自定义图片样式
    _bgImgCustomStyle: '', //图片框架样式
    _customStyleType: '', //单图展示样式 'bgImg' 以背景图的形式
    _imgUrl: '', //图片url
    _imgList:[], //单独推荐位多图
    _imgName: '', //图片名称
    _imgUrlList: '',
    _linkUrl: '', //推荐位链接
    _needReLaunch: false, //跳转是否需要ReLaunch
    _indicatorDots: false,//是否显示点
    _autoplay: true,//是否自动轮播
    currentIndex: 0,
    _wechatAdID: '',//微信广告id
    _WechatAdType: '',
    showWxad: true
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url, this.data._needReLaunch ? 'reLaunch' : 'navigateTo')
      }
    },
    mcwxSwiperChage: function (e) {
      this.setData({
        currentIndex: e.detail.current
      })
    },
    wxadLoadError: function(e) {
      console.log(e)
      this.setData({
        showWxad: false
      })
    },
    wxadLoad: function(e) {
      console.log(e)
      this.setData({
        showWxad: true
      })
    },
  }
})
