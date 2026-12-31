import request from '@/utils/request'

// 模糊匹配
export function getFilterOption() {
  return request({
    url: '/dataset/filter/condition/option',
    method: 'post',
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
    url: `/label/options/group`,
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
    url: `/label/options/filter`,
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

export function getNews(data) {
  return request({
    url: '/home/news',
    method: 'get',
    params: data,
  })
}

export function closingNews(newsID) {
  return request({
    url: '/home/news?newsID=' + newsID,
    method: 'post',
  })
}

export function getTagHistoryMirrorDays(labelID) {
  return request({
    url: `/label/mirror/days/success?labelID=${labelID}`,
    method: 'get',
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
