import siteCommon from '../config/site'
import validate from './validate'
import storage from './storage'
import util from './util'
import axios from './request'
import store from '@/store/index'
import makeThumb from '../extra_library/makeThumb'
import appNative from './appNative'
import { ensureScope } from '../app/permissionGuard'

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

  _imgUrl = store.state.base.envConfig.img + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
  return _imgUrl
}

//修改项目里所有的图片，防止富文本编辑的图片超出页面宽度（新版不需处理，该函数可废弃）
function formatRichText(html) {
  if (validate.isNullOrEmpty(html)) {
    return html
  }
  const newContent = '<div class="xheditorReset">' + html + '</div>'
  return newContent
}

//用户头像
function getAvatar(avatar, w, h) {
  if (validate.isNullOrEmpty(avatar)) {
    avatar = 'mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png'
  }
  return formatImgUrl(avatar, w, h)
}

//点击图片放大
function imgPreview(e) {
  const { index, picdata, type, pickey } = e.currentTarget.dataset
  const imgArr = []

  if (Number(type) === 1) {
    //图片链接不是对象数组
    for (let i = 0, len = picdata.length; i < len; i++) {
      imgArr.push(picdata[i])
    }
  } else {
    //图片链接是对象数组
    for (let i = 0, len = picdata.length; i < len; i++) {
      if (validate.isNullOrEmpty(pickey)) {
        for (const key in picdata[i]) {
          imgArr.push(picdata[i][key])
        }
      } else {
        imgArr.push(picdata[i][pickey])
      }
    }
  }

  uni.previewImage({
    current: imgArr[index],
    urls: imgArr,
  })
}

const img_folder = 'sp_mall' //根目录
// const fileName = ''; //文件名（带扩展名）
// const folder = ''; //根目录
// const data = '';  //base64数据
// const option = '';  //配置
// const IsWaterMark = '';  //是否打水印
// const WaterMarkType= '';  //水印类型

// 图片上传 base64 转 url
async function uploadBase64(fileName, folder, data, option, IsWaterMark, WaterMarkType) {
  fileName = fileName || ''
  folder = folder || ''
  IsWaterMark = IsWaterMark || ''
  WaterMarkType = WaterMarkType || ''
  option = option || {}

  const _option = {
    successCallback: option.successCallback,
    errorCallback: option.errorCallback,
    showLoadingFun: option.showLoadingFun,
    hideLoadingFun: option.hideLoadingFun,
  }

  let res = await axios({
    url: 'a/upload3/UpLoad/UpLoadBase64',
    data: `fileName=${fileName}&baseFolder=&folder=${folder}&IsWaterMark=${IsWaterMark}&WaterMarkType=${WaterMarkType}&data=${encodeURIComponent(data)}&authType=1`,
    headers: {
      'content-type': 'application/x-www-form-urlencoded',
      accept: '*/*',
      SSOCookie: `${siteCommon.Cookie_TokenName}=${encodeURIComponent(storage.getCookie(siteCommon.Cookie_TokenName))}`,
    },
    dataType: 'text',
  })

  if (res != null) {
    if (typeof res === 'string') {
      res = JSON.parse(res)
    }
    if (res.err === '') {
      if (typeof _option.successCallback === 'function') {
        _option.successCallback(res)
      }
    } else {
      if (typeof _option.errorCallback === 'function') {
        _option.errorCallback(res)
      }
    }
  } else {
    if (res.err === '') {
      res.err = '图片数据提交异常,请重试'
    }
    if (typeof _option.errorCallback === 'function') {
      _option.errorCallback(res)
    }
  }
}

//含px字符串转rpx
function formatPxToRpx(str) {
  const arr = str.split('font-size:')

  for (let i = 0; i < arr.length; i++) {
    if (i !== 0) {
      const pxNum = arr[i].substring(0, arr[i].indexOf('px'))

      if (!isNaN(pxNum)) {
        const rpxNum = pxNum * 2
        str = str.replace('font-size:' + pxNum + 'px;', 'font-size:' + rpxNum + 'rpx;')
      }
    }
  }
  return str
}

