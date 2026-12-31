import commonBehaviors from '../commonBehavior'
Component({
  behaviors: [commonBehaviors],
  externalClasses: ['tab-list-class', 'tab-item-class', 'tab-container', 'tab-item-class-active'],
  properties: {
    options: {
      type: Array,
      value: [],
    },
    value: {
      type: [String, Number], 
    },
    eventarg: {
      type: String, 
    },
    isCenter: {
      type: Boolean,
    },
    scrollLeft: {
      type: Number,
    },
  },
  data: {
    localValue: 0,
  },
  observers: {
    value (value) {
      if(value !== this.data.localValue) {
        this.setData({
          localValue: value || 0,
        })
      }
    },
  },
  methods: {
    changeItem ({ currentTarget: { dataset: { item: {value} } } }) {
      this.setData({
        localValue: value,
      })
      this.triggerEvent('change',{value})
    },
  },
})
