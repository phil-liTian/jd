import bottomData from './bottomData'
import commonBehavior from '../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    index: {
      type: Number,
      value: 1,
    },
  },
  data: { bottomData },
  methods: {},
})
