/**
 * 券转赠域接口封装
 * @description 对接 /CouponDonation/V2/{getList,RequestExport}，承担 UI 入参转换与 DTO 映射
 */
import { defHttp } from '@/apis/index';
import type {
  CouponDonationListItem,
  CouponDonationListParams,
  CouponDonationListResult,
} from '@/types/couponDonation';
import type { ExportBizResult } from 'remoteApp/JDUtils';

interface CouponInnerResponse<T> {
  bizCode: number;
  msg: string | null;
  data: T;
}

async function couponPost<T>(path: string, data?: unknown): Promise<T> {
  const raw = await defHttp.post({ url: `/api/mpv-coupon/CouponDonation/V2/${path}`, data });
  const inner = (raw?.d ?? raw) as CouponInnerResponse<T>;
  if (inner.bizCode !== 1) throw new Error(inner.msg || '业务处理失败');
  return inner.data;
}

async function couponPostBiz(path: string, data?: unknown): Promise<ExportBizResult> {
  const raw = await defHttp.post({ url: `/api/mpv-coupon/CouponDonation/V2/${path}`, data });
  return (raw?.d ?? raw ?? {}) as ExportBizResult;
}

function pick(raw: Record<string, unknown>, ...keys: string[]): unknown {
  for (const key of keys) {
    if (raw[key] !== undefined && raw[key] !== null) return raw[key];
  }
  return undefined;
}

function asNumber(value: unknown, fallback = 0): number {
  if (typeof value === 'number' && !Number.isNaN(value)) return value;
  if (typeof value === 'string' && value !== '' && !Number.isNaN(Number(value)))
    return Number(value);
  return fallback;
}

function asString(value: unknown, fallback = ''): string {
  if (value == null) return fallback;
  return String(value);
}

function transformListItem(raw: unknown): CouponDonationListItem {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    id: asNumber(pick(item, 'ID', 'id')),
    cvrId: asNumber(pick(item, 'CVRID', 'cvrId', 'CvrId')),
    cvrNo: asString(pick(item, 'CVRNo', 'cvrNo')),
    cviId: asNumber(pick(item, 'CVIID', 'cviId', 'CviId')),
    cviName: asString(pick(item, 'CVIName', 'cviName')),
    vCode: asString(pick(item, 'VCode', 'vCode')),
    type: asNumber(pick(item, 'Type', 'type')),
    typeDesc: asString(pick(item, 'TypeDesc', 'typeDesc')),
    useState: asNumber(pick(item, 'UseState', 'useState')),
    useStateDesc: asString(pick(item, 'UseStateDesc', 'useStateDesc')),
    donationNo: asString(pick(item, 'DonationNo', 'donationNo')),
    bestowUserID: asNumber(pick(item, 'BestowUserID', 'bestowUserID', 'BestowUserId')),
    bestowMobile: asString(pick(item, 'BestowMobile', 'bestowMobile')),
    acceptUserID: asNumber(pick(item, 'AcceptUserID', 'acceptUserID', 'AcceptUserId')),
    acceptMobile: asString(pick(item, 'AcceptMobile', 'acceptMobile')),
    acceptTime: asString(pick(item, 'AcceptTime', 'acceptTime')),
    donationState: asNumber(pick(item, 'DonationState', 'donationState')),
    donationStateDesc: asString(pick(item, 'DonationStateDesc', 'donationStateDesc')),
    platformType: asNumber(pick(item, 'PlatformType', 'platformType')),
    platformTypeDesc: asString(pick(item, 'PlatformTypeDesc', 'platformTypeDesc')),
    createTime: asString(pick(item, 'CreateTime', 'createTime')),
    issueTime: asString(pick(item, 'IssueTime', 'issueTime')),
    sendNodeType: asNumber(pick(item, 'SendNodeType', 'sendNodeType')),
    sendNodeTypeDesc: asString(pick(item, 'SendNodeTypeDesc', 'sendNodeTypeDesc')),
    sendNodeName: asString(pick(item, 'SendNodeName', 'sendNodeName')),
    sendChannel: asNumber(pick(item, 'SendChannel', 'sendChannel')),
    sendBusinessDesc: asString(pick(item, 'SendBusinessDesc', 'sendBusinessDesc')),
    thirdPartyChannelID1: asString(pick(item, 'ThirdPartyChannelID1', 'thirdPartyChannelID1')),
    thirdPartyChannelID2: asString(pick(item, 'ThirdPartyChannelID2', 'thirdPartyChannelID2')),
    thirdPartyChannelID3: asString(pick(item, 'ThirdPartyChannelID3', 'thirdPartyChannelID3')),
    thirdPartyChannelID4: asString(pick(item, 'ThirdPartyChannelID4', 'thirdPartyChannelID4')),
  };
}

