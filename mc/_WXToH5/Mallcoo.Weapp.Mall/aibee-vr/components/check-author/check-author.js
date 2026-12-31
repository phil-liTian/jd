const deviceInfo = wx.getDeviceInfo();
console.log("deviceInfo.system,", deviceInfo.system, deviceInfo.brand, deviceInfo)

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    showJump: {
      type: Boolean,
      value: true
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    bluetoothEnabled: true, // 系统蓝牙开关
    locationEnabled: true, // 系统gps开关
    bluetoothAuthorized: 'not determined', // 微信蓝牙开关 authorized / denied / not determined
    locationAuthorized: 'not determined', // 微信gps开关   允许         拒绝       需要授权
    locationReducedAccuracy: false, // 微信的精准定位开关 false 表示精准定位
    scopeBluetooth: true, // 小程序蓝牙开关
    scopeUserLocation: true, // 小程序GPS开关
    platform: deviceInfo.platform, // 系统平台
    brand: deviceInfo.brand, // 设备品牌
    isHuawei: deviceInfo.brand.toUpperCase() === 'HUAWEI', // 是否华为手机
    isXiaomi: deviceInfo.brand.toUpperCase() === 'XIAOMI', // 是否是小米手机
    isAndroid12Plus: deviceInfo.platform === 'android' && parseInt(deviceInfo.system.split(' ')[1]) >= 12, // 是否是安卓12及以上系统

    // 引导
    iosBluetoothSwiperItems: [
      {
        image: 'https://robot-vr-public.cdn.bcebos.com/navigation_images/0bad506be4d412e47bd54a188fcf87a0.png',
        title: '开启系统蓝牙功能',
        desc: '进入iPhone控制中心，打开蓝牙开关。',
      },
      {
        image: 'https://robot-vr-public.cdn.bcebos.com/navigation_images/28ed942def414c40c489feb51fac0757.png',
        title: '检查微信蓝牙权限',
        desc: '前往“系统设置”>“微信”，确保允许“微信”访问蓝牙的开关处于打开状态。',
      }
    ],
    iosGpsSwiperItems: [
      {
        image: 'https://robot-vr-public.cdn.bcebos.com/navigation_images/2d0aa082b3e9611c02d0dd71b7e1a4b6.png',
        title: '开启定位功能',
        desc: '前往“系统设置”>“隐私”>“定位服务”，确保定位服务开关处于打开状态。',
      },
      {
        image: 'https://robot-vr-public.cdn.bcebos.com/navigation_images/e202a32919510f42b4c0ab55fab17c4d.png',
        title: '检查微信定位权限',
        desc: '前往“系统设置”>“隐私”>“定位服务”>“微信”，将定位授权选为“使用App期间”。',
      },
      {
        image: 'https://robot-vr-public.cdn.bcebos.com/navigation_images/c6a42446571374efced1a3c594a19ab8.png',
        title: '确认小程序定位权限',
        desc: '点击小程序右上方“···”图标，进入“设置”，确认小程序可以访问“位置信息”。',
      }
    ],
    androidGpsSwiperItems: [
      {
        image: 'https://robot-vr-public.cdn.bcebos.com/navigation_images/65bb09a6f343170e146dda23070f74b2.png',
        title: '开启定位功能',
        desc: '进入手机控制中心，打开“位置信息”开关。',
      },
      {
        image: 'https://robot-vr-public.cdn.bcebos.com/navigation_images/f84c77ab58f349ff790dee1e54c17866.png',
        title: '检查微信定位权限',
        desc: '前往“系统设置”>“应用管理”>“微信”>“权限管理”，确保“微信”定位权限处于打开状态。',
      },
      {
        image: 'https://robot-vr-public.cdn.bcebos.com/navigation_images/5e839e0aa5c115ec16f3584accec22c7.png',
        title: '确认小程序定位权限',
        desc: '点击小程序右上方“···”图标，进入“设置”，确认小程序可以访问“位置信息”。',
      }
    ],
    xiaomiBluetoothSwiperItems: [
      {
        image: 'https://robot-vr-public.bj.bcebos.com/v1/static_resource/andr_bt_1%20%281%29.png',
        title: '开启系统蓝牙功能',
        desc: '进入手机控制中心，打开“蓝牙”开关。',
      },
      {
        image: 'https://robot-vr-public.bj.bcebos.com/v1/static_resource/andr_bt_2%20%281%29.png',
        title: '检查微信蓝牙权限',
        desc: '前往"系统设置">"蓝牙",确保"微信"蓝牙开关处于打开状态。',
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
      const { bluetoothAuthorized, locationAuthorized, locationReducedAccuracy } = wx.getAppAuthorizeSetting()
      // 小程序权限是否开启
      const { authSetting } = await wx.getSetting({
        withSubscriptions: true,
      });
      this.setData({
        bluetoothEnabled,
        locationEnabled,
        locationReducedAccuracy,
        bluetoothAuthorized: !this.data.isHuawei && !this.data.isAndroid12Plus ? bluetoothAuthorized : 'authorized',
        locationAuthorized: !this.data.isHuawei ? locationAuthorized : 'authorized',
        scopeUserLocation: authSetting['scope.userLocation'],
        scopeBluetooth: authSetting['scope.bluetooth']
      }, () => {
        console.log(this.data)
        this.emitOpen()
      })
    },
    emitOpen() {
      const { bluetoothEnabled, locationEnabled, bluetoothAuthorized, locationAuthorized, scopeBluetooth, scopeUserLocation, locationReducedAccuracy } = this.data
      if (
        bluetoothEnabled !== false &&
        locationEnabled !== false &&
        bluetoothAuthorized !== "denied" &&
        locationAuthorized !== "denied" &&
        locationReducedAccuracy !== true &&
        scopeBluetooth !== false &&
        scopeUserLocation !== false
      ) {
        this.triggerEvent("openAuthor", { state: true })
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
      const { bluetoothAuthorized, locationAuthorized, locationReducedAccuracy } = wx.getAppAuthorizeSetting()
      this.setData({
        bluetoothAuthorized: !this.data.isHuawei && !this.data.isAndroid12Plus ? bluetoothAuthorized : 'authorized', 
        locationAuthorized: !this.data.isHuawei ? locationAuthorized : 'authorized', 
        locationReducedAccuracy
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