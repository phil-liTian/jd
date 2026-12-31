// 使用 import.meta.env 访问 Vite 环境变量
const $DynamicImagePath = '//i1-base.mallcoo.net'

function formatImgUrl(value, width, height, type, quality, folder) {
  if (!value) {
    return ''
  }
  const _value = value.toString()
  if (_value.indexOf('http') === 0 || _value.indexOf('//') === 0) {
    return value
  }
  type = type || 0
  quality = quality || 90
  width = width || 100
  height = height || 100

  let _imgUrl = ''
  const arr = value.toString().split('/')
  const folders = arr[arr.length - 1].split('.')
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

window.formatImgUrl = formatImgUrl