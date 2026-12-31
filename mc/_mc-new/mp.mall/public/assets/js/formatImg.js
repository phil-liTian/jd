const $DynamicImagePath = 'https://i1-base.mallcoo.net'

function formatImgUrl(value, width, height, type, quality, folder) {
  if (!value) {
    return ''
  }
  // 如果以 http 开头，说明已是完整地址，无需格式化，直接返回
  if (/^https?:\/\//i.test(value.toString())) {
    return value
  }
  type = type || 0
  quality = quality || 90
  width = width || 100
  height = height || 100

  var _imgUrl = ''
  var arr = value.toString().split('/')
  var folders = arr[arr.length - 1].split('.')
  var _folder = folders[folders.length - 1]

  if (folder === 'png') {
    _folder = 'png'
  } else if (!folder && _folder === 'png') {
    _folder = 'jpg'
  }
  folders.pop()
  arr[arr.length - 1] = folders.join('')

  for (var i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl
    } else {
      _imgUrl = arr[i] + '/' + _imgUrl
    }
  }

  _imgUrl = $DynamicImagePath + '/' + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
  return _imgUrl
}

window.formatImgUrl = formatImgUrl