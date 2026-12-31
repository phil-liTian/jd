import { UpLoad, UpFile } from '@/api/upload'

interface ImgContext {
  path: string
  prev: string
}
/**
 * 图片格式
 * @param path 上传接口返回的文件源路径
 * @param folder 文件目录
 */
export function parseFilePath(path: string, folder: string): ImgContext {
  if (path == null) {
    path = ''
  }
  if (folder) {
    return {
      path: `${folder}/${path}`,
      prev: `${config.pic}/${folder}/${path.replace(/\//g, '')}`,
    }
  } else {
    return {
      path: `${path}`,
      prev: `${config.pic}/sp_mall/${path.replace('sp_mall', '').replace(/\//g, '')}`,
    }
  }
}

/**
 * 格式化图片Url
 * @param value 图片地址
 * @param width 宽度
 * @param height 高度
 * @param type 默认3 =>  0:等比缩放；1：裁剪；2：补白；3：以宽度为准进行等比缩放；4：以高度为准进行等比缩放
 * @param quality 图片质量（1--100）
 * @param folder 格式(jpg、png),如果格式为“_raw”则取原格式（jpg/png）
 */
export function formatImgUrl(value: number, width: number | string, height: number | string, type?: number, quality?: number, folder?: string): string {
  if (!value) {
    return ''
  }
  const $DynamicImagePath = config.pic
  type = type || 0
  quality = quality || 90
  width = width || 100
  height = height || 100

  let _imgUrl = ''
  const arr = value.toString().split('/')
  const folders = arr[arr.length - 1].split('.')
  let _folder = folders[folders.length - 1]

  if (folder === 'jpg' || (!folder && _folder === 'png')) {
    _folder = 'jpg'
  }
  if (folder === 'png') {
    _folder = 'png'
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

// 视频文件验证接口
export interface VideoOption {
  size?: number // 文件大小限制（MB）
  duration?: number // 视频时长限制（秒）
  width?: number // 视频宽度
  height?: number // 视频高度
  formats?: string[] // 支持的视频格式
}

// 视频文件信息接口
interface VideoFileInfo extends FileInfo {
  duration?: number
  videoWidth?: number
  videoHeight?: number
}

/**
 * 验证视频文件
 * @param file 视频文件
 * @param option 验证选项
 */
export function validVideo(file: VideoFileInfo, option: VideoOption = {}): Promise<string | boolean> {
  return new Promise((resolve) => {
    const {
      size = 50, // 默认50MB
      duration = 300, // 默认5分钟
      width,
      height,
      formats = ['mp4', 'avi', 'mov', 'wmv', 'flv', 'webm']
    } = option

    // 检查文件格式
    const fileExtension = file.name.split('.').pop()?.toLowerCase()
    if (!fileExtension || !formats.includes(fileExtension)) {
      resolve(`支持的视频格式：${formats.join(', ')}`)
      return
    }

    // 检查文件大小
    const isLtSize = file.size / 1024 / 1024 > size
    if (isLtSize) {
      resolve(`视频文件大小不能超过 ${size}MB`)
      return
    }

    // 创建视频元素来获取视频信息
    const video = document.createElement('video')
    video.preload = 'metadata'
    
    video.onloadedmetadata = function() {
      // 检查视频时长
      if (duration && video.duration > duration) {
        resolve(`视频时长不能超过 ${duration} 秒`)
        return
      }

      // 检查视频尺寸
      if (width && video.videoWidth !== width) {
        resolve(`视频宽度必须是 ${width}px，当前宽度：${video.videoWidth}px`)
        return
      }

      if (height && video.videoHeight !== height) {
        resolve(`视频高度必须是 ${height}px，当前高度：${video.videoHeight}px`)
        return
      }

      // 所有验证通过
      resolve(true)
    }

    video.onerror = function() {
      resolve('视频文件损坏或格式不支持')
    }

    // 创建对象URL
    const _URL = window.URL || window.webkitURL
    video.src = _URL.createObjectURL(file)
  })
}

/**
 * 上传视频文件
 * @param obj 上传对象
 * @param opts 验证选项
 * @param opts1 上传选项
 */
export function uploadVideo(obj: { file: File }, opts?: VideoOption, opts1?: { folder?: string; type?: string }): Promise<{ path: string; prev: string; fullPath: string }> {
  return new Promise((resolve, reject) => {
    const uploadProcess = async () => {
      if (opts) {
        const valid = await validVideo(obj.file, opts)
        if (valid !== true) {
          reject(valid)
          return
        }
      }
      
      const folder = opts1?.folder || 'sp_mall'
      const upLoadFileType = opts1?.type || '2' // 视频文件类型为2
      const param = new FormData()
      param.append('file', obj.file)
      param.append('folder', folder)
      param.append('UpLoadFileType', upLoadFileType)
      
      try {
        const res = await UpLoad(param)
        const file: { path: string; prev: string; fullPath?: string } = parseFilePath(res.filePath, folder)
        file.fullPath = res.fullPath
        resolve(file)
      } catch (err) {
        reject(err)
      }
    }
    
    uploadProcess()
  })
}

/**
 * 获取视频缩略图
 * @param file 视频文件
 * @param time 截取时间点（秒）
 */
export function getVideoThumbnail(file: File, time: number = 1): Promise<string> {
  return new Promise((resolve, reject) => {
    const video = document.createElement('video')
    const canvas = document.createElement('canvas')
    const ctx = canvas.getContext('2d')
    
    video.onloadedmetadata = function() {
      canvas.width = video.videoWidth
      canvas.height = video.videoHeight
      video.currentTime = Math.min(time, video.duration)
    }
    
    video.onseeked = function() {
      if (ctx) {
        ctx.drawImage(video, 0, 0, canvas.width, canvas.height)
        const thumbnail = canvas.toDataURL('image/jpeg', 0.8)
        resolve(thumbnail)
      } else {
        reject('无法创建canvas上下文')
      }
    }
    
    video.onerror = function() {
      reject('视频加载失败')
    }
    
    const _URL = window.URL || window.webkitURL
    video.src = _URL.createObjectURL(file)
  })
}
