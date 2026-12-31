Component({
  /**
   * 组件的属性列表
   */
  properties: {

  },

  /**
   * 组件的初始数据
   */
  data: {
    bluetoothEnabled: true, // 系统蓝牙开关
    locationEnabled: true, // 系统gps开关
    bluetoothAuthorized: 'not determined', // 微信蓝牙开关 authorized / denied / not determined
    locationAuthorized: 'not determined', // 微信gps开关   允许         拒绝       需要授权
    scopeBluetooth: true, // 小程序蓝牙开关
    scopeUserLocation: true, // 小程序GPS开关
    platform: wx.getDeviceInfo().platform, // 系统平台

    // 引导
    iosBluetoothSwiperItems: [
      {
        image: '../check-author/assets/iosBluetooth/1.png',
        title: '开启系统蓝牙功能',
        desc: '进入iPhone控制中心，打开蓝牙开关。',
      },
      {
        image: '../check-author/assets/iosBluetooth/2.png',
        title: '检查微信蓝牙权限',
        desc: '前往“系统设置”>“微信”，确保允许“微信”访问蓝牙的开关处于打开状态。',
      }
    ],
    iosGpsSwiperItems: [
      {
        image: '../check-author/assets/iosGps/1.png',
        title: '开启定位功能',
        desc: '前往“系统设置”>“隐私”>“定位服务”，确保定位服务开关处于打开状态。',
      },
      {
        image: '../check-author/assets/iosGps/2.png',
        title: '检查微信定位权限',
        desc: '前往“系统设置”>“隐私”>“定位服务”>“微信”，将定位授权选为“使用App期间”。',
      },
      {
        image: '../check-author/assets/iosGps/3.png',
        title: '确认小程序定位权限',
        desc: '点击小程序右上方“···”图标，进入“设置”，确认小程序可以访问“位置信息”。',
      }
    ]
    ,
    androidGpsSwiperItems: [
      {
        image: '../check-author/assets/androidGps/1.png',
        title: '开启定位功能',
        desc: '进入手机控制中心，打开“位置信息”开关。',
      },
      {
        image: '../check-author/assets/androidGps/2.png',
        title: '检查微信定位权限',
        desc: '前往“系统设置”>“应用管理”>“微信”>“权限管理”，确保“微信”定位权限处于打开状态。',
      },
      {
        image: '../check-author/assets/androidGps/3.png',
        title: '确认小程序定位权限',
        desc: '点击小程序右上方“···”图标，进入“设置”，确认小程序可以访问“位置信息”。',
      }
    ]
  },

  /**
   * 组件的方法列表
   */
  methods: {
    async checkAuthor() {
      // 系统权限是否开启
      const {
        bluetoothEnabled,
        locationEnabled
      } = wx.getSystemSetting();
      // 微信App权限是否开启
      const { bluetoothAuthorized, locationAuthorized } = wx.getAppAuthorizeSetting()
      // 小程序权限是否开启
      const { authSetting } = await wx.getSetting({
        withSubscriptions: true,
      });

      this.setData({
        bluetoothEnabled,
        locationEnabled,
        bluetoothAuthorized: this.data.platform !== 'android' ? bluetoothAuthorized : 'authorized', 
        locationAuthorized: this.data.platform !== 'android' ? locationAuthorized : 'authorized',
        scopeUserLocation: authSetting['scope.userLocation'],
        scopeBluetooth: authSetting['scope.bluetooth']
      }, () => {
        console.log(this.data)
        this.emitOpen()
      })
    },
    emitOpen() {
      const { bluetoothEnabled, locationEnabled, bluetoothAuthorized, locationAuthorized, scopeBluetooth, scopeUserLocation } = this.data
      if (
        bluetoothEnabled !== false &&
        locationEnabled !== false &&
        bluetoothAuthorized !== "denied" &&
        locationAuthorized !== "denied" &&
        scopeBluetooth !== false &&
        scopeUserLocation !== false
      ) {
        this.triggerEvent("open-author", { state: true })
        if (this.data.checkTimer) {
          clearInterval(this.data.checkTimer)
        }
      } else {
        if (!this.data.checkTimer) {
          this.data.checkTimer = setInterval(() => {
            this.checkAuthor()
          }, 1000)
        }
      }
    },
    async handleClickScope() {
      const { authSetting } = await wx.openSetting()
      this.setData({
        scopeUserLocation: authSetting['scope.userLocation'],
        scopeBluetooth: authSetting['scope.bluetooth']
      }, () => {
        this.emitOpen()
      })
    },
    async handleClickOpenSystemBluetooth() {
      await wx.openSystemBluetoothSetting()
    },
    async handleClickOpenAppAuthorSetting() {
      await wx.openAppAuthorizeSetting()
      // 微信App权限是否开启
      const { bluetoothAuthorized, locationAuthorized } = wx.getAppAuthorizeSetting()
      this.setData({
        bluetoothAuthorized: this.data.platform !== 'android' ? bluetoothAuthorized : 'authorized', 
        locationAuthorized: this.data.platform !== 'android' ? locationAuthorized : 'authorized', 
      }, () => {
        this.emitOpen()
      })
    },
    handleJump() {
      this.triggerEvent("jump", { state: true })
    }
  },
  lifetimes: {
    attached() {
      this.checkAuthor()
    },
    detached() {
      if (this.data.checkTimer) {
        clearInterval(this.data.checkTimer)
      }
    }
  },
  pageLifetimes: {
    show() {
      this.checkAuthor()
    }
  }
})
