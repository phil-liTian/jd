// components/mc-countdown/mc-countdown.js
var common = require("../../utils/common.js");

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    data:{
      type: JSON,
      value: null,
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    d:'0',
    h:'00',
    m:'00',
    s:'00',
  },
  title: '',//左侧文字
  leftTextStyle: {},// 左侧文字样式
  rightTextStyle: {}, //右侧文字样式
  /**
   * 组件的方法列表
   */
  methods: {
    countDown: function (end) {
      if (typeof end === 'String' || typeof end === 'string') {
        end = end.replace(/-/g, '/');
      }
      var endD = new Date(end);
      var now = +new Date();
      var leftTime = parseInt((endD - now) / 1000);
      leftTime = leftTime <= 0 ? 0 : leftTime;

      if (leftTime < 0) return;

      var d = parseInt(leftTime / 86400);
      var s = leftTime % 60;
      var m = parseInt(leftTime / 60 % 60);
      var h = parseInt(leftTime / 3600 % 24);

      // if (this.data.data.content1.Title && leftTime >= 86400) {
      //   h = h + 24 * d;
      // }
      if (leftTime >= 86400) {
        h = h + 24 * d;
      }
      var title = this.handleText(d, h, m, s)
      this.setData({
        d: d,
        h: common.formatNumber(h + ''),
        m: common.formatNumber(m + ''),
        s: common.formatNumber(s + ''),
        title: title
      });

      setTimeout(()=>{
        this.countDown(end);
      },1000)
    },
    handleText(d, h, m, s) {
      var str = ''
      var title = this.data.data.content1.Title
      if(title && title.indexOf('{day}') >= 0){
        var arr = this.data.data.content1.Title.split('{day}')
        if(d > 0){
          str = arr.join(d + '天')
        }else if(h > 0){
          str = arr.join(h + '小时')
        }else if(m > 0){
          str = arr.join(m + '分')
        }else{
          str = arr.join(s + '秒')
        }
      }else if(title){
        str = title
      }
      return str
    },
    handleFont() {
      var obj = this.data.data;
      var leftTextStyle = this.handleFontText(obj.block1.Styles.Title);
      var rightTextStyle = this.handleFontText(obj.block2.Styles.Title);
      this.setData({
        leftTextStyle: leftTextStyle,
        rightTextStyle: rightTextStyle
      })
    },
    handleFontText(str) {
      if(str.indexOf('px') > 0){
        var arr = str.split(';')
        arr[0] = 'font-size:' + arr[0].split(':')[1].replace(/px/g, "") * 2 + 'rpx'
        str = arr.join(';')
      }
      return str
    },
    gotoPage(e) {
      let url = e.currentTarget.dataset.url
      if(url){
        common.goAuthPage(url)
      }
    }
  },
  ready(){
    // this.setData({
    //   ['data.block1.Styles.Title']: common.formatPxToRpx(this.data.data.block1.Styles.Title),
    //   ['data.block2.Styles.Title']: common.formatPxToRpx(this.data.data.block1.Styles.Title)
    // })
    //处理字体
    this.handleFont()
    //倒计时
    this.countDown(this.data.data.content1.CountDownTime);
  }
})
