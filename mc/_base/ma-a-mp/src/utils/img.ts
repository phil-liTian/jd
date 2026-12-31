import config from '@/utils/config'

/**
 * 格式化图片Url
 * @param value 图片地址
 * @param width 宽度
 * @param height 高度
 * @param type 默认3 =>  0:等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4：以高度为准进行等比缩放
 * @param quality 图片质量（1--100）
 * @param folder 格式(jpg、png),如果格式为“_raw”则取原格式（jpg/png）
 * @param shape 1:正方形(圆形) 2：长方形
 */
function formatImgUrl(value, width, height, type, quality, folder, shape) {
  let $DynamicImagePath = config.pic
  type = type || 0
  quality = quality || 90
  width = width || 100
  height = height || 100
  shape = shape || 1

  if (value === undefined || value === "" || value === null) {
    switch (shape) {
      case 1:
        return `${config.pic}/sp_mall/6fx1p73c-ec00-46a2-81b2-b3e892d47ce1.png`
      case 2:
        return `${config.pic}/sp_mall/6bx9pa0c-0533-4c1d-bacf-c4bb160ea6b6.png`
      case 3:
        return `${config.pic}/sp_mall/63xcpf14-7fae-4116-ab3f-ee37703a2f60.png`
      case 4:
        return `${config.pic}/sp_mall/68x0pf99-466f-4d2c-81ac-257c37f878a2.png`
    }
  } //转成https

  var _imgUrl = ""
  var arr = value.toString().split("/")
  var folders = arr[arr.length - 1].split(".")
  var _folder = folders[folders.length - 1]

  if (folder === "png") {
    _folder = "png"
  } else if (!folder && _folder === "png") {
    _folder = "jpg"
  }
  folders.pop()
  arr[arr.length - 1] = folders.join("")

  for (var i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl
    } else {
      _imgUrl = arr[i] + "/" + _imgUrl
    }
  }

  _imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`
  //   _imgUrl = $DynamicImagePath + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
  return _imgUrl
}

export default {
  formatImgUrl
}
