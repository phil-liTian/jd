"use strict";

const device = require('./device.js');

const debug = false;
const WEB_SOCKET_URL = 'ws://192.168.74.81:8060/location/mini';
const TIME_SYNC_URL = 'http://192.168.74.81:8060/echo';
const UUID_FOREVER = ['FDA50693-A4E2-4FB1-AFCF-C6EB07647825', 'AB8190D5-D11E-4941-ACC4-42F30510B408'];


const config = {
  firstTrack: true,
  gyroscope: false,
  accelerometer: false,
  ibeacon: false,
  compass: false,
  isWebSocketOpen: false,
  isStartBlue: true,
  platform: null,
  device: null,
  gpsTimer: null,
  locationEnabled: true,
  curLocation: {},

  robotTime: 0,
  startTime: 0,

  uploadTimer: null,
  wifiTimer: null,
  beaconTimer: null,
  isStartBeacon: false,


  uuids: [],

  sensors_socket: null,


  buffer: [],
  beaconMap: {},
  preBeaconMap: {},

  channel: 'message',

  isMatchRobot: false,
  userId: null,
  fileName: '',
  charge: true,
  updateFileName: null,

  isDisconShow: false,
  group: "LH_CQ",
  floor: "B2",
  type: 0,
  hearttime: 0,
  socketTimer: null,
  ishand: false
};


function getTimestamp(now) {
  return (now - config.startTime + config.robotTime) / 1000;
}

function startCollectData(callback) {
  startImu();
  startIbeacon();
  // startWiFi();
  startDeviceMotion();

  if (!config.gpsTimer) {
    startGps(callback);
  }

  startUploadTimer();

  //toast('开始同步位置');
}

function stopCollectData() {
  stopImu();
  stopIbeacon();
  // stopWiFi();
  stopDeviceMotion();

  stopGps();

  stopUploadTimer();

  clearData();

  //toast('停止同步位置');
}

function startImu() {
  wx.startAccelerometer({
    interval: 'game',
    success: () => {
      //console.log('wx.startAccelerometer success');
    },
    fail: (e) => {
      //console.log('wx.startAccelerometer fail', e);
    }
  });
  // wx.startGyroscope({
  //   interval: 'game',
  //   success: () => {
  //     //console.log('wx.startGyroscope success');
  //   },
  //   fail: (e) => {
  //     //console.log('wx.startGyroscope fail', e);
  //   }
  // });
  wx.startCompass({
    success: () => {
      console.log('wx.startCompass success');
    },
    fail: (e) => {
      console.log('wx.startCompass fail', e);
    }
  });
}

function stopImu() {
  wx.stopAccelerometer({
    success: (res) => {
      //console.log(res);
    }
  });
  // wx.stopGyroscope({
  //   success: (res) => {
  //     //console.log(res);
  //   }
  // });
  wx.stopCompass({
    success: (res) => {
      console.log("stopCompass", res);
    }
  });
}

function startDeviceMotion() {
  if (config.startDeviceMotion) return;
  wx.startDeviceMotionListening({
    interval: 'normal',
    success: () => {
      config.startDeviceMotion = true
      //console.log('wx.startDeviceMotionListening success');
    },
    fail: (e) => {
      //console.log('wx.startDeviceMotionListening fail', e);
    }
  });
}

function stopDeviceMotion() {
  wx.stopDeviceMotionListening({
    success: (res) => {
      config.startDeviceMotion = false;
      //console.log(res);
    }
  });
}

function toast(title) {
  const params = wx.getAccountInfoSync();
  // if (params.miniProgram.envVersion !== 'release') {
  //   wx.showToast({
  //     title
  //   });
  // }
}

function reconnectServer() {

  // if (!config.isDisconShow) {
  //     config.isDisconShow = true;

  if (config.socketTimer) clearInterval(config.socketTimer);
  config.socketTimer = setInterval(() => {
    startSocket();
  }, 3000);

  //startAll();

  // wx.showModal({
  //   title: '网络错误',
  //   content: '与服务器网络不稳定，是否重连？',
  //   success: function (res) {
  //     if (res.confirm) {
  //       startAll();
  //     } else {
  //     }
  //     config.isDisconShow = false;
  //   }
  // })
  //}
}



function showModalWindow(title, text, callback) {
  wx.showModal({
    title: title,
    content: text,
    success: function (res) {
      if (res.confirm) {
        //console.log('弹框后点取消')
        if (callback) callback();
      } else {
        //console.log('弹框后点取消')
      }
    }
  })
}

