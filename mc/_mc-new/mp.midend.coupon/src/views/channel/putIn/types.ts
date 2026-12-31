/**
 * 券发放渠道域私有类型
 * @description 仅供本域 *.vue / api 使用，禁止跨域 import
 */

/** 渠道类型：1=标准，2=定制 */
export type ChannelType = 1 | 2;

/** 渠道状态：2=冻结，3=正常 */
export type ChannelState = 2 | 3;

/** 券发放渠道实体 */
export interface PutInChannelItem {
  /** 主键 ID */
  id: number;
  /** 渠道编号 */
  channelNo: string;
  /** 渠道名称 */
  name: string;
  /** 枚举对应值 */
  channelEnumValue: number;
  /** 渠道类型 */
  channelType: ChannelType;
  /** 商场ID列表（已废弃，保留兼容） */
  mallIDList: number[] | null;
  /** 组织架构节点ID列表 */
  nodeIDList: number[] | null;
  /** 描述 */
  desc: string;
  /** 状态 */
  state: ChannelState;
  /** 创建人ID */
  createID: number;
  /** 创建人名称 */
  createName: string;
  /** 创建时间 */
  createTime: string;
  /** 最后修改人ID */
  updateID: number;
  /** 最后修改人名称 */
  updateName: string;
  /** 最后修改时间 */
  updateTime: string;
}

/** 列表查询参数 */
export interface PutInChannelQuery {
  /** 渠道编号，模糊匹配 */
  channelNo?: string;
  /** 渠道名称，模糊匹配 */
  name?: string;
  /** 状态 */
  state?: ChannelState | '';
  /** 页码 */
  pageIndex: number;
  /** 每页条数 */
  pageSize: number;
}

/** 列表响应数据 */
export interface PutInChannelListResult {
  /** 商场ID */
  mallID: number;
  /** 列表数据 */
  List: PutInChannelItem[];
  /** 总条数 */
  TotalCount: number;
  /** 当前页码 */
  PageIndex: number;
  /** 每页条数 */
  PageSize: number;
}

/** 编辑页响应数据 */
export interface PutInChannelEditResult {
  /** 页面标题 */
  Title: string;
  /** 渠道数据（新增时为 null） */
  picModel: PutInChannelItem | null;
}

/** 新增/编辑提交参数 */
export interface PutInChannelEditParams {
  /** 主键；0=新增，>0=编辑 */
  id: number;
  /** 渠道编号（编辑时传原值） */
  channelNo?: string;
  /** 渠道名称 */
  name: string;
  /** 枚举对应值 */
  channelEnumValue: number;
  /** 渠道类型 */
  channelType: ChannelType;
  /** 商场ID列表（已废弃） */
  mallIDList?: number[] | null;
  /** 组织架构节点ID列表 */
  nodeIDList?: number[] | null;
  /** 描述 */
  desc?: string;
  /** 状态 */
  state?: ChannelState;
}
