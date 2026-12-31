import { defHttp } from '@/apis/index';

const api = '/api/risk';

// ========== 策略管理 ==========

// 分页查询策略
export const getStrategyListApi = data => {
  return defHttp.post({
    url: `${api}/strategy/list`,
    data,
  });
};

// 创建策略
export const doStrategyCreateApi = data => {
  return defHttp.post({
    url: `${api}/strategy/create`,
    data,
  });
};

// 更新策略
export const doStrategyUpdateApi = data => {
  return defHttp.post({
    url: `${api}/strategy/update`,
    data,
  });
};

// 获取策略详情
export const getStrategyDetailApi = params => {
  return defHttp.get({
    url: `${api}/strategy/detail`,
    params,
  });
};

// 启用策略
export const doStrategyEnableApi = data => {
  return defHttp.post({
    url: `${api}/strategy/enable?strategyId=${data.strategyId}`,
    data: {},
  });
};

// 禁用策略
export const doStrategyDisableApi = data => {
  return defHttp.post({
    url: `${api}/strategy/disable?strategyId=${data.strategyId}`,
    data: {},
  });
};

// 删除策略
export const doStrategyDeleteApi = data => {
  return defHttp.post({
    url: `${api}/strategy/delete?strategyId=${data.strategyId}`,
    data: {},
  });
};

// // ========== 用户画像管理 ==========

// // 分页查询用户画像
// export const getUserProfileListApi = data => {
//   return defHttp.post({
//     url: `${api}/userProfile/list`,
//     data,
//   });
// };

// // 根据用户手机号查询用户画像
// export const getUserProfileDetailApi = data => {
//   return defHttp.post({
//     url: `${api}/userProfile/detail`,
//     data,
//   });
// };

// // 根据手机号查询用户画像（快速查询）
// export const getUserProfileByPhoneApi = params => {
//   return defHttp.get({
//     url: `${api}/userProfile/getByPhone`,
//     params,
//   });
// };

// // 根据平台风险等级查询用户画像列表
// export const getUserProfileListByRiskLevelApi = data => {
//   return defHttp.post({
//     url: `${api}/userProfile/listByRiskLevel`,
//     data,
//   });
// };

// ========== 外部调用规则管理 ==========

// 分页查询外部调用规则配置
export const getExternalCallRuleListApi = data => {
  return defHttp.post({
    url: `${api}/externalCallRule/list`,
    data,
  });
};

// 创建外部调用规则
export const doExternalCallRuleCreateApi = data => {
  return defHttp.post({
    url: `${api}/externalCallRule/create`,
    data,
  });
};

// 修改外部调用配置
export const doExternalCallRuleUpdateApi = data => {
  return defHttp.post({
    url: `${api}/externalCallRule/update`,
    data,
  });
};

// 启用外部调用规则
export const doExternalCallRuleEnableApi = data => {
  return defHttp.post({
    url: `${api}/externalCallRule/enable?id=${data.id}`,
    data,
  });
};

// 禁用外部调用规则
export const doExternalCallRuleDisableApi = data => {
  return defHttp.post({
    url: `${api}/externalCallRule/disable?id=${data.id}`,
    data,
  });
};

// ========== 处置事件管理 ==========

// 分页查询风险用户处置事件明细列表
export const getDispositionResultListApi = data => {
  return defHttp.post({
    url: `${api}/dispositionResult/list`,
    data,
  });
};

// 根据条件查询风险用户处置事件列表
export const getDispositionResultQueryApi = data => {
  return defHttp.post({
    url: `${api}/dispositionResult/query`,
    data,
  });
};

// ========== 操作日志管理 ==========

// 分页查询操作日志列表
export const getOperationLogListApi = data => {
  return defHttp.post({
    url: `${api}/operationLog/list`,
    data,
  });
};

// 根据条件查询操作日志列表
export const getOperationLogQueryApi = data => {
  return defHttp.post({
    url: `${api}/operationLog/query`,
    data,
  });
};

// 查询操作日志对比详情
export const getOperationLogCompareApi = data => {
  return defHttp.post({
    url: `${api}/operationLog/compareParams`,
    data,
  });
};

// 根据eventId查询风险详情
export const getEventRulesApi = params => {
  return defHttp.get({
    url: `${api}/event/rules`,
    params,
  });
};

// 查询用户黑白名单状态
export const checkUserBlackWhiteList = data => {
  return defHttp.post({
    url: `${api}/blacklist/query`,
    data,
  });
};

// ========== 指标管理 ==========

// 查询指标列表接口
export const getMetricListApi = params => {
  return defHttp.get({
    url: `${api}/riskFeatureModelFieldRef/metricList`,
    params,
  });
};

// 查询外部规则条件字段列表
export const getExternalConditionFieldsApi = params => {
  return defHttp.get({
    url: `${api}/riskFeatureModelFieldRef/externalConditionFields`,
    params,
  });
};

// ========== 项目配置管理 ==========

// 创建项目配置
export const createProjectConfigApi = data => {
  return defHttp.post({
    url: `${api}/projectConfig/create`,
    data,
  });
};

// 更新项目配置
export const updateProjectConfigApi = data => {
  return defHttp.post({
    url: `${api}/projectConfig/update`,
    data,
  });
};

// 查询项目配置详情
export const getProjectConfigDetailApi = params => {
  return defHttp.get({
    url: `${api}/projectConfig/detail`,
    params,
  });
};

// 查询项目配置列表
export const getProjectConfigListApi = data => {
  return defHttp.post({
    url: `${api}/projectConfig/list`,
    data,
  });
};

// 根据项目id查询配置详情
export const getProjectConfigByProjectIdApi = params => {
  return defHttp.get(
    {
      url: `${api}/projectConfig/getByProjectId`,
      params,
    },
    {
      isTransformResponse: false,
    }
  );
};

// 策略命中趋势分析
export const getTrendAnalysisApi = (data: {
  strategyId: string;
  /** 起始时间，格式 yyyy-MM-dd HH:mm:ss（当天 00:00:00） */
  startDate: string;
  /** 结束时间，格式 yyyy-MM-dd HH:mm:ss（当天 23:59:59） */
  endDate: string;
  mallID: string;
}) => {
  return defHttp.post(
    { url: `${api}/strategy/hitTrend`, data },
    {
      isTransformResponse: false,
    }
  );
};

export default {
  name: 'riskReq',
};
