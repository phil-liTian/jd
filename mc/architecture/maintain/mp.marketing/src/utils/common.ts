/*
 * @Author: phil
 * @Date: 2025-11-19 15:45:33
 */
;(() => {
  const isTest = window.location.hostname.includes('-t.')
  const cssUrl = `https://mpres${isTest ? '-t' : ''}.mallcoo.net/mp/js/mp.common.js?${Date.now()}`
  const script = document.createElement('script')
  // link.rel = 'stylesheet'
  script.src = cssUrl
  document.head.appendChild(script)
})()
