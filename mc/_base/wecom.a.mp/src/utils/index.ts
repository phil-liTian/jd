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
export function param2Obj(url: string): paramsInfo {
  const search = url.split('?')[1]
  if (!search) {
    return {}
  }
  return JSON.parse('{"' + decodeURIComponent(search).replace(/"/g, '\\"').replace(/&/g, '","').replace(/=/g, '":"').replace(/\+/g, ' ') + '"}')
}

export const nullToStr = function (data: any) {
  for (const x in data) {
    if (data[x] === null) {
      // 如果是null 把直接内容转为 ‘’
      data[x] = ''
    } else {
      if (Array.isArray(data[x])) {
        // 是数组遍历数组 递归继续处理
        data[x] = data[x].map((z: any) => {
          return nullToStr(z)
        })
      }
      if (typeof data[x] === 'object') {
        // 是json 递归继续处理
        data[x] = nullToStr(data[x])
      }
    }
  }
  return data
}

export const dateFormat = function (date: any, format: any) {
  if (!(date instanceof Date)) {
    date = date.replace(/-/g, '/').replace('T', ' ')
    date = new Date(date)
  }

  const o: any = {
    'y+': date.getYear() + 1,
    //year
    'M+': date.getMonth() + 1,
    //month
    'd+': date.getDate(),
    //day
    'H+': date.getHours(),
    //hour
    'm+': date.getMinutes(),
    //minute
    's+': date.getSeconds(),
    //second
    'q+': Math.floor((date.getMonth() + 3) / 3),
    //quarter
    S: date.getMilliseconds(), //millisecond
  }
  if (/(y+)/.test(format)) {
    format = format.replace(RegExp.$1, (date.getFullYear() + '').substr(4 - RegExp.$1.length))
  }

  for (const k in o) {
    if (new RegExp('(' + k + ')').test(format)) {
      format = format.replace(RegExp.$1, RegExp.$1.length === 1 ? o[k] : ('00' + o[k]).substr(('' + o[k]).length))
    }
  }

  return format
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

export { uploadSuccess, formatImgUrl, parseFilePath, uploadFile, uploadImg } from './img'
export { reloadKey } from './keys'