function startUploadTimer() {
  let timeout = config.platform === 'ios' ? 500 : 500;
  let beaconEmpty = 0;
  let hasBeacon = 0;
  if (config.uploadTimer)
    clearInterval(config.uploadTimer);
  config.uploadTimer = null;
  config.uploadTimer = setInterval(() => {
    ////console.log("startUploadTimer");
    let array = config.buffer;
    if (config.platform === 'ios') {
      //do nothing
      if (config.isStartBeacon == false) {
        wx.startBeaconDiscovery({
          uuids: config.uuids,
          success: resp => {
            config.isStartBeacon = true;
            console.log('ios--重启成功', resp);
          },
          fail: (e) => {
            console.log('ios-重启失败', e);
          }
        })
      }
    } else {
      let beaconList = getBeaconList();
      config.beaconMap = {};
      if (beaconList.length === 0) {
        console.log('beacon List is null.', beaconEmpty);
        beaconEmpty++;
        if (beaconEmpty >= 3 && config.platform !== 'ios') {
          // 关闭socket
          // clearInterval(config.beaconTimer);
          // restartBeacon();
          wx.stopBeaconDiscovery({
            success: (res) => {
              console.log('-----stop-beacon----', beaconEmpty);
              config.isStartBeacon = false;
              toast('关闭4次未上报')
              wx.startBeaconDiscovery({
                uuids: config.uuids,
                success: () => {
                  toast('4S重启成功')
                  beaconEmpty = 0;
                  config.isStartBeacon = true;
                },
                fail: (e) => {
                  toast('4S重启失败')
                  config.isStartBeacon = true;
                  beaconEmpty = 4;
                }
              });
            },
            fail: e => {
              if (e.errCode === 11004) {
                // 没有启动过 或者 蓝牙重开
                startIbeacon()
              }
            }
          })
        }
      } else {
        // 连续有数据
        // hasBeacon++;
        // if (hasBeacon >= 13) {
          // hasBeacon = 0;
          // clearInterval(config.beaconTimer);
          // restartBeacon();
          // 重启beacon
        // }
        beaconEmpty = 0;
        config.ibeacon = true;
        array.push({
          type: 'ibeacon',
          timestamp: getTimestamp(Date.now()),
          res: beaconList
        });
      }
    }
    clearData();
    let has_ibeacon = false;
    if (array.length !== 0) {
      has_ibeacon = array.some(ele => {
        return ele.type == 'ibeacon' && ele.res.length > 0;
      });
      const len = array.filter(ele => ele.type == 'ibeacon' && ele.res && ele.res.length == 0).length;
      // if (len == 0) {
      //   // 连续两次没有ibeacon就报错
      // } else {
      //   beaconEmpty = 0;
      // }
      sendWebSocketMessage(array);
    }
    if (!config.isStartBeacon) {
      config.hearttime++;
    } else {
      config.hearttime = 0;
    }
    let sysInfo = wx.getSystemInfoSync();
    if (sysInfo) {
      config.locationEnabled = sysInfo.locationEnabled || false;
    }
    let aliveMsg = { msgtype: 'aliveMsg', netstatus: config.isWebSocketOpen, locationEnabled: config.locationEnabled, beacon: sysInfo.bluetoothEnabled, bluestatus: config.isStartBlue, forward: true };
    sendWebSocketMessage(aliveMsg);
  }, timeout);
}

function stopUploadTimer() {
  if (config.uploadTimer)
    clearInterval(config.uploadTimer);
  //console.log('stopUploadTimer', config.uploadTimer);
  config.uploadTimer = null;
}

