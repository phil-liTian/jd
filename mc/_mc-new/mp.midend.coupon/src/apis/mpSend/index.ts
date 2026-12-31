import { defHttp } from '@/apis/index';
import type {
  MpSendDetail,
  MpSendDetailParams,
  MpSendDetailResult,
  MpSendListParams,
  MpSendListResult,
  MpSendRule,
  MpSendTask,
  ExportMpSendParams,
  ImportedMpSendRecipient,
  ImportMpSendRecipientsParams,
  SaveMpSendParams,
} from '@/types/mpSend';
import type { CardVoucherRuleOrgDTO } from '@/types/couponTemplate';

interface CouponResponse<T> {
  bizCode: number;
  msg: string | null;
  data: T;
}

function pick(raw: Record<string, unknown>, ...keys: string[]): unknown {
  for (const key of keys) {
    if (raw[key] !== undefined && raw[key] !== null) return raw[key];
  }
  return undefined;
}

function asNumber(value: unknown): number {
  return typeof value === 'number' ? value : Number(value) || 0;
}

function asString(value: unknown): string {
  return value == null ? '' : String(value);
}

function asBoolean(value: unknown): boolean {
  return value === true;
}

function transformOrg(raw: unknown): CardVoucherRuleOrgDTO {
  const item = (raw ?? {}) as Record<string, unknown>;
  const selected = pick(item, 'selected', 'Selected');
  return {
    nodeType: asNumber(pick(item, 'nodeType', 'NodeType')) as CardVoucherRuleOrgDTO['nodeType'],
    nodeId: asNumber(pick(item, 'nodeId', 'NodeId', 'NodeID')),
    parentId: asNumber(pick(item, 'parentId', 'ParentId', 'ParentID')),
    nodeName: asString(pick(item, 'nodeName', 'NodeName')),
    ...(selected !== undefined ? { selected: asBoolean(selected) } : {}),
  };
}

async function couponPost<T>(path: string, data?: unknown): Promise<T> {
  const raw = await defHttp.post({ url: `/api/mpv-coupon/MPPutInCoupon/v2/${path}`, data });
  const result = (raw?.d ?? raw) as CouponResponse<T>;
  if (result.bizCode !== 1 && result.bizCode !== 0) throw new Error(result.msg || '业务处理失败');
  return result.data;
}

function transformTask(raw: unknown): MpSendTask {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    id: asNumber(pick(item, 'id', 'ID')),
    title: asString(pick(item, 'title', 'Title')),
    sendNodeName: asString(pick(item, 'sendNodeName', 'SendNodeName')),
    sendNodeType: asNumber(pick(item, 'sendNodeType', 'SendNodeType')),
    sendNodeId: asNumber(pick(item, 'sendNodeId', 'SendNodeId', 'SendNodeID')),
    putInState: asNumber(pick(item, 'putInState', 'PutInState')),
    targetCount: asNumber(pick(item, 'targetCount', 'TargetCount')),
    couponCount: asNumber(pick(item, 'couponCount', 'CouponCount')),
    putInTimeBegin: asString(pick(item, 'putInTimeBegin', 'PutInTimeBegin')),
    putInTimeEnd: asString(pick(item, 'putInTimeEnd', 'PutInTimeEnd')),
    successCount: asNumber(pick(item, 'successCount', 'SuccessCount')),
    failCount: asNumber(pick(item, 'failCount', 'FailCount')),
    exceptionCount: asNumber(pick(item, 'exceptionCount', 'ExceptionCount')),
    remark: asString(pick(item, 'remark', 'Remark')),
    createName: asString(pick(item, 'createName', 'CreateName')),
    createTime: asString(pick(item, 'createTime', 'CreateTime')),
    updateTime: asString(pick(item, 'updateTime', 'UpdateTime')),
    updateName: asString(pick(item, 'updateName', 'UpdateName')),
  };
}

function transformDetail(raw: unknown): MpSendDetail {
  const item = (raw ?? {}) as Record<string, unknown>;
  return {
    id: asString(pick(item, 'id', 'ID')),
    mpPutInCouponRuleID: asNumber(pick(item, 'mpPutInCouponRuleID', 'MPPutInCouponRuleID')),
    userID: asNumber(pick(item, 'userID', 'UserID')),
    phoneNumber: asString(pick(item, 'phoneNumber', 'PhoneNumber')),
    cardNumber: asString(pick(item, 'cardNumber', 'CardNumber')),
    nickName: asString(pick(item, 'nickName', 'NickName')),
    isEnable: asBoolean(pick(item, 'isEnable', 'IsEnable')),
    isSend: asBoolean(pick(item, 'isSend', 'IsSend')),
    isSuccess: asBoolean(pick(item, 'isSuccess', 'IsSuccess')),
    desc: asString(pick(item, 'desc', 'Desc')),
    cardVoucherInfoID: asNumber(pick(item, 'cardVoucherInfoID', 'CardVoucherInfoID')),
    cardVoucherRuleID: asNumber(pick(item, 'cardVoucherRuleID', 'CardVoucherRuleID')),
    rank: asNumber(pick(item, 'rank', 'Rank')),
  };
}

export async function listMpSends(params: MpSendListParams): Promise<MpSendListResult> {
  const data = await couponPost<{
    list?: unknown[];
    List?: unknown[];
    count?: number;
    Count?: number;
  }>('GetMPPutInCouponRulePageList', params);
  return {
    list: (data.list ?? data.List ?? []).map(transformTask),
    total: asNumber(data.count ?? data.Count),
  };
}

