import { UpLoad } from "@/api/upload"
import { UpFile } from "../api/upload"
import baseUtils from "./baseUtils"
import { request_base } from "@/utils/request"
import { ImagePreview, Toast } from "vant"
import axios from "axios"

// 图片格式
export function parseFilePath(path, type) {
  if (type === "upload") {
    return {
      path: `sp_mall/${path}`,
      prev: `${process.env.VUE_APP_PIC_ROOT}/sp_mall/${path.replace(/\//g, "")}`,
    }
  } else {
    return {
      path: `${path}`,
      prev: `${process.env.VUE_APP_PIC_ROOT}/sp_mall/${path.replace("sp_mall", "").replace(/\//g, "")}`,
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
 * @param shape 1:正方形(圆形) 2：长方形
 */
export function formatImgUrl(value, width, height, type, quality, folder, shape) {
  let $DynamicImagePath = process.env.VUE_APP_PIC_ROOT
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

  // 转成https
  if (value.startsWith("//")) {
    value = `https:${value}`
    return value
  }

  // 如果原来就是图片链接
  if (value.startsWith("https")) {
    return value
  }

  if (value.startsWith("http")) {
    return `https${value.substring(4)}`
  }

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

// 上传图片回调
export function uploadSuccess(obj, opts) {
  return new Promise(async (resolve, reject) => {
    let valid = await validImg(obj.file, opts)
    if (valid !== true) {
      reject(valid)
    }
    const param = new FormData()
    param.append("file", obj.file)
    param.append("folder", "sp_mall")
    param.append("UpLoadFileType", 1)
    try {
      let res = await UpLoad(param)
      // let url = `${process.env.VUE_APP_PIC_ROOT}/sp_mall/${res.filePath.replace(/\//g, '')}`
      console.log(res)
      let file = parseFilePath(res.filePath, "upload")
      console.log("file", file)
      resolve(res)
    } catch (err) {
      reject(err)
    }
  })
}

//上传文件
export function uploadFile(obj, param) {
  return new Promise(async (resolve, reject) => {
    const formData = new FormData()
    formData.append("file", obj.file)
    try {
      let res = await UpFile(formData, param)
      // let file = parseFilePath(res.filePath, 'upload')
      resolve(res)
    } catch (err) {
      reject(err)
    }
  })
}

/**
 * option 限制选项
 * type:  jgp\png
 * width: 0px
 * minwidth: 0px  最小宽
 * height: 0px
 * minheight: 0px 最大宽
 * size: 6M
 *
 * @param {*} file
 * @param {*} option
 */

export function validImg(file, option = { size: 6 }) {
  return new Promise(function(resolve) {
    const isDefautType = file.type.match(/jpg|jpeg|png/)
    const isLtSize = file.size / 1024 / 1024 > option.size
    // 默认支持 png/jpg
    if (!isDefautType) {
      resolve("上传图片的格式只能是 JPG或PNG 格式!")
    }
    if (option.type) {
      if (!file.type.includes(option.type)) {
        resolve(`上传图片的格式只能是 ${option.type} 格式!`)
      }
    }
    if (isLtSize) {
      resolve(`上传图片的大小不能超过 ${option.size}M!`)
    }

    let _URL = window.URL || window.webkitURL
    let img = new Image()
    img.onload = function() {
      // 同时存在宽、最小宽时，最小宽度优先级更高
      if (option.minWidth && img.width <= option.minWidth) {
        resolve(`上传的图片宽度不低于${option.minWidth}`)
      } else if (option.width && img.width != option.width) {
        resolve(`上传的图片宽度必须是${option.width}`)
      }
      if (option.minHeight && img.height <= option.minHeight) {
        resolve(`上传的图片高度不低于${option.minHeight}`)
      } else if (option.height && img.height != option.height) {
        resolve(`上传的图片高度必须是${option.width}`)
      }
      resolve(true)
    }
    img.src = _URL.createObjectURL(file)
  })
}

/**
 * 上传图片
 * @param fileName 文件名（带扩展名）
 * @param folder 根目录
 * @param data base64数据
 * @param option 配置
 * @param IsWaterMark 是否打水印
 * @param foldWaterMarkTyper 水印类型
 */
export function uploadBase64(options) {
  let fileName = options.fileName || ""
  let data = options.data || ""
  let folder = options.folder || "sp_mall"
  let IsWaterMark = options.IsWaterMark || ""
  let WaterMarkType = options.WaterMarkType || ""
  return new Promise((resolve, reject) => {
    const request = axios.create({})
    request({
      method: "post",
      url: `${process.env.VUE_APP_UPLOAD_API}UpLoad/UpLoadBase64`,
      data: `fileName=${fileName}&baseFolder=&folder=${folder}&IsWaterMark=${IsWaterMark}&WaterMarkType=${WaterMarkType}&data=${encodeURIComponent(
        data,
      )}&authType=2`,
      headers: {
        "Content-Type": "application/x-www-form-urlencoded",
        Accept: "*/*",
        SSOCookie: `mp_session=${encodeURIComponent(baseUtils.getCookie("mp_session"))}`,
      },
      dataType: "text",
    }).then(res => {
      if (res.data == null) {
        Toast("图片数据提交异常,请重试")
        reject("")
      } else {
        if (typeof res.data === "string") {
          res = JSON.parse(res.data)
        }
        if (res.data && res.data.code === 1 && res.data.filePath) {
          resolve(res.data)
        } else {
          Toast("图片数据提交异常,请重试")
          reject("")
        }
      }
    })
  })
}

function imgPreview(e) {
  const { picdata } = e.currentTarget.dataset
  ImagePreview([picdata])
}

function getShopLogoImage(value, width, height, type, quality, folder, shape) {
  if (!value) {
    return "https://i1.mallcoo.cn/sp_mall/79obm0a0-2558-4e9a-853d-7851c466c59f.png"
  } else {
    return formatImgUrl(value, width, height, type, quality, folder, shape)
  }
}

export default {
  parseFilePath,
  formatImgUrl,
  uploadSuccess,
  uploadFile,
  validImg,
  uploadBase64,
  imgPreview,
  getShopLogoImage,
}
