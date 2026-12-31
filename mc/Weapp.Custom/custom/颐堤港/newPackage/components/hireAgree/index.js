Component({
  properties: {
    show: {
      type: Boolean,
    },
    agreeTitle: {
      type: String,
    },
    agreementManager: {
      type: String,
    },
  },
  data: {},
  methods: {
    hideModal () {
      this.triggerEvent('close')
    },
  },
})
