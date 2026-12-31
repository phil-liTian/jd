import commonBehavior from '../commonBehavior'

Component({
  behaviors: [commonBehavior],
  properties: {
    list: {
      type: Array,
      value: [],
      observer () {
        this.renderList()
      },
    },
    detailUrl: {
      type: String,
      value: '',
    },
  },
  data: {
    leftList: [],
    rightList: [],
  },
  methods: {
    renderList () {
      const { list } = this.data
      const left = []
      const right = []
      list.forEach(item => {
        if (left.length <= right.length) {
          left.push(item)
        } else {
          right.push(item)
        }
      })
      this.setData({ leftList: left, rightList: right })
    },
  },
})
