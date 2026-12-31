import { buildMapUrl, decodeMapOptions } from '../../../extra/extraUtils/yunjingMap'
import { getShopPOI } from '../../../extra/apis/yunjingMap'
import { initMapPlugin, restoreMapScene } from './plugin'

Page({
  data: {
    navigationBarHeight: 44,
    message: '',
  },

  onLoad (options) {
    this._disposed = false
    this.setData({ navigationBarHeight: (Number(getApp().globalData.statusBarHeight) || 0) + 44 })
    try {
      this.mapOptions = decodeMapOptions(options)
    } catch (error) {
      this.showMapError(error, '地图链接参数错误')
      return
    }
  },

  onReady () {
    return this.openMap()
  },

  onShow () {
    if (this._disposed) return
    // 指南 2.2/2.3：查看详情时插件地图已销毁，返回中转页后交回现场快照并重新打开。
    if (this._hostDetailOpened) {
      if (this._openingHostDetail) return
      this._hostDetailOpened = false
      this._hostDetailUrl = ''
      this.leftForPlugin = false
      this.opened = false
      return this.openMap({ restoreScene: true })
    }
    // 插件先退出再通知宿主打开详情，给跨事件循环的回调留出处理时间。
    if (!this.leftForPlugin) return
    this.leftForPlugin = false
    this.opened = false
    this._returnTimer = setTimeout(() => {
      this._returnTimer = null
      if (!this._disposed && !this._hostDetailUrl && !this._hostDetailOpened) this.goBack()
    }, 300)
  },

  onHide () {
    if (this._navigatingPlugin || this.opened) this.leftForPlugin = true
  },

  onUnload () {
    this.clearReturnTimer()
    this._disposed = true
  },

  clearReturnTimer () {
    if (this._returnTimer) clearTimeout(this._returnTimer)
    this._returnTimer = null
  },

  async openMap ({ restoreScene = false } = {}) {
    if (this._disposed || this._leaving || this.opening || !this.mapOptions) return
    this.opening = true
    this.setData({ message: '' })
    // 指南 2.3：快照仅当次详情返回时消费；主动进入地图不回放历史现场。
    const scene = restoreScene ? this._pendingScene : null
    this._pendingScene = null
    try {
      const options = { ...this.mapOptions }
      if (options.shopId && options.shopId !== '0') {
        options.endIds = await getShopPOI(options.shopId)
        if (this._disposed) return
        options.shareType = options.shareType || 2
        // 点位已由接口解析，不再查找本地店铺或设施映射。
        ;['shopId', 'blockId', 'floorId', 'facility'].forEach(key => { delete options[key] })
      }
      const url = buildMapUrl(options)
      // 跳转前注册宿主详情跳转能力。
      this._hostDetailOpened = false
      this._hostDetailUrl = ''
      initMapPlugin((url, scene, action) => this.handleHostNavigate(url, scene, action))
      this._navigatingPlugin = true
      this.opened = false
      // 导航前清空错误，正常打开及返回时中转页不展示内容。
      this.setData({ message: '' }, () => {
        if (this._disposed || this._leaving) return
        // 交回快照必须在 navigateTo 插件页之前；失败时回退为普通打开，不阻断返回地图。
        if (scene) restoreMapScene(scene)
        wx.navigateTo({
          url,
          success: () => {
            if (this._disposed || this._leaving || this._hostDetailOpened) return
            this.opened = true
          },
          fail: error => {
            this.leftForPlugin = false
            console.warn('[yunjingMap] 打开失败', error)
            this.showMapError(error, '地图暂时无法打开')
          },
          complete: () => {
            this.opening = false
            this._navigatingPlugin = false
          },
        })
      })
    } catch (error) {
      this.opening = false
      this._navigatingPlugin = false
      if (this._disposed) return
      console.warn('[yunjingMap] 初始化失败', error)
      this.showMapError(error, '地图初始化失败')
    }
  },

  handleHostNavigate (url, scene, action) {
    // 插件已退出，保留中转页供详情返回时重新打开地图。
    if (this._disposed || this._leaving || this._hostDetailOpened) return
    this.clearReturnTimer()
    if (action === 'home') {
      this._pendingScene = null
      this._hostDetailUrl = ''
      this.leftForPlugin = false
      this.opened = false
      this._leaving = true
      wx.reLaunch({
        url: '/views/home/index_c/index',
        fail: error => {
          if (this._disposed) return
          this._leaving = false
          this.showMapError(error, '首页暂时无法打开')
        },
      })
      return
    }
    this._hostDetailUrl = url
    // 指南 2.3：现场快照只放页面实例内存，不序列化写 Storage，不跨启动保存。
    this._pendingScene = scene || null
    this.leftForPlugin = false
    this.opened = false
    this.openHostDetail()
  },

  openHostDetail () {
    if (this._disposed || this._leaving || !this._hostDetailUrl || this._hostDetailOpened) return
    this._hostDetailOpened = true
    this._openingHostDetail = true
    wx.navigateTo({
      url: this._hostDetailUrl,
      success: () => {
        this._openingHostDetail = false
      },
      fail: error => {
        this._openingHostDetail = false
        this._hostDetailOpened = false
        if (!this._disposed) this.showMapError(error, '详情暂时无法打开')
        console.warn('[yunjingMap] 打开宿主详情失败', error)
      },
    })
  },

  showMapError (error, fallback) {
    this.setData({ message: error && (error.errMsg || error.message) || fallback })
  },

  goBack () {
    if (this._disposed || this._leaving || this._hostDetailOpened) return
    this.clearReturnTimer()
    this._leaving = true
    const fail = error => {
      if (this._disposed) return
      this._leaving = false
      this.showMapError(error, '返回失败')
    }
    if (getCurrentPages().length > 1) wx.navigateBack({ fail })
    else wx.reLaunch({ url: '/views/home/index_c/index', fail })
  },
})
