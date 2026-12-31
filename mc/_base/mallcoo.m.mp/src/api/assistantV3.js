import { request_base } from "@/utils/request"
export function imLoginV3(data = {}) {
  return request_base({
    url: "/api/assistant//kf/imLogin",
    data,
  })
}

// 发送IM消息接口
export function sendImMessage(data = {}) {
  return request_base({
    url: "/api/assistant/message/send",
    data,
  })
}

/**
 * 获取活动列表
 *
 * @param {Object} data 请求参数
 * @param {'unfinished'|'finished'} data.timeType 活动时间类型
 *   - unfinished：未结束（未开始 + 进行中）
 *   - finished：已结束
 * @returns {Promise<{
 *   id: string|number,   // 活动 id
 *   status: 1|2|3         // 活动状态：1-未开始，2-进行中，3-已结束
 * }[]>} 活动列表
 *
 * @example
 * import { getActivityList } from "@/api/assistantV3"
 *
 * // 查询未结束的活动
 * const res = await getActivityList({ timeType: "unfinished" })
 * // res 结构示例：
 * // [
 * //   { id: 1, status: 1 }, // 未开始
 * //   { id: 2, status: 2 }, // 进行中
 * // ]
 *
 * // status 枚举映射，可用于列表状态文案展示
 * // const STATUS_MAP = { 1: "未开始", 2: "进行中", 3: "已结束" }
 */
export function getActivityList(data = {}) {
  return request_base({
    url: "/api/butler/activity/list",
    data,
  })
}
