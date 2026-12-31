// components/mc-star/mc-star.js
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    star: {
      type: Number,
      value: 0,
      observer: function (newVal, oldVal) {
        if (newVal !== oldVal) {
          console.log(newVal)
          this.setData({
            num: newVal,
          })
        }
      },
    },
    // 是否展示半颗星
    isHalfStar: {
      type: Boolean,
      value: true,
    },
    // 是否可以点击操作
    isCanBind: {
      type: Boolean,
      value: true,
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    num: 0,
    starList: [0, 2, 4, 6, 8],
  },

  /**
   * 组件的方法列表
   */
  methods: {
    handleClickStar: function (e) {
      var star = e.currentTarget.dataset.star
      if (this.data.num === 1 && star === 1) star = 0
      this.setData({
        num: star,
      })
      this.triggerEvent('getstar', { star: this.data.num })
    },
  },
})
