import { dialogBus } from "../../utils/dialog-bus"
const common = require("../../../../utils/common.js")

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
    title: {
      type: String,
      value: "查询到您已绑定多个车牌，请选择缴费车辆",
    },
    unbindText: {
      type: String,
      value: "解绑",
    },
    selectText: {
      type: String,
      value: "选择",
    },
    selectedText: {
      type: String,
      value: "已选",
    },
    addVehicleText: {
      type: String,
      value: "添加车辆",
    },
    iconPlusUrl: {
      type: String,
      value:
        "https://i1.mallcoo.cn/sp_mall/81a0h9f5-a4fb-44f4-b986-8b693f6c77ca.png",
    },
  },

  data: {
    vehicleList: [{ plateNo: "沪B GV902" }, { plateNo: "沪B GV905" }],
    selectedIndex: -1,
  },

  methods: {
    handleMessageObj(message) {
      const vehicleList = message.ui.mcObj.list || []
      this.setData({ vehicleList, selectedIndex: -1 })
    },

    handleSelect(e) {
      const index = e.currentTarget.dataset.index
      const plateNo = this.data.vehicleList[index].plateNo
      this.triggerEvent("sendMessageEvent", { value: `我要停车缴费${plateNo}` })
    },

    handleUnbindTap(e) {
      const index = e.currentTarget.dataset.index
      const callerId = dialogBus.genId()
      dialogBus.requestConfirmDialog(
        callerId,
        { title: "确定解绑此车辆？" },
        confirmed => {
          if (confirmed) {
            const plateNo = this.data.vehicleList[index].plateNo
            this.triggerEvent("sendMessageEvent", {
              value: `我要解绑车辆${plateNo}`,
            })
          }
        },
      )
    },

    handleAddVehicle() {
      const callerId = dialogBus.genId()
      dialogBus.requestParkPop(callerId, data => {
        console.log("got data from park pop:", data)
        if (!data) return
        const app = getApp()
        common.invokeAPI(
          `${app.globalData.domain}api/assistant2/external/card/parking/info`,
          { mallId: app.globalData.mallId, plateNo: data.value },
          {
            successCallback: res => {
              wx.showToast({
                title:
                  res.m === 1 && res.d.bizCode === 1
                    ? "绑定成功"
                    : res.e || "绑定失败",
                icon: "none",
              })
            },
            failCallback: () => {
              wx.showToast({ title: "网络异常，请重试", icon: "none" })
            },
          },
        )
        this.triggerEvent("sendMessageEvent", {
          value: `我要停车缴费${data.value}`,
        })
      })
    },
  },
})
