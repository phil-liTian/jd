// components/mc-notice/mc-notice.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    //滚动方向
    orientation: {
      type: String,
      value: 'left'
    },
    //滚动字体大小
    size: {
      type: Number,
      value: 28,
    },
    //滚动字体颜色
    color: {
      type: String,
      value: '#F5A623'
    },
    //滚动背景
    backgroundColor: {
      type: String,
      value: 'rgba(245,166,35,0.1)'
    },
    //滚动文案
    notice: {
      type: String,
      value: ''
    },
    //滚动每步时间
    interval: {
      type: Number,
      value: 220
    },
    //滚动每步频率
    marqueePace: {
      type: Number,
      value: 10
    },
    hideMessageIcon:{
    type: Boolean,
    value: false
    },
    
    //滚动类型，1 单文案循环，2 双文案循环
    marqueeType: {
      type: Number,
      value: 1
    },
    //开启双文案循环时第二个文案的左边距
    marqueeMargin: {
      type: Number,
      value: 32
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    marqueeDistance: 0,
    isJoin: false,
    textLength: 0,
    windowWidth: 0
  },

  /**
   * 组件的方法列表
   */
  methods: {
    closeMarqueen: function(){
      this.triggerEvent('closeMarqueen');
    },
    initMarquee: function(callback){
      let windowWidth = wx.getSystemInfoSync().windowWidth;
      wx.createSelectorQuery().in(this).select('.mc-marquee_text').boundingClientRect((rect) => {
        this.setData({
          windowWidth,
          textLength: rect.width
        })
        callback();
      }).exec()
    },
    //单循环滚动
    singleLoop: function(){
      //定时器
      var interval = setInterval(()=>{
        if(-this.data.marqueeDistance < this.data.textLength){
          this.setData({
            marqueeDistance: this.data.marqueeDistance - this.data.marqueePace
          })
        }else{
          clearInterval(interval);
          this.setData({
            marqueeDistance: this.data.windowWidth
          })
          this.singleLoop();
        }
      },this.data.interval);
    },
    //衔接循环滚动
    joinLoop: function () {
      if(this.data.textLength < this.data.windowWidth){
        this.setData({
          marqueeMargin: this.data.windowWidth - this.data.textLength
        })
      }

      //定时器
      var interval = setInterval(() => {
        if (-this.data.marqueeDistance < this.data.textLength) {
          this.setData({
            marqueeDistance: this.data.marqueeDistance - this.data.marqueePace,
            isJoin: this.data.textLength + this.data.marqueeDistance <= this.data.windowWidth + this.data.marqueeMargin
          })
        } else {
          if (-this.data.marqueeDistance - this.data.marqueeMargin >= 0) {   // 当第二条文字滚动到最左边
            clearInterval(interval);
            let startDistance = this.data.marqueeMargin - (-this.data.marqueeDistance - this.data.textLength);
            this.setData({
              marqueeDistance: startDistance // 直接重新滚动
            })
            this.joinLoop();
          }else{
            clearInterval(interval);
            this.setData({
              marqueeDistance: -this.data.windowWidth
            });
            this.joinLoop();
          }
        }
      }, this.data.interval);
    }

  },

  ready: function(){
    this.initMarquee(()=>{
      if (this.data.marqueeType == 1 || this.data.marqueeType == 5 ){
        //正常显示
      } else if (this.data.marqueeType == 2 ){
        this.joinLoop();
      } else if (this.data.marqueeType == 3 || this.data.marqueeType == 4){
        this.singleLoop();
      }
    });
  }
})
