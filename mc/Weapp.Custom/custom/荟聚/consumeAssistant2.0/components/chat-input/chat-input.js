const MIN_VOICE_TIME = 1,
  MAX_VOICE_TIME = 60,
  START_TIME_DOWN = 54,
  status = {
    START: 1,
    SUCCESS: 2,
    CANCEL: 3,
    SHORT: 4,
    FAIL: 5,
    UNAUTH: 6,
  },
  EVENT = {
    EXTRA_CLICK: 'extraClickEvent',
    EXTRA_ITEM_CLICK: 'extraItemClickEvent',
    VOICE_RECORD: 'voiceRecordEvent',
    SEND_MESSAGE: 'sendMessageEvent',
  }
var plugin = null
import common from '../../../../utils/common'
Component({
  properties: {
    chatConnection: {
      type: Boolean,
      value: false,
    },
    minVoiceTime: {
      type: Number,
      value: MIN_VOICE_TIME,
    },
    maxVoiceTime: {
      type: Number,
      value: MAX_VOICE_TIME,
    },
    startTimeDown: {
      type: Number,
      value: START_TIME_DOWN,
    },
    tabBarHeight: {
      type: Number,
      value: 0,
    },
    format: {
      type: String,
      value: 'mp3',
    },
    isLoading: {
      type: Boolean,
      value: false,
    },
    isAi: {
      type: Boolean,
      value: false,
    },
    chatStatus: {
      type: String | Number,
      value: '1',
    },
    extraArray: {
      type: Array,
      value: [],
    },
    functionConfigObj: {
      type: Object,
      value: {
        commonFunctions: [],
      },
    },
    isFirstLoadChat: {
      type: Boolean,
      value: false,
      observer: function(newVal, oldVal) {
        if (newVal) {
          this.showCommonFn()
        }
      },
    },
    messageLen: {
      type: Number,
      value: 0,
    },
    hasCard: {
      type: Boolean,
      value: true,
    },
  },
  data: {
    showStop: false,
    windowHeight: 0,
    windowWidth: 0,
    cancelLineYPosition: 0,
    _startTimeDown: START_TIME_DOWN,
    timer: -1,
    singleVoiceTimeCount: 0,
    textMessage: '',
    voiceObj: { moveToCancel: false },
    extraObj: {
      chatInputShowExtra: false,
      chatInputExtraArr: [],
    },
    subscribeMessageConfig: [
      {
        msgkey: 1601,
        template: null,
      },
    ],
    inputStatus: 'text',
    inputValueEventTemp: '',
    commonFunctionArr: [],
    showCommonFunction: false,
    showUploadImg: false,
    domain: getApp().globalData.domain,
    iptHeight: 0,
    KeyboardHeight: 0,
    isLogin: false,

    uploadImgArr: [
      {
        text: '拍照',
        img: 'icona-017_tubiao_shipin',
      },
      {
        text: '图片',
        img: 'icona-018_tubiao_zhaopian',
      },
      {
        text: '视频',
        img: 'icona-016_tubiao_shipin',
      },
    ],
    name: '消费助手',
    hotZone: {},
    inHotZone: false,
    startX: 0,
    startY: 0,
    voiceStatus: true,
    touchStatus: 'end',
    isCancel: false,
    isVoiceTransfrom: false,
  },

  observers: {
    extraArray(value) {
      this.setData({
        'extraObj.chatInputExtraArr': value || [],
      })
    },
    startTimeDown(startTimeDown) {
      const data = this.data
      data._startTimeDown = startTimeDown && startTimeDown < data.maxVoiceTime && startTimeDown > 0 ? startTimeDown : START_TIME_DOWN
    },
  },
  reay() {},
  methods: {
    goOpenCard() {
      common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc`)
    },
    startNewChat() {
      if (this.data.isLoading || this.data.isVoiceTransfrom) return
      let conversation = JSON.parse(wx.getStorageSync('conversation'))
      let data = {
        targetId: conversation.target,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/assistant2/chat/v3/beginNewSession`, data, {
        successCallback: res => {
          if (res.m == 1 && res?.d?.bizCode == 1) {
            this.triggerEvent('startNewChat')
          } else {
            wx.showToast({
              title: res?.d?.msg || '开启新会话失败',
              icon: 'error',
            })
          }
          console.log(res)
        },
        errorCallback: res => {},
      })
    },
    getNodeCoordinates: function() {
      const query = wx.createSelectorQuery().in(this)
      query.select('#ipt_bottom_main').boundingClientRect()
      query.selectViewport().scrollOffset()
      query.exec(res => {
        const node = res[0]
        const viewport = res[1]
        if (node) {
          this.data.hotZone = {
            left: node.left,
            top: node.top,
            right: node.right,
            bottom: node.bottom,
            width: node.width,
            height: node.height,
          }
        } else {
          console.log('未找到指定节点')
        }
      })
    },
    startVoice() {},
    formatImgUrl(path) {
      return path.includes('http') ? path : common.formatImgUrl(path)
    },
    showUploadImgFn() {
      this.setData({
        showUploadImg: !this.data.showUploadImg,
        showCommonFunction: false,
      })
    },
    showCommonFn() {
      this.setData({
        showCommonFunction: !this.data.showCommonFunction,
      })
    },
    getRecordStatus() {
      return { ...status }
    },
    closeExtraView() {
      this.setData({
        showUploadImg: false,
        showCommonFunction: false,
      })
    },
    _chatInput$extra$click$event() {
      const isShow = !this.data.extraObj.chatInputShowExtra
      this.setData(
        {
          'extraObj.chatInputShowExtra': isShow,
        },
        () => {
          this.triggerEvent(EVENT.EXTRA_CLICK, { isShow }, {})
        }
      )
    },
    _triggerVoiceRecordEvent({ status, dataset }) {
      this.triggerEvent(EVENT.VOICE_RECORD, { recordStatus: status, ...dataset }, {})
    },
    _long$click$voice$btn(e) {},
    _dealVoiceLongClickEventWithHighVersion() {},
    _send$voice$move$event(e) {},
    _send$voice$move$end$event(e) {},
    gotoLogin() {
      let { domain, mallId } = getApp().globalData
      common.goAuthPage(`${domain}a/view/assistant2/${mallId}/index`)
    },
    changeInputStatus() {
      let plugins = true
      if (this.data.isVoiceTransfrom) return
      if (!plugin) {
        try {
          plugin = requirePlugin('WechatSI')
        } catch (e) {
          console.log(e)
          plugins = false
        }
        if (!plugins) {
          wx.showToast({
            title: '同声传译插件不可用',
            icon: 'none',
          })
          return
        }
      }
      wx.getSetting({
        success: res => {
          console.log(res)
          if (!res.authSetting['scope.record']) {
            wx.authorize({
              scope: 'scope.record',
              success: res => {
                // 用户已经同意小程序使用录音功能，后续调用 wx.startRecord 接口不会弹窗询问
                this.setData({
                  inputStatus: this.data.inputStatus == 'text' ? 'voice' : 'text',
                })
                this.getNodeCoordinates()
              },
              fail(res) {
                wx.showModal({
                  title: '提示',
                  content: '需要访问你的麦克风',
                  success(res) {
                    if (res.confirm) {
                      wx.openSetting({
                        success(res) {
                          console.log(res.authSetting)
                        },
                      })
                    } else if (res.cancel) {
                      console.log('用户点击取消')
                    }
                  },
                })
              },
            })
          } else {
            this.setData({
              inputStatus: this.data.inputStatus == 'text' ? 'voice' : 'text',
            })
            this.getNodeCoordinates()
          }
        },
      })
    },

    _initVoiceData() {
      const { windowWidth, windowHeight } = this.data,
        width = windowWidth / 2.6
      this.setData({
        // 'inputStatus': 'text',
        windowHeight: windowHeight,
        windowWidth: windowWidth,
        'voiceObj.status': 'end',
        'voiceObj.startStatus': 0,
        'voiceObj.voicePartWidth': width,
        'voiceObj.moveToCancel': false,
        'voiceObj.voicePartPositionToBottom': (windowHeight - width / 2.4) / 2,
        'voiceObj.voicePartPositionToLeft': (windowWidth - width) / 2,
      })
    },
    _delayDismissCancelView() {
      setTimeout(() => {
        if (this.data.voiceObj.status !== 'start') {
          this.setData({
            'voiceObj.showCancelSendVoicePart': false,
            'voiceObj.status': 'end',
          })
        }
      }, 1000)
    },
    _endRecord() {},
    _chatInput$bind$focus$event(e) {
      common.saAddEventArg({
        eventarg: '0af16e',
        iconname: '对话框',
        ua_type: 1,
      })
      this.setData({
        inputType: 'text',
      })
      this.closeExtraView()
      this.triggerEvent('onInputFocus')
      this.getHeight(e)
    },
    _chatInput$send$text$message(e) {
      this.setData(
        {
          textMessage: '',
          inputValueEventTemp: '',
        },
        () => {
          this.triggerEvent(EVENT.SEND_MESSAGE, { value: e.detail.value })
        }
      )
    },
    _chatInput$bind$blur$event() {
      setTimeout(() => {
        let obj = {}
        if (!this.data.inputValueEventTemp) {
          this.data.inputValueEventTemp = ''
          obj['inputType'] = 'none'
        }
        obj['extraObj.chatInputShowExtra'] = false
        this.setData(obj)
      })
      this.setData({
        iptHeight: 0,
      })
    },
    _chatInput$send$text$message02() {
      common.saAddEventArg({
        eventarg: '8a26d3',
        iconname: '对话框发送按钮',
        ua_type: 1,
      })
      this.setData(
        {
          textMessage: '',
          inputType: 'none',
        },
        () => {
          if (!!this.data.inputValueEventTemp) {
            this.triggerEvent(EVENT.SEND_MESSAGE, { value: this.data.inputValueEventTemp })
            this.setData({
              inputValueEventTemp: '',
            })
          }
        }
      )
    },
    _chatInput$getValue$event(e) {
      const {
        detail: { value: textMessage },
      } = e
      this.setData({
        inputValueEventTemp: textMessage,
      })
    },
    _chatInput$extra$item$click$event(e) {
      const {
        currentTarget: { dataset },
      } = e
      this.triggerEvent(EVENT.EXTRA_ITEM_CLICK, { ...dataset }, {})
    },
    _setVoiceListener() {},
    _checkRecordAuth(cbOk, cbError) {},
    getFunctionConfig() {
      let data = {
        mallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/assistant2/common/getFunctionConfig`, data, {
        method: 'GET',
        successCallback: res => {
          console.log(res)
          if (res.m == 1 && res.d && res.d.data) {
            this.setData({
              commonFunctionArr: res.d.data.commonFunctions.map(item => {
                item.logo = this.formatImgUrl(item.logo, null, null, null, null, 100, 'png')
                return item
              }),
              name: res.d.data.displayName,
            })
          }
        },
        errorCallback: error => {},
      })
    },
    shopNav(e) {
      this.setData({
        textMessage: e.currentTarget.dataset.text,
        inputValueEventTemp: e.currentTarget.dataset.text,
        inputStatus: 'text',
      })
    },
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    sendGuideMsg() {
      this.triggerEvent(EVENT.SEND_MESSAGE, { value: '游逛指南' })
    },
    stopKfReception() {
      let conversation = JSON.parse(wx.getStorageSync('conversation'))
      let data = {
        targetId: conversation.target,
      }
      common.invokeAPI(`${this.data.domain}api/assistant2/session/stopKfReception`, data, {
        successCallback: res => {
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            wx.showToast({
              title: '操作成功',
            })
            this.triggerEvent('stopKfReception')
          } else if (res.m == 1 && res.d && res.d.bizCode == 1202) {
            this.triggerEvent('stopKfReception')
          } else {
            wx.showToast({
              title: res?.d?.msg || '操作失败',
              icon: 'error',
            })
          }
        },
        errorCallback: error => {
          console.log(error)
        },
      })
    },
    // 结束留言
    async stopLeaveMsg() {
      let conversation = JSON.parse(wx.getStorageSync('conversation'))
      let data = {
        targetId: conversation.target,
      }
      common.invokeAPI(`${this.data.domain}api/assistant2/session/endMessage`, data, {
        successCallback: res => {
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            wx.showToast({
              title: '操作成功',
            })
            this.triggerEvent('endMessage')
          } else if (res.m == 1 && res.d && res.d.bizCode == 1202) {
            this.triggerEvent('endMessage')
          } else {
            wx.showToast({
              title: res?.d?.msg,
              icon: 'error',
            })
          }
        },
        errorCallback: error => {
          console.log(error)
        },
      })
    },
    showStopFn() {
      // this.setData({
      //   showStop: true
      // })
      this.stopKfReception()
    },
    touchIptStart(e) {
      console.log(Date.now(), 'start》》》》》')
      if (this.data.inputStatus != 'voice' || !this.data.voiceStatus || this.data.isLoading || this.data.isVoiceTransfrom) return
      this.data.touchStatus = 'preStart'
      if (this.data.touchStatus == 'preStart') {
        this.data.touchStatus = 'start'
        const touch = e.touches[0]
        // 更新热区检查
        this.checkHotZone(touch.clientX, touch.clientY)
        this.translateText()
      }
    },
    translateText() {
      if (this.data.touchStatus != 'start') return
      if (this.manager) {
        wx.showToast({
          title: this.data.isCancel ? '识别取消中，请稍后' : '语音识别中，请稍后',
          icon: 'none',
        })
        this.touchIptEnd()
        return
      }
      this.manager = plugin.getRecordRecognitionManager()
      this.manager.onStop = res => {
        console.log(this.data.isCancel, '>>>>>', res.result && !this.data.isCancel)
        if (res.result && !this.data.isCancel) {
          this.triggerEvent('sendMessageEvent', { value: res.result, type: 2 })
        }
        this.setData({
          isCancel: false,
          isVoiceTransfrom: false,
        })
        this.manager = null
      }
      this.manager.onStart = res => {
        console.log('成功开始录音识别', res)
      }
      this.manager.onError = res => {
        console.log('录音识别错误', res)
        this.manager = null
        this.setData({
          isCancel: false,
          isVoiceTransfrom: false,
        })
        this.touchIptEnd()
      }
      this.manager.start({ duration: 10000 })
      if (this.data.inputStatus != 'voicing') {
        this.setData({
          inputStatus: 'voicing',
        })
      }
    },
    touchIptMove(e) {
      if (this.data.inputStatus == 'text' || this.data.isLoading || this.data.isVoiceTransfrom) return
      const touch = e.touches[0]
      if (this.data.inHotZone) {
        // 在热区内移动的逻辑
        console.log('热区内移动')
        // 这里可以添加你想要的操作
        if (this.data.inputStatus != 'voicing') {
          this.setData({
            inputStatus: 'voicing',
          })
        }
      } else {
        // 如果移动到热区外，执行touchEnd逻辑
        if (this.data.touchStatus == 'end') return
        console.log('移动到热区外')
        // this.touchIptEnd();
        if (this.data.inputStatus != 'warnVoicing') {
          this.setData({
            inputStatus: 'warnVoicing',
          })
          wx.vibrateShort({
            type: 'medium',
            success() {
              console.log('调用成功')
            },
          })
        }
      }
      // 更新热区检查
      this.checkHotZone(touch.clientX, touch.clientY)
    },
    checkHotZone(x, y) {
      const { left, right, top, bottom } = this.data.hotZone
      const inHotZone = x >= left && x <= right && y >= top + 10 && y <= bottom
      this.data.inHotZone = inHotZone
    },
    touchIptEnd(e) {
      console.log(Date.now(), 'end》》》》》')

      this.data.touchStatus = 'end'
      if (this.data.inputStatus != 'voice') {
        this.setData({
          inputStatus: 'voice',
        })
      }
      if (this.data.inputStatus == 'text') return
      if (!this.data.inHotZone && !this.data.isCancel && this.manager) {
        this.setData({
          isCancel: true,
        })
      }
      if (this.data.inputStatus != 'voice') {
        this.setData({
          inputStatus: 'voice',
        })
      }
      if (!this.data.isVoiceTransfrom && this.manager) {
        this.setData({
          isVoiceTransfrom: true,
        })
      }
      if (this.manager) {
        this.manager.stop()
        console.log('>>>>>>>>>.stop')
      }
    },

    _click(e) {
      console.log(e)
    },

    getHeight(e) {},
    closeStop() {
      this.setData({
        showStop: false,
      })
    },
    transferService() {
      let conversation = JSON.parse(wx.getStorageSync('conversation'))
      let data = {
        targetId: conversation.target,
      }
      common.invokeAPI(`${this.data.domain}api/assistant2/session/kfReception`, data, {
        successCallback: res => {
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            wx.showToast({
              title: '操作成功',
            })
            this.triggerEvent('refreshLoginData', { targetId: conversation.target })
          } else {
            wx.showToast({
              title: res.e,
              icon: 'error',
            })
          }
        },
        errorCallback: error => {
          console.log(error)
        },
      })
    },
  },
  lifetimes: {
    created() {
      const { windowHeight, windowWidth } = wx.getSystemInfoSync()
      if (!windowHeight || !windowWidth) {
        console.error('没有获取到手机的屏幕尺寸：windowWidth', windowWidth, 'windowHeight', windowHeight)
        return
      }
      this.data.windowHeight = windowHeight
      this.data.windowWidth = windowWidth
      this.data.cancelLineYPosition = windowHeight * 0.12
      this._dealVoiceLongClickEventWithHighVersion()
      this._setVoiceListener()
      // this.getFunctionConfig()
    },
    ready() {
      this.getNodeCoordinates()
    },
    attached() {
      this._initVoiceData()

      let isShowCommonFunction = wx.getStorageSync('_isShowCommonFunction')
      wx.getSystemInfo({
        success: res => {
          this.platform = res.platform
        },
      })
      this.setData({
        isLogin: common.isLogin(),
      })
    },
    detached() {
      clearInterval(this.data.timer)
    },
  },
})
