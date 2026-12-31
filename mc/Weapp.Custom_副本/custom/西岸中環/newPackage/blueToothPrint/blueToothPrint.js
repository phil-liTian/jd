const gbk = require('./util/gbk.js')
// cpcl根据协商的mtu来分包大小
Page({
  /**
   * 页面的初始数据
   */
  data: {
     mtu: 128 ,  // 新增，默认 20 字节
    // 页面模式：connect-连接打印机模式，print-打印模式
    mode: 'connect', // 默认显示连接模式
    pageType: '', // printSetting H5点击打印机设置入口进入
    printType: 1, //1件标签 2 到件标签

    // 页面显示状态：connectTip-显示连接提示页面，deviceList-显示设备列表页面，print-显示打印页面
    displayState: 'connectTip',

    // 已连接的打印机信息
    connetPrinter: {
      name: '',
      deviceId: ''
    },

    // 搜索到的蓝牙设备列表
    devices: [],

    // 打印状态：打印中、打印完成、打印失败
    printStatus: '',

    // 本地缓存的打印机信息
    storageRes: null,

    // 连接超时相关
    connectTimer: null, // 连接超时定时器ID
    autoConnectTimeout: 7000, // 自动连接超时时间(ms)，超过此时间强制断开并显示设备列表

    // 蓝牙相关状态
    bluetooth: {
      init: false,
      available: false,
      discovering: false,
      deviceId: '',
      serviceId: '',
      characteristicId: '',
      connected: false
    },

    // 环境配置
    env: 'test', // test-测试环境，prod-生产环境
    imageDomain: {
      test: 'https://wbcsls-test.hklcn.com/wbcsls', // 测试环境域名
      prod: 'https://crmapi.hklring.com/wbcsls'  // 生产环境域名
    },

    // 图片URL配置
    images: {
      printLink: '',
      printIcon: '',
      arrowRight: '',
      printStatus: ''
    },
    w: 560,
    h: 750,
    canvas: null,
    ctx: null,
    cnText: "张三 送货上门 请勿放驿站",
    // 数字/运单号
    waybillNo: "SF1234567890123",

    // 防止重复打印的标志位
    isConnectingDevice: false
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad(options) {
    console.log('进入onload--4/20修改', options)
    // 获取页面参数
    if (options.pageType) {
      this.setData({
        pageType: options.pageType
      })
    }
    // 当是从H5的打印入口进入，接收传的打印数据
    if (options.printData) {
      this.setData({
        // printData: options.printData
        printData: JSON.parse(decodeURIComponent(options.printData)),
        printType: options.printType * 1 //1 寄件标签 2 到件标签
      })
    }
    if (options.env){
      this.setData({
        env: options.env
      })
    }
    console.log('this.data.printData', this.data.printData)
    console.log('接收到的打印数据', this.data.printData)
    // 生成图片URL
    this.generateImageUrls()
    this.getPrinterStorage(options)
    this.initCanvas()
  },
  async initCanvas() {
    return new Promise(resolve => {
      const query = wx.createSelectorQuery()
      query.select('#labelCanvas').fields({ node: true, size: true }).exec(res => {
        const canvas = res[0].node
        const ctx = canvas.getContext('2d')
        this.canvas = canvas
        this.ctx = ctx
        console.log('初始化canvas', this.canvas)
        resolve()
      })
    })
  },
  /**
   * 生成图片URL
   */
  generateImageUrls() {
    const env = this.data.env
    const domain = this.data.imageDomain[env] || this.data.imageDomain.test
    const images = {
      printLink: `${domain}/weapp/print-link.jpg`,
      printIcon: `${domain}/weapp/print-icon2.png`,
      arrowRight: `${domain}/weapp/arrow-right.svg`,
      printStatus: `${domain}/weapp/print.jpg`
    }
    
    this.setData({
      images: images
    })
    
    console.log('生成的图片URL:', images)
  },
  
  /**
   * 获取本地缓存的打印机信息
   */
  getPrinterStorage(options) {
    wx.getStorage({
      key: 'bluetoothSF',
      success: storageRes => {
        console.log('getStorage success', storageRes)
        if (storageRes.data && storageRes.data.deviceId) {
          console.log('之前已连接过蓝牙打印机，deviceId为：', storageRes.data.deviceId)
          this.setData({
            storageRes: {deviceId: storageRes.data.deviceId, name: storageRes.data.name }
          })
        }
        
        // 根据进入场景处理业务逻辑
        this.handlePageLogic(options)
      },
      fail: () => {
        // 没有缓存数据，继续处理页面逻辑
        this.handlePageLogic(options)
      }
    })
  },
  
  /**
   * 处理页面业务逻辑
   */
  handlePageLogic(options) {
    // 场景1：连接打印机模式（不打印）
    if (!options.printData) {
      this.setData({
        mode: 'connect',
        displayState: 'connectTip'
      })
      this.changeNavigationBarTitle('连接打印机')
      this.initBluetooth()
      
      // 如果之前已连接过蓝牙打印机，且蓝牙可用，则自动进入设备列表页面并连接
      if (this.data.storageRes && this.data.storageRes.deviceId) {
        // 等待蓝牙初始化完成后再判断
        setTimeout(() => {
          if (this.data.bluetooth.available) {
            console.log('蓝牙可用，自动进入设备列表并连接之前的打印机')
            this.setData({
              displayState: 'deviceList'
            })
            // 开始搜索设备
            this.startBluetoothDevicesDiscovery()
            // 自动连接之前连接过的打印机
            this.createBLEConnection(this.data.storageRes.deviceId, this.data.storageRes.name, true, this.data.autoConnectTimeout)
          }
        }, 500)
      }
    } 
    // 场景2：打印入口进入
    else {
      // 检查当前是否已经连接成功
      if (this.data.bluetooth.connected && this.data.bluetooth.deviceId) {
        // 已经连接成功，直接进入打印状态
        console.log('蓝牙已连接，直接进入打印状态')
        this.setData({
          mode: 'print',
          displayState: 'print',
          connetPrinter: {
            name: this.data.storageRes?.name || '已连接打印机',
            deviceId: this.data.bluetooth.deviceId
          }
        })
        this.changeNavigationBarTitle('打印')
        this.startPrint()
      } else {
        // 先展示空白页面，尝试自动连接
        this.setData({
          mode: 'print',
          displayState: 'loading' // 显示连接中状态
        })
        this.changeNavigationBarTitle('打印')
        // 如果有本地缓存，尝试自动连接
        if (this.data.storageRes && this.data.storageRes.deviceId) {
          wx.showLoading({ title: '正在连接打印机...' })
          this.initBluetoothForPrint()
        } else {
          // 没有缓存，显示连接提示页面
          this.setData({
            mode: 'connect',
            displayState: 'connectTip'
          })
          this.changeNavigationBarTitle('连接打印机')
          this.initBluetooth()
        }
      }
    }
  },

  /**
   * 初始化蓝牙适配器（用于连接模式）
   */
  initBluetooth() {
    // 初始化蓝牙
    if (this.data.bluetooth.init) {
      this.getBluetoothAdapterState()
    } else {
      // 初始化蓝牙模块
      wx.openBluetoothAdapter({
        success: res => {
          console.log('openBluetoothAdapter success', res)
          this.setData({
            'bluetooth.init': true
          })
          this.getBluetoothAdapterState()
        },
        fail: res => {
          console.warn('openBluetoothAdapter fail', res)
          // {errMsg: "openBluetoothAdapter:fail already opened"} 当成success往下走即可
          this.setData({
            'bluetooth.init': true
          })
          this.getBluetoothAdapterState()
        }
      })
    }
  },
  
  /**
   * 初始化蓝牙适配器（用于打印模式自动连接）
   */
  initBluetoothForPrint() {
    // 初始化蓝牙模块
    wx.openBluetoothAdapter({
      success: res => {
        console.log('openBluetoothAdapter success', res)
        this.setData({
          'bluetooth.init': true
        })
        this.getBluetoothAdapterStateForPrint()
      },
      fail: res => {
        console.warn('openBluetoothAdapter fail', res)
        // 初始化失败，显示连接提示页面
        this.setData({
          mode: 'connect',
          displayState: 'connectTip'
        })
        this.changeNavigationBarTitle('连接打印机')
        wx.hideLoading()
        this.getBluetoothAdapterState()
      }
    })
  },

  /**
   * 获取蓝牙状态（用于连接模式）
   */
  getBluetoothAdapterState(toList=false) {
    // 获取本机蓝牙适配器状态
    wx.getBluetoothAdapterState({
      success: (res) => {
        console.log('getBluetoothAdapterState success', res)
        // 兼容处理
        res = res.adapterState || res

        // 保存状态
        this.setData({
          'bluetooth.available': res.available,
          'bluetooth.discovering': res.discovering //是否正在搜寻蓝牙
        })
        
        if (res.available) {
          // 蓝牙可用，但不需要自动连接，等待用户点击"确定"按钮
          console.log('蓝牙可用，等待用户操作')
          if (toList){
             this.setData({
              displayState: 'deviceList'
            })
            // 开始搜索设备
            this.startBluetoothDevicesDiscovery()
          }
          // 移除蓝牙状态监听（如果存在）
          // this.removeBluetoothStateListener()
        } else {
          // 蓝牙不可用
          wx.showToast({
            title: "蓝牙不可用，请检查手机和微信应用蓝牙权限",
            icon: 'none'
          })
          // 监听蓝牙适配器状态变化
          this.listenBluetoothStateChange()
        }
      },
      fail: (res) => {
        console.error('getBluetoothAdapterState fail', res)
        if (res.errMsg && res.errMsg.includes('need open first')) {
          wx.showToast({
            title: "蓝牙不可用，请检查微信蓝牙权限是否开启",
            icon: 'none'
          })
        } else {
          wx.showToast({
            title: res.errMsg || "蓝牙不可用，请检查手机和微信蓝牙权限",
            icon: 'none'
          })
        }
        // 监听蓝牙适配器状态变化
        this.listenBluetoothStateChange()
      }
    })
  },
  
  /**
   * 监听蓝牙适配器状态变化
   */
  listenBluetoothStateChange() {
    // 移除之前的监听器（如果存在）
    // this.removeBluetoothStateListener()
    
    // 监听蓝牙适配器状态变化
    this.bluetoothStateListener = (res) => {
      console.log('蓝牙适配器状态变化:', res)
      if (res.available) {
        // 蓝牙已开启，更新状态
        this.setData({
          'bluetooth.available': true
        })
        // 移除监听器
        // this.removeBluetoothStateListener()
        // 显示提示
        wx.showToast({
          title: '蓝牙已开启',
          icon: 'success'
        })
      }
    }
    setTimeout( () => {
      wx.onBluetoothAdapterStateChange(this.bluetoothStateListener)
    } , 500)
  },
  
  /**
   * 移除蓝牙状态监听器
   */
  removeBluetoothStateListener() {
    if (this.bluetoothStateListener) {
      console.log('removeBluetoothStateListener---')
      wx.offBluetoothAdapterStateChange(this.bluetoothStateListener)
      this.bluetoothStateListener = null
    }
  },
  
  /**
   * 获取蓝牙状态（用于打印模式自动连接）
   */
  getBluetoothAdapterStateForPrint() {
    // 获取本机蓝牙适配器状态
    wx.getBluetoothAdapterState({
      success: (res) => {
        console.log('getBluetoothAdapterStateForPrint success', res)
        // 兼容处理
        res = res.adapterState || res

        // 保存状态
        this.setData({
          'bluetooth.available': res.available,
          'bluetooth.discovering': res.discovering
        })
        
        if (res.available) {
          // 蓝牙可用，尝试自动连接缓存中的打印机
          if (this.data.storageRes && this.data.storageRes.deviceId) {
            const storageRes = this.data.storageRes
            console.log('尝试自动连接打印机，deviceId为：', storageRes.deviceId)
            this.createBLEConnection(storageRes.deviceId, storageRes.name || '', true, this.data.autoConnectTimeout)
          } else {
            // 没有缓存，显示连接提示页面
            this.setData({
              mode: 'connect',
              displayState: 'connectTip'
            })
            this.changeNavigationBarTitle('连接打印机')
            wx.hideLoading()
          }
        } else {
          // 蓝牙不可用，显示连接提示页面
          this.setData({
            mode: 'connect',
            displayState: 'connectTip'
          })
          this.changeNavigationBarTitle('连接打印机')
          wx.hideLoading()
        }
      },
      fail: (res) => {
        console.error('getBluetoothAdapterStateForPrint fail', res)
        // 获取状态失败，显示连接提示页面
        this.setData({
          mode: 'connect',
          displayState: 'connectTip'
        })
        this.changeNavigationBarTitle('连接打印机')
        wx.hideLoading()
      }
    })
  },

  /**
   * 开始搜寻附近的蓝牙外围设备
   */
  startBluetoothDevicesDiscovery() {
    if (!this.data.bluetooth.available) {
      wx.showToast({
        title: "蓝牙不可用，请检查手机和微信应用蓝牙权限",
        icon: 'none'
      })
      return
    }
    // 开始搜寻
    wx.startBluetoothDevicesDiscovery({
      allowDuplicatesKey: true,
      success: (res) => {
        console.log('startBluetoothDevicesDiscovery success', res)
        // 处理发现设备
        this.onBluetoothDeviceFound()
      },
      fail(res) {
        console.error('startBluetoothDevicesDiscovery fail', res)
        // 对常见错误做一些判断
        if (res.errMsg && res.errMsg.includes('location')) {
          // 定位权限问题（Android 搜索蓝牙需要定位权限）
          wx.showModal({
            title: '蓝牙搜索不可用',
            content: '请检查以下设置：\n1. 已开启手机蓝牙功能\n2. 已开启手机定位功能（GPS）\n3. 系统已授权微信蓝牙和定位权限\n',
            showCancel: false,
            confirmText: '我知道了'
          })
        } else {
          setTimeout(() => {
            wx.showToast({
              title: "蓝牙搜索不可用",
              icon: 'none'
            })
          }, 500)
        }
      }
    })
  },

  /**
   * 处理发现设备
   */
  onBluetoothDeviceFound() {
    // 监听寻找到新设备的事件
    wx.onBluetoothDeviceFound(res => {
      res.devices.forEach(device => {
        if (!device.name && !device.localName) {
          return
        }
        console.log('onBluetoothDeviceFound device', device)
        const foundDevices = this.data.devices
        const idx = this.inArray(foundDevices, 'deviceId', device.deviceId)
        const data = {}
        if (idx === -1) {
          data[`devices[${foundDevices.length}]`] = device
        } else {
          data[`devices[${idx}]`] = device
        }
        this.setData(data)
      })
    })
  },

  /**
   * 数组查找辅助函数
   */
  inArray(arr, key, val) {
    for (let i = 0; i < arr.length; i++) {
      if (arr[i][key] === val) {
        return i
      }
    }
    return -1
  },

  /**
   * 确定按钮点击事件（连接提示页面）
   */
  confirm() {
    if (!this.data.bluetooth.available) {
      this.getBluetoothAdapterState(true)
      return
    }
    console.log(' 蓝牙可用，显示设备列表页面---')
    // 蓝牙可用，显示设备列表页面
    this.setData({
      displayState: 'deviceList'
    })
    
    // 开始搜索设备
    this.startBluetoothDevicesDiscovery()
  },

  /**
   * 连接打印机
   */
  connectPrinter(e) {
    const { deviceId, name } = e.currentTarget.dataset
    
    // 更新设备连接状态为"连接中"
    const devices = this.data.devices.map(device => {
      if (device.deviceId === deviceId) {
        return {
          ...device,
          connecting: true,
          connected: false
        }
      }
      return device
    })
    
    this.setData({
      devices: devices
    })
    
    this.createBLEConnection(deviceId, name)
  },

  /**
   * 创建蓝牙连接
   * @param {string} deviceId - 设备ID
   * @param {string} name - 设备名称
   * @param {boolean} showLoading - 是否显示loading
   * @param {number} timeoutMs - 自动连接超时时间(ms)，超时后强制断开并显示设备列表；0表示不设超时(用户手动连接)
   */
  createBLEConnection(deviceId, name, showLoading = false, timeoutMs = 0) {
  if (this.data.printData) {
    wx.stopBluetoothDevicesDiscovery();
  }
  console.log('createBLEConnection deviceId', deviceId, 'timeoutMs', timeoutMs);

  // 清除可能残留的超时定时器
  if (this.data.connectTimer) {
    clearTimeout(this.data.connectTimer);
    this.setData({ connectTimer: null });
  }

  if (showLoading) {
    wx.showLoading({ title: '正在连接中' });
  }
  const that = this;

  // 超时处理：自动连接场景下，超过指定时间未返回则强制断开并切换到设备列表
  if (timeoutMs > 0) {
    const timer = setTimeout(() => {
      console.log('[连接超时] 超过', timeoutMs, 'ms未收到连接响应，强制断开');
      that._timeoutTriggered = true; // 标记超时已触发，避免 fail 回调重复提示
      // 强制断开底层连接请求
      wx.closeBLEConnection({
        deviceId,
        success: () => {
          console.log('[连接超时] closeBLEConnection success');
        },
        fail: () => {
          console.log('[连接超时] closeBLEConnection fail，可能连接尚未建立');
        }
      });
      wx.hideLoading();
      // 切换到连接打印机页面，让用户手动选择
      if (that.data.mode === 'print') {
        that.setData({ mode: 'connect', displayState: 'connectTip' });
        that.changeNavigationBarTitle('连接打印机');
      }
    }, timeoutMs);
    this.setData({ connectTimer: timer });
  }

  wx.createBLEConnection({
    deviceId,
    timeout: 10000,
    success: (res) => {
      console.log('createBLEConnection success', res);
      // 连接成功，清除超时定时器
      if (that.data.connectTimer) {
        clearTimeout(that.data.connectTimer);
        that.setData({ connectTimer: null });
      }
      that.setData({
        'bluetooth.deviceId': deviceId,
        connetPrinter: { name, deviceId }
      });
      // 更新设备列表中的连接状态（如果有）
      const devices = that.data.devices.map(device => {
        if (device.deviceId === deviceId) {
          return { ...device, connecting: false, connected: false };
        }
        return device;
      });
      that.setData({ devices });
      wx.setStorage({ key: "bluetoothSF", data: { name, deviceId } });

      // ---------- 协商 MTU ----------
      wx.setBLEMTU({
        deviceId: deviceId,
        mtu: 128,
        success: (mtuRes) => {
          console.log('setBLEMTU success', mtuRes);
          let actualMtu = 256;
          try {
            const platform = wx.getDeviceInfo().platform;
            const isSerialSendPlatform = platform === 'ios' ||  platform === 'android' ||  platform === 'windows' ||  platform === 'mac';
            if (isSerialSendPlatform){
              actualMtu = mtuRes.mtu || 128;
            }else {
              actualMtu = mtuRes.mtu || 256;
            }
          } catch (error) {
            actualMtu = mtuRes.mtu || 256;
          }
          that.setData({ 'bluetooth.mtu': actualMtu });
          console.log(`实际 MTU = ${actualMtu}，有效负载 = ${actualMtu - 3}`);
          setTimeout(() => {
            that.getBLEDeviceServices(deviceId);
          }, 500);
        },
        fail: (err) => {
          console.warn('setBLEMTU fail，使用默认 20 字节', err);
          that.setData({ 'bluetooth.mtu': 20 });
          setTimeout(() => {
            that.getBLEDeviceServices(deviceId);
          }, 500);
        }
      });
    },
    fail(res) {
      console.error('createBLEConnection fail', res);
      // 连接失败，清除超时定时器
      if (that.data.connectTimer) {
        clearTimeout(that.data.connectTimer);
        that.setData({ connectTimer: null });
      }
      // 如果是超时后 closeBLEConnection 触发的 fail，不重复提示
      if (!that._timeoutTriggered) {
        wx.showToast({ title: "连接蓝牙失败：" + res.errMsg, icon: 'none' });
      }
      that._timeoutTriggered = false;
      const devices = that.data.devices.map(device => {
        if (device.deviceId === deviceId) {
          return { ...device, connecting: false, connected: false };
        }
        return device;
      });
      that.setData({ devices });
      if (that.data.mode === 'print') {
        that.setData({ mode: 'connect', displayState: 'connectTip' });
        that.changeNavigationBarTitle('连接打印机');
      }
    },
    complete() {
      wx.hideLoading();
    }
  });
},

  /**
   * 获取可用服务
   */
  getBLEDeviceServices(deviceId) {
    // 获取蓝牙设备所有服务
    wx.getBLEDeviceServices({
      deviceId,
      success: (res) => {
        console.log('getBLEDeviceServices success', res)
        const that = this
        let foundCharacteristic = false  // 标志位：是否已找到可写特征值
        const targetServiceId = '49535343-FE7D-4AE5-8FA9-9FAFD205E455'  // 优先查询的服务UUID

        // 先找到目标服务和其他主服务
        let targetService = null
        let otherServices = []

        for (let service of res.services) {
          if (service.uuid.toUpperCase() === targetServiceId.toUpperCase()) {
            targetService = service
          } else if (service.isPrimary) {
            otherServices.push(service)
          }
        }

        // 组合服务列表：目标服务优先，再是其他主服务
        let servicesToQuery = []
        if (targetService) {
          servicesToQuery.push(targetService)
        }
        servicesToQuery = servicesToQuery.concat(otherServices)

        // 遍历所有服务，直到找到有 write=true 的特征值
        const queryNextService = (index) => {
          // 如果已找到可写特征值，不再继续查询
          if (foundCharacteristic) {
            return
          }

          if (index >= servicesToQuery.length) {
            console.warn('未找到可写特征值')
            return
          }

          // 保存服务UUID
          that.setData({
            'bluetooth.serviceId': servicesToQuery[index].uuid
          })
          console.log('获取特征值---', servicesToQuery[index].uuid)

          // 获取特征值
          that.getBLEDeviceCharacteristics(deviceId, servicesToQuery[index].uuid, (hasWrite) => {
            if (hasWrite) {
              foundCharacteristic = true  // 标记已找到
            } else if (!foundCharacteristic) {
              // 没找到且还未成功，继续查询下一个服务
              queryNextService(index + 1)
            }
          })
        }

        queryNextService(0)
      },
      fail(res) {
        console.error('getBLEDeviceServices fail', res)
      }
    })
  },

  /**
   * 获取特征值
   * @param {string} deviceId - 设备ID
   * @param {string} serviceId - 服务ID
   * @param {Function} callback - 回调函数，参数为 hasWrite (是否找到可写特征值)
   */
  getBLEDeviceCharacteristics(deviceId, serviceId, callback) {
    console.log('开始获取特征值', deviceId, serviceId)
    const that = this
    // 特定服务的UUID和特征值UUID
    const targetServiceId = '49535343-FE7D-4AE5-8FA9-9FAFD205E455'
    const targetCharacteristicId = '49535343-8841-43F4-A8D4-ECBE34729BB3'

    // 获取服务中所有特征值
    wx.getBLEDeviceCharacteristics({
      deviceId,
      serviceId,
      success: (res) => {
        console.log('getBLEDeviceCharacteristics success', res)
        let foundWrite = false
        let targetCharacteristic = null
        let otherCharacteristics = []

        // 如果当前服务是目标服务，先分离目标特征值
        if (serviceId.toUpperCase() === targetServiceId.toUpperCase()) {
          for (let item of res.characteristics) {
            if (item.uuid.toUpperCase() === targetCharacteristicId.toUpperCase()) {
              targetCharacteristic = item
            } else {
              otherCharacteristics.push(item)
            }
          }
        } else {
          otherCharacteristics = res.characteristics
        }

        // 优先检查目标特征值（如果存在）
        let checkList = []
        if (targetCharacteristic) {
          checkList.push(targetCharacteristic)
        }
        checkList = checkList.concat(otherCharacteristics)

        // 遍历特征值列表
        for (let i = 0; i < checkList.length; i++) {
          let item = checkList[i]
          console.log('getBLEDeviceCharacteristics item', item)

          // 启用低功耗蓝牙设备特征值变化时的 notify 功能，订阅特征值
          if (item.properties.notify) {
            wx.notifyBLECharacteristicValueChange({
              deviceId,
              serviceId,
              characteristicId: item.uuid,
              state: true,
              success: (res) => {
                console.log('notifyBLECharacteristicValueChange success', res)
              },
              fail(res) {
                console.warn('notifyBLECharacteristicValueChange fail', res)
              }
            })
          }

          if (item.properties.write) {
            // 保存服务的可写特征值
            that.setData({
              'bluetooth.characteristicId': item.uuid,
              'bluetooth.connected': true
            })
            wx.showToast({
              title: '连接成功',
              icon: 'success'
            })

            // 防止重复调用，只在第一次成功时处理
            if (!that.data.isConnectingDevice) {
              that.setData({
                isConnectingDevice: true
              })
              // 连接成功后处理页面状态
              // 延迟 200ms 确保特征值通道稳定
              setTimeout(() => {
                that.handleConnectionSuccess();
              }, 200);
            }
            foundWrite = true
            break
          }
        }
        // 回调，告知外层是否找到了可写特征值
        callback && callback(foundWrite)
      },
      fail(res) {
        console.error('getBLEDeviceCharacteristics fail', res)
        callback && callback(false)
      }
    })
  },

  /**
   * 处理连接成功后的页面状态
   */
  handleConnectionSuccess() {
    // 如果是打印模式，开始打印
    if (this.data.mode === 'print') {
      this.setData({
        displayState: 'print'
      })
      console.log('handleConnectionSuccess---')
      this.startPrint()
    }
    // 如果是连接模式，保持在设备列表页面，等待用户点击确定
  },

  /**
   * 跳转到连接提示页面（打印模式完成状态）
   */
  goToConnectTip() {
    // 保留当前已连接的蓝牙打印机状态
    // 切换到连接模式，显示连接提示页面
    this.setData({
      mode: 'connect',
      displayState: 'connectTip'
    })
    this.changeNavigationBarTitle('连接打印机')
  },

  /**
   * 确定按钮点击事件（设备列表页面）
   */
  confirmPrinter() {
    console.log('确认选择打印机:', this.data.connetPrinter)

    if (!this.data.connetPrinter.deviceId) {
      wx.showToast({
        title: '请先连接蓝牙打印机',
        icon: 'warning'
      })
      return
    }

    if (this.data.pageType === 'printSetting'){
      // 打印机设置页面，提示保存成功
      wx.showToast({
        title: '已保存当前蓝牙配置',
        icon: 'success'
      })
    } else {
      // 打印入口进入，切换到打印模式并开始打印
      this.setData({
        mode: 'print',
        displayState: 'print'
      })
      this.changeNavigationBarTitle('打印')
      this.startPrint()
    }
  },

  /**
   * 开始打印
   */
  startPrint() {
    this.setData({
      printStatus: '打印中'
    })
    console.log('开始打印')
    // 打印逻辑
    this.autoPrint(this.data.printData)
  },
  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload() {
    this.disconnectBluetooth()
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide() {
    console.log('[生命周期] onHide - 页面隐藏，断开蓝牙连接')
    this.disconnectBluetooth()
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow() {
    console.log('[生命周期] onShow - 页面显示，尝试重新连接蓝牙')
    // 检查是否有之前保存的打印机信息
    if (this.data.storageRes && this.data.storageRes.deviceId) {
      console.log('[onShow] 发现缓存的设备信息，准备重新连接:', this.data.storageRes.deviceId)
      // 重新初始化蓝牙并尝试连接之前的设备
      this.reinitializeBluetooth()
    }
  },

  /**
   * 断开蓝牙连接 - 提取的公共方法
   */
  disconnectBluetooth() {
    console.log('[断开连接] 开始断开蓝牙')
    // 清除连接超时定时器
    if (this.data.connectTimer) {
      clearTimeout(this.data.connectTimer)
      this.setData({ connectTimer: null })
    }
    // 停止搜寻
    wx.stopBluetoothDevicesDiscovery()
    // 移除蓝牙状态监听器
    this.removeBluetoothStateListener()
    if (this.data.bluetooth && this.data.bluetooth.deviceId && this.data.bluetooth.available){
      wx.closeBLEConnection({
        deviceId: this.data.bluetooth.deviceId,
        success: (res) => {
          console.log('closeBluetoothAdapter success', res)
           // 页面卸载时关闭蓝牙适配器
            wx.closeBluetoothAdapter()
        },
        fail: (err) => {
          console.log('closeBluetoothAdapter fail', err)
           // 页面卸载时关闭蓝牙适配器
          wx.closeBluetoothAdapter()
        }
      })
    }
     // 重置蓝牙连接状态
    this.setData({
      'bluetooth.connected': false,
      'bluetooth.init': false,
      'connetPrinter.name': '',
      'connetPrinter.deviceId': '',
    })
  },

  /**
   * 重新初始化蓝牙 - 用于 onShow 场景
   */
  reinitializeBluetooth() {
    console.log('[重新初始化] 开始蓝牙重新初始化')
    // 清空当前连接状态
    this.setData({
      'bluetooth.connected': false,
      'bluetooth.init': false,
      'bluetooth.deviceId': '',
      'bluetooth.serviceId': '',
      'bluetooth.characteristicId': ''
    })

    // 重新初始化蓝牙并进入连接模式
    this.setData({
      mode: 'connect',
      displayState: 'connectTip'
    })
    this.changeNavigationBarTitle('连接打印机')
    this.initBluetooth()
  },
  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh() {

  },
  async autoPrint(data) {
  const processedData = [];
  data.forEach(item => {
    if (item.parcelCount > 1) {
      for (let i = 0; i < item.parcelCount; i++) {
        processedData.push({
          ...item,
          serialNumber: `第${i+1}/${item.parcelCount}件`
        });
      }
    } else {
      processedData.push(item);
    }
  });

  for (const item of processedData) {
    const bluetoothName = this.data.connetPrinter.name;
    const isSFDPrinter = bluetoothName.includes('SFD');
    
    let cmd;
    if (isSFDPrinter) {
      cmd = this.data.printType == 1 ? await this.zpl1(item) : await this.zpl2(item);
    } else {
      cmd = this.data.printType == 1 ? this.cpcl1(item) : this.cpcl2(item);
    }
    
    // 传入 isZPL 标志
    await this.writeBLECharacteristicValue(cmd, { isZPL: isSFDPrinter });
    
    // 面单间额外延迟，确保打印机处理完上一张再处理下一张
    await new Promise(resolve => setTimeout(resolve, 500));
  }
  
  console.log('全部打印结束');
  this.setData({ printStatus: '打印完成' });
  // 延时3s退出这个页面
  setTimeout( () => {
    wx.navigateBack()
  }, 3000)
},
  // 寄件标签CPCL生成指令工具方法
  cpcl1(data) {
    let arr = []
  
    // 控制指令
    arr.push(`! 0 200 200 752 1\n`)
    // 设置打印页面宽度
    arr.push(`PW 560\n`)
    arr.push(`SETMAG 2 2\n`)
    arr.push(`SETBOLD 0\n`)
    // 0 0 的线
    // arr.push(`BOX 0 0 560 752 2\n`)
    // 序列
    console.log(data,' data----')
    arr.push(`T 55 0 5 62 ${data.serialNumber || '第1/1件'}\n`)
    // 动态计算服务点名称左侧位置 如果没有急字 服务点最多14个 有急字最多12个
    const number = data.servicePointName.length
    const isUrgent = data.isUrgent
    if (isUrgent){
      if (number > 12){
        // 分两行
        const servicePointName = data.servicePointName
        const number2 = ( number - 12 ) > 12 ? 12 : number - 12
        const x = isUrgent ? (540 - 12 * 30) : (590 - 12 * 30)
        const x2 = isUrgent ? (490 - number2 * 30) : (540 - number2 * 30)
        arr.push(`T 55 0 ${x} 22 ${servicePointName.substr(0, 12)}\n`)
        arr.push(`T 55 0 ${x2} 62 ${servicePointName.substr(12, 12)}\n`)
      }else {
        // 一行
        const servicePointName = data.servicePointName
        const x = isUrgent ? (485 - number * 30) : (590 - number * 30)
        arr.push(`T 55 0 ${ x} 62 ${servicePointName}\n`)
      }
    }else {
      if (number > 13){
        console.log('进入这里，超过14个字')
        // 分两行
         const servicePointName = data.servicePointName
        const number2 = ( number - 13 ) > 13 ? 13 : number - 13
        const x = isUrgent ? (480 - 13 * 30) : (540 - 13 * 30)
        const x2 = isUrgent ? (480 - number2 * 30) : (540 - number2 * 30)
        console.log(x, x2, 'x值是多少')
        arr.push(`T 55 0 ${ x} 22 ${servicePointName.substr(0, 13)}\n`)
        arr.push(`T 55 0 ${ x2} 62 ${servicePointName.substr(13, 13)}\n`)
      }else {
        // 一行
        const servicePointName = data.servicePointName
        const x = isUrgent ? (490 - number * 30) : (550 - number * 30)
        arr.push(`T 55 0 ${x} 62 ${servicePointName}\n`)
      }
    }
    if (data.isUrgent){
      arr.push(`BOX 505 58 545 100 1\n`)
      arr.push(`T 55 0 510 62 急\n`)
    }
    arr.push(`SETMAG 1 1\n`)
    arr.push(`SETBOLD 0\n`)
    // 线框
    arr.push(`BOX 5 114 555 660 2\n`)
     // 条形码 运单号(不同物流公司位数不一样)或者流水号(19位) 由于位数不一样 条码起始位置不一样
    if (data.waybillNo){
      arr.push(`B 128 2 1 104 50 130 ${data.waybillNo}\n`)
    }else if (data.registerNo){
      arr.push(`B 128 2 1 104 20 130 ${data.registerNo}\n`)
    }
    arr.push(`SETMAG 2 2\n`)
    arr.push(`SETBOLD 0\n`)
    // 物流公司和 运单号/流水号
    if (data.waybillNo){
      arr.push(`T 55 0 105 245 ${data.logisticsCompany}\n`)
      arr.push(`T 55 0 175 245 ${data.waybillNo || data.registerNo}\n`)
    }else if (data.registerNo){
      arr.push(`T 55 0 75 245 ${data.logisticsCompany}\n`)
      arr.push(`T 55 0 155 245 ${data.waybillNo || data.registerNo}\n`)
    }
    // 剩余四份平分 每份高度91 每行文字需要居中  每行距离上边框设四分之一
    arr.push(`L 5 290 555 290 2\n`)
    // 取件码
    arr.push(`T 55 0 25 320 取件码\n`)
    arr.push(`T 55 0 135 320 ${data.pickupCode}\n`)
    // 线
    arr.push(`L 5 381 555 381 2\n`)
    // 姓名
    arr.push(`T 55 0 25 410 姓名\n`)
    arr.push(`T 55 0 135 410 ${data.senderName || ''}\n`)
    // 线
    arr.push(`L 5 472 555 472 2\n`)
    // 电话
    arr.push(`T 55 0 25 502 电话\n`)
    arr.push(`T 55 0 135 502 ${data.senderPhone}\n`)
    // 线
    arr.push(`L 5 563 555 563 2\n`)
    // 备注需要根据长度来区分字体大小
    arr.push(`T 55 0 25 593 备注\n`)
    const remark = data.remark
    if(remark.length && remark.length <= 14){
      arr.push(`T 55 0 135 593 ${data.remark}\n`)
    }else if (remark.length && remark.length > 14 && remark.length <= 16){
      arr.push(`SETMAG 0 0\n`)
      arr.push(`T 8 0 135 600 ${data.remark}\n`)
    }else if (remark.length && remark.length > 16 && remark.length <= 32){
      arr.push(`SETMAG 0 0\n`)
      // 每行间距30
      arr.push(`T 8 0 135 588 ${data.remark.substr(0, 16)}\n`)
      arr.push(`T 8 0 135 618 ${data.remark.substr(16)}\n`)
    }else if (remark.length && remark.length > 32 && remark.length <= 50){
      arr.push(`SETMAG 0 0\n`)
      arr.push(`T 8 0 135 575 ${data.remark.substr(0, 16)}\n`)
      arr.push(`T 8 0 135 601 ${data.remark.substr(16, 16)}\n`)
      arr.push(`T 8 0 135 627 ${data.remark.substr(32)}\n`)
    }
    arr.push(`SETMAG 1 1\n`)
    // 登记流水号和时间
    arr.push(`T 24 0 20 680 登记流水号\n`)
    arr.push(`T 24 0 150 680 ${data.registerNo}\n`)
    arr.push(`T 24 0 20 720 登记日期\n`)
    arr.push(`T 24 0 130 720 ${data.createTime}\n`)
    // 备注
    // 设置检测模式为标签
    arr.push(`GAP-SENSE\n`)
    // 设置打印结束后，并走纸到定位点
    arr.push(`FORM\n`)
    arr.push(`PRINTSF\n`)
    // 打印
    arr.push(`PRINT\n`)
  
    return arr.join('')
  },
  // 到件标签CPCL生成指令工具方法
  cpcl2(data){
    let arr = []
    console.log('打印数据data', data)
    // 控制指令
    arr.push(`! 0 200 200 752 1\n`)
    // 设置打印页面宽度
    arr.push(`PW 560\n`)
    arr.push(`SETMAG 2 2\n`)
    arr.push(`SETBOLD 0\n`)
    // 左侧标题
    arr.push(`T 55 0 20 62 派送服务点\n`)
    // 线框
    arr.push(`BOX 5 114 555 660 2\n`)
    // 中间服务点名称
    if (data.servicePointName){
      arr.push(`SETMAG 2 2\n`)
      arr.push(`SETBOLD 1\n`)
      const number1 = data.servicePointName.length
      if (number1 <= 11){
        // 一行居中
        // 一行
        const x = parseInt( (550 - number1 * 49) / 2 )
        const y = parseInt((542 - 49) / 2 )
        const x1 = 20 + x
        const y1 = 80 + y
        console.log('x1---', x1, y1)
        arr.push(`T 24 0 ${ x1} ${y1} ${data.servicePointName}\n`)
      }else if (number1 > 11 && number1 < 22){
        // 两行居中
        const xWidth1 = parseInt( (550 - 11 * 49) / 2 )
        const yHeight1 = parseInt((542 - 53 * 2) / 2 )
        const xWidth2 = parseInt( (550 - (number1 - 11) * 49) / 2 )
        const x1 = 20 + xWidth1
        const y1 = 80 + yHeight1
        const x2 = 20 + xWidth2
        const y2 = y1 + 56 // 49 + 7
        console.log('x1---', x1, y1)
        arr.push(`T 24 0 ${ x1} ${y1} ${data.servicePointName.substr(0, 11)}\n`)
        arr.push(`T 24 0 ${ x2} ${y2} ${data.servicePointName.substr(11)}\n`)
      }
    }else {
        // 三行 目前只适配到三行,超出会被标签截断
        const xWidth1 = parseInt( (550 - 11 * 49) / 2 )
        const yHeight1 = parseInt((542 - 53 * 3) / 2 )
        const xWidth2 = parseInt( (550 - (number1 - 11) * 49) / 2 )
        const xWidth3 = parseInt( (550 - (number1 - 22) * 49) / 2 )
        const x1 = 20 + xWidth1
        const y1 = 80 + yHeight1
        const x2 = 20 + xWidth2
        const y2 = y1 + 56 // 49 + 7
        const x3 = 20 + xWidth3
        const y3 = y1 + 56 * 2 // 49 + 7
        console.log('x1---', x1, y1)
        arr.push(`T 24 0 ${ x1} ${y1} ${data.servicePointName.substr(0, 11)}\n`)
        arr.push(`T 24 0 ${ x2} ${y2} ${data.servicePointName.substr(11, 11)}\n`)
        arr.push(`T 24 0 ${ x3} ${y3} ${data.servicePointName.substr(22)}\n`)
    }
    // 线
    arr.push(`L 5 565 555 565 2\n`)
    arr.push(`SETMAG 2 2\n`)
    arr.push(`SETBOLD 0\n`)
    // 下方入驿站时间
    arr.push(`T 55 0 40 600 入驿站时间\n`)
    arr.push(`T 55 0 240 600 ${data.createTime}\n`)
    // 居中驿站名称
    arr.push(`SETMAG 1 1\n`)
    // 计算驿站名称相对居中位置
    if (data.stationName){
      const number = data.stationName.length
      const xStationName = (550 - number * 25) / 2
      arr.push(`T 24 0 ${xStationName} 680 ${data.stationName}\n`)
    }
    // 设置检测模式为标签
    arr.push(`GAP-SENSE\n`)
    // 设置打印结束后，并走纸到定位点
    arr.push(`FORM\n`)
    arr.push(`PRINTSF\n`)
    // 打印
    arr.push(`PRINT\n`)
  
    return arr.join('')
  },
  // 寄件标签ZPL生成指令工具方法
  zpl1(data) { 
    let arr = []
    arr.push('^XA')
    arr.push('^LH10,0')
    arr.push('^PW680')
    arr.push('^CI26')                          // 启用 UTF-8
    arr.push('^CW0,E:MHEIGB18.TTF')            // 注册中文字体（请根据打印机实际路径修改）
    arr.push('^CF0,30')                        // 默认点阵字体（用于数字/英文）

    // ---- 辅助函数：生成一行中文 ZPL（左下角对齐）----
    const addText = (x, y, text, fontSize) => {
      if (!text) return ''
      // 宽度通常等于高度，保持汉字方正
      return `^FO${x},${y}^A@N,${fontSize},${fontSize}^FD${text}^FS`
    }

    // 1. 序号
    arr.push(addText(30+20, 62+40, data.serialNumber || '第1/1件', 28))

    // 2. 服务点名称（保留原分行逻辑）
    if (data.isUrgent && data.servicePointName) {
      if (data.servicePointName.length < 12) {
        let x = 520 - (data.servicePointName.length * 30) + 30
        arr.push(addText(x, 62+40, data.servicePointName.substr(0,12), 28))
      } else if (data.servicePointName.length > 12) {
        arr.push(addText(580 - 12*30 +20, 22+40, data.servicePointName.substr(0,12), 28))
        arr.push(addText(520 - (data.servicePointName.length-12)*30 +20, 62+40, data.servicePointName.substr(12,12), 28))
      }
    } else if (data.servicePointName) {
      if (data.servicePointName.length > 13) {
        arr.push(addText(570 - 13*30 +20, 22+40, data.servicePointName.substr(0,13), 28))
        arr.push(addText(570 - (data.servicePointName.length-13)*30 +20, 62+40, data.servicePointName.substr(13,13), 28))
      } else {
        arr.push(addText(570 - data.servicePointName.length*30 +30, 62+40, data.servicePointName, 28))
      }
    }

    // 3. 急件（框仍用 ZPL 图形，文字改成 ^A@）
    if (data.isUrgent) {
      arr.push(`^FO${505+60},${58+40}^GB40,42,2^FS`)
      arr.push(addText(510+60, 62+40, '急', 40))
    }

    // 4. 外框 + 条码（不变）
    arr.push(`^FO${25+20},${114+40}^GB580,546,2^FS`)
    arr.push('^BY2,1,100')
    if (data.waybillNo) {
      arr.push(`^FO${40+20},${130+40}^BCN,,N,N^FD${data.waybillNo}^FS`)
    } else if (data.registerNo) {
      arr.push(`^FO${40+20},${130+40}^BCN,,N,N^FD${data.registerNo}^FS`)
    }

    // 5. 物流公司（中文）
    if (data.logisticsCompany) {
      arr.push(addText(95+20, 245+40, data.logisticsCompany, 28))
    }

    // 6. 流水号（数字/英文，保持原样）
    arr.push(`^FO${175+20},${245+40}^FD${data.waybillNo || data.registerNo}^FS`)

    // 7. 分割线
    arr.push(`^FO${25+20},${290+40}^GB580,2,2^FS`)

    // 8. 取件码
    arr.push(addText(45+20, 320+40, '取件码', 28))
    arr.push(`^FO${155+20},${325+40}^FD${data.pickupCode}^FS`)
    arr.push(`^FO${25+20},${381+40}^GB580,2,2^FS`)

    // 9. 姓名
    arr.push(addText(45+20, 410+40, '姓名', 28))
    if (data.senderName) {
      arr.push(addText(155+20, 410+40, data.senderName, 28))
    }
    arr.push(`^FO${25+20},${472+40}^GB580,2,2^FS`)

    // 10. 电话
    arr.push(addText(45+20, 502+40, '电话', 28))
    arr.push(`^FO${155+20},${507+40}^FD${data.senderPhone}^FS`)
    arr.push(`^FO${25+20},${563+40}^GB580,2,2^FS`)

    // 11. 备注（保留复杂的换行逻辑，y 坐标沿用了原偏移量）
    arr.push(addText(45+20, 593+40, '备注', 28))
    if (data.remark) {
      const baseX = 155+20
      const startY = 593+40
      if (data.remark.length <= 16) {
        arr.push(addText(baseX, startY, data.remark, 28))
      } else if (data.remark.length <= 32) {
        // 原代码第一行 y 偏移 -18，第二行 +26
        arr.push(addText(baseX, startY - 18, data.remark.substr(0,16), 24))
        arr.push(addText(baseX, startY + 18, data.remark.substr(16), 24))
      } else {
        // 原代码三行：-28, -2, +24
        arr.push(addText(baseX, startY - 28, data.remark.substr(0,20), 22))
        arr.push(addText(baseX, startY - 2, data.remark.substr(20,20), 22))
        if (data.remark.length > 40) {
          arr.push(addText(baseX, startY + 24, data.remark.substr(40), 22))
        }
      }
    }

    // 12. 登记信息
    arr.push(addText(40+20, 680+40, '登记流水号', 24))
    arr.push('^CF0,26')
    arr.push(`^FO${150+40},${680+40}^FD${data.registerNo}^FS`)

    arr.push(addText(40+20, 720+40, '登记日期', 24))
    arr.push(`^FO${150+40},${720+40}^FD${data.createTime}^FS`)

    arr.push('^XZ')
    return arr.join('\n')
  },
  // 到件标签ZPL生成指令工具方法
  zpl2(data) {
    let arr = []
    arr.push('^XA')
    arr.push('^LH10,0')
    arr.push('^PW680')
    arr.push('^CI26')                      // 启用 UTF-8
    arr.push('^CW0,E:MHEIGB18.TTF')        // 注册中文字体（根据实际打印机修改路径）
    arr.push('^CF0,30')                    // 默认点阵字体（数字/英文）

    // 辅助函数：输出一行中文（左下角对齐）
    const addText = (x, y, text, fontSize) => {
      if (!text) return ''
      return `^FO${x},${y}^A@N,${fontSize},${fontSize}^FD${text}^FS`
    }

    // ====================== 派送服务点 ======================
    arr.push(addText(20+20+20, 62+20+20, '派送服务点', 32))   // 原字体大小 32

    // ====================== 外框 ======================
    arr.push('^FO45,154^GB550,546,2^FS')

    // ====================== 服务点名称 ======================
    if (data.servicePointName) {
      const name = data.servicePointName
      const len = name.length

      if (len <= 11) {
        const x = Math.floor((520 - len * 48) / 2)
        const y = Math.floor((526 - 64) / 2)
        const x1 = 20 + x +20 +20
        const y1 = 114 + 20 + y +20 +20
        arr.push(addText(x1, y1, name, 48))   // 字体大小 48
      } 
      else if (len > 11 && len < 22) {
        const x1 = Math.floor((550 - 11*48)/2) + 20 +20 +20
        const x2 = Math.floor((550 - (len-11)*48)/2) +20 +20 +20
        const y1 = 114 + 20 + Math.floor((526 - 128)/2) +20 +20
        const y2 = y1 + 64 + 10
        arr.push(addText(x1, y1, name.substr(0,11), 48))
        arr.push(addText(x2, y2, name.substr(11), 48))
      } 
      else {
        const x1 = 20 + Math.floor((550 - 11*48)/2) +20 +20
        const x2 = x1
        const x3 = 20 + Math.floor((550 - (len-22)*48)/2) +20 +20
        const y1 = 114 +20 + Math.floor((526 - 192)/2) +20 +20
        const y2 = y1 + 64 + 10
        const y3 = y2 + 64 + 10
        arr.push(addText(x1, y1, name.substr(0,11), 48))
        arr.push(addText(x2, y2, name.substr(11,11), 48))
        arr.push(addText(x3, y3, name.substr(22), 48))
      }
    }

    // ====================== 中间横线 ======================
    arr.push('^FO45,605^GB550,2,2^FS')

    // ====================== 入驿站时间 + 时间 ======================
    arr.push(addText(40+20+20, 600+20+20, '入驿站时间', 32))
    // 时间值保持原样（点阵字体）
    arr.push(`^FO280,640^A0,32^FD${data.createTime}^FS`)

    // ====================== 底部驿站名称 ======================
    if (data.stationName) {
      const x = Math.floor((550 - data.stationName.length * 24) / 2) +20 +20
      arr.push(addText(x, 680+20+20, data.stationName, 24))
    }

    arr.push('^XZ')
    return arr.join('')
  },
  /**
 * 文字 → 清晰图片 ZPL
 * @param {*} text  要转的文字
 * @param {*} x     X坐标
 * @param {*} y     Y坐标
 * @param {*} w     宽度
 * @param {*} h     高度
 * @param {*} size  字体大小
 */
  async textToImageZpl(text, x, y, w, h, size = 32) {
    return new Promise((resolve) => {
      const query = wx.createSelectorQuery()
      query.select('#labelCanvas').fields({ node: true, size: true }).exec(res => {
        const canvas = res[0].node
        const ctx = canvas.getContext('2d')
        // const isSlowMtu = this.data.bluetooth.mtu === 20;
        // if (isSlowMtu) {
        //   w = Math.floor(w * 0.6);
        //   h = Math.floor(h * 0.6);
        //   size = Math.floor(size * 0.6);
        // }
        // 不设置的话会引起黑影
        canvas.width = w
        canvas.height = h

        ctx.fillStyle = "#fff"
        ctx.fillRect(0, 0, w, h)
        ctx.fillStyle = "#000"
        ctx.font = `500 ${size}px sans-serif`
        ctx.textBaseline = "top"
        ctx.fillText(text, 2, 2)

        const hex = this.canvasToHex(canvas, w, h)
        const rowBytes = Math.ceil(w / 8)
        const total = rowBytes * h

        resolve(`^FO${x},${y}^GFA,${total},${total},${rowBytes},${hex}^FS`)
      })
    })
  },

  canvasToHex(canvas, w, h) {
    const data = canvas.getContext('2d').getImageData(0, 0, w, h).data
    let hex = ""
    let byte = 0
    let bit = 7

    for (let y = 0; y < h; y++) {
      for (let x = 0; x < w; x++) {
        const idx = (y * w + x) * 4
        const gray = (data[idx] + data[idx+1] + data[idx+2]) / 3
        const b = gray < 190 ? 1 : 0
        byte |= b << bit
        bit--
        if (bit < 0) {
          hex += byte.toString(16).padStart(2, '0')
          byte = 0
          bit = 7
        }
      }
    }
    if (bit !== 7) hex += byte.toString(16).padStart(2, '0')
    return hex.toUpperCase()
  },
  /**
   * 打印 - 调用接口
   */
  writeBLECharacteristicValue(cmd, options = { isZPL: false }) {
    return options.isZPL ? this.writeZPL(cmd) : this.writeCPCL(cmd);
  },

  /**
   * ZPL 打印：大包传输，速度优先
   * 鸿蒙系统：串行发送（等待回调）
   * 其他系统：并行发送（for循环直接发送）
   */
  writeZPL(zplCmd) {
    return new Promise((resolve, reject) => {
      if (!this.data.bluetooth.connected) {
        wx.showToast({ title: "设备未连接", icon: 'none' });
        reject(new Error("设备未连接"));
        return;
      }

      // 判断是否为鸿蒙系统
      // 判断是否为需要串行发送的系统（鸿蒙、iOS）
      const platform = wx.getDeviceInfo().platform;
      const isSerialSendPlatform = platform === 'ohos' ||  platform === 'ohos_pc' || platform === 'ios';
      console.log(`[ZPL] 平台=${platform}, 发送策略=${isSerialSendPlatform ? '串行' : '并行'}`);

      const lines = zplCmd.split('\n');
      const that = this;
      const mtuValue = this.data.bluetooth.mtu || 128;
      let packageSize = Math.min(4096, mtuValue);

      console.log(`[ZPL] packageSize=${packageSize}, 总行数=${lines.length}`);

      function encodeToGbk(str) {
        const arr = [];
        for (let i = 0; i < str.length; i++) {
          const code = str.charCodeAt(i);
          if (code < 128) {
            arr.push(code);
          } else {
            const gbkStr = gbk.encode(str[i]);
            if (gbkStr && gbkStr.length === 4) {
              arr.push(parseInt(gbkStr[0] + gbkStr[1], 16));
              arr.push(parseInt(gbkStr[2] + gbkStr[3], 16));
            } else {
              arr.push('#'.charCodeAt());
            }
          }
        }
        return arr;
      }

      // ============ 鸿蒙/iOS 系统：串行发送策略 ============
      if (isSerialSendPlatform) {
          // 1. 不再按行切割，而是将整个 zplCmd 作为整体进行编码
          //    保持你的 GBK 编码逻辑，计算总的字节数组
          const totalByteArr = encodeToGbk(zplCmd);
          const totalBuffer = Int8Array.of(...totalByteArr).buffer;
          const totalLength = totalBuffer.byteLength;
          const mtuValue = this.data.bluetooth.mtu || 128; // 你的MTU计算逻辑
          const chunkSize = Math.min(4096, mtuValue); // 你的分包大小计算逻辑
          
          console.log(`[ZPL] 开始串行分包发送，总长度=${totalLength}字节, 每包=${chunkSize}字节`);

          let offset = 0;

          // 2. 定义串行分包发送函数，内部通过递归 Promise 确保严格串行
          function sendChunk() {
              if (offset >= totalLength) {
                  console.log('[ZPL] 所有分包发送完成');
                  resolve(); // 完成，不再需要额外的 setTimeout
                  return;
              }

              // 计算本次要发送的数据块
              const end = Math.min(offset + chunkSize, totalLength);
              const chunk = totalBuffer.slice(offset, end);

              console.log(`[ZPL] 发送分包 [${offset} - ${end}], 大小=${chunk.byteLength}字节`);

              // 3. 调用写入API，并通过 Promise 的 .then() 来保证发送顺序
              wx.writeBLECharacteristicValue({
                  deviceId: that.data.bluetooth.deviceId,
                  serviceId: that.data.bluetooth.serviceId,
                  characteristicId: that.data.bluetooth.characteristicId,
                  value: chunk,
                  writeType: 'write',
                  success: () => {
                      // 4. 【关键】在成功回调中更新 offset 并递归调用自身，实现串行
                      offset = end;
                      // 5. 【关键】使用 Promise.resolve().then() 来异步调用，避免阻塞UI线程
                      Promise.resolve().then(sendChunk);
                  },
                  fail: (err) => {
                      console.error(`[ZPL] 分包发送失败`, err);
                      reject(err);
                  }
              });
          }

          // 启动串行发送流程
          sendChunk();
      }
      // ============ Android（其他）系统：并行发送策略（for循环） ============
      else {
        // GBK编码
        const arr = []
        // 遍历zplCmd
        for (var i = 0; i < zplCmd.length; i++) {
          if (zplCmd[i].charCodeAt() < 128) {
            // ASCII 直接取 Unicode 编码
            arr.push(zplCmd[i].charCodeAt())
          } else {
            // 其他符号转GBK
            var gbkStr = gbk.encode(zplCmd[i])
            if (gbkStr && gbkStr.length == 4) {
              // GBK占2个字节
              arr.push(parseInt(gbkStr[0] + gbkStr[1], 16))
              arr.push(parseInt(gbkStr[2] + gbkStr[3], 16))
            } else {
              // GBK字典不存在 填充为"#"
              arr.push('#'.charCodeAt())
            }
          }
        }
        // 转为字节数组
        var buffer = Int8Array.of(...arr).buffer

        // 输出日志
        console.log('writeBLECharacteristicValue zplCmd.length', zplCmd.length)
        console.log('writeBLECharacteristicValue buffer.byteLength', buffer.byteLength)
        console.log('writeBLECharacteristicValue buffer', buffer)

    // 小程序不会对写入数据包大小做限制，但系统与蓝牙设备会限制蓝牙4.0单次传输的数据大小
    // 超过最大字节数后会发生写入错误，建议每次写入不超过20字节
    // 若单次写入数据过长，iOS 上存在系统不会有任何回调的情况
      let packageSize = 20
      wx.showToast({
        title: "开始发送打印数据",
        icon: 'none'
      })
    
      for (let i = 0; i < buffer.byteLength; i += packageSize) {
        // 向低功耗蓝牙设备特征值中写入二进制数据
        wx.writeBLECharacteristicValue({
          deviceId: this.data.bluetooth.deviceId,
          serviceId: this.data.bluetooth.serviceId,
          characteristicId: this.data.bluetooth.characteristicId,
          value: buffer.slice(i, i + packageSize),
          success: (res) => {
            if (i + packageSize >= buffer.byteLength) {
              wx.showToast({
                title: "打印数据发送完成",
                icon: 'success'
              })
              console.log('writeBLECharacteristicValue success', res)
              // 把打印状态改为打印完成
              this.setData({
                printStatus: '打印完成'
              })
              // setTimeout( () => {
              //   wx.navigateBack()
              // }, 3000)
              resolve()
            }
          },
          fail(res) {
            reject()
            console.error('writeBLECharacteristicValue fail', res)
          }
        })
      }
      }
    });
  },

  /**
   * CPCL 打印：小包传输，稳定优先
   */
  /**
 * CPCL 打印：小包传输，稳定优先（整体分包，不按行分割）
 */
  writeCPCL(cpclCmd) {
    return new Promise((resolve, reject) => {
      if (!this.data.bluetooth.connected) {
        wx.showToast({ title: "设备未连接", icon: 'none' });
        reject(new Error("设备未连接"));
        return;
      }

      // 1. 将整个 CPCL 指令字符串编码为 GBK 字节数组
      function encodeToGbk(str) {
        const arr = [];
        for (let i = 0; i < str.length; i++) {
          const code = str.charCodeAt(i);
          if (code < 128) {
            arr.push(code);
          } else {
            const gbkStr = gbk.encode(str[i]);
            if (gbkStr && gbkStr.length === 4) {
              arr.push(parseInt(gbkStr[0] + gbkStr[1], 16));
              arr.push(parseInt(gbkStr[2] + gbkStr[3], 16));
            } else {
              arr.push('#'.charCodeAt());
            }
          }
        }
        return arr;
      }

      const fullByteArr = encodeToGbk(cpclCmd);
      const totalLen = fullByteArr.length;

      // 使用协商的 MTU，如果未协商则默认 20 字节（保持稳定）
      const mtuValue = this.data.bluetooth.mtu || 20;
      const packageSize = mtuValue;    // 每个蓝牙包最大字节数
      const chunkDelay = 80;           // 包间发送延迟（ms）
      let offset = 0;                  // 当前已发送的字节偏移量
      const that = this;

      console.log(`[CPCL打印] 总字节长度=${totalLen}, MTU=${mtuValue}, 分包大小=${packageSize}`);

      // 2. 递归发送下一个包
      function sendNextPacket() {
        if (offset >= totalLen) {
          // 所有数据发送完成，等待一小段时间确保数据被消费
          console.log(`[CPCL] 全部数据发送完成`);
          setTimeout(() => resolve(), 300);
          return;
        }

        const end = Math.min(offset + packageSize, totalLen);
        const chunk = fullByteArr.slice(offset, end);
        const buffer = Int8Array.of(...chunk).buffer;

        console.log(`[CPCL] 发送包: offset=${offset}, 长度=${buffer.byteLength}, 进度=${Math.round((offset/totalLen)*100)}%`);

        wx.writeBLECharacteristicValue({
          deviceId: that.data.bluetooth.deviceId,
          serviceId: that.data.bluetooth.serviceId,
          characteristicId: that.data.bluetooth.characteristicId,
          value: buffer,
          writeType: 'write',
          success: () => {
            console.log(`[CPCL] 包发送成功, 长度=${buffer.byteLength}`);
            offset = end;
            // 包间延迟，避免蓝牙缓冲区溢出
            setTimeout(sendNextPacket, chunkDelay);
          },
          fail: (err) => {
            console.error(`[CPCL] 包发送失败`, err);
            reject(err);
          }
        });
      }

      // 开始发送第一个包
      sendNextPacket();
    });
  },
  changeNavigationBarTitle(title){
    wx.setNavigationBarTitle({
      title: title
    })
  },
})
