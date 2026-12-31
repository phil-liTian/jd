Component({
  options: {
    styleIsolation: 'apply-shared'
  },
  properties: {
    listData: {
      type: Array,
      value: []
    },
    itemHeight: {
      type: Number,
      value: 0
    },
    usePage: {
      type: Boolean,
      value: false
    },
    totalCount: {
      type: Number,
      value: 0
    }
  },
  components: {
    'loading-component': './components/loading',
    'empty-component': './components/empty'
  },
  data: {
    loading: true,
    startIndex: 0,
    endIndex: 0,
    visibleCount: 0,
    startOffset: 0,
    showLoading: true,
    visibleData: []
  },
  observers: {
    'endIndex, itemHeight': function(endIndex, itemHeight) {
      if (endIndex * itemHeight >= this.getTotalHeight()) {
        this.setData({ loading: false });
      }
    },
    'listData': function() {
      this.updateVisibleRange();
    }
  },
  lifetimes: {
    attached() {
      const query = this.createSelectorQuery();
      query.select('.jt-virtual-scroll').boundingClientRect();
      query.exec((res) => {
        if (res[0]) {
          this.setData({
            visibleCount: Math.ceil(res[0].height / this.data.itemHeight) + 6
          });
        }
      });
    }
  },
  methods: {
    getTotalHeight() {
      return (this.data.usePage ? this.data.totalCount : this.data.listData.length) * this.data.itemHeight;
    },
    updateVisibleRange() {
      const query = this.createSelectorQuery();
      query.select('.jt-virtual-scroll').scrollOffset();
      query.exec((res) => {
        if (res[0]) {
          const scrollTop = res[0].scrollTop;
          const startIndex = Math.floor(scrollTop / this.data.itemHeight);
          const endIndex = Math.min(startIndex + this.data.visibleCount, this.data.listData.length);
          this.setData({
            startIndex,
            endIndex,
            startOffset: startIndex * this.data.itemHeight,
            visibleData: this.data.listData.slice(startIndex, endIndex)
          });
          setTimeout(() => {
            this.setData({ loading: false });
          }, 10);
        }
      });
    },
    onScroll(e) {
      if (this.data.usePage) {
        const scrollTop = e.detail.scrollTop;
        if (scrollTop >= this.data.itemHeight * (this.data.listData.length - 4)) {
          this.triggerEvent('loadMore');
        }
      }
      this.setData({
        loading: this.data.endIndex * this.data.itemHeight < this.getTotalHeight(),
      });
      this.updateVisibleRange();
    }
  }
});
