const common = require("../../../../utils/common.js")

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        if (
          newVal &&
          newVal.ui &&
          newVal.ui.mcObj &&
          newVal.ui.mcObj.convenience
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

  /**
   * 组件的初始数据
   */
  data: {
    messageObj: {},
    currentFloorId: "全部",
    currentFloorIndex: -1,
    unread: false,
    scrollId: "",
    listHeight: 0,
    showArray: [],
    listArray: [],
    floorListArray: [],
    convenienceId: "",
    domain: getApp().globalData.domain,
    mallId: getApp().globalData.mallId,
    // 静态 UI 资源
    iconParking:
      "https://i1.mallcoo.cn/sp_mall/8baei805-1e7f-4f18-8772-e73aadcb06b5.png",
    iconParkTextImage:
      "https://i1.mallcoo.cn/sp_mall/8da8i817-6ede-46f9-8db1-ea30bfff2116.png",
    contactIcon:
      "https://i1.mallcoo.cn/sp_mall/87a9h10e-c571-4c12-8e12-6215bd37a8ec.png",
    contactText: "联系电话",
    tabLineImg:
      "https://i1.mallcoo.cn/sp_mall/89ach8cf-fef4-4b24-b4d3-cb30452d5349.png",
    locationIcon:
      "https://i1.mallcoo.cn/sp_mall/8fa2h470-d729-4a08-8bc6-ea4808f10274.png",
    actionIcon:
      "https://i1.mallcoo.cn/sp_mall/8ba6h932-359b-44dd-947f-07ea2fdcc0f4.png",
    navigateText: "到这去",
  },

  ready() {},

  /**
   * 组件的方法列表
   */
  methods: {
    showPhoneList() {
      let arr = this.data.messageObj.serviceLineItems.map(item => item.callNum)
      wx.showActionSheet({
        itemList: arr,
        success: res => {
          this.callPhone(res.tapIndex)
        },
        fail: res => {
          console.log(res.errMsg)
        },
      })
    },
    callPhone(index) {
      wx.makePhoneCall({
        phoneNumber: this.data.messageObj.serviceLineItems[index].callNum,
      })
    },
    changeFloor(e) {
      let id = e.currentTarget.dataset.id
      let showArray = []
      if (id == "全部") {
        showArray = this.data.listArray
      } else {
        showArray = this.data.listArray.filter(item => item.floorID == id)
      }
      this.setData({
        currentFloorId: id,
        currentFloorIndex: e.currentTarget.dataset.index,
        showArray: showArray,
      })
    },
    handleMessageObj(message) {
      if (message.ui.mcObj?.convenience) {
        message.ui.mcObj.convenience.icon = common.formatImgUrl(
          message.ui.mcObj?.convenience?.icon,
          64,
          64,
          1,
          100,
          "png",
        )
      }
      this.setData(
        {
          messageObj: this.handleData(message.ui.mcObj.convenience),
          convenienceId: message.ui.mcObj.convenienceId,
        },
        () => {
          this.getHeight()
        },
      )
    },
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getHeight() {
      if (this.data.listHeight != 0) return
      wx.createSelectorQuery()
        .in(this)
        .select("#bottom_top_main")
        .boundingClientRect(rect => {
          if (!rect) return
          this.setData(
            {
              listHeight:
                this.data.showArray.length <= 3
                  ? `calc(${rect.height}px + 18rpx)`
                  : `calc(${rect.height}px + 50rpx + 30rpx)`,
            },
            () => {
              if (this.data.message.timeNum > this.data.newMessageId) {
                this.triggerEvent("setTop")
              }
            },
          )
        })
        .exec()
    },
    handleData(data) {
      if (this.data.showArray.length > 0) return data
      let listArray = []
      let floorListArray = []
      data.locationModels.forEach(element => {
        floorListArray.push(element)
        element.locationModelItems.forEach(item => {
          listArray.push(item)
        })
      })
      this.setData({
        showArray: listArray,
        listArray: listArray,
        floorListArray: floorListArray,
      })
      return data
    },
  },
  lifetimes: {
    attached() {},
    detached() {},
  },
})
