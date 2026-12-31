function formatImgUrl(value, width, height, type, quality, folder, shape) {
  let $DynamicImagePath = Menu.$SiteDomain_MP
  type = type || 0
  quality = quality || 90
  width = width || 100
  height = height || 100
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

  _imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`
  //   _imgUrl = $DynamicImagePath + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
  return _imgUrl
}