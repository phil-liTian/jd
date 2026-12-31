Component({
  properties: {
    color: {
      type: String,
    },
    unCheckColor: {
      type: String,
    },
    disabled: {
      type: Boolean,
    },
    checked: {
      type: Boolean,
      value: false,
      observer (value) {
        this.data.localValue = !value
        this.change()
      },
    },
  },
  data: {
    localValue: false,
    canTap: true,
  },
  ready () {
  },
  methods: {
    animationstart () {
      this.data.canTap = false
    },
    animationend () {
      this.data.canTap = true
    },
    change (e) {
      if(!this.data.canTap) {
        return
      }

      this.animationstart()
      const {localValue} = this.data
      let options =  [{left: '4rpx'}, {left: '52rpx'}]
      let optionsMask =  [{opacity: 1}, {opacity: 0}]
      if(localValue) {
        options = options.reverse()
        optionsMask = optionsMask.reverse()
      }
      this.animate('.switch', options, 300)

      this.animate('.mark', optionsMask,400, () => {
        setTimeout(() => {
          this.animationend()
        }, 100)
      })
      this.setData({
        localValue: !localValue,
      })
      if(e){
        this.triggerEvent('change', !localValue)
      }
    },
  },
})
