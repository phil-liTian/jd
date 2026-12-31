import { wxp } from './util';
import { throttle } from '../throttle'

const WebSocket = class WebSocket {
  constructor(url) {
    this.url = url;
    this.isConnected = false;
    this.registeredOnce = null;
    this.isConnecting = false;
  }

  // TODO 保证全局只有一个socket是在尝试重新连接的
  connect = throttle(() => {
    const { url, isConnecting } = this;
    if (isConnecting) return
    this.isConnecting = true
    console.log('-------start socket-------', url)
    wxp.connectSocket({url})
      .then(res => {
        this.isConnected = true;
        console.log(res, 'connectSocket')
      }).catch(err => {
        this.isConnected = false;
        this.connect();
        console.log(err, '-------')
      })
      .finally(() => {
        this.isConnecting = false
      })
  }, 3000)

  start() {
    this.stop()
    this.connect()
    this.onSocketMessage();
  }


  stop() {
    console.log('-------stop socket-------')
    return wxp.closeSocket({code: 1000, reason: '用户关闭socket'}).then(res => {
      this.isConnected = false;
    }).catch(err => {})
  }

  sendMessage(data) {
    console.log('sendMessage is connected', this.isConnected)
    // 没有连接 webSocket 就不发送了
    if (!this.isConnected) {return}

    let sendData;
    if (Array.isArray(data)) {
      const beaconData = {
        action:'BEACON',
        data,
        position:true,
        request_ts:+new Date()
      }
      const beaconSet = new Set()
      data.forEach(item => {
        const { res } = item;
        res.forEach(i => {
          beaconSet.add(`${i[1]},${i[2]}`)
        })
      });
      console.log('beacon major minor', [...beaconSet]);
      sendData = (typeof beaconData === 'string') ? beaconData : JSON.stringify(beaconData)
    } else {
      sendData = (typeof data === 'string') ? data : JSON.stringify(data)
    }
    console.log('sendData', sendData)
    return wxp.sendSocketMessage({data: sendData}).then(res => {
      // console.log('send data correct---------------', sendData)
    }).catch(({errMsg}) => {
      console.log(errMsg);
      this.reConnect(errMsg);
    })
  }

  // 根据sendSocketMessage错误码设定重连机制
  async reConnect(errMsg) {
    if (errMsg.indexOf('taskID not exist') > 0) {
      // 小程序长时间退出后台websocket task会被销毁；需要断开创建新的task，
      if (this.isConnected === true) {
        await this.stop();
        this.start();
      } else {
        this.start();
      }
    } else if (errMsg.toLowerCase().indexOf('websocket is not connected') > 0 && this.isConnected) {
      this.isConnected = false;
      this.start();
    }
  }

  onSocketMessage() {
    // 因为监听无法取消，所有保证只执行一次
    if (this.registeredOnce) {
      return;
    }
    this.registeredOnce = true

    wx.onSocketMessage((data) => {
      console.log('receive', data)
    })

    wx.onSocketOpen(() => {
      console.log('socketOpen---------')
      this.isConnected = true;
    });
  
    wx.onSocketError((err) => {
      console.log('socketError---------', err)
      this.isConnected = false;
      setTimeout(() => {
        this.start();
      }, 3000)
    });
  }
}

export { WebSocket }