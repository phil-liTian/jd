import request from '@/utils/request'

// 页面埋点执行方法
export function trackView({ system, module, pageName, path }) {
  const params = {
    system,
    module,
    pageName,
    pageUrl: window.location.host + path,
  }
  request({
    url: '/visitLog',
    data: params,
    method: 'post',
  })
}
