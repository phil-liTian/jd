// pages/list/list.js
import UI from './ui'
import VoiceManager from './msg-type/voice-manager'
import wfc from '../../wfc/client/wfc'
import ConversationInfo from '../../wfc/model/conversationInfo'
import TextMessageContent from '../../wfc/messages/textMessageContent'
import mcImageMessageContent from '../../wfc/messages/mcImageMessageContent'
import mcMessageContent from '../../wfc/messages/mcMessageContent'
import EventType from '../../wfc/client/wfcEvent'
import Conversation from '../../wfc/model/conversation'
import ConnectionStatus from '../../wfc/client/connectionStatus.js'
import ImageMessageContent from '../../wfc/messages/imageMessageContent'
import SoundMessageContent from '../../wfc/messages/soundMessageContent'
import MessageStatus from '../../wfc/messages/messageStatus'
import NotificationMessageContent from '../../wfc/messages/notification/notificationMessageContent'
import { numberValue, longValue, stringValue } from '../../wfc/util/longUtil'
import { timeFormat } from '../../utils/time'
import CallStartMessageContent from '../../wfc/av/messages/callStartMessageContent'
import ConferenceInviteMessageContent from '../../wfc/av/messages/conferenceInviteMessageContent'
import login from './login'
import common from '../../../../utils/common.js'
import commonUtils from '../../../../utils/util/util.js'
var siteCommon = require('../../../../utils/config/site')
const master = require('../../../../utils/app/master.js')
const cDomain = commonUtils.getDomainArr(getApp().globalData.domain)
let env = cDomain.env
let popupCb = null
/**
 * 聊天页面
 */
