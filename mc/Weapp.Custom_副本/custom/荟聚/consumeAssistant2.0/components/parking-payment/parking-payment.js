const common = require("../../../../utils/common.js")
import { dialogBus } from "../../utils/dialog-bus"
Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        if (
          newVal &&
          newVal.ui &&
          newVal.ui.mcObj &&
          newVal.ui.mcObj.parkingFee !== undefined
        ) {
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
    descUi: null,
    parkingDuration: "",
    isExpanded: false,
    // 静态 UI 资源
    iconParking:
      "https://i1.mallcoo.cn/sp_mall/81a1h33e-aed5-4452-ade4-9f4c1968e297.png",
    iconParkTextImage:
      "https://i1.mallcoo.cn/sp_mall/8da8i14e-b627-491d-8435-63cf8c7afa93.png",
    actionIcon:
      "https://i1.mallcoo.cn/sp_mall/84b2a533-341c-4901-ace7-71ca6447e82c.png",
    // 静态文字
    payBtnText: "去缴费",
  },

  methods: {
    handleMessageObj(message) {
      const mcObj = message.ui.mcObj
      // 缴费页链接：pid 取 mcObj.id，plate 编码
      const payUrl = `${message.ui.domain}a/parking/${
        message.ui.mallId
      }/ParkFee/FeeDetails?pid=${mcObj.parkId}&plate=${mcObj.plateNo ||
        ""}&barcode=&carInputType=0`
      this.setData({
        ui: message.ui,
        payUrl,
        parkingDuration: this.formatDuration(mcObj.parkingMinutes),
        descUi: { content: mcObj.desc || "" },
      })
    },
    gotoPage(e) {
      const url = e.currentTarget.dataset.url
      if (url) {
        common.goRoutePage(url)
      }
    },
    // 将分钟数格式化为"X小时X分钟"或"X分钟"
    formatDuration(minutes) {
      if (!minutes && minutes !== 0) return ""
      const h = Math.floor(minutes / 60)
      const m = minutes % 60
      if (h > 0 && m > 0) return h + "小时" + m + "分钟"
      if (h > 0) return h + "小时"
      return m + "分钟"
    },

    onToggleDesc() {
      this.setData({ isExpanded: !this.data.isExpanded })
    },

    onPayTap() {
      const url = this.data.ui.mcObj && this.data.ui.mcObj.url
      if (url) {
        common.goRoutePage(url)
      } else {
        this.triggerEvent("pay")
      }
    },

    onOtherCarTap() {
      const callerId = dialogBus.genId()
      dialogBus.requestParkPop(callerId, data => {
        if (data)
          this.triggerEvent("sendMessageEvent", {
            value: `我要停车缴费${data.value}`,
          })
      })
    },
  },
})
