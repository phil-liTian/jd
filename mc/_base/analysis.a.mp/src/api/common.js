import request from '@/utils/request'
import BI_config from '@/utils/config'

//筛选条件
export function getFilterOption(data) {
  return request({
    url: '/metadata/filter/condition/option',
    method: 'post',
    data: data,
  })
}

export function getAvailableLabels(params) {
  return request({
    url: `/label/available`,
    method: 'get',
    params,
  })
}

export function getLabelOptionsForGroup(params) {
  return request({
    url: BI_config.localMode == 'panasonic' ? '/label/group/cascading' : `/label/options/group`,
    method: 'get',
    params,
  })
}

export function getLabelMirrorOptionsForGroup(params) {
  return request({
    url: `/label/options/mirror/group`,
    method: 'get',
    params,
  })
}

export function getLabelOptionsForFilter(params) {
  return request({
    url: BI_config.localMode == 'panasonic' ? '/label/value/cascading' : `/label/options/filter`,
    method: 'get',
    params,
  })
}

// 节假日描述
export function getFestival(data) {
  return request({
    url: '/festival/description/summary',
    method: 'get',
    params: data,
  })
}

export function getTagHistoryMirrorDays(labelID) {
  return request({
    url: `/label/mirror/days/success?labelID=${labelID}`,
    method: 'get',
  })
}
export function getNews() {
  return request({
    url: '/home/news',
    method: 'get',
  })
}

export function closingNews(newsID) {
  return request({
    url: '/home/news?newsID=' + newsID,
    method: 'post',
  })
}

//生成短链
export function generateShortUrl() {
  return request({
    url: '/home/shortUrl',
    method: 'post',
    data: { orginUrl: location.href },
  })
}

//获取勋章
export function getMedals() {
  return request({
    url: '/label/medals',
    method: 'get',
  })
}

//获取分群
export function getSegmentDropdown(actor) {
  return request({
    url: '/cdp/segment/dropdown/' + actor,
    method: 'get',
  })
}

//数据面板维保信息
export function getanalysismaintInfo() {
  return request({
    url: '/project/maintInfo/analysis',
    method: 'get',
  })
}

// v3新旧版本切换
export function putProjectAnalysisVersion(data) {
  return request({
    url: '/project/analysis/version',
    method: 'put',
    data: data,
  })
}

// 获取 项目信息
export function getOrCreateProject(mallID) {
  return request({
    url: '/project?mallID=' + mallID,
    method: 'get',
  })
}
//上传Excel打标签文件
export function uploadLabelFile(data) {
  return request({
    url: `/label/upload`,
    method: 'post',
    data: data,
  })
}

//新建分群 cdp
export function postCdpSegment(data) {
  return request({
    url: '/cdp/segment',
    data: data,
  })
}

// 标签值获取
export function postLabelValueList(data) {
  return request({
    url: '/label/value/list',
    data,
  })
}

//保存为标签 cdp
export function postCdpLabelmodel(data) {
  return request({
    url: '/labelmodel',
    data: data,
    method: 'post',
  })
}
//标签分类级联选择器
export function getCategoryCascading(params) {
  return request({
    url: '/label/category/cascading',
    method: 'get',
    params,
  })
}
