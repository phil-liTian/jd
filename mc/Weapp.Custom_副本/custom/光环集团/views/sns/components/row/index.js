import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  options: {
    multipleSlots: true,
  },
  properties: {
    showArrow: {
      value: true,
      type: Boolean,
    },
    more: {
      value: String,
    },
  },
  externalClasses: ['row-class'],
  data: {},
  methods: {},
})