/** 前端查询参数 → 接口 PascalCase 请求体 */
function buildRequestBody(params: CouponDonationListParams): Record<string, unknown> {
  const body: Record<string, unknown> = {
    PageIndex: params.pageIndex,
    PageSize: params.pageSize,
  };
  if (params.cvrNo) body.CVRNo = params.cvrNo;
  if (params.cviName) body.CVIName = params.cviName;
  if (params.vCode) body.VCode = params.vCode;
  if (params.platformType) body.PlatformType = params.platformType;
  if (params.cvrId) body.CVRID = params.cvrId;
  if (params.type) body.Type = params.type;
  if (params.bestowUserID) body.BestowUserID = params.bestowUserID;
  if (params.bestowMobile) body.BestowMobile = params.bestowMobile;
  if (params.acceptUserID) body.AcceptUserID = params.acceptUserID;
  if (params.acceptMobile) body.AcceptMobile = params.acceptMobile;
  if (params.donationState) body.DonationState = params.donationState;
  if (params.issueTimeBegin) body.IssueTimeBegin = params.issueTimeBegin;
  if (params.issueTimeEnd) body.IssueTimeEnd = params.issueTimeEnd;
  if (params.sendNodeType) body.SendNodeType = params.sendNodeType;
  if (params.sendNodeName) body.SendNodeName = params.sendNodeName;
  if (params.sendBusiness) body.SendBusiness = params.sendBusiness;
  if (params.thirdPartyChannelID1) body.ThirdPartyChannelID1 = params.thirdPartyChannelID1;
  if (params.thirdPartyChannelID2) body.ThirdPartyChannelID2 = params.thirdPartyChannelID2;
  if (params.thirdPartyChannelID3) body.ThirdPartyChannelID3 = params.thirdPartyChannelID3;
  if (params.thirdPartyChannelID4) body.ThirdPartyChannelID4 = params.thirdPartyChannelID4;
  if (params.createTimeBegin) body.CreateTimeBegin = params.createTimeBegin;
  if (params.createTimeEnd) body.CreateTimeEnd = params.createTimeEnd;
  if (params.acceptTimeBegin) body.AcceptTimeBegin = params.acceptTimeBegin;
  if (params.acceptTimeEnd) body.AcceptTimeEnd = params.acceptTimeEnd;
  return body;
}

/** 分页查询券转赠记录列表 */
export async function listCouponDonations(
  params: CouponDonationListParams
): Promise<CouponDonationListResult> {
  const raw = await couponPost<{ list: unknown[] | null; total: number }>(
    'getList',
    buildRequestBody(params)
  );
  return {
    list: (raw.list ?? []).map(transformListItem),
    total: raw.total ?? 0,
  };
}

/** 导出券转赠记录（异步任务，返回 BizResult 交由统一导出方法处理） */
export async function exportCouponDonations(
  params: CouponDonationListParams
): Promise<ExportBizResult> {
  return couponPostBiz('RequestExport', buildRequestBody(params));
}
