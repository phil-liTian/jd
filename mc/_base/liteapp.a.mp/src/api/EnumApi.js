const ReleaseStateOptions = [
  { value: 1, label: '未提交代码', name: 'NotSubmitExp' },
  { value: 2, label: '代码提交成功', name: 'SubmitExpSuccess' },
  { value: 3, label: '提交渠道审核中', name: 'SubmitAudit' },
  { value: 4, label: '渠道审核通过', name: 'AuditSuccess' },
  { value: 5, label: '已发布', name: 'Release' },
  { value: 6, label: '已回滚', name: 'Revert' },
  { value: 7, label: '构建提交审核中', name: 'BuildSubmitSuccess' },
  { value: 8, label: '构建成功', name: 'BuildSuccess' },
  { value: 9, label: '提交体验版本中', name: 'SubmitExping' },
  { value: 10, label: '未上线', name: 'Offline' },
  { value: 11, label: '已上线', name: 'Online' },
];

const VersionTypeOptions = [
  { value: 1, label: '定制', name: 'Custom' },
  { value: 2, label: '标准', name: 'Standard' },
];

const ReleaseTypeOptions = [
  { value: 1, label: '正式', name: 'Product' },
  { value: 2, label: '测试', name: 'Test' },
];

const MiniAppTypeOptions = [
  { value: 0, label: '全部', name: 'All' },
  { value: 1, label: '微信小程序', name: 'WeChat' },
  { value: 2, label: '支付宝小程序', name: 'Alipay' },
  { value: 3, label: '云闪付小程序', name: 'Yunshanfu' },
];

function getReleaseStateEnum() {
  return ReleaseStateOptions;
}

function getReleaseStates() {
  return ReleaseStateOptions;
}

function getVersionTypeEnum() {
  return VersionTypeOptions;
}

function getVersionTypes() {
  return VersionTypeOptions;
}

function getReleaseTypeEnum() {
  return ReleaseTypeOptions;
}

function getReleaseTypes() {
  return ReleaseTypeOptions;
}

function getMiniAppTypeEnum() {
  return MiniAppTypeOptions;
}

function getMiniAppTypes() {
  return MiniAppTypeOptions;
}

function getEnums(enumTypes) {
  const map = {
    ReleaseState: ReleaseStateOptions,
    VersionType: VersionTypeOptions,
    ReleaseType: ReleaseTypeOptions,
    MiniAppType: MiniAppTypeOptions,
  };
  if (!enumTypes || !Array.isArray(enumTypes)) return map;
  const result = {};
  enumTypes.forEach(function (type) {
    if (map[type]) result[type] = map[type];
  });
  return result;
}

export default {
  getReleaseStateEnum,
  getReleaseStates,
  getVersionTypeEnum,
  getVersionTypes,
  getReleaseTypeEnum,
  getReleaseTypes,
  getMiniAppTypeEnum,
  getMiniAppTypes,
  getEnums,
};