function getBeaconList() {
  let beaconList = [];
  console.log(121212, config.beaconMap, config.preBeaconMap);
  let beaconMap = config.beaconMap;
  if (JSON.stringify(config.beaconMap) == '{}') {
    config.isOldBeaconlist = true;
    beaconMap = config.preBeaconMap;
  } else {
    config.isOldBeaconlist = false;
  }
  if (JSON.stringify(beaconMap) == '{}') {
    return beaconList;
  };
  console.log(9999, beaconMap);

  try {
    config.preBeaconMap = JSON.parse(JSON.stringify(beaconMap));
  } catch(e) {
    console.log(e, config.beaconMap);
  }
  for (let key in config.beaconMap) {
    let beacon = config.beaconMap[key];
    if (beacon.rssi.length > 1) {
      let d = beacon.rssi;
      let l = 0;
      for (let i of d) {
        l += Math.abs(i);
      }
      beacon.rssi = 0 - l / d.length;
    } else {
      beacon.rssi = beacon.rssi[0];
    }
    if (config.charge) {
      beaconList.push([beacon.uuid, beacon.major, beacon.minor, beacon.rssi, beacon.accuracy, beacon.battery])
    } else {
      beaconList.push([beacon.uuid, beacon.major, beacon.minor, beacon.rssi, beacon.accuracy])
    }
    
  }
  // console.log('android组装数据++++++', beaconList.length)
  return beaconList;
}

function clearData() {
  config.buffer = [];
}

function startIbeacon() {
  if (config.uuids.length === 0) {
    config.uuids = UUID_FOREVER;
  }
  ////console.log('beacon uuids: ' + JSON.stringify(config.uuids));
  wx.startBeaconDiscovery({
    uuids: config.uuids,
    success: () => {
      config.isStartBeacon = true;
      ////console.log('wx.startBeaconDiscovery success');
      //toast('Discovery success');
    },
    fail: (e) => {
      //console.log('wx.startBeaconDiscovery fail', e);
      if (e.errCode === 11003) {
        config.isStartBeacon = true;
      } else config.isStartBeacon = false;

      //toast('fail'+ e.errCode);
    }
  });
  if (config.platform !== 'ios') {
    // restartBeacon();
  }
  ////console.log('startBeaconTimer', config.beaconTimer);
}

function restartBeacon() {
  config.beaconTimer = setInterval(() => {
    if (config.isStartBeacon) {
      wx.stopBeaconDiscovery({
        success: (res) => {
          config.isStartBeacon = false;
          wx.startBeaconDiscovery({
            uuids: config.uuids,
            success: () => {
              config.isStartBeacon = true;
              // //console.log('wx.startBeaconDiscovery success');
              //toast('Beacon success --');
            },
            fail: (e) => {
              // //console.log('wx.startBeaconDiscovery fail', e);
              //toast('Beacon  fail');
            }
          });
        }
      });
    } else {
      wx.startBeaconDiscovery({
        uuids: config.uuids,
        success: () => {
          config.isStartBeacon = true;
          //console.log('wx.startBeaconDiscovery success');
        },
        fail: e => {
          console.log("wx.startBeaconDiscovery fail", e);
        }
      });
    }
  }, 13000);
}

function stopIbeacon() {
  if (config.platform !== 'ios') {
    if (config.beaconTimer)
      clearInterval(config.beaconTimer);
    //console.log('stopBeaconTimer', config.beaconTimer);
    config.beaconTimer = null;
  }

  wx.stopBeaconDiscovery({
    success: (res) => {
      //console.log(res);
      config.isStartBeacon = false;
    }
  });
}

function startWiFi() {
  if (config.platform === 'ios') {
    //console.log('platform is ios, ignore startWiFi');
    return;
  }
  config.wifiTimer = setInterval(() => {
    wx.startWifi({
      success(res) {
        //console.log('wx.startWifi success');
        wx.getWifiList({
          success(res) {
            //console.log('wx.getWifiList');
          }
        });
      },
      fail(res) {
        //console.log('wx.startWifi fail');
      }
    });
  }, 500);
  //console.log('start wifiTimer', config.wifiTimer);
}

function stopWiFi() {
  if (config.platform === 'ios') {
    //console.log('platform is ios, ignore stopWiFi');
    return;
  }
  clearInterval(config.wifiTimer);
  //console.log('stop wifiTimer', config.wifiTimer);
  config.wifiTimer = null;

  wx.stopWifi({
    success(res) {
      //console.log(res)
    }
  });
}

function startGps(callback) {
  wx.startLocationUpdate({
    success: (info) => {
      console.log("------------start gps-----------");
    },
    fail(e) {
      console.log(44333, e)
    }
  });
  config.gpsTimer = setInterval(() => {
    const now = Date.now();
    config.buffer.push({
      type: "gps",
      frame: 'gcj02',
      timestamp: getTimestamp(now),
      res: config.curLocation,
      // floor: current_floor
    });
    // console.log("gcj02------", config.curLocation, now);
    callback && callback(config.curLocation);
    // wx.getLocation({
    //   type: "gcj02",
    //   success(res) {
    //     console.log("gcj02------", res, now);
    //     config.buffer.push({
    //       type: "gcj02",
    //       timestamp: getTimestamp(now),
    //       res: config.curLocation,
    //     });
    //     callback(res);
    //   },
    // });
  }, 500);
}

