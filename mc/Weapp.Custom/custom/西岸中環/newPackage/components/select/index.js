import {getRect} from '../../../extra/extraUtils/extraUtils'
import commonBehavior from '../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    options: {
      type: Array,
    },
    value: {
      type: [String, Number],
    },
  },
  observers: {
    value (value){
      this.setData({
        localValue: value,
      })
    },
  },
  data: {},
  methods: {
    getPosition () {
      new Promise(async (resolve) => {
        const res = await getRect(this, '.inner')
        const {top, height} = res
        this.data.top = top
        this.data.height = height
        this.setData({
          top,
          height,
        }, () => resolve())
      })
    },
    async showMenu () {
      this.triggerEvent('focus')
      await this.getPosition()
      this.setData({
        show: true,
      })
    },
    hideMenu () {
      this.triggerEvent('blur')
      this.setData({
        show: false,
      })
    },
    change (e) {
      const {value} = e.currentTarget.dataset
      this.setData({
        localValue: value,
      })
      this.triggerEvent('change', value)
      this.hideMenu()
    },

  },
})
