import styleBehavior from '../../behavirs/style'


Component({
  behaviors: [styleBehavior],
  data: { isShow: false },
  methods: {
    close () {
      this.setData({
        isShow: false,
      })
    },
  },
  observers: {
    isShow (value) {
      this.triggerEvent('changeShow',value )
    },
  },
  ready () {
    this.setData({
      // isShow: true,
    })
  },
})