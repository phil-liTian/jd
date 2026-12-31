const WebSocket = class WebSocket {
  constructor(url) {
    this.url = url;
    this.taskSocket = null;
    this.isConnected = false;
    this.isConnecting = false;
    this.closed = false;
  }

  // TODO 保证全局只有一个socket是在尝试重新连接的
  connent = () => {
    const { url, isConnecting } = this;
    if (isConnecting) {return reject(new Error('Already connecting'))}
    this.isConnecting = true
    console.log('-------start socket-------', url)
    this.taskSocket = wx.connectSocket({ url, })
    this.isConnecting = false;
  }

  async start() {
    if (this.taskSocket && this.taskSocket.readyState === this.taskSocket.OPEN) {return}
    if (this.closed) { return }
    this.connent()
    if (this.taskSocket) {
      this.onSocketMessage();
    }
  }


  stop(closed = true) {
    console.log('-------stop socket-------')
    return new Promise((resolve, reject) => {
      if (!this.taskSocket) {
        this.isConnected = false;
        this.closed = closed;
        resolve()
      } else {
        this.taskSocket.close({
          complete: () => {
            this.isConnected = false;
            this.taskSocket = null;
            this.closed = closed;
            resolve()
          },
        })
      }
    })
  }

  sendMessage(data) {
    return new Promise((resolve, reject) => {
      const sendData = (typeof data === 'string') ? data : JSON.stringify(data)
      // 没有连接 webSocket 就不发送了
      if (!this.isConnected || !this.taskSocket) {return resolve()}
      this.taskSocket.send({
        data: sendData,
        success: resolve,
        fail: () => {
          this.isConnected = false;
          this.taskSocket = null;
          this.start();
        }
      })
    })
  }

  onSocketMessage() {
    // 因为监听无法取消，所有保证只执行一次
    if (!this.taskSocket) {
      return;
    }
    this.registeredOnce = true

    this.taskSocket.onMessage((data) => {
      // console.log(6666, data)
    })

    this.taskSocket.onOpen(() => {
      console.log('socketOpen---------')
      this.isConnected = true;
    });
  
    this.taskSocket.onError((err) => {
      console.log('socketError---------', err)
      this.isConnected = false;
      this.taskSocket = null;
      setTimeout(() => {
        this.start();
      }, 3000)
    });

    this.taskSocket.onClose((err) => {
      console.log('socketClose---------', err)
      this.isConnected = false;
      this.taskSocket = null;
      setTimeout(() => {
        this.start();
      }, 3000)
    });
  }
}

export { WebSocket }