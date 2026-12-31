import axios from 'axios'
import store from '@/store/index'

// 页面埋点执行方法
export function trackView({ sid = 0, mrk = '', st_rid = '', st_title = '', sceneSource = '', appName = '' }) {
  const currP = getCurrentPages()[getCurrentPages().length - 1]
  const os = store.getters.systemInfo
  const params = {
    mid: store.getters.mid,
    sid,
    csrc: store.state.base.csrc,
    src: store.state.base.src,
    psrc: store.state.base.psrc,
    mrk,
    uuid: store.getters.uuid,
    uid: store.getters.uid,
    _r: st_rid, //具体某个（活动、商户等）ID
    _rt: st_title, //具体某个（活动、商户等）名称
    _pv: os.system, //手机系统版本
    _pm: os.model, //手机型号
    browser: '', //客户端浏览器信息
    ss: sceneSource, //渠道sceneSource(广点通1、朋友圈2、)
    an: appName, // 渠道AppName (广点通A广告)
    type: 1, //标识类型 默认静态标识 1静态标识 2动态标识
    sc: store.getters.scene, // 场景值
    path: currP.$page.fullPath.split('?')[0], // 页面路径
  }
  axios({
    url: store.state.base.envConfig.baseURL + 'api/track/api/trackpageview',
    params,
    method: 'get',
  })
}

// 动作埋点执行方法
export function trackAction(eventArg) {
  const mrk = eventArg.eventarg
  const _iu = eventArg.iconurl || ''
  const _in = eventArg.iconname || ''
  // const _r = eventArg.refid || ''
  // const _rt = eventArg.reftit || ''
  // 从当前页面data选项中获取Sa公共统计数据
  const currP = getCurrentPages()[getCurrentPages().length - 1]
  const { sid = 0, mrk: cmrk, id: _r, tit: _rt, sceneSource = '', appName = '' } = currP.data.Sa
  const os = store.getters.systemInfo
  const params = {
    mid: store.getters.mid,
    sid,
    csrc: store.state.base.csrc,
    src: store.state.base.src,
    psrc: store.state.base.psrc,
    mrk,
    cmrk,
    uuid: store.getters.uuid,
    uid: store.getters.uid,
    _iu, // 触发元素的目标地址
    _in, // 触发元素的名称
    _r, //具体某个（活动、商户等）ID
    _rt, //具体某个（活动、商户等）名称
    _a: 0,
    _pv: os.system, //手机系统版本
    _pm: os.model, //手机型号
    browser: '', //客户端浏览器信息
    ss: sceneSource, //渠道sceneSource(广点通1、朋友圈2、)
    an: appName, // 渠道AppName (广点通A广告)
    type: eventArg.ua_type || 1, //标识类型 默认静态标识 1静态标识 2动态标识
  }
  axios({
    url: store.state.base.envConfig.baseURL + 'api/track/api/trackEvent',
    params,
    method: 'get',
  })
}