function getKB(kb) {
  return kb * 1024
}

function getImageFileType(filepath) {
  const lastIndex = filepath.lastIndexOf('.')

  if (lastIndex !== -1) {
    let fileType = filepath.substring(lastIndex).toLowerCase().replace('.', '')
    if (fileType === 'jpg') fileType = 'jpeg'
    return fileType
  } else {
    return 'png'
  }
}

// 转base64,传微信地址
function setWxImageToBase64Url(tempFilePath) {
  if (uni.getFileSystemManager) {
    const fileType = getImageFileType(tempFilePath)
    return `data:image/${fileType};base64,${uni.getFileSystemManager().readFileSync(tempFilePath, 'base64')}`
  } else {
    util.showToast('图片base64转换错误')
    return ''
  }
}

// 图片压缩，传微信地址
function getCompressWxImage(file) {
  return new Promise((resolve) => {
    let qlt = 0
    let compress = true
    if (file.size <= getKB(100)) {
      // 小于等于100kb不处理
      compress = false
    } else if (file.size <= getKB(400)) {
      qlt = 50
    } else if (file.size <= getKB(1024)) {
      qlt = 30
    } else if (file.size <= getKB(10 * 1024)) {
      qlt = 20
    } else {
      qlt = 10
    }
    if (compress) {
      uni.compressImage({
        src: file.path,
        quality: qlt,
        success: (res) => {
          resolve(res.tempFilePath)
        },
        fail: () => {
          resolve('')
        },
      })
    } else {
      resolve(file.path)
    }
  })
}

// 图片检测，传upload全地址
function checkImageFit(imgUrl) {
  let needCheck = false

  // #ifdef MP-WEIXIN
  needCheck = true // 图片检测接口目前仅支持微信小程序
  // #endif

  return new Promise(async (resolve, reject) => {
    if (needCheck) {
      const res = await axios({
        url: `${process.env.VUE_APP_API_LITEAPP}/SecCheck/ImgSecCheck`,
        data: {
          MallID: store.getters.mid,
          AppId: store.getters.appId,
          imageUrl: imgUrl,
        },
      })
      if (res.m != null) {
        if (res.m === 1) {
          resolve()
        } else {
          const err = validate.isNullOrEmpty(res.e) ? '上传的图片涉嫌违规请编辑后重试' : res.e
          util.showToast(err)
          reject(err)
        }
      } else {
        const err = validate.isNullOrEmpty(res.e) ? '图片上传失败' : res.e
        util.showToast(err)
        reject(err)
      }
    } else {
      resolve()
    }
  })
}

/** 将base64转换为文件对象
 *  @param {String} base64 base64字符串
 * result {Object} 返回blob文件对象
 * */
function convertBase64ToBlob(base64) {
  const base64Arr = base64.split(',')
  let imgtype = ''
  let base64String = ''
  if (base64Arr.length > 1) {
    //如果是图片base64，去掉头信息
    base64String = base64Arr[1]
    imgtype = base64Arr[0].substring(base64Arr[0].indexOf(':') + 1, base64Arr[0].indexOf(';'))
  }
  // 将base64解码
  const bytes = atob(base64String)
  const bytesCode = new ArrayBuffer(bytes.length)
  // 转换为类型化数组
  const byteArray = new Uint8Array(bytesCode)

  // 将base64转换为ascii码
  for (let i = 0; i < bytes.length; i++) {
    byteArray[i] = bytes.charCodeAt(i)
  }

  // 生成Blob对象（文件对象）
  let result = new Blob([bytesCode], { type: imgtype })
  result = Object.assign(result, {
    path: URL.createObjectURL(result),
    lastModified: new Date().getTime(),
    lastModifiedDate: new Date(),
    webkitRelativePath: '',
  })
  return result
}

/** 压缩图片
 * @param {Object} file 上传对象files[0]
 * @param {Object} options 压缩设置对象
 * @param {Function} callback 回调函数
 * @result {Object} 返回blob文件对象
 * */
