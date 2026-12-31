const { Centrifuge } = require('./wx.js')

/**
 * IM客户端封装类
 * 基于Centrifuge实现，提供连接、消息收发、异常处理等功能
 */
class IMClient {
  constructor() {
    this.centrifuge = null
    this.subscription = null
    // 单一消息处理器：{ channel, handler }
    this.messageHandler = null
    // 单一状态处理器
    this.statusHandler = null
    this.isConnected = false
    this.currentChannel = null
  }

  /**
   * 初始化IM客户端
   * @param {Object} config - 配置对象
   * @param {string} config.endpoint - WebSocket端点地址
   * @param {string} config.token - 认证token
   * @param {Object} config.options - 额外选项
   */
  init(config) {
    try {
      const { endpoint, token, options = {} } = config

      if (!endpoint) {
        throw new Error('WebSocket endpoint is required')
      }
      console.log(this.centrifuge?.state, this.centrifuge)
      // 断开已有连接
      if (this.centrifuge && this.centrifuge?.state == 'connected') {
        this.isConnected = true
        this.triggerStatusHandlers('connected')
        return
        this.disconnect()
      }

      // 确保wx对象存在
      if (typeof wx === 'undefined') {
        throw new Error('wx object is not available')
      }

      // 创建Centrifuge实例
      this.centrifuge = new Centrifuge(
        [
          {
            transport: 'wx_websocket',
            endpoint: endpoint,
          },
        ],
        {
          wxwebsocket: wx,
          protobuf: true,
          token: token || '',
          ...options,
        }
      )

      this.setupEventListeners()
      console.log('[IMClient] Initialized', { endpoint })
    } catch (error) {
      console.error('[IMClient] Initialization failed:', error)
      throw error
    }
  }

  /**
   * 设置事件监听器
   */
  setupEventListeners() {
    if (!this.centrifuge) return

    // 连接事件
    this.centrifuge.on('connecting', ctx => {
      console.log('[IMClient] Connecting', ctx)
      this.triggerStatusHandlers('connecting', ctx)
    })

    this.centrifuge.on('connected', ctx => {
      console.log('[IMClient] Connected', ctx)
      this.isConnected = true
      this.triggerStatusHandlers('connected', ctx)
    })

    this.centrifuge.on('disconnected', ctx => {
      console.log('[IMClient] Disconnected', ctx)
      this.isConnected = false
      this.triggerStatusHandlers('disconnected', ctx)
    })

    this.centrifuge.on('error', ctx => {
      console.error('[IMClient] Error', ctx)
      this.triggerStatusHandlers('error', ctx)
    })
  }

  /**
   * 连接IM服务器
   * @returns {Promise} 连接结果
   */
  connect() {
    return new Promise((resolve, reject) => {
      if (!this.centrifuge) {
        reject(new Error('IMClient not initialized, call init() first'))
        return
      }

      if (this.isConnected) {
        resolve({ success: true, message: 'Already connected' })
        return
      }

      // 设置一次性连接回调
      const onConnected = ctx => {
        this.centrifuge.off('connected', onConnected)
        resolve({ success: true, clientId: ctx.client })
      }

      const onError = ctx => {
        this.centrifuge.off('error', onError)
        reject(new Error(ctx.message || 'Connection failed'))
      }

      this.centrifuge.once('connected', onConnected)
      this.centrifuge.once('error', onError)

      try {
        this.centrifuge.connect()
      } catch (error) {
        this.centrifuge.off('connected', onConnected)
        this.centrifuge.off('error', onError)
        reject(error)
      }
    })
  }

  /**
   * 断开连接
   */
  disconnect() {
    if (this.subscription) {
      this.subscription.unsubscribe()
      this.subscription = null
    }

    if (this.centrifuge) {
      this.centrifuge.disconnect()
      this.centrifuge = null
    }

    this.isConnected = false
    this.currentChannel = null
    console.log('[IMClient] Disconnected')
  }

  /**
   * 订阅频道
   * @param {string} channel - 频道名称
   * @returns {Promise} 订阅结果
   */
  subscribe(channel) {
    return new Promise((resolve, reject) => {
      if (!this.centrifuge || !this.isConnected) {
        reject(new Error('IMClient not connected'))
        return
      }

      if (!channel) {
        reject(new Error('Channel is required'))
        return
      }

      try {
        this.currentChannel = channel
        if (this.centrifuge.getSubscription(channel) !== null) {
          this.subscription = this.centrifuge.getSubscription(channel)
          resolve({ success: true, channel })
          return
        } else {
          // 取消之前的订阅
          if (this.subscription) {
            this.subscription.unsubscribe()
          }
          this.subscription = this.centrifuge.newSubscription(channel)
        }

        // 设置订阅事件监听
        this.subscription.on('publication', ctx => {
          console.log('[IMClient] Message received', ctx)
          this.triggerMessageHandlers(channel, ctx.data)
        })

        this.subscription.on('subscribed', ctx => {
          console.log('[IMClient] Subscribed to channel', channel)
          resolve({ success: true, channel })
        })

        this.subscription.on('error', ctx => {
          console.error('[IMClient] Subscription error', ctx)
          reject(new Error(ctx.message || 'Subscription failed'))
        })

        this.subscription.subscribe()
      } catch (error) {
        console.error('[IMClient] Subscription error', error)
        reject(error)
      }
    })
  }

