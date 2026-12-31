import { wxp } from './util';

/**
 * 使用https协议发送sensor
 * @param {*} url 
 */
const HttpsV2Locator = class HttpsLocator {
  constructor(url, place_id, token) {
    this.url = url;
    this.place_id = place_id;
    this.token = token;
  }

  sendMessage(data) {
    const sendData = (typeof data === 'string') ? data : JSON.stringify(data)
    return wxp.request({
      method: 'POST',
      url: this.url,
      data: {
        place_id: this.place_id,
        token: "" + this.token,
        msg: sendData,
        get_position: false
      },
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

export { HttpsV2Locator }