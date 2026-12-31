const common = require("../../../../utils/common.js")

Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        if (newVal && newVal.ui && newVal.ui.mcObj && newVal.ui.mcObj.id) {
          this.handleMessageObj(newVal)
        }
      },
    },
    newMessageId: {
      type: String,
      value: 0,
    },
  },
  data: {
    ui: {
      mcObj: {
        id: "mock_1",
        title: "荟聚宝贝",
        image:
          "https://img11.360buyimg.com/ling/jfs/t1/443982/18/14820/375524/6a229a95F24b1dee4/027624e13a7a8879.png",
        shopId: 0,
        shopName: "荟聚宝贝",
        shopLogo:
          "https://img30.360buyimg.com/ling/jfs/t1/453257/33/986/2420/6a229a94F7045672f/027604e04eaf059e.png",
        floorName: "L1",
        doorNo: "01D10",
        openQueue: true,
        remainCount: 0,
        totalNumber: 0,
        dailyStartTime: "",
        dailyEndTime: "",
        commercialTypeName: "时尚/娱乐",
        perCost: 0,
      },
    },
    // 静态 UI 资源
    iconParking:
      "https://i1.mallcoo.cn/sp_mall/8baei805-1e7f-4f18-8772-e73aadcb06b5.png",
    iconParkTextImage:
      "https://i1.mallcoo.cn/sp_mall/8da8i817-6ede-46f9-8db1-ea30bfff2116.png",
    activeBtn: null,
  },
  methods: {
    handleMessageObj(message) {
      const mcObj = message.ui.mcObj
      // 商户主图使用 shopPhoto 字段并做 formatImgUrl 处理
      const bannerImage = mcObj.shopPhoto ? common.formatImgUrl(mcObj.shopPhoto) : mcObj.image
      this.setData({
        ui: { ...message.ui, mcObj: { ...mcObj, bannerImage } },
      })
    },
    onDetailTap() {
      const message = this.data.message
      const url = `${message.ui.domain}a/home/${message.ui.mallId}/shop/detail?id=${message.ui.mcObj.shopId}`
      common.goRoutePage(url)
    },
    onQueueTap() {
      const app = getApp()
      const mallId = app.globalData.mallId
      const domain = app.globalData.domain
      common.goRoutePage(`${domain}a/custom/${mallId}/queue`)
    },
  },
})
