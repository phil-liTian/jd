import request from '@/utils/request'

//获取分群列表 cdp
export function postCdpSegmentList(data) {
  return request({
    url: '/cdp/segment/list',
    method: 'post',
    data,
  })
}
//新建分群 cdp
export function postCdpSegment(data) {
  return request({
    url: '/cdp/segment',
    data: data,
  })
}

//更新分群 cdp
export function putCdpSegment(data) {
  return request({
    url: '/cdp/segment',
    method: 'put',
    data: data,
  })
}

//获取分群详情 cdp
export function getCdpSegmentDetail(id) {
  return request({
    url: '/cdp/segment/' + id,
    method: 'get',
  })
}
//更新 cdp
export function postCdpSegmentQueue(id) {
  return request({
    url: '/cdp/segment/queue/' + id,
    method: 'post',
  })
}

//删除分群 cdp
export function deleteCdpSegment(id) {
  return request({
    url: '/cdp/segment/' + id,
    method: 'delete',
  })
}

//获取分群历史数据 cdp
export function postCdpSegmentMirrorList(data) {
  return request({
    url: '/cdp/segment/mirror/list',
    method: 'post',
    data,
  })
}

// 画像
// 画像 - 列表
export function postCdpInsightList(data) {
  return request({
    url: '/insight/list',
    method: 'post',
    data,
  })
}
// 画像 - 删除
export function deleteCdpInsight(id) {
  return request({
    url: '/insight/' + id,
    method: 'delete',
  })
}
// 画像 - 详情
export function getCdpInsight(id) {
  return request({
    url: '/insight/' + id,
    method: 'get',
  })
}
// 画像 - 卡片列表
export function getCdpInsightBookmarks(id) {
  return request({
    url: '/insight/bookmarks/' + id,
    method: 'get',
  })
}
export function postCdpInsight(data) {
  return request({
    url: '/insight',
    method: 'post',
    data,
  })
}
// 画像 - 操作模式 C=新增｜U=更新｜D=删除
// 更新时只传输变动的部分 卡片都没变化时，bookmarks 传空数组
export function putCdpInsight(data) {
  return request({
    url: '/insight',
    method: 'put',
    data,
  })
}

// 画像 - 圈定群体
export function postCdpInsightSelection(data) {
  return request({
    url: '/insight/selection',
    method: 'post',
    data,
  })
}

// 模板
export function getCdpInsightTemplate() {
  return request({
    url: '/insight/template',
    method: 'get',
  })
}
// 模板卡片
export function getCdpInsightTemplateBookmarks(params) {
  return request({
    url: '/insight/template/bookmark',
    method: 'get',
    params,
  })
}
