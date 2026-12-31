import commonBehavior from '../commonBehavior'
import {throttle} from '../../extraUtils/extraUtils'

Component({
  behaviors: [commonBehavior],
  externalClasses: ['item-class', 'list-class'],
  options: {
    multipleSlots: true,
  },
  properties: {
    isCustom: {
      type: Boolean,
    },
    options: {
      type: Array,
    },
    value: {
      type: [String, Number],
      value: '',
    },
  },
  data: {
    ...(function () {
      return {
        localValue: '',
      }
    })(),
  },
  ready () {
  },
  methods: {

    tabChange (e) {
      const {value} = e.currentTarget.dataset
      this.triggerEvent('change', value)
    },
    scrollHandler: throttle(function () {
      this.triggerEvent('scroll')
    }, 200, true),
  },
})
