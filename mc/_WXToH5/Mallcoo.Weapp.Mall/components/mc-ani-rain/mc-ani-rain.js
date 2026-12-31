// components/mc-ani-rain/mc-ani-rain.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    hasRain: {
      type: Boolean,
      value: true
    },
    hasWater: {
      type: Boolean,
      value: true
    },
    dropTotal: {
      type: Number,
      value: 150
    },
    dropDuration: {
      type: Number,
      value: 1.4    //传浮点类型
    } 
  },

  /**
   * 组件的初始数据
   */
  data: {
    raindrop:[]
  },

  /**
   * 组件的方法列表
   */
  methods: {
    startRain: function(){
      var increment = 0,raindrop = []

      while (increment < this.data.dropTotal) {
        var randoHundo = (Math.floor(Math.random() * (98 - 1 + 1) + 1)) //random 1-98
        var randoFiver = (Math.floor(Math.random() * (5 - 2 + 1) + 2))  //random 2-5
        increment += randoFiver

        var dropStyle = 'left: ' + increment + '%; bottom: ' + (randoFiver + randoFiver - 1 + 100) + '%; animation-delay: 0.' + randoHundo + 's; animation-duration: ' + this.data.dropDuration + randoHundo +'s'
        var stemStyle = 'animation-delay: 0.' + randoHundo + 's; animation-duration: ' + this.data.dropDuration + randoHundo + 's'
        var splatStyle = 'animation-delay: 0.' + randoHundo + 's; animation-duration:' + this.data.dropDuration + randoHundo + 's'

        raindrop.push({dropStyle,stemStyle,splatStyle})
      }

      this.setData({
        raindrop
      })
    },
  },

  ready: function(){
    this.startRain()
  }
})