function offUpdateGps() {
  wx.offLocationChange();
}

function onUpdateGps() {
  // console.log("-------------info-------------");
  wx.onLocationChange((res) => {
    config.curLocation = res;
    // console.log("updatechange--------------------", res, Date.now());
  });
}

function stopGps() {
  if (config.gpsTimer) {
    clearInterval(config.gpsTimer);
    config.gpsTimer = null;
  }
  wx.offLocationChange();
  // wx.stopLocationUpdate();
}

function syncRobotTime() {
  let time_sync_url = getTimeSyncUrl();
  //console.log('time_sync_url', time_sync_url);
  wx.request({
    url: time_sync_url, //连接背包后，与背包做时间同步
    header: {
      'content-type': 'application/json' // 默认值
    },
    success: (res) => {
      //console.log(res);
      config.robotTime = Number(res.data) * 1000;
      config.startTime = Date.now();
      //console.log('robot time: ' + config.robotTime + '\tstart time: ' + config.startTime);
      toast("同步时间成功")
    },
    fail: (res) => {
      toast('同步时间失败');
      config.robotTime = 0;
      config.startTime = 0;
      //console.log('syncRobotTime fail, use robotTime:' + config.robotTime + ', start_time:' + config.startTime);
    }
  })
}

function getTimeSyncUrl() {
  return debug ? TIME_SYNC_URL : 'http://192.168.31.10:8069/echo';
}

let startTime = 0;
function startSocket() {
  if (Date.now() - startTime < 1000) {
    return
  }
  startTime = Date.now();
  if (config.isWebSocketOpen) {
    //console.log('websocket is already connected');
    return;
  }
  let socketUrl = debug ? WEB_SOCKET_URL : config.sensors_socket;
  let uid = config.userId;
  let fileName = encodeURI(config.fileName);
  let url = `${socketUrl}?access_token=${fileName}&group=${config.group}&floor=${''}&type=${config.type}&device=${config.device}&platform=${config.platform}`;
  console.log('startSocket: ' + url);
  wx.connectSocket({
    url: url,
    header: {
      'content-type': 'application/json'
    },
    success: (err) => {
      console.log('web socket connect success', err);
      config.isWebSocketOpen = true;
      toast('服务器链接成功');     
    },
    fail: (err) => {
      //console.log('web socket connect fail', err);
      toast('服务器链接失败');
      config.isWebSocketOpen = false;
      reconnectServer();
    }
  });
}

function stopSocket() {
  wx.closeSocket({
    code: 1000,
    reason: '用户关闭socket',
    success: (res) => {
      //console.log(res);
      config.isWebSocketOpen = false;
      //toast('服务器链接断开')
    },
    fail: (res) => {
      //console.log(res);
    }
  })
}

function sendWebSocketMessage(data) {
  console.log('sendSocketMessage:', config.isWebSocketOpen, Array.isArray(data) ? data.filter(item => item.type === "compass") : data);
  let startTime = Date.now();
  // //console.log('startTime:' + startTime);
  if (config.isWebSocketOpen) {
    wx.sendSocketMessage({
      data: JSON.stringify(data),
      success: (res) => {
        let successTime = Date.now();
        //console.log('success gap:' + (successTime - startTime) + 'ms');
      },
      fail: (res) => {
        toast('发送数据错误')
          config.isWebSocketOpen = false;
          if (config.socketTimer) {
              clearInterval(config.socketTimer);
              config.isDisconShow = true;
          }
          if (config.uploadTimer) {
              clearInterval(config.uploadTimer);
              config.uploadTimer = null;
          }
          startSocket();
        //console.log('wx.sendSocketMessage fail', res);
      }
    });
  } else {
    config.isWebSocketOpen = false;
    // if (config.socketTimer) {
    //     clearInterval(config.socketTimer);
    //     config.isDisconShow = true;
    // }
    // if (config.uploadTimer) {
    //     clearInterval(config.uploadTimer);
    //     config.uploadTimer = null;
    // }
  }
  let stopTime = Date.now();
  //console.log('stop gap:' + (stopTime - startTime) + 'ms');
}

