import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    show: { type: Boolean,
      value: false },
    content: { type: String},
  },
  data: {},
  methods: {
    closePanel () {
      this.triggerEvent('close')
    },
  },
})
