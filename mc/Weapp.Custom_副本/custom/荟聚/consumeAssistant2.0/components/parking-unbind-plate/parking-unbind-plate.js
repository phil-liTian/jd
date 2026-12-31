import { dialogBus } from "../../utils/dialog-bus"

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
      value: "查询到您已绑定多个车牌，请选择要解绑的车辆",
    },
    unbindText: {
      type: String,
      value: "解绑",
    },
  },

  data: {
    vehicleList: [{ plateNo: "沪B GV902" }, { plateNo: "沪B GV905" }],
  },

  methods: {
    handleMessageObj(message) {
      const vehicleList = message.ui.mcObj.list || []
      this.setData({ vehicleList })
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
  },
})