function compressImg(file, options) {
  return new Promise((resolve) => {
    const reader = new FileReader()
    reader.readAsDataURL(file)
    reader.onload = function (evt) {
      let base64 = evt.target.result
      const base64Arr = base64.split(',')
      let imgtype = ''
      if (base64Arr.length > 1) {
        imgtype = base64Arr[0].substring(base64Arr[0].indexOf(':') + 1, base64Arr[0].indexOf(';'))
      }
      const img = new Image()
      img.src = base64
      img.onload = function () {
        const canvas = document.createElement('canvas')
        const ctx = canvas.getContext('2d')
        canvas.setAttribute('width', this.width)
        canvas.setAttribute('height', this.height)
        // 将图片画入canvas
        ctx.drawImage(this, 0, 0, this.width, this.height)

        // png透明背景补白
        const imageData = ctx.getImageData(0, 0, canvas.width, canvas.height)
        for (var i = 0; i < imageData.data.length; i += 4) {
          // 当该像素是透明的，则设置成白色
          if (imageData.data[i + 3] === 0) {
            imageData.data[i] = 255
            imageData.data[i + 1] = 255
            imageData.data[i + 2] = 255
            imageData.data[i + 3] = 255
          }
        }
        ctx.putImageData(imageData, 0, 0)

        // 压缩到指定体积以下（M）
        if (options.size) {
          const scale = 0.9
          ;(function f(scale) {
            if (base64.length / 1024 / 1024 > options.size && scale > 0) {
              base64 = canvas.toDataURL(imgtype, scale)
              if (scale <= 0.1) {
                scale = (scale * 100 - 0.02 * 100) / 100
              } else {
                scale = (scale * 100 - 0.1 * 100) / 100
              }
              f(scale)
            } else {
              resolve(convertBase64ToBlob(base64))
            }
          })(scale)
        } else if (options.scale) {
          // 按比率压缩
          base64 = canvas.toDataURL(imgtype, options.scale)
          resolve(convertBase64ToBlob(base64))
        }
      }
      img.onerror = function () {
        resolve('')
      }
    }
  })
}

function blobToDataURL(fileBlob, callback) {
  const reader = new FileReader()
  reader.readAsDataURL(fileBlob)
  reader.onload = function (evt) {
    const base64Str = evt.target.result
    callback(base64Str)
  }
  reader.onerror = function () {
    callback('')
  }
}

// 图片上传的原始地址转base64
function imgFilePathToBase64({ canvasId = '', path = '', width = '', height = '', success = (res) => {}, fail = () => {} }, _this) {
  // #ifdef H5
  makeThumb({
    file: path,
    width: width || 1000,
    height: height || 1000,
    success: (base64) => {
      success(base64)
    },
    fail: () => {
      fail()
    },
  })
  // #endif

  // #ifdef MP-WEIXIN
  const base64 = setWxImageToBase64Url(path)
  if (base64) {
    success(base64)
  } else {
    fail()
  }
  // #endif

  // #ifdef MP-ALIPAY
  uni.getImageInfo({
    src: path,
    success: (res) => {
      const ctx = uni.createCanvasContext(canvasId)
      //需要动态更新canvas标签的高宽度
      _this.canvasWidth = res.width / 1.8
      _this.canvasHeight = res.height / 1.8
      ctx.drawImage(path, 0, 0, _this.canvasWidth, _this.canvasHeight)
      ctx.draw(false, async () => {
        try {
          const base64 = await ctx.toDataURL({
            width: _this.canvasWidth,
            height: _this.canvasHeight,
            quality: 1,
          })
          success(base64)
        } catch (e) {
          fail()
        }
      })
    },
  })
  // #endif
}

// 上传图片，传微信地址
function getUploadImageData({ canvasId = '', path = '', filename = null, folder = img_folder, width = '', height = '' }, _this) {
  return new Promise((resolve, reject) => {
    imgFilePathToBase64(
      {
        canvasId,
        path,
        width,
        height,
        success: (result) => {
          uploadBase64(filename, folder, result, {
            successCallback: (res) => {
              if (res.err === '') {
                resolve(res)
              } else {
                const error = res.err || res.errMsg || ''
                util.showToast(error)
                reject(error)
              }
            },
            errorCallback: (res) => {
              const error = res.err || res.errMsg || ''
              util.showToast(error)
              reject(error)
            },
          })
        },
        fail: () => {
          util.showToast('图片转换异常，请重新选择')
        },
      },
      _this
    )
  })
}

