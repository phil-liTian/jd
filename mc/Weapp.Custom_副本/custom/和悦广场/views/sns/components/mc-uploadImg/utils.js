import util from '.././../../../utils/util/util'
import common from '.././../../../utils/common'

export const getKB = function getKB (kb) {
  return kb * 1024
}

// 图片、视频压缩，传微信地址
// 图片、视频压缩，传微信地址
export const getCompressWxMedia = function getCompressWxMedia (file) {
  let qlt = 0
  const { size, tempFilePath: path, fileType: type } = file
  return new Promise((resolve, reject) => {
    if (type === 'image') {
      if (file.size <= getKB(500)) {
        // 小于等于100kb不处理
        resolve(path)
        return
      } else if (size <= getKB(3 * 1024)) {
        qlt = 50
      } else if (size <= getKB(10 * 1024)) {
        qlt = 30
      } else if (size <= getKB(20 * 1024)) {
        qlt = 20
      } else {
        qlt = 10
      }
    } else {
      const {size} = file
      if (file.size <= getKB(30 * 1024)) {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', file, `${(file.size / 1024 / 1024).toFixed(2)}MB`)
        resolve(file.tempFilePath)
        return
      } else if(size <= getKB(200 * 1024)) {
        qlt = 50 / (size / 1024/ 1024)  * 100
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', qlt, `${(file.size / 1024 / 1024).toFixed(2)}MB`)
      } else{
        common.showToast('该视频过大')
        reject(file)
      }
    }
    const api = type === 'image' ? wx.compressImage : wx.compressVideo
    console.log('%c ===>即将压缩', 'font-size:20px;color:#5c5c;',   qlt, path)
    api({
      src: path,
      resolution: qlt / 100,
      success: res => {
        console.log('%c ===>压缩后视频长度', 'font-size:20px;color:#5c5c;', res.size / 1024, res)
        if (res.size >  1024 * 49) {
          common.showToast('该视频过大')
          reject(res)
          return
        }
        resolve(res.tempFilePath)
      },
      fail: e => {
        reject(e)
      },
    })
  })
}


// 图片检测，传upload全地址
export var checkImageFit = function (imgUrl) {
  const { domain, mallId, appId } = getApp().globalData
  const postData = {
    MallID: mallId,
    AppId: appId,
    imageUrl: imgUrl,
  }
  return new Promise((resolve, reject) => {
    common.invokeAPI(`${domain}a/liteapp/api/SecCheck/ImgSecCheck`, postData, {
      successCallback: res => {
        if (res != null && res.m == 1) {
          resolve()
        } else {
          let err = '上传的图片涉嫌违规请编辑后重试'
          // util.showToast(err)
          reject(err)
        }
      },
      errorCallback: res => {
        if (res != null && res.m == 1) {
          resolve()
        } else {
          let err = util.isNullOrEmpty(res.e) ? '图片上传失败' : res.e
          // util.showToast(err)
          reject(err)
        }
      },
    })
  })
}
