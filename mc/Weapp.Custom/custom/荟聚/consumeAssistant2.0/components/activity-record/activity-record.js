const common = require("../../../../utils/common.js")

const PAY_TYPE_MAP = {
  0: "免费参与",
  1: "积分参与",
  2: "付费参与",
  3: "混合付费",
}

function getPayInfo(payType, payBonus, payAmount) {
  if (payType === 0) return "免费参与"
  if (payType === 1) return `${payBonus}积分`
  if (payType === 2) return `¥${payAmount}`
  if (payType === 3) return `${payBonus}积分+¥${payAmount}`
  return ""
}

Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal) {
        if (newVal && newVal.ui && newVal.ui.mcObj && newVal.ui.mcObj.list) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: { type: String, value: "" },
  },

  data: {
    iconParking:
      "https://i1.mallcoo.cn/sp_mall/84aai9a2-0d3b-457b-8c83-27d46206be6f.png",
    iconParkTextImage:
      "https://i1.mallcoo.cn/sp_mall/8ea6i628-53b9-4671-90d2-3b2f85fb5223.png",
    // 已报名活动列表，字段与 1025 SignItem 对齐
    activities: [
      {
        promotionId: "mock_1",
        promotionName: "上海荟聚 会员福利社群招募",
        payType: 0,
        joinType: "免费参与",
        payBonus: 0,
        payAmount: 0,
        signStatus: 1,
        orderStatus: 1,
        photo:
          "https://i1.mallcoo.cn/sp_mall/85abgb40-9161-4c10-8fb5-da3fc07af212.png",
        payInfo: "免费参与",
      },
    ],
  },

  methods: {
    handleMessageObj(message) {
      const list = message.ui.mcObj.list || []
      const activities = list.map(item => ({
        promotionId: item.promotionId || "",
        promotionName: item.promotionName || "",
        payType: item.payType,
        joinType: PAY_TYPE_MAP[item.payType] || "",
        payBonus: item.payBonus || 0,
        payAmount: item.payAmount || 0,
        signStatus: item.signStatus,
        orderStatus: item.orderStatus,
        photo: common.formatImgUrl(item.photo || ""),
        payInfo: getPayInfo(
          item.payType,
          item.payBonus || 0,
          item.payAmount || 0,
        ),
        orderTime: item.orderTime ? item.orderTime.replace(/\//g, '.') : '',
      }))
      this.setData({ activities })
    },

    onAllRecordsTap() {
      const domain = this.data.message.ui.domain
      const mallId = this.data.message.ui.mallId
      const url = `${domain}/a/hui/${mallId}/activity/myactivity`
      common.goRoutePage(url)
    },
  },
})
