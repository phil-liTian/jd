/**
 * UTF-8解码函数，兼容不支持TextDecoder的环境（如微信小程序真机）
 * @param {Uint8Array} uint8Array
 * @returns {string}
 */
function decodeUTF8(uint8Array) {
  if (typeof TextDecoder !== 'undefined') {
    return new TextDecoder('utf-8').decode(uint8Array)
  }
  // 手动解码UTF-8
  var out = ''
  var i = 0
  var len = uint8Array.length
  while (i < len) {
    var c = uint8Array[i++]
    if (c < 0x80) {
      out += String.fromCharCode(c)
    } else if (c < 0xe0) {
      out += String.fromCharCode(((c & 0x1f) << 6) | (uint8Array[i++] & 0x3f))
    } else if (c < 0xf0) {
      out += String.fromCharCode(((c & 0x0f) << 12) | ((uint8Array[i++] & 0x3f) << 6) | (uint8Array[i++] & 0x3f))
    } else {
      var cp = ((c & 0x07) << 18) | ((uint8Array[i++] & 0x3f) << 12) | ((uint8Array[i++] & 0x3f) << 6) | (uint8Array[i++] & 0x3f)
      // 超过BMP的字符用代理对表示
      cp -= 0x10000
      out += String.fromCharCode(0xd800 + (cp >> 10), 0xdc00 + (cp & 0x3ff))
    }
  }
  return out
}

/**
 * 流式接口请求函数 - 小程序版本
 * @param {Object} params - 请求参数
 * @param {string} params.content - 聊天内容
 * @param {string} params.sender - 发送者ID
 * @param {string} params.authorization - 授权token
 * @param {function} params.onMessage - 接收消息的回调函数
 * @param {function} params.onError - 错误处理回调函数
 * @param {function} params.onComplete - 完成回调函数
 */
import MessageConfig from '../../wfc/client/messageConfig'

