const common = require('../../../../utils/common.js')
Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        if (newVal?.ui?.mcObj) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: {
      type: String | Number,
      value: 0,
    },
  },
  data: {},
  ready() {},
  methods: {
    gotoPage(e) {
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
    handleMessageObj(message) {
      message.ui.mcObj.promotions = message.ui.mcObj.promotions.map(item => {
        item.banner = common.formatImgUrl(item.banner)
        return item
      })
      this.setData({
        message: message,
      })
    },
  },
})
