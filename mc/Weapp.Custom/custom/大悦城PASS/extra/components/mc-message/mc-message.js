// components/mc-head/mc-head.js
const app = getApp()
const common = require('../../../utils/common.js')
Component({

  properties: {
    //标题
    data: {
      type: Object,
      value: {},
      observer: function (val) {
        console.log(val)
        var currentDate = new Date();
        currentDate.setDate(currentDate.getDate() + val.ExpireByDay-1);
        var futureDate = currentDate.toISOString().split("T")[0] + ' 23:59:59';
        let css = val.Attributes[0]
        this.setData({
          isFillet: val.IsFillet,
          isStroke: val.IsStroke,
          tempBgColor: val.TempBgColor ? `background-color:${val.TempBgColor}` : null,
          url: val.Url,
          expireByDay: val.ExpireByDay,
          marginCSS: `${css.Name}:${css.Value}`,
          dayValue: futureDate
        })
      }
    },
  },

  data: {
    number: 0,
    isFillet: false,
    isStroke: false,
    tempBgColor: '',
    url: '',
    expireByDay: 0,
    marginCSS: '',
    moveX: 0,
  },

  methods: {
    //获取数据
    getUserAtExpireCount() {
      let that = this
      let data = {
        MallID: getApp().globalData.mallId,
        OverdueTimeEnd: this.data.dayValue,
      }
      common.invokeAPI(getApp().globalData.domain + 'a/coupon/api/MyCoupon/GetUserAtExpireCount', data, {
        successCallback(res) {
          if (res.m == 1) {
            that.setData({
              number: res.d
            })
            let str = `${that.data.expireByDay}${that.data.number}`
            if(str.length > 10) {
              that.startMarquee()
            }
          }
        }
      })
    },
    startMarquee() {
      var interval = setInterval(()=>{
        let moveX = this.data.moveX
        if(moveX > -100){
          this.setData({
            moveX: moveX - 0.2
          })
        }else{
          clearInterval(interval);
          this.setData({
            moveX: 0
          })
          this.startMarquee();
        }
      },50);
    },
    //跳转链接
    gotoUrl() {
      if (this.data.url) {
        common.goRoutePage(this.data.url)
      }
    },
  },
  lifetimes: {
    ready() {
      this.getUserAtExpireCount()
    }
  }
})