function requestAuthorize() {
  // 调用授权接口
  wx.getSetting({
    success(res) {
      if (!res.authSetting['scope.userLocation']) {
        wx.authorize({
          scope: 'scope.userLocation',
          success() {
            //console.log("用户已经同意授权获取userLocation信息")
          }
        });
      }
    }
  });
}

function onUpdateSocket() {
  wx.onSocketOpen((res) => {
    console.log('---------------------------------onSocketOpen:', res);
    if (getApp().sensors) {
      getApp().sensors.track('Wechat_SocketOpen', {
        access_token: encodeURI(config.fileName) || '',
        timestamp: Date.now()
      })
    }
    config.isWebSocketOpen = true;
    //toast('onSocketOpen')
    if (config.socketTimer) {
      clearInterval(config.socketTimer);
      config.isDisconShow = false;
      startCollectData();
    }
    // 有可能在链接成功之前发送消息,发送失败了之后会清除定时器，要在open之后重新打开定时器发送消息
    startUploadTimer();
  });

  wx.onSocketError((res) => {
    config.isWebSocketOpen = false;
    if (getApp().sensors) {
      getApp().sensors.track('Wechat_SocketError', {
        access_token: encodeURI(config.fileName) || '',
        timestamp: Date.now()
      })
    }
    //console.log('wx.onSocketError', res);
    //toast('服务器链接错误')
    reconnectServer();
    //showModalWindow('服务器链接错误', 'errMsg:' + res.errMsg);
  });

  wx.onSocketClose((res) => {
    config.isWebSocketOpen = false;
    if (getApp().sensors) {
      getApp().sensors.track('Wechat_SocketClose', {
        access_token: encodeURI(config.fileName) || '',
        timestamp: Date.now()
      })
    }
    //console.log('wx.onSocketClose', res);
    toast('socket关闭')
    stopCollectData();
    if (config.socketTimer) {
      clearInterval(config.socketTimer);
      config.isDisconShow = true;
    }
    if (config.uploadTimer) {
      clearInterval(config.uploadTimer);
      config.uploadTimer = null;
    }

    reconnectServer();

  });

  wx.onSocketMessage((res) => {
    //console.log('wx.onSocketError', res);
    //console.log(res);
    let reciveMsg = JSON.parse(res.data);
    // code:101 链接蓝牙
    // if (reciveMsg.code == '101') {
    //   startIbeacon();
    // }
    //console.log('wx.onSocketError', reciveMsg.code);
    //toast('消息服务器' + res);
  });
}

function onClearSocketEvent() {
  wx.onSocketOpen((res) => {

  });

  wx.onSocketError((res) => {

  });

  wx.onSocketClose((res) => {

  });

  wx.onSocketMessage((res) => {
    //console.log('wx.onSocketClose', res);
  });
}

// 获取电量
const translateToMajorAndBattery = (number) => {
  const binary = parseInt(number).toString(2)
  const padLeftToSexTeen = `${Array(16 - binary.length + 1).join(0)}${binary}`
  // 高4位 乘以 10 为电量值
  const battery = parseInt(padLeftToSexTeen.slice(0, 4), 2) * 10
  const major = parseInt(padLeftToSexTeen.slice(4, 16), 2)
  return [ battery, major ]
}

function onUpdateIbeacon() {
  console.log('+++++start beacon update')
  wx.onBeaconUpdate((res) => {
    // //console.log('wx.onBeaconUpdate');
    console.log('ibeacon原始数据', res.beacons.length)
    let ibeaconList = res.beacons
      .map(x => {
        // 20312 中关村一号 电量/不带电量混用特殊处理20312
        let battery = '', major = '';
        if (x.major == 20312) {
          // L1 无电量版本
          battery = 100;
          major = 20312;
        } else {
          [ battery, major ] = translateToMajorAndBattery(x.major);
        }
        if (config.charge) {
          // 带电量
          return [x.uuid, major, x.minor, x.rssi, x.accuracy, battery];
        }
        // 不带电量
        return [x.uuid, x.major, x.minor, x.rssi, x.accuracy];
      })
      .filter(x => x[3] !== 0)
      .sort((r, e) => e[3] - r[3]);

    if (config.platform === 'ios') {
      config.ibeacon = true;
      config.buffer.push({
        type: 'ibeacon',
        timestamp: getTimestamp(Date.now()),
        res: ibeaconList
      });
    } else {
      for (let beacon of ibeaconList) {
        let key = beacon[1] + "" + beacon[2];
        if (config.beaconMap[key]) {
          config.beaconMap[key].rssi.push(beacon[3]);
        } else {
          config.beaconMap[key] = {
            uuid: beacon[0],
            major: beacon[1],
            minor: beacon[2],
            rssi: [beacon[3],],
            accuracy: beacon[4]
          }
          if (config.charge) {
            config.beaconMap[key].battery = beacon[5] // 电量
          }
        }
      }
    }
  });

  wx.onBeaconServiceChange((resp) => {
    //console.log('wx.onBeaconServiceChange');
    if (resp.available === false) {
      config.isStartBeacon = false;
    }
  });
}

