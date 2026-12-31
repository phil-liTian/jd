import { Sensor } from "./sensor";
import { WebSocket } from "./websocket";
import { generateID } from './util';
import { HttpsV2Locator } from "./https-v2";
import config from "../config";

const Locator = class {
  constructor() {
    this.uid = generateID();
    this.uuids = [
      'FDA50693-A4E2-4FB1-AFCF-C6EB07647825',
      'AB8190D5-D11E-4941-ACC4-42F30510B408', 
      '500A3E07-E190-4D1F-8CC3-3F76925346C8',
      '1918FC80-B111-3441-A9AC-B1001C2FE510',
      'A99BC9DF-84AE-418C-BF7B-2DD963FE109F',
      'a99bc9df-84ae-418c-bf7b-2dd963fe109f',
      "B3CCF8A5-4B67-41DF-870F-D42E34229F25",
      "00000000-0000-0000-0000-000000000123",
    ];
    this.uploadInterval = 1000;
    this.intervalUploadTimer = null;
    this.store = [];
    this.websocket = null;
    this.sensor = null;
    this.firstAliveMsg = true;
    this.miniAuth = { scopUserLocation: true, scopeBluetooth: true  } 
    this.useHttps = false;
    this.noIbeaconTime = 0;
    this.index = 0;
    this.place_id = config.place_id;
    this.token = "";
  }

  updateOptions({ platform, socketUrl, isChargeVersion, uploadInterval, collectSensors = ['ibeacon'], useHttps = false, place_id, token }) {
    this.platform = platform;
    this.socketUrl = socketUrl;
    this.isChargeVersion = isChargeVersion;
    this.collectSensors = collectSensors;
    this.uploadInterval = uploadInterval;
    this.useHttps = useHttps;
    this.place_id = place_id;
    this.token = token
  }

  start(options) {
    this.stop();
    this.updateOptions(options);
    this.initSocket();
    this.initSensor()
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

   async getMiniLocationAuth() {
    const config = { scopUserLocation: true, scopeBluetooth: true }
    try {
        const { authSetting } = await wx.getSetting({
            withSubscriptions: true,
        });
        config.scopUserLocation = authSetting['scope.userLocation'];
        config.scopeBluetooth = authSetting['scope.bluetooth'];
        if (!(config.scopUserLocation && config.scopeBluetooth)) {
            const { authSetting: authSetting2 } = await wx.openSetting()
            console.log("authSetting2", authSetting2)
            config.scopUserLocation = authSetting2['scope.userLocation'];
            config.scopeBluetooth = authSetting2['scope.bluetooth'];
        }
        return config
    } catch (e) {
        console.log("authSetting2 error", e)
        return config
    }
  }


  async sendAliveMsg() {
    const { locationEnabled, bluetoothEnabled } = wx.getSystemInfoSync();
    let authUserLocation = this.miniAuth
    if (this.firstAliveMsg) {
      this.firstAliveMsg = false;
      authUserLocation = await this.getMiniLocationAuth()
    }
    const locationAuthorized = await this.getWxLcoationAuthorized()
    const aliveMsg = { 
      msgtype: 'aliveMsg',
      locationEnabled: locationEnabled && authUserLocation.scopUserLocation && locationAuthorized , // 系统、应用和小程序授权GPS
      beacon: bluetoothEnabled, // 系统和应用授权蓝牙
      forward: true,
      scopeUserLocation: authUserLocation.scopUserLocation, // 小程序授权GPS
      noIbeaconTime: this.noIbeaconTime, // 没有beacon的上报次数，一般是1s上报1次
    };
    this.miniAuth = authUserLocation;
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
      console.log(deepCopyStore)
      if (!deepCopyStore.length) {
        return;
      }
      if (deepCopyStore.find(data => data.type === 'ibeacon')) {
        this.noIbeaconTime = 0;
      } else {
        this.noIbeaconTime ++;
      }
      this.store = [];
      const hasGps = deepCopyStore.length && deepCopyStore.some(item => item.type === 'gps')
      if (hasGps) {
        this.miniAuth.scopUserLocation = true
      }
      const beaconData = deepCopyStore.filter(item => item.type === "ibeacon")
      const otherData = deepCopyStore.filter(item => item.type !== "ibeacon")
      this.websocket.sendMessage({"command": "POSITION", "index": this.index++, "ts": Date.now(), "beacons": JSON.stringify(beaconData), "ext_sensors": JSON.stringify(otherData)});
      // this.sendAliveMsg()
    }, this.uploadInterval);
  }

  /**
   * 暂停发送消息
   */
  pause() {
    if (this.sensor) {
      this.sensor.stopSensors()
    }
    if (this.intervalUploadTimer) {
      clearInterval(this.intervalUploadTimer)
      this.intervalUploadTimer = null;
    }
  }

  /**
   * 继续发送消息
   */
  continue() {
    if (this.sensor) {
      this.sensor.startSensors()
    }
    this.startUploadInterval()
  }

  /**
   * 创建一个发送连接
   */
  initSocket() {
    const {websocket, useHttps, socketUrl} = this;
    if (!websocket) {
      if (useHttps) {
        const url = socketUrl.replace('wss://', "https://").replace('/indoor/sensor', "/indoor/position-by-beacon")
        this.websocket = new HttpsV2Locator(url, this.place_id, this.token)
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