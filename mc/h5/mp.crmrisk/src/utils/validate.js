/**
 * Created by PanJiaChen on 16/11/18.
 */

/**
 * @param {string} path
 * @returns {Boolean}
 */
export function isExternal(path) {
  return /^(https?:|mailto:|tel:)/.test(path)
}

/**
 * @param {string} str
 * @returns {Boolean}
 */
export function validUsername(str) {
  const valid_map = ['admin', 'editor']
  return valid_map.indexOf(str.trim()) >= 0
}

// 省市区校验
export function validateCitys(rules, value, callback) {
  if (!value.length) {
    callback(new Error('请选择城市'))
  } else if (!value[0]) {
    callback(new Error('请选择省'))
  } else if (!value[1]) {
    callback(new Error('请选择市'))
  } else if (!value[2]) {
    callback(new Error('请选择区'))
  } else {
    callback()
  }
  callback()
}

//手机号
export const validateMobile = (rule, value, callback) => {
  if (rule.required && value == "") {
    callback(new Error("请输入手机号码"));
  } else if (value && /^1[3456789]\d{9}$/.test(value) == false) {
    callback(new Error("请输入正确的手机号码"));
  } else {
    callback();
  }
};

//手机号(支持国际手机号)
export const validateMobileGj = (rule, value, callback) => {
  if (rule.required && value == "") {
    callback(new Error("请输入手机号码"));
  } else {
    callback();
  }
};

//手机验证码
export const validateCode = (rule, value, callback) => {
  if (value == "") {
    callback(new Error("请输入短信验证码"));
  } else if (/^\d{6}$/.test(value) == false) {
    callback(new Error("请输入6位数字验证码"));
  } else {
    callback();
  }
};

//身份证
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

//会员卡号
export const validatecardNo = (rule, value, callback) => {
  if (value == "") {
    callback(new Error("请输入会员卡号"));
  } else if (value && /^(?![0-9]+$)(?![a-zA-Z]+$)[A-Za-z0-9]+$/.test(value) == false) {
    callback(new Error("会员卡号格式不正确，请输入字母数字组合"));
  } else {
    callback();
  }
};

//第三方卡号
export const validatethirdCardNo = (rule, value, callback) => {
  if (value && /^(?![0-9]+$)(?![a-zA-Z]+$)[A-Za-z0-9]+$/.test(value) == false) {
    callback(new Error("第三方卡号格式不正确，请输入字母数字组合"));
  } else {
    callback();
  }
};

//年龄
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

//用户Id userId
export const validateUserId = (rule, value, callback) => {

  if (value && /^-?\d+$/.test(value) == false) {
    callback(new Error("用户ID是一个整数"));
  } else if (value && Number(value) <= 0) {
    callback(new Error("请输入一个大于0的整数"));
  } else {
    callback();
  }
};

//子女个数
export const validatechildrenCount = (rule, value, callback) => {
  if (value && /^-?\d+$/.test(value) == false) {
    callback(new Error("子女个数是数字"));
  } else if (value && Number(value) < 0) {
    callback(new Error("请输入一个大于0的整数"));
  } else {
    callback();
  }
};
