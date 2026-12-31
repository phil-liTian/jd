import _ from 'lodash'
import pinyin from 'chinese-to-pinyin'
import store from '@/store/index'
const commJS = {
  // 原始列表 和显示列表 显示列表得到列表对象
  initList(list: any, showlist: any, listcode: any) {
    const copylist = _.cloneDeep(list)
    if (!listcode) {
      listcode = _.reduce(
        showlist,
        (obj: any, param: any) => {
          obj[param.code] = param.default
          return obj
        },
        {}
      )
    }
    const filterlist = list.filter((item: any) => {
      item.default = listcode[item.code]
      return !item.dependency || item.dependency(listcode)
    })
    return filterlist
  },
  // 数组去重
  unrepeat(arr: Array<any>) {
    //Set数据结构，它类似于数组，其成员的值都是唯一的
    return Array.from(new Set(arr)) // 利用Array.from将Set结构转换成数组
  },
  matchSoftly(source: string, candidate: string) {
    if (source.toLowerCase().includes(candidate.toLowerCase())) return true
    let parsed = pinyin(source, {
      keepRest: true,
      removeTone: true,
      removeSpace: true,
    })
    return parsed.toLowerCase().includes(candidate.toLowerCase())
  },

  //权限点控制
  _point(point: string) {
    const basicInfo: any = store.state.user
    if (!basicInfo) return
    let permissions = basicInfo.permissions
    if (permissions && permissions.length > 0) {
      const points = permissions.map((x: any) => x.name)
      if (points && points.includes(point)) {
        return true
      } else {
        return false
      }
    } else {
      return false
    }
  },
}

export default commJS
