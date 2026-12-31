const common = require('../../../utils/common.js')

Component({
  data: {
    showSplashAd: false,
    countdown: 0,
    imageLoaded: false, // 图片是否加载完成
    adConfig: {
      imageUrl: '',
      clickUrl: '',
      duration: 5, // 默认5秒
      startTime: '',
      endTime: '',
    },
  },
  
  properties: {
    // 广告配置
    config: {
      type: Object,
      value: {},
      observer: function (newVal) {
        if (newVal && Object.keys(newVal).length > 0) {
          this.initSplashAd(newVal)
        }
      },
    },
  },
  
  ready () {
    // 立即显示占位，防止看到页面内容
    this.setData({
      showSplashAd: true,
      countdown: 5,
    })
    this.startCountdown()
    
    // 然后加载开屏广告配置
    this.loadSplashAdConfig()
  },
  
  lifetimes: {
    detached () {
      // 清理定时器
      this.clearCountdownTimer()
    },
  },
  
  methods: {
    /**
     * 显示开屏广告占位
     */
    showPlaceholder () {
      this.setData({
        showSplashAd: true,
        countdown: 5,
      })
      this.startCountdown()
    },

    

    //获取开屏广告配置
    loadSplashAdConfig () {
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/CustomPage/getModulsByName`, {
        MallID: getApp().globalData.mallId,
        templateName: 'BFC 2025年9月定制',
      }, {
        successCallback: (res) => {
          if (res.m !== 1 || common.isNullOrEmpty(res.d?.data)) {
            this.closeSplashAd()
            return
          }

          const result = res.d.data
          const splashAdData = result.filter(item => item.moduleId === 'module5' && item.show)
          
          if (!splashAdData?.length || !splashAdData[0].elementList?.length) {
            this.closeSplashAd()
            return
          }

          const adElement = splashAdData[0].elementList[0]
          if (!adElement) {
            this.closeSplashAd()
            return
          }

          const config = this.parseAdConfig(adElement)
          if (config && config.imageUrl) {
            this.initSplashAd(config)
          } else {
            this.closeSplashAd()
          }
        },
        errorCallback: () => {
          this.closeSplashAd()
        },
      })
    },
    
    /**
     * 解析接口返回的广告配置数据
     */
    parseAdConfig (adData) {
      if (!adData) return null
      
      try {
        const config = {
          imageUrl: '',
          clickUrl: '',
          duration: 5,
          startTime: '',
          endTime: '',
        }
        
        if (adData.property && adData.property.image && adData.property.image.value) {
          config.imageUrl = common.formatImgUrl(adData.property.image.value, 750, 1624, 1, 100)
        }
        if (adData && adData.linkConfig) {
          config.clickUrl = adData.linkConfig.url
        }
        
        if (adData.property && adData.property.times && adData.property.times.value) {
          const times = adData.property.times.value
          if (!isNaN(Number(times))) {
            config.duration = Number(times)
          }
        }
        
        if (adData.property && adData.property.timeline && adData.property.timeline.value) {
          const timeline = this.parseTimeline(adData.property.timeline.value)
          if (timeline) {
            config.startTime = timeline.startTime
            config.endTime = timeline.endTime
          }
        }
        
        return config
      } catch (error) {
        return null
      }
    },
    
    /**
     * 解析时间范围字符串
     * 支持格式：
     * - "2025-09-29 00:00:00~2025-09-30 00:00:00" (波浪号分隔)
     */
    parseTimeline (timeline) {
      if (!timeline) return null
      
      try {
        // 尝试解析波浪号分隔格式 (新增支持)
        if (timeline.includes('~')) {
          const times = timeline.split('~')
          if (times.length >= 2) {
            return {
              startTime: times[0].trim(),
              endTime: times[1].trim(),
            }
          }
        }
      } catch (error) {
        console.error('解析时间范围失败:', error)
        return null
      }
    },
    
    /**
     * 初始化开屏广告
     */
    initSplashAd (config) {
      console.log('开始初始化开屏广告，配置参数:', config)
      
      // 验证配置参数
      if (!this.validateConfig(config)) {
        this.closeSplashAd()
        return
      }
      
      // 检查时间范围
      if (!this.checkTimeRange(config)) {
        this.closeSplashAd()
        return
      }
      
      // 确认有有效配置，立即显示开屏广告
      this.setData({
        adConfig: {
          imageUrl: config.imageUrl || '',
          clickUrl: config.clickUrl || '',
          duration: config.duration,
          startTime: config.startTime || '',
          endTime: config.endTime || '',
        },
        countdown: config.duration,
        showSplashAd: true,
        imageLoaded: true, // 背景图片方案直接设为已加载
      })
      
      // 开始倒计时
      this.startCountdown()
    },
    
    /**
     * 验证配置参数
     */
    validateConfig (config) {
      if (!config || typeof config !== 'object') {
        return false
      }
      
      // 必须有图片地址
      if (!config.imageUrl) {
        console.warn('开屏广告缺少图片地址')
        return false
      }
      
      return true
    },
    
    /**
     * 检查时间范围
     */
    checkTimeRange (config) {
      if (!config.startTime || !config.endTime) {
        return true // 如果没有设置时间范围，则默认显示
      }
      
      const now = new Date()
      const startTime = new Date(config.startTime)
      const endTime = new Date(config.endTime)
      
      // 检查时间格式是否有效
      if (isNaN(startTime.getTime()) || isNaN(endTime.getTime())) {
        console.warn('开屏广告时间格式无效')
        return true // 时间格式无效时默认显示
      }
      
      return now >= startTime && now <= endTime
    },
    
    /**
     * 开始倒计时
     */
    startCountdown () {
      this.clearCountdownTimer() // 清除之前的定时器
      
      this.countdownTimer = setInterval(() => {
        const countdown = this.data.countdown - 1
        
        if (countdown <= 0) {
          this.closeSplashAd()
        } else {
          this.setData({ countdown })
        }
      }, 1000)
    },
    
    /**
     * 清除倒计时定时器
     */
    clearCountdownTimer () {
      if (this.countdownTimer) {
        clearInterval(this.countdownTimer)
        this.countdownTimer = null
      }
    },
    
    /**
     * 关闭开屏广告
     */
    closeSplashAd () {
      this.clearCountdownTimer()
      this.setData({
        showSplashAd: false,
        countdown: 0,
      })
      
      // 触发关闭事件
      this.triggerEvent('close', {
        type: 'manual',
      })
    },
    
    /**
     * 广告点击事件
     */
    onAdClick () {
      const { clickUrl } = this.data.adConfig
      common.goRoutePage(clickUrl, 'navigateTo')
      
      // 点击后关闭广告
      this.closeSplashAd()
    },
    
    
    
    /**
     * 阻止触摸移动（防止背景滚动）
     */
    preventTouchMove () {
      return false
    },
  },
})