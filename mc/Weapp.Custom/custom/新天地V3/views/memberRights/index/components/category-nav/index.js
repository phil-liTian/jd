Component({
  properties: {
    categories: {
      type: Array,
      value: [],
    },
    activeIndex: {
      type: Number,
      value: 0,
    },
    // 卡级: gold | silver | platinum | blackGold
    cardLevel: {
      type: String,
      value: 'gold',
    },
    // 高亮模式: 'active' 仅激活项高亮(index 页) | 'all' 全部高亮(center 页)
    highlightMode: {
      type: String,
      value: 'active',
    },
  },

  data: {
    _scrollLeft: 0,
  },

  observers: {
    activeIndex(idx) {
      this._scrollToActive(idx)
    },
  },

  methods: {
    onItemTap(e) {
      const { index } = e.currentTarget.dataset
      this.triggerEvent('categorytap', { index })
    },

    _scrollToActive(idx) {
      const query = this.createSelectorQuery()
      query.selectAll('.nav-item').boundingClientRect()
      query.select('.nav-scroll').boundingClientRect()
      query.exec(res => {
        const items = res[0]
        const scroll = res[1]
        if (!items || !scroll || !items[idx]) return
        const itemLeft = items[idx].left - scroll.left
        const itemWidth = items[idx].width
        const scrollWidth = scroll.width
        const currentScrollLeft = this.data._scrollLeft
        const target = currentScrollLeft + itemLeft - (scrollWidth - itemWidth) / 2
        this.setData({ _scrollLeft: Math.max(0, target) })
      })
    },
  },
})
