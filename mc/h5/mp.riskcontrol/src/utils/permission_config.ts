// 运营层权限
export enum OperationPermission {
  OpDataBoardView = 'OpDataBoardView', // 数据看板-查看数据看板

  OpEventDetailView = 'OpEventDetailView', // 处置事件明细-查看处置事件明细
  OpProjectRiskScoreDetailView = 'OpProjectRiskScoreDetailView', // 处置事件明细-查看项目风险等级得分明细
  OpPlatformRiskScoreDetailView = 'OpPlatformRiskScoreDetailView', // 处置事件明细-查看平台风险等级得分明细
  OpRiskStrategyEdit = 'OpRiskStrategyEdit', // 处置事件明细-修改风险策略
  OpProjectRiskStrategyEdit = 'OpProjectRiskStrategyEdit', // 处置事件明细-修改项目风险策略
  OpPlatformRiskStrategyEdit = 'OpPlatformRiskStrategyEdit', // 处置事件明细-修改平台风险策略

  // 策略管理 - 平台层没有权限，直接通过写死的账号控制，修改策略按钮显示隐藏和页面可见性即可

  OpExternalRiskView = 'OpExternalRiskView', // 外部风控管理-查看外部风控管理
  OpExternalRiskRuleEdit = 'OpExternalRiskRuleEdit', // 外部风控管理-编辑规则
  OpExternalRiskRuleFreeze = 'OpExternalRiskRuleFreeze', // 外部风控管理-冻结规则
  OpExternalRiskRuleEnable = 'OpExternalRiskRuleEnable', // 外部风控管理-启用规则

  OpOperationLogView = 'OpOperationLogView', // 操作日志-查看操作日志
}

// 项目层权限
export enum ProjectPermission {
  PrjDataBoardView = 'PrjDataBoardView', // 数据看板-查看数据看板

  PrjEventDetailView = 'PrjEventDetailView', // 处置事件明细-查看处置事件明细
  PrjProjectRiskScoreDetailView = 'PrjProjectRiskScoreDetailView', // 处置事件明细-查看项目风险等级得分明细
  PrjBlacklistAdd = 'PrjBlacklistAdd', // 处置事件明细-加入黑名单
  PrjBlacklistRemove = 'PrjBlacklistRemove', // 处置事件明细-移除黑名单
  PrjWhitelistAdd = 'PrjWhitelistAdd', // 处置事件明细-加入白名单
  PrjWhitelistRemove = 'PrjWhitelistRemove', // 处置事件明细-移除白名单
  PrjDisposeMethodEdit = 'PrjDisposeMethodEdit', // 处置事件明细-修改处置方式
  PrjRiskStrategyEdit = 'PrjRiskStrategyEdit', // 处置事件明细-修改风险策略
  PrjProjectRiskStrategyEdit = 'PrjProjectRiskStrategyEdit', // 处置事件明细-修改项目风险策略

  PrjStrategyManageView = 'PrjStrategyManageView', // 策略管理-查看策略管理页面
  PrjStrategyAdd = 'PrjStrategyAdd', // 策略管理-新增策略
  PrjStrategyFreeze = 'PrjStrategyFreeze', // 策略管理-冻结策略
  PrjStrategyEnable = 'PrjStrategyEnable', // 策略管理-启用策略
  PrjStrategyEdit = 'PrjStrategyEdit', // 策略管理-编辑策略
  PrjStrategyCopy = 'PrjStrategyCopy', // 策略管理-复制策略
  PrjStrategyHitTrendView = 'PrjStrategyHitTrendView', // 策略管理-查看命中趋势分析

  PrjDisposeMethodManageView = 'PrjDisposeMethodManageView', // 处置方式管理-查看处置方式管理
  PrjBlacklistManage = 'PrjBlacklistManage', // 名单管理-黑名单管理
  PrjWhitelistManage = 'PrjWhitelistManage', // 名单管理-白名单管理
  PrjOperationLogView = 'PrjOperationLogView', // 操作日志-查看操作日志
  PrjBaseConfigPlatformStrategyEnable = 'PrjBaseConfigPlatformStrategyEnable', // 基础配置-开启平台策略
  PrjBaseConfigRiskScoreSensitivitySet = 'PrjBaseConfigRiskScoreSensitivitySet', // 基础配置-设置风险分数叠加敏感度
}

// 黑白名单自身站点 (暂时用不到，先隐藏)
// export enum WhiteListPermission {
//   RiskWhiteListManage = 'RiskWhiteListManage', // 名单管理 - 白名单管理
//   RiskBlackListManage = 'RiskBlackListManage', // 名单管理 - 黑名单管理
// }

// AI小票tab权限
export enum AiTicketSitePerssion {
  MallRiskControlConfigDetail = 'MALL_RISK_CONTROL_CONFIG_DETAIL',
  MallRiskControlConfigUpdate = 'MALL_RISK_CONTROL_CONFIG_UPDATE'
}

export default {
  ...OperationPermission,
  ...ProjectPermission,
  ...AiTicketSitePerssion,
};
