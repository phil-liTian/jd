/**
 * 枚举统一导出
 */

export const ReleaseState = {
  none: 0,
  NotSubmitExp: 1,
  SubmitExpSuccess: 2,
  SubmitAudit: 3,
  AuditSuccess: 4,
  Release: 5,
  Revert: 6,
  BuildSubmitSuccess: 7,
  BuildSuccess: 8,
  SubmitExping: 9,
  Offline: 10,
  Online: 11
};

export const ReleaseStateDescriptions = {
  0: '全部',
  1: '未提交代码',
  2: '代码提交成功',
  3: '提交渠道审核中',
  4: '渠道审核通过',
  5: '已发布',
  6: '已回滚',
  7: '构建提交审核中',
  8: '构建成功',
  9: '提交体验版本中',
  10: '未上线',
  11: '已上线'
};

export function getReleaseStateDescription(state) {
  return ReleaseStateDescriptions[state] || '未知状态';
}

export const ReleaseStateOptions = Object.entries(ReleaseState)
  .filter(function (entry) { return typeof entry[1] === 'number' && entry[1] !== ReleaseState.none; })
  .map(function (entry) {
    return { value: entry[1], label: getReleaseStateDescription(entry[1]), name: entry[0] };
  });

export const VersionType = {
  None: 0,
  Custom: 1,
  Standard: 2
};

export const VersionTypeDescriptions = {
  0: '',
  1: '定制',
  2: '标准'
};

export function getVersionTypeDescription(type) {
  return VersionTypeDescriptions[type] || '';
}

export const VersionTypeOptions = Object.entries(VersionType)
  .filter(function (entry) { return typeof entry[1] === 'number' && entry[1] !== VersionType.None; })
  .map(function (entry) {
    return { value: entry[1], label: getVersionTypeDescription(entry[1]), name: entry[0] };
  });

export const ReleaseType = {
  None: 0,
  Product: 1,
  Test: 2
};

export const ReleaseTypeDescriptions = {
  0: '',
  1: '正式',
  2: '测试'
};

export function getReleaseTypeDescription(type) {
  return ReleaseTypeDescriptions[type] || '';
}

export const ReleaseTypeOptions = Object.entries(ReleaseType)
  .filter(function (entry) { return typeof entry[1] === 'number' && entry[1] !== ReleaseType.None; })
  .map(function (entry) {
    return { value: entry[1], label: getReleaseTypeDescription(entry[1]), name: entry[0] };
  });

export const MiniAppType = {
  All: 0,
  WeChat: 1,
  Alipay: 2,
  Yunshanfu: 3
};

export const MiniAppTypeDescriptions = {
  0: '全部',
  1: '微信小程序',
  2: '支付宝小程序',
  3: '云闪付小程序'
};

export function getMiniAppTypeDescription(type) {
  return MiniAppTypeDescriptions[type] || '未知类型';
}

export const MiniAppTypeOptions = Object.entries(MiniAppType)
  .filter(function (entry) { return typeof entry[1] === 'number' && entry[1] !== MiniAppType.All; })
  .map(function (entry) {
    return { value: entry[1], label: getMiniAppTypeDescription(entry[1]), name: entry[0] };
  });

window.ReleaseState = ReleaseState;
window.ReleaseStateDescriptions = ReleaseStateDescriptions;
window.getReleaseStateDescription = getReleaseStateDescription;
window.ReleaseStateOptions = ReleaseStateOptions;
window.VersionType = VersionType;
window.VersionTypeDescriptions = VersionTypeDescriptions;
window.getVersionTypeDescription = getVersionTypeDescription;
window.VersionTypeOptions = VersionTypeOptions;
window.ReleaseType = ReleaseType;
window.ReleaseTypeDescriptions = ReleaseTypeDescriptions;
window.getReleaseTypeDescription = getReleaseTypeDescription;
window.ReleaseTypeOptions = ReleaseTypeOptions;
window.MiniAppType = MiniAppType;
window.MiniAppTypeDescriptions = MiniAppTypeDescriptions;
window.getMiniAppTypeDescription = getMiniAppTypeDescription;
window.MiniAppTypeOptions = MiniAppTypeOptions;
