import axios from 'axios'
import config from '@/utils/config'
import { getToken } from '@/utils/auth'

export const getGenerate = (req, projectID, callback, isOpenDirection) => {
  var url = location.href.includes('mp-p') ? `${config.baseApi}/api/aigc/report/generate` : `${config.aiApi}/aigc/report/generate`
  if (isOpenDirection) {
    url = location.href.includes('mp-p') ? `${config.baseApi}/api/aigc/decision/generate` : `${config.aiApi}/aigc/decision/generate`
  }
  fetch(url, {
    method: 'POST',
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json',
      'Mallcoo-BI-Source': 'BI2.0',
      'Mallcoo-BI-Authorization': 'mp_session=' + getToken() || '',
      'Mallcoo-BI-ProjectID': projectID,
    },
    body: JSON.stringify(req),
  })
    .then(response => {
      if (!response.body) {
        throw new Error('ReadableStream not supported in this browser.')
      }

      if (response.status != 200) {
        callback({ isLoading: false, isLoadEnd: false })
        return
      }

      const reader = response.body.getReader()
      // 定义处理数据的逻辑
      const processChunk = ({ done, value }) => {
        if (done) {
          // 获取响应头
          const headers = {}
          for (let [key, value] of response.headers) {
            headers[key] = value
          }
          callback({ isLoading: false, isLoadEnd: true, headers, req })
          return
        }
        // 将收到的数据块转为字符串并处理
        const chunk = new TextDecoder('utf-8').decode(value)
        // 在这里处理数据块
        callback({ chunk })
        // 继续处理下一个数据块
        return reader.read().then(processChunk)
      }
      // 开始处理第一个数据块
      return reader.read().then(processChunk)
    })
    .catch(error => {
      console.log('Error:', error)
      callback({ isLoading: false, error })
    })
}

// 赞 踩
export const postReportVote = (req, projectID, callback) => {
  var url = location.href.includes('mp-p') ? `${config.baseApi}/api/aigc/report/vote` : `${config.aiApi}/aigc/report/vote`
  axios({
    method: 'POST',
    url: url,
    headers: {
      'Content-Type': 'application/json',
      'Mallcoo-BI-Source': 'BI2.0',
      'Mallcoo-BI-Authorization': 'mp_session=' + getToken() || '',
      'Mallcoo-BI-ProjectID': projectID,
    },
    data: req,
  })
    .then(response => {
      // 处理响应数据
      callback({ data: response.data, req })
    })
    .catch(error => {
      console.log('Error:', error)
      callback({ error })
    })
}

export const postDecisionDirectionGenerate = (req, projectID, callback) => {
  var url = location.href.includes('mp-p') ? `${config.baseApi}/api/aigc/decision/direction/generate` : `${config.aiApi}/aigc/decision/direction/generate`
  fetch(url, {
    method: 'POST',
    credentials: 'include',
    headers: {
      'Content-Type': 'application/json',
      'Mallcoo-BI-Source': 'BI2.0',
      'Mallcoo-BI-Authorization': 'mp_session=' + getToken() || '',
      'Mallcoo-BI-ProjectID': projectID,
    },
    body: JSON.stringify(req),
  })
    .then(response => {
      if (!response.body) {
        throw new Error('ReadableStream not supported in this browser.')
      }

      if (response.status != 200) {
        callback({ isLoading: false, isLoadEnd: false })
        return
      }

      const reader = response.body.getReader()
      // 定义处理数据的逻辑
      const processChunk = ({ done, value }) => {
        if (done) {
          // 获取响应头
          const headers = {}
          for (let [key, value] of response.headers) {
            headers[key] = value
          }
          callback({ isLoading: false, isLoadEnd: true, headers, req })
          return
        }
        // 将收到的数据块转为字符串并处理
        const chunk = new TextDecoder('utf-8').decode(value)
        // 在这里处理数据块
        callback({ chunk })
        // 继续处理下一个数据块
        return reader.read().then(processChunk)
      }
      // 开始处理第一个数据块
      return reader.read().then(processChunk)
    })
    .catch(error => {
      console.log('Error:', error)
      callback({ isLoading: false, error })
    })
}
