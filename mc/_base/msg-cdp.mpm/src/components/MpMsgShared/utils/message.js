export const ruledef = {
  thing: "10个汉字内；纯英文名20个字母内；中文和字母混合按中文名算",
  number: "仅支持数字数字32位以内，可带小数",
  letter: "仅支持英文字母，32位以内",
  symbol: "5位以内符号",
  character_string: "32位以内数字、字母或符号",
  time: "24小时制支持+年月日，时间段则两个时间点之间用“~”符号连接",
  date: "年月日，时间段则两个时间点之间用“~”符号连接",
  amount: "1个币种符号+10位以内纯数字，可带小数，结尾可带“元”",
  phone_number: "17位以内，数字、符号",
  car_number: "仅支持车牌号，8位以内，第一位与最后一位可为汉字，其余为字母或数字",
  name: "10个汉字内；纯英文名20个字母内；中文和字母混合按中文名算，10个字内",
  phrase: "5个以内纯汉字"
};


export const mmsStatus = {
  '0': '未知的状态',
  '-1': "审核失败",
  '-2': '失效',
  '-3': '审核驳回',
  '1': "待审核",
  '2': '审核成功',
}
export const rulearr = ["thing", "time", "amount", "car_number", "name"];
const replaceHandle = value => {
  value = value.replace(/{{[^}{]*}}/gi, "");
  return value;
};
const validateThing = (rule, value, callback) => {
  value = replaceHandle(value);
  if (value && value.length > 20) {
    callback(new Error(ruledef.thing));
  } else {
    callback();
  }
};

const validateNumber = (rule, value, callback) => {
  value = replaceHandle(value);
  if (value && value.length > 32) {
    callback(new Error(ruledef.number));
  } else if (value && !/^\d+(\.\d+)?$/.test(value)) {
    callback(new Error(ruledef.number));
  } else {
    callback();
  }
};

const validateLetter = (rule, value, callback) => {
  value = replaceHandle(value);
  if (value && value.length > 32) {
    callback(new Error(ruledef.letter));
  } else if (value && !/[a-zA-Z]/.test(value)) {
    callback(new Error(ruledef.letter));
  } else {
    callback();
  }
};

