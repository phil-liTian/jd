import common from '../../../../utils/common.js'
const formatCN = {
  0: '无需反馈',
  1: '电话',
  2: '邮件',
  3: '短信',
  4: '微信小程序消息',
  5: '微信公众号消息',
}
Component({
  properties: {
    message: {
      type: Object,
      value: {},
      observer(newVal, oldVal) {
        const arr = []
        const obj = newVal.ui.mcObj
        // obj.supportFeedbackChannels = [1,2,3,4,5]
        obj?.supportFeedbackChannels?.forEach(i => {
          arr.push({
            label: formatCN[i],
            value: i,
          })
        })
        this.setData({
          info: obj,
          tagsList: arr,
        })
      },
    },
    newMessageId: {
      type: String | Number,
      value: 0,
    },
  },

  data: {
    formatCN,
    emailOrPhone: '',
    mcObj: {},
    currentCode: null,
    showUpdateImage: false,
    showUpdate: false,
    info: {},
    tagsList: [],
  },
  methods: {
    copy(e) {
      wx.setClipboardData({
        data: e.currentTarget.dataset.code,
        success: res => {},
      })
    },
    selectTag(e) {
      console.log(e.currentTarget.dataset.val)
      this.setData({
        'info.supportFeedbackChannel': e.currentTarget.dataset.item.value,
      })
    },
    onUpdate() {
      const info = JSON.parse(JSON.stringify(this.data.info))
      this.triggerEvent('onUpdate', {
        info,
        cb: v => {
          const obj = { ...this.data.info, ...v }
          this.setData({
            info: obj,
          })
        },
      })
    },
    selectType(e) {
      this.setData({
        'info.supportFeedbackContact': e.detail.value,
      })
    },
    endMessage() {
      let conversation = JSON.parse(wx.getStorageSync('conversation'))
      common.invokeAPI(
        `${getApp().globalData.domain}api/assistant2/session/endMessage`,
        { targetId: conversation.target },
        {
          successCallback: res => {},
          errorCallback: () => {},
        }
      )
    },
    onSubmit() {
      if (!this.data.info.supportFeedbackChannel && this.data.info.supportFeedbackChannel !== 0) {
        wx.showToast({
          title: '请选择接收方式',
          icon: 'error',
        })
        return
      }
      if (
        (this.data.info.supportFeedbackChannel == '2' || this.data.info.supportFeedbackChannel == '3' || this.data.info.supportFeedbackChannel == '3') &&
        !this.data.info.supportFeedbackContact
      ) {
        wx.showToast({
          title: '请输入' + formatCN[this.data.info.supportFeedbackChannel],
          icon: 'error',
        })
        return
      }
      let conversation = JSON.parse(wx.getStorageSync('conversation'))
      const { complaintType, attachments, complaintTypeId, description, workOrderNo } = this.data.info
      const params = {
        complaintType,
        attachments,
        complaintTypeId,
        description,
        workOrderNo,
        messageId: this.data.message.messageId,
        supportFeedbackChannels: this.data.info.supportFeedbackChannel,
        supportFeedbackContact: this.data.info.supportFeedbackContact,
        mallId: getApp().globalData.mallId,
        targetId: conversation.target,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/assistant2/workOrder/update`, params, {
        successCallback: res => {
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            this.setData({
              'info.workOrderStatus': 0,
            })
            this.endMessage()
            this.triggerEvent('tracingFileSubmit')
          } else {
            wx.showToast({
              title: res?.d?.msg,
              icon: 'error',
            })
          }
        },
        errorCallback: error => {
          console.log('error', error)
        },
      })
    },
  },
})