Page(
  master.build({
    conversation: {},
    /**
     * 页面的初始数据
     */
    data: {
      showUpdateImage: false,
      showUpdate: false,
      isLogin: false,
      KeyboardHeight: 0,
      textMessage: '',
      chatItems: [],
      latestPlayVoicePath: '',
      chatStatue: 'open',
      domain: getApp().globalData.domain,
      mallId: getApp().globalData.mallId,
      extraArr: [],
      scrollIntoView: '',
      newMessageId: 0,
      isLoading: false,
      isAi: true,
      chatStatus: '1', // 1: ai, 2: 人工， 3： 留言
      loadingObj: {
        isLoading: true,
        messageContent: {},
        ui: {
          showTime: false,
          time: '19:10',
          headUrl: 'https://i1.mallcoo.cn/sp_mall/79y6g97d-bfd9-4dc1-8d16-110e830e5458.png',
          isMy: false,
          isPlaying: false,
          isLoading: true,
          sendStatus: 'success',
          content: '',
          type: 'text',
        },
      },
      loadingImgObj: {
        isLoading: true,
        messageContent: {},
        content: '',
        ui: {
          showTime: false,
          time: '19:10',
          headUrl: '',
          mcType: 1300,
          isMy: true,
          isPlaying: false,
          isLoading: false,
          sendStatus: 'sending',
          content: '',
          type: '',
        },
      },
      subscribeMessageConfig: [
        {
          msgkey: 1600,
          template: null,
        },
      ],
      firstLoad: true,
      freshStatus: false,
      showHistroy: false,
      enabledStatus: true,
      chatEndId: 0,
      chatConnection: false,
      failMessageArray: [],
      isFirstLoadChat: false,
      commonFnCheckStatus: false,
      scrollTopVal: 0,
      userAvatar: 'https://i1.mallcoo.cn/sp_mall/79y6g97d-bfd9-4dc1-8d16-110e830e5458.png',
      fileTypeObj: {
        zip: 'https://i1.mallcoo.cn/sp_mall/70q88c4d-317b-45ee-8e40-fb3aefb72313.png',
        xlsx: 'https://i1.mallcoo.cn/sp_mall/7fq389a8-5774-45c4-a773-a59a892d0840.png',
        xls: 'https://i1.mallcoo.cn/sp_mall/7fq389a8-5774-45c4-a773-a59a892d0840.png',
        mp: 'https://i1.mallcoo.cn/sp_mall/76q484ff-2467-490e-974f-5136c07219e2.png',
        pdf: 'https://i1.mallcoo.cn/sp_mall/75q18af3-3b26-4526-ba73-e5dff3e43e04.png',
        ppt: 'https://i1.mallcoo.cn/sp_mall/75q38e3f-c554-4ae4-b815-9d4a88f9c6c8.png',
        txt: 'https://i1.mallcoo.cn/sp_mall/75q286f1-a7b1-4892-bd07-99b5401287c9.png',
        docx: 'https://i1.mallcoo.cn/sp_mall/7fq48e24-f6d2-4f59-b5ca-0a42ff7c36ad.png',
        doc: 'https://i1.mallcoo.cn/sp_mall/7fq48e24-f6d2-4f59-b5ca-0a42ff7c36ad.png',
      },
      scrollAnimationStatus: false,
      messageBoxShow: false,
      parkPopShow: false,
      commentObj: {
        show: false,
        muid: 0,
      },
      functionConfigObj: {},
      unread: false,
      hasCard: true,
      subMsgStatus: false,
      paddingTop: getApp().globalData.statusBarHeight + 44 + 'px',
      displayStatus: true,
      tagsList: [
        {
          label: '电话',
          value: '0',
        },
        {
          label: '短信',
          value: '1',
        },
        {
          label: '邮件',
          value: '2',
        },
        {
          label: '微信公众号消息',
          value: '3',
        },
        {
          label: '小程序订阅消息',
          value: '4',
        },
      ],
      currentCode: 1,
      showGenerateBtn: false,
      updateInfo: {},
      popupBaseData: {},
    },
    showMessageBox() {
      this.setData({
        messageBoxShow: !this.data.messageBoxShow,
        unread: false,
      })
    },
    startNewChat() {},
    gotoLogin() {},

    onReceiveMessage(msg) {
      if (!msg.conversation.equal(this.conversation)) {
        return
      }
      wfc.clearConversationUnreadStatus(this.conversation)
      this.showMessageList()
    },

    onSendMessage(msg) {
      if (!msg.conversation.equal(this.conversation)) {
        return
      }
      this.showMessageList()
    },

    onMessageStatusUpdate(msg) {
      if (!msg.conversation.equal(this.conversation)) {
        return
      }
      this.showMessageList()
    },
    transferService() {
      let conversation = JSON.parse(wx.getStorageSync('conversation'))
      let data = {
        targetId: conversation.target,
      }
      common.invokeAPI(`${this.data.domain}api/assistantstd/robot/kfReception`, data, {
        successCallback: res => {
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            wx.showToast({
              title: '操作成功',
            })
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
    async _click1() {
      if (!this.data.subMsgStatus && common.isLogin()) {
        let result = await this.requestSubscribeMessageByMsgkey(1600)
        this.setData({
          subMsgStatus: true,
        })
      }
    },

    onRecallMessage(operator, messageUid) {
      let msg = wfc.getMessageByUid(messageUid)
      if (!msg.conversation.equal(this.conversation)) {
        return
      }
      this.showMessageList()
    },
    onConnnectionStatusChange(status) {
      console.log(status, '---------------')
      if (status === ConnectionStatus.ConnectionStatusConnected) {
        this.connectReady = true
        this.showMessageList()
        this.setData({
          chatConnection: false,
        })
      }
      if (status == ConnectionStatus.ConnectionStatusConnecting || status == ConnectionStatus.ConnectionStatusUnconnected) {
        this.setData({
          chatConnection: true,
        })
      }
      if (
        status === ConnectionStatus.ConnectionStatusLogout ||
        status === ConnectionStatus.ConnectionStatusRejected ||
        status === ConnectionStatus.ConnectionStatusKickedOff ||
        status === ConnectionStatus.ConnectionStatusTokenIncorrect ||
        status === ConnectionStatus.ConnectionStatusSecretKeyMismatch ||
        status === ConnectionStatus.ConnectionStatusServerDown
      ) {
        console.log('reLaunch login page, connectionStatus', status)
        wx.clearStorage()
        console.log('退登了')
        common.goHomePage()
      }
    },

    /**
     * 生命周期函数--监听页面加载
     */
    async onLoad(options) {
      this.init()
      const data = await this.getPopupData()
      this.setData({
        popupBaseData: data,
      })
      wx.onKeyboardHeightChange(res => {
        this.setData({
          KeyboardHeight: res.height,
        })
        wx.pageScrollTo({ scrollTop: 100000, duration: 300 })
      })
    },
    setTop(chatItem, scrollAnimationStatus) {
      chatItem = chatItem ? chatItem : this.data.chatItems
      if (this.data.displayStatus) {
        let index = chatItem.reverse().findIndex(item => {
          return item?.content?.type == 1010
        })
        if (index != -1 && chatItem[index].timeNum >= this.data.newMessageId) {
          this.setData(
            {
              scrollIntoView: `chatId${chatItem[index].messageId}`,
            },
            () => {
              setTimeout(() => {
                this.canScroll = true
              }, 1000)
            }
          )
        } else {
          this.setData({
            displayStatus: false,
          })
        }

        return
      } // 如果显示状态为false，则不进行滚动
      if (scrollAnimationStatus) {
        this.setData({
          scrollAnimationStatus: true,
          scrollTopVal: chatItem.length * 9999,
        })
      } else {
        this.setData({
          scrollTopVal: chatItem.length * 9999,
        })
      }
    },
    async init() {
      console.log('onLoad1')
      this.setData({
        chatConnection: true,
      })
      this.showMessageList = login.debounce(this.showMessageList)
      this.setTop = login.debounce(this.setTop, 100)
      // this.onScroll = login.debounce(this.onScroll, 100)
      // 拉取配置信息
      await this.getFunctionConfig()
      this.getUserInfo()
      let conversation = await login.login()
      console.log('onLoad2')
      const conversationJson = JSON.parse(conversation)
      // 触发欢迎语
      this.eventTrigger(conversationJson)
      this.getUnReadCount()
      this.setData({
        pageHeight: wx.getSystemInfoSync().windowHeight,
        isLogin: common.isLogin(),
      })
      this.conversation = Object.assign(new Conversation(), conversationJson)
      const conversationInfo = new ConversationInfo()
      conversationInfo.conversation = this.conversation

      // wx.setNavigationBarTitle({
      //   title: conversationInfo.title() || '',
      // })

      this.UI = new UI(this)
      this.voiceManager = new VoiceManager(this)

      // this.UI.updateChatStatus('正在聊天中...');
      wfc.eventEmitter.on(EventType.ConnectionStatusChanged, this.onConnnectionStatusChange)
      wfc.eventEmitter.on(EventType.ReceiveMessage, this.onReceiveMessage)
      wfc.eventEmitter.on(EventType.SendMessage, this.onSendMessage)
      wfc.eventEmitter.on(EventType.MessageStatusUpdate, this.onMessageStatusUpdate)
      wfc.eventEmitter.on(EventType.RecallMessage, this.onRecallMessage)
      if (wfc.getConnectionStatus() == 1) {
        this.showMessageList()
        this.setData({
          chatConnection: false,
        })
        // 设置标题
      }
    },
    // 获取常用功能，主题等配置
    getFunctionConfig() {
      return new Promise((resolve, reject) => {
        let data = {
          mallId: getApp().globalData.mallId,
        }
        common.invokeAPI(getApp().globalData.domain + 'api/assistantstd/common/getFunctionConfig', data, {
          method: 'get',
          successCallback: res => {
            if (res.m == 1 && res.d && res.d.bizCode == 1) {
              let data = res.d.data
              data.commonFunctions = data.commonFunctions.map(item => {
                item.logo = this.formatImgUrl(item.logo)
                return item
              })
              this.setData({
                functionConfigObj: {
                  ...res.d.data,
                  logo: this.formatImgUrl(res.d.data.logo),
                },
              })
            }
            resolve()
          },
          errorCallback: res => {
            console.log(res)
            resolve()
          },
        })
      })
    },

    onUnload() {
      this.voiceManager.stopAllVoicePlay(true)

      wfc.eventEmitter.removeListener(EventType.ReceiveMessage, this.onReceiveMessage)
      wfc.eventEmitter.removeListener(EventType.SendMessage, this.onSendMessage)
      wfc.eventEmitter.removeListener(EventType.MessageStatusUpdate, this.onMessageStatusUpdate)
      wfc.eventEmitter.removeListener(EventType.RecallMessage, this.onRecallMessage)
      clearTimeout(getApp().globalData.messageTimer)
    },
    awaitShowMessage() {
      wfc.onForeground()
      // this.showMessageList()
    },

    onShow() {
      this.getPopupData()
      this.data.firstLoad = true
      if (this.conversation) {
        this.awaitShowMessage()
      }
      // 触发欢迎语
      this.eventTrigger()
    },
    eventTrigger() {
      console.log(getApp().globalData.aassistantConversationData, '>>>>>')
      let conversationText = getApp().globalData.assistantConversationData || wx.getStorageSync('conversation')
      console.log('触发欢迎语拿数据', conversationText)
      if (!conversationText) return
      let conversation = getApp().globalData.assistantConversationData || JSON.parse(wx.getStorageSync('conversation'))
      let data = {
        code: 'VisitHomePage',
        mallId: getApp().globalData.mallId,
        params: {
          targetId: conversation.target,
        },
      }
      console.log(data, '触发欢迎语接口')
      common.invokeAPI(getApp().globalData.domain + 'api/assistantstd/user/eventTrigger', data, { successCallback() {}, errorCallback() {} })
    },
    onReady() {
      this.chatInput = this.selectComponent('#chatInput')
    },
    loadOldMessages() {
      console.log('加载历史消息')
      if (this.data.enabledStatus) {
        // this.refresherrefresh(true)
        return
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      let messages = this.data.chatItems
      let beforeUid = messages.length > 0 ? messages[0].messageUid : 0
      let beforeId = messages.length > 0 ? messages[0].messageId : 0
      wfc.getMessagesV2(
        this.conversation,
        beforeId,
        true,
        20,
        '',
        msgs => {
          console.log(
            'msgs',
            msgs.filter(item => item.content.type === 1012)
          )

          if (msgs.length > 0) {
            let uiMsgs = this.messagesToUiMessages(msgs, true)

            this.handleHistoryData(uiMsgs)
            uiMsgs = uiMsgs.concat(messages)
            this.setData(
              {
                chatItems: uiMsgs,
                scrollAnimationStatus: false,
                scrollIntoView: `${messages.length > 0 ? 'chatId' + messages[0].messageId : ''}`,
              },
              () => {
                wx.hideLoading()
              }
            )
          } else {
            wfc.loadRemoteConversationMessages(
              this.conversation,
              [],
              beforeUid,
              50,
              msgs => {
                if (msgs.length > 0) {
                  let uiMsgs = this.messagesToUiMessages(msgs, true)
                  this.handleHistoryData(uiMsgs)
                  uiMsgs = uiMsgs.concat(messages)
                  console.log('uiMsgs', uiMsgs.slice(0, 10))
                  console.log(
                    'uiMsgs',
                    uiMsgs.filter(v => v.content?.type === 1012)
                  )

                  this.setData(
                    {
                      chatItems: uiMsgs,
                      scrollAnimationStatus: false,
                      scrollIntoView: `${messages.length > 0 ? 'chatId' + messages[0].messageId : ''}`,
                    },
                    () => {
                      wx.hideLoading()
                    }
                  )
                }
              },
              errorCode => {
                wx.hideLoading()
                console.log('load remote message error', errorCode)
              }
            )
          }
        },
        err => {}
      )
    },

    onMessageLongTap(e) {
      let msg = e.currentTarget.dataset.item
      this.copyMessage(msg)
    },

    deleteMessage(msg) {
      wfc.deleteMessage(msg.messageId)
      this.showMessageList()
    },
    async openOcr() {
      try {
        await this.getVersion()
        if (this.data.version == 'V2') {
          this.selectComponent('#ocrComponent').openOcr()
        } else {
          common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegral`)
        }
      } catch {
        common.goRoutePage(`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfintegral`)
      }
    },
    getVersion() {
      return new Promise((resolve, reject) => {
        const self = this
        common.invokeAPI(
          getApp().globalData.domain + 'api/photobonus/Ticket/GetBonusVersion',
          {
            mallId: getApp().globalData.mallId,
          },
          {
            successCallback(res) {
              if (res?.d?.data) {
                this.data.version = res.d.data
                resolve()
              }
              reject()
            },
            errorCallback(res) {
              reject()
            },
          }
        )
      })
    },
    copyMessage(msg) {
      // wx.setClipboardData({
      //   data: msg.ui.content,
      //   success (res) {
      //     console.log(res)
      //   }
      // })
    },

    recallMessage(msg) {
      wfc.recallMessage(
        msg.messageUid,
        () => {
          this.showMessageList()
          console.log('recall message success')
        },
        errorCode => {
          console.log('recall message failed')
        }
      )
    },
    resendMsgEvent(e) {
      let index = e.currentTarget.dataset.resendIndex
      let failMessage = this.data.chatItems[index]
      let arr = [failMessage.messageId]
      let failMessageArray = this.data.failMessageArray
      this.data.failMessageArray = [...new Set([...arr, ...failMessageArray])]
      wfc.deleteMessage(failMessage.messageId)
      let textMsgContent = new TextMessageContent(failMessage.ui.content)
      console.log(textMsgContent, '重发消息')
      this.sendMessage(textMsgContent)
    },
    onSendMessageEvent(e) {
      console.log(e, 'eeeeeee')
      // let lastChatItem = this.data.chatItems[this.data.chatItems.length - 1]
      // if (this.data.isLoading || (lastChatItem?.ui && lastChatItem.ui.type == 'mc' && !lastChatItem.ui.content)) return
      if (this.data.isLoading) return

      if (this.data.chatStatus == 1) {
        this.setData({
          isLoading: true,
        })
      }
      let content = e.detail.value.replace(/\s+/g, '')
      if (!content) {
        wx.showToast({
          title: '消息不能为空',
          icon: 'none',
        })
        return
      }
      if (this.data.chatStatus == 4) {
        wx.showToast({
          title: '排队中禁止发送消息',
          icon: 'error',
        })
      }
      let textMsgContent = new TextMessageContent(content)
      if (e.detail.type) {
        textMsgContent.extra = {
          origin: e.detail.type,
          contentCategory: 1,
        }
      } else {
        textMsgContent.extra = {
          origin: 1,
          contentCategory: 1,
        }
      }
      this.sendMessage(textMsgContent)
    },
    onVoiceRecordEvent(e) {
      console.log('onVoiceRecordEvent', e)
      const {
        detail: { recordStatus, duration, tempFilePath, fileSize },
      } = e
      if (recordStatus === 2) {
        let voiceMsgContent = new SoundMessageContent(tempFilePath, null, Math.floor(duration / 1000))
        this.sendMessage(voiceMsgContent)
      }
      this.voiceManager.stopAllVoicePlay(true)
    },
    /**
     * 点击extra中的item时触发
     * @param e
     */
    onExtraItemClickEvent(e) {
      let chooseIndex = parseInt(e.detail.index)
      let that = this
      switch (chooseIndex) {
        case 0:
        case 1:
        case 2:
          wx.chooseMedia({
            count: 1, // 默认9
            sizeType: ['compressed'],
            mediaType: chooseIndex === 0 || chooseIndex === 1 ? ['image'] : ['video'],
            sourceType: chooseIndex === 1 || chooseIndex === 2 ? ['album'] : ['camera'],
            success: res => {
              let tempFilePath = res.tempFiles[0]
              that.uploadFileToMc(tempFilePath, chooseIndex).then(res => {
                if (res) {
                  let imageMessageContent = new mcImageMessageContent(res.fullPath, chooseIndex)
                  this.sendMessage(imageMessageContent)
                } else {
                  wx.showToast({
                    title: '图片发送失败',
                    icon: 'none',
                  })
                }
              })
            },
          })
          break
        case 3:
          wx.chooseMessageFile({
            count: 1,
            type: 'file',
            success(res) {
              let tempFilePath = res.tempFiles[0]
              that.uploadFileToMc(tempFilePath, chooseIndex).then(res => {
                if (res) {
                  let imageMessageContent = new mcImageMessageContent(res.fullPath, chooseIndex)
                  this.sendMessage(imageMessageContent)
                } else {
                  wx.showToast({
                    title: '文件发送失败',
                    icon: 'none',
                  })
                }
              })
            },
            fail(res) {
              console.log(res)
            },
          })
          break
        default:
          break
      }
    },
    async uploadFileToMc(tempFile, chooseIndex) {
      let imgObj = { ...this.data.loadingImgObj }
      imgObj.ui.content = tempFile
      imgObj.content = {
        mentionedType: chooseIndex,
      }
      imgObj.ui.headUrl = this.data.userAvatar
      this.setData(
        {
          chatItems: [...this.data.chatItems, { ...imgObj }],
        },
        () => {
          this.setTop(this.data.chatItems)
        }
      )
      this.resetInputStatus()
      try {
        let data = await this.uploadFile(tempFile)
        return data
      } catch (e) {
        this.setData(
          {
            chatItems: [...this.data.chatItems.pop()],
          },
          () => {
            this.setTop(this.data.chatItems)
          }
        )
        return false
      }
    },
    uploadFile(data) {
      return new Promise((resolve, reject) => {
        wx.uploadFile({
          url: `https://upload3${env}.mallcoo.cn/`,
          filePath: data.tempFilePath,
          name: 'file',
          formData: {
            folder: 'sp_mall',
            authType: 3,
          },
          header: {
            'content-type': 'multipart/form-data', // 必须设置为多部分表单
            accept: '*/*',
            SSOCookie: 'ec051478-0f40-41fb-8377-6c013baba427',
          },
          success: res => {
            let data = JSON.parse(res.data)
            if (data.code == 1) {
              resolve(data)
            } else {
              reject(data)
            }
          },
          fail(err) {
            reject(err)
          },
        })
      })
    },
    /**
     * 点击extra按钮时触发
     * @param e
     */
    onExtraClickEvent(e) {
      console.log(e)
    },

    imageClickEvent(e) {
      let dataset = e.currentTarget.dataset
      wx.previewImage({
        current: dataset.url, // 当前显示图片的http链接
        urls: [dataset.url], // 需要预览的图片http链接列表
      })
    },
    fileClickEvent(e) {
      let dataset = e.currentTarget.dataset
      // dataset.url ='https://oss.mallcoo.cn/public/77q8a72f-3d55-4a3f-994b-d9fb2eb61f22.docx'
      console.log('文件下载中')
      const downloadTask = wx.downloadFile({
        url: dataset.url,
        success: res => {
          console.log(res, '下载成功')
          let fileTypeArr = ['doc', 'docx', 'xls', 'xlsx', 'ppt', 'pptx', 'pdf']
          let fileType = this.identifyFileFormat(dataset.url)
          if (res.statusCode === 200 && fileTypeArr.includes(this.identifyFileFormat(dataset.url))) {
            const filePath = res.tempFilePath
            wx.openDocument({
              filePath: filePath,
              showMenu: true,
              fileType: fileType,
              success: function(res) {
                console.log('打开文档成功')
              },
            })
          } else if (res.statusCode === 200) {
            wx.shareFileMessage({
              filePath: res.tempFilePath,
              success() {},
              fail: console.error,
            })
          } else {
            wx.showToast({
              title: '下载失败',
              icon: 'error',
            })
          }
        },
        fail: function(err) {
          console.error('Download failed:', err, err.code, err.message)
          wx.showToast({
            title: '下载失败',
            icon: 'error',
          })
        },
        complete(res) {
          console.log(res, '完成')
        },
      })
      downloadTask.onProgressUpdate(res => {
        console.log('下载进度', res.progress)
        console.log('已经下载的数据长度', res.totalBytesWritten)
        console.log('预期需要下载的数据总长度', res.totalBytesExpectedToWrite)
      })
    },

    chatVoiceItemClickEvent(e) {
      let dataset = e.currentTarget.dataset
      console.log('点击的语音Item包含的信息', dataset)
      this.voiceManager._playVoice({
        dataset,
      })
    },

    chatConferenceInviteItemClickEvent(e) {},

    /**
     * 自定义事件
     */
    voipCall(audioOnly) {},

    resetInputStatus() {
      this.chatInput.closeExtraView()
    },

    sendMessage(messageContent) {
      if (messageContent.extra) {
        messageContent.extra = {
          fromType: 1,
          ...messageContent.extra,
        }
      } else {
        messageContent.extra = {
          fromType: 1,
          contentCategory: 1,
        }
      }
      if (this.data.displayStatus) {
        this.setData({
          displayStatus: false,
        })
      }
      this.setData({
        showGenerateBtn: false,
      })
      messageContent.extra = JSON.stringify(messageContent.extra)
      this.resetInputStatus()
      wfc.sendConversationMessage(
        this.conversation,
        messageContent,
        null,
        () => {
          this.showMessageList()
        },
        () => {
          this.showMessageList()
        },
        () => {
          this.showMessageList()
        },
        () => {
          this.showMessageList()
        }
      )
    },
    onInputFocus() {
      if (this.data.displayStatus) {
        this.setData({
          displayStatus: false,
        })
      }
      this.setTop(this.data.chatItems)
    },
    showMessageList() {
      console.log('this.conversation', this.conversation)

      wfc.getMessagesV2(
        Object.assign(this.conversation, { type: 1 }),
        0,
        true,
        20,
        '',
        messages => {
          if (messages.length < 20) {
            console.log('消息少于20条', messages)
            if (messages.length === 0) {
              this.loadOldMessages()
              return
            }
          }
          console.log(messages, '##########')
          debugger
          let uiMsgs = this.messagesToUiMessages(messages)
          this.findChatStatus(uiMsgs)
          this.handleHistoryData(uiMsgs)
          console.log(this.data.isLoading)
          console.log(uiMsgs, '>>>>>>>>>uiMsgs<<<<<<<<')

          this.setData(
            {
              chatItems: this.data.isLoading ? [...uiMsgs, { ...this.data.loadingObj }] : [...uiMsgs],
            },
            () => {
              const { chatItems } = this.data
              // 1203 结束人工客服  1101正在转接人工客服 1002人工文案  1012工单
              let lastLng = chatItems.findLastIndex(item => item?.content?.type === 1002) // 找到最后一个连接人工的位置
              let lastObj = chatItems[lastLng]
              lastLng = lastLng === -1 ? 0 : lastLng + 1
              const newArr = chatItems.slice(lastLng, chatItems.length)
              const userSendCount = newArr.filter(i => {
                const obj = JSON.parse(i?.content?.extra || '{}')
                return obj.contentCategory == 1
              }) //用户是否留过言
              const last = newArr[newArr.length - 1]
              const isWorkOrder = last?.content?.type === 1012 && last?.ui?.mcObj?.workOrderStatus !== 0
              if (userSendCount.length > 0 && !isWorkOrder && this.data.chatStatus === 3 && lastObj?.ui?.mcObj?.type == 2) {
                chatItems.push({ type: 'feedback', timeNum: Date.now() })
                this.setData({
                  chatItems,
                })
              }
              this.setTop(uiMsgs, true)
            }
          )
          console.log(this.data.chatItems, '>>>>>>>>>chatItems<<<<<<<<')
        },
        err => {
          wx.hideLoading()
          console.error('getMessagesV2 error', this.conversation, err)
        }
      )
    },
    findChatStatus(uiMsgs) {
      let arr = [...uiMsgs].reverse()
      let index = arr.findIndex(item => {
        return !item.ui.isMy
      })
      // 判断是否在等待AI回复中
      // 判断最后一条消息是否是AI发送
      if (index != -1 && arr[index] && arr[index].content && arr[index].content.extra) {
        let lastExtraData = arr[index]
        let data = JSON.parse(lastExtraData.content.extra)
        let lastMessage = uiMsgs[uiMsgs.length - 1]
        if (
          data.fromType == 2 &&
          lastExtraData.ui &&
          lastExtraData.ui.mcObj &&
          ((lastExtraData.ui.mcObj.messageType == 1002 && lastExtraData.ui.mcObj.status == 6) || lastExtraData.ui.mcObj.messageType == 1012)
        ) {
          // 留言状态
          this.setData({
            isLoading: false,
            isAi: false,
            firstLoad: false,
            chatStatus: 3,
          })
          this.aiTimeStatus = false
          clearTimeout(this.aiTimeOutFn)
          console.log('定时器被清除, 留言状态')
        } else if (
          data.fromType == 2 &&
          lastExtraData.ui &&
          lastExtraData.ui.mcObj &&
          lastExtraData.ui.mcObj.messageType == 1002 &&
          lastExtraData.ui.mcObj.status == 3
        ) {
          // 排队禁言状态
          this.setData({
            isLoading: false,
            isAi: false,
            firstLoad: false,
            chatStatus: 4,
          })
          this.aiTimeStatus = false
          clearTimeout(this.aiTimeOutFn)
        } else if (data.fromType == 2 || data.fromType == 4) {
          this.setData({
            isLoading: lastMessage.ui.isMy && lastMessage.ui.sendStatus == 'success' && !this.data.firstLoad && lastMessage.timeNum > lastMessage.timeNow,
            isAi: true,
            chatStatus: 1,
            firstLoad: false,
            loadingObj: {
              isLoading: true,
              messageContent: {},
              ui: {
                showTime: false,
                time: '',
                headUrl: arr[index].ui.headUrl,
                isMy: false,
                isPlaying: false,
                isLoading: true,
                sendStatus: 'success',
                content: '',
                type: 'text',
              },
            },
          })
          // Ai是否超时判断是否超时
          if (this.data.isLoading) {
            clearTimeout(this.aiTimeOutFn)
            this.aiTimeStatus = true
            this.timeOutFn()
          } else {
            this.aiTimeStatus = false
            clearTimeout(this.aiTimeOutFn)
            console.log('定时器被清除1')
          }
        } else {
          this.setData({
            isLoading: false,
            isAi: false,
            firstLoad: false,
            chatStatus: 2,
          })
          this.aiTimeStatus = false
          clearTimeout(this.aiTimeOutFn)
          console.log('定时器被清除2')
        }
      } else {
        this.aiTimeStatus = false
        clearTimeout(this.aiTimeOutFn)
        console.log('定时器被清除3')
        this.setData({
          isLoading: false,
          isAi: false,
          firstLoad: false,
          chatStatus: 2,
        })
      }
      console.log(this.data.isLoading, '>>>>>>isLoading<<<<<<')
    },
    timeOutFn() {
      console.log('定时器开始工作')
      this.aiTimeOutFn = setTimeout(() => {
        if (!this.aiTimeStatus) return
        this.setData({
          firstLoad: true,
        })
        wx.showToast({
          title: '回复超时',
          icon: 'none',
          duration: 2000,
        })
        this.showMessageList()
      }, 300000)
    },
    dragstart(e) {
      console.log(e)
    },
    bindrefresherrestore() {
      // setTimeout(() => {
      //   this.setData({
      //     freshStatus: false,
      //     showHistroy: true,
      //     enabledStatus: false,
      //     scrollIntoView: `chatId${this.data.chatEndId}`
      //   }, () => {
      //     wx.hideLoading()
      //   })
      // }, 500)
      console.log('下拉结束')
    },
    refresherrefresh(status) {
      if (!this.data.enabledStatus) return
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      this.setData({
        scrollAnimationStatus: false,
      })
      setTimeout(() => {
        console.log(`chatId${this.data.chatEndId}`)
        this.setData(
          {
            freshStatus: false,
            showHistroy: true,
            enabledStatus: false,
            // scrollIntoView: `chatId${this.data.chatEndId}`,
            displayStatus: false,
          },
          () => {
            this.setData({
              scrollIntoView: `chatId${this.data.chatEndId}`,
            })
            wx.hideLoading()
          }
        )
      }, 500)
    },
    refresherrestore() {},
    handleHistoryData(arr) {
      if (arr.length == 0) return
      let messageId = this.data.newMessageId,
        chatEndId = this.data.chatEndId
      // 找出最近的一条messageContent.type == 1204消息的timeNum(2025-04-30 type=1010)
      arr.forEach(item => {
        if (item.messageContent.type == 1010 && item.timeNum >= messageId) {
          messageId = item.timeNum
          chatEndId = item.messageId
        }
      })
      // 根据type == 1204的消息下是否有用户发的消息来判断是否展示常用功能弹窗(2025-04-30 type=1010)
      let status = false
      arr.forEach(item => {
        if (item.ui.isMy && item.timeNum > messageId) {
          // 非首次进入
          status = true
        }
      })
      this.setData({
        newMessageId: messageId,
        chatEndId: chatEndId,
        isFirstLoadChat: !this.data.commonFnCheckStatus && !status,
        commonFnCheckStatus: true,
      })
    },
    // 过滤不需要的消息
    filterData(messages) {
      return messages.filter(item => {
        if (
          item.content.type == 1201 ||
          item.content.type == 104 ||
          item.content.type == 105 ||
          item.content.type == 106 ||
          item.content.type == 107 ||
          item.content.type == 108 ||
          item.content.type == 109
        ) {
          return false
        } else {
          return true
        }
      })
    },
    getUserInfo() {
      let self = this
      let url = getApp().globalData.domain + 'api/user/user/GetUserAndMallCard'
      let data = {
        MallId: getApp().globalData.mallId,
      }
      return new Promise(function(resolve, reject) {
        if (!common.isLogin()) {
          resolve()
          return
        }
        common.invokeAPI(url, data, {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              self.setData({
                userAvatar: res.d.Avatar.includes('http') ? res.d.Avatar : common.formatImgUrl(res.d.Avatar),
                userNickName: res.d.NickName,
                hasCard: !!res.d.CardTitle,
              })
            }
            resolve()
          },
        })
      })
    },
    messagesToUiMessages(messages) {
      messages = this.filterData(messages)
      let lastTimestamp = 0
      let uiMsgs = messages.map(m => {
        let item = {
          showTime: numberValue(m.timestamp) - lastTimestamp > 2 * 60 * 1000,
          time: timeFormat(m.timestamp),
          headUrl: wfc.getUserInfo(m.from).portrait.includes('http') ? wfc.getUserInfo(m.from).portrait : common.formatImgUrl(wfc.getUserInfo(m.from).portrait),
          isMy: m.direction === 0,
          isPlaying: false,
        }
        lastTimestamp = numberValue(m.timestamp)

        switch (m.status) {
          case MessageStatus.Sending:
            item.sendStatus = 'sending'
            break
          case MessageStatus.Sent:
            item.sendStatus = 'success'
            break
          case MessageStatus.SendFailure:
            item.sendStatus = 'failed'
            break
          default:
            break
        }
        if (m.messageContent instanceof TextMessageContent) {
          item.content = m.messageContent.content
          if (m.content && m.content.extra) {
            let extraObj = m.content.extra instanceof Object ? m.content.extra : JSON.parse(m.content.extra)
            if (extraObj.fromType == 2) {
              item.isAi = true
            }
          }
          item.type = 'text'
        } else if (m.messageContent instanceof ImageMessageContent) {
          item.content = m.messageContent.localPath || m.messageContent.remotePath
          item.type = 'image'
        } else if (m.messageContent instanceof SoundMessageContent) {
          item.content = m.messageContent.localPath || m.messageContent.remotePath
          item.voiceDuration = m.messageContent.duration
          item.type = 'voice'
        } else if (m.messageContent instanceof NotificationMessageContent) {
          item.type = 'notification'
          item.notification = m.messageContent.formatNotification(m) ? m.messageContent.formatNotification(m) : m.content.searchableContent
        } else if (m.messageContent instanceof CallStartMessageContent) {
          item.type = 'callStart'
          item.content = m.messageContent.digest()
        } else if (m.messageContent instanceof ConferenceInviteMessageContent) {
          item.type = 'conferenceInvite'
          item.content = m.messageContent.digest()
        } else if (m.messageContent instanceof mcMessageContent || m.messageContent instanceof mcImageMessageContent) {
          item.content = m.messageContent.content
          item.type = 'mc'
          item.mcType = m.messageContent.type
          console.log(item.type)
          item.mcObj = m.messageContent.mcObj
          item.domain = this.data.domain
          item.mallId = this.data.mallId
          item = this.handleMcData(item, m)
        } else {
          // TODO 更多消息类型处理
          item.type = 'text'
          item.content = '未知消息，请手机端查看'
        }
        m.ui = item
        m.timeNum = numberValue(m.timestamp)
        m.muid = stringValue(m.messageUid)
        m.timeNow = Date.now() - 300000
        return m
      })
      let concatArr = this.concatUiMsgs(uiMsgs)
      return concatArr
    },
    // 处理活动优惠商户数据
    handleActivityData(applicableMerchants) {
      let str = '···',
        len = 0
      let showArray = [
        ...applicableMerchants.filter(item => {
          if (len < 780) {
            len += item.merchantName.length * 20 + 30 + 8
            return true
          }
        }),
      ]
      if (len > 780) {
        showArray.push({ merchantName: str })
      }
      return showArray
    },
    handleMcData(item, m) {
      // 人工客服消息处理
      if (item.mcType == 1002 && (item.mcObj.status == 3 || item.mcObj.status == 2)) {
        item = this.splitMessage(item)
      }
      if (item.mcType == 1012) {
        item = this.splitMessage(item)
        item.mcObj = { ...item.mcObj, ...this.data.popupBaseData }
      }
      if (item.mcType == 1004 && item.mcObj.plateNo) {
        item.mcObj.plateNo = encodeURIComponent(decodeURIComponent(item.mcObj.plateNo))
      }
      if (item.mcType == 1002 && item.mcObj.status == 4) {
        item.mcObj.kfHeadImg = this.formatImgUrl(item.mcObj.kfHeadImg)
      }
      // 活动数据处理
      if (item.mcType == 1007) {
        if (Array.isArray(item.mcObj.promotions)) {
          item.mcObj.promotions = item.mcObj.promotions.map(res => {
            // applicableMerchants
            res.showApplicableMerchants = this.handleActivityData(res.applicableMerchants)
            res.banner = this.formatImgUrl(res.banner, 0)
            res.thumbnail = this.formatImgUrl(res.thumbnail, 0)
            return res
          })
        }
      }
      // 商户数据处理
      if (item.mcType == 1006) {
        if (Array.isArray(item.mcObj.shops)) {
          item.mcObj.shops = item.mcObj.shops.map(res => {
            res.banner = res.banner ? this.formatImgUrl(res.banner) : ''
            res.logo = this.formatImgUrl(res.logo, 1)
            return res
          })
        }
      }
      // 导航数据处理
      if (item.mcType == 1005 && item.mcObj.shop) {
        item.mcObj.shop.logo = this.formatImgUrl(item.mcObj.shop.logo, 1)
        item.mcObj.shop.banner = this.formatImgUrl(item.mcObj.shop.banner, 1)
      }
      // 录入积分处理
      if (item.mcType == 1003 && item.mcObj) {
        item.mcObj.headImg = item.mcObj.headImg
          ? this.formatImgUrl(item.mcObj.headImg)
          : 'https://i1.mallcoo.cn/sp_mall/79y6g97d-bfd9-4dc1-8d16-110e830e5458.png'
      }
      // 文件格式处理
      if (item.mcType == 1300 && m.content.mentionedType == 3) {
        let fileType = this.identifyFileFormat(item.content)
        item.fileTypeImg = this.data.fileTypeObj[fileType]
      }
      // 欢迎语处理
      if (item.mcType == 1010) {
        item.commonData = this.data.functionConfigObj
      }
      return item
    },
    identifyFileFormat(fileName) {
      // 使用正则表达式提取文件名中的后缀名
      const extension = fileName
        .split('.')
        .pop()
        .toLowerCase()
      // 这里可以定义一个映射表来精确匹配常见的文件类型，为了简化示例，直接返回提取的后缀名
      return extension
    },
    splitMessage(item) {
      const pattern = /\{\d+\}/g
      item.content = item.content.split(pattern)
      return item
    },
    changeParkPopStatus() {
      this.setData({
        parkPopShow: !this.data.parkPopShow,
      })
    },
    formatImgUrl(path, type = -1) {
      // type == 0 活动 1 商户 2 团购 3 优惠
      let noImage = [
        'sp_mall/79/od/3a/3b-bf26-4748-b95c-60d6f0e98992.png',
        'sp_mall/71/oa/33/7e-ad08-4fc7-8174-b8b70f34d9e8.png',
        'sp_mall/7f/o6/33/72-66c5-4b85-9626-4c6e47cacae3.png',
        'sp_mall/77/o5/3e/72-0785-4734-b55c-83b38a7acbb9.png',
      ]
      if (!path && type != -1) {
        return common.formatImgUrl(noImage[type])
      } else {
        return path.includes('http') ? path : common.formatImgUrl(path, null, null, null, 100, '_raw')
      }
    },
    // 合并ai的分段消息
    concatUiMsgs(uiMsgs) {
      const idMap = {}
      const result = []
      uiMsgs.forEach(obj => {
        if (obj.ui && obj.ui.mcObj && obj.ui.mcObj.messageGroupId) {
          const messageGroupId = obj.ui.mcObj.messageGroupId
          if (idMap[messageGroupId]) {
            idMap[messageGroupId].ui.content = (idMap[messageGroupId].ui.content || '') + (obj.ui.content || '')
            idMap[messageGroupId].muid = (idMap[messageGroupId].muid || '') + '|' + (obj.muid || '')
            idMap[messageGroupId].ui.mcObj.success = obj.ui.mcObj.success
          } else {
            idMap[messageGroupId] = obj
            result.push(obj)
          }
        } else {
          result.push(obj)
        }
      })
      return result
    },
    // 取消排队
    dequeue(e) {
      console.log(e)
      let conversation = JSON.parse(wx.getStorageSync('conversation'))
      let data = {
        targetId: conversation.target,
        kfId: e.currentTarget.dataset.kfid,
      }
      let messageId = e.currentTarget.dataset.id
      console.log(messageId)
      common.invokeAPI(`${this.data.domain}api/assistantstd/robot/dequeue`, data, {
        successCallback: res => {
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            wx.showToast({
              title: '已取消人工客服排队',
            })
          } else {
            wx.showToast({
              title: res.e,
              icon: 'error',
            })
          }
        },
        errorCallback: error => {
          console.log(error)
          this.changeStatus('messageId', messageId, 'hidden')
        },
      })
    },
    expandBtnClick(e) {
      let messageId = e.currentTarget.dataset.id
      this.data.chatItems = this.data.chatItems.map(item => {
        if (item.messageId == messageId) {
          item.ui.expand = !item.ui.expand
        }
        return item
      })
      this.setData({
        chatItems: [...this.data.chatItems],
      })
    },
    changeStatus(key, id, changeKey) {
      let arr = this.data.chatItems.map(item => {
        if (item[key] == id) {
          item[changeKey] = !item[changeKey]
        }
        return item
      })
      this.setData({
        chatItems: arr,
      })
    },
    commentBtnEvent(e) {
      if (e.detail.type == 1) {
        this.sendCommentData(e)
      } else {
        this.commentCallback = e.detail.callback
        this.setData({
          commentObj: {
            show: true,
            muid: e.detail.muid,
            type: e.detail.type,
          },
        })
      }
    },
    // 评论发送接口
    sendCommentData(e) {
      let data = {
        action: e.detail.type,
        desc: e.detail.desc,
        mallId: getApp().globalData.mallId,
        messageId: this.data.commentObj.muid ? this.data.commentObj.muid : e.detail.muid,
        tags: e.detail.tags,
      }
      common.invokeAPI(`${this.data.domain}api/assistantstd/message/messageComment`, data, {
        successCallback: res => {
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            wx.showToast({
              title: '反馈成功',
            })
            if (e.detail.type == 2) {
              this?.commentCallback?.()
            }
            this.closeComment()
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
    closeComment() {
      this.setData({
        commentObj: {
          show: false,
          muid: 0,
        },
      })
    },
    getUnReadCount() {
      let data = {
        mallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.data.domain}api/assistantstd/messageBox/getUnReadCount`, data, {
        successCallback: res => {
          console.log(res)
          if (res.m == 1 && res?.d?.bizCode == 1 && res.d?.data?.count > 0) {
            this.setData({
              unread: true,
            })
          }
        },
        errorCallback: error => {
          console.log(error)
        },
      })
    },
    getParkNo() {},
    preventTouchMove() {
      return false
    },
    unReadMessageEvent() {
      this.setData({
        unread: true,
      })
    },
    onShareAppMessage() {
      return {
        title: this.data.functionConfigObj.title ? this.data.functionConfigObj.title : '消费助手',
        path: `/pages/index/index?url=${this.pageUrl}`,
      }
    },
    onScroll(e) {
      if (!this.data.displayStatus) return
      if (this.data.displayStatus && this.canScroll) {
        this.setData({
          displayStatus: false,
        })
      }
    },
    copy(e) {
      wx.setClipboardData({
        data: e.currentTarget.dataset.code,
        success(res) {
          console.log(res)
        },
      })
    },
    selectedQuestion(e) {
      const { customerComplainConfigId, customerComplaintType } = e.currentTarget.dataset.item
      this.setData({
        'updateInfo.complaintType': customerComplaintType,
        'updateInfo.complaintTypeId': customerComplainConfigId,
      })
    },
    //编辑  添加附件
    addImage() {
      wx.chooseMedia({
        count: 1, // 默认9
        sizeType: ['compressed'],
        mediaType: ['image', 'video'],
        sourceType: ['album', 'camera'],
        success: async res => {
          let tempFilePath = res.tempFiles[0]
          try {
            const { fullPath } = await this.uploadFile(tempFilePath)
            const list = this.data.updateInfo.attachments
            list.push(fullPath)
            this.setData({
              'updateInfo.attachments': list,
            })
          } catch (err) {
            console.log(err)
            wx.showToast({
              title: '图片上传失败',
              icon: 'none',
            })
          }
        },
      })
    },
    // 删除图片
    delImage(e) {
      const { idx } = e.currentTarget.dataset
      const list = this.data.updateInfo.attachments
      list.splice(idx, 1)
      this.setData({
        'updateInfo.attachments': list,
      })
    },
    //确认
    confirmUpdate() {
      const { complaintType, complaintTypeId, description, attachments } = this.data.updateInfo
      const obj = {
        complaintType,
        complaintTypeId,
        description,
        attachments,
      }
      popupCb(obj)
      this.setData({
        showUpdate: false,
      })
    },
    inputDesc(e) {
      console.log(e)
      this.setData({
        'updateInfo.description': e.detail.value,
      })
    },
    // 获取弹出层基础数据
    async getPopupData() {
      return new Promise((resolve, rej) => {
        common.invokeAPI(
          `${this.data.domain}api/assistantstd/workOrder/getConfig`,
          { mallId: getApp().globalData.mallId },
          {
            successCallback: res => {
              if (res.m == 1 && res.d && res.d.bizCode == 1) {
                resolve(res.d.data)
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
          }
        )
      })
    },
    async onUpdate(e) {
      let { info, cb } = e.detail
      popupCb = cb
      if (Object.keys(this.data.popupBaseData).length === 0) {
        const obj = await this.getPopupData()
        this.setData({
          popupBaseData: obj,
        })
        info = { ...info, ...obj }
      }
      this.setData({
        showUpdate: true,
        updateInfo: info,
      })
    },
    onPopupClose() {
      this.setData({
        showUpdate: false,
      })
    },
    onPopupImageClose() {
      this.setData({
        showUpdateImage: false,
      })
      console.log(this.data.showUpdateImage)
    },
    selectQuestion() {
      this.setData({
        showUpdateImage: true,
      })
    },
    //完成反馈并提交
    onCompleteSubmit() {
      // 1203 结束人工客服  1101正在转接人工客服 1002人工文案
      const { chatItems } = this.data
      let lastLng = chatItems.findLastIndex(item => item?.content?.type === 1101)
      lastLng = lastLng === -1 ? 0 : lastLng
      const newArr = chatItems.slice(lastLng, chatItems.length)
      const currentList = newArr
        .map(i => {
          const obj = JSON.parse(i?.content?.extra || '{}')
          if (obj.contentCategory === 1) {
            return i.content.searchableContent
          }
        })
        .filter(i => Boolean(i))
      const urlPattern = /^(https?:\/\/)?([\da-z\.-]+)\.([a-z\.]{2,6})([\/\w \.-]*)*\/?(\?[\/\w \.-=&]*)?$/i
      const attachments = []
      const content = []
      currentList.forEach(str => {
        if (urlPattern.test(str)) {
          attachments.push(str)
        } else {
          content.push(str)
        }
      })
      let conversation = JSON.parse(wx.getStorageSync('conversation'))
      const params = {
        attachments,
        content,
        mallId: getApp().globalData.mallId,
        targetId: conversation.target,
      }
      let arr = []
      arr = chatItems.filter(i => i.type !== 'feedback')
      arr.push({ type: 'loadingTemplate', timeNum: Date.now() })
      this.setData({
        chatItems: arr,
      })
      common.invokeAPI(`${this.data.domain}api/assistantstd/user/submitFeedback`, params, {
        successCallback: res => {
          if (res.m == 1 && res.d && res.d.bizCode == 1) {
            this.setData({
              // chatItems:arr,
              showGenerateBtn: true,
            })
          } else {
            wx.showToast({
              title: res?.d?.msg,
              icon: 'error',
            })
            arr.pop()
            arr.push({ type: 'feedback', timeNum: Date.now() })
            this.setData({
              chatItems: arr,
            })
          }
        },
        errorCallback: error => {
          console.log(error)
          arr.pop()
          arr.push({ type: 'feedback', timeNum: Date.now() })
          this.setData({
            chatItems: arr,
          })
        },
      })
    },
    //确认完成
    // tracingFileSubmit(){
    //   const list = this.data.chatItems
    //   list.push({type: 'feedbackComplete', timeNum: Date.now()})
    //   this.setData({
    //     chatItems:list,
    //   })
    // }
  })
)
