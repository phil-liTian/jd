// StarBot页面
const app = getApp()
const api = require('../../utils/apis/index.js')

Page({
  data: {
    messages: [],
    quickReplies: [
      '我完成打卡啦',
      '今天表现怎么样？',
      '有什么建议吗？',
      '我想听故事'
    ],
    inputText: '',
    isListening: false,
    scrollToView: 'bottom',
    loading: false
  },

  onLoad() {
    this.loadData()
  },

  onShow() {
    // this.loadData()
  },

  loadData() {
    const userId = app.globalData.userId

    // 如果已登录，获取AI问候和聊天记录
    if (userId) {
      // 获取初始问候
      app.getAIGreeting().then(data => {
        if (data.greeting) {
          const greetingMsg = {
            from: 'bot',
            text: data.greeting + (data.message ? ' ' + data.message : ''),
            time: new Date().toLocaleTimeString('zh-CN', { hour: '2-digit', minute: '2-digit' })
          }
          this.setData({
            messages: [greetingMsg]
          })
        }
      }).catch(err => {
        console.error('获取AI问候失败', err)
      })

      // 获取聊天记录
      api.getAIHistory(userId).then(res => {
        const history = res.data || []
        if (history.length > 0) {
          const messages = history.map(h => ({
            from: h.role === 'user' ? 'user' : 'bot',
            text: h.content,
            time: new Date(h.timestamp).toLocaleTimeString('zh-CN', { hour: '2-digit', minute: '2-digit' })
          }))
          this.setData({ messages })
        }
      }).catch(err => {
        console.error('获取聊天记录失败', err)
      })
    }
  },

  onInput(e) {
    this.setData({
      inputText: e.detail.value
    })
  },

  selectQuickReply(e) {
    const text = e.currentTarget.dataset.text
    this.setData({ inputText: text })
    // 自动发送快捷回复
    this.sendMessage()
  },

  sendMessage() {
    const { inputText, loading } = this.data
    if (!inputText.trim() || loading) return

    const userId = app.globalData.userId
    if (!userId) {
      wx.showToast({ title: '请先登录', icon: 'none' })
      return
    }

    this.setData({ loading: true, inputText: '' })

    // 添加用户消息
    const userMessage = {
      from: 'user',
      text: inputText,
      time: new Date().toLocaleTimeString('zh-CN', { hour: '2-digit', minute: '2-digit' })
    }

    this.setData({
      messages: [...this.data.messages, userMessage],
      scrollToView: 'bottom'
    })

    // 调用API发送消息
    api.chatWithStarBot(userId, inputText).then(res => {
      const data = res.data
      
      // 添加AI回复
      const botMessage = {
        from: 'bot',
        text: data.reply || '好的，我明白了！',
        time: new Date().toLocaleTimeString('zh-CN', { hour: '2-digit', minute: '2-digit' })
      }

      this.setData({
        messages: [...this.data.messages, botMessage],
        scrollToView: 'bottom',
        loading: false
      })
    }).catch(err => {
      console.error('对话失败', err)
      this.setData({ loading: false })
      
      // 显示错误提示
      wx.showToast({ title: '对话失败，请重试', icon: 'none' })
    })
  },

  toggleVoice() {
    this.setData({ isListening: !this.data.isListening })
    
    if (this.data.isListening) {
      // 开始语音识别
      wx.showToast({
        title: '正在录音...',
        icon: 'none'
      })

      setTimeout(() => {
        this.setData({ isListening: false, inputText: '我完成打卡啦' })
        wx.showToast({
          title: '语音输入完成',
          icon: 'success'
        })
      }, 2000)
    }
  }
})
