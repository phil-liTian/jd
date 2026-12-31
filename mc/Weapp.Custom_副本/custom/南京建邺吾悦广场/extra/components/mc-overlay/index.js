'use strict'
Component({
  properties: {
    show: {
      type: Boolean,
    },
    customStyle: String,
    duration: {
      type: null,
      value: 300,
    },
    zIndex: {
      type: Number,
      value: 1,
    },
    lockScroll: {
      type: Boolean,
      value: true,
    },
  },
  methods: {
    onClick: function() {
      this.triggerEvent('click')
    },
    // for prevent touchmove
    noop: function() {},
  },
})
