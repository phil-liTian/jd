const app = getApp();
import _interface from './interface';
import Ajax from './ajax.js';
function getMenuButton(){
  let {
    top,
    right,
    width,
    height
  } = wx.getMenuButtonBoundingClientRect()
  return top?top:48;
}

// 时间转换
const timestampToTime = s => {
  
  var h = Math.floor(s / 3600 % 24);
  var min = Math.floor(s / 60) % 60;
  var sec = s % 60;
  h = add(h);
  min = add(min);
  sec = add(sec);
  return {
    h:h,
    min:min,
    sec:sec,
  }
 }
  
 // 添 0
 const add = m => {
  return m < 10 ? '0' + m : m
 }

 const timestampToYear = timestamp=> {
  let t = Number(timestamp);
  if(typeof t !== 'number' || !t)return timestamp;
  var date = new Date(t * 1000);
  var Y = date.getFullYear() + '-';
  var M = (date.getMonth()+1).toString().padStart(2,'0') + '-';
  var D = (date.getDate()).toString().padStart(2,'0') + ' ';
  var h = (date.getHours()).toString().padStart(2,'0') + ':';
  var m = (date.getMinutes()).toString().padStart(2,'0') + ':';
  var s = (date.getSeconds()).toString().padStart(2,'0');
  return Y+M+D+h+m+s;
}

function debounce(fn, interval) {
  var timer;
  var gapTime = interval || 1000;//间隔时间，如果interval不传，则默认1000ms
  return function() {
    clearTimeout(timer);
    var context = this;
    var args = arguments;//保存此处的arguments，因为setTimeout是全局的，arguments不是防抖函数需要的。
    timer = setTimeout(function() {
      fn.call(context,args);
    }, gapTime);
  };
}

function getNetWorkType(){
  return new Promise((resolve,rejecct)=>{
    wx.getNetworkType({
      success (res) {
        const networkType = res.networkType;
        resolve(networkType)
      },
      fail(){
        resolve(null)
      }
    })
  })
}

async function eventTrackingGlobalData(){
  const deviceInfo = wx.getDeviceInfo();
  const deviceInfoList = deviceInfo.system.split(' ') || [];
  let pages = getCurrentPages()
  let data = {
    user_id:app.JGlobalData.userInfo?.memberId || '暂无',
    app_name:app.JGlobalData.miniapp,
    app_version:1,
    local_time:new Date().getTime(),
    network:await getNetWorkType(),
    os:deviceInfoList[0] || deviceInfo.system,
    os_version:deviceInfoList[1] || deviceInfo.system,
    sdk_version:1,
    url:pages[pages.length - 1].route,
    refer_url:pages.length > 1?pages[pages.length - 2].route : '',
  }
  return new Promise((resolve,reject)=>{
    resolve(data);
  })
  

}

async function eventTracking(params={}){
  let res = await eventTrackingGlobalData();
  let data = {
    ...res,
    ...params,
    Authorization:app.JGlobalData.token||'',
  }
  console.log(data,'-------埋点数据--------');
  try{
    let res = await new Ajax({
      path: _interface.eventTrack,
      data: {
        ...data
      },
      isEvent:true,
    })
  }catch(err){}
}

export {
  getMenuButton,
  timestampToTime,
  timestampToYear,
  debounce,
  eventTracking
}