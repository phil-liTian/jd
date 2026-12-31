const bt_config = {
  mall: [10925]
}
function init(url) {
  let room = `${Math.random()}`
  let U = url
  if (url.includes('#')) {
    U = `${url}&room=${room}`
  } else {
    U = `${url}#p=p1&mode=shop&room=${room}`
  }
  this.setData({
    url: U
  })
  if (bt_config.mall.includes(getApp().globalData.mallId)) {
    wx.connectSocket({
      url: `wss://api.elinking.info/ws/chat?room=${room}`
    })
    wx.onSocketError(function (res) {
      console.log('WebSocket连接打开失败，请检查！')
    })
    wx.onSocketOpen(function (res) {
      console.log('WebSocket连接已打开！')
      openBluetoothAdapter()
    })
    wx.onSocketMessage(function (res) {
      console.log('收到服务器内容：' + res.data)
    })
    wx.onSocketClose(function (res) {
      console.log('WebSocket 已关闭！')
    })
  }
}

function closeBeacon() {
  if (bt_config.mall.includes(getApp().globalData.mallId)) {
    let decodeUrl = decodeURIComponent(this.options.url || '')
    if (decodeUrl.includes('a/map')) {
      try {
        wx.closeSocket()
        wx.offBeaconUpdate()
        wx.stopBeaconDiscovery()
      } catch (err) { }
    }
  }
}


//蓝牙设备初始化
function openBluetoothAdapter() {
  wx.openBluetoothAdapter({
    success: (res) => {
      // 开始搜寻附近的蓝牙设备
      startBluetoothDevicesDiscovery()
    },
    fail: (res) => {
      if (res.errCode === 10001) {
        wx.showModal({
          title: '请开启系统蓝牙以及微信蓝牙功能',
          showCancel: false
        })
        // 监听蓝牙适配器状态变化
        wx.onBluetoothAdapterStateChange((res1) => {
          // 如果蓝牙适配器可用
          if (res1.available) {
            // 开始搜寻附近的蓝牙设备
            startBluetoothDevicesDiscovery()
            wx.offBluetoothAdapterStateChange()
          }
        })
      }
    }
  })
}

function startBluetoothDevicesDiscovery() {
  wx.startBluetoothDevicesDiscovery({
    allowDuplicatesKey: true,
    success: (res) => {
      // 监听寻找到新设备的事件
      wx.startBeaconDiscovery({
        uuids: ['FDA50693-A4E2-4FB1-AFCF-C6EB07647825'],
        success: (res) => {
          wx.onBeaconUpdate((res) => { //监听 iBeacon 设备的更新事件  
            //封装请求数据 
            let arr = res.beacons.map(i => {
              return {
                "major": i.major,
                "minor": i.minor,
                "rssi": i.rssi
              }
            })
            let obj = {
              beacons: arr
            }
            wx.sendSocketMessage({ data: JSON.stringify(obj) })
          });
        },
        fail: (res) => { },
        complete: (res) => { }
      })
    },
  })
}

module.exports = {
  init,
  closeBeacon
}