<template>
  <div class="im-demo-container">
    <div class="header">
      <h1 class="title">Vue2 IM演示</h1>
    </div>

    <div class="status-section">
      <span class="status-text">状态: {{ isConnected ? "已连接" : "未连接" }}</span>
      <span class="status-text">订阅: {{ isSubscribed ? "已订阅" : "未订阅" }}</span>
    </div>

    <div class="control-section">
      <button class="btn btn-primary" @click="connect" :disabled="isConnected">
        连接
      </button>
      <button class="btn btn-danger" @click="disconnect" :disabled="!isConnected">
        断开
      </button>
    </div>

    <div class="message-section">
      <h3 class="section-title">消息记录:</h3>
      <div class="message-list" ref="messageList">
        <div v-for="message in messages" :key="message.id" :class="['message-item', `message-${message.type}`]">
          <div class="message-info">{{ message.time }} - {{ message.type }}</div>
          <div class="message-content">{{ message.content }}</div>
        </div>
      </div>
    </div>

    <div class="input-section">
      <input class="message-input" v-model="input" placeholder="输入消息内容" @keyup.enter="sendMessage" />
      <button class="send-btn" @click="sendMessage" :disabled="!isConnected || !isSubscribed || !input.trim()">
        发送
      </button>
    </div>
  </div>
</template>

<script>
import imClient from "./utils/im-client.js"

export default {
  name: "ImDemoVue2",
  data() {
    return {
      messages: [],
      input: "",
      channel: "assistant:customer-message:2ogqmws2k",
      isConnected: false,
      isSubscribed: false,
    }
  },
  mounted() {
    console.log("Vue2 IM演示页面加载")
    this.initializeIMClient()
  },
  beforeDestroy() {
    console.log("Vue2 IM演示页面卸载")
    imClient.disconnect()
  },
  methods: {
    initializeIMClient() {
      // 监听状态变化
      imClient.onStatusChange((status, data) => {
        console.log("IM状态变化:", status, data)

        if (status === "connected") {
          this.isConnected = true
          this.addMessage("system", "连接成功")
          this.subscribeChannel()
        } else if (status === "disconnected") {
          this.isConnected = false
          this.isSubscribed = false
          this.addMessage("system", "连接已断开")
        } else if (status === "error") {
          this.addMessage("system", `连接错误: ${data.message || "未知错误"}`)
        }
      })

      // 监听消息
      imClient.onMessage(this.channel, (data, channel) => {
        console.log("收到消息:", data, "来自频道:", channel)
        this.addMessage("received", String(data))
      })
    },

    connect() {
      if (this.isConnected) return

      // 初始化IM客户端配置
      imClient.init({
        endpoint: "wss://m-t.mallcoo.cn/api/imserver/connection/websocket",
        token: "eyJhbGciOiJIUzI1NiJ9.eyJzdWIiOiJnb2dxbXdzMmsiLCJleHAiOjE3Njg5MzUwNzk1MjIsImlhdCI6MTc3MDYzODA0Nn0.DpBoGVVsLBUKgXXMt0pmIzWzPPEloq_fovyCSy7EqJk",
      })

      this.addMessage("system", "开始连接...")

      imClient
        .connect()
        .then(result => {
          console.log("连接成功:", result)
        })
        .catch(error => {
          console.error("连接失败:", error)
          this.addMessage("system", `连接失败: ${error.message}`)
        })
    },

    disconnect() {
      imClient.disconnect()
    },

    subscribeChannel() {
      if (this.isSubscribed) return

      imClient
        .subscribe(this.channel)
        .then(result => {
          console.log("订阅成功:", result)
          this.isSubscribed = true
          this.addMessage("system", "订阅成功")
        })
        .catch(error => {
          console.error("订阅失败:", error)
          this.addMessage("system", `订阅失败: ${error.message}`)
        })
    },

    sendMessage() {
      const content = this.input.trim()
      if (!content || !this.isConnected || !this.isSubscribed) return

      this.addMessage("sent", content)

      imClient
        .sendMessage(this.channel, content)
        .then(result => {
          console.log("消息发送成功:", result)
          this.input = ""
        })
        .catch(error => {
          console.error("消息发送失败:", error)
          this.addMessage("system", `发送失败: ${error.message}`)
        })
    },

    addMessage(type, content) {
      const newMessage = {
        id: Date.now(),
        type: type,
        time: new Date().toLocaleTimeString(),
        content: String(content),
      }

      this.messages.push(newMessage)

      // 滚动到底部
      this.$nextTick(() => {
        const messageList = this.$refs.messageList
        if (messageList) {
          messageList.scrollTop = messageList.scrollHeight
        }
      })
    },
  },
}
</script>

<style scoped>
.im-demo-container {
  padding: 20px;
  background-color: #f5f5f5;
  min-height: 100vh;
  max-width: 800px;
  margin: 0 auto;
}

.header {
  text-align: center;
  margin-bottom: 30px;
  padding: 20px;
  background-color: #fff;
  border-radius: 10px;
}

.title {
  font-size: 24px;
  font-weight: bold;
  color: #333;
}

.status-section {
  display: flex;
  justify-content: space-around;
  padding: 20px;
  background-color: #fff;
  border-radius: 10px;
  margin-bottom: 20px;
}

.status-text {
  font-size: 16px;
  color: #666;
}

.control-section {
  display: flex;
  gap: 20px;
  margin-bottom: 20px;
}

.btn {
  flex: 1;
  padding: 15px;
  border: none;
  border-radius: 8px;
  font-size: 16px;
  color: #fff;
  cursor: pointer;
  transition: opacity 0.3s;
}

.btn:hover {
  opacity: 0.8;
}

.btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.btn-primary {
  background-color: #07c160;
}

.btn-danger {
  background-color: #e64340;
}

.message-section {
  flex: 1;
  background-color: #fff;
  border-radius: 10px;
  padding: 20px;
  margin-bottom: 20px;
}

.section-title {
  font-size: 18px;
  font-weight: bold;
  color: #333;
  margin-bottom: 20px;
}

.message-list {
  max-height: 400px;
  overflow-y: auto;
  border: 1px solid #e0e0e0;
  border-radius: 5px;
  padding: 10px;
}

.message-item {
  margin-bottom: 15px;
  padding: 10px;
  border-radius: 5px;
}

.message-sent {
  background-color: #95ec69;
  margin-left: auto;
  max-width: 80%;
}

.message-received {
  background-color: #fff;
  border: 1px solid #e0e0e0;
  margin-right: auto;
  max-width: 80%;
}

.message-system {
  background-color: #f0f0f0;
  text-align: center;
  max-width: 90%;
  margin: 0 auto;
}

.message-info {
  font-size: 12px;
  color: #999;
  margin-bottom: 5px;
}

.message-content {
  font-size: 16px;
  color: #333;
  word-wrap: break-word;
}

.input-section {
  display: flex;
  gap: 20px;
  background-color: #fff;
  padding: 20px;
  border-radius: 10px;
}

.message-input {
  flex: 1;
  padding: 15px;
  border: 1px solid #e0e0e0;
  border-radius: 5px;
  font-size: 16px;
}

.send-btn {
  padding: 15px 25px;
  background-color: #07c160;
  border: none;
  border-radius: 5px;
  font-size: 16px;
  color: #fff;
  cursor: pointer;
  transition: opacity 0.3s;
}

.send-btn:hover:not(:disabled) {
  opacity: 0.8;
}

.send-btn:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
</style>
