/*
 * 模型引擎 —— 类型定义与枚举
 */

// ---- 分页 ----
/** 分页请求基类 */
export interface PageReq {
  /** 上一次所在页最后一条数据 id */
  lastId?: number | null;
  /** 上一次的页索引 */
  prePageIndex?: number;
  /** 页索引，从 1 开始 */
  pageIndex: number;
  /** 每页数量 */
  pageSize: number;
}

/** 分页响应 */
export interface Pager<T> {
  pageIndex: number;
  pageSize: number;
  totalCount: number;
  data: T[];
}

/** 内层 BizResult 信封 */
export interface BizResult<T> {
  bizCode: number;
  msg: string;
  data: T;
}

// ---- 审计字段（BaseDTO）----
export interface BaseDTO {
  creatorId?: number;
  creator?: string;
  updatorId?: number;
  updator?: string;
  createTime?: string;
  updateTime?: string;
}

// ---- 枚举码 ----
/** 通用启停状态（能力域） */
export const CAPABILITY_STATUS = { DISABLED: 0, ENABLED: 1 } as const;
export const capabilityStatusMap: Record<number, string> = { 0: '停用', 1: '启用' };

/** 能力域 code 枚举（与后端 AbilityCodeConstants 对齐） */
export const ABILITY_CODE = {
  RECEIPT: 'ai_recognition', // AI识别
  CATEGORY: 'category_recognition', // 分类识别
  CHECK: 'image_forensics', // 图像取证
  SCANNER: 'scanner_recognition', // 扫描仪识别
  SIMILARITY: 'image_retrieval', // 图像检索
  EMBEDDING: 'embeddings', // Embeddings
  ROTATION: 'rotation', // 转角
  AI_GENERATED_DETECTION: 'ai_generated_detection', // 大模型防伪
} as const;
/** 能力域 code 下拉选项 */
export const abilityCodeOptions: { code: string; label: string }[] = [
  { code: ABILITY_CODE.RECEIPT, label: 'AI识别' },
  { code: ABILITY_CODE.CATEGORY, label: '分类识别' },
  { code: ABILITY_CODE.CHECK, label: '图像取证' },
  { code: ABILITY_CODE.SCANNER, label: '扫描仪识别' },
  { code: ABILITY_CODE.SIMILARITY, label: '图像检索' },
  { code: ABILITY_CODE.EMBEDDING, label: 'Embeddings' },
  { code: ABILITY_CODE.ROTATION, label: '转角' },
  { code: ABILITY_CODE.AI_GENERATED_DETECTION, label: '大模型防伪' },
];

/** 版本/路由/方案状态 */
export const MODEL_STATUS = { DRAFT: 0, ONLINE: 1, OFFLINE: 2 } as const;
export const modelStatusMap: Record<number, string> = { 0: '草稿', 1: '上线', 2: '停用' };
export const modelStatusTagType: Record<number, 'info' | 'success' | 'warning'> = {
  0: 'info',
  1: 'success',
  2: 'warning',
};

/** 订阅状态 */
export const SUBSCRIPTION_STATUS = { INEFFECTIVE: 0, EFFECTIVE: 1 } as const;
export const subscriptionStatusMap: Record<number, string> = { 0: '失效', 1: '生效' };

/** 方案类型 */
export const PLAN_TYPE = { FORMAL: 1, TEST: 2 } as const;
export const planTypeMap: Record<number, string> = { 1: '正式', 2: '测试' };

/** 实体类型（变更日志） */
export const ENTITY_TYPE = {
  FIELD: 1,
  CAPABILITY: 2,
  VERSION: 3,
  ROUTE: 4,
  PLAN: 5,
  SUBSCRIPTION: 6,
} as const;
export const entityTypeMap: Record<number, string> = {
  1: '字段',
  2: '能力域',
  3: '版本',
  4: '路由模板',
  5: '方案',
  6: '订阅',
};

/** 变更类型 */
export const CHANGE_TYPE = {
  CREATE: 1,
  UPDATE: 2,
  ONLINE: 3,
  OFFLINE: 4,
  DELETE: 5,
  SUBSCRIBE: 6,
  UNSUBSCRIBE: 7,
} as const;
export const changeTypeMap: Record<number, string> = {
  1: '新增',
  2: '更新',
  3: '上线',
  4: '停用',
  5: '删除',
  6: '订阅',
  7: '取消订阅',
};

/** 识别状态 */
export const RECOGNITION_STATUS = { SUCCESS: 1, FAILED: 2, PARTIAL: 3 } as const;
export const recognitionStatusMap: Record<number, string> = {
  1: '成功', 2: '失败', 3: '部分失败',
};
export const recognitionStatusTagType: Record<number, 'success' | 'danger' | 'warning'> = {
  1: 'success', 2: 'danger', 3: 'warning',
};