// 获取小程序太阳码
function getMiniCode(miniurl, appId = store.getters.appId, mallId = store.getters.mid) {
  const codeUrl = `${process.env.VUE_APP_API_LITEAPP}/WxMiniAppCode/GetWxaShortCode?appId=${appId}&path=${encodeURIComponent(miniurl)}&mallId=${mallId}`
  return codeUrl
}

//blob链接下载数据并且转换成base64
function blobUrlToBase64(blob, callback) {
  const promise = urlToFile(blob)
  Promise.all([promise])
    .then((res) => {
      blobToDataURL(res[0], callback)
    })
    .catch(function (e) {})
}

//根据blob链接下载数据data
function urlToFile(url) {
  return new Promise((resolve, reject) => {
    var xhr = new XMLHttpRequest()
    xhr.open('GET', url, true)
    xhr.responseType = 'blob'
    xhr.onload = function () {
      resolve(this.response)
    }
    xhr.onerror = reject
    xhr.send()
  })
}

// 识别一维码或二维码
function scanCode({ scanType = ['barCode', 'qrCode'], success = (res) => {}, fail = (res) => {} }) {
  // #ifdef H5
  if (store.getters.isInsideWallet) {
    // eslint-disable-next-line no-undef
    upsdk.pluginReady(() => {
      // eslint-disable-next-line no-undef
      upsdk.scanQRCode({
        scanType,
        success: (result) => {
          success(result)
        },
        fail: (err) => {
          fail(err)
        },
      })
    })
  } else if (store.getters.isInsideWechat || store.getters.isWxMPH5) {
    jWeixin.scanQRCode({
      needResult: 1,
      scanType: scanType,
      success: (res) => {
        success(res.resultStr)
      },
      error: (err) => {
        fail(err)
      },
    })
  } else {
    // if (store.getters.isInsideMcApp) {
    //   window.scanQRCodeSuccess = function (qrResult) {
    //     if (qrResult == '0') {
    //       fail(qrResult)
    //     } else {
    //       success(qrResult)
    //     }
    //   }
    //   appNative.qrScan('扫二维码', 'scanQRCodeSuccess')
    // }
    //TODO
    uni.showModal({
      title: '提示',
      content: '扫码出现异常，请检查扫码环境',
      showCancel: false,
    })
  }
  // #endif
  // #ifdef MP-WEIXIN
  uni.scanCode({
    onlyFromCamera: false,
    scanType,
    success: (res) => {
      success(res.result)
    },
    fail: (err) => {
      fail(err)
    },
  })
  // #endif
  // #ifdef MP-ALIPAY
  my.scan({
    scanType,
    success: (res) => {
      success(res.result)
    },
    fail: (err) => {
      fail(err)
    },
  })
  // #endif
}

// 获取图片上传地址
function getUploadImgFilePath(tempFilesItem, needCompress = false) {
  return new Promise(async (resolve) => {
    let uploadPath = ''

    // #ifdef H5
    uploadPath = tempFilesItem
    // #endif

    // #ifdef MP-WEIXIN
    if (needCompress) {
      uploadPath = await getCompressWxImage(tempFilesItem)
    } else {
      uploadPath = tempFilesItem.path
    }
    // #endif

    // #ifdef MP-ALIPAY
    if (needCompress) {
      uploadPath = await getCompressWxImage(tempFilesItem)
    } else {
      uploadPath = tempFilesItem.path
    }
    // #endif

    resolve(uploadPath)
  })
}

