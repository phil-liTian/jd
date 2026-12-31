import { useAppStore } from '@/stores/app'
const appStore = useAppStore()

/**
 * 格式化图片Url
 * @param value 图片地址
 * @param width 宽度
 * @param height 高度
 * @param type 0:等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4：以高度为准进行等比缩放
 * @param quality 图片质量（1--100）
 * @param folder 格式(jpg、png),如果格式为“_raw”则取原格式（jpg/png）
 * @param shape 1:正方形(圆形) 2：长方形
 */

function formatImgUrl(value, width, height, type, quality, folder, shape) {
  type = type || 0
  quality = quality || 80
  shape = shape || 1
  if (value === undefined || value === '' || value === null) {
    switch (shape) {
      case 1:
        return 'https://i1.mallcoo.cn/sp_mall/6fx1p73c-ec00-46a2-81b2-b3e892d47ce1.png'
      case 2:
        return 'https://i1.mallcoo.cn/sp_mall/6bx9pa0c-0533-4c1d-bacf-c4bb160ea6b6.png'
      case 3:
        return 'https://i1.mallcoo.cn/sp_mall/63xcpf14-7fae-4116-ab3f-ee37703a2f60.png'
      case 4:
        return 'https://i1.mallcoo.cn/sp_mall/68x0pf99-466f-4d2c-81ac-257c37f878a2.png'
    }
  } //转成https

  // 处理图片开头是undefined的情况
  if (value.startsWith('undefined')) {
    value = value.substring(9)
  }

  if (value.startsWith('//')) {
    value = 'https:' + value
    return value
  }

  //如果原来就是图片链接
  if (value.startsWith('https')) {
    return value
  }

  if (value.startsWith('http')) {
    return 'https' + value.substring(4)
  }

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
  const len = folders.join('').split('-')[0].length
  arr[arr.length - 1] = folders.join('')

  for (let i = arr.length - 1; i >= 0; i--) {
    if ((len === 2 && i >= arr.length - 4) || (len === 8 && i >= arr.length - 1)) {
      _imgUrl = arr[i] + _imgUrl
    } else {
      _imgUrl = arr[i] + '/' + _imgUrl
    }
  }

  _imgUrl = appStore.envConfig.img + '/' + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
  return _imgUrl
}

export { formatImgUrl }
