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

      if (leftTime <= 0) return;

      var d = parseInt(leftTime / 86400);
      var s = leftTime % 60;
      var m = parseInt(leftTime / 60 % 60);
      var h = parseInt(leftTime / 3600 % 24);

      if (this.data.data.content1.Title && leftTime >= 86400) {
        h = h + 24 * d;
      }

      this.setData({
        d: d,
        h: common.formatNumber(h + ''),
        m: common.formatNumber(m + ''),
        s: common.formatNumber(s + '')
      });

      setTimeout(()=>{
        this.countDown(end);
      },1000)
    },
  },
  ready(){
    this.setData({
      ['data.block1.Styles.Title']: common.formatPxToRpx(this.data.data.block1.Styles.Title)
    })
    this.countDown(this.data.data.content1.CountDownTime);
  }
})
