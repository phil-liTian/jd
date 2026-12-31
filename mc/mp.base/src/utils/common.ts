export const mSysfunction = {
  MallGrouponCategory: 22,
  activityRuleId: 3, //权益中心购
  pGroupActivityRuleId: 2, //周期性团购
  businessType: 1, //团购传1
  cycleDay: 1, //全天
  cycleTime: 2, //每日时段
}

interface RowInfo {
  [propName: string]: any
}

export const Status = {
  '1': '启用',
  '0': '禁用',
  '-1': '删除',
}

export const StatusClass = {
  '1': 'status-green',
  '0': 'status-orange',
  '-1': 'status-red',
}

export const ShelfStatus = {
  '1': '上架',
  '0': '下架',
}

export const StatusO = {
  '1': 'success',
  '2': 'info',
}

export const GroupTypeO = {
  '1': '单项目',
  '2': '集团项目'
}

export const TestO = {
  '0': '正式',
  '1': '测试'
}

export const TestT = {
  '1': '正式',
  '2': '测试'
}


export const StatusT: RowInfo = {
  "1": '正常',
  "0": '冻结'
}

// 项目业态字典已改为通过接口动态获取，见 @/utils/businessType

export const ShowStatusO: RowInfo = {
  "1": '上架',
  "2": '下架',
}

export const BusinessOptions = [{
  value: 1,
  name: '装修中',
}, {
  value: 2,
  name: '营业中',
}, {
  value: 3,
  name: '暂停营业',
}, {
  value: 4,
  name: '闭店',
}]

export const Weeks = [
  {
    value: 1,
    label: '周一',
  },
  {
    value: 2,
    label: '周二',
  },
  {
    value: 4,
    label: '周三',
  },
  {
    value: 8,
    label: '周四',
  },
  {
    value: 16,
    label: '周五',
  },
  {
    value: 32,
    label: '周六',
  },
  {
    value: 64,
    label: '周日',
  },
]

export function makeRange(start: number, end: number): number[] {
  const result = []
  for (let i = start; i <= end; i++) {
    result.push(i)
  }
  return result
}

export function sortCateGory(data: any): any[] {
  const cateGoryData: any[] = []
  data.forEach((item: any) => {
    if (item.Level == 1) {
      cateGoryData.push(item)
      data.forEach((secitem: any) => {
        if (item.ID == secitem.ParentID) {
          cateGoryData.push(secitem)
        }
      })
    }
  })
  return cateGoryData
}

export function validateArrTime(arr: any[]) {
  const start: any[] = []
  const end: any[] = []
  arr.forEach((item: any) => {
    const s = new Date('2021-10-28 ' + item.value[0])
    const e = new Date('2021-10-28 ' + item.value[1])
    start.push(s)
    end.push(e)
  })
  start.sort()
  end.sort()
  return { start, end }
}

export function getHMS(date: Date) {
  const t = new Date(date)
  const h = t.getHours()
  const m: number = t.getMinutes()
  const s: number = t.getSeconds()
  const hh = h < 10 ? '0' + h : h
  const mm = m < 10 ? '0' + m : m
  const ss = s < 10 ? '0' + s : s

  return {
    hm: `${hh}:${mm}`,
    hms: `${hh}:${mm}:${ss}`,
  }
}
