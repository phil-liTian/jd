/**
 * 对page对象进行整形，通过提供的参数进行通用方法
 * @author jiangzhiwei
 * @date 2019年1月3日
 */

const route = require('../../utils/route/route.js')
const iMaster = require('../IMaster.js')
const common = require('../../utils/common.js')
import sensors from '../../lib/sensorsdata.es6.full.js'
const { getMessageTemplate, requestSubscribeMessage, requestSubscribeMessageByMsgkey } = require('../page/msgTemplate.js') // 订阅消息模板
const routeRegex = /views\/(\w*)/

var ext = {
  needAuth: true,
  gotoPage: function (e) {
    const { name, iconname, id, refid } = e.currentTarget.dataset
    sensors.track('$MPClick', {
      pagePath: getCurrentPages().pop().route, // 当前页面路径
      clickTime: new Date().getTime(),
      // 用来区分是同一区域
      $element_id: id,
      $element_eventname: 'tap',
      // 用来区分不同按钮
      page_ref_name: name || iconname || '未知按钮', // 按钮名称（从 wxml 传参）
      page_ref_id: refid || '', // 按钮id（从 wxml 传参）'
    })
    route.goRoutePage(e.currentTarget.dataset.url, e.currentTarget.dataset.routeType || e.currentTarget.dataset.routetype, false, this.needAuth)
  },
  domain: '',
  data: {},
  hooks: {},
  serverData: {
    serverTimeDiff: 0, //服务器时间-当前时间，以秒为单位
    isSetServerTime: false,
  },
  canClick: true, //防抖

  //这边代理方法供全局的动作埋点和接入消息中心使用
  tapProxy: function (e) {
    if (e.currentTarget.dataset) {
      let { eventarg, eventargs, msgkey, tap } = e.currentTarget.dataset
      //动作埋点（eventargs是定制动作埋点）
      if (!!eventarg || !!eventargs) {
        try {
          common.saAddEventArg(e.currentTarget.dataset)
        } catch (ex) {}
      }
      //消息订阅
      if (!!msgkey) {
        // 防止高频多次点击多次触发
        if (this.canClick) {
          this.canClick = false
          try {
            requestSubscribeMessage(e, this)
          } catch (ex) {}
          setTimeout(() => {
            this.canClick = true
          }, 500)
        }
      } else {
        this[tap].call(this, e)
      }
    }
  },

  // 全局手动通过template订阅消息模板
  requestSubscribeMessageByMsgkey: function (msgkey) {
    return requestSubscribeMessageByMsgkey({ msgkey }, this)
  },
}

//页面初始化
const initWithPage = function (page, options) {
  const gd = getApp().globalData
  ext.data.wrapStyle = `padding-top:${gd.statusBarHeight + 44}px`
  ext.domain = gd.domain
  ext.uid = common.getUid()
  ext.domain_res = gd.domain_res
  //分享处理
  shareHandler(page, options)
  common.extend(page, ext)
  //订阅微信模板消息处理
  getMessageTemplate(page)
  //商圈会员停车状态同步
  const parkEntranceTime = gd.parkEntranceTime
  // 登录态，第一次访问，切换过商场，大于4小时都重新运行一遍
  if (common.getCookie('_token') && (!parkEntranceTime || gd.parkEntranceMid !== gd.mallId || Date.now() - parkEntranceTime > 4 * 3600 * 1000)) {
    common.invokeAPI(
      `${gd.domain}api/businesscircle/BusinessCircle/Entrance`,
      { mallId: gd.mallId, AppId: gd.appId },
      {
        errorCallback: function () {},
      }
    )
    getApp().globalData.parkEntranceTime = Date.now()
    getApp().globalData.parkEntranceMid = gd.mallId
  }
  page.setData({ wrapStyle: ext.data.wrapStyle })
}

const shareHandler = function (page, options) {
  if (options.pageUrl) {
    page.pageUrl = decodeURIComponent(options.pageUrl)
    page.shareUrl = common.getShareUrl(page.pageUrl)
  }
}

//layout文件初始化
const layoutInit = function (page) {
  var routeUrl = page.route
  var regCol = routeUrl.match(routeRegex)
  if (regCol && regCol[1]) {
    //取对应结构里面的对象
    try {
      //取对应子包里面的配置信息
      var layout = require(`../../utils/sub_layoutConfig/${regCol[1]}.js`)
      common.extend(page, layout.layoutConfig)
      page.setData(layout.layoutConfig.data)
    } catch (ex) {}
  }
}

var pageExt = iMaster.create()
pageExt.prototype = {
  initialize: function (page, options) {
    initWithPage(page, options)
    layoutInit(page)
  },
}

var init = function () {}

module.exports = {
  pageExt: pageExt,
  init: init,
}
