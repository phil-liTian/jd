/**
 * index
 */
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        if (newVal) {
          this.handleData(newVal)
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    type1Status: false,
    type2Status: false,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    handleData(message) {
      let { extra } = message.messageContent
      extra = extra ? JSON.parse(extra) : {}
      if (extra?.action == 1) {
        this.setData({
          type1Status: true,
        })
      } else if (extra?.action == 2) {
        this.setData({
          type2Status: true,
        })
      }
    },
    show() {
      if (this.data.type2Status) {
        this.setData({
          type2Status: !this.data.type2Status,
        })
        return
      }
      this.triggerEvent('commentbtnevent', {
        muid: this.data.message.messageId,
        type: 2,
        callback: () => {
          this.setData({
            type2Status: !this.data.type2Status,
            type1Status: false,
          })
        },
      })
    },
    changeStatus() {
      this.setData({
        type1Status: !this.data.type1Status,
        type2Status: false,
      })
      if (!this.data.type1Status) return
      this.triggerEvent('commentbtnevent', { muid: this.data.message.messageId, type: 1 })
    },
  },
})
