import { wxp, translateToMajorAndBattery } from './util';

const ENUM_BLE_CONNECTED = {
  UNDEFINED: 0,
  OPEN: 1,
  CLOSE: 2,
}

const ENUM_SENSOR = {
  IBEACON: 'ibeacon',
  DEVICEMOTION: 'deviceMotion',
  GPS: 'gps',
  ACCELEROMETER : 'accelerometer',
  COMPASS : 'compass'
}

const Sensor = class Sensor {
  constructor(platform, uuids, isChargeVersion, collectSensors, emitSensorData = () => {}) {
    this.platform = platform;
    this.uuids = uuids;
    this.collectSensors = collectSensors;
    this.beaconMap = {};
    this.intervalBeaconID = null;
    this.intervalAndroidBeaconId = null;
    this.intervalGPSID = null;
    this.location = null;
    this.isBLEConnected = ENUM_BLE_CONNECTED.UNDEFINED; // 0， 1 开启； 2 关闭
    this.isShowModal = false;
    this.isChargeVersion = isChargeVersion;
    this.emitSensorData = emitSensorData;
  }

  async startSensors() {
    console.log('start --------- sensor');
    if (this.collectSensors.includes(ENUM_SENSOR.ACCELEROMETER)){
      wxp.startAccelerometer({ interval: 'game' });
    }
    if (this.collectSensors.includes(ENUM_SENSOR.COMPASS)){
      wxp.startCompass();
    }
    if (this.collectSensors.includes(ENUM_SENSOR.DEVICEMOTION)){
      try { wxp.startDeviceMotionListening({ interval: 'normal' }); } catch (error) { console.log(error) }
    }
    if (this.collectSensors.includes(ENUM_SENSOR.IBEACON)){
      this.startBeacon();
    }
    if (this.collectSensors.includes(ENUM_SENSOR.GPS)){
    //   this.startGPS();
    }
   
    this.startCollect();
  }

  async stopSensors() {
      console.log('stop --------- sensor')
      if (this.collectSensors.includes(ENUM_SENSOR.ACCELEROMETER)){
        try { await wxp.stopAccelerometer(); } catch(error) { console.log(error) };
      }
      if (this.collectSensors.includes(ENUM_SENSOR.COMPASS)){
        try { await wxp.stopCompass(); } catch (error) { console.log(error) }
      }
      if (this.collectSensors.includes(ENUM_SENSOR.DEVICEMOTION)){
        try { await wxp.stopDeviceMotionListening(); } catch (error) { console.log(error) }
      }
      if (this.collectSensors.includes(ENUM_SENSOR.IBEACON)){
        try { await this.stopBeacon(); } catch (error) { console.log(error) }
      }
      if (this.collectSensors.includes(ENUM_SENSOR.GPS)){
        // try { await this.stopGPS(); } catch (error) { console.log(error) }
      }
  }

  verifyBLEModal() {
    if (this.isShowModal || this.isBLEConnected !== ENUM_BLE_CONNECTED.CLOSE) {
      return Promise.reject();
    }
    this.isShowModal = true;
    return wxp.showModal({
      title: '提示',
      confirmText: '关闭',
      showCancel: false,
      content: '请打开蓝牙设备'
    }).then(res => {
      this.isShowModal = false;
      return res;
    }).catch(err => {
      console.log(err, '------')
    }) 
  }

  startBeaconDiscovery() {
    console.log('uuids-----', this.uuids);
    return wxp.startBeaconDiscovery({ uuids: this.uuids }).then(res => {
      this.isBLEConnected = ENUM_BLE_CONNECTED.OPEN;
    }).catch(err => {
      if (err.errCode === 11001) {
        // 蓝牙服务不可用
        this.isBLEConnected = ENUM_BLE_CONNECTED.CLOSE;
      }
      this.verifyBLEModal();
    })
  }

  stopBeaconDiscovery() {
    return wxp.stopBeaconDiscovery()
  }

  async startBeacon() {
    const { platform } = this;
    try { await this.startBeaconDiscovery(); } catch (error) { console.log(error) }
    if (platform !== 'ios') {
      this.intervalBeaconID = setInterval(async () => {
        try { await this.stopBeaconDiscovery();  } catch (error) { console.log(error) }
        try { await this.startBeaconDiscovery(); } catch (error) { console.log(error) }
        this.onUpdateBeacon();
      }, 13000)

      this.intervalAndroidBeaconId = setInterval(async () => {
        const beaconList = this.getAndroidBeaconList();
        if (beaconList.length !== 0) {
          this.pushSensorData(ENUM_SENSOR.IBEACON, beaconList);
        }
      }, 1000);
    }
  }

  stopBeacon() {
    const { platform } = this;
    if (platform !== 'ios') {
      if (this.intervalBeaconID) {
        clearInterval(this.intervalBeaconID);
        this.intervalBeaconID = null;
      }
      if (this.intervalAndroidBeaconId) {
        clearInterval(this.intervalAndroidBeaconId);
        this.intervalAndroidBeaconId = null;
      }
    }
    return this.stopBeaconDiscovery();
  }

//   async startGPS() {
//     const STEP = 500;
//     const RESET_GPS_TIME = 4 * 1000; // gps获取不到信号的重启间隔
//     try { await wxp.startLocationUpdate(); } catch (error) { console.log(error) }
//     let lastGps = null
//     let lastGpsTime = Date.now();
//     this.intervalGPSID = setInterval(async () => {
//       if (this.location && lastGps !== this.location) {
//         lastGps = this.location
//         lastGpsTime = Date.now()
//         return this.pushSensorData(ENUM_SENSOR.GPS, this.location, { frame: 'gcj02' });
//       }
//       if (Date.now() - lastGpsTime >= RESET_GPS_TIME) {
//         try {await this.stopGPS()}catch(e){console.log(e);}
//         this.location = null;
//         setTimeout(() => {
//           this.startGPS()
//           this.onUpdateGPS()
//         }, 500)
//       }
//     }, STEP);
//   }

//   stopGPS() {
//     if (this.intervalGPSID) {
//       clearInterval(this.intervalGPSID);
//       this.intervalGPSID = null;
//     }
//     return wxp.stopLocationUpdate();
//   }

  getAndroidBeaconList() {
    const { beaconMap, isChargeVersion } = this;
    let beaconList = [];
    if (isChargeVersion) {
      Object.entries(beaconMap).forEach(([key, beacon]) => {
        const { uuid, major, minor, rssi, accuracy, battery } = beacon;
        let newRssi = null;
        let count = 0;
        if (rssi.length > 1) {
          const rssiTotal = rssi.reduce((total, cur) => {
            if (cur < 0) {
              // rssi负数为正常现象，正数为异常现象
              total += cur;
              count += 1;
            }
            return total;
          }, 0)
          newRssi = rssiTotal / count;
        } else {
          newRssi = rssi[0];
        }
        beaconList.push([uuid, major, minor, newRssi, accuracy, battery])
      })
    } else {
      Object.entries(beaconMap).forEach(([key, beacon]) => {
        const { uuid, major, minor, rssi, accuracy } = beacon;
        let newRssi = null;
        let count = 0;
        if (rssi.length > 1) {
          const rssiTotal = rssi.reduce((total, cur) => {
            if (cur < 0) {
              // rssi负数为正常现象，正数为异常现象
              total += cur;
              count += 1;
            }
            return total;
          }, 0)
          newRssi = rssiTotal / count;
        } else {
          newRssi = rssi[0];
        }
        beaconList.push([uuid, major, minor, newRssi, accuracy])
      })
    }
    this.beaconMap = {};
    return beaconList;
  }

  startCollect() {
    if (this.collectSensors.includes(ENUM_SENSOR.ACCELEROMETER)){
      this.onUpdateAccelerometer();
    }
    if (this.collectSensors.includes(ENUM_SENSOR.COMPASS)){
      this.onUpdateCompass();
    }
    if (this.collectSensors.includes(ENUM_SENSOR.DEVICEMOTION)){
      this.onUpdateDeviceMotion();
    }
    if (this.collectSensors.includes(ENUM_SENSOR.IBEACON)){
      this.onUpdateBeacon();
      this.onUpdateBLEConnected();
    }
    if (this.collectSensors.includes(ENUM_SENSOR.GPS)){
    //   this.onUpdateGPS();
    }
  }

  async onUpdateBeacon() {
    try { await wxp.offBeaconUpdate(); } catch (error) { console.log(error) }
    wxp.onBeaconUpdate(res => {
      console.log('--------onbeacon update success--------', res, +new Date())
      const { beacons } = res;
      const { platform, isChargeVersion } = this;
      if (isChargeVersion) {
        const ibeacons = beacons
                          .map(i => {
                            const [ battery, major ] = translateToMajorAndBattery(i.major)
                            return [i.uuid, major, i.minor, i.rssi, i.accuracy, battery]
                          })
                          .filter(i => i[3] !== 0)
                          .sort((r, e) => (e[3] - r[3]))
        if (platform === 'ios') {
          this.pushSensorData(ENUM_SENSOR.IBEACON, ibeacons);
        } else {
          ibeacons.forEach(beacon => {
            const [ uuid, major, minor, rssi, accuracy, battery ] = beacon;
            const key = `${major}${minor}`;
            if (this.beaconMap[key]) {
              this.beaconMap[key].rssi.push(rssi);
            } else {
              this.beaconMap[key] = {
                uuid,
                major,
                minor,
                rssi: [rssi, ], // 为啥要空一个
                accuracy,
                battery
              }
            }
          });
        }
      } else {
        const ibeacons = beacons.map(i => [i.uuid, i.major, i.minor, i.rssi, i.accuracy])
                              .filter(i => i[3] !== 0)
                              .sort((r, e) => (e[3] - r[3]))
        if (platform === 'ios') {
          this.pushSensorData(ENUM_SENSOR.IBEACON, ibeacons);
        } else {
          ibeacons.forEach(beacon => {
            const [ uuid, major, minor, rssi, accuracy ] = beacon;
            const key = `${major}${minor}`;
            if (this.beaconMap[key]) {
              this.beaconMap[key].rssi.push(rssi);
            } else {
              this.beaconMap[key] = {
                uuid,
                major,
                minor,
                rssi: [rssi, ], // 为啥要空一个
                accuracy,
              }
            }
          });
        }
      }
    })
  }

//   async onUpdateGPS() {
//     try { await wxp.offLocationChange(); } catch (error) { console.log(error) }
//     wxp.onLocationChange(res => {
//       this.location = res;
//     })
//   }

  async onUpdateBLEConnected() {
    if (this.platform !== 'ios') {
      return;
    }
    // 安卓会此服务会一直change
    console.log('----update ble connected----')
    try { await wxp.offBeaconServiceChange(); } catch (error) { console.log(error) }
    wxp.onBeaconServiceChange(async res => {
      console.log('----update ble connected change----')
      if (res.available === false) {
        this.isBLEConnected = ENUM_BLE_CONNECTED.CLOSE;
      } else {
        this.isBLEConnected = ENUM_BLE_CONNECTED.OPEN;
      }
      try { await this.stopBeacon(); } catch (error) { console.log(error) }
      this.startBeacon();
      this.onUpdateBeacon();
      this.verifyBLEModal();
    })
  }

  async onUpdateDeviceMotion() {
    try { await wxp.offDeviceMotionChange(); } catch (error) { console.log(error) }
    wxp.onDeviceMotionChange(res => {
      const { alpha, beta, gamma } = res;
      const { platform } = this;
      const data = platform === 'ios' ? [ alpha, beta, gamma ] : [ 360 - alpha, -beta, -gamma ];
      this.pushSensorData(ENUM_SENSOR.DEVICEMOTION, data);
    });
  }

  async onUpdateAccelerometer() {
    try { await wxp.offAccelerometerChange(); } catch (error) { console.log(error) }
    wxp.onAccelerometerChange(res => {
      const { x, y, z } = res;
      this.pushSensorData(ENUM_SENSOR.ACCELEROMETER, [x, y, z].map(i => -9.8 * i));
    });
  }

  // async onUpdateGyroscope() {
  //   try { await wxp.offGyroscopeChange(); } catch (error) { console.log(error) }
  //   wxp.onGyroscopeChange(res => {
  //     const { x, y, z } = res;
  //     this.pushSensorData(ENUM_SENSOR.GYROSCOPE, [x, y, z]);
  //   })
  // }

  async onUpdateCompass() {
    try { await wxp.offCompassChange(); } catch (error) { console.log(error) }
    wxp.onCompassChange(res => {
      const { direction } = res;
      this.pushSensorData(ENUM_SENSOR.COMPASS, direction);
    });
  }

  pushSensorData(type, res, other = {}) {
    const data = {
      type,
      timestamp: this.getTimestamp(),
      res,
      ...other
    }
    this.emitSensorData(data);
  }

  getTimestamp() {
    return (Date.now()) / 1000;
  }

}

export { Sensor }