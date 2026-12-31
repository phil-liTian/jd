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
    /** 提示文字 */
    tipText: {
      type: String,
      value: "查询到您已绑定多个车牌，请选择缴费车辆或输入车牌号",
    },
    /** 解绑按钮文字 */
    unbindText: {
      type: String,
      value: "解绑",
    },
    /** 选择按钮文字 */
    selectLabel: {
      type: String,
      value: "选择",
    },
    /** 已选中按钮文字 */
    selectedLabel: {
      type: String,
      value: "已选",
    },
    /** 输入车牌按钮文字 */
    inputBtnText: {
      type: String,
      value: "输入车牌号",
    },
    /** 输入车牌图标 URL */
    inputIconUrl: {
      type: String,
      value:
        "https://i1.mallcoo.cn/sp_mall/87afif5e-4232-4f5b-a9b1-233a14e8fda6.png",
    },
  },

  data: {
    // PlateItem 字段：plateNo
    plateList: [{ plateNo: "沪B GV902" }, { plateNo: "沪B GV905" }],
    /** 当前选中的车牌索引，-1 为未选中 */
    selectedIndex: -1,
  },

  methods: {
    handleMessageObj(message) {
      const plateList = message.ui.mcObj.list || []
      this.setData({ plateList, selectedIndex: -1 })
    },

    /** 选择车牌 */
    onSelectTap(e) {
      const { plate } = e.currentTarget.dataset
      this.triggerEvent("sendMessageEvent", {
        value: `我要寻车 车牌号${plate}`,
      })
    },

    /** 解绑车牌 — 先弹确认框 */
    onUnbindTap(e) {
      const { plate } = e.currentTarget.dataset
      const callerId = dialogBus.genId()
      dialogBus.requestConfirmDialog(
        callerId,
        { title: "确定解绑此车辆？" },
        confirmed => {
          if (confirmed) {
            this.triggerEvent("sendMessageEvent", {
              value: `我要解绑车辆${plate}`,
            })
          }
        },
      )
    },

    /** 点击输入车牌号按钮，打开 park-pop 弹窗 */
    onInputPlateTap() {
      const callerId = dialogBus.genId()
      dialogBus.requestParkPop(callerId, data => {
        if (data)
          this.triggerEvent("sendMessageEvent", {
            value: `我要寻车 车牌号${data.value}`,
          })
      })
    },
  },
})
