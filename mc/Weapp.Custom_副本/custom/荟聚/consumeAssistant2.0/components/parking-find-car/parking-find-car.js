Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal) {
        if (newVal && newVal.ui && newVal.ui.mcObj && newVal.ui.mcObj.plateNo) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: {
      type: Number,
      value: 0,
    },
  },
  data: {
    ui: {
      mcObj: {
        plateNo: "沪BGV902",
        isBind: false,
        locations: [
          {
            floorName: "B2层",
            area: "",
            spaceNo: "628",
          },
        ],
      },
    },
    navBtnText: "停车导航",
    bindBtnText: "绑定车牌",
  },
  methods: {
    handleMessageObj(message) {
      this.setData({
        ui: message.ui,
      })
    },
    onNavTap() {
      const locations = this.data.ui.mcObj.locations
      const location = locations && locations[0]

      // 构建查询参数
      let queryString = `e=${this.data.ui.mcObj.plateNo}`
      // if (location) {
      //   const params = []
      //   if (location.floorName) params.push(`floorName=${encodeURIComponent(location.floorName)}`)
      //   if (location.area) params.push(`area=${encodeURIComponent(location.area)}`)
      //   if (location.spaceNo) params.push(`spaceNo=${encodeURIComponent(location.spaceNo)}`)
      //   queryString = params.join('&')
      // }

      // 跳转路径(带参数)
      const path = `pages/h5map/index?${queryString}`

      wx.navigateToMiniProgram({
        appId: "wx55e082a13ecbe544",
        path: path,
      })
    },
    onBindTap() {
      const plateNo = this.data.ui.mcObj.plateNo
      this.triggerEvent("sendMessageEvent", { value: `我要绑定车辆${plateNo}` })
    },
  },
})
