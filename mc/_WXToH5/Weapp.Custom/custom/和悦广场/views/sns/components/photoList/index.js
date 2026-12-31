import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    showRemove: { type: Boolean, value: false },
    list: { type: Array, observer: 'setLocalList' },
  },
  data: {},
  methods: {
    closeHandler(e) {
      const { item } = e.currentTarget.dataset
      this.triggerEvent('remove', item)
    },
    setLocalList(val) {
      this.setData({
        localList: val?.map(n => ({
          ...n,
          previewList: n.child?.map(m => m.Content),
        })),
      })
    },
  },
})
