import Vue from 'vue'
import router from './router'
import store from './store'
import commonJs from '@/script/common.js'
import BI_config from '@/utils/config'

/**
 * 时间格式化
 * @param {Date} date 日期
 * @param {String} format 格式：yyMMddmmHHss
 * @returns
 */
function dateFormat(date, format) {
  if (!(date instanceof Date)) {
    date = date.replace(/-/g, '/').replace('T', ' ')
    date = new Date(date)
  }
  const o = {
    'y+': date.getYear() + 1,
    //year
    'M+': date.getMonth() + 1,
    //month
    'd+': date.getDate(),
    //day
    'H+': date.getHours(),
    //hour
    'm+': date.getMinutes(),
    //minute
    's+': date.getSeconds(),
    //second
    'q+': Math.floor((date.getMonth() + 3) / 3),
    //quarter
    S: date.getMilliseconds(), //millisecond
  }
  if (/(y+)/.test(format)) {
    format = format.replace(RegExp.$1, (date.getFullYear() + '').substr(4 - RegExp.$1.length))
  }
  for (const k in o) {
    if (new RegExp('(' + k + ')').test(format)) {
      format = format.replace(RegExp.$1, RegExp.$1.length === 1 ? o[k] : ('00' + o[k]).substr(('' + o[k]).length))
    }
  }
  return format
}

router.afterEach(to => {
  const currEntryTime = dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss')
  const uid = store.state.userInfo?.id
  if (Vue.prevEntryTime && uid) {
    // MpStatistics.trackView({
    //   uid,
    //   url: Vue.prevWebUrl,
    //   vt: Vue.prevEntryTime,
    //   lt: currEntryTime,
    // })
  }
  Vue.prevEntryTime = currEntryTime
  Vue.prevWebUrl = location.href

  // if (to.meta.points) {
  //   if (!commonJs._point(to.meta.points)) {
  //     router.push({ path: `${BI_config.manageProxy}/404` })
  //   }
  // }
  window.microApp?.dispatch({
    type: 'updateRoute',
    data: {
      to,
    },
  })
})

window.addEventListener(
  'unload',
  function() {
    const uid = store.state.userInfo?.id
    if (uid) {
      // MpStatistics.trackView({
      //   uid,
      //   url: Vue.prevWebUrl,
      //   vt: Vue.prevEntryTime,
      //   lt: dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss'),
      // })
    }
  },
  false
)
