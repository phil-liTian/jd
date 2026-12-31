const util = require('./util.js');

//获取url中的参数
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
var formatImgUrl = function (value, width, height, type, quality, folder, shape) {
  type = type || 0;
  quality = quality || 80;
  shape = shape || 1;
  if (value == undefined || value == '' || value == "null") {
    switch (shape) {
      case 1:
        return getApp().globalData.domain_res + "img/noimage1.png";
      case 2:
        return getApp().globalData.domain_res + "img/noimage2.png";
      case 3:
        return getApp().globalData.domain_res + "img/noimage3.png";
      case 4:
        return getApp().globalData.domain_res + "img/noimage4.png";
    }
  }

  //转成https
  if (value.startsWith("//")) {
    value = "https:" + value;
    return value;
  }

  //如果原来就是图片链接
  if (value.startsWith("https")) {
    return value;
  }

  if (value.startsWith("http")) {
    return "https" + value.substring(4);
  }

  var _imgUrl = "";
  var arr = value.toString().split("/");
  var folders = arr[arr.length - 1].split(".");
  var _folder = folders[folders.length - 1];

  if (folder === 'jpg' || (!folder && _folder === 'png')) {
    _folder = 'jpg'
  }
  if (folder === 'png') {
    _folder = 'png'
  }
  folders.pop();

  var len = folders.join('').split('-')[0].length;
  arr[arr.length - 1] = folders.join("");

  for (var i = arr.length - 1; i >= 0; i--) {
    if ((len == 2 && i >= arr.length - 4) || (len == 8 && i >= arr.length - 1)) {
      _imgUrl = arr[i] + _imgUrl;
    } else {
      _imgUrl = arr[i] + "/" + _imgUrl;
    }
  }
  _imgUrl = getApp().globalData.domain_dynamicImagePath + _imgUrl + "_" + width + "x" + height + "_" + type + "_0_" + quality + "." + _folder;

  return _imgUrl;
}

//修改项目里所有的图片，防止富文本编辑的图片超出页面宽度
var formatRichText = function (html) {
  if (util.isNullOrEmpty(html)) {
    return html;
  }
  var copy = html;
  var regex = /<img[^>]*\/>/g;
  var collect = html.match(regex) || [];
  for (var i = 0; i < collect.length; i++) {
    if (collect[i].indexOf("style") > -1) {
      if (collect[i].indexOf("max-width") > -1) {
        var old = collect[i].match(/max-width[^;]*;?/)
        copy = copy.replace(collect[i], collect[i].replace(old[0], "max-width:100%;"));
      } else {
        copy = copy.replace(collect[i], collect[i].replace("style=\"", "style=\"max-width:100%;"));
      }
    } else {
      copy = copy.replace(collect[i], collect[i].replace("<img", "<img style=\"max-width:100%;\""));
    }
  }
  var regex2 = /<p[^>]*>/g;
  var collect2 = html.match(regex2) || [];
  for (var i = 0; i < collect2.length; i++) {
    if (collect2[i].indexOf("style") > -1) {
      if (collect2[i].indexOf("width") > -1) {
        var old = collect2[i].match(/width[^;]*;?/)
        copy = copy.replace(collect2[i], collect2[i].replace(old[0], "width:auto;"));
      } else if (collect2[i].indexOf("margin") > -1) {
        var old = collect2[i].match(/margin[^;]*;?/)
        copy = copy.replace(collect2[i], collect2[i].replace(old[0], "margin:1em 0;"));
      } else {
        copy = copy.replace(collect2[i], collect2[i].replace("style=\"", "style=\"width:auto;margin:1em 0;"));
      }
    } else {
      copy = copy.replace(collect2[i], collect2[i].replace("<p", "<p style=\"width:auto;margin:1em 0;\""));
    }
  }

  let newContent = '<div class="xheditorReset">' + copy + '</div>';
  return newContent;
}

//用户头像
var getAvatar = function (avatar, w, h) {
  if (util.isNullOrEmpty(avatar)) {
    avatar = 'mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png';
  }
  return formatImgUrl(avatar, w, h);
}

