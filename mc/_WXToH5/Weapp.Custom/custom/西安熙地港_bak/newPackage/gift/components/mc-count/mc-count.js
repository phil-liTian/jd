Component({
  options: {
    addGlobalClass: true,
  },
  properties:{
    min: {
      type: Number,
      value: 0
    },
    max: {
      type: Number,
      value: 5
    },
    v: {
      type: Number,
      value: 1
    },
    grade: {
      type: Number,
      value: 1
    },
    isTrue: {
      type:Boolean,
      value:false,
      observer:function(a){
        this.setData({
          isTrue:a
        })
      }
    }
  },  
  data:{
    input:0,
    isMin: false,
    isMax: false,
    isTrue: false,
  },
  ready(){
    let v = this.properties.v;
    if (this.properties.v > this.properties.max){
      v = this.properties.max;
    } else if (this.properties.v < this.properties.min){
      v = this.properties.min;
    }
    this.updateVal(v)
  },
  methods:{
    updateVal(v){
      this.setData({ input: v });
      this.isDisabled();
    },
    btnPlus() {
      if (this.data.input < this.properties.max) {
        let v = Math.min(parseInt(this.data.input) + this.properties.grade, this.properties.max);
        this.updateVal(v);
      }
    },
    btnMinus() {
      if (this.data.input > this.properties.min) {
        let v = Math.max(parseInt(this.data.input) - this.properties.grade, this.properties.min);
        this.updateVal(v);
      }
    },
    isDisabled() {
      this.setData({ isMin: false, isMax: false});
      if (this.data.input == this.properties.min) {
        this.setData({isMin:true});
      }
      if (this.data.input == this.properties.max) {
        this.setData({isMax:true});
      }
      const countDetail={
        count: this.data.input
      }
      this.triggerEvent("callback", countDetail);
    },
    inputshow(e){
      var v = e.detail.value;
      if(v!='')
      {
        if (v > this.properties.max) {
          v = this.properties.max;
        } else if (v < this.properties.min) {
          v = this.properties.min;
        }
        this.updateVal(v)
      }
    },
    blurshow(e) {
      var v = e.detail.value;
      if (v == '' || v < this.properties.min) {
        v = this.properties.min;
        this.updateVal(v);
      }
    }
  }
})