/**
 * Created by PanJiaChen on 16/11/18.
 */

/**
 * @param {string} path
 * @returns {Boolean}
 */
export function isExternal(path) {
  return /^(https?:|mailto:|tel:)/.test(path);
}

export function isStation(path) {
  return path.indexOf(window.MallcooApi.urlAgent) > -1;
}

/**
 * @param {string} str
 * @returns {Boolean}
 */
export function validUsername(str) {
  const valid_map = ["admin", "editor"];
  return valid_map.indexOf(str.trim()) >= 0;
}

// 省市区校验
export function validateCitys(rules, value, callback) {
  if (!value.length) {
    callback(new Error("请选择城市"));
  } else if (!value[0]) {
    callback(new Error("请选择省"));
  } else if (!value[1]) {
    callback(new Error("请选择市"));
  } else if (!value[2]) {
    callback(new Error("请选择区"));
  } else {
    callback();
  }
  callback();
}

// 手机号
export const validateMobile = (rule, value, callback) => {
  if (rule.required && value == "") {
    callback(new Error("请输入手机号码"));
  } else if (value && /^1[3456789]\d{9}$/.test(value) == false) {
    callback(new Error("请输入正确的手机号码"));
  } else {
    callback();
  }
};

// 手机验证码
export const validateCode = (rule, value, callback) => {
  if (value == "") {
    callback(new Error("请输入短信验证码"));
  } else if (/^\d{6}$/.test(value) == false) {
    callback(new Error("请输入6位数字验证码"));
  } else {
    callback();
  }
};

// 身份证
export const validateidNum = ($this) => {
  return function (rule, value, callback) {
    if (value && !$this.form.credentialsType) {
      callback(new Error("请先选择证件类型"));
    } else if (
      value &&
      /(^\d{15}$)|(^\d{18}$)|(^\d{17}(\d|X|x)$)/.test(value) == false
    ) {
      callback(new Error("身份证格式不正确"));
    } else {
      callback();
    }
  };
};

// 会员卡号
export const validatecardNo = (rule, value, callback) => {
  if (value == "") {
    callback(new Error("请输入会员卡号"));
  } else if (value && /^[A-Za-z0-9]+$/.test(value) == false) {
    callback(new Error("会员卡号格式不正确，请输入字母数字组合或者纯字母，纯数字"));
  } else {
    callback();
  }
};

// 第三方卡号
export const validatethirdCardNo = (rule, value, callback) => {
  if (value && /^[A-Za-z0-9]+$/.test(value) == false) {
    callback(new Error("第三方卡号格式不正确，请输入字母数字组合或者纯字母，纯数字"));
  } else {
    callback();
  }
};

// 年龄
export const validateAge = (rule, value, callback) => {
  if (value && /^-?\d+$/.test(value) == false) {
    callback(new Error("年龄是一个整数"));
  } else if (value && Number(value) <= 0) {
    callback(new Error("请输入一个大于0的整数"));
  } else if (value && value > 200) {
    callback(new Error("年龄最大值是200"));
  } else {
    callback();
  }
};

// 用户Id userId
export const validateUserId = (rule, value, callback) => {
  if (value && /^-?\d+$/.test(value) == false) {
    callback(new Error("用户ID是一个整数"));
  } else if (value && Number(value) <= 0) {
    callback(new Error("请输入一个大于0的整数"));
  } else {
    callback();
  }
};

// 子女个数
export const validatechildrenCount = (rule, value, callback) => {
  if (value && /^-?\d+$/.test(value) == false) {
    callback(new Error("子女个数是数字"));
  } else if (value && Number(value) < 0) {
    callback(new Error("请输入一个大于0的整数"));
  } else {
    callback();
  }
};

// remark1
export const validateRemark1 = (rule, value, callback) => {
  if (value && value.length != 6) {
    callback(new Error("请输入长度为6的内容"));
  } else {
    callback();
  }
};

// 车牌号
export const validateVehicleNumber = (rule, value, callback) => {
  if (value) {
    if (value.length == 7 || value.length == 8) {
      var express = /^(([京津沪渝冀豫云辽黑湘皖鲁新苏浙赣鄂桂甘晋蒙陕吉闽贵粤青藏川宁琼使领][A-Z](([0-9]{5}[DF])|([DF]([A-HJ-NP-Z0-9])[0-9]{4})))|([京津沪渝冀豫云辽黑湘皖鲁新苏浙赣鄂桂甘晋蒙陕吉闽贵粤青藏川宁琼使领][A-Z][A-HJ-NP-Z0-9]{4}[A-HJ-NP-Z0-9挂学警港澳使领]))$/;

      if (express.test(value)) {
        callback();
      } else {
        callback("请输入正确的车牌号码");
      }
    } else {
      callback("请输入正确的车牌号码");
    }
  } else {
    callback();
  }
};

// 数字
export const validateNumber = (rule, value, callback) => {
  if (value && /^(\-|\+)?\d+(\.\d+)?$/.test(value) == false) {
    callback(new Error("请输入合法的数字"));
  } else {
    callback();
  }
};


// 数字
export const validateUrl = (rule, value, callback)=>{
  const urlRegex = /^https?:\/\//;
  if (value == "") {
    callback(new Error("请输入地址"));
  }
  else if(value && urlRegex.test(value) == false){
    callback(new Error("请输入合法的url地址"));
  } else {
    callback();
  }
};
