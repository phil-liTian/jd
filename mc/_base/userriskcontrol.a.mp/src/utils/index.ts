export function parseTime(time: Record<string, () => number> | string | number, cFormat: string): string {
  if (arguments.length === 0) {
    return ''
  }
  const format = cFormat || '{y}-{m}-{d} {h}:{i}:{s}'
  let date
  if (typeof time === 'object') {
    date = time
  } else {
    if (typeof time === 'string' && /^[0-9]+$/.test(time)) {
      time = parseInt(time)
    }
    if (typeof time === 'number' && time.toString().length === 10) {
      time = time * 1000
    }
    date = new Date(time)
  }

  interface TimeContext {
    [propName: string]: number
  }
  const formatObj: TimeContext = {
    y: date.getFullYear(),
    m: date.getMonth() + 1,
    d: date.getDate(),
    h: date.getHours(),
    i: date.getMinutes(),
    s: date.getSeconds(),
    a: date.getDay(),
  }
  const time_str = format.replace(/{([ymdhisa])+}/g, (result, key) => {
    const value = formatObj[key]
    // Note: getDay() returns 0 on Sunday
    if (key === 'a') {
      return ['日', '一', '二', '三', '四', '五', '六'][value]
    }
    return value.toString().padStart(2, '0')
  })
  return time_str
}

interface paramsInfo {
  [propName: string]: string
}

export const downLoadFile = ({ blobData = '', fileName = '', fileType = 'xlsx' }) => {
  let fileFullName = ''
  let type = ''
  if(fileType === 'xlsx') {
    fileFullName = `${fileName}.xlsx`
    type = 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet;charset=UTF-8'
  } else if (fileType === 'text') {
    fileFullName = `${fileName}.txt`
    type = 'text/plain;charset=UTF-8'
  }
  const blob = new Blob([blobData], {
    type,
  })
  if ('download' in document.createElement('a')) {
    const elink = document.createElement('a')
    elink.download = fileFullName
    elink.style.display = 'none'
    elink.target = '_blank'
    elink.href = window.URL.createObjectURL(blob)
    document.body.appendChild(elink)
    elink.click()
    elink.remove()
  }
}

export function param2Obj(url: string): paramsInfo {
  const search = url.split('?')[1]
  if (!search) {
    return {}
  }
  return JSON.parse('{"' + decodeURIComponent(search).replace(/"/g, '\\"').replace(/&/g, '","').replace(/=/g, '":"').replace(/\+/g, ' ') + '"}')
}

export function flatten(arr: any) {
  let result: any = []
  for (let i = 0; i < arr.length; i++) {
    if (Array.isArray(arr[i])) {
      result = result.concat(flatten(arr[i]))
    } else {
      result.push(arr[i])
    }
  }
  return result
}

export function flattenRouter(data: any) {
  const childrenData = data.map((item: any) => {
    item.children.forEach((item1: any) => (item1.path = item.path + '/' + item1.path))
    return item.children
  })
  return flatten(childrenData)
}

export { uploadSuccess, formatImgUrl, parseFilePath, uploadFile, uploadImg } from './img'
