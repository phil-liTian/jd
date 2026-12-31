import request from '@/utils/request'
export function parklist(data) {
  return request({
    url: 'park/parklist',
    data: data,
  })
}

export function parkmap(data) {
  return request({
    url: 'park/parkmap',
    data: data,
  })
}

export function allparklist(data) {
  return request({
    url: 'park/allparklist',
    data: data,
  })
}

export function getpark(data) {
  return request({
    url: 'park/parkinfo',
    data: data,
  })
}

export function addpark(data) {
  return request({
    url: 'park/addpark',
    data: data,
  })
}

export function delpark(data) {
  data.Status = -1
  return request({
    url: 'park/status',
    data: data,
  })
}

export function wymalllist(data) {
  return request({
    url: 'park/wymalllist',
    data: data,
  })
}

export function downloadcenter(data) {
  return request({
    url: 'park/downloadcenter',
    data: data
  })
}

//下载
export function exportdownload(action, data) {
  return request({
    url: 'park/' + action + 'download',
    data: data
  })
}