const validateSymbol = (rule, value, callback) => {
  value = replaceHandle(value);
  if (value && value.length > 5) {
    callback(new Error(ruledef.symbol));
  } else if (!/^[ \'.,:;*?~`!@#$%^&+=)(<>{}]|\]|\[|\/|\\\|\"|\|+$/.test(value)) {
    callback(new Error(ruledef.symbol));
  } else {
    callback();
  }
};

const validateChar = (rule, value, callback) => {
  value = replaceHandle(value);
  if (value && value.length > 32) {
    callback(new Error(ruledef.character_string));
  } else if (value && !/^[ \'.,:;*?~`!@#$%^&+=)(<>{}\d+a-zA-z]|\]|\[|\/|\\\|\"|\|+$/.test(value)) {
    callback(new Error(ruledef.character_string));
  } else {
    callback();
  }
};

const validateTime = (rule, value, callback) => {
  value = replaceHandle(value);
  if (value && /[\u4e00-\u9fa5]/.test(value)) {
    callback(new Error(ruledef.time));
  } else {
    callback();
  }
};
const validateDate = (rule, value, callback) => {
  value = replaceHandle(value);
  if (value && /[\u4e00-\u9fa5]/.test(value)) {
    callback(new Error(ruledef.date));
  } else {
    callback();
  }
};

const validatePhoneNum = (rule, value, callback) => {
  value = replaceHandle(value);
  if (value.length > 17) {
    callback(new Error(ruledef.phone_number));
  } else if (value && /[\u4e00-\u9fa5]/.test(value)) {
    callback(new Error(ruledef.phone_number));
  } else {
    callback();
  }
};

const validateCarNum = (rule, value, callback) => {
  value = replaceHandle(value);
  if (value && value.length > 8) {
    callback(new Error(ruledef.car_number));
  } else {
    callback();
  }
};

const validateName = (rule, value, callback) => {
  value = replaceHandle(value);
  if (value && value.length > 20) {
    callback(new Error(ruledef.name));
  } else {
    callback();
  }
};

const validatePhrase = (rule, value, callback) => {
  value = replaceHandle(value);
  if (value && value.length > 5) {
    callback(new Error(ruledef.phrase));
  } else if (value && !/[\u4e00-\u9fa5]/.test(value)) {
    callback(new Error(ruledef.phrase));
  } else {
    callback();
  }
};

export const subrules = {
  thing: [
    {
      validator: validateThing,
      required: false,
      max: 20,
      trigger: "blur",
      message: ruledef.thing
    }
  ],
  number: [{ validator: validateNumber, required: false, trigger: "blur" }],
  letter: [{ validator: validateLetter, required: false, trigger: "blur" }],
  symbol: [{ validator: validateSymbol, required: false, trigger: "blur" }],
  character_string: [{ validator: validateChar, required: false, trigger: "blur" }],
  time: [{ validator: validateTime, required: false, trigger: "blur" }],
  date: [{ validator: validateDate, required: false, trigger: "blur" }],
  amount: [{ required: false, trigger: "blur" }],
  phone_number: [{ validator: validatePhoneNum, required: false, trigger: "blur" }],
  car_number: [{ validator: validateCarNum, required: false, trigger: "blur" }],
  name: [{ validator: validateName, required: false, trigger: "blur" }],
  phrase: [{ validator: validatePhrase, required: false, trigger: "blur" }],
  sceneDesc: [{ required: true, trigger: "change", message: "请输入场景说明" }],
  CmsType: [{ required: true, trigger: "change", message: "请选择跳转地址" }]
};

export const includes = {
  thing: [1, 2],
  number: [1, 2],
  letter: [1, 2],
  symbol: [1, 2],
  character_string: [1, 2],
  time: [1, 2],
  date: [1, 2],
  amount: [1, 2],
  phone_number: [1, 2],
  car_number: [1, 2],
  name: [1, 2],
  phrase: [1, 2]
};

//处理业务字段和基础字段
export function getFieldsHandle(eventargs, baseargs) {
  let eventarr = [];
  eventargs.forEach(item => {
    let { argDesc: desc, argName: name, argType: type, argLabel: label, ruleTypes } = item;
    eventarr.push({ name, desc, type, label, ruleTypes });
  });
  let arr = baseargs.concat(eventarr),
    labelfields = {},
    labels = {},
    fields = {};
  arr.forEach(item => {
    fields[item.name] = item.desc;
    labels[item.name] = item.label;
    labelfields[item.label] = item.name;
  });

  return { eventarr, baseargs, fields, labels, labelfields };
}

//文本框输入的字段转换成显示内容(关键词转换成显示的内容,{{商品名称}}->一把伞)
export function inputTransText(newvalue, fields) {
  let arr = newvalue.match(/{{[^}{]*}}/gi);
  arr = arr ? arr : [];
  arr.forEach(item => {
    let name = item.match(/{{(.*)}}/)[1],
      val = fields[name] || "";
    newvalue = newvalue.replace(new RegExp(item, "gi"), val);
  });
  return newvalue;
}

//label转换成字段（{{productName}}->{{商品名称}}）
export function labelTransKeyWords(newvalue, labelfields) {
  let arr = newvalue.match(/{{[^}{]*}}/gi);
  arr = arr ? arr : [];
  arr.forEach(item => {
    let name = item.match(/{{(.*)}}/)[1],
      val = labelfields[name] || "";
    newvalue = newvalue.replace(new RegExp(`{{${name}}}`, "gi"), `{{${val}}}`); //只是把productName换成关键字，不是{{productName}}
  });
  return newvalue;
}

//字段换成label(业务字段转换成label,比如'{{商品名称}}->{{ProductName}}')
export function inputTransLabel(newvalue, labels) {
  let arr = newvalue.match(/{{[^}{]*}}/gi);
  arr = arr ? arr : [];
  arr.forEach(item => {
    let name = item.match(/{{(.*)}}/)[1],
      label = labels[name] || "";
    newvalue = newvalue.replace(new RegExp(item, "gi"), `{{${label}}}`);
  });
  return newvalue;
}
