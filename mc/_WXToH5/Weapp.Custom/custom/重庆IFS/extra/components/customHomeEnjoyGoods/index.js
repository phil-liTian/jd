import commonBehavior from '../commonBehavior'
Component({
  behaviors: [commonBehavior],
  options: {
    multipleSlots: true,
  },
  externalClasses: ['list-class', 'container-class'],
  /**
   * 组件的属性列表
   */
  properties: {
    list: {
      type: Array,
      value: [],
    },
    autoPlay: {
      type: Number,
      value: 0,
    },
  },
  ready () {
    const { domain, mallId } = getApp().globalData
    this.setData({
      url: `${domain}a/hui/${mallId}/promotion/detail?id=`,
      listUrl: `${domain}a/hui/${mallId}/promotion/index?t=2`,
    })
  },
  data: {
    localCurrent: 0,
    current: 0,
  },

  pageLifetimes: {},
  /**
     * 组件的初始数据
    data: {

    },

    /**
     * 组件的方法列表
     */
  methods: {
    changeHandler (e) {
      this.setData({
        localCurrent: e.detail.current,
      })
    },
    currentSet (e) {
      const { type } = e.currentTarget.dataset
      this.setData({
        current: this.data.localCurrent + (type === 'plus' ? 1 : -1),
      })
    },
  },
})
