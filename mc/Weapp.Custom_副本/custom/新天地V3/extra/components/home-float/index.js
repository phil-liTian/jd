// 侧边浮标项（停车/积分/客服），数据由配置中心 floatList 驱动；支持上下拖动
import { getHomeConfig } from '../../apis/config'
import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'

// 屏幕信息（模块级计算，避免首次渲染闪烁）
const _sysInfo = wx.getWindowInfo ? wx.getWindowInfo() : wx.getSystemInfoSync()
const _screenHeight = _sysInfo.windowHeight
const _rpxToPx = _sysInfo.windowWidth / 750
const _initTopPx = Math.round(360 * _rpxToPx)
const _storageKey = 'home-float-top-xtv3'
const _dragThreshold = 5 // 拖动判定阈值（px），低于此值视为点击

Component({
  behaviors: [commonBehavior],
  data: {
    items: [],
    topPx: _initTopPx,
  },
  lifetimes: {
    attached () {
      this._initPosition()
      this._initFloatList()
    },
  },
  methods: {
    // 读取持久化位置 & 初始化拖动状态
    _initPosition () {
      const saved = wx.getStorageSync(_storageKey)
      if (typeof saved === 'number' && saved > 0) {
        this.setData({ topPx: saved })
      }
      this._touchStartY = 0
      this._startTop = this.data.topPx
      this._moveDistance = 0
      this._isDragging = false
      this._floatHeight = 0
      this._maxTop = _screenHeight - 100
    },

    _initFloatList () {
      getHomeConfig()
        .then(cfg => {
          const list = (cfg && cfg.floatList) || []
          if (!Array.isArray(list) || list.length === 0) return
          const items = list
            .filter(it => it && it.icon && it.label)
            .map(it => ({
              label: it.label,
              icon: it.icon,
              link: (it.link && it.link.Url) || null,
            }))

          if (items.length > 0) {
            this.setData({ items }, () => {
              this._updateMaxTop()
            })
          }
        })
        .catch(err => {
          // 读取失败：不渲染浮标，不报错、不白屏
          console.warn('[home-float] floatList 读取失败', err)
        })
    },

    // 查询浮标实际高度，更新可拖动下限
    _updateMaxTop () {
      this.createSelectorQuery()
        .in(this)
        .select('.float-wrap')
        .boundingClientRect(rect => {
          if (rect && rect.height) {
            this._floatHeight = rect.height
            // 底部留 20px 安全距离，防止拖到屏幕外
            this._maxTop = _screenHeight - rect.height - 20
          }
        })
        .exec()
    },

    // ── 拖动事件 ──

    onFloatTouchStart (e) {
      if (!e.touches || !e.touches.length) return
      const { clientY } = e.touches[0]
      this._touchStartY = clientY
      this._startTop = this.data.topPx
      this._moveDistance = 0
      this._isDragging = false
    },

    onFloatTouchMove (e) {
      if (!e.touches || !e.touches.length) return
      const { clientY } = e.touches[0]
      const deltaY = clientY - this._touchStartY
      this._moveDistance = Math.abs(deltaY)
      if (this._moveDistance > _dragThreshold) {
        this._isDragging = true
      }
      if (!this._isDragging) return

      let newTop = this._startTop + deltaY
      const maxTop = this._maxTop || (_screenHeight - 100)
      // 限制在屏幕可视范围内
      newTop = Math.max(0, Math.min(newTop, maxTop))
      this.setData({ topPx: newTop })
    },

    onFloatTouchEnd () {
      if (this._isDragging) {
        // 持久化位置，下次进入保持
        wx.setStorageSync(_storageKey, this.data.topPx)
      }
    },

    // ── 点击跳转 ──

    // 重写 tapProxy：拖动位移超过阈值时不触发埋点与跳转，避免拖动误报
    tapProxy (e) {
      if (this._moveDistance > _dragThreshold) return
      if (e.currentTarget.dataset && e.currentTarget.dataset.eventarg) {
        try {
          common.saAddEventArg(e.currentTarget.dataset)
        } catch (ex) {
          console.log(ex)
        }
      }
      const tap = e.currentTarget.dataset.tap || 'gotoPage'
      if (typeof this[tap] === 'function') {
        this[tap].call(this, e)
      }
    },

    // 重写 gotoPage，支持 #photo 触发拨打电话
    gotoPage (e) {
      const { url } = e.currentTarget.dataset
      if (!url) return

      // url 包含 #photo 时触发微信拨打电话
      if (url.indexOf('#photo') !== -1) {
        const phoneNumber = url.replace('#photo', '').replace(/[^0-9]/g, '')
        if (phoneNumber) {
          wx.makePhoneCall({ phoneNumber })
        }
        return
      }

      // 普通链接走基座路由跳转
      const { type, routeType, routetype } = e.currentTarget.dataset
      common.goRoutePage(url, type || routetype || routeType || 'navigateTo', false, this.needAuth)
    },
  },
})
