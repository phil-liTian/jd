import { request } from '@/utils/request'

export const lotteryTypes = [
  { value: 1, label: '幸运抽奖' },
  { value: 2, label: '口红机' },
  { value: 3, label: '砸金蛋' },
  { value: 4, label: '扭蛋机' },
  { value: 5, label: '大转盘' },
  { value: 6, label: '盲盒' },
  { value: 7, label: '幸运摇一摇' },
  { value: 8, label: '幸运刮刮乐' },
  { value: 9, label: '幸运滚滚乐' },
  { value: 10, label: '任务抽奖' },
  { value: 11, label: '口令抽奖' },
  { value: 20, label: '竞猜抽奖' },
]

export const lotteryTypedict = [
  { value: 1, label: '刮刮乐' },
  { value: 2, label: '摇一摇' },
  { value: 3, label: '滚滚乐' },
  { value: 4, label: '大转盘' },
  { value: 5, label: '幸运大转盘' },
  { value: 6, label: '盲盒' },
  { value: 7, label: '砸金蛋' },
  { value: 8, label: '扭蛋机' },
  { value: 9, label: '幸运摇一摇' },
  { value: 10, label: '幸运刮刮乐' },
  { value: 11, label: '幸运滚滚乐' },
]

export const ChanceOperateType = [
  { value: 1, label: '每日发放' },
  { value: 2, label: '积分兑换' },
  { value: 3, label: '分享获得' },
  { value: 4, label: '玩游戏' },
  { value: 5, label: '机会清零' },
  { value: 6, label: '初始发放' }
]

export function getAllMallListApi(data) {
  return request({
    url: '/Mall/GetAllMallList',
    data,
  })
}

