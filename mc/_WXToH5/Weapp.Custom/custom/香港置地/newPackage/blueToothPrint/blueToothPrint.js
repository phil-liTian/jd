const gbk = require('./util/gbk.js')
Page({
  /**
   * 页面的初始数据
   */
  data: {
    // 页面模式：connect-连接打印机模式，print-打印模式
    mode: 'connect', // 默认显示连接模式
    pageType: '', // printSetting H5点击打印机设置入口进入
    printType: 1, //1件标签 2 到件标签
    
    // 页面显示状态：connectTip-显示连接提示页面，deviceList-显示设备列表页面，print-显示打印页面
    displayState: 'connectTip',
    
    // 已连接的打印机信息
    connetPrinter: {
      name: '',
      deviceId: '',
    },
    
    // 搜索到的蓝牙设备列表
    devices: [],
    
    // 打印状态：打印中、打印完成、打印失败
    printStatus: '',
    
    // 本地缓存的打印机信息
    storageRes: null,
    
    // 蓝牙相关状态
    bluetooth: {
      init: false,
      available: false,
      discovering: false,
      deviceId: '',
      serviceId: '',
      characteristicId: '',
      connected: false,
    },
    
    // 环境配置
    env: 'test', // test-测试环境，prod-生产环境
    imageDomain: {
      test: 'https://wbcsls-test.hklcn.com', // 测试环境域名
      prod: 'https://wbcsls.hklcn.com',  // 生产环境域名
    },
    
    // 图片URL配置
    images: {
      printLink: '',
      printIcon: '',
      arrowRight: '',
      printStatus: '',
    },
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad (options) {
    console.log('进入onload--', options)
    // 获取页面参数
    if (options.pageType) {
      this.setData({
        pageType: options.pageType,
      })
    }
    // 当是从H5的打印入口进入，接收传的打印数据
    if (options.printData) {
      this.setData({
        // printData: options.printData
        printData: JSON.parse(decodeURIComponent(options.printData)),
        printType: options.printType * 1, //1 寄件标签 2 到件标签
      })
    }
    if (options.env){
      this.setData({
        env: options.env,
      })
    }
    console.log('this.data.printData', this.data.printData)
    console.log('接收到的打印数据', this.data.printData)
    // 生成图片URL
    this.generateImageUrls()
    this.getPrinterStorage(options)
  },

  /**
   * 生成图片URL
   */
  generateImageUrls () {
    const env = this.data.env
    const domain = this.data.imageDomain[env] || this.data.imageDomain.test
    
    const images = {
      printLink: `${domain}/weapp/print-link.jpg`,
      printIcon: `${domain}/weapp/print-icon2.png`,
      arrowRight: `${domain}/weapp/arrow-right.svg`,
      printStatus: `${domain}/weapp/print.jpg`,
    }
    
    this.setData({
      images: images,
    })
    
    console.log('生成的图片URL:', images)
  },
  
  /**
   * 获取本地缓存的打印机信息
   */
  getPrinterStorage (options) {
    wx.getStorage({
      key: 'bluetoothSF',
      success: storageRes => {
        console.log('getStorage success', storageRes)
        if (storageRes.data && storageRes.data.deviceId) {
          console.log('之前已连接过蓝牙打印机，deviceId为：', storageRes.data.deviceId)
          this.setData({
            storageRes: {deviceId: storageRes.data.deviceId, name: storageRes.data.name },
          })
        }
        
        // 根据进入场景处理业务逻辑
        this.handlePageLogic(options)
      },
      fail: () => {
        // 没有缓存数据，继续处理页面逻辑
        this.handlePageLogic(options)
      },
    })
  },
  
  /**
   * 处理页面业务逻辑
   */
  handlePageLogic (options) {
    // 场景1：连接打印机模式（不打印）
    if (!options.printData) {
      this.setData({
        mode: 'connect',
        displayState: 'connectTip',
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
              displayState: 'deviceList',
            })
            // 开始搜索设备
            this.startBluetoothDevicesDiscovery()
            // 自动连接之前连接过的打印机
            this.createBLEConnection(this.data.storageRes.deviceId, this.data.storageRes.name, true)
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
            deviceId: this.data.bluetooth.deviceId,
          },
        })
        this.changeNavigationBarTitle('打印')
        this.startPrint()
      } else {
        // 先展示空白页面，尝试自动连接
        this.setData({
          mode: 'print',
          displayState: 'loading', // 显示连接中状态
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
            displayState: 'connectTip',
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
  initBluetooth () {
    // 初始化蓝牙
    if (this.data.bluetooth.init) {
      this.getBluetoothAdapterState()
    } else {
      // 初始化蓝牙模块
      wx.openBluetoothAdapter({
        success: res => {
          console.log('openBluetoothAdapter success', res)
          this.setData({
            'bluetooth.init': true,
          })
          this.getBluetoothAdapterState()
        },
        fail: res => {
          console.warn('openBluetoothAdapter fail', res)
          // {errMsg: "openBluetoothAdapter:fail already opened"} 当成success往下走即可
          this.setData({
            'bluetooth.init': true,
          })
          this.getBluetoothAdapterState()
        },
      })
    }
  },
  
  /**
   * 初始化蓝牙适配器（用于打印模式自动连接）
   */
  initBluetoothForPrint () {
    // 初始化蓝牙模块
    wx.openBluetoothAdapter({
      success: res => {
        console.log('openBluetoothAdapter success', res)
        this.setData({
          'bluetooth.init': true,
        })
        this.getBluetoothAdapterStateForPrint()
      },
      fail: res => {
        console.warn('openBluetoothAdapter fail', res)
        // 初始化失败，显示连接提示页面
        this.setData({
          mode: 'connect',
          displayState: 'connectTip',
        })
        this.changeNavigationBarTitle('连接打印机')
        wx.hideLoading()
      },
    })
  },

  /**
   * 获取蓝牙状态（用于连接模式）
   */
  getBluetoothAdapterState () {
    // 获取本机蓝牙适配器状态
    wx.getBluetoothAdapterState({
      success: (res) => {
        console.log('getBluetoothAdapterState success', res)
        // 兼容处理
        res = res.adapterState || res

        // 保存状态
        this.setData({
          'bluetooth.available': res.available,
          'bluetooth.discovering': res.discovering, //是否正在搜寻蓝牙
        })
        
        if (res.available) {
          // 蓝牙可用，但不需要自动连接，等待用户点击"确定"按钮
          console.log('蓝牙可用，等待用户操作')
          // 移除蓝牙状态监听（如果存在）
          this.removeBluetoothStateListener()
        } else {
          // 蓝牙不可用
          wx.showToast({
            title: '蓝牙不可用，请打开手机蓝牙',
            icon: 'none',
          })
          // 监听蓝牙适配器状态变化
          this.listenBluetoothStateChange()
        }
      },
      fail: (res) => {
        console.error('getBluetoothAdapterState fail', res)
        wx.showToast({
          title: res.errMsg || '获取蓝牙适配器状态失败',
          icon: 'none',
        })
        // 监听蓝牙适配器状态变化
        this.listenBluetoothStateChange()
      },
    })
  },
  
  /**
   * 监听蓝牙适配器状态变化
   */
  listenBluetoothStateChange () {
    // 移除之前的监听器（如果存在）
    this.removeBluetoothStateListener()
    
    // 监听蓝牙适配器状态变化
    this.bluetoothStateListener = (res) => {
      console.log('蓝牙适配器状态变化:', res)
      if (res.available) {
        // 蓝牙已开启，更新状态
        this.setData({
          'bluetooth.available': true,
        })
        // 移除监听器
        this.removeBluetoothStateListener()
        // 显示提示
        wx.showToast({
          title: '蓝牙已开启',
          icon: 'success',
        })
      }
    }
    
    wx.onBluetoothAdapterStateChange(this.bluetoothStateListener)
  },
  
  /**
   * 移除蓝牙状态监听器
   */
  removeBluetoothStateListener () {
    if (this.bluetoothStateListener) {
      wx.offBluetoothAdapterStateChange(this.bluetoothStateListener)
      this.bluetoothStateListener = null
    }
  },
  
  /**
   * 获取蓝牙状态（用于打印模式自动连接）
   */
  getBluetoothAdapterStateForPrint () {
    // 获取本机蓝牙适配器状态
    wx.getBluetoothAdapterState({
      success: (res) => {
        console.log('getBluetoothAdapterStateForPrint success', res)
        // 兼容处理
        res = res.adapterState || res

        // 保存状态
        this.setData({
          'bluetooth.available': res.available,
          'bluetooth.discovering': res.discovering,
        })
        
        if (res.available) {
          // 蓝牙可用，尝试自动连接缓存中的打印机
          if (this.data.storageRes && this.data.storageRes.deviceId) {
            const storageRes = this.data.storageRes
            console.log('尝试自动连接打印机，deviceId为：', storageRes.deviceId)
            this.createBLEConnection(storageRes.deviceId, storageRes.name || '', true)
          } else {
            // 没有缓存，显示连接提示页面
            this.setData({
              mode: 'connect',
              displayState: 'connectTip',
            })
            this.changeNavigationBarTitle('连接打印机')
            wx.hideLoading()
          }
        } else {
          // 蓝牙不可用，显示连接提示页面
          this.setData({
            mode: 'connect',
            displayState: 'connectTip',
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
          displayState: 'connectTip',
        })
        this.changeNavigationBarTitle('连接打印机')
        wx.hideLoading()
      },
    })
  },

  /**
   * 开始搜寻附近的蓝牙外围设备
   */
  startBluetoothDevicesDiscovery () {
    if (!this.data.bluetooth.available) {
      wx.showToast({
        title: '蓝牙不可用',
        icon: 'none',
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
      fail (res) {
        console.error('startBluetoothDevicesDiscovery fail', res)
        wx.showToast({
          title: '蓝牙搜索不可用',
          icon: 'none',
        })
      },
    })
  },

  /**
   * 处理发现设备
   */
  onBluetoothDeviceFound () {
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
  inArray (arr, key, val) {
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
  confirm () {
    if (!this.data.bluetooth.available) {
      wx.showModal({
        title: '提示',
        content: '蓝牙暂不可用，请检查蓝牙是否开启',
        showCancel: false,
        confirmText: '知道了',
      })
      // 监听蓝牙状态变化
      this.listenBluetoothStateChange()
      return
    }
    console.log(' 蓝牙可用，显示设备列表页面---')
    // 蓝牙可用，显示设备列表页面
    this.setData({
      displayState: 'deviceList',
    })
    
    // 开始搜索设备
    this.startBluetoothDevicesDiscovery()
  },

  /**
   * 连接打印机
   */
  connectPrinter (e) {
    const { deviceId, name } = e.currentTarget.dataset
    
    // 更新设备连接状态为"连接中"
    const devices = this.data.devices.map(device => {
      if (device.deviceId === deviceId) {
        return {
          ...device,
          connecting: true,
          connected: false,
        }
      }
      return device
    })
    
    this.setData({
      devices: devices,
    })
    
    this.createBLEConnection(deviceId, name)
  },

  /**
   * 创建蓝牙连接
   */
  createBLEConnection (deviceId, name, showLoading = false) {
    // 非打印-停止搜寻
    if (this.data.printData){
      wx.stopBluetoothDevicesDiscovery()
    }

    console.log('createBLEConnection deviceId', deviceId)
    if (showLoading){
      // 展示loading
      wx.showLoading({ title: '正在连接中' })
    }
    
    const that = this
    // 连接设备
    wx.createBLEConnection({
      deviceId,
      success: (res) => {
        console.log('createBLEConnection success', res)
        // 保存连接的蓝牙配置
        that.setData({
          'bluetooth.deviceId': deviceId,
          connetPrinter: { name, deviceId },
        })
        // 更新设备连接状态为"未连接"
        const devices = that.data.devices.map(device => {
          if (device.deviceId === deviceId) {
            return {
              ...device,
              connecting: false,
              connected: false,
            }
          }
          return device
        })
        
        that.setData({
          devices: devices,
        })
        wx.setStorage({
          key: 'bluetoothSF',
          data: { name, deviceId },
        })
        // 获取可用服务
        that.getBLEDeviceServices(deviceId)
      },
      fail (res) {
        console.error('createBLEConnection fail', res)
        wx.showToast({
          title: `连接蓝牙失败：${res.errMsg}`,
          icon: 'none',
        })
        
        // 更新设备连接状态为"未连接"
        const devices = that.data.devices.map(device => {
          if (device.deviceId === deviceId) {
            return {
              ...device,
              connecting: false,
              connected: false,
            }
          }
          return device
        })
        
        that.setData({
          devices: devices,
        })
        
        // 连接失败，如果是打印模式，显示连接提示页面
        if (that.data.mode === 'print') {
          that.setData({
            mode: 'connect',
            displayState: 'connectTip',
          })
          that.changeNavigationBarTitle('连接打印机')
        }
      },
      complete (){
        wx.hideLoading()
      },
    })
  },

  /**
   * 获取可用服务
   */
  getBLEDeviceServices (deviceId) {
    // 获取蓝牙设备所有服务
    wx.getBLEDeviceServices({
      deviceId,
      success: (res) => {
        console.log('getBLEDeviceServices success', res)
        for (let i = 0; i < res.services.length; i++) {
          if (res.services[i].isPrimary) {
            // 保存服务UUID
            this.setData({
              'bluetooth.serviceId': res.services[i].uuid,
            })
            // 获取特征值
            this.getBLEDeviceCharacteristics(deviceId, res.services[i].uuid)
            return
          }
        }
      },
      fail (res) {
        console.error('getBLEDeviceServices fail', res)
      },
    })
  },

  /**
   * 获取特征值
   */
  getBLEDeviceCharacteristics (deviceId, serviceId) {
    // 获取服务中所有特征值
    wx.getBLEDeviceCharacteristics({
      deviceId,
      serviceId,
      success: (res) => {
        console.log('getBLEDeviceCharacteristics success', res)
        for (let i = 0; i < res.characteristics.length; i++) {
          let item = res.characteristics[i]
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
              fail (res) {
                console.warn('notifyBLECharacteristicValueChange fail', res)
              },
            })
          }

          if (item.properties.write) {
            // 保存服务的可写特征值
            this.setData({
              'bluetooth.characteristicId': item.uuid,
              'bluetooth.connected': true,
            })
            wx.showToast({
              title: '连接成功',
              icon: 'success',
            })
            
            // 连接成功后处理页面状态
            this.handleConnectionSuccess()
            break
          }
        }
      },
      fail (res) {
        console.error('getBLEDeviceCharacteristics fail', res)
      },
    })
  },

  /**
   * 处理连接成功后的页面状态
   */
  handleConnectionSuccess () {
    // 如果是打印模式，开始打印
    if (this.data.mode === 'print') {
      this.setData({
        displayState: 'print',
      })
      console.log('handleConnectionSuccess---')
      this.startPrint()
    }
    // 如果是连接模式，保持在设备列表页面，等待用户点击确定
  },

  /**
   * 跳转到连接提示页面（打印模式完成状态）
   */
  goToConnectTip () {
    // 保留当前已连接的蓝牙打印机状态
    // 切换到连接模式，显示连接提示页面
    this.setData({
      mode: 'connect',
      displayState: 'connectTip',
    })
    this.changeNavigationBarTitle('连接打印机')
  },

  /**
   * 确定按钮点击事件（设备列表页面）
   */
  confirmPrinter () {
    console.log('确认选择打印机:', this.data.connetPrinter)

    if (!this.data.connetPrinter.deviceId) {
      wx.showToast({
        title: '请先连接蓝牙打印机',
        icon: 'warning',
      })
      return
    }

    if (this.data.pageType === 'printSetting'){
      // 打印机设置页面，提示保存成功
      wx.showToast({
        title: '已保存当前蓝牙配置',
        icon: 'success',
      })
    } else {
      // 打印入口进入，切换到打印模式并开始打印
      this.setData({
        mode: 'print',
        displayState: 'print',
      })
      this.changeNavigationBarTitle('打印')
      this.startPrint()
    }
  },

  /**
   * 开始打印
   */
  startPrint () {
    this.setData({
      printStatus: '打印中',
    })
    console.log('开始打印')
    // 打印逻辑
    this.autoPrint(this.data.printData)
  },
  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload () {
    // 停止搜寻
    wx.stopBluetoothDevicesDiscovery()
    // 移除蓝牙状态监听器
    this.removeBluetoothStateListener()
    // 页面卸载时关闭蓝牙适配器
    wx.closeBluetoothAdapter()
    if (this.data.bluetooth && this.data.bluetooth.deviceId && this.data.bluetooth.available){
      wx.closeBLEConnection({
        deviceId: this.data.bluetooth.deviceId,
        success: (res) => {
          console.log('closeBluetoothAdapter success', res)
        },
        fail: (err) => {
          console.log('closeBluetoothAdapter fail', err)
        },
      })
    }
    // 在打印模式下保持蓝牙连接状态，不清除缓存
  },
  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh () {

  },
  autoPrint (data){
    const processedData = []
    data.forEach(item => {
      // 打印时候需要加一个序列号字段，例如第1/1 1/2 2/2
      if (item.parcelCount > 1) {
        for (let i = 0; i < item.parcelCount; i++) {
          processedData.push({
            ...item,
            serialNumber: `第${i + 1}/${item.parcelCount}件`,
          })
        }
      } else {
        processedData.push(item)
      }
    })
    // data每个item中有个parcelCount字段，需要根据它来组装item的serialNumber数据，并且要重复数据， parcelCount为几，就重复打印几次
    processedData.map(item => {
      // 打印 传入拼装后的CPLP指令
      this.writeBLECharacteristicValue(this.data.printType == 1 ? this.cpcl1(item) : this.cpcl2(item))
    })
  },
  // 寄件标签CPCL生成指令工具方法
  cpcl1 (data) {
    let arr = []
  
    // 控制指令
    arr.push('! 0 200 200 752 1\n')
    // 设置打印页面宽度
    arr.push('PW 560\n')
    arr.push('SETMAG 2 2\n')
    arr.push('SETBOLD 0\n')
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
        arr.push(`T 55 0 ${x} 62 ${servicePointName}\n`)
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
        arr.push(`T 55 0 ${x} 22 ${servicePointName.substr(0, 13)}\n`)
        arr.push(`T 55 0 ${x2} 62 ${servicePointName.substr(13, 13)}\n`)
      }else {
        // 一行
        const servicePointName = data.servicePointName
        const x = isUrgent ? (490 - number * 30) : (550 - number * 30)
        arr.push(`T 55 0 ${x} 62 ${servicePointName}\n`)
      }
    }
    if (data.isUrgent){
      arr.push('BOX 505 58 545 100 1\n')
      arr.push('T 55 0 510 62 急\n')
    }
    arr.push('SETMAG 1 1\n')
    arr.push('SETBOLD 0\n')
    // 线框
    arr.push('BOX 5 114 555 660 2\n')
    // 条形码 运单号(不同物流公司位数不一样)或者流水号(19位) 由于位数不一样 条码起始位置不一样
    if (data.waybillNo){
      arr.push(`B 128 2 1 104 50 130 ${data.waybillNo}\n`)
    }else if (data.registerNo){
      arr.push(`B 128 2 1 104 20 130 ${data.registerNo}\n`)
    }
    arr.push('SETMAG 2 2\n')
    arr.push('SETBOLD 0\n')
    // 物流公司和 运单号/流水号
    if (data.waybillNo){
      arr.push(`T 55 0 105 245 ${data.logisticsCompany}\n`)
      arr.push(`T 55 0 175 245 ${data.waybillNo || data.registerNo}\n`)
    }else if (data.registerNo){
      arr.push(`T 55 0 75 245 ${data.logisticsCompany}\n`)
      arr.push(`T 55 0 155 245 ${data.waybillNo || data.registerNo}\n`)
    }
    // 剩余四份平分 每份高度91 每行文字需要居中  每行距离上边框设四分之一
    arr.push('L 5 290 555 290 2\n')
    // 取件码
    arr.push('T 55 0 25 320 取件码\n')
    arr.push(`T 55 0 135 320 ${data.pickupCode}\n`)
    // 线
    arr.push('L 5 381 555 381 2\n')
    // 姓名
    arr.push('T 55 0 25 410 姓名\n')
    arr.push(`T 55 0 135 410 ${data.senderName || ''}\n`)
    // 线
    arr.push('L 5 472 555 472 2\n')
    // 电话
    arr.push('T 55 0 25 502 电话\n')
    arr.push(`T 55 0 135 502 ${data.senderPhone}\n`)
    // 线
    arr.push('L 5 563 555 563 2\n')
    // 备注需要根据长度来区分字体大小
    arr.push('T 55 0 25 593 备注\n')
    const remark = data.remark
    if(remark.length && remark.length <= 14){
      arr.push(`T 55 0 135 593 ${data.remark}\n`)
    }else if (remark.length && remark.length > 14 && remark.length <= 16){
      arr.push('SETMAG 0 0\n')
      arr.push(`T 8 0 135 600 ${data.remark}\n`)
    }else if (remark.length && remark.length > 16 && remark.length <= 32){
      arr.push('SETMAG 0 0\n')
      // 每行间距30
      arr.push(`T 8 0 135 588 ${data.remark.substr(0, 16)}\n`)
      arr.push(`T 8 0 135 618 ${data.remark.substr(16)}\n`)
    }else if (remark.length && remark.length > 32 && remark.length <= 50){
      arr.push('SETMAG 0 0\n')
      arr.push(`T 8 0 135 575 ${data.remark.substr(0, 16)}\n`)
      arr.push(`T 8 0 135 601 ${data.remark.substr(16, 16)}\n`)
      arr.push(`T 8 0 135 627 ${data.remark.substr(32)}\n`)
    }
    arr.push('SETMAG 1 1\n')
    // 登记流水号和时间
    arr.push('T 24 0 20 680 登记流水号\n')
    arr.push(`T 24 0 150 680 ${data.registerNo}\n`)
    arr.push('T 24 0 20 720 登记日期\n')
    arr.push(`T 24 0 130 720 ${data.createTime}\n`)
    // 备注
    // 设置检测模式为标签
    arr.push('GAP-SENSE\n')
    // 设置打印结束后，并走纸到定位点
    arr.push('FORM\n')
    arr.push('PRINTSF\n')
    // 打印
    arr.push('PRINT\n')
  
    return arr.join('')
  },
  // 到件标签CPCL生成指令工具方法
  cpcl2 (data){
    let arr = []
    console.log('打印数据data', data)
    // 控制指令
    arr.push('! 0 200 200 752 1\n')
    // 设置打印页面宽度
    arr.push('PW 560\n')
    arr.push('SETMAG 2 2\n')
    arr.push('SETBOLD 0\n')
    // 左侧标题
    arr.push('T 55 0 20 62 派送服务点\n')
    // 线框
    arr.push('BOX 5 114 555 660 2\n')
    // 中间服务点名称
    if (data.servicePointName){
      arr.push('SETMAG 2 2\n')
      arr.push('SETBOLD 1\n')
      const number1 = data.servicePointName.length
      if (number1 <= 11){
        // 一行居中
        // 一行
        const x = parseInt( (550 - number1 * 49) / 2 )
        const y = parseInt((542 - 49) / 2 )
        const x1 = 20 + x
        const y1 = 80 + y
        console.log('x1---', x1, y1)
        arr.push(`T 24 0 ${x1} ${y1} ${data.servicePointName}\n`)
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
        arr.push(`T 24 0 ${x1} ${y1} ${data.servicePointName.substr(0, 11)}\n`)
        arr.push(`T 24 0 ${x2} ${y2} ${data.servicePointName.substr(11)}\n`)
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
      arr.push(`T 24 0 ${x1} ${y1} ${data.servicePointName.substr(0, 11)}\n`)
      arr.push(`T 24 0 ${x2} ${y2} ${data.servicePointName.substr(11, 11)}\n`)
      arr.push(`T 24 0 ${x3} ${y3} ${data.servicePointName.substr(22)}\n`)
    }
    // 线
    arr.push('L 5 565 555 565 2\n')
    arr.push('SETMAG 2 2\n')
    arr.push('SETBOLD 0\n')
    // 下方入驿站时间
    arr.push('T 55 0 40 600 入驿站时间\n')
    arr.push(`T 55 0 240 600 ${data.createTime}\n`)
    // 居中驿站名称
    arr.push('SETMAG 1 1\n')
    // 计算驿站名称相对居中位置
    if (data.stationName){
      const number = data.stationName.length
      const xStationName = (550 - number * 25) / 2
      arr.push(`T 24 0 ${xStationName} 680 ${data.stationName}\n`)
    }
    // 设置检测模式为标签
    arr.push('GAP-SENSE\n')
    // 设置打印结束后，并走纸到定位点
    arr.push('FORM\n')
    arr.push('PRINTSF\n')
    // 打印
    arr.push('PRINT\n')
  
    return arr.join('')
  },
  /**
   * 打印
   */
  writeBLECharacteristicValue (cpcl) {
    console.log('writeBLECharacteristicValue bluetooth', this.data.bluetooth)
    console.log('writeBLECharacteristicValue cpcl', `\n${cpcl}`)

    // 是否已连接
    if (!this.data.bluetooth.connected) {
      console.warn('writeBLECharacteristicValue', '设备未连接')
      wx.showToast({
        title: '设备未连接',
        icon: 'none',
      })
      return
    }

    // GBK编码
    const arr = []
    // 遍历CPCL
    for (var i = 0; i < cpcl.length; i++) {
      if (cpcl[i].charCodeAt() < 128) {
        // ASCII 直接取 Unicode 编码
        arr.push(cpcl[i].charCodeAt())
      } else {
        // 其他符号转GBK
        var gbkStr = gbk.encode(cpcl[i])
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
    console.log('writeBLECharacteristicValue cpcl.length', cpcl.length)
    console.log('writeBLECharacteristicValue buffer.byteLength', buffer.byteLength)
    console.log('writeBLECharacteristicValue buffer', buffer)

    // 小程序不会对写入数据包大小做限制，但系统与蓝牙设备会限制蓝牙4.0单次传输的数据大小
    // 超过最大字节数后会发生写入错误，建议每次写入不超过20字节
    // 若单次写入数据过长，iOS 上存在系统不会有任何回调的情况
    let packageSize = 20
    wx.showToast({
      title: '开始发送打印数据',
      icon: 'none',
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
              title: '打印数据发送完成',
              icon: 'success',
            })
            console.log('writeBLECharacteristicValue success', res)
            // 把打印状态改为打印完成
            this.setData({
              printStatus: '打印完成',
            })
          }
        },
        fail (res) {
          console.error('writeBLECharacteristicValue fail', res)
        },
      })
    }
  },
  changeNavigationBarTitle (title){
    wx.setNavigationBarTitle({
      title: title,
    })
  },
})
