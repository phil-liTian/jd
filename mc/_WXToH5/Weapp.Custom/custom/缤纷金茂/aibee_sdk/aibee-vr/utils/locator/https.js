import { wxp } from './util';

/**
 * 使用https协议发送sensor
 * @param {*} url 
 */
const HttpsLocator = class HttpsLocator {
  constructor(url) {
    this.url = url;
    this._init()
  }

  async _init() {
    try {
      const res = await wxp.request({
        method: 'POST',
        url: this.url,
        data: {action: "START"},
      })
      if (res.data.error_no !== 0) {
        console.log('[https _init error_no]', res.data.error_no)
        this._init()
      }
      
    } catch(e) {
      console.log('[https _init error]', e);
      this._init()
    }
  }

  sendMessage(data) {
    const sendData = (typeof data === 'string') ? data : JSON.stringify(data)
    return wxp.request({
      method: 'POST',
      url: this.url,
      data: sendData,
    }).then(res => {
      // console.log('send data correct---------------', sendData)
    }).catch(({errMsg}) => {
      console.log(errMsg);
    })
  }

  // 占位 和websocket保持一致，不报错
  start() {}
  stop() {}
}

export { HttpsLocator }