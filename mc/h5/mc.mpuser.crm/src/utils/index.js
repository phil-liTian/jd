/**
 * Created by PanJiaChen on 16/11/18.
 */

/**
 * Parse the time to string
 * @param {(Object|string|number)} time
 * @param {string} cFormat
 * @returns {string | null}
 */
export function parseTime(time, cFormat) {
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
export function formatTime(time, option) {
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
export function param2Obj(url) {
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
 * 判断 elementui 日期组件的日期是否有效
 * @param {time} time
 * @param {number} month
 * @returns {boolean}
 */
export function validTime(time, month) {
  if (month == "") {
    return false;
  }

  const m = month;
  const date = new Date(),
    nowyear = date.getFullYear(),
    handTime = val => {
      return val > 10 ? val : "0" + val;
    };
  let nowmonth = date.getMonth() + 1,
    nowday = date.getDate();

  const diff = nowmonth - m;
  const startyear = diff > -1 ? nowyear : nowyear - 1;
  let startmonth = diff > -1 ? diff + 1 : diff + 1 + 12;
  startmonth = handTime(startmonth);

  nowmonth = handTime(nowmonth);
  nowday = handTime(nowday);

  const startTime = `${startyear}-${startmonth}-01 00:00:00`;
  const nowTime = `${nowyear}-${nowmonth}-${nowday} 23:59:59`;
  return (
    time.getTime() > new Date(nowTime).getTime() || time.getTime() < new Date(startTime).getTime()
  );
}

/**
 * 用户资料备注字段配置的单选、多选下拉内容，转换成控件可显示的格式
 * @param {val} 下拉内容
 * @returns {object}
 */
export function formatSelectContent(val) {
  let tempContent = [];
  if (val) {
    let contentArray = val.split(",");
    for (const item of contentArray) {
      if (item == "") {
        continue;
      }
      let contentSubArray = item.split(":");
      if (contentSubArray.length == 2) {
        tempContent.push({
          label: contentSubArray[1],
          value: contentSubArray[0]
        });
      } else {
        tempContent.push({
          label: item,
          value: item
        });
      }
    }
  }

  return tempContent;
}

/**
 * 将用户资料备注字段，多选的内容，转换成默认选中的数组格式
 * @param {val} 需要转换的内容
 * @returns {object}
 */
export function parseMultiSelect(val) {
  if (val == null || val == "") {
    return [];
  }

  let contentArray = val.split(",");

  return contentArray;
}

/**
 * 用户资料备注字段配置的省市区，转换成控件可以显示的格式
 * @param {val} 下拉内容
 * @returns {object}
 */
export function parseCity(val) {
  // 首次渲染时，默认值为空串，导致json格式化失败
  if (!val || val == "") {
    return {};
  }

  let json = JSON.parse(val);
  return [json.ProvinceID, json.CityID, json.DistrictsID];
}

/**
 * 用户资料备注字段配置的多级下拉，转换成控件可以显示的格式
 * @param {val} 下拉内容
 * @returns {object}
 */
export function parseCascader(val) {
  if (!val || val == "") {
    return {};
  }

  let json = JSON.parse(val);
  let array = [];
  if (json.ProvinceID != undefined) {
    array.push(json.ProvinceID);
  }
  if (json.CityID != undefined) {
    array.push(json.CityID);
  }
  if (json.DistrictsID != undefined) {
    array.push(json.DistrictsID);
  }
  return array;
}

/**
 * 用户资料备注字段配置的存储内容，转换成页面显示的内容
 * @param {val} 转换的内容
 * @param {type} 要转换的类型
 * @returns {object}
 */
export function toDisplayValue(val, type) {
  if (val == null || val == "") return "";

  // 单选
  if (type == 5) {
    let array = val.split(":");
    return array.length == 2 ? array[1] : array[0];
  }
  if (type == 6) {
    let resultArray = [];
    let array = val.split(",");
    for (const item of array) {
      if (item == "") {
        continue;
      }

      let secondArray = item.split(":");
      resultArray.push(secondArray.length == 2 ? secondArray[1] : secondArray[0]);
    }
    return resultArray.toString();
  }
  if (type == 9 || type == 10) {
    try {
      let json = JSON.parse(val);
      let province = json.Province == undefined ? "" : json.Province;
      let city = json.City == undefined ? "" : json.City;
      let districts = json.Districts == undefined ? "" : json.Districts;
      return `${province}${city}${districts}`;
    } catch (error) {
      return val;
    }
  }

  return val;
}

export function debounce(cb, time = 500) {
  let timer = null;
  return function (...args) {
    if (timer) {
      clearTimeout(timer);
      timer = null;
    }
    timer = setTimeout(() => {
      cb.apply(this, args);
    }, time);
  };
}
export { uploadSuccess, formatImgUrl, parseFilePath, uploadFile, uploadImg } from "./img";
