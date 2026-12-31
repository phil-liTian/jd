;(function() {
  if (window.__POWERED_BY_QIANKUN__) {
    if (process.env.NODE_ENV === 'development') {
      // eslint-disable-next-line
      __webpack_public_path__ = `https://cougethub.mp-t.mallcoo.cn:8085/a/cougethub/`
      return
    }
    // eslint-disable-next-line
    __webpack_public_path__ = window.__INJECTED_PUBLIC_PATH_BY_QIANKUN__
    // __webpack_public_path__ = `${process.env.BASE_URL}/`
  }
})()


// 解决不同版本路由冲突的问题
// 子应用入口（main.js 顶部）
if (window.__POWERED_BY_QIANKUN__) {
  // 保存原生 pushState
  const originalPushState = window.history.pushState;
  // 重写 pushState，兼容基座 state 结构
  window.history.pushState = function(state, title, url) {
    // 子应用的 state 补充基座需要的 _key 字段（值可复用子应用的 key 或生成新值）
    const compatibleState = {
			current: url,
      _key: state.key || `app1-${Date.now()}`, // 确保 _key 存在
      ...state,
    };
    // 调用原生方法
    return originalPushState.call(this, compatibleState, title, url);
  };

  // 同理处理 replaceState
  const originalReplaceState = window.history.replaceState;
  window.history.replaceState = function(state, title, url) {
    const compatibleState = {
			current: url,
      _key: state.key || `app1-${Date.now()}`,
      ...state,
    };
    return originalReplaceState.call(this, compatibleState, title, url);
  };
}

