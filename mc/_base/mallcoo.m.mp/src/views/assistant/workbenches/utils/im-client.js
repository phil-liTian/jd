const { Centrifuge } = require("./centrifuge.js")
// // 获取所有订阅
// const subscriptions = imClient.getSubscriptions();

// // 获取所有频道名称
// const channels = imClient.getSubscribedChannels();

// // 检查特定频道是否已订阅
// const hasNewsChannel = imClient.isSubscribed('news');

// // 获取详细订阅信息
// const details = imClient.getSubscriptionDetails();

/**
 * IM客户端封装类
 * 基于Centrifuge实现，提供连接、消息收发、异常处理等功能
 */
class IMClient {
  constructor() {
    this.centrifuge = null
    this.subscriptions = new Map() // 存储多个频道订阅
    this.messageHandlers = new Map()
    this.statusHandlers = new Map()
    this.isConnected = false
    this.currentChannels = [] // 当前订阅的频道列表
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
        throw new Error("WebSocket endpoint is required")
      }

      // 断开已有连接
      if (this.centrifuge) {
        this.disconnect()
      }

      // 创建Centrifuge实例
      this.centrifuge = new Centrifuge(
        [
          {
            transport: "websocket",
            endpoint: endpoint,
          },
        ],
        {
          // protobuf: true,
          token: token || "",
          ...options,
        },
      )

