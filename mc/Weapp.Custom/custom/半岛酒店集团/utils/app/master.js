/**
 * 页面数据整合类
 * @authors jiangzhiwei
 * @date 2018-12-26
 * @version 0.1
 */

const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
import {  setWatcher} from '../util/watch.js'
var preLoadFunctionList = []
var preShowFunctionList = []
var preInitFunctionList = []
var afterLoadFunctionList = []
var afterLoadFunctionSubList = []
var afterShowFunctionList = []
var afterReadyFunctionList = []
var catchLoadFunctionList=[]
var route = require('../route/route.js')

function checkChannelRemark (options) {
  const {q,url, channelRemark} = options
  let iconname = channelRemark || ''
  if(!iconname && (q || url)) {
    const queryString  = decodeURIComponent(q || url).split('?')[1] || ''
    const queryObj = common.queryStringToObj(queryString)
    if(queryObj.channelRemark) {
      iconname = queryObj.channelRemark
    }
  }
  if(iconname) {
    common.saAddEventArg({
      eventarg: 'c2d118',
      iconname,
    })
  }
} 

var reWriteEvent = page => {
  var pageResult = common.copy(page)
  // 初始化的方法
  for (var i = 0; i < preInitFunctionList.length; i++) {
    if (typeof preInitFunctionList[i] === 'function') {
      new preInitFunctionList[i](page)
    }
  }

  // 重写onload方法
  page.onLoad = function (options) {

    this.mallId = options?.mallId
    for (var i = 0; i < preLoadFunctionList.length; i++) {
      if (typeof preLoadFunctionList[i] === 'function') {
        new preLoadFunctionList[i](this, options)
      }
    }

    if (catchLoadFunctionList.length>0){
      new catchLoadFunctionList[0](this, options,function (){
        pageResult.onLoad && pageResult.onLoad.call(this, options)
      })
    }else{
      pageResult.onLoad && pageResult.onLoad.call(this, options)
    }

    // afterLoad
    for (let i = 0; i < afterLoadFunctionList.length; i++) {
      if (typeof afterLoadFunctionList[i] === 'function') {
        // 如果有二级事件回调，则在一级事件执行完之后立即执行
        const callback = () => {
          if (afterLoadFunctionSubList.length) {
            if (afterLoadFunctionSubList[i]?.length) {
              for (let j = 0; j < afterLoadFunctionSubList[i].length; j++) {
                new afterLoadFunctionSubList[i][j](this, options)
              }
            }
          }
        }
        new afterLoadFunctionList[i](this, options, callback)
      }
    }
    setTimeout(() => {
      checkChannelRemark(options)
    }, 3000)

  }

  page.watch = {
    _sa: {
      deep: true,
      handler (val) {
        let mrk = val.mrk
        if (!mrk) { return }
        let pageData = { curentpage: mrk }
        if (!val.hasRef) {
          common.saSetPageData(pageData)
        }else{
          if (val.id && val.tit) {
            pageData.title = val.tit
            pageData.signId = val.id
            common.saSetPageData(pageData)
          }
        }
      },
    },
  }

  // 重写onshow方法
  page.onShow = function (options) {
    for (var i = 0; i < preShowFunctionList.length; i++) {
      if (typeof preShowFunctionList[i] === 'function') {
        new preShowFunctionList[i](this, options)
      }
    }
    pageResult.onShow && pageResult.onShow.call(this, options)

    for (var i = 0; i < afterShowFunctionList.length; i++) {
      if (typeof afterShowFunctionList[i] === 'function') {
        new afterShowFunctionList[i](this, options)
      }
    }
    
    setWatcher(this)
    let router = route.findRouter(this.route)
    this.data._sa = { id: 0, tit: '', mrk: router?.meta?.mrk, hasRef: router?.meta?.hasRef }
  
  }

  page.onReady = function (options){
    pageResult.onReady && pageResult.onReady.call(this, options)

    for (var i = 0; i < afterReadyFunctionList.length; i++) {
      if (typeof afterReadyFunctionList[i] === 'function') {
        new afterReadyFunctionList[i](this, options)
      }
    }
  }
  return page
}

module.exports = {
  preLoad: function (preLoadFunc) {
    preLoadFunctionList.push(preLoadFunc)
  },
  preShow: function (preShowFunc) {
    preShowFunctionList.push(preShowFunc)
  },
  preInit: function (preInitFunc) {
    preInitFunctionList.push(preInitFunc)
  },
  afterLoad: function (afterLoadFunc, afterLoadFuncSub) {
    afterLoadFunctionList.push(afterLoadFunc)
    if (afterLoadFuncSub?.length) {
      afterLoadFunctionSubList.push(afterLoadFuncSub)
    } else {
      afterLoadFunctionSubList.push([])
    }
  },
  afterShow: function (afterShowFunc) {
    afterShowFunctionList.push(afterShowFunc)
  },
  afterReady: function (afterReadyFunc) {
    afterReadyFunctionList.push(afterReadyFunc)
  },
  catchLoad: function (catchLoadFunc) {
    catchLoadFunctionList.push(catchLoadFunc)
  },
  
  /**
   * 包裹原来的方法
   */
  build: function (page) {
    return reWriteEvent(page)
  },
}