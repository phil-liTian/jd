// 使用 import.meta.env 访问 Vite 环境变量
const $DynamicImagePath = '//i1.mallcoo.cn/'

function formatImgUrl(value: string, width: number, height: number, type?: number, quality?: number, folder?: string): string {
  if (!value) {
    return ''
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