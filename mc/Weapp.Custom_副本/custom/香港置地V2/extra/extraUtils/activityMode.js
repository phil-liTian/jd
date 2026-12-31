/**
 * 活动模式共享判定（Banner 组件 / 固底组件）
 *
 * componentsconfig 下各组件的 configItemValues 相互独立，无法跨组件共享配置块，
 * 因此两个组件的活动开关与时间由运营各填一份，C 端统一走这里的算法保证一致。
 */

/* 时间字符串 → 时间戳。datetime 返回 "2024-06-01 10:00:00"，
 * iOS 不认 "-" 分隔，必须替换为 "/" */
export function toTimestamp (str) {
  if (!str) return 0
  const t = new Date(String(str).replace(/-/g, '/')).getTime()
  return isNaN(t) ? 0 : t
}

/**
 * 活动模式是否生效：开关开启 且 当前时间落在展示区间内。
 * 未填开始/结束时间视为该侧不限制。
 * @param {Object} act 含 activityEnabled / startTime / endTime 的对象
 */
export function isActivityActive (act) {
  if (!act || !act.activityEnabled) return false
  const now = Date.now()
  const start = toTimestamp(act.startTime)
  const end = toTimestamp(act.endTime)
  if (start && now < start) return false
  if (end && now > end) return false
  return true
}

/**
 * Banner 组件取生效分组。
 * 开关在顶层、时间在 activityBanner 组内，故需重组入参。
 * @param {Object} c Banner 组件的 configItemValues
 * @returns {{ active: boolean, group: Object }}
 */
export function getActiveBannerGroup (c) {
  const cfg = c || {}
  const activityGroup = cfg.activityBanner || {}
  const active = isActivityActive({
    activityEnabled: cfg.activityEnabled,
    startTime: activityGroup.startTime,
    endTime: activityGroup.endTime,
  })
  return {
    active,
    group: active ? activityGroup : (cfg.normalBanner || {}),
  }
}
