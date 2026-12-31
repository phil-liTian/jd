/** 后台发券投放状态（与后端 PutInState 枚举对齐） */
export const MP_SEND_STATE = {
  /** 全部成功 */
  Success: 1,
  /** 部分成功 */
  PartSuccess: 2,
  /** 全部失败 */
  AllFail: 3,
  /** 排队中 */
  Queue: 4,
  /** 待投放 */
  Ready: 5,
  /** 投放中 */
  HaveInHand: 6,
  /** 锁定（券模板投放失败则变更为此状态） */
  Lock: 7,
  /** 处理失败 */
  ThirdMPFail: 8,
  /** 处理中 */
  ThirdMPLoading: 9,
  /** 待处理 */
  ThirdMPWaitLoad: 10,
} as const;

export const MP_SEND_STATE_MAP: Record<
  number,
  { label: string; type: 'primary' | 'success' | 'warning' | 'danger' | 'info' }
> = {
  [MP_SEND_STATE.Success]: { label: '全部成功', type: 'success' },
  [MP_SEND_STATE.PartSuccess]: { label: '部分成功', type: 'warning' },
  [MP_SEND_STATE.AllFail]: { label: '全部失败', type: 'danger' },
  [MP_SEND_STATE.Queue]: { label: '排队中', type: 'info' },
  [MP_SEND_STATE.Ready]: { label: '待投放', type: 'primary' },
  [MP_SEND_STATE.HaveInHand]: { label: '投放中', type: 'warning' },
  [MP_SEND_STATE.Lock]: { label: '锁定', type: 'info' },
  [MP_SEND_STATE.ThirdMPFail]: { label: '处理失败', type: 'danger' },
  [MP_SEND_STATE.ThirdMPLoading]: { label: '处理中', type: 'warning' },
  [MP_SEND_STATE.ThirdMPWaitLoad]: { label: '待处理', type: 'primary' },
};

export const MP_SEND_STATE_OPTIONS = Object.entries(MP_SEND_STATE_MAP).map(([value, item]) => ({
  value: Number(value),
  label: item.label,
}));

/** 展示「发券详情」的投放状态：投放成功或失败 */
export const MP_SEND_DETAIL_STATES = new Set<number>([
  MP_SEND_STATE.Success,
  MP_SEND_STATE.PartSuccess,
  MP_SEND_STATE.AllFail,
  MP_SEND_STATE.ThirdMPFail,
]);

export function canShowMpSendDetail(putInState: number): boolean {
  return MP_SEND_DETAIL_STATES.has(putInState);
}

/** 编辑弹窗投放对象分页大小 */
export const EDITOR_RECIPIENT_PAGE_SIZE = 10;

/**
 * 本次投放量（本地仅展示）= 每人领取量 × 投放对象数量
 */
export function calcLocalStoreCount(
  epMaxGet: number | undefined | null,
  recipientCount: number | undefined | null
): number {
  return (Number(epMaxGet) || 0) * (Number(recipientCount) || 0);
}

export const ORG_TYPE_MAP: Record<number, string> = {
  1: '集团',
  2: '项目组',
  3: '项目',
  4: '项目子节点',
};
