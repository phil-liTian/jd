/*
 * @Descripttion:
 * @Author: yangbinbin
 * @Date: 2024-02-27 14:11:51
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-03-27 17:11:17
 */
const common = require("../../../../utils/common.js")
Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    messageObj: {
      // createTime: null,
      // internalMessage: {
      //   content: "图片消息图片消息图片消息图片消息图片消息图片消息图片消息图片消息图片消息图片消息图片消息",
      //   coverImg: "https://i1.mallcoo.cn/sp_mall/7dp5wf91-3db9-4b4c-930e-1afbd6b8024c.png",
      //   messageType: 1,
      //   summary: "",
      //   title: "图片消息",
      //   url: "https://m-t.mallcoo.cn/a/home/12046",
      // },
      // mallId: 12046,
      // messageStatus: 1,
      // missionMessage: null,
      // produceTime: "2024-05-23 15:15:52",
      // type: 1,
      // userId: 4481910,
    },
    unread: false,
    timer: {},
  },
  ready() {
    this.init()
  },

  /**
   * 组件的方法列表
   */
  methods: {
    init() {
      clearTimeout(getApp().globalData.messageTimer)
      getApp().globalData.messageTimer = setTimeout(() => {
        this.getList()
      }, 5000)
    },
    _click() {
      clearTimeout(getApp().globalData.messageTimer2)
      this.setData({
        unread: false,
        messageObj: {},
      })
      let data = getApp().globalData
      common.goRoutePage(
        `${data.domain}a/view/assistant2/${data.mallId}/messageBox`,
      )
    },
    getList() {
      clearTimeout(getApp().globalData.messageTimer)
      if (!common.isLogin()) return
      let data = {
        mallId: getApp().globalData.mallId,
      }
      common.invokeAPI(
        `${getApp().globalData.domain}api/assistant2/messageBox/getLatest`,
        data,
        {
          successCallback: res => {
            if (res.m == 1 && res.d && res.d.data && res.d.data.length > 0) {
              this.setData({
                messageObj: this.handData(res.d.data[0]),
              })
              getApp().globalData.messageTimer2 = setTimeout(() => {
                this.setData({
                  messageObj: {},
                  unread: true,
                })
                this.triggerEvent("unReadMessageEvent")
              }, 3000)
            }
            this.init()
          },
          errorCallback: res => {
            this.init()
          },
        },
      )
    },
    handData(data) {
      let obj = {
        ...data,
      }
      const time = new Date(obj.produceTime)
      const hour = ("0" + time.getHours()).slice(-2)
      const minute = ("0" + time.getMinutes()).slice(-2)
      obj.time = hour + ":" + minute
      return obj
    },
  },
  lifetimes: {},
  pageLifetimes: {
    show() {
      this.init()
    },
    hide() {
      clearTimeout(getApp().globalData.messageTimer)
      console.log(">>>>>>>>>>离开")
      this.setData({
        messageObj: {},
        unread: false,
      })
    },
  },
})
