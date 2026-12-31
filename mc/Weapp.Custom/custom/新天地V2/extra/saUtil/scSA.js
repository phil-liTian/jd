/** 神策 statistics埋点 */
var scsa = require('./sensorsdata.custom.min.js')
const common = require('../../utils/common.js')
const eventConfig = require('./eventConfig.js')
var server_url=`https://data-itiandi-cn.mallcoo.net/sa?project=${wx.getAccountInfoSync().miniProgram.envVersion ===  'release' ? 'production' : 'test'}`
console.log(server_url,'server_url')
scsa.setPara({
  name: 'sensors',
  server_url: server_url, // 数据接收地址
  show_log: true,
  autoTrack: false,
  use_client_time: {
    $time: new Date(),
  },
  allow_amend_share_path: false,
})
var storageUid = 0
var storageUUid = ''
var userInfo = {}
var refreshDate = null
// 分享参数记录
var share_depth = 0,
  share_distinct_id = ''
var cancelAuthorizationCookie = 'DZ_cancelAuthorization' // 记录拒绝授权的点
var sa = {
  publicData: function (commonData) {
    var data = {
      platform_type: 'MiniProgram', // 平台类型
      app_name: 'iTiandi', // 平台名称
      vip_class: userInfo.vip_class, // 会员等级
      points: userInfo.points, // 当前积分
      open_id: commonData.user.wxMiniOpenId, // openid
      project_name: commonData.basic.mid, // 商场名称
    }
    return data
  },
  restructData: function (commonData) {
    // 格式化页面埋点的数据
    var pageUrl = commonData.page.pageUrl
    var data = {
      $scene: commonData.visit.scene, // 启动场景
      $url_query: pageUrl && pageUrl.indexOf('?') > -1 ? pageUrl.substring(pageUrl.indexOf('?') + 1) : undefined, // 页面参数
      $url_path: commonData.visit.mrk, // 地址（h5）
      $referrer: commonData.visit.pmrk, // 前向地址
      page_title:commonData.page.pageTitle,
      page_signId:commonData.page.signId,
    }
    return data
  },
  restructUserData: function (obj) {
    // 格式化用户数据
    var data = {
      name: obj.UserName,
      gender: obj.Gender == 1 ? '男' : obj.Gender == 2 ? '女' : '',
      yearOfBirth: obj.Birthday == null ? 0 : common.dateFormat(obj.Birthday, 'yyyy'),
      birthday: obj.Birthday,
      Email: obj.Email,
      phoneNumber: obj.Mobile,
      nickName: obj.NickName,
      vip_class: obj.CardTitle,
      points: obj.Bonus,
      member_id: obj.RefID,
      register_time:obj.RegisterTime,
    }
    userInfo = data
    return data
  },
  setUserProfile: function (uuid, uid, openid) {
    let res = new Promise(function (resolve, reject) {
      // 格式化
      console.log(`storageUUid值对比：${storageUUid},${uuid}`)
      if (storageUUid != uuid) {
        scsa.setOpenid(uuid)
        scsa.init()
        storageUUid = uuid
      }
      // uid发生变化
      console.log(`storageUid值对比:${storageUid},${uid}`)
      if (storageUid != uid) {
        scsa.login(uid)
        storageUid = uid
        sa.setOpenid(uid, openid)
      }

      // 像神策提交用户信息
      console.log(`setProfile：页面固定值：${storageUid},${refreshDate}`, `判断结果：${storageUid != 0 && (refreshDate == null || sa.timeDifference() >= 30)}`)
      if (storageUid != 0 && (refreshDate == null || sa.timeDifference() >= 30)) {
        let postData = {
          MallID: getApp().globalData.mallId,
        }
        common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetUserAndMallCard`, postData, {
          successCallback: function (res) {
            sa.restructUserData(res.d)
            // scsa.setProfile(userInfo);
            if (storageUid != 0 && (refreshDate == null || sa.timeDifference() >= 30)) {
              scsa.setProfile(userInfo)
              refreshDate = new Date()
            }
            resolve()
          },
          errorCallback: function (res) {
            console.log('GetUserAndMallCard----获取用户信息失败')
            resolve()
          },
          tokenInvalid:function (){
            console.log('GetUserAndMallCard----tokenInvalid获取用户信息失败')
            resolve()
          },
        })
      } else {
        resolve()
      }
    })
    return res
  },
  // /获取时间差
  timeDifference: function () {
    var nowDate = new Date()
    var diff = Math.floor((nowDate.getTime() - refreshDate.getTime()) / (60 * 1000))
    console.log(nowDate.getTime() - refreshDate.getTime(), diff, '-----时间差-----')
    return diff
  },
  setShareInfo: function (sampshare) {
    console.log(sampshare, 'sampshare的值')
    if (sampshare) {
      var sampshareJson = JSON.parse(decodeURIComponent(sampshare))
      share_depth = sampshareJson.d
      share_distinct_id = sampshareJson.i
    }
  },
  getShareInfo: function (pagePath) {
    return JSON.stringify({
      i: scsa.store.getDistinctId() || '\u53d6\u503c\u5f02\u5e38',
      p: pagePath,
      d: sa.getShareDepth(),
    })
  },
  getShareDepth: function () {
    console.log('getShareDepth本地存储share的值：', share_depth, share_distinct_id)
    if ('number' === typeof share_depth && 0 !== share_depth) {
      var t = scsa.store.getDistinctId(),
        e = scsa.store.getFirstId()
      console.log('getShareDepth本地存储用户的值：', t, e)
      return !share_distinct_id || (share_distinct_id !== t && share_distinct_id !== e) ? share_depth + 1 : share_depth
    }
    return 1
  },
  // 插入openid
  setOpenid: function (uid, openid) {
    let postData = {
      AppId: getApp().globalData.appId,
      OpenId: openid,
      uid: uid,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/xtd/SetWeixinMiniUser`, postData, {
      successCallback: function (res) {
        console.log('添加小程序appid和openid成功')
      },
      errorCallback: function (res) {
        console.log('添加小程序appid和openid失败')
      },
    })
  },
  getAuthScene: function (openid, callbackfunction) {
    let postData = {
      AppId: getApp().globalData.appId,
      OpenId: openid,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/xtd/GetWeixinMiniUserState`, postData, {
      successCallback: function (res) {
        var auth_scene = '首次进入'
        if (common.getCookie(cancelAuthorizationCookie) == '1') {
          auth_scene = '取消授权'
        }
        if (res.d == 2) {
          auth_scene = '登录过期'
        }
        if (typeof callbackfunction === 'function') {
          callbackfunction(auth_scene)
        }
      },
      errorCallback: function (res) {
        console.log('获取小程序appid和openid失败')
      },
    })
  },
  onLaunchExecute: function (commonData) {
    Promise.all([sa.setUserProfile(commonData.visit.uuid, commonData.user.uid, commonData.user.wxMiniOpenId)])
      .then(() => {
        // 小程序启动
        console.log('小程序启动传入参数：', commonData)
        var options = wx.getLaunchOptionsSync()
        console.log('小程序启动参数options：', options)
        sa.setShareInfo(options.query.sampshare)
        var pageUrl = commonData.page.pageUrl
        scsa.quick('appLaunch', options, {
          $url_path: commonData.visit.mrk,
          $url_query: pageUrl && pageUrl.indexOf('?') > -1 ? pageUrl.substring(pageUrl.indexOf('?') + 1) : undefined,
          $scene: commonData.visit.scene,
          ...sa.publicData(commonData),
        })
      })
      .catch(error => {
        console.log('onLaunchExecute=>sa.setUserProfile失败：', error)
      })
  },
  onAppShowExecute: function (commonData) {
    Promise.all([sa.setUserProfile(commonData.visit.uuid, commonData.user.uid, commonData.user.wxMiniOpenId)])
      .then(() => {
        // 小程序进入前台
        var pageUrl = commonData.page.pageUrl
        if (wx.canIUse('getEnterOptionsSync')) {
          var options = wx.getEnterOptionsSync()
          console.log('小程序onAppShow参数options：', options)
          sa.setShareInfo(options.query.sampshare)
          scsa.quick('appShow', options, {
            $url_path: commonData.visit.mrk,
            $url_query: pageUrl && pageUrl.indexOf('?') > -1 ? pageUrl.substring(pageUrl.indexOf('?') + 1) : undefined,
            $scene: commonData.visit.scene,
            ...sa.publicData(commonData),
          })
        } else {
          console.log('小程序版本过低不支持getEnterOptionsSync方法')
          var data = {
            $scene: commonData.visit.scene, // 启动场景
            $url_query: pageUrl && pageUrl.indexOf('?') > -1 ? pageUrl.substring(pageUrl.indexOf('?') + 1) : undefined, // 页面参数
            $url_path: commonData.visit.mrk, // 地址（h5）
            $utm_campaign: pageUrl && pageUrl.indexOf('?') > -1 ? common.getQueryString(pageUrl, '$utm_campaign') : undefined, // 广告系列名称
            $utm_source: pageUrl && pageUrl.indexOf('?') > -1 ? common.getQueryString(pageUrl, '$utm_source') : undefined, // 广告系列来源
            $utm_medium: pageUrl && pageUrl.indexOf('?') > -1 ? common.getQueryString(pageUrl, '$utm_medium') : undefined, // 广告系列媒介
            $utm_term: pageUrl && pageUrl.indexOf('?') > -1 ? common.getQueryString(pageUrl, '$utm_term') : undefined, // 广告系列字词
            $utm_content: pageUrl && pageUrl.indexOf('?') > -1 ? common.getQueryString(pageUrl, '$utm_content') : undefined, // 广告系列内容
          }
          var data = { ...sa.publicData(commonData), data }
          console.log('小程序进入前台格式化之后的参数：', data)
          scsa.track('$MPShow', data)
        }
      })
      .catch(error => {
        console.log('onAppShowExecute=>sa.setUserProfile失败：', error)
      })
  },
  onAppHideExecute: function (commonData) {
    Promise.all([sa.setUserProfile(commonData.visit.uuid, commonData.user.uid, commonData.user.wxMiniOpenId)])
      .then(() => {
        // 小程序进入后台
        scsa.quick('appHide', {
          $url_path: commonData.visit.mrk,
          ...sa.publicData(commonData),
        })
      })
      .catch(error => {
        console.log('onAppHideExecute=>sa.setUserProfile失败：', error)
      })
  },
  onShareExecute: function (commonData, shareDate) {
    var data = { ...sa.publicData(commonData), page_title: commonData.page.pageTitle, $share_depth: sa.getShareDepth(), $url_path: commonData.visit.mrk }
    console.log('分享格式化之后的参数：', data)
    scsa.track('$MPShare', data)
    shareDate.path = shareDate.path.indexOf('?') === -1 ? `${shareDate.path}?` : '&' !== shareDate.path.slice(-1) ? `${shareDate.path}&` : ''
    shareDate.path = `${shareDate.path}sampshare=${encodeURIComponent(sa.getShareInfo(commonData.visit.mrk))}`
    console.log('返回拼接后的分享返回值：', shareDate)
    return shareDate
  },
  onPageShowExecute: function (commonData) {
    Promise.all([sa.setUserProfile(commonData.visit.uuid, commonData.user.uid, commonData.user.wxMiniOpenId)])
      .then(() => {
        // 页面浏览事件
        var data = { ...sa.publicData(commonData), ...sa.restructData(commonData) }
        console.log('页面浏览格式化之后的参数：', data)
        scsa.track('$MPViewScreen', data)
      })
      .catch(error => {
        console.log('sa.setUserProfile失败：', error)
        return data
      })
  },
}
// 页面浏览埋点
sa.execute = function (commonData) {
  sa.onPageShowExecute(commonData)
}
// 全局埋点
sa.executeGlobalEvent = function (commonData, eventName, data) {
  console.log('全局传入参数：', 'commonData:', commonData, 'eventName:', eventName, 'data:', data)
  if (commonData) {
    // 全局事件
    switch (eventName) {
    case 'onLaunch':
      sa.onLaunchExecute(commonData)
      break
    case 'onAppShow':
      sa.onAppShowExecute(commonData)
      break
    case 'onAppHide':
      sa.onAppHideExecute(commonData)
      break
    case 'onShare':
      sa.setUserProfile(commonData.visit.uuid, commonData.user.uid, commonData.user.wxMiniOpenId)
      return sa.onShareExecute(commonData, data)
    default:
    }
  }
}
// /动作事件埋点
// eventArgs:埋点字段以SCSA开头,eg:SCSA:{"eventName":"search_column","eventData":{"page_url":"$page_url"}}
sa.executeEvent = function (commonData, eventArgs) {
  console.log('动作事件埋点事件:', commonData, eventArgs)
  if(eventArgs.eventargs){
    eventArgs=eventArgs.eventargs
  }else if(eventArgs.eventarg){
    eventArgs=eventArgs.eventarg
  }
  console.log('动作事件埋点事件1:', commonData, eventArgs)
  console.log(typeof eventArgs)
  if (typeof eventArgs === 'object') {
    // 来源于标准车场
    var eventName = null
    var privateData = {}
    for (var key in eventArgs) {
      if (key == '_btnEvent') {
        // 事件名称?除去事件名称都是参数
        eventName = eventArgs[key]
      } else {
        console.log('key:',key)
        console.log('eventArgs[key]:',eventArgs[key])
        privateData[key] = eventArgs[key]
      }
    }
    console.log('动作事件埋点事件2:', commonData, eventArgs)
    if (!eventName) {
      console.log('功能事件名称不能为空')
      return
    }
    console.log(privateData,'privateData')
    if (eventName == 'confirm_nontouch') {
      // 确认开启无感停车按钮特殊处理
      var discount_list = []
      if (privateData.discount_list) {
        privateData.discount_list.forEach(function (item) {
          if (item.isCheck) {
            discount_list.push(item.name)
          }
        })
        delete(privateData['discount_list'])
      }
      privateData.disount_list=discount_list
    }
    var events = eventConfig.getEventConfigByName(eventName)
    if (!events) {
      console.log('没有对应的功能事件配置', eventName)
      return
    }
    var data = { ...sa.publicData(commonData), ...privateData }
    console.log('点击事件格式化之后的参数：', data)
    scsa.track(eventName, data)
    return
  }
  if (eventArgs) {
    var paraStr = eventArgs
    if (paraStr) {
      var paraJson ={}
      try{
        paraJson = JSON.parse(paraStr)
      }catch{

      }
      var eventKey = paraJson['eventKey']
      if (eventKey == 1) {
        // 特殊处理登录部分
        sa.getAuthScene(commonData.user.wxMiniOpenId, function (auth_scene) {
          var privateData = paraJson['eventData']
          var data = { ...sa.publicData(commonData), ...privateData, ...{ auth_scene: auth_scene } }
          console.log('点击事件格式化之后的参数：', data)
          if (privateData.authorize_yn) {
            common.removeCookie(cancelAuthorizationCookie)
          } else {
            common.setCookie(cancelAuthorizationCookie, '1', 365)
          }
          scsa.track('wc_authorization', data)
        })
        return
      }
      if (eventKey == 'imageText') {
        // 如果事件是图文模板特殊处理
        var privateData = paraJson['eventData']
        if (commonData.visit.mrk == 'wsk_home/') {
          var data = { ...sa.publicData(commonData), ...{ event_type: 'click', position_id: privateData.position_id, icon_name: privateData.icon_name } }
          console.log('点击事件格式化之后的参数：', data)
          scsa.track('home_icon', data)
          // //首页
          // if (privateData.length == 1) {
          //   //单图文模板
          //   var data = { ...sa.publicData(commonData), ...{ event_type: 'click', page_url: commonData.visit.mrk } }
          //   scsa.track('special_banner', data)
          // } else if (privateData.length == 3) {
          //   //三图文模板
          //   var icon_name = eventConfig.getRouteName(privateData.Url)
          //   if (icon_name) {
          //     var data = { ...sa.publicData(commonData), ...{ event_type: 'click', position_id: privateData.position_id, icon_name: icon_name } }
          //     console.log('点击事件格式化之后的参数：', data)
          //     scsa.track('home_icon', data)
          //   } else {
          //     console.log('没有匹配到链接')
          //   }
          // }
        } else if (commonData.visit.mrk == 'wsk_user/center') {
          // 个人中心
          if (privateData.length == 1) {
            // 单图文模板
            var rule = 'mallcoo.cn\\/a\\/user\\/\\d*\\/cardinfo'
            let catchRule = privateData.Url && new RegExp(rule, 'i').exec(privateData.Url)
            if (catchRule) {
              var data = { ...sa.publicData(commonData), ...{ event_type: 'click' } }
              console.log('点击事件格式化之后的参数：', data)
              scsa.track('my_ppinfo_banner', data)
            }
          }
        }
        return
      }
      // 根据eventkey匹配事件，如果没有就不用执行
      if (eventKey) {
        var events = eventConfig.getEventConfigByKey(eventKey)
        console.log('匹配到的参数：', events)
        if (events) {
          // 取参数
          var privateData = {}
          if (paraJson['eventData']) {
            var paraDataJson = paraJson['eventData']
            for (var key in paraDataJson) {
              var value = paraDataJson[key]
              if (typeof value === 'string' && value.startsWith('$')) {
                privateData[key] = eventConfig.getCommonDataBykey(commonData, value)
              } else {
                privateData[key] = value
              }
            }
          }
          // 循环事件
          events.forEach(item => {
            var eventName = item.eventName
            var eventData = item.eventData || {}
            for (var key in eventData) {
              var value = eventData[key]
              if (typeof value === 'string' && value.startsWith('$')) {
                eventData[key] = eventConfig.getCommonDataBykey(commonData, value)
              } else {
                eventData[key] = value
              }
            }
            var data = { ...sa.publicData(commonData), ...privateData, ...eventData }
            console.log('点击事件格式化之后的参数：', data)
            scsa.track(eventName, data)
          })
        }
      }
    }
  }
}
module.exports = sa
