import {requestUrl} from "./global.js";//相关配置文件
const app = getApp();
export default class Ajax
{
  /**
   * options中的参数
   * {
   *  data:object类型，
   *  reqtype:undefined,//默认为undefined，表示请求类型是POST
   *  contentType: undefined,//默认为undefined，表示发送内容类型是application/json
   *  path:'',//接口地址，默认为空
   * }
   * 
   */
  constructor(param){
    if (typeof param!='object') 
    {
      console.log('请传入Object类型的参数')
      return
    }
    let options = {
      data:{},//默认为空，表示不传任何参数
      reqtype:undefined,//默认为undefined，表示请求类型是POST
      contentType: undefined,//默认为undefined，表示发送内容类型是application/json
      path:'',//接口地址，默认为空
    }
    if (typeof param == 'object')
    {
      options = Object.assign(options, param)
    } 
    //加密算法
    //  options.data.uid = getApp().globalData.ajaxUid || ''
     let promise = new Promise((resolve, reject)=>{
       this.requestTask=this.ajax(options, resolve, reject)
     })
   
     return promise
  }
  ajax(options, resolve, reject){
    const requestTask = wx.request({
      url: requestUrl + options.path,//请求地址+接口 application/x-www-form-urlencoded
      data: options.data,
      method: options.reqtype || 'POST', // OPTIONS, GET, HEAD, POST, PUT, DELETE, TRACE, CONNECT
      header: {
        "Authorization": getApp().JGlobalData.token||'',
        "MiniApp": getApp().JGlobalData.miniapp||'',
        "Platform": 'miniapp',
        "Content-Type": options.contentType == undefined ? "application/json" : "application/x-www-form-urlencoded"
        //"Content-Type": options.contentType == undefined ? "application/x-www-form-urlencoded" : " application/json"
      },
      dataType: 'JSON',
      success: (res)=> {
        if(options.isEvent)return;
        if (res.statusCode == 200) {
          let _res = res.data;
          if (typeof _res == "string" && _res != '') {
            _res = JSON.parse(_res.trim())
          }
          if (_res.code == 200 || _res.code == 0) {
            
            resolve(_res)
          }
          else if (_res.code == 700) {
            // getApp().wxLogin().then(res => {
            //   getApp().globalData.ajaxToken = res.data.token;
            //   getApp().globalData.ajaxUid = res.data.uid
            //   this.ajax(options, resolve, reject)
            // })
          }
          else {
            wx.hideLoading()
            wx.showToast({
              title: _res.message || _res.msg || '网络不稳定',
              icon: 'none',
              duration: 2000
            })
            console.log({
              '类型':'错误信息',
              '接口地址':options.path,
              '错误信息error':_res.error,
              '错误信息msg':_res.msg,
              '参数':options.data || {},
              'Authorization':getApp().JGlobalData.token,
              'MiniApp':getApp().JGlobalData.miniapp,
            })
            resolve(_res)
          }
        }
        else {
          //执行获取数据失败
          wx.hideLoading()
          wx.showToast({
            title: '网络不稳定',
            icon: 'none',
            duration: 2000
          })
          reject('fail')
        }
        // 取消请求任务
        if (requestTask) {
          requestTask.abort()
        }
      },
      fail:function (err) {
        if(options.isEvent)return;
        //直接请求服务器失败
        wx.hideLoading()
        wx.showToast({
          title: '网络不稳定',
          icon: 'none',
          duration: 2000
        })
        reject(err);
        
      },
      //无论是否请求成功，都会执行此回调
      complete: function (res) {
  
      }
    });
    return requestTask
  }

}