// 模拟微信小程序环境的全局对象
global.App = function(config) {
  console.log('Mock App called with:', config);
  return config;
};

global.Page = function(config) {
  console.log('Mock Page called with:', config);
  return config;
};

global.Component = function(config) {
  console.log('Mock Component called with:', config);
  return config;
};

global.wx = {
  // 存储相关
  setStorageSync: function(key, data) {
    console.log('Mock wx.setStorageSync:', key, data);
  },
  getStorageSync: function(key) {
    console.log('Mock wx.getStorageSync:', key);
    return null;
  },
  
  // 网络相关
  request: function(options) {
    console.log('Mock wx.request:', options);
    if (options.success) {
      options.success({
        data: {},
        statusCode: 200
      });
    }
    return {};
  },
  
  // 系统信息
  getSystemInfo: function(options) {
    console.log('Mock wx.getSystemInfo:', options);
    if (options.success) {
      options.success({
        brand: 'iPhone',
        model: 'iPhone 12',
        platform: 'ios',
        system: 'iOS 14.0',
        screenWidth: 375,
        screenHeight: 812,
        SDKVersion: '2.19.0',
        version: '7.0.0'
      });
    }
  },
  
  getNetworkType: function(options) {
    console.log('Mock wx.getNetworkType:', options);
    if (options.success) {
      options.success({
        networkType: 'wifi'
      });
    }
  },
  
  getLaunchOptionsSync: function() {
    console.log('Mock wx.getLaunchOptionsSync');
    return {
      scene: 1001,
      path: 'pages/index/index',
      query: {}
    };
  },
  
  getAccountInfoSync: function() {
    console.log('Mock wx.getAccountInfoSync');
    return {
      miniProgram: {
        appId: 'mock-app-id',
        envVersion: 'develop',
        version: '1.0.0'
      }
    };
  },
  
  // 生命周期
  onAppShow: function(callback) {
    console.log('Mock wx.onAppShow registered');
  },
  onAppHide: function(callback) {
    console.log('Mock wx.onAppHide registered');
  },
  
  // 登录
  login: function(options) {
    console.log('Mock wx.login:', options);
    if (options.success) {
      options.success({
        code: 'mock-code-12345'
      });
    }
  },
  
  // 导航栏
  setNavigationBarTitle: function(options) {
    console.log('Mock wx.setNavigationBarTitle:', options);
  }
};

// 模拟 getCurrentPages 函数
global.getCurrentPages = function() {
  return [{
    route: 'pages/index/index',
    options: {},
    sensors_mp_url_query: ''
  }];
};

// 模拟 __wxConfig
global.__wxConfig = {
  global: {
    window: {
      navigationBarTitleText: 'Mock App'
    }
  },
  page: {
    'pages/index/index': {
      window: {
        navigationBarTitleText: 'Mock Page'
      }
    }
  }
};

// 模拟 __wxAppCode__
global.__wxAppCode__ = {
  'pages/index/index.json': {
    navigationBarTitleText: 'Mock Page Title'
  }
};

console.log('WeChat environment mocked successfully!');