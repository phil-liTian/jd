import commonBehavior from '../commonBehavior.js'
import { getWeatherInfo } from '../../apis/common.js'
import { getWeatherIcon } from './weatherIcons.js'
Component({
  behaviors: [commonBehavior],
  properties: {

  },
  data: {
    weatherData: null,
    weatherIcon: '',
  },
  ready() {
    this.initWeatherWithLocation();
  },
  methods: {
    // 初始化天气
    async initWeatherWithLocation() {
      const location = await this.getLocation();
      const hasLocation = location && location.lat && location.lng;
      const mallId = getApp().globalData.mallId;
      const params = {
        MallId: mallId,
        adCode: hasLocation ? '' : '420100',
        loc: hasLocation
          ? { lat: location.lat, lng: location.lng, speed: 0 }
          : {}
      }; // 如果没拿到经纬度默认使用武汉数据加载
      await this.loadWeatherData(params);
    },

    // 获取微信地理位置
    getLocation() {
      return new Promise((resolve, reject) => {
        wx.getLocation({
          type: 'gcj02',
          success: (res) => {
            resolve({
              lat: res.latitude,
              lng: res.longitude,
              speed: res.speed || 0
            });
          },
          fail: (err) => {
            console.error('get location failed:', err);
            resolve(null);
          }
        });
      });
    },

    // 加载天气数据
    async loadWeatherData(params) {
      try {
        const res = await getWeatherInfo(params, { notShowError: true });
        if (res && res.d.data && res.m == 1) {
          // 获取天气图标
          const weatherIcon = getWeatherIcon(res.d.data.text);
          this.setData({
            weatherData: res.d.data,
            weatherIcon: weatherIcon
          });
        }
      } catch (err) {
        console.error('getWeatherInfo error:', err);
      }
    },
  },
})
