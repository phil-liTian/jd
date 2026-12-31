import util from './util.js'

//  登录注册添加相关参数处理返回
//  目前根据 redirecturl以及上一个几面的来源处理  nowOptionsData为当前页面的url的参数 优先取当前页面的opsid&opsdata 没有再取后面的
function addParametsForLoginAndOpencard (currentpages, redirectUrl = '', nowOptionsData = {}, routeConfig) {
  var fixurl = redirectUrl
  var returandata = {}
  if (!util.isNullOrEmpty(nowOptionsData._ops_id)) {
    returandata.ops_id = nowOptionsData._ops_id
    if (!util.isNullOrEmpty(nowOptionsData._ops_data)) {
      returandata.ops_data = nowOptionsData._ops_data
    }
    return returandata
  }
  //如果重定向url 为空则利用界面堆栈查找上一个界面 重定向url 优先
  if (util.isNullOrEmpty(redirectUrl)) {
    if (currentpages.length > 1 && !util.isNullOrEmpty(currentpages[currentpages.length - 2])) {
      fixurl = currentpages[currentpages.length - 2].pageUrl
      fixurl = decodeURIComponent(fixurl)
      if (fixurl.indexOf('?') > 0) {
        var parametsStr = fixurl.substring(fixurl.indexOf('?') + 1)
        var parametsArr = []
        if (parametsStr.indexOf('redirectUrl') > -1) {
          parametsArr = parametsStr.split('&')
          if (parametsArr.length > 0) {
            for (var i in parametsArr) {
              if (parametsArr[i].indexOf('redirectUrl') > -1) {
                fixurl = parametsArr[i].substring(parametsArr[i].indexOf('=') + 1)
              }
            }
            returandata = checkparametsName(fixurl, getparamets(fixurl), routeConfig)
          }
        } else {
          //没有if(fixurl.indexOf('/obc') < 0  )
          returandata = checkparametsName(fixurl, currentpages[currentpages.length - 2].options, routeConfig)
        }
      } else {
        returandata = checkparametsName(fixurl, currentpages[currentpages.length - 2].options, routeConfig)
      }
    } else {
      return { ops_id: 99999, ops_data: '' }
    }
  } else {
    returandata = checkparametsName(fixurl, getparamets(fixurl), routeConfig)
  }
  return returandata
}
function getparamets (fixurl) {
  var options = {}
  var parametsArr = []
  if (fixurl.indexOf('?') > 0) {
    parametsArr = fixurl.substring(fixurl.indexOf('?') + 1).split('&')
    if (parametsArr.length > 0) {
      for (var i in parametsArr) {
        options[parametsArr[i].split('=')[0]] = parametsArr[i].split('=')[1]
      }
    }
  }
  return options
}
function checkparametsName (checkurl, options, routeConfig) {
  var opsid = 0
  var opsdata = ''
  if (options._ops_id) { // 页面路径上的_ops_id参数优先，一旦有就直接锁定业务来源
    opsid = options._ops_id
    opsdata = options._ops_data
  } else { // 根据路由规则确定业务来源
    if (!util.isNullOrEmpty(checkurl)) {
      let isMatchRouteConfig = false
      // 先根据routeConfig中的映射规则匹配
      for (var i = 0; i < routeConfig.length; i++) {
        if(!(checkurl.includes('mallcoo.'))){
          break;
        }
        var catchRule = new RegExp(routeConfig[i].rule, "i").test(checkurl);
        var catchShortRule = routeConfig[i].shortRule && new RegExp(routeConfig[i].shortRule, "i").test(checkurl);
        if (catchRule || catchShortRule) {
          isMatchRouteConfig = true // 明确是小程序内部页面
          opsid = routeConfig[i].meta?.businessSrc || 0
          if (routeConfig[i].meta?.hasRef && routeConfig[i].meta?.businessSrcKey) {
            opsdata = options[routeConfig[i].meta.businessSrcKey] || ''
          }
          break
        }
      }
      // routeConfig中匹配不到的再根据这里进行匹配 或者 业务来源来自于游戏webview承载页（99）的话继续往下执行匹配具体游戏业务
      if (!isMatchRouteConfig || opsid === 99) {
        if (/\/a\/custom\/\d+\/Lease/i.test(checkurl)) { // 物品租赁
          opsid = 24
          if (options.LID) {
            opsdata = options.LID
          }
        } else if (/\/a\/content\/\d+\/survey/i.test(checkurl)) { // 问卷
          opsid = 12
          if (options.wid) {
            opsdata = options.wid
          }
        } else if (/\/a\/incentive\/\d+/i.test(checkurl)) { // 满赠
          opsid = 40
          if (options.ibrID) {
            opsdata = options.ibrID
          }
        } else if (checkurl.indexOf('/lottery') > -1) { // 老版本抽奖
          opsid = 11
          if (options.biid) {
            opsdata = options.biid
          }
        } else { // 其他特殊场景
          checkurl = checkurl.toLowerCase()
          if (checkurl.indexOf('/lipstickmachine') > -1 || checkurl.indexOf('/sample') > -1) { // 游戏相关
            if (checkurl.indexOf('dan') > -1) {//砸金蛋
              opsid = 102
              opsdata = options.id
            } else if (checkurl.indexOf('eggtwisting') > -1) {//扭蛋机
              opsid = 103
              opsdata = options.id
            } else if (checkurl.indexOf('wheel') > -1) {//大转盘
              opsid = 104
              opsdata = options.id
            } else if (checkurl.indexOf('blindboxdetial') > -1) {//盲合
              opsid = 105
              opsdata = options.id
            } else if (checkurl.indexOf('shake') > -1) {//摇一摇
              opsid = 106
              opsdata = options.id
            } else if (checkurl.indexOf('scratch') > -1) { //刮刮乐
              opsid = 107
              opsdata = options.id
            } else if (checkurl.indexOf('slotmachine') > -1) { //滚滚乐
              opsid = 108
              opsdata = options.id
            } else if (checkurl.indexOf('task') > -1) { //任务抽奖
              opsid = 109
              opsdata = options.id
            } else if (checkurl.indexOf('command') > -1) { //口令
              opsid = 110
              opsdata = options.id
            } else if (checkurl.indexOf('guessing') > -1) { //竞猜
              opsid = 111
              opsdata = options.id
            } else if (checkurl.indexOf('lqxmachine') > -1 || checkurl.indexOf('sample') > -1 || checkurl.indexOf('/machine') > -1) { //派样机
              opsid = 112
              opsdata = options.id
            } else {//口红机
              opsid = 100
              opsdata = options.ID
            }
          } else if (checkurl.indexOf('/a/custom') > -1) { // 定制站点兜底
            opsid = 20000
          }
        }
      }
    }
  }
  // if (!util.isNullOrEmpty(checkurl)) {
    // checkurl = checkurl.toLowerCase()
    // if (checkurl.indexOf('/a/home') > -1) {
    //   if (checkurl.indexOf('/wxbusinesscircle') > -1) {
    //     //微信支付自动积分申请
    //     opsid = 21
    //   } else if (checkurl.indexOf('/feedback/list') > -1) {
    //     //意见反馈
    //     opsid = 9
    //   } else {
    //     //首页
    //     opsid = options._ops_id || 15
    //     opsdata = options._ops_data || ''
    //   }
    // } else if (checkurl.indexOf('/a/user/') > -1) {
    //   if (checkurl.indexOf('/center') > -1) {
    //     //个人中心
    //     opsid = options._ops_id || 16
    //     opsdata = options._ops_data || ''
    //   } else if (checkurl.indexOf('/checkin') > -1) {
    //     //签到
    //     opsid = 10
    //   } else if (checkurl.indexOf('/selfintegral') > -1) {
    //     //自助积分
    //     opsid = 19
    //   } else if (checkurl.indexOf('/aim') > -1) {
    //     //一体机登录授权
    //     opsid = 29
    //   }
    // } else if (checkurl.indexOf('/a/hui/') > -1) {
    //   opsdata = options.id
    //   if (checkurl.indexOf('/activity/') > -1) {
    //     //活动
    //     opsid = 7
    //   } else if (checkurl.indexOf('/promotion/') > -1) {
    //     //优惠
    //     if (options.t == 1) {
    //       opsid = 7
    //     } else {
    //       opsid = 8
    //     }
    //   }
    // } else if (checkurl.indexOf('/a/gift/') > -1 || checkurl.indexOf('/gift/det') > -1) {
    //   //积分换礼
    //   opsdata = options.gid
    //   opsid = 2
    // } else if (checkurl.indexOf('/a/shopping/') > -1 || checkurl.indexOf('/shpg/det') > -1) {
    //   //积分商城
    //   opsdata = options.id
    //   opsid = 3
    // } else if (checkurl.indexOf('/tuan/') > -1 || checkurl.indexOf('/tu/de') > -1) {
    //   //团购
    //   opsdata = options.tid
    //   opsid = 4
    // } else if (checkurl.indexOf('/parking/') > -1 || checkurl.indexOf('/park/') > -1) {
    //   //停车缴费
    //   opsid = 5
    // } else if (checkurl.indexOf('/lottery') > -1) {
    //   //抽奖
    //   opsid = 11
    //   opsdata = options.biid
    // } else if (checkurl.indexOf('/food') > -1) {
    //   //餐饮排号
    //   opsid = 13
    // } else if (checkurl.indexOf('/article') > -1) {
    //   //内容管理
    //   opsid = 14
    // } else if (checkurl.indexOf('/a/vip') > -1) {
    //   //付费会员
    //   opsid = 18
    // } else if (
    //   checkurl.indexOf('/a/p/') > -1 ||
    //   checkurl.indexOf('/a/p?') > -1 ||
    //   ((checkurl.indexOf('http://p.') != -1 || checkurl.indexOf('https://p.') != -1) && checkurl.indexOf('mallcoo.cn') != -1)
    // ) {
    //   //扫码积分 后面所有的参数统一传入 传入url 拿到appid
    //   opsid = 20
    //   opsdata = options.opsdata
    // } else if (checkurl.indexOf('/lipstickmachine') > -1 || checkurl.indexOf('/sample') > -1) {
    //   //小程序游戏
    //   if (checkurl.indexOf('dan') > -1) {//砸金蛋
    //     opsid = 102
    //     opsdata = options.id
    //   } else if (checkurl.indexOf('eggtwisting') > -1) {//扭蛋机
    //     opsid = 103
    //     opsdata = options.id
    //   } else if (checkurl.indexOf('wheel') > -1) {//大转盘
    //     opsid = 104
    //     opsdata = options.id
    //   } else if (checkurl.indexOf('blindboxdetial') > -1) {//盲合
    //     opsid = 105
    //     opsdata = options.id
    //   } else if (checkurl.indexOf('shake') > -1) {//摇一摇
    //     opsid = 106
    //     opsdata = options.id
    //   } else if (checkurl.indexOf('scratch') > -1) { //刮刮乐
    //     opsid = 107
    //     opsdata = options.id
    //   } else if (checkurl.indexOf('slotmachine') > -1) { //滚滚乐
    //     opsid = 108
    //     opsdata = options.id
    //   } else if (checkurl.indexOf('task') > -1) { //任务抽奖
    //     opsid = 109
    //     opsdata = options.id
    //   } else if (checkurl.indexOf('command') > -1) { //口令
    //     opsid = 110
    //     opsdata = options.id
    //   } else if (checkurl.indexOf('guessing') > -1) { //竞猜
    //     opsid = 111
    //     opsdata = options.id
    //   } else if (checkurl.indexOf('lqxmachine') > -1 || checkurl.indexOf('sample') > -1 || checkurl.indexOf('/machine') > -1) { //派样机
    //     opsid = 112
    //     opsdata = options.id
    //   } else {//口红机
    //     opsid = 100
    //     opsdata = options.ID
    //   }
    // } else if (checkurl.indexOf('a/coupon') > -1) {
    //   //猫管家领券
    //   if (checkurl.indexOf('mycoupon/getcouponlistresult') > -1) {
    //     opsid = 6
    //     opsdata = options.shopId
    //   }
    // } else if (checkurl.indexOf('/a/custom') > -1) {
    //   if (checkurl.indexOf('/invite') > -1 || checkurl.indexOf('/ivt/pst') > -1) {
    //     //定制站点，邀新有礼
    //     opsid = 23
    //   } else {
    //     //定制站点
    //     opsid = options._ops_id || 20000
    //     opsdata = options._ops_data || ''
    //   }
    // } else if (checkurl.indexOf('/a/mallcoopay/') > -1) {
    //   //买单
    //   opsid = 25
    // } else if (checkurl.indexOf('/a/withdraw') > -1) {
    //   //提现（付款中心）
    //   opsid = 27
    // } else if (checkurl.indexOf('/a/giftbag') > -1) {
    //   //套餐大礼包
    //   opsid = 2000
    //   opsdata = options.id
    // }
  // }
  console.log('登录开卡参数传入来源???????' + opsid + 'opsdata=' + opsdata)
  return { ops_id: opsid, ops_data: opsdata }
}

module.exports = {
  addParametsForLoginAndOpencard,
}
