/**
 * Parse the time to string
 * @param {(Object|string|number)} time
 * @param {string} cFormat
 * @returns {string | null}
 */
export function parseTime (time, cFormat) {
  if (arguments.length === 0) {
    return null;
  }
  const format = cFormat || "{y}-{m}-{d} {h}:{i}:{s}";
  let date;
  if (typeof time === "object") {
    date = time;
  } else {
    if (typeof time === "string" && /^[0-9]+$/.test(time)) {
      time = parseInt(time);
    }
    if (typeof time === "number" && time.toString().length === 10) {
      time = time * 1000;
    }
    date = new Date(time);
  }
  const formatObj = {
    y: date.getFullYear(),
    m: date.getMonth() + 1,
    d: date.getDate(),
    h: date.getHours(),
    i: date.getMinutes(),
    s: date.getSeconds(),
    a: date.getDay()
  };
  const time_str = format.replace(/{([ymdhisa])+}/g, (result, key) => {
    const value = formatObj[key];
    // Note: getDay() returns 0 on Sunday
    if (key === "a") {
      return ["日", "一", "二", "三", "四", "五", "六"][value];
    }
    return value.toString().padStart(2, "0");
  });
  return time_str;
}

/**
 * @param {number} time
 * @param {string} option
 * @returns {string}
 */
export function formatTime (time, option) {
  if (("" + time).length === 10) {
    time = parseInt(time) * 1000;
  } else {
    time = +time;
  }
  const d = new Date(time);
  const now = Date.now();

  const diff = (now - d) / 1000;

  if (diff < 30) {
    return "刚刚";
  } else if (diff < 3600) {
    // less 1 hour
    return Math.ceil(diff / 60) + "分钟前";
  } else if (diff < 3600 * 24) {
    return Math.ceil(diff / 3600) + "小时前";
  } else if (diff < 3600 * 24 * 2) {
    return "1天前";
  }
  if (option) {
    return parseTime(time, option);
  } else {
    return (
      d.getMonth() + 1 + "月" + d.getDate() + "日" + d.getHours() + "时" + d.getMinutes() + "分"
    );
  }
}

/**
 * @param {string} url
 * @returns {Object}
 */
export function param2Obj (url) {
  const search = url.split("?")[1];
  if (!search) {
    return {};
  }
  return JSON.parse(
    '{"' +
    decodeURIComponent(search)
      .replace(/"/g, '\\"')
      .replace(/&/g, '","')
      .replace(/=/g, '":"')
      .replace(/\+/g, " ") +
    '"}'
  );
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
export function formatImgUrl (value, width, height, type, quality, folder) {
  let PIC_ROOT = ''

  const lh = location.origin;
  const isCloudProject = lh.includes('mallcoo.cn') // 标记是否是云端项目
  if (isCloudProject) {
    PIC_ROOT = "https://i1.mallcoo.cn";
    if (lh.indexOf("mp-t") > -1) {
      PIC_ROOT = "https://i1-t.mallcoo.cn";
    } else if (lh.indexOf("mp-p") > -1) {
      PIC_ROOT = "https://i1-p.mallcoo.cn";
    }
  } else {
    if (lh.includes('mallcoo')) { // 这里再判断个猫酷中台，暂时用的还是i1
      PIC_ROOT = "https://i1.mallcoo.cn";
      if (lh.indexOf("-t.") > -1) {
        PIC_ROOT = "https://i1-t.mallcoo.cn";
      } else if (lh.indexOf("-p.") > -1) {
        PIC_ROOT = "https://i1-p.mallcoo.cn";
      }
    } else {
      PIC_ROOT = `${lh.replace('mp', 'image')}`;
    }
    if (lh.includes('cmsk1979.com')) {
      PIC_ROOT = "https://i1-bms.cmsk1979.com";
    }
    if (lh.includes('panasonic.cn')) {
      PIC_ROOT = "https://i1.intra.panasonic.cn";
    }
    if (lh.includes('grandjoy.com')) {
      PIC_ROOT = "https://i1-crm.joycity.mobi";
    }
  }

  let $DynamicImagePath = PIC_ROOT;
  type = type || 0;
  quality = quality || 90;
  width = width || 100;
  height = height || 100;

  var _imgUrl = "";
  var arr = value.toString().split("/");
  var folders = arr[arr.length - 1].split(".");
  var _folder = folders[folders.length - 1];

  if (folder === "png") {
    _folder = "png";
  } else if (!folder && _folder === "png") {
    _folder = "jpg";
  }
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
/**
 *直接平铺
 * @param {Array} data
 * @returns {Array}
 */
export function sortCateGory (data) {
  const cateGoryData = [];

  data.forEach(item => {
    if (item.Level == 1) {
      cateGoryData.push(item);
      data.forEach(secitem => {
        if (item.ID == secitem.ParentID) {
          cateGoryData.push(secitem);
        }
      });
    }
  });
  return cateGoryData;
}

/**
 *抽奖的二级菜单值
 * @param {Array} data
 * @returns {Array}
 */
export function sortDraw (data) {
  const arr = [];
  data.forEach(item => {
    if (item.MSysfunction == 80) {
      item.ChildrenList.forEach(secitem => {
        arr.push(secitem.MSysfunction);
      });
    }
  });
  return arr;
}
