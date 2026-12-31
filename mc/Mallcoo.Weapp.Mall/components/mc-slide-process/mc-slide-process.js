var startPoint
// const min = 80
// const max = 294
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    currentProgress: {
      type: Number,
      value: 0,
      observer: function (newVal) {
        this.setCurrentProgress(newVal)
      }
    },
    maxProgress: {
      type: Number,
      value: 1,
    },
    canSlide: {
      type: Boolean,
      value: true,
    },
    //最大距离
    maxnum: {
      type: Number,
      value: 240,
    },
    minnum: {
      type: Number,
      value: 0,
    },
    //步数
    step: {
      type: Number,
      value: 3,
    },
    price: {
      type: Number,
      value: 0,
    },
    score: {
      type: Number,
      value: 0,
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    buttonLeft: 0,
    progress: 0,
    progressText: 0,
    stepNum: 0,
    setpN: 1
  },
  lifetimes: {
    attached: function() {
      // 在组件实例进入页面节点树时执行
      this.setData({
        progressText: parseInt(this.properties.currentProgress),
        buttonLeft: (this.properties.currentProgress * (this.properties.maxnum - this.properties.minnum)) / this.properties.maxProgress + this.properties.minnum,
        progress: parseInt((this.properties.currentProgress * (this.properties.maxnum - this.properties.minnum)) / this.properties.maxProgress),
      })
    },
    detached: function() {
      // 在组件实例被从页面节点树移除时执行
    },
  },
  /**
   * 组件的方法列表
   */
  methods: {
    buttonStart: function(e) {
      startPoint = e.touches[0]
    },
    buttonMove: function(e) {
      if (!this.properties.canSlide) {
        return
      }
      var endPoint = e.touches[e.touches.length - 1]
      var translateX = e.touches[0].clientX - startPoint.clientX //移动的位移

      startPoint = endPoint
      var buttonLeft = this.data.buttonLeft + translateX
      if (buttonLeft > this.properties.maxnum) {
        return
      }
      if (buttonLeft < this.properties.minnum) {
        return
      }
      let step = this.properties.step
      let piece = (this.properties.maxnum - this.properties.minnum)/(this.properties.maxProgress/step)
      console.log(this.data.buttonLeft, translateX, buttonLeft, step, piece)
      if (step > 1) {
        this.data.stepNum += translateX
        //let stepLimit = piece / 2 * this.data.setpN
        let stepLimit = piece/4 * this.data.setpN
        if (Math.abs(this.data.stepNum) >= stepLimit) {
          this.data.setpN = this.data.setpN + 1
          // this.data.stepNum = this.data.stepNum % piece == 0 ? this.data.stepNum : (parseInt(this.data.stepNum / piece) + 1) * piece
          let buttonLeft = this.data.buttonLeft + this.data.stepNum
          if (buttonLeft > this.properties.maxnum) {
            return
          }
          if (buttonLeft < this.properties.minnum) {
            return
          }
          buttonLeft = buttonLeft % piece == 0 ? buttonLeft: (parseInt(buttonLeft / piece) + (this.data.stepNum > 0 ? 1 : 0)) * piece
          let temp = ((buttonLeft - this.properties.minnum) / (this.properties.maxnum - this.properties.minnum)) * this.properties.maxProgress 
          let tempA = temp % step == 0 ? temp : (parseInt(temp / step) + 1) * step
          tempA = tempA > this.properties.maxProgress ? this.properties.maxProgress : tempA
          this.setData({
            buttonLeft: buttonLeft,
            progress: buttonLeft - this.properties.minnum,
            progressText: tempA,
          })
          this.data.stepNum = 0
          this.data.setpN = 1
          console.log('this.data.stepNum 2', this.data.stepNum, buttonLeft)
          return
        }
        console.log('this.data.stepNum 1', this.data.stepNum)
        return
      }
      let temp = ((buttonLeft - this.properties.minnum) / (this.properties.maxnum - this.properties.minnum)) * this.properties.maxProgress 
      let tempA = temp % step == 0 ? temp : (parseInt(temp / step) + 1) * step
      tempA = tempA > this.properties.maxProgress ? this.properties.maxProgress : tempA
      this.setData({
        buttonLeft: buttonLeft,
        progress: buttonLeft - this.properties.minnum,
        progressText: tempA,
      })
    },

    buttonEnd: function(e) {
      this.data.stepNum = 0
      this.data.setpN = 1
      const myEventDetail = {
        data: this.data.progressText
      } //detail对象，提供给事件监听函数
      const myEventOption = {} //触发事件的选项
      this.triggerEvent("ProgressEvent", myEventDetail,myEventOption);
    },

    /**
     * 获取分数
     */
    getScore() {
      return this.data.progressText
    },

    setCurrentProgress(progress) {
      this.setData({
        currentProgress: progress,
        progressText: parseInt(progress),
        buttonLeft: (progress * (this.properties.maxnum - this.properties.minnum)) / this.properties.maxProgress + this.properties.minnum,
        progress: parseInt((progress * (this.properties.maxnum - this.properties.minnum)) / this.properties.maxProgress),
      })
    },
  },
  ready: function () {
    this.setData({ jifen: getApp().globalData.jifen })
  },
})
