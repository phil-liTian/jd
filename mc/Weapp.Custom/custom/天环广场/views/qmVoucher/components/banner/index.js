import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    list: {
      type: Array,
    },
  },
  data: {
    current: 0,
  },
  methods: {
    changeHandler (e) {
      this.setData({
        current: e.detail.current,
      })
    },
    changeIndex ({currentTarget: {dataset: {type}}}) {
      const num = type === 'plus' ? 1: -1
      this.setData({
        current: this.data.current + num,
      })
    },
  },
})
