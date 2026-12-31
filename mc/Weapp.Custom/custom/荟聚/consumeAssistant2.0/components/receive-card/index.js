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
    facilityItems: [
      {
        id: "mock_1",
        name: "爱心雨伞",
        icon:
          "https://i1.mallcoo.cn/sp_mall/83a5hb73-f33d-45d5-8415-11ba18cc5baf.png",
        amount: 0,
        isForVIP: false,
        detailUrl: "",
        remindTip: "",
      },
      {
        id: "mock_2",
        name: "轮椅",
        icon:
          "https://i1.mallcoo.cn/sp_mall/87a2h380-b575-4017-abbe-169bcfa8b872.png",
        amount: 0,
        isForVIP: true,
        detailUrl: "",
        remindTip: "",
      },
      {
        id: "mock_3",
        name: "婴儿车",
        icon:
          "https://i1.mallcoo.cn/sp_mall/80abhadb-89d7-48dd-bea6-22231e60d3b1.png",
        amount: 0,
        isForVIP: true,
        detailUrl: "",
        remindTip: "",
      },
    ],
    selectedIndex: null,
    iconParking:
      "https://i1.mallcoo.cn/sp_mall/8baei805-1e7f-4f18-8772-e73aadcb06b5.png",
    iconParkTextImage:
      "https://i1.mallcoo.cn/sp_mall/8da8i817-6ede-46f9-8db1-ea30bfff2116.png",
  },
  methods: {
    handleMessageObj(message) {
      let list = message.ui.mcObj.list || []
      list = list.map(item => {
        item.icon = common.formatImgUrl(item.icon)
        if (item.bonus == 0 && item.amount == 0) {
          item.dualPrice = false
          item.free = true
        } else if (item.bonus != null && item.amount != null) {
          item.dualPrice = true
          item.amountValue = item.amount
          item.amountUnit = "元"
          item.bonusValue = item.bonus
          item.bonusUnit = "积分"
        } else {
          item.dualPrice = false
          item.displayValue =
            item.bonus != null
              ? item.bonus
              : item.amount != null
              ? item.amount
              : 0
          item.displayUnit = item.bonus != null ? "积分" : "元"
        }
        return item
      })
      this.setData({ ui: message.ui, facilityItems: list })
    },
    onItemTap(e) {
      const index = e.currentTarget.dataset.index
      const item = this.data.facilityItems[index]
      // 构建跳转地址
      const app = getApp()
      const mallId = app.globalData.mallId
      const domain = app.globalData.domain
      const url = `https://${domain}/a/custom/${mallId}/wxhj/serviceDetail?id=${item.id}`
      common.goRoutePage(url)
    },
  },
})