      this.setupEventListeners()
      console.log("[IMClient] Initialized", { endpoint })
    } catch (error) {
      console.error("[IMClient] Initialization failed:", error)
      throw error
    }
  }

  /**
   * 设置事件监听器
   */
  setupEventListeners() {
    if (!this.centrifuge) return

    // 连接事件
    this.centrifuge.on("connecting", ctx => {
      console.log("[IMClient] Connecting", ctx)
      this.triggerStatusHandlers("connecting", ctx)
    })

    this.centrifuge.on("connected", ctx => {
      console.log("[IMClient] Connected", ctx)
      this.isConnected = true
      this.triggerStatusHandlers("connected", ctx)
    })

    this.centrifuge.on("disconnected", ctx => {
      console.log("[IMClient] Disconnected", ctx)
      this.isConnected = false
      this.triggerStatusHandlers("disconnected", ctx)
    })

    this.centrifuge.on("error", ctx => {
      console.error("[IMClient] Error", ctx)
      this.triggerStatusHandlers("error", ctx)
    })
  }

  /**
   * 连接IM服务器
   * @returns {Promise} 连接结果
   */
  connect() {
    return new Promise((resolve, reject) => {
      if (!this.centrifuge) {
        reject(new Error("IMClient not initialized, call init() first"))
        return
      }

      if (this.isConnected) {
        resolve({ success: true, message: "Already connected" })
        return
      }

      // 设置一次性连接回调
      const onConnected = ctx => {
        this.centrifuge.off("connected", onConnected)
        resolve({ success: true, clientId: ctx.client })
      }

      const onError = ctx => {
        this.centrifuge.off("error", onError)
        reject(new Error(ctx.message || "Connection failed"))
      }

      this.centrifuge.once("connected", onConnected)
      this.centrifuge.once("error", onError)

      try {
        this.centrifuge.connect()
      } catch (error) {
        this.centrifuge.off("connected", onConnected)
        this.centrifuge.off("error", onError)
        reject(error)
      }
    })
  }

  /**
   * 断开连接
   */
  disconnect() {
    // 取消所有 Centrifuge 频道订阅，并从 Centrifuge 内部注册表中彻底移除
    this.subscriptions.forEach((subscription, _channel) => {
      try {
        subscription.unsubscribe()
        this.centrifuge.removeSubscription(subscription)
        console.log(`[IMClient] Unsubscribed from channel: ${_channel}`)
      } catch (error) {
        console.error(`[IMClient] Failed to unsubscribe from channel ${_channel}:`, error)
      }
    })
    this.subscriptions.clear()
    this.currentChannels = []

    if (this.centrifuge) {
      this.centrifuge.disconnect()
      this.centrifuge = null
    }

    this.isConnected = false
    console.log("[IMClient] Disconnected")
  }

  /**
   * 订阅单个频道
   * @param {string} channel - 频道名称
   * @returns {Promise} 订阅结果
   */
  subscribe(channel) {
    return new Promise((resolve, reject) => {
      if (!this.centrifuge || !this.isConnected) {
        reject(new Error("IMClient not connected"))
        return
      }

      if (!channel) {
        reject(new Error("Channel is required"))
        return
      }

      // 如果已经订阅了该频道，直接返回成功
      if (this.subscriptions.has(channel)) {
        resolve({ success: true, channel, alreadySubscribed: true })
        return
      }

      const subscription = this.centrifuge.newSubscription(channel)

      // 设置订阅事件监听
      subscription.on("publication", ctx => {
        console.log("[IMClient] Message received", ctx)
        this.triggerMessageHandlers(channel, ctx.data)
      })

      subscription.on("subscribed", () => {
        console.log("[IMClient] Subscribed to channel", channel)
        this.subscriptions.set(channel, subscription)
        if (!this.currentChannels.includes(channel)) {
          this.currentChannels.push(channel)
        }
        resolve({ success: true, channel })
      })

      subscription.on("error", ctx => {
        console.error("[IMClient] Subscription error", ctx)
        reject(new Error(ctx.message || "Subscription failed"))
      })

      subscription.subscribe()
    })
  }

  /**
   * 订阅多个频道
   * @param {Array<string>} channels - 频道名称数组
   * @returns {Promise} 订阅结果
   */
  subscribeMultiple(channels) {
    return new Promise((resolve, reject) => {
      if (!this.centrifuge || !this.isConnected) {
        reject(new Error("IMClient not connected"))
        return
      }

      if (!Array.isArray(channels) || channels.length === 0) {
        reject(new Error("Channels array is required and should not be empty"))
        return
      }

      const subscribePromises = channels.map(channel => this.subscribe(channel))

      Promise.allSettled(subscribePromises)
        .then(results => {
          const successChannels = []
          const failedChannels = []

          results.forEach((result, index) => {
            const channel = channels[index]
            if (result.status === "fulfilled") {
              successChannels.push(channel)
            } else {
              failedChannels.push({ channel, error: result.reason })
            }
          })

          resolve({
            success: true,
            successChannels,
            failedChannels,
            summary: `成功订阅 ${successChannels.length} 个频道，失败 ${failedChannels.length} 个`,
          })
        })
        .catch(error => {
          reject(error)
        })
    })
  }

  /**
   * 取消订阅单个频道
   * @param {string} channel - 频道名称
   */
  unsubscribe(channel) {
    if (!channel) {
      console.error("[IMClient] Channel is required for unsubscribe")
      return
    }

    if (this.subscriptions.has(channel)) {
      const subscription = this.subscriptions.get(channel)
      subscription.unsubscribe()
      // 从 Centrifuge 内部注册表中彻底移除订阅，避免内存泄漏
      if (this.centrifuge) {
        this.centrifuge.removeSubscription(subscription)
      }
      this.subscriptions.delete(channel)

      // 从当前频道列表中移除
      const index = this.currentChannels.indexOf(channel)
      if (index > -1) {
        this.currentChannels.splice(index, 1)
      }

      console.log(`[IMClient] Unsubscribed from channel: ${channel}`)
    } else {
      console.warn(`[IMClient] Channel ${channel} is not subscribed`)
    }
  }

  /**
   * 取消订阅所有频道
   */
  unsubscribeAll() {
    this.subscriptions.forEach(subscription => {
      subscription.unsubscribe()
      // 从 Centrifuge 内部注册表中彻底移除订阅
      if (this.centrifuge) {
        this.centrifuge.removeSubscription(subscription)
      }
    })
    this.subscriptions.clear()
    this.currentChannels = []
    console.log("[IMClient] Unsubscribed from all channels")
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
        reject(new Error("IMClient not connected"))
        return
      }

      if (!channel || !data) {
        reject(new Error("Channel and data are required"))
        return
      }

      // 如果有活跃的订阅，使用订阅发送
      if (this.subscriptions.has(channel)) {
        const subscription = this.subscriptions.get(channel)
        subscription
          .publish(data)
          .then(() => {
            console.log("[IMClient] Message sent via subscription", {
              channel,
              data,
            })
            resolve({ success: true, method: "subscription" })
          })
          .catch(err => {
            console.error("[IMClient] Send via subscription failed", err)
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
        reject(new Error("IMClient not initialized"))
        return
      }

      this.centrifuge
        .publish(channel, data)
        .then(() => {
          console.log("[IMClient] Message published", { channel, data })
          resolve({ success: true, method: "publish" })
        })
        .catch(err => {
          console.error("[IMClient] Publish failed", err)
          reject(err)
        })
    })
  }

  /**
   * 注册消息处理器
   * @param {string} channel - 频道名称
   * @param {Function} handler - 消息处理函数
   */
  onMessage(channel, handler) {
    if (!this.messageHandlers.has(channel)) {
      this.messageHandlers.set(channel, [])
    }
    this.messageHandlers.get(channel).push(handler)
  }

  /**
   * 移除消息处理器
   * @param {string} channel - 频道名称
   * @param {Function} handler - 消息处理函数
   */
  offMessage(channel, handler) {
    if (this.messageHandlers.has(channel)) {
      const handlers = this.messageHandlers.get(channel)
      const index = handlers.indexOf(handler)
      if (index > -1) {
        handlers.splice(index, 1)
      }
    }
  }

  /**
   * 注册状态变化处理器
   * @param {Function} handler - 状态处理函数
   */
  onStatusChange(handler) {
    this.statusHandlers.set(handler, handler)
  }

  /**
   * 移除状态变化处理器
   * @param {Function} handler - 状态处理函数
   */
  offStatusChange(handler) {
    this.statusHandlers.delete(handler)
  }

  /**
   * 触发消息处理器
   * @param {string} channel - 频道名称
   * @param {*} data - 消息数据
   */
  triggerMessageHandlers(channel, data) {
    if (this.messageHandlers.has(channel)) {
      const handlers = this.messageHandlers.get(channel)
      handlers.forEach(handler => {
        try {
          handler(data, channel)
        } catch (error) {
          console.error("[IMClient] Message handler error", error)
        }
      })
    }
  }

  /**
   * 触发状态处理器
   * @param {string} status - 状态
   * @param {*} data - 状态数据
   */
  triggerStatusHandlers(status, data) {
    const handlers = Array.from(this.statusHandlers.values())
    handlers.forEach(handler => {
      try {
        handler(status, data)
      } catch (error) {
        console.error("[IMClient] Status handler error", error)
      }
    })
  }

  /**
   * 获取当前状态
   * @returns {Object} 状态信息
   */
  getStatus() {
    return {
      connected: this.isConnected,
      channels: this.currentChannels,
      centrifugeState: this.centrifuge ? this.centrifuge.state : "disconnected",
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
   * 获取当前频道列表
   * @returns {Array} 当前频道名称数组
   */
  getCurrentChannels() {
    return [...this.currentChannels]
  }

  /**
   * 获取当前频道（兼容旧版本）
   * @returns {string} 第一个频道名称或null
   */
  getCurrentChannel() {
    return this.currentChannels.length > 0 ? this.currentChannels[0] : null
  }

  /**
   * 获取当前所有订阅信息
   * @returns {Object} 订阅信息对象
   */
  getSubscriptions() {
    if (!this.centrifuge) {
      console.log("[IMClient] Centrifuge not initialized")
      return {}
    }

    try {
      // 获取所有订阅
      const subscriptions = this.centrifuge.subscriptions()

      console.log("[IMClient] Current subscriptions:", {
        count: Object.keys(subscriptions).length,
        channels: Object.keys(subscriptions),
      })

      return subscriptions
    } catch (error) {
      console.error("[IMClient] Failed to get subscriptions:", error)
      return {}
    }
  }

  /**
   * 获取当前订阅的频道名称列表
   * @returns {Array} 频道名称数组
   */
  getSubscribedChannels() {
    const subscriptions = this.getSubscriptions()
    const channels = Object.keys(subscriptions)

    console.log("[IMClient] Subscribed channels:", channels)
    return channels
  }

  /**
   * 检查是否已订阅指定频道
   * @param {string} channel - 频道名称
   * @returns {boolean} 是否已订阅
   */
  isSubscribed(channel) {
    if (!channel) {
      return false
    }

    const subscriptions = this.getSubscriptions()
    const isSubscribed = channel in subscriptions

    console.log(`[IMClient] Channel "${channel}" subscription status:`, isSubscribed)
    return isSubscribed
  }

  /**
   * 获取订阅详情信息
   * @returns {Object} 详细的订阅信息
   */
  getSubscriptionDetails() {
    const subscriptions = this.getSubscriptions()
    const details = {}

    Object.entries(subscriptions).forEach(([channel, subscription]) => {
      details[channel] = {
        state: subscription.state || "unknown",
        channel: channel,
        isActive: subscription.state === 1, // 1 通常表示已订阅状态
      }
    })

    console.log("[IMClient] Subscription details:", details)
    return details
  }
}

// 创建单例实例
const imClient = new IMClient()

module.exports = imClient
