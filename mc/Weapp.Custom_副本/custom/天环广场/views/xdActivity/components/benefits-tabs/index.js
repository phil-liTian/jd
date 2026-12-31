Component({
  properties: {
    activityContent: {
      type: Array,
      value: [],
    },
    currentIndex: {
      type: Number,
      value: 0,
    },
  },

  data: {
    indicatorPosition: 0,
    indicatorWidth: 0,
  },

  lifetimes: {
    attached () {
      this.updateIndicator()
    },
  },

  observers: {
    'currentIndex': function () {
      this.updateIndicator()
    },
  },

  methods: {
    handleTabClick (e) {
      const index = e.currentTarget.dataset.index
      if (index !== this.data.currentIndex) {
        this.setData({
          currentIndex: index,
        })
        this.triggerEvent('change', { index })
      }
    },

    updateIndicator () {
      const query = this.createSelectorQuery()
      query.select('.benefits-tabs-content').boundingClientRect()
      query.selectAll('.benefit-tab').boundingClientRect()
      query.exec((res) => {
        if (res[0] && res[1] && res[1][this.data.currentIndex]) {
          const containerRect = res[0]
          const tabRect = res[1][this.data.currentIndex]
          
          this.setData({
            indicatorPosition: tabRect.left - containerRect.left + (tabRect.width - 20) / 2,
            indicatorWidth: 20,
          })
        }
      })
    },
  },
})