//点击图片放大
var imgPreview = function (e) {
  var index = e.currentTarget.dataset.index;
  var picdata = e.currentTarget.dataset.picdata;
  var type = e.currentTarget.dataset.type;
  var pickey = e.currentTarget.dataset.pickey;
  var imgArr = [];

  if (type == 1) { //图片链接不是对象数组
    for (var i = 0, len = picdata.length; i < len; i++) {
      imgArr.push(picdata[i])
    }
  } else { //图片链接是对象数组
    for (var i = 0, len = picdata.length; i < len; i++) {
      if (util.isNullOrEmpty(pickey)) {
        for (var key in picdata[i]) {
          imgArr.push(picdata[i][key])
        }
      } else {
        imgArr.push(picdata[i][pickey])
      }
    }
  }
  wx.previewImage({
    current: imgArr[index],
    urls: imgArr
  })
}


// 图片上传 base64 转 url
//const uploadBaseURL = 'https://upload.mallcoo.cn'; //上传文件根路径
const img_folder = 'sp_mall'; //根目录

// const fileName = ''; //文件名（带扩展名）
// const folder = ''; //根目录
// const data = '';  //base64数据
// const option = '';  //配置   option.authType 1:登录可上传  3:未登录可上传
// const IsWaterMark = '';  //是否打水印
// const WaterMarkType= '';  //水印类型

var uploadBase64 = function (fileName, folder, data, option, IsWaterMark, WaterMarkType) {
  var common = require("../../utils/common.js");
  var siteCommon = require("../../utils/config/site");

  fileName = fileName || "";
  folder = folder || "";
  IsWaterMark = IsWaterMark || "";
  WaterMarkType = WaterMarkType || "";
  option = option || {};

  var _option = {
    successCallback: option.successCallback,
    errorCallback: option.errorCallback,
    showLoadingFun: option.showLoadingFun,
    hideLoadingFun: option.hideLoadingFun
  }
  // wx.showLoading({
  //   title: '上传图片中',
  // })
  wx.request({
    url: getApp().globalData.domain + 'a/upload3/UpLoad/UpLoadBase64',
    data: {
      fileName: fileName,
      baseFolder: "",
      folder: folder,
      IsWaterMark: IsWaterMark,
      WaterMarkType: WaterMarkType,
      data: data,
      authType: option.authType || 1
    },
    header: {
      'content-type': 'application/x-www-form-urlencoded',
      "accept": "*/*",
      "SSOCookie": option.authType == 3 ? 'ec051478-0f40-41fb-8377-6c013baba427' : `${siteCommon.Cookie_TokenName}=${encodeURIComponent(common.getCookie(siteCommon.Cookie_TokenName))}`
    },
    method: 'POST',
    dataType: 'text',
    success: function (res) {
      console.log('res', res)
      if (res.statusCode == '500') {
        res.err = "图片数据提交异常,请重试";
        if (typeof (_option.errorCallback) == 'function') {
          _option.errorCallback(res);
        }
        return;
      }
      var res = res.data;
      if (res == null) {
        res.err = '图片数据提交异常,请重试';
        if (typeof (_option.errorCallback) == 'function') {
          _option.errorCallback(res);
        }
      } else {
        if (typeof res == 'string') {
          res = JSON.parse(res);
        }
        if (typeof (_option.successCallback) == 'function') {
          _option.successCallback(res);
        }
      }
    },
    fail: function (res) {
      if (typeof (_option.errorCallback) == 'function') {
        _option.errorCallback(res);
      }
    },
    complete: function (res) {
      //  console.log(res)
      wx.hideLoading();
    }
  })
}

//含px字符串转rpx
var formatPxToRpx = function (str) {
  let arr = str.split("font-size:");
  for (let i = 0; i < arr.length; i++) {
    if (i != 0) {
      let pxNum = arr[i].substring(0, arr[i].indexOf("px"));
      if (!isNaN(pxNum)) {
        let rpxNum = pxNum * 2;
        str = str.replace("font-size:" + pxNum + "px;", "font-size:" + rpxNum + "rpx;");
      }
    }
  }
  return str;
}

