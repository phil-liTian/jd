Component({
  properties: {
    itemHeight: {
      type: Number,
      value: 50,
    },
    options: {
      type: Array,
      value: [],
      observer (newV){
        this.setData({
          optionsN:[{},...newV],
        })
      },
    },
    k: {
      type: String,
      value: '',
    },
    v: {
      type: String,
      value: '',
    },
    defaultIndex: {
      type: Number,
      value: 0,
    },
  },
  data: {
    optionsN:[],
    startY: 0,
    duration: 0, //过渡
    translateY: 0,
    currentY: 0,
    currentIndex: 0,
    dragging: false,
  },
  lifetimes: {
    attached () {
      this.initPicker()
    },
  },
  methods: {
    initPicker () {
      const { options, defaultIndex, itemHeight } = this.data
      if (!options || options.length === 0) return
      const translateY = -defaultIndex * itemHeight
      this.setData({
        currentIndex: defaultIndex,
        translateY,
      })
    },
    onStart (e) {
      const startY = e.touches[0].clientY
      this.setData({
        startY,
        currentY: this.data.translateY,
        dragging: true,
        duration: 0,
      })
      this.triggerEvent('pickstart',e)
    },
    onMove (e) {
      if (!this.data.dragging) return
      const { options, itemHeight, startY, currentY } = this.data
      const deltaY = e.touches[0].clientY - startY
      const newTranslateY = currentY + deltaY
      const maxTranslateY = itemHeight
      const minTranslateY = -(options.length) * itemHeight
      const resTranslateY = Math.max(minTranslateY, Math.min(newTranslateY, maxTranslateY))
      this.setData({
        translateY: resTranslateY,
      })
    },
    onEnd () {
      const { translateY, itemHeight, options,currentIndex } = this.data
      let newIndex = Math.round(-translateY / itemHeight)
      newIndex = Math.max(0, Math.min(newIndex, options.length - 1))
      const newTranslateY = -newIndex  * itemHeight

      this.setData({
        dragging: false,
        duration: 300,
        currentIndex: newIndex,
        translateY: newTranslateY,
      })
      if(currentIndex !== newIndex){
        this.triggerEvent('change', {
          index: newIndex,
          value: options[newIndex],
        })
      }
      this.triggerEvent('pickend', {
        index: newIndex,
        value: options[newIndex],
      })
    },
  },
})
