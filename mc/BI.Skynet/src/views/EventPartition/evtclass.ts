import router from "@/router";
import { tr } from "element-plus/es/locale";
import { defaults } from "lodash"
import dayjs from "dayjs";

const editdata = [
  {
    code: 'id',
    label: 'ID',
    tpye: 'input',
    ismust: true,
    default: '',
  },
  {
    code: 'nameZh',
    label: '中文描述',
    tpye: 'input',
    ismust: true,
    default: '',
  },
  {
    code: 'nameEn',
    label: '英文描述',
    tpye: 'input',
    ismust: false,
    default: '',
  },
  {
    code: 'position',
    label: '显示顺序',
    tpye: 'input',
    ismust: true,
    default: 0,
  },
]
const adddata = [
  {
    code: 'nameZh',
    label: '中文描述',
    tpye: 'input',
    ismust: true,
    default: '',
  },
  {
    code: 'nameEn',
    label: '英文描述',
    tpye: 'input',
    ismust: false,
    default: '',
  },
  {
    code: 'position',
    label: '显示顺序',
    tpye: 'input',
    ismust: true,
    default: 0,
  },
]

// 判断不能时间区间是否有重叠
const checkdt = (list: Array<{}>) => {
  let isover = true;
  const dts = list.map((x: any) => x.dt)
  const newdts = [...new Set(dts)]
  if (newdts.length < dts.length) {
    isover = false
    return isover
  }
  list.forEach((x: any, i: number) => {
    const elselist = JSON.parse(JSON.stringify(list)).splice(i, 1)
    elselist.forEach((k: any) => {
      if ((dateIsAfter(x.startDate, k.startDate) && dateIsBefore(x.startDate, k.endDate)) || (dateIsAfter(x.endDate, k.startDate) && dateIsBefore(x.endDate, k.endDate))) {
        isover = false
      }
    })
  })
  return isover
}
const dateIsBefore = (date1: any, date2: any) => {
  return dayjs(date1).isBefore(dayjs(date2))
}
const dateIsAfter = (date1: any, date2: any) => {
  return dayjs(date1).isAfter(dayjs(date2))
}
export default {
  adddata,
  editdata,
  checkdt
}
