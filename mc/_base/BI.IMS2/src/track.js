import router from './router'
import useGlobalStore from '@/stores/global'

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

let prevWebUrl = ''
let prevEntryTime = ''
let uid = 0

router.afterEach(() => {
  const currEntryTime = dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss')
  const globalStore = useGlobalStore()
  const { baseInfo } = globalStore
  uid = baseInfo?.user?.id || 0

  prevWebUrl = window.location.href
  prevEntryTime = currEntryTime

  if (prevEntryTime && uid) {
    MpStatistics.trackView({
      uid,
      url: prevWebUrl,
      vt: prevEntryTime,
      lt: currEntryTime,
    })
  }
})

window.addEventListener(
  'unload',
  function () {
    if (prevEntryTime && uid) {
      MpStatistics.trackView({
        uid,
        url: prevWebUrl,
        vt: prevEntryTime,
        lt: dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss'),
      })
    }
  },
  false
)
