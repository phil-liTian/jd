// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
const add_mini_cookie = '_add_mini'

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    showMiniTip: false,
    top: getApp().globalData.statusBarHeight,
    obj: {},
    proList: [],
    d: '00',
    h: '00',
    m: '00',
    s: '00',
    status: ''
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getList() {
      let data = {
        MallID: getApp().globalData.mallId,
        ComponentCode: '新天地-小程序-首页-秒杀组件'
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/xtd/GetXTDComponents', data, {
        successCallback(res) {
          let data = JSON.parse(res.d.ComponentContent)
          data.backgroundImg = common.formatImgUrl(data.backgroundImg, 750, 270, 1, 80, '_raw')
          that.getData(data)
          that.handleTime(data)
          that.setData({
            obj: data
          })
        },
        errorCallback(res) {
          // wx.showToast({
          //   icon: 'none',
          //   duration: 2000,
          //   title: res.e ? res.e : res.errMsg,
          // })
        }
      })
    },
    handleTime(data) {
      this.dateNow = new Date(data.CurrentTime.replace(/\-/g, '/')).getTime()
      this.startTime = new Date(data.startTime.replace(/\-/g, '/')).getTime()
      this.endTime = new Date(data.endTime.replace(/\-/g, '/')).getTime()
      // 是否开始
      if( this.startTime <= this.dateNow && this.endTime > this.dateNow) {
        this.data.status = 'begin'
        this.setData({
          status: 'begin'
        })
        // this.countDown(data.endTime, new Date())
        this.countDown(parseInt((this.endTime - this.dateNow) / 1000))
      }else if(this.startTime > this.dateNow) {
        this.data.status = 'unbegin'
        this.setData({
          status: 'unbegin'
        })
        this.countDown(parseInt((this.startTime - this.dateNow) / 1000))
      }else {
        this.data.status = 'end'
        this.setData({
          status: 'end'
        })
      }
    },
    getData(obj) {
      if(!(obj.contentList.length > 0)) return
      let data = {
        TuanIDList: obj.contentList
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/custom/xtd/GetTuanListByIds', data, {
        successCallback(res) {
          if(res.d.Tuans.length > 0) {
            var arr = obj.contentList.map(dataItem => {
              let data = res.d.Tuans.find(item => {
                item.BigImage = common.formatImgUrl(item.BigImage, 120, 120, 1, 80, '_raw')
                item.url = getApp().globalData.domain + "a/tuan/" + getApp().globalData.mallId + "/tuan/detail?tid=" + item.ID; //跳转链接
                return item.ID == dataItem
              })
              return data
            })
            console.log(arr, obj.contentList)
            that.setData({
              proList: arr
            })
          }
        },
        errorCallback(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      })
    },
    change(e) {
      console.log(e)
    },
    //只接受时间段
    countDown(leftTime) {
      // leftTime = leftTime <= 0 ? 0 : leftTime;
      if(leftTime < 0) return
      if (leftTime == 0 && this.data.status == 'begin') {
        this.data.status = 'end'
        this.setData({
          status: 'end'
        })
      }else if(leftTime == 0 && this.data.status == 'unbegin') {
        this.data.status = 'begin'
        this.setData({
          status: 'begin'
        })
        this.countDown(parseInt((this.endTime - this.startTime) / 1000))
        return
      }
      var d = parseInt(leftTime / 86400);
      var s = leftTime % 60;
      var m = parseInt(leftTime / 60 % 60);
      var h = parseInt(leftTime / 3600 % 24);

      if (leftTime >= 86400) {
        h = h + 24 * d;
      }
      this.setData({
        d: d,
        h: common.formatNumber(h + ''),
        m: common.formatNumber(m + ''),
        s: common.formatNumber(s + '')
      });
      setTimeout(()=>{
        leftTime--
        this.countDown(leftTime);
      },1000)
    },
    //这边代理方法供全局的动作埋点使用
    tapProxy: function (e) {
      if (e.currentTarget.dataset.eventargs) {
        try {
          common.saAddEventArg(e.currentTarget.dataset.eventargs);
        } catch (ex) { }
      }
      var tap = e.currentTarget.dataset.tap;
      this[tap].call(this, e);
    }
  //   countDown: function (end) {
  //     if (typeof end === 'String' || typeof end === 'string') {
  //       end = end.replace(/-/g, '/');
  //     }
  //     var endD = new Date(end);
  //     var now = +new Date();
  //     var leftTime = parseInt((endD - now) / 1000);
  //     leftTime = leftTime <= 0 ? 0 : leftTime;

  //     if (leftTime <= 0 && this.data.status == 'begin') {
  //       this.setText('end')
  //       return;
  //     }else if(leftTime <= 0 && this.data.status == 'unbegin') {
  //       this.countDown(this.data.obj.endTime)
  //       this.setText('begin')
  //     }

  //     var d = parseInt(leftTime / 86400);
  //     var s = leftTime % 60;
  //     var m = parseInt(leftTime / 60 % 60);
  //     var h = parseInt(leftTime / 3600 % 24);

  //     if (leftTime >= 86400) {
  //       h = h + 24 * d;
  //     }
  //     this.setData({
  //       d: d,
  //       h: common.formatNumber(h + ''),
  //       m: common.formatNumber(m + ''),
  //       s: common.formatNumber(s + '')
  //     });

  //     setTimeout(()=>{
  //       this.countDown(end);
  //     },1000)
  //   }
  },
    
  

  ready() {
    this.getList()
  },
})
