export default function getDoubleMemberUrl ({ opsId = 2000, origin, routeType = 'back', callbackUrl,appName = '' }) {
  const { domain, mallId } = getApp().globalData
  const pages = getCurrentPages()
  const currentPage = pages[pages.length - 1]
  return `${domain}a/custom/${mallId}/member?_ops_id=${opsId}&routeType=${routeType}&origin=${origin}&appName=${encodeURIComponent(appName)}&callbackUrl=${encodeURIComponent(callbackUrl || currentPage.pageUrl )}`
} 