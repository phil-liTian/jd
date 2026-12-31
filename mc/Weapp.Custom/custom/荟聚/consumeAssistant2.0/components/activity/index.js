const common = require('../../../../utils/common.js')
Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer (newVal, oldVal) {
        if(newVal.ui.mcObj){
          this.handleMessageObj(newVal)
        }
      }
    },
    newMessageId:{
      type: String | Number,
      value: 0,
    }
  },
  data:{
    ui:{}
  },
  methods: {
    gotoPage(e) {
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
    handleMessageObj(message) {
      this.setData({
        ui: message.ui
      })
    }
  }
});
