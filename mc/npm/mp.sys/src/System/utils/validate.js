// 自定义链接
export const validateUrl = (rule, value, callback) => {
  if (value == "") {
    callback(new Error("请输入自定义链接"));
  } else {
    callback();
  }
};
