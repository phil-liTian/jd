import { Sensor } from "./sensor";
import { WebSocket } from "./websocket";
import { generateID } from './util';
import { HttpsLocator } from "./https";

const Locator = class {
  constructor() {
    this.uid = generateID();
    this.uuids = [
      'FDA50693-A4E2-4FB1-AFCF-C6EB07647825',
      'AB8190D5-D11E-4941-ACC4-42F30510B408', 
      '500A3E07-E190-4D1F-8CC3-3F76925346C8',
    ];
    this.uploadInterval = 1000;
    this.intervalUploadTimer = null;
    this.store = [];
    this.websocket = null;
    this.sensor = null;
    this.firstAliveMsg = true;
    this.openGps = true
    this.useHttps = false;
  }

  updateOptions({ platform, socketUrl, isChargeVersion, uuids, uploadInterval, collectSensors = ['ibeacon', 'deviceMotion', 'gps', 'accelerometer', 'compass'], useHttps = false }) {
    this.platform = platform;
    this.socketUrl = socketUrl;
    this.isChargeVersion = isChargeVersion;
    this.collectSensors = collectSensors;
    this.uuids = uuids;
    this.uploadInterval = uploadInterval;
    this.useHttps = useHttps
  }

  start(options) {
    this.stop();
    this.updateOptions(options);
    this.initSocket();
    this.initSensor()
  }

  getMiniLocationAuth() {
    return wx.getSetting({
      withSubscriptions: true,
    })
      .then(({authSetting}) => {
        return authSetting['scope.userLocation']
      })
      .catch(() => {
        return false
      })
  }

  getWxLcoationAuthorized() {
    return new Promise((resolve, reject) => {
      if (wx.getAppAuthorizeSetting) {
        resolve(wx.getAppAuthorizeSetting().locationAuthorized === 'authorized')
      } else {
        wx.getSystemInfoAsync({
          success: (result) => {
            resolve(result.locationAuthorized)
          },
          fail: reject
        })
      }
    })
  }

  async sendAliveMsg() {
    const { locationEnabled, bluetoothEnabled } = wx.getSystemInfoSync();
    let authUserLocation = this.openGps
    if (this.firstAliveMsg) {
      this.firstAliveMsg = false;
      authUserLocation = await this.getMiniLocationAuth()
    }
    const locationAuthorized = await this.getWxLcoationAuthorized()
    const aliveMsg = { 
      msgtype: 'aliveMsg',
      locationEnabled: locationEnabled && authUserLocation && locationAuthorized , // 系统、应用和小程序授权GPS
      beacon: bluetoothEnabled, // 系统和应用授权蓝牙
      forward: true,
      scopeUserLocation: authUserLocation, // 小程序授权GPS
    };
    this.openGps = authUserLocation;
    this.websocket.sendMessage(aliveMsg);
  }

  stop() {
    if (this.sensor) {
      this.sensor.stopSensors();
    }
    if (this.websocket) {
      this.websocket.stop();
    }
    this.pause()
  }

  /**
   * 开启上报sensor定时器
   */
  startUploadInterval() {
    this.pause()
    this.intervalUploadTimer = setInterval(() => {
      const deepCopyStore = JSON.parse(JSON.stringify(this.store));
      if (!deepCopyStore.length) {
        console.log('未收到beacon数据');
        return;
      }
      this.store = [];
      const hasGps = deepCopyStore.length && deepCopyStore.some(item => item.type === 'gps')
      if (hasGps) {
        this.openGps = true
      }
      this.websocket.sendMessage(deepCopyStore);
      // this.sendAliveMsg()
    }, this.uploadInterval);
  }

  /**
   * 暂停发送消息
   */
  pause() {
    if (this.intervalUploadTimer) {
      console.log('clearInterval intervalUploadTimer')
      clearInterval(this.intervalUploadTimer)
      this.intervalUploadTimer = null;
    }
  }

  /**
   * 继续发送消息
   */
  continue() {
    this.startUploadInterval()
  }

  /**
   * 创建一个发送连接
   */
  initSocket() {
    const {websocket, useHttps, socketUrl} = this;
    if (!websocket) {
      if (useHttps) {
        const url = socketUrl.replace('wss://', "https://").replace('/locate/sensor', "/locate/http/sensor")
        this.websocket = new HttpsLocator(url)
      } else {
        this.websocket = new WebSocket(socketUrl);
      }
      this.websocket.start();
    }
  }

  /**
   * 初始化传感器
   */
  initSensor() {
    const { platform, uuids, isChargeVersion, collectSensors } = this;
    if (!this.sensor) {
      this.sensor = new Sensor(platform, uuids, isChargeVersion, collectSensors, (data) => {
        this.store.push(data);
      })
      this.startUploadInterval()
    }
    this.sensor.startSensors();
  }

}

export { Locator };