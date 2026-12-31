import sensors from '../lib/sensorsdata.esm.js'
const config = require('../config/sensors')
const regions = require('./regions')
const eventStore = require('./event-store')
let initialized = false

function init() {
  if (initialized) return
  if (!/^https:\/\/[^\s]+$/.test(config.serverUrl)) {
    throw new Error('请配置神策 HTTPS 接收地址 serverUrl')
  }
  initialized = true

  // SDK 的 send 通知代表已生成事件，并不代表服务端已收到。
  sensors.events.add({
    on(name, payload) {
      if (name === 'send') eventStore.push(payload, '已交给 SDK')
    }
  })

  sensors.init({
    name: 'sensors',
    server_url: config.serverUrl,
    show_log: config.showLog,
    batch_send: true,
    storage_store_key: 'sensors_demo_identity_v1',
    storage_prepare_data_key: 'sensors_demo_pending_v1',
    autoTrack: {
      appLaunch: true,
      appShow: true,
      appHide: true,
      pageShow: true,
      pageShare: true,
      mpClick: true,
      mpFavorite: true,
      pageLeave: true
    },
    autotrack_exclude_page: config.autotrack_exclude_page,
    // 先由 SDK 更新页面来源，再执行页面自己的 onShow（含手动浏览上报）。
    autoTrackIsFirst: { pageShow: true },
    // SDK 1.20.5 的 onshow 回调接管自动浏览发送，显式执行配置中的排除规则。
    onshow(sdk, path, page) {
      const excluded = config.autotrack_exclude_page.pageShow || []
      const route = String(path || '').replace(/^\//, '').split('?')[0]
      const skip = excluded.some(value => String(value).replace(/^\//, '').split('?')[0] === route)
      if (config.showLog) {
        console.info('[神策页面采集]', JSON.stringify({ route, excluded, automaticView: !skip }))
      }
      if (skip) return
      const properties = {
        $url_path: path,
        $url_query: page.sensors_mp_url_query || ''
      }
      sdk._.setPageRefData(properties)
      sdk.autoTrackCustom.trackCustom('pageShow', properties, '$MPViewScreen')
    },
    preset_events: {
      collect_element(event) {
        const dataset = event.currentTarget && event.currentTarget.dataset || {}
        const regionId = event.event_prop && event.event_prop.$element_id || dataset.regionId
        const region = regionId && regions.resolve(regionId)
        return !region || region.enabled
      }
    }
  })
  sensors.registerApp({
    app_name: config.appName,
    mall_id: config.mallId,
    app_id: config.appId,
    data_source: 'mock'
  })
  if (config.userId) {
    sensors.login(config.userId)
  }
}

// SDK 在业务方法返回之后采集点击，所以这里只补充 event_prop，不手动调用 track。
function annotate(event, extra) {
  const dataset = event.currentTarget && event.currentTarget.dataset || {}
  const region = regions.resolve(dataset.regionId)
  event.event_prop = Object.assign({}, event.event_prop || {}, {
    $element_id: region ? region.id : dataset.regionId || 'page_actions',
    $element_eventname: region ? region.name : dataset.regionName || '页面操作',
    page_ref_id: dataset.itemId || '',
    page_ref_name: dataset.content || '',
    item_position: Number(dataset.position) > 0 ? Number(dataset.position) : 0,
    business_type: dataset.businessType || dataset.itemId || ''
  }, extra || {})
}

// 非点击交互（如 swiper 切换、元素曝光）无法由全埋点自动采集，使用自定义上报。
function track(eventName, properties) {
  sensors.track(eventName, properties)
}

// 用于已排除自动浏览采集的页面；由页面 onShow 调用。
function trackPageView(properties) {
  sensors.track('$MPViewScreen', properties)
}

module.exports = { init, annotate, track, trackPageView }

