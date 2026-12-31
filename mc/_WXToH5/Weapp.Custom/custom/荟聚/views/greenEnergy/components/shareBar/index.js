import commonBehaviors from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehaviors],
  properties: {
    show: {
      type: Boolean,
    },
    image: {
      type: String,
    },
  },
  data: {
  },
  methods: {
    saveImage () {
      this.triggerEvent('saveImage')
    },
    shareImage () {
      this.triggerEvent('shareImage')
    },
  },
})