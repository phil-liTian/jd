
const constObject = () =>{ 
  const app = getApp();
  return {
    siteDomain_Map_WebSite: `${app.globalData.domain}a/map/`,
    apiDomain: `${app.globalData.domain}api/cinema/`,//'http://cinema1.api-t.mallcoo.cn/',
    mDomain: `${app.globalData.domain}a/cinema/${app.globalData.mallId}/`,
    pageSize: 10,
  }
}

const apiPrefix = (url) => {
  const app = getApp();
  return `${app.globalData.domain}api/cinema/${url}`;
}

const trim = (str) => {
  return str.replace(/(^\s*)|(\s*$)/g, "");

}

const frontOneHour = (str ,fmt) => {
  if(str == null){
    return '';
  }
  str = str.replace(new RegExp('-', 'g'), '/');
  var currentTime = new Date(new Date(str).getTime())
  //console.log(currentTime) // Wed Jun 20 2018 16:12:12 GMT+0800 (中国标准时间)
  var o = {
    'M+': currentTime.getMonth() + 1, // 月份
    'd+': currentTime.getDate(), // 日
    'h+': currentTime.getHours(), // 小时
    'm+': currentTime.getMinutes(), // 分
    's+': currentTime.getSeconds(), // 秒
    'q+': Math.floor((currentTime.getMonth() + 3) / 3), // 季度
    'S': currentTime.getMilliseconds() // 毫秒
  }
  if (/(y+)/.test(fmt)) fmt = fmt.replace(RegExp.$1, (currentTime.getFullYear() + '').substr(4 - RegExp.$1.length))
  for (var k in o) {
    if (new RegExp('(' + k + ')').test(fmt)) fmt = fmt.replace(RegExp.$1, (RegExp.$1.length === 1) ? (o[k]) : (('00' + o[k]).substr(('' + o[k]).length)))
  }
  return fmt
}

const showTimeFormat = (str) => {
  return frontOneHour(str, 'hh:mm');
}

const newGoToPage = (url, routetype) => {
  var len = getCurrentPages().length;
  console.log('newGoToPage', len);
  if (len >= 10) {
    routetype = 'redirectTo';
  }
  var common = require("../../../utils/common.js");
  common.goRoutePage(url, (routetype || "navigateTo"), false, true);
}

const getStrSplit = (str, spl, num) =>{
  let strInput = str || '', sp = spl || '|', len = num || 1,result = '';
  if(strInput != ''){
    let arr = strInput.split(sp), length = arr.length;
    for(let i =0;i<length && i< len; i++){
      let item = arr[i];
      result += `${item}${len == 1 ? '': sp}`;
    }
  }
  return result;
}

//按照有效数字位数进行四舍五入，默认6位有效数字
const signFigures =  (num, rank) => {
  rank = rank || 10;
  if (!num) return (0);
  let sign = num / Math.abs(num), number = num * sign, temp = rank - 1 - Math.floor(Math.log10(number)), ans = 0.0;
  if (temp > 0) {
    ans = parseFloat(number.toFixed(temp));
  }
  else if (temp < 0) {
    ans = Math.round(number / Math.pow(10, temp)) * temp;
  }
  else {
    ans = Math.round(number);
  }
  return (ans * sign);
};

const priceToYuan = (price, isNeed) => {
  let x = parseFloat(price / 100.0).toFixed(2), isNeedD = isNeed || false;
  if(isNeed){
    return x;
  }
  let f = Math.round(x * 100) / 100;
  let s = f.toString();
  return s;

  //return parseFloat(price / 100.0).toFixed(2)
} 

const formatVCode = (str) => {
  return str.replace(/\s/g, '').replace(/(.{4})/g, "$1 ");
}

const isToday = (date) => {
  //Code goes here.
  var d = new Date(date.toString().replace(/-/g, "/"));
  var todaysDate = new Date();
  return (d.setHours(0, 0, 0, 0) == todaysDate.setHours(0, 0, 0, 0));
}

// 服务费显示C端控制，mallIDList存放显示服务费的商场mallID
const hasServiceFee = (mallID) => {
  let mallIDList = [10008];
  return mallIDList.indexOf(mallID) > -1;
}

module.exports = {
  constObject: constObject,
  apiPrefix: apiPrefix,
  trim: trim,
  showTimeFormat: showTimeFormat,
  getStrSplit: getStrSplit,
  signFigures: signFigures,
  priceToYuan: priceToYuan,
  newGoToPage: newGoToPage,
  formatVCode: formatVCode,
  isToday: isToday,
  hasServiceFee: hasServiceFee
}