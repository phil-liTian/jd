import config from './config'
import jumpUtil from './jump'
import { addDistinctIdToUrl } from './sensors/sensors'

export function getWebviewBaseQuery() {
  return {
    place_id: config.place_id,
    group: config.group
  }
}

export async function getH5Url(url, query, jumpQuery) {
  const { h5_url, serve_env } = await jumpUtil.getJumpInfo();
  const baseUrl = h5_url.replace("/omap", "")
  const options = Object.assign(
    getWebviewBaseQuery(), 
    query,
    { 
      env: serve_env 
    }
  )
  const queryStr = Object.keys(options).map(key => `${key}=${options[key]}`).join("&")
  return addDistinctIdToUrl(`${baseUrl}/${url}?${queryStr}`, false)
}

export function redirectWebView(url) {
  wx.redirectTo({
    url: '/aibee-vr/pages/active-webview/index?webUrl=' + encodeURIComponent(url),
  })
}

export async function redirectWebViewByUrlAndQuery(url, query) {
  return redirectWebView(await getH5Url(url, query))
}