function onUpdateWiFi() {
  wx.onGetWifiList(function (res) {
    //console.log('wx.onGetWifiList');
    let wifiList = res.wifiList.map((wifi) => [
      wifi.BSSID,
      wifi.SSID,
      wifi.signalStrength,
      Math.floor(.455 * (wifi.signalStrength - 110) - 54.55),
      wifi.secure
    ]);
    config.buffer.push({
      type: 'wifi',
      timestamp: getTimestamp(Date.now()),
      res: wifiList
    });
  });
}

function parseInputData(query) {
  if (!query) {
    return;
  }
  //console.log('parseInputData query:' + query);

  const {
    session_socket,
    sensors_socket,
    uuid,
    group,
    floor,
    type
  } = query;

  //console.log('session_socket:' + session_socket);
  //console.log('sensors_socket:' + sensors_socket);
  //console.log('uuid:' + JSON.stringify(uuid));
  config.uuids = uuid;
  config.sensors_socket = sensors_socket;
  config.group = group;
  config.floor = floor;
  config.type = type;
}

function onGetDeviceInfo(callback) {
  wx.getSystemInfo({
    success: (res) => {
      //console.log(JSON.stringify(res));
      config.platform = res.platform;
      config.device = encodeURI(device.getCellphoneMarketName(res.model));

      if (callback) {
        callback(VERSION, config.uuids, config.fileName);
      }
    }
  });
}


function onInputChange(e, charge = true) {
  // //console.log('onInputChange: ' + e.detail.value);
  config.charge = charge;
  config.fileName = e;
  var clearIntervalTrackTimer = setInterval(() => {
    const { gyroscope, accelerometer, ibeacon, compass } = config;
      if (getApp().sensors && !(gyroscope && accelerometer && ibeacon && compass)) {
        getApp().sensors.track('Wechat_SensorDataInfo', {
          ibeacon,
          accelerometer,
          gyroscope,
          compass,
          access_token: encodeURI(config.fileName) || '',
        })
      } else {
        clearInterval(clearIntervalTrackTimer);
      }
  }, 5000)
}

function generateID() {
  config.userId = 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
    let r = Math.random() * 16 | 0,
      v = c === 'x' ? r : (r & 0x3 | 0x8);
    return v.toString(16);
  });
  //console.log('userId:' + config.userId);
}

function clearId() {
  config.userId = null;
  //console.log('clearId: ' + config.userId);
}

function setFloor(val) {
  current_floor = val;
  console.log(31231, current_floor);
}

function startAll() {
  //syncRobotTime();
  startSocket();
  onUpdateGps();
  startCollectData();
  startBluetooth();
}

function startBluetooth() {
  wx.onBluetoothAdapterStateChange(resp => {
    config.isStartBlue = resp.available;
  })
  wx.openBluetoothAdapter({
    mode: 'central',
    success: res => {
      config.isStartBlue = true;
    },
    fail: err => {
      if (err.errCode == 10001) {
        config.isStartBlue = false;
      }
    }
  })
}

function stopBluetooth() {
  wx.offBluetoothAdapterStateChange();
}


function stopAll() {
  stopBluetooth();
  stopCollectData();
  config.ishand = true;
  stopSocket();
  onClearSocketEvent();

  if (config.socketTimer) {
    clearInterval(config.socketTimer);
    config.isDisconShow = true;
  }

  //console.log('-------------------stopAll--------------------------------' + config.uploadTimer);
  if (config.uploadTimer) {
    clearInterval(config.uploadTimer);
    config.uploadTimer = null;
  }


}

function printList(alist) {
  for (let a of alist) {
    //console.log(a);
  }
}

