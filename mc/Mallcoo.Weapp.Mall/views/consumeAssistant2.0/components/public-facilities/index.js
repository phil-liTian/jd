const common = require('../../../../utils/common.js')

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    message: {
      type: Object,
      value: {},
      observer (newVal, oldVal) {
        if(newVal.ui.mcObj.convenience){
          this.handleMessageObj(newVal)
        }
      }
    },
    newMessageId:{
      type: String | Number,
      value: 0,
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    messageObj: {

    },
    currentFloorId: '全部',
    currentFloorIndex: -1,
    unread: false,
    scrollId:"",
    listHeight: 0,
    showArray: [],
    listArray:[],
    domain: getApp().globalData.domain,
    mallId: getApp().globalData.mallId,
    floorListArray:[],
    convenienceId:'',
  },
  ready () { 
    // this.getList()
    // console.log(message)
  },

  /**
   * 组件的方法列表
   */
  methods: {
    showPhoneList() {
      let arr =  this.data.messageObj.serviceLineItems.map(item => item.callNum)
      wx.showActionSheet({
        itemList: arr,
        success: (res) => {
          this.callPhone(res.tapIndex)
        },
        fail :(res) => {
          console.log(res.errMsg)
        }
      })
    },
    callPhone(index) {
      wx.makePhoneCall({
        phoneNumber: this.data.messageObj.serviceLineItems[index].callNum
      })
    },
    changeFloor(e) {
      let id = e.currentTarget.dataset.id
      let showArray =[]
      if(id == '全部') {
        showArray = this.data.listArray
      } else {
        showArray = this.data.listArray.filter(item => item.floorID == id)
      }
      this.setData({
        currentFloorId: id,
        currentFloorIndex: e.currentTarget.dataset.index,
        showArray: showArray
      })
    },
    handleMessageObj() {
      this.setData({
        messageObj: this.handleData(this.data.message.ui.mcObj.convenience),
        convenienceId: this.data.message.ui.mcObj.convenienceId
      }, () => {
        this.getHeight()
      })
    },
    getList() {
      let data = {
        MallID: getApp().globalData.mallId,
        ItemID: this.data.message.ui.mcObj.convenienceId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/content/Common/GetModule`, data, {
        successCallback: (res) => {
          if (res.m == 1 && res.d) {
            console.log(res.d)
            this.setData({
              messageObj: this.handleData(res.d)
              // ,currentFloorId: res.d.LocationModels[0].FloorID
            }, () => {
              this.getHeight()
            })
          }
        },
      })
    },
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getHeight() {
      if(this.data.listHeight != 0) return 
      wx.createSelectorQuery().in(this)
        .select('#bottom_top_main')
        .boundingClientRect(rect => {
          console.log(rect)
          this.rectHeight = rect.height
          this.setData({
            listHeight:  this.data.showArray.length <= 3 ? `calc(${rect.height}px + 18rpx)` : `calc(${rect.height}px + 50rpx + 30rpx)`,
          }, () => {
            if(this.data.message.timeNum > this.data.newMessageId) {
              this.triggerEvent('setTop')
            }
          })
        })
        .exec()
    },
    handleData(data) {
      data.icon = common.formatImgUrl(data.icon)
      if(this.data.showArray.length > 0) return data
      let listArray = []
      let floorListArray = []
      data.locationModels.forEach(element => {
        floorListArray.push(element)
        element.locationModelItems.forEach(item => {
          listArray.push(item)
        })
      });
      this.setData({
        showArray: listArray,
        listArray: listArray,
        floorListArray: floorListArray
      })
      return data
    }
  },
  pageLifetimes: {

  },
  lifetimes: {
    attached () {
      
    },
    detached () {
      
    },
  },
})