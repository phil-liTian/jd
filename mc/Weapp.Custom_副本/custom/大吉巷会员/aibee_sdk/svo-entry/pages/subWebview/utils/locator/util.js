import { promisifyAll } from 'miniprogram-api-promise';

const wxp = {}
promisifyAll(wx, wxp)

const formatTime = date => {
  const year = date.getFullYear()
  const month = date.getMonth() + 1
  const day = date.getDate()
  const hour = date.getHours()
  const minute = date.getMinutes()
  const second = date.getSeconds()

  return [year, month, day].map(formatNumber).join('-') + ' ' + [hour, minute, second].map(formatNumber).join(':')
}

const formatNumber = n => {
  n = n.toString()
  return n[1] ? n : '0' + n
}

const translateToMajorAndBattery = (number) => {
  const binary = parseInt(number).toString(2)
  const padLeftToSexTeen = `${Array(16 - binary.length + 1).join(0)}${binary}`
  // 高4位 乘以 10 为电量值
  const battery = parseInt(padLeftToSexTeen.slice(0, 4), 2) * 10
  const major = parseInt(padLeftToSexTeen.slice(4, 16), 2)
  return [ battery, major ]
}

const getValidDeviceName = (model) => {
  const reg = /^([^<(\[{$]*)(.*)$/;
  return model.replace(reg, "$1").replace(/\s+/g, "");
}

const generateID = () => {
  const id = 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(/[xy]/g, function (c) {
    let r = Math.random() * 16 | 0,
      v = c === 'x' ? r : (r & 0x3 | 0x8);
    return v.toString(16);
  });
  return id;
}

const getQueryParam = (str, key) => {
  var res = str.match(new RegExp('[\?\&]' + key + '=([^\&\/\#]+)', 'i'));
  return res ? res[1] : '';
}

module.exports = {
  formatTime,
  wxp,
  translateToMajorAndBattery,
  getValidDeviceName,
  generateID,
  getQueryParam
}
