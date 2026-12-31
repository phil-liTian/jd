Component({
  properties: {
    showModal: { type: Boolean, value: false },
    modalTitle: { type: String, value: '' },
    modalContent: { type: String, value: '' },
  },
  methods: {
    onCancelModal () {
      this.triggerEvent('cancel')
    },
    onConfirmModal () {
      this.triggerEvent('confirm')
    },
  },
})