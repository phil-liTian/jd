Component({
  properties: {
    carNo:{
      type:String,
      value:''
    }
  },
  data: {
    focus: false,
    focusIndex: 0,
  },

  methods: {
    onPlateInput(e,a){
      this.triggerEvent('inputChange',e.detail)
    }
  }
})