function chooseImage({ success = () => {}, fail = () => {}, complete = () => {}, ...rest }) {
  if (store.getters.isInsideWallet) {
    const restYsf = {}
    let sourceType = 3
    if (rest.maxWidth) {
      restYsf.maxWidth = rest.maxWidth
    }
    if (rest.maxHeight) {
      restYsf.maxHeight = rest.maxHeight
    }
    if (rest.sourceType?.length) {
      if (rest.sourceType.length === 1) {
        if (rest.sourceType.includes('camera')) {
          sourceType = 1
        } else if (rest.sourceType.includes('album')) {
          sourceType = 2
        }
      }
    }
    upsdk.chooseImage({
      ...restYsf,
      sourceType,
      success: (data) => {
        const res = {
          errMsg: 'chooseImage:ok',
          tempFiles: [],
          tempFilePaths: [],
        }
        if (data) {
          const file = convertBase64ToBlob(`data:image/${data.type};base64,${data.base64}`)
          res.tempFiles[0] = file
          res.tempFilePaths[0] = file.path
          success(res)
        } else {
          fail()
        }
        complete()
      },
    })
  } else if (store.getters.isInsideMcApp) {
    const appUpload = function (dataURL) {
      if (dataURL) {
        const res = {
          errMsg: 'chooseImage:ok',
          tempFiles: [],
          tempFilePaths: [],
        }
        const file = convertBase64ToBlob(dataURL)
        res.tempFiles[0] = file
        res.tempFilePaths[0] = file.path
        success(res)
      } else {
        fail()
      }
      complete()
    }
    window.openCamera = appUpload
    window.openAlbum = appUpload
    const $vm = getCurrentPages()[getCurrentPages().length - 1]
    $vm?.$refs?.popAppCamera?.showModal({
      success: ({ type }) => {
        if (type === 'camera') {
          appNative.opendCamera('openCamera', '0')
        } else if (type === 'album') {
          appNative.openAlbum('openAlbum', '0')
        }
      },
    })
  } else {
    uni.chooseImage({
      ...rest,
      success: (res) => {
        success(res)
      },
      fail: () => {
        fail()
      },
      complete: () => {
        complete()
      },
    })
  }
}

/**
 * 保存图片到系统相册
 * 相册权限首次调用时系统自动弹窗询问，无需前置预检。
 * - 历史拒绝（API fail 且 auth deny）：ensureScope({ force: true }) 弹窗引导 openSetting，开启后重试一次
 * - 非授权拒绝（如用户取消）：ensureScope 内部通过 errMsg 自动过滤，直接 fail
 * @param {Object}   options
 * @param {string}   options.src           图片地址
 * @param {string}   [options.filePath]    src 的别名，二者取其一即可
 * @param {Function} [options.success]     保存成功回调
 * @param {Function} [options.fail]        保存失败回调
 * @param {Function} [options.complete]    保存完成回调
 * @param {string}   [options.title]       引导弹窗标题（可选）
 * @param {string}   [options.content]     引导弹窗正文（可选）
 * @param {string}   [options.confirmText] 引导按钮文案（可选）
 */
function saveImageToAlbum({ src = '', filePath = '', success = () => {}, fail = () => {}, complete = () => {}, title, content, confirmText }) {
  const imgSrc = src || filePath

  if (!imgSrc) {
    fail({ errMsg: 'saveImageToAlbum:fail invalid src' })
    return
  }

  function doSave() {
    uni.getImageInfo({
      src: imgSrc,
      fail: (err) => {
        fail(err)
      },
      success: (res) => {
        uni.saveImageToPhotosAlbum({
          filePath: res.path,
          success: (data) => {
            uni.showToast({ title: '保存成功', icon: 'success', duration: 2000 })
            success(data)
          },
          fail: (err) => {
            ensureScope('album', { force: true, errMsg: err.errMsg, title, content, confirmText }).then((ok) => {
              if (ok) doSave()
              else fail(err)
            })
          },
          complete: (data) => {
            complete(data)
          },
        })
      },
    })
  }

  doSave()
}

export default {
  formatImgUrl,
  formatRichText,
  getAvatar,
  imgPreview,
  img_folder,
  uploadBase64,
  formatPxToRpx,
  setWxImageToBase64Url,
  getCompressWxImage,
  checkImageFit,
  getUploadImageData,
  getMiniCode,
  blobUrlToBase64,
  scanCode,
  imgFilePathToBase64,
  getUploadImgFilePath,
  compressImg,
  chooseImage,
  saveImageToAlbum,
}