// 时间字符串转时间戳的辅助函数
function convertTimeStringToTimestamp(timeString) {
  if (!timeString) return 0

  // 假设时间格式为 "YYYY-MM-DD HH:mm:ss" 或 "YYYY/MM/DD HH:mm:ss"
  // 将时间字符串中的 / 替换为 -，确保格式统一
  const normalizedTimeString = timeString.replace(/\//g, '-')

  // 创建 Date 对象并获取时间戳
  const date = new Date(normalizedTimeString)

  // 检查日期是否有效
  if (isNaN(date.getTime())) {
    console.warn('无效的时间字符串:', timeString)
    return 0
  }

  return date.getTime()
}
function streamChatRequest(params) {
  const { content, sender, authorization, onMessage, onError, onComplete } = params

  // 请求参数
  const requestData = {
    channel: '',
    data: {
      content: content,
      type: 1,
    },
    fromType: 1,
    mallId: getApp().globalData.mallId,
    origin: 1,
    proxySend: false,
    sender: sender || '5sgqmws2k',
  }

  console.log('开始流式请求，参数:', requestData)
  let responseDataContent = ''
  let responseDataMcObj = {}
  let chunkBuffer = '' // 跨chunk的不完整JSON缓冲区
  // 创建请求任务 - 使用新的方法
  const requestTask = wx.request({
    url: `${getApp().globalData.domain}api/assistant2/chat/chat-messages`,
    method: 'POST',
    header: {
      'Content-Type': 'application/json',
      Authorization: authorization,
      Accept: 'text/event-stream',
    },
    data: requestData,
    enableChunked: true,
    enableCache: false,
    timeout: 60000, // 60秒超时
    responseType: 'text',
    success: res => {
      console.log('请求成功，状态码:', res.statusCode)
      if (res.statusCode === 200) {
        console.log('请求完成，数据接收完毕')
      } else {
        console.error('请求异常，状态码:', res.statusCode)
        if (onError) {
          onError(new Error(`HTTP ${res.statusCode}`))
        }
      }
    },
    fail: error => {
      console.error('请求失败:', error)
      if (onError) {
        onError(error)
      }
    },
    complete: () => {
      console.log('请求完成')
      responseDataContent = ''
      responseDataMcObj = {}
      if (onComplete) {
        onComplete()
      }
    },
  })

  console.log('请求任务创建完成:', requestTask)

  // 监听分块数据 - 使用标准方法
  if (requestTask && requestTask.onChunkReceived) {
    console.log('开始设置onChunkReceived监听器')

    requestTask.onChunkReceived(res => {
      // console.log('onChunkReceived被触发:', res)
      try {
        if (!res.data) {
          console.log('分块数据为空')
          return
        }

        // 处理不同格式的数据
        let text = ''
        if (typeof res.data === 'string') {
          text = res.data
          // console.log('收到字符串数据:', text)
        } else if (res.data instanceof ArrayBuffer) {
          const uint8Array = new Uint8Array(res.data)
          text = decodeUTF8(uint8Array)
          // console.log('收到ArrayBuffer数据，转换后:', text)
        } else {
          console.log('收到其他格式数据:', res.data)
          // 尝试转换为字符串
          try {
            const uint8Array = new Uint8Array(res.data)
            text = decodeUTF8(uint8Array)
            console.log('转换后文本:', text)
          } catch (e) {
            console.error('数据转换失败Uint8Array:', e)
            return
          }
        }

        // 处理SSE格式的数据
        if (text) {
          console.log('开始处理SSE数据，文本长度:', text.length)

          // 将上次未处理完的缓冲区内容拼接到本次数据头部
          const combined = chunkBuffer + text
          chunkBuffer = ''

          // 按行分割
          const lines = combined.split('\n')
          console.log('分割后的行数:', lines.length)

          lines.forEach((line, index) => {
            const trimmedLine = line.trim()
            // console.log(`处理第${index + 1}行: "${trimmedLine}"`)
            console.log('处理第' + index + '行:')
            if (trimmedLine) {
              let jsonStr = trimmedLine
              if (jsonStr.trim()) {
                try {
                  const data = JSON.parse(jsonStr)
                  console.log('JSON解析成功，调用onMessage:', data)
                  if (onMessage) {
                    if (data.bizCode == 1) {
                      console.log(data.data.content)
                      responseDataContent += data?.data?.content || ''
                      if (data.data.type == 2) {
                        responseDataMcObj = data.data.data || {}
                      }
                      data.data = {
                        ...data.data,
                        messageContent: { mcObj: { ...responseDataMcObj }, content: responseDataContent },
                        content: { ...data.data, mcObj: { ...responseDataMcObj } },
                        contentType: data.data.messageType,
                        timestamp: convertTimeStringToTimestamp(data.data.sendTime),
                      }
                      console.log('调用onMessage的参数data.data:', data.data)
                      handleData(data.data)
                      // console.log(responseDataContent + '==>')
                      // responseDataContent = data.data.content = responseDataContent + data?.data?.content
                    }
                    // console.log('文本组装完成的data：', data.data)
                    // if (index == 1) {
                    //   debugger
                    // }
                    onMessage(data)
                  }
                } catch (parseError) {
                  // JSON不完整，存入缓冲区等待下一个chunk补全
                  console.warn('JSON不完整，存入缓冲区等待下一chunk:', jsonStr)
                  chunkBuffer += jsonStr
                }
              } else {
                console.log('JSON字符串为空')
              }
            } else if (trimmedLine.startsWith('event: ')) {
              const eventType = trimmedLine.substring(7)
              console.log('收到事件类型:', eventType)
            } else if (trimmedLine === '') {
              console.log('空行，忽略')
            } else {
              console.log('收到非标准格式数据:', trimmedLine)
            }
          })
        }
      } catch (error) {
        console.error('处理分块数据失败:', error)
        if (onError) {
          onError(error)
        }
      }
    })

    console.log('onChunkReceived监听器设置完成')
  } else {
    console.error('当前环境不支持onChunkReceived，尝试备用方案')

    // 备用方案：使用普通的请求然后轮询
    fallbackRequest(params)
    return
  }

  // 返回控制对象
  return {
    close: () => {
      if (requestTask) {
        requestTask.abort()
        console.log('请求已取消')
      }
    },
    task: requestTask,
  }
}
function handleData(item) {
  let contentClazz = MessageConfig.getMessageContentClazz(item.contentType)
  let content = new contentClazz()
  content.type = item.contentType
  content.content = item.messageContent.content
  content.mcObj = item.content.mcObj || {}
  item.messageContent = content
  return item
}
// 备用请求方案
function fallbackRequest(params) {
  const { content, sender, authorization, onMessage, onError, onComplete } = params

  console.log('使用备用请求方案')

  const requestData = {
    channel: '',
    data: {
      content: content,
      type: 1,
    },
    fromType: 1,
    mallId: 10008,
    origin: 1,
    proxySend: false,
    sender: sender,
  }

  wx.request({
    url: 'https://m-t.mallcoo.cn/api/assistant2/chat/chat-messages',
    method: 'POST',
    header: {
      'Content-Type': 'application/json',
      Authorization: authorization,
      groupId: '10008',
      projectId: '10008',
      mallId: '10008',
      Accept: 'text/event-stream',
    },
    data: requestData,
    success: res => {
      if (res.statusCode === 200) {
        console.log('备用方案请求成功:', res)
        if (res.data && onMessage) {
          // 假设返回的是完整数据
          onMessage(res.data)
        }
      } else {
        console.error('备用方案请求失败，状态码:', res.statusCode)
        if (onError) {
          onError(new Error(`HTTP ${res.statusCode}`))
        }
      }
    },
    fail: error => {
      console.error('备用方案请求失败:', error)
      if (onError) {
        onError(error)
      }
    },
    complete: () => {
      if (onComplete) {
        onComplete()
      }
    },
  })
}

/**
 * 将 IM(centrifuge) 推送的单条消息，加工成与 SSE 第 185-193 行 `data.data` 完全一致的结构，
 * 并最终对应到 handleData(data.data) 的入参结构。
 *
 * SSE 中的加工逻辑（参考 request.js 185-193 行）：
 *   responseDataContent += data?.data?.content || ''
 *   if (data.data.type == 2) {
 *     responseDataMcObj = data.data.data || {}
 *   }
 *   data.data = {
 *     ...data.data,
 *     messageContent: { mcObj: { ...responseDataMcObj }, content: responseDataContent },
 *     content: { ...data.data, mcObj: { ...responseDataMcObj } },
 *     contentType: data.data.messageType,
 *     timestamp: convertTimeStringToTimestamp(data.data.sendTime),
 *   }
 *   handleData(data.data)
 *
 * IM 推送的 rawData 即对应 SSE 中的 data.data（单条整消息，无需分片累加）。
 *
 * @param {Object} rawData - IM 推送的原始消息，结构如：
 *   {
 *     messageType, sendTime, messageId, fromType, category, sender,
 *     data: {}, type: 1, content: "..."
 *   }
 * @returns {Object} 与 SSE handleData(data.data) 入参结构完全一致的对象
 */
function formatImMessage(rawData) {
  if (!rawData || typeof rawData !== 'object') return rawData

  // 对应 SSE：responseDataContent += data?.data?.content || ''
  // IM 是整条消息，不需要累加，直接取
  const responseDataContent = rawData?.content || ''

  // 对应 SSE：if (data.data.type == 2) { responseDataMcObj = data.data.data || {} }
  let responseDataMcObj = {}
  if (rawData.type == 2) {
    responseDataMcObj = rawData.data || {}
  }

  // 对应 SSE：data.data = { ...data.data, messageContent, content, contentType, timestamp }
  const formatted = {
    ...rawData,
    messageContent: { mcObj: { ...responseDataMcObj }, content: responseDataContent },
    content: { ...rawData, mcObj: { ...responseDataMcObj } },
    contentType: rawData.messageType,
    timestamp: Date.now(),
  }

  // 与 SSE 链路完全一致：再走一次 handleData，把 messageContent 实例化为
  // MessageConfig.getMessageContentClazz(contentType) 对应的 MessageContent 类实例
  return handleData(formatted)
}

// 导出函数
module.exports = {
  streamChatRequest,
  formatImMessage,
  convertTimeStringToTimestamp,
}
