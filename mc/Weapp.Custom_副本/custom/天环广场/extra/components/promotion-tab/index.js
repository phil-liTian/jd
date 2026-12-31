Component({
  options: {
    addGlobalClass: true,
  },
  properties: {
    tabs: {
      type: Array,
      value: [],
      observer (list) {
        const allTabs = [ ...list.map(item => ({ id: item.ID, name: item.Name }))]
        this.setData({ allTabs })
      },
    },
    current: {
      type: Number,
      value: 0,
      observer (idx) {
        this.setData({ scrollIntoId: idx > 2 ? `tab-${idx}` : '' })
      },
    },
  },
  data: {
    allTabs: [],
    scrollIntoId: '',
  },
  methods: {
    onTabTap (e) {
      const { index, cateId } = e.currentTarget.dataset
      if (index === this.data.current) return
      this.triggerEvent('change', { index, cateId })
    },
  },
})
