/*
 * @Author: phil
 * @Date: 2025-06-30 16:26:24
 */
import commonBehaviors from '../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehaviors],
  properties: {
    placeholder: {
      type: String,
    },
    value: {
      type: [String, Number], 
    },
   
  },
  data: {
    localValue: 0,
  },

  observers: {
    value (value) {
      if(value !== this.data.localValue) {
        this.setData({
          localValue: value || '',
        })
      }
    },
   
  },

  methods: {
    inputHandler ({ detail: {value} }) {
      this.setData({
        localValue: value,
      })
      this.triggerEvent('input', {value})
    },
    inputFocus() {
      this.triggerEvent('focus')
    },
    confirmHandler () {
      this.triggerEvent('confirm', this.data.localValue)
    },
  
  },
})
