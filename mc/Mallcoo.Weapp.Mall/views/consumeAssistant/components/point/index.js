const common = require('../../../../utils/common.js')
Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer (newVal, oldVal) {
        if(newVal.ui?.mcObj){
          this.handleMessageObj(newVal)
        }
        if(newVal.ui?.mallId){
          this.setData({
            mallId: newVal.ui.mallId
          })
        }
      }
    },
    newMessageId:{
      type: String | Number,
      value: 0,
    }
  },
  data: {
    mallId: '',
    ui: {

    },
    isLogin: false,
  },
  ready() {
    this.setData({
      isLogin: common.isLogin()
    })
  },
  methods: {
    gotoPage(e) {
      let url = e.currentTarget.dataset.url
      common.goRoutePage(url)
    },
    openOcr() {
      this.triggerEvent('openOcr')
    },
    handleMessageObj(message) {
      console.log(message)
      this.setData({
        ui: message.ui
      })
    }
  }
});