var getKB = function (kb) {
  return kb * 1024;
}

var getImageFileType = function (filepath) {
  let lastIndex = filepath.lastIndexOf(".");
  if (lastIndex != -1) {
    let fileType = filepath.substring(lastIndex).toLowerCase().replace('.', '');
    if (fileType == 'jpg') fileType = 'jpeg';
    return fileType;
  } else {
    return 'png';
  }
}

// 转base64,传微信地址
var setWxImageToBase64Url = function (tempFilePath) {
  return new Promise((resolve, reject) => {
    const fs = wx.getFileSystemManager()
    const fileType = getImageFileType(tempFilePath)
    fs.readFile({
      filePath: tempFilePath,
      encoding: 'base64',
      success(res) {
        const base64Array = [`data:image/${fileType};base64,${res.data}`]
        resolve(base64Array)
      },
      fail() {
        util.showToast("图片base64转换错误");
        resolve('')
      }
    })
  })
}

// 图片压缩，传微信地址
var getCompressWxImage = function (file) {
  let qlt = 0;
  return new Promise((resolve, reject) => {
    if (file.size <= getKB(100)) { // 小于等于100kb不处理
      resolve(file.path);
      return;
    } else if (file.size <= getKB(400)) {
      qlt = 50;
    } else if (file.size <= getKB(1024)) {
      qlt = 30;
    } else if (file.size <= getKB(10 * 1024)) {
      qlt = 20;
    } else {
      qlt = 10;
    }
    wx.compressImage({
      src: file.path,
      quality: qlt,
      success: (res) => {
        resolve(res.tempFilePath);
      },
      fail: () => {
        reject();
      },
    });
  })
}

// 图片检测，传upload全地址
var checkImageFit = function (imgUrl) {
  // wx.chooseImage选择图片之后与wx.showLoading有冲突需要延迟处理
  setTimeout(function () {
    wx.showLoading({
      title: "上传图片中",
      mask: true,
    });
  }, 2);

  const {
    domain,
    mallId,
    appId,
  } = getApp().globalData;

  const postData = {
    MallID: mallId,
    AppId: appId,
    imageUrl: imgUrl,
  };


  return new Promise((resolve, reject) => {
    var common = require("../../utils/common.js");

    common.invokeAPI(
      `${domain}a/liteapp/api/SecCheck/ImgSecCheck`,
      postData,
      {
        successCallback: (res) => {
          wx.hideLoading();
          if (res != null && res.m == 1) {
            resolve();
          } else {
            let err = "上传的图片涉嫌违规请编辑后重试";
            util.showToast(err);
            reject(err);
          }
        },
        errorCallback: (res) => {
          wx.hideLoading();
          if (res != null && res.m == 1) {
            resolve();
          } else {
            let err = util.isNullOrEmpty(res.e) ? "图片上传失败" : res.e;
            util.showToast(err);
            reject(err);
          }
        },
      }
    );
  })
}

// 上传图片，传微信地址
var getUploadImageData = async function (wxPath, filename = null, folder = img_folder, authType = 1) {
  let base64 = await setWxImageToBase64Url(wxPath);
  if (!base64) return;

  return new Promise((resolve, reject) => {
    uploadBase64(filename, folder, base64, {
      successCallback: (res) => {
        if (res.err == "") {
          resolve(res);
        } else {
          const error = res.err || res.errMsg || "";
          util.showToast(error);
          reject(error);
        }
      },
      errorCallback: (res) => {
        const error = res.err || res.errMsg || "";
        util.showToast(error);
        reject(error);
      },
      authType,
    });
  });
}

module.exports = {
  formatImgUrl,
  formatRichText,
  getAvatar,
  imgPreview,
  //uploadBaseURL,
  img_folder,
  uploadBase64,
  formatPxToRpx,
  setWxImageToBase64Url,
  getCompressWxImage,
  checkImageFit,
  getUploadImageData,
}