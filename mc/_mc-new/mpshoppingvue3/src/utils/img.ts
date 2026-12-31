import config from '@/utils/config'
import { UpLoad, UpFile } from '@/api/upload'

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
export function formatImgUrl(value, width, height, type, quality, folder, shape) {
  
  if(value?.includes(config.pic)){
    return value
  }
  const $DynamicImagePath = config.pic
  type = type || 0
  quality = quality || 90
  width = width || 100
  height = height || 100
  shape = shape || 1

  if (value === undefined || value === "" || value === null) {
    switch (shape) {
      case 1:
        return "https://i1.mallcoo.cn/sp_mall/6fx1p73c-ec00-46a2-81b2-b3e892d47ce1.png"
      case 2:
        return "https://i1.mallcoo.cn/sp_mall/6bx9pa0c-0533-4c1d-bacf-c4bb160ea6b6.png"
      case 3:
        return "https://i1.mallcoo.cn/sp_mall/63xcpf14-7fae-4116-ab3f-ee37703a2f60.png"
      case 4:
        return "https://i1.mallcoo.cn/sp_mall/68x0pf99-466f-4d2c-81ac-257c37f878a2.png"
    }
  } //转成https

  let _imgUrl = ""
  const arr = value.toString().split("/")
  const folders = arr[arr.length - 1].split(".")
  let _folder = folders[folders.length - 1]

  if (folder === "png") {
    _folder = "png"
  } else if (!folder && _folder === "png") {
    _folder = "jpg"
  }
  folders.pop()
  arr[arr.length - 1] = folders.join("")

  for (let i = arr.length - 1; i >= 0; i--) {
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
export function formatVideoUrl(value) {
  
  if(value?.includes(config.video)){
    return value
  }
  const $DynamicImagePath = config.video
 
  let _imgUrl = ""
  const arr = value.toString().split("/")
  const folders = arr[arr.length - 1].split(".")
  let _folder = folders[folders.length - 1]

  folders.pop()
  arr[arr.length - 1] = folders.join("")

  for (let i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl
    } else {
      _imgUrl = arr[i] + "/" + _imgUrl
    }
  }

  _imgUrl = `${$DynamicImagePath}/medias/${_imgUrl}.${_folder}`
  return _imgUrl
}
// 上传图片回调
export function uploadSuccess(obj: any, opts: any, opts1?: any): Promise<any> {
  return new Promise(async (resolve, reject) => {
    if (opts) {
      const valid = await validImg(obj.file, opts)
      if (valid !== true) {
        reject(valid)
        return
      }
    }
    const folder = opts1?.folder || 'sp_mall'
    const upLoadFileType = opts1?.type || '1'
    const param = new FormData()
    param.append('file', obj.file)
    param.append('folder', folder)
    param.append('UpLoadFileType', upLoadFileType)
    try {
      const res = await UpLoad(param)
      let file: any = parseFilePath(res.filePath, folder)
      file.fullPath = res.fullPath
      resolve(file)
    } catch (err) {
      reject(err)
    }
  })
}

interface FileOption {
  isValid: boolean
  size: number
  unit: string
}

export function uploadImg(obj: any, opts: FileOption): Promise<any> {
  return new Promise((resolve, reject) => {
    let vres = ''
    if (opts.isValid) {
      vres = validFile(obj, opts)
    }
    if (vres) {
      reject(vres)
      return
    }
    const param = new FormData()
    param.append('file', obj)
    param.append('folder', 'sp_liteapp')
    try {
      const res = UpLoad(param)
      resolve(res)
    } catch (err) {
      reject(err)
    }
  })
}

export function uploadFile(obj: any): Promise<any> {
  return new Promise(async (resolve, reject) => {
    const formData = new FormData()
    formData.append('file', obj.file)
    formData.append('folder', 'sp_mall')
    formData.append('UpLoadFileType', '1')
    try {
      const res = await UpFile(formData)
      resolve(res)
    } catch (err) {
      reject(err)
    }
  })
}

export function validFile(file: FileInfo, option: FileOption): string {
  let isSize = false
  let textCon = ''
  const unit = option.unit || 'm'
  const size = option.size || 1
  if (!/.txt$/.test(file.name)) {
    textCon = '上传文件需是txt文档'
    return textCon
  }
  switch (unit) {
    case 'm':
      isSize = file.size / 1024 / 1024 > size
      if (isSize) {
        textCon = `上传文件的大小不能超过 ${size}M!`
      }
      break
    case 'kb':
      isSize = file.size / 1024 > size
      if (isSize) {
        textCon = `上传文件的大小不能超过 ${size}kb`
      }
      break
  }

  return textCon
}

interface FileInfo {
  uid: number
  lastModified: number
  lastModifiedDate: Date
  name: string
  size: number
  type: string
  webkitRelativePath: string
  [prop: string]: unknown
}
export function validImg(file: FileInfo, option = { size: 1, type: '', width: 0, height: 0, minWidth: 0, minHeight: 0 }): Promise<any> {
  return new Promise(function (resolve) {
    const isDefautType = file.type.match(/jpg|jpeg|png|gif/)
    const isLtSize = file.size / 1024 / 1024 > option.size
    // 默认支持 png/jpg
    if (!isDefautType) {
      resolve('上传图片的格式只能是 JPG或PNG 格式!')
    }
    if (option.type) {
      if (!file.type.includes(option.type)) {
        resolve(`上传图片的格式只能是 ${option.type} 格式!`)
      }
    }
    if (isLtSize) {
      resolve(`上传图片的大小不能超过 ${option.size}M!`)
    }

    const _URL = window.URL || window.webkitURL
    const img = new Image()
    img.onload = function () {
      // 同时存在宽、最小宽时，最小宽度优先级更高
      if (option.minWidth && img.width <= option.minWidth) {
        resolve(`上传的图片宽度不低于${option.minWidth}`)
      } else if (option.width && img.width != option.width) {
        resolve(`上传的图片宽度必须是${option.width}`)
      }
      if (option.minHeight && img.height <= option.minHeight) {
        resolve(`上传的图片高度不低于${option.minHeight}`)
      } else if (option.height && img.height != option.height) {
        resolve(`上传的图片高度必须是${option.height}`)
      }
      resolve(true)
    }
    img.src = _URL.createObjectURL(file)
  })
}

