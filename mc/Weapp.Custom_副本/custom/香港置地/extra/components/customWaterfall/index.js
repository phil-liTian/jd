Component({
  properties: {
    type: {
      type: [Number, String],
      value: '',
    },
  },
  data: {},
  methods: {
    // 加载更多
    loadMore () {
      this.selectComponent(`#waterfall-list-${this.data.type}`).loadMore()
    },
  },
})
