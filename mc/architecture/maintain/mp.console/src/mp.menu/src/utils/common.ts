/**
 * 格式化图片Url
 * @param value 图片地址
 * @param width 宽度
 * @param height 高度
 * @param type 默认3 =>  0:等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4：以高度为准进行等比缩放
 * @param quality 图片质量（1--100）
 * @param folder 格式(jpg、png),如果格式为“_raw”则取原格式（jpg/png）
 */
export function formatImgUrl(value: number, width: number, height: number, type?: number, quality: number = 100, folder: string = "png") {
  const $DynamicImagePath = process.env.VUE_APP_PIC_ROOT

  type = type || 0
  quality = quality || 90
  width = width || 100
  height = height || 100

  let _imgUrl = ''
  let arr = value && value.toString().split("/") || ['.'];
  let folders = arr[arr.length - 1].split('.')
  let _folder = folders[folders.length - 1]

  if (folder === 'png') {
    _folder = 'png'
  } else if (!folder && _folder === 'png') {
    _folder = 'jpg'
  }
  folders.pop()
  arr[arr.length - 1] = folders.join('')

  for (let i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl
    } else {
      _imgUrl = arr[i] + '/' + _imgUrl
    }
  }

  _imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`
  //   _imgUrl = $DynamicImagePath + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
  return _imgUrl
}

export function _getDome() {
  let domain = document.domain
  if (domain.indexOf('mp') != 0) {
    let len = domain.length
    let start = domain.indexOf('.')
    domain = domain.substr(start, len)
  }
  if (domain.indexOf('.') != 0) {
    domain = '.' + domain
  }
  return domain
}

export function _getCookieVal(): string {
  let val = document.cookie.replace(/(?:(?:^|.*;\s*)_Leisure\s*\=\s*([^;]*).*$)|^.*$/, '$1')
  return val
}

export function _setCookie(name: string, val: any) {
  document.cookie = name + '= ' + val + ';path=/;domain=' + _getDome()
}
export function timeFn(d1: string): number {
  //di作为一个变量传进来
  if (d1 == null) {
    return 0
  }
  let dateBegin: Date = new Date(d1.replace(/-/g, '/')) //将-转化为/，使用new Date
  let dateEnd: Date = new Date() //获取当前时间
  let dateDiff: number = dateEnd.getTime() - dateBegin.getTime() //时间差的毫秒数
  let leave1: number = dateDiff % (24 * 3600 * 1000) //计算天数后剩余的毫秒数
  let leave2: number = leave1 % (3600 * 1000) //计算小时数后剩余的毫秒数
  //计算相差秒数
  //console.log("计算相差秒数" + parseInt(leave2 / 1000));
  let value: any = leave2 / 1000
  let v: number = parseInt(value)
  return v
}

export function clearCookie(callback: () => any) {
  localStorage.clear()
  sessionStorage.clear()
  let keys = document.cookie.match(/[^ =;]+(?=\=)/g)
  let domain = _getDome()
  if (keys) {
    for (let i = keys.length; i--;) {
      document.cookie = keys[i] + '=;path=/;domain=' + domain + ';expires=' + new Date(0).toUTCString()
    }
    if (typeof callback == 'function') {
      callback()
    }
  }
}

export function isNotExternal(menuidentify = '', url: string) {
  return url && url.indexOf(menuidentify) > -1
}

export const TargetOption = { 1: '_self', 2: '_blank' }
