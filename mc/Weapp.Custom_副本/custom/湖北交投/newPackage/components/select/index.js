import commonBehaviors from '../../../extra/components/commonBehavior'
import {getRect} from '../../../extra/extraUtils/extraUtils'
Component({
  behaviors: [commonBehaviors],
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
      this.setShowLabel()
    },
    options () {
      this.setShowLabel()
    },
  },
  ready () {
    this.getContainerTop()
  },
  methods: {
    loop () {
      console.log('%c ===>', 'font-size:20px;color:#5c5c;', 'touch')
    },
    getContainerTop () {
      getRect(this, '.select-container').then(res => {
        this.setData({
          containerBottom: res?.bottom || 0,
        })
      })
    },
    setShowLabel () {
      const {value, options} = this.data
      this.setData({
        showLabel: options.find(n => n.value === value)?.label,
      })
    },
    changeItem ({ currentTarget: { dataset: { item: {value} } } }) {
      this.setData({
        localValue: value,
      })
    },
    showHandler () {
      this.setData({
        show: true,
      })
    },
    closeHandler () {
      this.setData({
        show: false,
      })
    
      this.triggerEvent('change', {value: this.data.localValue})
    },
  },
})
