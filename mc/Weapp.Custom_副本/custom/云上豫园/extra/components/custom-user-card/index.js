const common = require('../../../utils/common')
import { getUserAndMallCard, getMyCouponCount, getMallCardUpCondition } from '../../apis/user/index'
Component({
  behaviors: [],
  properties: {
    iscanvas: {
      type: Boolean,
      value: false,
    },
  },
  data: {
    isLogin: false,
    userInfo: null,
    couponCount: 0,
    wrapStyle: 'padding-top:' + (getApp().globalData.statusBarHeight + 44) + 'px;',
    isload: true,
    condition: null,
    jifen: getApp().globalData.jifen,
  },
  lifetimes: {
    attached() {
      this.setData({
        isLogin: common.isLogin(),
      })
      if (this.data.isLogin) {
        this.getUserAndMallCard()
        this.getMyCouponCount()
        this.getMallCardUpCondition()
      }
    },
    moved() {},
    detached() {},
  },
  methods: {
    async getUserAndMallCard() {
      const res = await getUserAndMallCard()
      if (res?.d) {
        res.d.Avatar = common.formatImgUrl(res.d.Avatar, 130, 130, 1, 100, '_raw')
        res.d.Mobile = common.mobileDimmed(res.d.Mobile)
        res.d.Mobile = res.d.Mobile.replace(/\+86 /g, '')
        res.d.Bonus = common.numSeparateFormat(res.d.Bonus)
        this.setData({
          userInfo: res.d,
        })
      }
    },
    async getMyCouponCount() {
      const res = await getMyCouponCount({ SearchType: 1 })
      if (res?.d) {
        this.setData({
          couponCount: res.d,
        })
      }
    },
    async getMallCardUpCondition() {
      const res = await getMallCardUpCondition()
      if (res?.d) {
        this.setData({
          isload: false,
        })
        let condition = res.d
        if (condition.gradeConditionList && condition.gradeConditionList.length > 0) {
          if (condition.gradeConditionList.length >= 2) {
            condition.gradeConditionList = condition.gradeConditionList.slice(0, 2)
          }
          var list = condition.gradeConditionList
          list.forEach(element => {
            element.conditionValue = Math.round(element.conditionValue)
          })
          condition.gradeConditionList = list
        }
        if (condition?.DeGradeCondition?.TotalAmountBonus) {
          condition.DeGradeCondition.TotalAmountBonus = Math.round(condition.DeGradeCondition.TotalAmountBonus)
        }
        this.setData({
          condition: condition,
        })
        if (condition.gradeConditionList && condition.gradeConditionList.length > 0) {
          console.log('condition.gradeConditionList', condition.gradeConditionList)
          this.drowCricle()
        }
      }
    },
    //循环循环绘制圆
    drowCricle: function() {
      var _this = this
      //循环绘制圆
      this.data.condition.gradeConditionList.forEach((ele, index) => {
        var id = 'canvasArc' + index
        // 绘制的圆弧度数
        var degrees = ele.progressRate
        var end = degrees / 360
        var endLinearGradient = -((2 * Math.PI) / 360) * degrees
        setTimeout(function() {
          _this.drawProgressbg(id, end, endLinearGradient)
        }, 100)
      })
    },
    drawProgressbg: function(id, end, endLinearGradient, reserveAngle = 90) {
      let reservePI = reserveAngle / 360
      const sumPI = 2 * Math.PI * (1 - reservePI) * end
      const endPI = reservePI * Math.PI + 2 * Math.PI
      const startPI = (reservePI + 0.5) * Math.PI + 2 * Math.PI
      // 页面渲染完成
      var cxt_arc = wx.createCanvasContext(id, this) //创建并返回绘图上下文context对象。
      var w, h
      wx.createSelectorQuery()
        .in(this)
        .select('.cir')
        .boundingClientRect(function(rect) {
          console.log(rect)
          w = rect.width / 2
          h = rect.height / 2

          //背景圆弧
          cxt_arc.setLineWidth(6)
          cxt_arc.setStrokeStyle('#DCD7D2')
          cxt_arc.setLineCap('round')
          cxt_arc.beginPath() //开始一个新的路径
          cxt_arc.arc(w, h, w - 6, startPI, endPI) //设置一个原点(w,h)，半径为100的圆的路径到当前路径
          cxt_arc.stroke() //对当前路径进行描边
          if (end) {
            var grd = cxt_arc.createLinearGradient(w, 2 * h, w * Math.cos(endLinearGradient) + w, w * Math.sin(endLinearGradient) + w)
            grd.addColorStop(0, '#BB8C58')
            grd.addColorStop(1, '#E5CAAC')
            cxt_arc.setLineWidth(6)
            cxt_arc.setStrokeStyle(grd)
            cxt_arc.setLineCap('round')
            cxt_arc.beginPath() //开始一个新的路径
            cxt_arc.arc(w, h, w - 6, startPI, startPI + sumPI)
            cxt_arc.stroke() //对当前路径进行描边
          }
          cxt_arc.draw()
        })
        .exec()
    },
    dispatchEvent(e) {
      const eventname = e.currentTarget.dataset.eventname
      this.triggerEvent('dispatchEvent', { eventname: eventname })
    },
  },
})
