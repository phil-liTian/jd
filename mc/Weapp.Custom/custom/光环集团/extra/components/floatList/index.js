import commonBehavior from '../commonBehavior'

Component({
  behaviors: [commonBehavior],
  options: {
    multipleSlots: true,
  },
  properties: {
    bottom: {
      type: Number,
    },
    list: {
      type: Array,
      observer: 'setList',
      
    },
  },

  data: {
    localList: [],
  },

  methods: {
    setList () {
      const {bottom, list} = this.data
      const {screenHeight, safeArea: {right}} = wx.getSystemInfoSync()
      const count = list.length
      const top = bottom ? screenHeight - bottom - 54 * count : null
      this.setData({
        localList: list.slice(0, 3).map((n, index) => ({
          ...n,
          x: right - 48 - 6,
          y: top ? top + index * 54 : (screenHeight - 48 * count) / 2 + index * 48,
        })),
      })
    },
  },
})
