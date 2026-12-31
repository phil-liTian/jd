const listenerBackHandler = {
  param: {
    isRun: false, //防止微信返回立即执行popstate事件
  },

  callback: function () {},

  popstateFunc: function () {
    if (listenerBackHandler.param.isRun) {
      // WeixinJSBridge.call('closeWindow')
      listenerBackHandler.callback()
    }
  },

  pageshowFunc: function () {
    listenerBackHandler.param.isRun = false
    setTimeout(function () {
      listenerBackHandler.param.isRun = true
    }, 100) //延迟100ms,防止微信返回立即执行popstate事件
    listenerBackHandler.listenerBack()
  },

  listenerBack: function () {
    const state = {
      title: 'title',
      url: '#',
    }
    window.history.pushState(state, 'title', '#')
    window.addEventListener('popstate', listenerBackHandler.popstateFunc, false)
  },

  //初始化返回事件
  initBack: function (cb) {
    const params = new URL(window.document.location).searchParams
    if (params.get('code') && params.get('state') === 'login') {
      listenerBackHandler.callback = cb
      window.addEventListener('pageshow', listenerBackHandler.pageshowFunc)
    }
  },

  // 移除监听
  destroy: function () {
    window.removeEventListener('pageshow', listenerBackHandler.pageshowFunc)
    window.removeEventListener('popstate', listenerBackHandler.popstateFunc)
  },
}

export default listenerBackHandler
