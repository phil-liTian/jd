import common from '../../../../utils/common.js'
Component({
  options: {
    addGlobalClass: true,
  },
  properties: {
    min: {
      type: Number,
      value: 0,
    },
    max: {
      type: Number,
      value: 5,
    },
    v: {
      type: Number,
      value: 1,
    },
    grade: {
      type: Number,
      value: 1,
    },
    isTrue: {
      type: Boolean,
      value: false,
      observer: function (a) {
        this.setData({
          isTrue: a,
        })
      },
    },
    countType: {
      type: String,
      value: 'normal', // normal , small
      observer: function (newVal) {
        let val = 'normal'
        if (newVal == 'normal' || newVal == 'small') {
          val = newVal
        }
        this._setCountType(val)
      },
    },
  },
  data: {
    input: 0,
    isMin: false,
    isMax: false,
    isTrue: false,
    _countType: 'normal',
  },
  ready () {
    this.initNum()
  },
  observers: {
    'v,max': function () {
      this.initNum()
    },
  },
  methods: {
    initNum: function () {
      let v = this.properties.v
      if (this.properties.v > this.properties.max) {
        v = this.properties.max
      } else if (this.properties.v < this.properties.min) {
        v = this.properties.min
      }
      this.updateVal(v)
    },
    getInput (){
      return this.data.input
    },
    updateVal (v) {
      this.setData({ input: v })
      this.isDisabled()
    },
    btnPlus: common.throttle(function () {
      if (this.data.input < this.properties.max) {
        let v = Math.min(
          parseInt(this.data.input) + this.properties.grade,
          this.properties.max
        )
        this.updateVal(v)
        const countDetail = {
          count: v,
        }
        this.triggerEvent('callback', countDetail)
      }
    },500),
    btnMinus:common.throttle(function () {
      if (this.data.input > this.properties.min) {
        let v = Math.max(
          parseInt(this.data.input) - this.properties.grade,
          this.properties.min
        )
        this.updateVal(v)
        const countDetail = {
          count: v,
        }
        this.triggerEvent('callback', countDetail)
      }
    },500),
    isDisabled () {
      this.setData({ isMin: false, isMax: false })
      if (this.data.input == this.properties.min) {
        this.setData({ isMin: true })
      }
      if (this.data.input == this.properties.max) {
        this.setData({ isMax: true })
      }
    },
    inputshow (e) {
      var v = e.detail.value
      if (v != '') {
        if (v > this.properties.max) {
          v = this.properties.max
        } else if (v < this.properties.min) {
          v = this.properties.min
        }
        this.updateVal(v)
      }
    },
    blurshow (e) {
      var v = e.detail.value
      if (v != '') {
        if (v > this.properties.max) {
          v = this.properties.max
        } else if (v < this.properties.min) {
          v = this.properties.min
        }
        this.updateVal(v)
      }
      // if (v == '' || v < this.properties.min) {
      //   v = this.properties.min;
      //   this.updateVal(v);
      // }
    },
    _setCountType (val) {
      this.setData({
        _countType: val,
      })
    },
  },
})