  /**
   * 取消订阅
   */
  unsubscribe() {
    if (this.subscription) {
      this.subscription.unsubscribe()
      this.subscription = null
      this.currentChannel = null
      console.log('[IMClient] Unsubscribed')
    }
  }

  /**
   * 发送消息
   * @param {string} channel - 目标频道
   * @param {*} data - 消息数据
   * @returns {Promise} 发送结果
   */
  sendMessage(channel, data) {
    return new Promise((resolve, reject) => {
      if (!this.centrifuge || !this.isConnected) {
        reject(new Error('IMClient not connected'))
        return
      }

      if (!channel || !data) {
        reject(new Error('Channel and data are required'))
        return
      }

      // 如果有活跃的订阅，使用订阅发送
      if (this.subscription && this.currentChannel === channel) {
        this.subscription
          .publish(data)
          .then(res => {
            console.log('[IMClient] Message sent via subscription', {
              channel,
              data,
            })
            resolve({ success: true, method: 'subscription' })
          })
          .catch(err => {
            console.error('[IMClient] Send via subscription failed', err)
            // 回退到直接发布
            this.publish(channel, data)
              .then(resolve)
              .catch(reject)
          })
      } else {
        // 直接发布
        this.publish(channel, data)
          .then(resolve)
          .catch(reject)
      }
    })
  }

  /**
   * 直接发布消息到频道
   * @param {string} channel - 目标频道
   * @param {*} data - 消息数据
   * @returns {Promise} 发布结果
   */
  publish(channel, data) {
    return new Promise((resolve, reject) => {
      if (!this.centrifuge) {
        reject(new Error('IMClient not initialized'))
        return
      }

      this.centrifuge
        .publish(channel, data)
        .then(res => {
          console.log('[IMClient] Message published', { channel, data })
          resolve({ success: true, method: 'publish' })
        })
        .catch(err => {
          console.error('[IMClient] Publish failed', err)
          reject(err)
        })
    })
  }

  /**
   * 注册消息处理器（仅保留一个，重复注册会覆盖）
   * @param {string} channel - 频道名称
   * @param {Function} handler - 消息处理函数
   */
  onMessage(channel, handler) {
    this.messageHandler = { channel, handler }
  }

  /**
   * 移除消息处理器
   */
  offMessage() {
    this.messageHandler = null
  }

  /**
   * 注册状态变化处理器（仅保留一个，重复注册会覆盖）
   * @param {Function} handler - 状态处理函数
   */
  onStatusChange(handler) {
    this.statusHandler = handler
  }

  /**
   * 移除状态变化处理器
   */
  offStatusChange() {
    this.statusHandler = null
  }

  /**
   * 触发消息处理器
   * @param {string} channel - 频道名称
   * @param {*} data - 消息数据
   */
  triggerMessageHandlers(channel, data) {
    if (this.messageHandler && typeof this.messageHandler.handler === 'function' && this.messageHandler.channel === channel) {
      try {
        this.messageHandler.handler(data, channel)
      } catch (error) {
        console.error('[IMClient] Message handler error', error)
      }
    }
  }

  /**
   * 触发状态处理器
   * @param {string} status - 状态
   * @param {*} data - 状态数据
   */
  triggerStatusHandlers(status, data) {
    if (typeof this.statusHandler === 'function') {
      try {
        this.statusHandler(status, data)
      } catch (error) {
        console.error('[IMClient] Status handler error', error)
      }
    }
  }

  /**
   * 获取当前状态
   * @returns {Object} 状态信息
   */
  getStatus() {
    return {
      connected: this.isConnected,
      channel: this.currentChannel,
      centrifugeState: this.centrifuge ? this.centrifuge.state : 'disconnected',
    }
  }

  /**
   * 获取连接状态
   * @returns {boolean} 是否已连接
   */
  isConnected() {
    return this.isConnected
  }

  /**
   * 获取当前频道
   * @returns {string} 当前频道名称
   */
  getCurrentChannel() {
    return this.currentChannel
  }
}

// 创建单例实例
const imClient = new IMClient()

module.exports = imClient