export function saveMpSend(params: SaveMpSendParams): Promise<string> {
  return couponPost('SaveMPPutInCoupon', params);
}

/** 导入投放对象；接口采用 multipart/form-data，避免 HTTP 客户端序列化 FormData。 */
export async function importMpSendRecipients(
  params: ImportMpSendRecipientsParams
): Promise<ImportedMpSendRecipient[]> {
  const query = new URLSearchParams({
    title: params.title,
    nodeid: String(params.nodeid),
  });
  if (params.mppicrID) query.set('mppicrID', String(params.mppicrID));
  if (params.desc) query.set('desc', params.desc);

  const formData = new FormData();
  formData.append('Filedata', params.file);
  const response = await fetch(`/api/mpv-coupon/Import/ImportMPPutInCouponUserInfo?${query}`, {
    method: 'POST',
    body: formData,
  });
  if (!response.ok) throw new Error(`请求失败: ${response.status}`);

  const raw = await response.json();
  const result = (raw?.d ?? raw) as {
    Code?: number;
    Message?: string;
    Data?: unknown[];
    code?: number;
    message?: string;
    data?: unknown[];
  };
  const code = result.Code ?? result.code;
  if (code !== 0 && code !== 1) throw new Error(result.Message ?? result.message ?? '导入失败');

  return (result.Data ?? result.data ?? []).map(item => {
    const data = item as Record<string, unknown>;
    return {
      userID: asNumber(pick(data, 'userID', 'UserID')),
      phoneNumber: asString(pick(data, 'phoneNumber', 'PhoneNumber')),
      cardNumber: asString(pick(data, 'cardNumber', 'CardNumber', 'MenberCard')),
    };
  });
}

export function removeMpSendCoupon(MPPICRID: number, PICMID: number): Promise<string> {
  return couponPost('QuitMPPutInCoupon', { MPPICRID, PICMID });
}

export function joinMpSendQueue(MPPICRID: number): Promise<string> {
  return couponPost('JoinQueue', { MPPICRID });
}

export async function getMpSendRule(MPPICRID: number): Promise<MpSendRule> {
  const data = await couponPost<Record<string, unknown>>('GetMPPutInCouponRule', { MPPICRID });
  // 对齐文档 GetMPPutInCouponRuleModel：响应字段均为 camelCase
  const coupons =
    (pick(data, 'putInCouponInfoList', 'PutInCouponInfoList') as unknown[] | undefined) ?? [];
  return {
    title: asString(pick(data, 'title', 'Title')),
    desc: asString(pick(data, 'desc', 'Desc')),
    isUpdate: asBoolean(pick(data, 'isUpdate', 'IsUpdate')),
    coupons: coupons.map(raw => {
      const item = raw as Record<string, unknown>;
      const orgList = pick(item, 'orgVerifyList', 'OrgVerifyList');
      return {
        PICMID: asNumber(pick(item, 'picmid', 'PICMID')),
        CVRID: asNumber(pick(item, 'cvrid', 'CVRID')),
        CVRName: asString(pick(item, 'name', 'Name', 'CVRName')),
        CVRRuleNo: asString(pick(item, 'ruleNo', 'RuleNo', 'CVRRuleNo')),
        StoreCount: asNumber(pick(item, 'storeCount', 'StoreCount')),
        EPMaxGet: asNumber(pick(item, 'epMaxGet', 'EPMaxGet')),
        typeName: asString(pick(item, 'typeName', 'TypeName')),
        storeOverCount: asNumber(pick(item, 'storeOverCount', 'StoreOverCount')),
        putInStoreCount: asNumber(pick(item, 'putInStoreCount', 'PutInStoreCount')),
        orgVerifyList: Array.isArray(orgList) ? orgList.map(transformOrg) : [],
      };
    }),
  };
}

export function getCouponRuleState(MallID: number, CardVoucherRuleID: number): Promise<number> {
  return couponPost('GetCouponRuleState', { MallID, CardVoucherRuleID });
}

export function getMpSendCouponCount(MPPICRID: number): Promise<number> {
  return couponPost('GetCouponCountByMPPICR', { MPPICRID });
}

export async function listMpSendDetails(params: MpSendDetailParams): Promise<MpSendDetailResult> {
  const data = await couponPost<{
    list?: unknown[];
    List?: unknown[];
    count?: number;
    Count?: number;
  }>('GetByMPPutInCouponInfoPageList', params);
  return {
    list: (data.list ?? data.List ?? []).map(transformDetail),
    total: asNumber(data.count ?? data.Count),
  };
}

export function exportMpSendDetails(params: ExportMpSendParams): Promise<string> {
  return couponPost('Export', params);
}

export function removeMpSendRecipient(
  MPPICRID: number,
  UserID?: number,
  PhoneNumber?: string,
  CardNumber?: string
): Promise<string> {
  return couponPost('DeleteMPPutInCouponInfoByID', { MPPICRID, UserID, PhoneNumber, CardNumber });
}

export function removeAllMpSendRecipients(MPPICRID: number, Title: string): Promise<string> {
  return couponPost('DeleteMPPutInCouponInfoAll', { MPPICRID, Title });
}

export function removeMpSendPutInCoupon(MPPICRID: number, PICMID: number): Promise<string> {
  return couponPost('DeleteCouponRulePutIn', { MPPICRID, PICMID });
}
