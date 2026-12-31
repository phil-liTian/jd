Component({
  properties: {
    show: {
      type: Boolean,
      value: false,
    },
    title: {
      type: String,
      value: "确定解绑此车辆？",
    },
    cancelText: {
      type: String,
      value: "取消",
    },
    confirmText: {
      type: String,
      value: "确定",
    },
  },
  methods: {
    onCancel() {
      this.triggerEvent("cancel");
    },
    onConfirm() {
      this.triggerEvent("confirm");
    },
  },
});
