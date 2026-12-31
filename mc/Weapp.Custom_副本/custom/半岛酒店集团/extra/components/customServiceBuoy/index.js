// components/mc-head/mc-head.js
import commonBehavior from '../commonBehavior'
var startPoint
Component({
  behaviors: [commonBehavior],
  properties: {},

  data: {
    buttonTop: getApp().globalData.windowHeight * 0.5,
  },
  ready() { },
  methods: {
    stopTouchMove: function () {
      return
    },
    buttonStart: function (e) {
      startPoint = e.touches[0]
    },
    buttonMove: function (e) {
      var endPoint = e.touches[e.touches.length - 1]
      var translateY = endPoint.clientY - startPoint.clientY
      startPoint = endPoint
      var buttonTop = this.data.buttonTop + translateY

      if (buttonTop <= 90) {
        buttonTop = 90
      }
      if (buttonTop + 63 >= getApp().globalData.windowHeight) {
        buttonTop = getApp().globalData.windowHeight - 63
      }
      this.setData({
        buttonTop: buttonTop,
      })
    },
  },
})
