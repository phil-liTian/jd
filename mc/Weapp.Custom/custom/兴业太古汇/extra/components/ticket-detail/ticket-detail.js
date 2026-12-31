Component({
  behaviors: [],
  properties: {
    showTicket: {
      type: Boolean,
      default: false
    },
    ticketData: {
      type: Object,
      default: null
    },
    tID: {
      type: String|Number,
      default: null
    },
    ReceiveCardID: {
      type:  String|Number,
      default: null
    },
    item: {
      type: Object,
      default: null
    },
    itemCoupon: {
      type: Object,
      default: null
    },
    user: {
      type: Object,
      default: null
    }
  },
  data: {

  },
  lifetimes: {
    created() {

    },
    attached() {

    },
    moved() {

    },
    detached() {

    },
  },
  methods: {
    closeTicketPop() {
      this.triggerEvent("closeTicketPop")
    },
    getCoupon(e) {
      this.triggerEvent("getCoupon", e.currentTarget.dataset)
    }
  },
});