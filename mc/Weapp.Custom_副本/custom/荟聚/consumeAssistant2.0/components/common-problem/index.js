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
        if(newVal.ui.mcObj){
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
    currentIndex: 0,
    unread: false,
    scrollId:"",
    listHeight: 0,
    showArray: [],
    listArray:[],
    domain: getApp().globalData.domain,
    mallId: getApp().globalData.mallId,
    floorListArray:[],
    convenienceId:'',
    chatList:[],
  },
  ready () { 
    // this.getList()
    // console.log(message)
  },

  /**
   * 组件的方法列表
   */
  methods: {
    changeList() {
      if(this.data.chatList.length <= 4) {
        wx.showToast({
          title: '暂无更多数据',
          icon:'none'
        })
        return 
      }
      this.setData({
        currentIndex: this.data.currentIndex < this.data.chatList.length - 4 && this.data.chatList.length > 4 ? this.data.currentIndex + 4 : 0
      })
    },
    handleMessageObj(row) {
      let chatList = row.ui.mcObj.faqList
      this.setData({
        chatList: chatList
      })
    },
    sendMsg(e) {
      clearTimeout(this.timer)
      this.timer = setTimeout(()=> {
        clearTimeout(this.timer)
        this.triggerEvent('sendMessageEvent', { value: e.currentTarget.dataset.msg });
      }, 200)
      
    },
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