function registerUpdateFileNameFunction(page) {
  config.updateFileName = (fileName) => {
    page.setData({
      fileName: fileName,
    });
  }
}

function onUpdateAccelerometer(res) {
  // //console.log('wx.onAccelerometerChange()');
  if (!config.isWebSocketOpen) {
    ////console.log('old accelerometer data needs to discard');
  }
  config.accelerometer = true;
  config.buffer.push({
    type: 'accelerometer',
    timestamp: getTimestamp(Date.now()),
    res: [res.x, res.y, res.z].map(x => -9.8 * x),
  });
}

function onUpdateGyroscope(res) {
  // //console.log('wx.onGyroscopeChange()');
  if (!config.isWebSocketOpen) {
    // //console.log('old gyroscope data needs to discard');
  }
  config.gyroscope = true;
  config.buffer.push({
    type: 'gyroscope',
    timestamp: getTimestamp(Date.now()),
    res: [res.x, res.y, res.z]
  });
  //console.log('wx.onGyroscopeChange()', config.buffer);
  //console.log(res);
}

function onUpdateCompass(res) {

  if (!config.isWebSocketOpen) {
    ////console.log('old compass data needs to discard');
  }
  config.compass = true;
  config.buffer.push({
    type: 'compass',
    timestamp: getTimestamp(Date.now()),
    res: res.direction
  });
  //console.log('wx.onCompassChange()', config.buffer);
  //console.log(res);
}

function onUpdateDeviceMotion(callback) {
  wx.onDeviceMotionChange((res) => {
    // //console.log('wx.onDeviceMotionChange');
    if (!config.isWebSocketOpen) {
      ////console.log('old device motion data needs to discard');
    }

    if (config.platform !== 'ios') {
      res.array = [-res.alpha + 360, -res.beta, -res.gamma];
    } else {
      res.array = [res.alpha, res.beta, res.gamma]
    }

    if (callback) {
      callback(res)
    }

    config.buffer.push({
      type: 'deviceMotion',
      timestamp: getTimestamp(Date.now()),
      res: res.array
    });
  });
}

function onLoad(page, query) {
  parseInputData(query);
  onGetDeviceInfo();
  generateID();
  registerUpdateFileNameFunction(page);
}

function onUnload() {
  offUpdateGps();
  clearId();
}

function onShow(callback) {
  stopCollectData();

  // requestAuthorize();
  onUpdateIbeacon();
  console.log('+++++start onshow')
  // onUpdateWiFi();
  onUpdateDeviceMotion(callback);

  onUpdateSocket();
}

function registerAccelerometer(getCurrentPage) {
  //console.log('wx.onAccelerometerChange');
  wx.onAccelerometerChange((res) => {
    let currentPage = getCurrentPage();
    if (currentPage && currentPage.onUpdateAccelerometer) {
      currentPage.onUpdateAccelerometer(res);
    }
  });
}

function registerGyroscope(getCurrentPage) {
  console.log('wx.onGyroscopeChange');
  // wx.startGyroscope({
    // success() {
      // wx.onGyroscopeChange((res) => {
        // console.log(34)
        // let currentPage = getCurrentPage();
        // if (currentPage && currentPage.onUpdateGyroscope) {
          // onUpdateGyroscope(res);
        // }
      // });
    // }
  // })
  // wx.onGyroscopeChange((res) => {
  //   let currentPage = getCurrentPage();
  //   if (currentPage && currentPage.onUpdateGyroscope) {
  //     onUpdateGyroscope(res);
  //   }
  // });
}

function registerCompass(getCurrentPage) {
  //console.log('wx.onCompassChange');
  wx.onCompassChange((res) => {
    let currentPage = getCurrentPage();
    //console.log(12321, currentPage.onUpdateGyroscope);
    if (currentPage && currentPage.onUpdateCompass) {
      currentPage.onUpdateCompass(res);
    }
  });
}


function clickPassometer() {
  config.buffer.push({
    type: 'passometer',
    timestamp: getTimestamp(Date.now()),
  });
}


function onHideAndShow() {

}

module.exports = {
  //输入文件名，采集数据
  onInputChange,
  startAll,
  stopAll,


  onLoad,
  onUnload,
  onShow,

  registerAccelerometer,
  onUpdateAccelerometer,

  registerGyroscope,
  onUpdateGyroscope,

  registerCompass,
  onUpdateCompass,

  //计步器
  clickPassometer,
};

