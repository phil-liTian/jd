const common = require("../../../../utils/common.js")
Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        if (newVal && newVal.ui && newVal.ui.mcObj && newVal.ui.mcObj.list) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: { type: String | Number, value: 0 },
  },
  data: {
    ui: {},
    productList: [
      {
        giftId: "mock_1",
        giftImage:
          "https://i1.mallcoo.cn/sp_mall/86a5i6c6-0e03-4974-ac37-2191a658a9a8.png",
        giftName: "（自提）荟聚发带（款式随机）",
        requiredPoints: 300,
        detailUrl: "",
      },
    ],
    memberIcon:
      "https://i1.mallcoo.cn/sp_mall/8aadi56f-1de6-4eb2-ac4e-e93d4caba7e1.png",
    titleImage:
      "https://i1.mallcoo.cn/sp_mall/8eadi61f-7bd6-48cc-a646-9f6d2f39211f.png",
    moreIcon:
      "https://i1.mallcoo.cn/sp_mall/84b2a533-341c-4901-ace7-71ca6447e82c.png",
  },
  methods: {
    handleMessageObj(message) {
      const list = message.ui.mcObj.list || []
      this.setData({ ui: message.ui, productList: list })
    },
    onProductTap(e) {
      const { index, detailurl } = e.currentTarget.dataset
      wx.navigateToMiniProgram({
        appId: "wx17ba2d09530ee8a7",
        path: detailurl,
      })
    },
    onMoreTap() {
      this.navigateToMiniProgram()
    },
    navigateToMiniProgram() {
      wx.navigateToMiniProgram({
        appId: "wx17ba2d09530ee8a7",
        path: "/pages/index/index",
      })
    },
  },
})
