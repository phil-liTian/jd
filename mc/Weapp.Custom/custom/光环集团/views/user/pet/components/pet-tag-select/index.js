Component({
  properties: {
    visible: { type: Boolean, value: false },
    tagList: { type: Array, value: [] },
    selectedTags: { type: Array, value: [] },
  },
  data: {
    tempSelected: [],
    tempSelectedMap: {},
  },
  observers: {
    visible(val) {
      if (val) {
        const temp = [...this.data.selectedTags]
        this.setData({ tempSelected: temp, tempSelectedMap: this.toMap(temp) })
      }
    },
  },
  methods: {
    toMap(arr) {
      const map = {}
      arr.forEach(id => { map[id] = true })
      return map
    },
    noop() {},
    onTagTap(e) {
      const id = e.currentTarget.dataset.id
      const temp = [...this.data.tempSelected]
      const idx = temp.indexOf(id)
      if (idx > -1) {
        temp.splice(idx, 1)
      } else {
        temp.push(id)
      }
      this.setData({ tempSelected: temp, tempSelectedMap: this.toMap(temp) })
    },
    onConfirm() {
      this.triggerEvent('confirm', { tags: this.data.tempSelected })
    },
    onClose() {
      this.triggerEvent('close')
    },
  },
})
