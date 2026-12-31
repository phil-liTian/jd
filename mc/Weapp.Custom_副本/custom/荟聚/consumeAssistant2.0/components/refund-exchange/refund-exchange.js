const common = require("../../../../utils/common.js")

Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal) {
        if (
          newVal &&
          newVal.ui &&
          newVal.ui.mcObj &&
          newVal.ui.mcObj.merchantName
        ) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: {
      type: String,
      value: 0,
    },
  },
  data: {
    ui: {
      mcObj: {
        merchantId: "mock_1",
        merchantName: "",
        thirdShop: {
          title: "大众点评退换货",
          buttonName: "点此查看",
          appId: "",
          path: "",
        },
      },
    },
  },
  methods: {
    handleMessageObj(message) {
      this.setData({
        ui: message.ui,
      })
    },
    onViewTap() {
      const thirdShop =
        this.data.ui && this.data.ui.mcObj && this.data.ui.mcObj.thirdShop
      if (thirdShop && thirdShop.appId) {
        wx.navigateToMiniProgram({
          appId: thirdShop.appId,
          path: thirdShop.path || "",
          fail(err) {
            console.error("跳转第三方小程序失败", err)
          },
        })
      } else {
        this.triggerEvent("viewtap")
      }
    },
  },
})
