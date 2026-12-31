export default function getDoubleMemberUrl({ opsId = 42, origin, routeType = 'back', callbackUrl, appName = '消费助手' }) {
  const { domain, mallId } = getApp().globalData
  const pages = getCurrentPages()
  const currentPage = pages[pages.length - 1]
  return `${domain}a/custom/${mallId}/member?_ops_id=${opsId}&routeType=${routeType}&origin=${origin}&appName=${encodeURIComponent(
    appName
  )}&callbackUrl=${encodeURIComponent(callbackUrl || currentPage.pageUrl)}`
}
