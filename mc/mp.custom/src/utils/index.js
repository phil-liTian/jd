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

// 渲染条件
export function getConditionTemplate(condition, operatorData, conditionsData, sendEvent) {
  const renderHtml = (content, color) => `'<span style="color: ${color};">${content}</span>'`;
  const renderHtmlJoin = (content, color) => `<span style="color: ${color};"> ${content}</span>`;

  // 获取营销条件
  const getMarketingCondition = (targetData, code) => {
    return targetData?.find(item => item.code === code)?.props || [];
  };

  // 获取日期周期名称
  const getDateCycleName = value => {
    const optionsDateCycle = [
      { label: "日", value: "day" },
      { label: "周", value: "week" },
      { label: "月", value: "month" },
      { label: "年", value: "year" }
    ];
    return optionsDateCycle.find(item => item.value === value)?.label || "";
  };

  // 获取相对状态名称
  const getRelativeState = (targetData, code) => {
    return targetData.find(item => item.code === code)?.name || "";
  };

  const {
    userConditionProps,
    valTypeOperators,
    valTypeDate,
    valTypeUserDate,
    marketingEvents
  } = condition;

  let sHTML = "";
  conditionsData?.forEach((item, index, arr) => {
    let iHtml = "";
    let conditons = [];
    if (sendEvent) {
      conditons = getMarketingCondition(marketingEvents, sendEvent);
    } else {
      conditons = userConditionProps;
    }
    const codeItem = conditons.find(item2 => item2.code === item.code);
    const codeName = renderHtml(codeItem?.name || "", "#409EFF");

    const operator = valTypeOperators.find(item2 => item2.code === item.operator)?.name || "";
    if (["istrue", "isfalse"].includes(item.operator)) {
      const operatorName = renderHtml(operator, "#409EFF");
      iHtml += `${codeName}${operatorName}`;
    } else {
      const dateOptions = valTypeDate.filter(item2 => item2.showIn.includes(item.code));
      let value = "";
      if (item.operator === "relativeLater") {
        value = `在${
          item.relativeState === "before" ? "过去" : item.relativeState === "after" ? "未来" : ""
        }${renderHtml(item.values?.length ? item.values[0] : "", "#409EFF")}天内`;
      } else if (["derange", "inrange"].includes(item.operator)) {
        const value1 = item.values[0] !== undefined ? item.values[0] : "";
        const value2 = item.values[1] !== undefined ? item.values[1] : "";
        value = renderHtml(`${value1} ~ ${value2}`, "#409EFF");
      } else {
        if (codeItem?.valType === "date") {
          value = renderHtml(
            item.cycle
              ? `${item.values[0]}${getDateCycleName(item.cycle)}${getRelativeState(
                  valTypeUserDate,
                  item.relativeState
                )}`
              : dateOptions.find(item2 => item2.code === item.values[0])?.name || "",
            "#409EFF"
          );
        } else {
          value = renderHtml(item.values?.join(", "), "#409EFF");
        }
      }
      const operatorName = renderHtml(operator, "");
      iHtml += `${codeName}${operatorName}${value}`;
    }
    if (index !== arr.length - 1) {
      iHtml += renderHtmlJoin(operatorData === "and" ? "且" : "或", "#F56C6C");
    }
    sHTML += `<div class="desc" style="margin-bottom:10px">${iHtml}</div>`;
  });
  return sHTML;
}

export {
  uploadSuccess,
  formatImgUrl,
  parseFilePath,
  uploadFile,
  uploadImg,
  formatImgUrlV2,
  formatImgUrlV3,
  formatVideoUrl,
} from "./img";
