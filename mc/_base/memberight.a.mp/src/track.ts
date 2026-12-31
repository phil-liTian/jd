import router from "./router";
import store from "./store";

/**
 * 时间格式化
 * @param {Date} date 日期
 * @param {String} format 格式：yyMMddmmHHss
 * @returns
 */
function dateFormat(date: any, format: string) {
  if (!(date instanceof Date)) {
    date = date.replace(/-/g, "/").replace("T", " ");
    date = new Date(date);
  }
  const o: any = {
    "y+": date.getYear() + 1,
    //year
    "M+": date.getMonth() + 1,
    //month
    "d+": date.getDate(),
    //day
    "H+": date.getHours(),
    //hour
    "m+": date.getMinutes(),
    //minute
    "s+": date.getSeconds(),
    //second
    "q+": Math.floor((date.getMonth() + 3) / 3),
    //quarter
    S: date.getMilliseconds(), //millisecond
  };
  if (/(y+)/.test(format)) {
    format = format.replace(
      RegExp.$1,
      (date.getFullYear() + "").substr(4 - RegExp.$1.length)
    );
  }
  for (const k in o) {
    if (new RegExp("(" + k + ")").test(format)) {
      format = format.replace(
        RegExp.$1,
        RegExp.$1.length === 1 ? o[k] : ("00" + o[k]).substr(("" + o[k]).length)
      );
    }
  }
  return format;
}

router.afterEach((to: any, from: any) => {
  const currEntryTime = dateFormat(new Date(), "yyyy-MM-dd HH:mm:ss");
  const uid = (store.state.user.userInfo as any)?.ID;
  if (from.currEntryTime && uid) {
    (window as any).MpStatistics.trackView({
      uid,
      url: from.currWebUrl,
      vt: from.currEntryTime,
      lt: currEntryTime,
    });
  }
  to.currEntryTime = currEntryTime;
  to.currWebUrl = location.href;
});

window.addEventListener(
  "unload",
  function () {
    const uid = (store.state.user.userInfo as any)?.ID;
    const currRoute: any = (router.currentRoute as any)?.value
    if (uid) {
      (window as any).MpStatistics.trackView({
        uid,
        url: currRoute.currWebUrl,
        vt: currRoute.currEntryTime,
        lt: dateFormat(new Date(), "yyyy-MM-dd HH:mm:ss"),
      });
    }
  },
  false
);
