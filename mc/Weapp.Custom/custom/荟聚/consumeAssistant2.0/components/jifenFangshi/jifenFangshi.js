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
    newMessageId: {
      type: String | Number,
      value: 0,
    },
  },

  data: {
    ui: {},
    selectedMethod: "",
    // 静态 UI 资源：各渠道图标，按 type 值索引
    // type: 1=微信无感积分(大按钮), 2=支付宝, 3=美团, 4=大众点评
    channelIcons: {
      1: "https://i1.mallcoo.cn/sp_mall/87a3h0f0-3df4-4ef2-9ab5-46606096a151.png",
      2: "https://i1.mallcoo.cn/sp_mall/8aa8h3e0-b320-4d89-9a34-e2a7d59a3d7e.png",
      3: "https://i1.mallcoo.cn/sp_mall/8ca5ha26-ad46-492f-81f6-717df54cc8a5.png",
      4: "https://i1.mallcoo.cn/sp_mall/8ca0h149-0a7e-4b17-b931-cd3ecc2c1ec5.png",
    },
    iconParking:
      "https://i1.mallcoo.cn/sp_mall/8fa2i3ec-ba50-4481-9f97-bbb4cf8974a7.png",
    iconParkTextImage:
      "https://i1.mallcoo.cn/sp_mall/8daei30f-a72d-4a13-9ff7-a52009fa1b56.png",
  },

  methods: {
    handleMessageObj(message) {
      const mcObj = message.ui.mcObj
      const list = (mcObj.list || []).map((it) => ({
        ...it,
        descUi: { content: it.desc || '' },
      }))
      this.setData({
        ui: { ...message.ui, mcObj: { ...mcObj, list } },
      })
    },

    onWayTap(e) {
      const method = e.currentTarget.dataset.method
      const url = e.currentTarget.dataset.url
      const next = this.data.selectedMethod === method ? "" : method
      this.setData({ selectedMethod: next })
      this.triggerEvent("selectmethod", { method: next })
      if (url) common.goRoutePage(url)
    },
  },
})
