/*
 * @Descripttion:
 * @Author: yangbinbin
 * @Date: 2020-12-07 13:54:54
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-03-21 14:21:46
 */
import Vue from 'vue'
;(function() {
  function fz() {
    document.documentElement.style.fontSize =
      document.documentElement.offsetWidth > 750
        ? document.documentElement.offsetWidth / 7.5 + 'px'
        : document.documentElement.offsetWidth / 7.5 + 'px'
    if (location.hostname.indexOf('-t') < 0) {
      var sgm_js = document.createElement('script')
      sgm_js.setAttribute('crossorigin', '')
      sgm_js.setAttribute('name', 'SGMH5')
      sgm_js.setAttribute('sid', '6caba47a10fc4b58b7b7d3405a1b7e6d')
      sgm_js.setAttribute('appKey', 'mallcoo-h5-monitor')
      document.getElementsByTagName('head')[0].appendChild(sgm_js)
      sgm_js.src = 'https://sgm-static.jd.com/sgm-2.6.6.js'
    }
  }
  window.onresize = fz
  fz()
})()