/** 接口协议类型（version.apiClientType，调用分发主键） */
export const API_CLIENT_TYPE = {
  OPEN_AI_COMPLETIONS: 1,
  OPEN_AI_EMBEDDING: 2,
  MALLCOO_API: 3,
  PADDLE_OCR: 4,
} as const;
export const apiClientTypeMap: Record<number, string> = {
  1: 'OpenAI Completions',
  2: 'OpenAI Embedding',
  3: 'Mallcoo API',
  4: 'PaddleOCR',
};
/** 接口协议类型对应的 el-tag 颜色，用于列表区分 */
export const apiClientTypeTagType: Record<number, 'primary' | 'success' | 'warning' | 'danger'> = {
  1: 'primary',
  2: 'success',
  3: 'warning',
  4: 'danger',
};

/** 字段提取类型（version.valueExtractType） */
export const VALUE_EXTRACT_TYPE = { JSON: 1, STRING: 2 } as const;
export const valueExtractTypeMap: Record<number, string> = { 1: 'JSON', 2: 'STRING' };
/** 字段提取类型对应的 el-tag 颜色 */
export const valueExtractTypeTagType: Record<number, 'primary' | 'success'> = {
  1: 'primary',
  2: 'success',
};

// ---- VO ----
export interface FieldVo extends BaseDTO {
  id: number;
  code: number;
  name: string;
  dataType: string;
  mappingField?: string;
  outField: string;
  description?: string;
  /** 是否只保存不输出：true=落库但不返回给调用方，默认false */
  saveOnly?: boolean;
}

/** 版本字段配置（FieldDTO：版本级冗余，每版本可独立配 mappingField/outField） */
export interface VersionField {
  /** 字段 code */
  code: number;
  /** 映射字段名（模型返回 JSON 中的 key，可空表示取整个 content） */
  mappingField?: string;
  /** 输出字段名（响应 key） */
  outField?: string;
  /** 是否只保存不输出：true=落库但不返回给调用方，默认false */
  saveOnly?: boolean;
}

export interface CapabilityVo extends BaseDTO {
  id: number;
  code: string;
  name: string;
  description?: string;
  fieldCodes: number[];
  status: number;
}

/** 版本调用参数配置（嵌入子文档，null 字段后端补默认值） */
export interface InvokeConfig {
  /** 连接超时（毫秒），默认 3000 */
  connectTimeout?: number;
  /** 读取超时（毫秒），默认 30000 */
  readTimeout?: number;
  /** 写入超时（毫秒），默认 60000 */
  writeTimeout?: number;
  /** 限流QPS（null=不限流） */
  rateLimit?: number;
  /** 核采样概率上界，默认 1.0 */
  topP?: number;
  /** 采样温度，默认 0.0 */
  temperature?: number;
  /** 最大生成 token 数，默认 2000 */
  maxTokens?: number;
  /** top_k 采样参数（vLLM 贪婪解码快路径），默认 1 */
  topK?: number;
  /** 是否启用思维链，默认 false */
  enableThinking?: boolean;
  /** 是否在响应中返回 usage，默认 false */
  streamUsage?: boolean;
  /** 重试次数，默认 1 */
  retryAttempts?: number;
  /** 停止序列（null=不设） */
  stopSequences?: string[];
}

export interface VersionVo extends BaseDTO {
  id: number;
  capabilityIds: number[];
  fieldCodes: VersionField[];
  version: string;
  externalVersion?: string;
  modelName: string;
  modelKey?: string;
  apiUrl: string;
  apiKey?: string;
  /** 调用参数配置 */
  invokeConfig?: InvokeConfig;
  /** 接口协议类型（API_CLIENT_TYPE） */
  apiClientType?: number;
  /** 用户消息（prompt） */
  userMessage?: string;
  /** 系统消息（prompt） */
  systemMessage?: string;
  /** 字段提取类型（VALUE_EXTRACT_TYPE） */
  valueExtractType?: number;
  description?: string;
  status: number;
}

export interface RouteField {
  fieldCode?: number;
  modelVersionId?: number;
}

export interface RouteVo extends BaseDTO {
  id: number;
  capabilityId: number;
  name: string;
  version: string;
  description?: string;
  fields: RouteField[];
  status: number;
}

export interface PlanRoute {
  capabilityId?: number;
  routeId?: number;
}

export interface PlanVo extends BaseDTO {
  id: number;
  name: string;
  version: string;
  description?: string;
  routes: PlanRoute[];
  defaultFlag: boolean;
  type: number;
  status: number;
}

export interface SubscriptionVo extends BaseDTO {
  id: number;
  mallId: number;
  mallName: string;
  planId: number;
  description?: string;
  effectiveTime?: string;
  status: number;
}

export interface MallSimple {
  mallId: number;
  mallName: string;
}

export interface ChangeLogVo extends BaseDTO {
  id: number;
  entityType: number;
  entityId: number;
  changeType: number;
  beforeSnapshot?: string;
  afterSnapshot?: string;
  changedFields?: string[];
  operator?: string;
}

// ---- 下拉选项工具类型 ----
export interface Option<T = number> {
  value: T;
  label: string;
}
