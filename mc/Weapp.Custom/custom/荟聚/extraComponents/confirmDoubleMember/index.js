import commonBehavior from '../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    title: {
      type: String, 
    },
    isShow: {
      type: Boolean,
    },
  },
  methods: {
    confirmHandler () {
      this.triggerEvent('confirm')
    },
    cancelHandler () {
      this.triggerEvent('cancel')
    },
  },
})
