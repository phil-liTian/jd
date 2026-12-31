import { UpLoad, UpFile } from "@/api/upload";

// 图片格式
export function parseFilePath(path, type) {
  if (path == null) {
    path = "";
  }
  if (type === "upload") {
    return {
      path: `sp_mall/${path}`,
      prev: `${process.env.VUE_APP_PIC_ROOT}/sp_mall/${path.replace(/\//g, "")}`
    };
  } else {
    return {
      path: `${path}`,
      prev: `${process.env.VUE_APP_PIC_ROOT}/sp_mall/${path
        .replace("sp_mall", "")
        .replace(/\//g, "")}`
    };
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
export function formatImgUrl(value, width, height, type, quality, folder) {
  if (!value) {
    return value;
  }
  if (value.indexOf("http") == 0 || value.indexOf("https") == 0) {
    return value;
  }
  let $DynamicImagePath = process.env.VUE_APP_PIC_ROOT;
  type = type || 0;
  quality = quality || 90;
  width = width;
  height = height;

  var _imgUrl = "";
  var arr = (value + "").toString().split("/");
  var folders = arr[arr.length - 1].split(".");
  var _folder = folders[folders.length - 1];

  if (folder) {
    _folder = folder;
  }
  // if (folder === "png") {
  //   _folder = "png";
  // } else if (!folder && _folder === "png") {
  //   _folder = "jpg";
  // }
  folders.pop();
  arr[arr.length - 1] = folders.join("");

  for (var i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl;
    } else {
      _imgUrl = arr[i] + "/" + _imgUrl;
    }
  }
  _imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`;
  //   _imgUrl = $DynamicImagePath + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
  return _imgUrl;
}

export function formatImgUrlV3(value, width, height, type, quality, folder) {
  debugger;
  let $DynamicImagePath = process.env.VUE_APP_PIC_ROOT;
  type = type || 0;
  quality = quality || 90;
  width = width;
  height = height;
  var _imgUrl = value.split(".")[0];
  var arr = (value + "").toString().split("/");
  var folders = arr[arr.length - 1].split(".");
  var _folder = folders[folders.length - 1];
  if (folder) {
    _folder = folder;
  }
  folders.pop();
  _imgUrl = `${$DynamicImagePath}/${_imgUrl}_${width}x${height}_${type}_0_${quality}.${_folder}`;
  return _imgUrl;
}
export function formatImgUrlV2(value, width, height, type, quality, folder) {
  let $DynamicImagePath = process.env.VUE_APP_PIC_ROOT;
  type = type || 0;
  quality = quality || 90;
  width = width;
  height = height;

  var _imgUrl = "";
  var arr = value.toString().split("/");
  var folders = arr[arr.length - 1].split(".");
  var _folder = folders[folders.length - 1];

  if (folder) {
    _folder = folder;
  }
  // if (folder === "png") {
  //   _folder = "png";
  // } else if (!folder && _folder === "png") {
  //   _folder = "jpg";
  // }
  folders.pop();
  arr[arr.length - 1] = folders.join("");

  for (var i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl;
    } else {
      _imgUrl = arr[i] + "/" + _imgUrl;
    }
  }

  _imgUrl = `${$DynamicImagePath}/${_imgUrl}.${_folder}`;
  //   _imgUrl = $DynamicImagePath + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
  return _imgUrl;
}
export function formatVideoUrl(value) {
  debugger;
  let $DynamicImagePath = process.env.VUE_APP_VIDEO_ROOT;

  var _imgUrl = "";
  var arr = value.toString().split("/");
  var folders = arr[arr.length - 1].split(".");
  var _folder = folders[folders.length - 1];
  // if (folder === "png") {
  //   _folder = "png";
  // } else if (!folder && _folder === "png") {
  //   _folder = "jpg";
  // }
  folders.pop();
  arr[arr.length - 1] = folders.join("");

  for (var i = arr.length - 1; i >= 0; i--) {
    if (i >= arr.length - 4) {
      _imgUrl = arr[i] + _imgUrl;
    } else {
      _imgUrl = arr[i] + "/" + _imgUrl;
    }
  }

  _imgUrl = `${$DynamicImagePath}/${_imgUrl}.${_folder}`;
  //   _imgUrl = $DynamicImagePath + _imgUrl + '_' + width + 'x' + height + '_' + type + '_0_' + quality + '.' + _folder
  return _imgUrl;
}

// 上传图片回调
export function uploadSuccess(obj, opts) {
  return new Promise(async (resolve, reject) => {
    let valid = await validImg(obj.file, opts);
    if (valid !== true) {
      reject(valid);
      return;
    } else {
      const param = new FormData();
      param.append("file", obj.file);
      param.append("folder", "sp_mall");
      param.append("UpLoadFileType", 1);
      try {
        let res = await UpLoad(param);
        // let url = `${process.env.VUE_APP_PIC_ROOT}/sp_mall/${res.filePath.replace(/\//g, '')}`
        let file = parseFilePath(res.filePath, "upload");
        resolve(file);
      } catch (err) {
        reject(err);
      }
    }
  });
}
export function uploadImg(obj, opts) {
  return new Promise((resolve, reject) => {
    const param = new FormData();
    param.append("file", obj.file);
    param.append("folder", "sp_mall");
    param.append("UpLoadFileType", 1);
    try {
      let res = UpLoad(param);
      let file = parseFilePath(res.filePath, "upload");
      resolve(file);
    } catch (err) {
      reject(err);
    }
  });
}

export function uploadFile(obj, param) {
  return new Promise(async (resolve, reject) => {
    const formData = new FormData();
    formData.append("file", obj.file);
    try {
      let res = await UpFile(formData, param);
      // let file = parseFilePath(res.filePath, 'upload')
      resolve(res);
    } catch (err) {
      reject(err);
    }
  });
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
    const isDefautType = file.type.match(/jpg|jpeg|png|gif/);
    const isLtSize = file.size / 1024 / 1024 > option.size;
    // 默认支持 png/jpg
    if (!isDefautType) {
      resolve("上传图片的格式只能是 JPG或PNG 格式!");
    }
    if (option.type) {
      if (!file.type.includes(option.type)) {
        resolve(`上传图片的格式只能是 ${option.type} 格式!`);
      }
    }
    if (isLtSize) {
      resolve(`上传图片的大小不能超过 ${option.size}M!`);
    }

    let _URL = window.URL || window.webkitURL;
    let img = new Image();
    img.onload = function() {
      if (option.customOnload) {
        option.customOnload(img, resolve);
      }
      if (option.ratio && option.ratio > 0) {
        // 宽高比
        if (img.width / img.height != option.ratio) {
          resolve(`上传的图片宽高比不为${option.ratio}`);
        }
      }
      // 同时存在宽、最小宽时，最小宽度优先级更高
      if (option.minWidth && option.minWidth > 0) {
        if (img.width < option.minWidth) {
          resolve(`上传的图片宽度不低于${option.minWidth}`);
        }
      } else if (option.width && img.width != option.width) {
        resolve(`上传的图片宽度必须是${option.width}`);
      }
      if (option.minHeight && option.minHeight > 0) {
        if (img.height < option.minHeight) {
          resolve(`上传的图片高度不低于${option.minHeight}`);
        }
      } else if (option.height && img.height != option.height) {
        resolve(`上传的图片高度必须是${option.height}`);
      }
      resolve(true);
    };
    img.src = _URL.createObjectURL(file);
  });
}
